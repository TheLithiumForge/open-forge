import { nativelyLoadedPaths, claudeFile } from "../context/native-sources.ts";
import { readConditionedSources, readContext, readIndexPlan, workspaceRoot } from "../context/open-forge-cli.ts";
import { isWorkspaceFile, readWorkspaceFile } from "../context/source-files.ts";
import type { Workspace } from "../events/workspace.ts";
import { parseHarness, parsePluginEvent, PluginEvent, type Harness } from "../harness.ts";
import { queueNotices, takePending, type Ledger } from "../ledger/ledger.ts";
import { ledgerFile, ledgerFolder, loadLedger, pruneLedgers, saveLedger } from "../ledger/ledger-store.ts";
import { fitNotices } from "../notices/fit-notices.ts";
import { joinNotices } from "../notices/notice-text.ts";
import { ContextBudget, deliversContext } from "./delivery.ts";
import { parseHookInput, type HookInput } from "./hook-input.ts";
import { renderHookOutput } from "./hook-output.ts";
import { runEvent } from "./run-event.ts";

/**
 * Hook entry: `node hook.ts <claude|codex|copilot> <event>`. It reads the hook
 * input from stdin and prints the harness's hook output. It never fails the
 * session: on any problem it prints no context and exits 0.
 */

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

function openWorkspace(harness: Harness, directory: string, subagentType: string | undefined): Workspace {
  return {
    directory,
    budget: ContextBudget[harness],
    natives: nativelyLoadedPaths(harness, readWorkspaceFile(directory, claudeFile), subagentType),
    readContext: (request) => readContext(directory, request),
    readFile: (path) => readWorkspaceFile(directory, path),
    readIndexPlan: () => readIndexPlan(directory),
    readConditions: () => readConditionedSources(directory),
    isFile: (path) => isWorkspaceFile(directory, path),
  };
}

/**
 * Deliver pending and new notices now, or keep them for the next event that
 * delivers. Pre-compact output goes to the summarizer, so the queue stays put.
 */
function settle(harness: Harness, event: PluginEvent, ledger: Ledger, notices: readonly string[]): { ledger: Ledger; text: string } {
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
  const fitted = fitNotices([...pending.notices, ...notices], ContextBudget[harness]);
  return { ledger: queueNotices(pending.ledger, fitted.waiting), text: joinNotices(fitted.delivered) };
}

type LedgerFiles = { readonly read: string | undefined; readonly save: string | undefined };

/**
 * A subagent reads its parent's ledger and saves its own, keyed by its agent ID.
 * Copilot reports no agent ID when a subagent starts, so that event saves no ledger.
 */
function ledgerFiles(folder: string | undefined, input: HookInput, event: PluginEvent): LedgerFiles {
  if (folder === undefined) {
    return { read: undefined, save: undefined };
  }
  const own = ledgerFile(folder, input.sessionId, input.agentId);
  if (event !== PluginEvent.subagent) {
    return { read: own, save: own };
  }
  return { read: ledgerFile(folder, input.sessionId, undefined), save: input.agentId === undefined ? undefined : own };
}

function handle(harness: Harness, event: PluginEvent, stdin: string): string {
  const input = parseHookInput(stdin, process.cwd());
  // The harness reports the agent's current folder, which a `cd` can move below the workspace root.
  const directory = workspaceRoot(input.cwd);
  if (directory === undefined) {
    return "";
  }
  const folder = ledgerFolder(process.env);
  if (folder !== undefined && event === PluginEvent.sessionStart) {
    pruneLedgers(folder, Date.now());
  }
  const files = ledgerFiles(folder, input, event);
  const ledger = files.read === undefined ? undefined : loadLedger(files.read);
  const result = runEvent(event, harness, input, openWorkspace(harness, directory, input.subagentType), ledger, folder !== undefined);
  const settled = settle(harness, event, result.ledger, result.notices);
  if (files.save !== undefined) {
    // A ledger that can't be saved costs a duplicate or missing notice later, never this delivery.
    saveLedger(files.save, settled.ledger);
  }
  return settled.text;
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
