import { startSession } from "../events/session-start.ts";
import { prepareCompaction, submitPrompt } from "../events/prompt.ts";
import { loadStartupSet, withStartupSet } from "../events/startup-set.ts";
import { startSubagent } from "../events/subagent.ts";
import { toolEffects } from "../events/tool-paths.ts";
import { checkRules } from "../events/rule-check.ts";
import { recordToolEffects } from "../events/tool-use.ts";
import type { EventResult, Workspace } from "../events/workspace.ts";
import { PluginEvent, type Harness } from "../harness.ts";
import { emptyLedger, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { ruleCheckEvent } from "./delivery.ts";
import type { HookInput } from "./hook-input.ts";

const nothing = (ledger: Ledger | undefined): EventResult => ({ ledger: ledger ?? emptyLedger(), notices: [] });

/**
 * A tool event without a session ledger happens when the plugin was enabled
 * mid-session. The startup set is recorded first, so it isn't reported as new rules.
 */
function ledgerForTools(workspace: Workspace, ledger: Ledger | undefined): Ledger {
  if (ledger !== undefined && sourcesWithOrigin(ledger, [SourceOrigin.startup]).length > 0) {
    return ledger;
  }
  const startup = loadStartupSet(workspace);
  return startup === undefined ? (ledger ?? emptyLedger()) : withStartupSet(workspace, startup, ledger ?? emptyLedger());
}

function toolUse(event: PluginEvent, harness: Harness, input: HookInput, workspace: Workspace, ledger: Ledger | undefined): EventResult {
  if (input.tool === undefined) {
    return nothing(ledger);
  }
  const effects = toolEffects(input.tool, workspace.directory, input.cwd);
  const base = ledgerForTools(workspace, ledger);
  const recorded = event === PluginEvent.afterTool ? recordToolEffects(workspace, base, effects) : base;
  return ruleCheckEvent[harness] === event ? checkRules(workspace, recorded, effects.workingFiles, effects.readFiles) : nothing(recorded);
}

/**
 * Run one event. Without a ledger folder, only session start does anything,
 * because every other event depends on knowing what the session holds.
 */
export function runEvent(event: PluginEvent, harness: Harness, input: HookInput, workspace: Workspace, ledger: Ledger | undefined, hasLedgerFolder: boolean): EventResult {
  switch (event) {
    case PluginEvent.sessionStart:
      return startSession(workspace, input.source, ledger);
    case PluginEvent.subagent:
      return startSubagent(workspace, ledger);
    case PluginEvent.prompt:
      return hasLedgerFolder && ledger !== undefined ? submitPrompt(workspace, ledger) : nothing(ledger);
    case PluginEvent.preCompact:
      return prepareCompaction(ledger ?? emptyLedger());
    case PluginEvent.beforeTool:
    case PluginEvent.afterTool:
      return hasLedgerFolder ? toolUse(event, harness, input, workspace, ledger) : nothing(ledger);
  }
}
