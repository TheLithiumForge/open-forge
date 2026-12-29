import { freshStart, startSession, visit } from "../events/session-start.ts";
import { prepareCompaction, submitPrompt } from "../events/prompt.ts";
import { loadStartupSet, withStartupSet } from "../events/startup-set.ts";
import { startSubagent } from "../events/subagent.ts";
import { combineEffects, toolEffects, type ToolCall } from "../events/tool-paths.ts";
import { checkRules } from "../events/rule-check.ts";
import { checkSourceChanges } from "../events/source-changes.ts";
import { recordToolEffects } from "../events/tool-use.ts";
import type { EventResult, Workspace } from "../events/workspace.ts";
import { Harness, PluginEvent } from "../harness.ts";
import { emptyLedger, hasStartupSet, type Ledger } from "../ledger/ledger.ts";
import { messageSize } from "../notices/message-size.ts";
import { joinNotices, noticeSeparator } from "../notices/notice-text.ts";
import { deliversContext, ruleCheckEvent } from "./delivery.ts";
import type { HookInput } from "./hook-input.ts";

const nothing = (workspace: Workspace, ledger: Ledger | undefined): EventResult => ({ ledger: ledger ?? emptyLedger(workspace.prompt), sources: [], notices: [] });

/**
 * A tool event finds no startup set in the ledger when the work reaches another
 * workspace, the plugin was enabled mid-session, or the CLI failed at the
 * start. The set is delivered then, as at a session start. A workspace that was
 * only visited gets the rest of its set when the agent starts to work there.
 * A Copilot subagent's first tool event has no ledger either, because Copilot
 * reports no agent ID when the subagent starts, but that start delivered the
 * set, so it is only recorded.
 */
function startupForTools(workspace: Workspace, harness: Harness, ledger: Ledger | undefined, agentId: string | undefined): EventResult {
  const isSettled = ledger !== undefined && (ledger.arrived || (workspace.visited && hasStartupSet(ledger)));
  const startup = isSettled ? undefined : loadStartupSet(workspace);
  if (startup === undefined) {
    return nothing(workspace, ledger);
  }
  if (harness === Harness.copilot && agentId !== undefined && ledger === undefined) {
    const delivered = { included: startup.deliverable.map((source) => source.path), listed: [] };
    return { ...nothing(workspace, ledger), ledger: withStartupSet(workspace, startup, delivered) };
  }
  return workspace.visited ? visit(workspace, startup, ledger) : freshStart(workspace, startup, ledger);
}

type Step = (workspace: Workspace, ledger: Ledger | undefined) => EventResult;

/** Run the steps of one event in order. Each gets the room in the message that the ones before it left. */
function inOneMessage(workspace: Workspace, ledger: Ledger | undefined, steps: readonly Step[]): EventResult {
  let result = nothing(workspace, ledger);
  let current = ledger;
  for (const step of steps) {
    const used = [...result.sources, ...result.notices].filter((text) => text !== "");
    const budget = used.length === 0 ? workspace.budget : workspace.budget - messageSize(joinNotices(used) + noticeSeparator);
    const next = step({ ...workspace, budget }, current);
    current = next.ledger;
    result = { ledger: next.ledger, sources: [...result.sources, ...next.sources], notices: [...result.notices, ...next.notices] };
  }
  return result;
}

/** An event in one workspace, with the tool calls that touched it. */
export type PlacedEvent = {
  readonly event: PluginEvent;
  readonly harness: Harness;
  readonly input: HookInput;
  readonly tools: readonly ToolCall[];
  /** The session worked in another workspace since it last read or checked the sources of this one. */
  readonly isReturning: boolean;
};

function toolUse({ event, harness, input, tools, isReturning }: PlacedEvent, workspace: Workspace, ledger: Ledger | undefined): EventResult {
  if (tools.length === 0) {
    return nothing(workspace, ledger);
  }
  const effects = combineEffects(tools.map((tool) => toolEffects(tool, workspace, input.cwd)));
  const checkChanges: Step = (room, current) => checkSourceChanges(room, current ?? emptyLedger(room.prompt));
  const deliverStartup: Step = (room, current) => startupForTools(room, harness, current, input.agentId);
  const record: Step = (room, current) => nothing(room, recordToolEffects(room, current ?? emptyLedger(room.prompt), effects));
  const deliverRules: Step = (room, current) => checkRules(room, current ?? emptyLedger(room.prompt), effects.workingFiles, effects.readFiles);
  return inOneMessage(workspace, ledger, [
    ...(isReturning ? [checkChanges] : []),
    // Sources go out only with an event whose context reaches the agent.
    ...(deliversContext[harness][event] ? [deliverStartup] : []),
    ...(event === PluginEvent.afterTool ? [record] : []),
    ...(ruleCheckEvent[harness] === event ? [deliverRules] : []),
  ]);
}

/**
 * Run one event in one workspace. Without a ledger folder, only session start
 * does anything, because every other event depends on knowing what the session
 * holds.
 */
export function runEvent(placed: PlacedEvent, workspace: Workspace, ledger: Ledger | undefined, hasLedgerFolder: boolean): EventResult {
  switch (placed.event) {
    case PluginEvent.sessionStart:
      return startSession(workspace, placed.input.source, ledger);
    case PluginEvent.subagent:
      return startSubagent(workspace, ledger);
    case PluginEvent.prompt:
      return hasLedgerFolder && ledger !== undefined ? submitPrompt(workspace, ledger) : nothing(workspace, ledger);
    case PluginEvent.preCompact:
      return prepareCompaction(ledger ?? emptyLedger(workspace.prompt));
    case PluginEvent.beforeTool:
    case PluginEvent.afterTool:
      return hasLedgerFolder ? toolUse(placed, workspace, ledger) : nothing(workspace, ledger);
  }
}
