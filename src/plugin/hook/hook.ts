import { claudeFile, nativelyLoadedPaths, readsInstructionFiles } from "../context/native-sources.ts";
import { openForgeCli, type OpenForgeCli } from "../context/open-forge-cli.ts";
import { isWorkspaceFile, readWorkspaceFile } from "../context/source-files.ts";
import { SessionSource } from "../events/session-start.ts";
import { toolFile } from "../events/tool-paths.ts";
import type { Workspace } from "../events/workspace.ts";
import { Harness, parseHarness, parsePluginEvent, PluginEvent } from "../harness.ts";
import { queueNotices, takePending, type Ledger } from "../ledger/ledger.ts";
import { ledgerFile, ledgerFolder, loadSession, pruneLedgers, saveSession } from "../ledger/ledger-store.ts";
import { emptySession, isReadElsewhere, ledgerFor, onlyWorkspace, withLedger, type SessionRecord } from "../ledger/session-record.ts";
import { fitNotices } from "../notices/fit-notices.ts";
import { messageSize } from "../notices/message-size.ts";
import { elsewhereNotice, joinNotices, noticeSeparator } from "../notices/notice-text.ts";
import { isAtOrBelow } from "../workspace-path.ts";
import { ContextBudget, deliversContext } from "./delivery.ts";
import { eventPlaces, type EventPlace } from "./event-places.ts";
import { parseHookInput, type HookInput } from "./hook-input.ts";
import { renderHookOutput } from "./hook-output.ts";
import { runEvent } from "./run-event.ts";

/**
 * Hook entry: `node hook.ts <claude|codex|copilot> <event>`. It reads the hook
 * input from stdin and prints the harness's hook output. It never fails the
 * session: on any problem it prints no context and exits 0.
 */

/**
 * How long tool calls leave a CLI alone after it failed. Each start can cost
 * seconds, and a long run may have only one prompt, so waiting for the next
 * prompt would lose the rules of a whole run over one slow answer.
 */
const cliPauseMilliseconds = 5 * 60 * 1000;

async function readStdin(): Promise<string> {
  if (process.stdin.isTTY) {
    return "";
  }
  const chunks: Buffer[] = [];
  for await (const chunk of process.stdin) {
    chunks.push(Buffer.from(chunk));
  }
  return Buffer.concat(chunks).toString("utf8");
}

/**
 * Whether the harness gave the agent this workspace's own instruction files. It
 * loads them in the workspace where the session starts. Claude Code also loads
 * those of a project below that folder once a file tool opens something there.
 */
function hasInstructionFiles(harness: Harness, { layout, visited, tools }: EventPlace, { startedIn }: SessionRecord, subagentType: string | undefined): boolean {
  if (visited || !readsInstructionFiles(harness, subagentType)) {
    return false;
  }
  if (startedIn === null || isAtOrBelow(startedIn, layout.directory)) {
    return true;
  }
  return harness === Harness.claude && isAtOrBelow(layout.directory, startedIn) && tools.some((tool) => toolFile(tool) !== undefined);
}

function openWorkspace(harness: Harness, place: EventPlace, session: SessionRecord, subagentType: string | undefined, cli: OpenForgeCli): Workspace {
  const { directory, sourceFolders } = place.layout;
  const instructionFiles = nativelyLoadedPaths(harness, readWorkspaceFile(directory, claudeFile));
  const areLoaded = hasInstructionFiles(harness, place, session, subagentType);
  return {
    directory,
    sourceFolders,
    budget: ContextBudget[harness],
    natives: areLoaded ? instructionFiles : new Set(),
    last: areLoaded ? new Set() : instructionFiles,
    visited: place.visited,
    isReadElsewhere: (source) => isReadElsewhere(session, directory, source),
    readContext: cli.readContext,
    readFile: (path) => readWorkspaceFile(directory, path),
    readIndexPlan: cli.readIndexPlan,
    readConditions: cli.readConditions,
    isFile: (path) => isWorkspaceFile(directory, path),
  };
}

/**
 * Deliver pending and new notices within `budget`, or keep them for the next
 * event that delivers. Pre-compact output goes to the summarizer, so the queue
 * stays put.
 */
function settle(harness: Harness, event: PluginEvent, ledger: Ledger, notices: readonly string[], budget: number): { ledger: Ledger; text: string } {
  if (event === PluginEvent.preCompact) {
    return { ledger, text: joinNotices(notices) };
  }
  if (!deliversContext[harness][event]) {
    return {
      ledger: queueNotices(
        ledger,
        notices.filter((notice) => notice !== ""),
      ),
      text: "",
    };
  }
  const pending = takePending(ledger);
  const fitted = fitNotices([...pending.notices, ...notices], budget);
  return { ledger: queueNotices(pending.ledger, fitted.waiting), text: joinNotices(fitted.delivered) };
}

type SessionFiles = { readonly read: string | undefined; readonly save: string | undefined };

/**
 * A subagent reads its parent's record and saves its own, keyed by its agent ID.
 * Copilot reports no agent ID when a subagent starts, so that event saves no record.
 */
function sessionFiles(folder: string | undefined, input: HookInput, event: PluginEvent): SessionFiles {
  if (folder === undefined) {
    return { read: undefined, save: undefined };
  }
  const own = ledgerFile(folder, input.sessionId, input.agentId);
  if (event !== PluginEvent.subagent) {
    return { read: own, save: own };
  }
  return { read: ledgerFile(folder, input.sessionId, undefined), save: input.agentId === undefined ? undefined : own };
}

/** The session as a start leaves it: new, emptied by a clear or a compaction, or continued with everything it read. */
function sessionAtStart(session: SessionRecord | undefined, { source, cwd }: HookInput, directory: string | undefined): SessionRecord {
  switch (source) {
    case SessionSource.resume:
    case SessionSource.fork:
      return session ?? emptySession();
    case SessionSource.clear:
    case SessionSource.compact:
      return onlyWorkspace(session ?? emptySession(), directory);
    default:
      return emptySession(cwd);
  }
}

const toolEvents: ReadonlySet<PluginEvent> = new Set([PluginEvent.beforeTool, PluginEvent.afterTool]);

function handle(harness: Harness, event: PluginEvent, stdin: string): string {
  const input = parseHookInput(stdin, process.cwd());
  // The harness reports the agent's current folder, which a `cd` can move below the workspace root or into another workspace.
  const places = eventPlaces(input);
  const folder = ledgerFolder(process.env);
  const files = sessionFiles(folder, input, event);
  const loaded = files.read === undefined ? undefined : loadSession(files.read);
  const session = event === PluginEvent.sessionStart ? sessionAtStart(loaded, input, places[0]?.layout.directory) : (loaded ?? emptySession());
  if (places.length === 0 && event !== PluginEvent.sessionStart) {
    return "";
  }
  if (folder !== undefined && event === PluginEvent.sessionStart) {
    pruneLedgers(folder, Date.now());
  }
  const paused = toolEvents.has(event) && session.cliPausedUntil > Date.now();
  let cliPausedUntil = paused ? session.cliPausedUntil : 0;
  // A subagent starts with an empty conversation, so nothing its parent read counts as read.
  let current = event === PluginEvent.subagent ? emptySession(session.startedIn) : session;
  let text = "";
  for (const place of places) {
    const { directory } = place.layout;
    const cli = openForgeCli(directory, paused);
    const result = runEvent(
      event,
      harness,
      input,
      place.tools,
      openWorkspace(harness, place, current, input.subagentType, cli),
      ledgerFor(session, directory),
      folder !== undefined,
    );
    const start = place.elsewhere ? elsewhereNotice(directory) : "";
    const used = messageSize(joinNotices([text, start]) + noticeSeparator);
    const settled = settle(harness, event, result.ledger, result.notices, ContextBudget[harness] - used);
    // A notice about the workspace itself already names its folder.
    text = settled.text === "" ? text : joinNotices([text, settled.text.includes(directory) ? "" : start, settled.text]);
    current = withLedger(current, directory, settled.ledger);
    if (cli.failed()) {
      cliPausedUntil = Date.now() + cliPauseMilliseconds;
    }
  }
  if (files.save !== undefined) {
    // A record that can't be saved costs a duplicate or missing notice later, never this delivery.
    saveSession(files.save, { ...current, cliPausedUntil });
  }
  return text;
}

async function main(): Promise<void> {
  const harness = parseHarness(process.argv[2]);
  const event = parsePluginEvent(process.argv[3]);
  if (harness === undefined || event === undefined) {
    return;
  }
  let text = "";
  try {
    text = handle(harness, event, await readStdin());
  } catch {
    text = "";
  }
  process.stdout.write(renderHookOutput(harness, event, text));
}

await main();
