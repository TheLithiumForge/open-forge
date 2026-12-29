import { claudeFile, nativelyLoadedPaths, readsInstructionFiles } from "../context/native-sources.ts";
import { openForgeCli, type OpenForgeCli } from "../context/open-forge-cli.ts";
import { isWorkspaceFile, readWorkspaceFile } from "../context/source-files.ts";
import { SessionSource } from "../events/session-start.ts";
import { toolFiles } from "../events/tool-paths.ts";
import type { EventResult, Workspace } from "../events/workspace.ts";
import { Harness, parseHarness, parsePluginEvent, PluginEvent } from "../harness.ts";
import { queueNotices, takePending, type Ledger } from "../ledger/ledger.ts";
import { ledgerFile, ledgerFolder, loadSession, pruneLedgers, saveSession } from "../ledger/ledger-store.ts";
import { emptySession, isReadElsewhere, ledgerFor, onlyWorkspace, withLedger, workspaceKey, type SessionRecord } from "../ledger/session-record.ts";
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
  return harness === Harness.claude && isAtOrBelow(layout.directory, startedIn) && tools.some((tool) => toolFiles(tool).length > 0);
}

function openWorkspace(harness: Harness, place: EventPlace, session: SessionRecord, subagentType: string | undefined, cli: OpenForgeCli, budget: number): Workspace {
  const { directory, sourceFolders } = place.layout;
  const instructionFiles = nativelyLoadedPaths(harness, readWorkspaceFile(directory, claudeFile));
  const areLoaded = hasInstructionFiles(harness, place, session, subagentType);
  return {
    directory,
    sourceFolders,
    budget,
    prompt: session.prompt,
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
 * Put an event's result into its message. Whole sources always go out, because
 * they were packed to fit and the ledger counts them as read. Notices that
 * waited come next, then the new ones, and what doesn't fit waits for the next
 * event that delivers. Pre-compact output goes to the summarizer, so the queue
 * stays put.
 */
function settle(harness: Harness, event: PluginEvent, result: EventResult, budget: number): { ledger: Ledger; text: string } {
  if (event === PluginEvent.preCompact) {
    return { ledger: result.ledger, text: joinNotices(result.notices) };
  }
  const notices = result.notices.filter((notice) => notice !== "");
  if (!deliversContext[harness][event]) {
    return { ledger: queueNotices(result.ledger, notices), text: "" };
  }
  const pending = takePending(result.ledger);
  const sources = joinNotices(result.sources);
  const fitted = fitNotices([...pending.notices, ...notices], sources === "" ? budget : budget - messageSize(sources + noticeSeparator));
  return { ledger: queueNotices(pending.ledger, fitted.waiting), text: joinNotices([sources, ...fitted.delivered]) };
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
    case SessionSource.compact:
      return onlyWorkspace(session ?? emptySession(), directory);
    default:
      return emptySession(cwd);
  }
}

/** The session as an event finds it. Every prompt counts for the whole session. */
function sessionAt(event: PluginEvent, loaded: SessionRecord | undefined, input: HookInput, directory: string | undefined): SessionRecord {
  const session = loaded ?? emptySession();
  switch (event) {
    case PluginEvent.sessionStart:
      return sessionAtStart(loaded, input, directory);
    case PluginEvent.prompt:
      return { ...session, prompt: session.prompt + 1 };
    case PluginEvent.subagent:
      // A subagent starts with an empty conversation, so nothing its parent read counts as read.
      return { ...emptySession(session.startedIn), prompt: session.prompt };
    default:
      return session;
  }
}

const toolEvents: ReadonlySet<PluginEvent> = new Set([PluginEvent.beforeTool, PluginEvent.afterTool]);

function handle(harness: Harness, event: PluginEvent, stdin: string): string {
  const input = parseHookInput(stdin, process.cwd());
  // The harness reports the agent's current folder, which a `cd` can move below the workspace root or into another workspace.
  const places = eventPlaces(input);
  if (places.length === 0 && event !== PluginEvent.sessionStart) {
    return "";
  }
  const folder = ledgerFolder(process.env);
  if (folder !== undefined && event === PluginEvent.sessionStart) {
    pruneLedgers(folder, Date.now());
  }
  const files = sessionFiles(folder, input, event);
  const loaded = files.read === undefined ? undefined : loadSession(files.read);
  let session = sessionAt(event, loaded, input, places[0]?.layout.directory);
  let text = "";
  for (const place of places) {
    const { directory } = place.layout;
    // At a subagent's start, the ledger is its parent's, which says what the parent read for its task.
    const ledger = ledgerFor(event === PluginEvent.subagent && loaded !== undefined ? loaded : session, directory);
    const isPaused = toolEvents.has(event) && ledger !== undefined && ledger.cliPausedUntil > Date.now();
    const cli = openForgeCli(directory, isPaused);
    const start = place.elsewhere ? elsewhereNotice(directory) : "";
    const used = joinNotices([text, start]);
    const budget = used === "" ? ContextBudget[harness] : ContextBudget[harness] - messageSize(used + noticeSeparator);
    const isReturning = ledger !== undefined && session.latest !== workspaceKey(directory);
    const workspace = openWorkspace(harness, place, session, input.subagentType, cli, budget);
    const settled = settle(harness, event, runEvent({ event, harness, input, tools: place.tools, isReturning }, workspace, ledger, folder !== undefined), budget);
    // A notice about the workspace itself already names its folder.
    text = settled.text === "" ? text : joinNotices([text, settled.text.includes(directory) ? "" : start, settled.text]);
    const cliPausedUntil = cli.failed() ? Date.now() + cliPauseMilliseconds : isPaused ? ledger.cliPausedUntil : 0;
    session = withLedger(session, directory, { ...settled.ledger, cliPausedUntil });
  }
  if (files.save !== undefined) {
    // A record that can't be saved costs a duplicate or missing notice later, never this delivery.
    saveSession(files.save, session);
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
