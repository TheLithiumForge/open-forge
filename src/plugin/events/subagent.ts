import { emptyLedger, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { parentSourcesNotice, subagentIntroduction, unavailableNotice } from "../notices/notice-text.ts";
import { loadStartupSet, packStartup, withStartupSet } from "./startup-set.ts";
import type { EventResult, Workspace } from "./workspace.ts";

/**
 * A subagent starts with an empty conversation. It gets the startup set and
 * the paths of what the parent loaded for its task, and a ledger of its own.
 */
export function startSubagent(workspace: Workspace, parent: Ledger | undefined): EventResult {
  const startup = loadStartupSet(workspace);
  if (startup === undefined) {
    return { ledger: emptyLedger(workspace.prompt), sources: [], notices: [unavailableNotice] };
  }
  const parentSources = parentSourcesNotice(parent === undefined ? [] : sourcesWithOrigin(parent, [SourceOrigin.read, SourceOrigin.rule]));
  const delivery = packStartup(workspace, startup, subagentIntroduction, startup.deliverable, [parentSources]);
  return { ledger: withStartupSet(workspace, startup, delivery.packed), sources: delivery.sources, notices: delivery.notices };
}
