import { emptyLedger, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { parentSourcesNotice, subagentIntroduction } from "../notices/notice-text.ts";
import { budgetBeside } from "../notices/fit-notices.ts";
import { packSources } from "../notices/pack-sources.ts";
import { loadStartupSet, withStartupSet } from "./startup-set.ts";
import type { EventResult, Workspace } from "./workspace.ts";

/**
 * A subagent starts with an empty conversation. It gets the startup set and
 * the paths of what the parent loaded for its task, and a ledger of its own.
 */
export function startSubagent(workspace: Workspace, parent: Ledger | undefined): EventResult {
  const startup = loadStartupSet(workspace);
  if (startup === undefined) {
    return { ledger: emptyLedger(), notices: [] };
  }
  const parentSources = parentSourcesNotice(parent === undefined ? [] : sourcesWithOrigin(parent, [SourceOrigin.read, SourceOrigin.rule]));
  const packed = packSources(subagentIntroduction, startup.deliverable, budgetBeside(workspace.budget, parentSources));
  return { ledger: withStartupSet(workspace, startup, packed.included), notices: [packed.text, parentSources] };
}
