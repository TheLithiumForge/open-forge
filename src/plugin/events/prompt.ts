import { SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { compactionInstructions, staleNavigationNotice } from "../notices/notice-text.ts";
import { checkSourceChanges } from "./source-changes.ts";
import type { EventResult, Workspace } from "./workspace.ts";

/**
 * After the agent edits sources, report generated navigation that Index would
 * change. The check runs once per prompt that follows such edits, and again
 * on the next prompt when the CLI couldn't tell.
 */
export function checkNavigation(workspace: Workspace, ledger: Ledger): EventResult {
  if (!ledger.sourcesEdited) {
    return { ledger, sources: [], notices: [] };
  }
  const plan = workspace.readIndexPlan();
  if (plan === undefined) {
    return { ledger, sources: [], notices: [] };
  }
  const checked: Ledger = { ...ledger, sourcesEdited: false };
  return { ledger: checked, sources: [], notices: plan.length === 0 ? [] : [staleNavigationNotice(plan)] };
}

/** A new prompt: report loaded sources that changed or disappeared, and stale navigation. */
export function submitPrompt(workspace: Workspace, ledger: Ledger): EventResult {
  const changes = checkSourceChanges(workspace, ledger);
  const navigation = checkNavigation(workspace, changes.ledger);
  return { ledger: navigation.ledger, sources: [], notices: [...changes.notices, ...navigation.notices] };
}

/** Summary instructions before compaction, naming what the task loaded beyond startup. */
export function prepareCompaction(ledger: Ledger): EventResult {
  const taskSources = sourcesWithOrigin(ledger, [SourceOrigin.read, SourceOrigin.rule]);
  return { ledger, sources: [], notices: [compactionInstructions(taskSources)] };
}
