import { freshStart, startSession, visit } from "../events/session-start.ts";
import { prepareCompaction, submitPrompt } from "../events/prompt.ts";
import { loadStartupSet, withStartupSet } from "../events/startup-set.ts";
import { startSubagent } from "../events/subagent.ts";
import { combineEffects, toolEffects, type ToolCall } from "../events/tool-paths.ts";
import { checkRules } from "../events/rule-check.ts";
import { recordToolEffects } from "../events/tool-use.ts";
import type { EventResult, Workspace } from "../events/workspace.ts";
import { Harness, PluginEvent } from "../harness.ts";
import { emptyLedger, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { ruleCheckEvent } from "./delivery.ts";
import type { HookInput } from "./hook-input.ts";

const nothing = (ledger: Ledger | undefined): EventResult => ({ ledger: ledger ?? emptyLedger(), notices: [] });

/**
 * A tool event without startup sources in the ledger happens when the work
 * reaches another workspace, the plugin was enabled mid-session, or the CLI
 * failed at the start. The startup set is delivered then, as at a session
 * start. A Copilot subagent's first tool event has no ledger either, because
 * Copilot reports no agent ID when the subagent starts, but that start
 * delivered the set, so it is only recorded.
 */
function startupForTools(workspace: Workspace, harness: Harness, ledger: Ledger | undefined, agentId: string | undefined): EventResult {
  const listedStartup = Object.values(ledger?.listed ?? {}).some((source) => source.origin === SourceOrigin.startup);
  if (ledger !== undefined && (listedStartup || sourcesWithOrigin(ledger, [SourceOrigin.startup]).length > 0)) {
    return nothing(ledger);
  }
  const startup = loadStartupSet(workspace);
  if (startup === undefined) {
    return nothing(ledger);
  }
  if (harness === Harness.copilot && agentId !== undefined && ledger === undefined) {
    const delivered = { included: startup.deliverable.map((source) => source.path), listed: [] };
    return { ledger: withStartupSet(workspace, startup, delivered), notices: [] };
  }
  return workspace.visited ? visit(workspace, startup, ledger) : freshStart(workspace, startup, ledger);
}

function toolUse(event: PluginEvent, harness: Harness, input: HookInput, tools: readonly ToolCall[], workspace: Workspace, ledger: Ledger | undefined): EventResult {
  if (tools.length === 0) {
    return nothing(ledger);
  }
  const effects = combineEffects(tools.map((tool) => toolEffects(tool, workspace, input.cwd)));
  const startup = startupForTools(workspace, harness, ledger, input.agentId);
  const recorded = event === PluginEvent.afterTool ? recordToolEffects(workspace, startup.ledger, effects) : startup.ledger;
  const rules = ruleCheckEvent[harness] === event ? checkRules(workspace, recorded, effects.workingFiles, effects.readFiles) : nothing(recorded);
  return { ledger: rules.ledger, notices: [...startup.notices, ...rules.notices] };
}

/**
 * Run one event in one workspace, with the tool calls that belong to it.
 * Without a ledger folder, only session start does anything, because every
 * other event depends on knowing what the session holds.
 */
export function runEvent(
  event: PluginEvent,
  harness: Harness,
  input: HookInput,
  tools: readonly ToolCall[],
  workspace: Workspace,
  ledger: Ledger | undefined,
  hasLedgerFolder: boolean,
): EventResult {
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
      return hasLedgerFolder ? toolUse(event, harness, input, tools, workspace, ledger) : nothing(ledger);
  }
}
