import { addSources, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { forgetConditions } from "../ledger/rule-checks.ts";
import type { ToolEffects } from "./tool-paths.ts";
import { hashSources, type Workspace } from "./workspace.ts";

/** Reads of sources already loaded with the same content, which a duplicate read costs again. */
function countRereads(ledger: Ledger, workspace: Workspace, readSources: readonly string[]): number {
  return hashSources(workspace, readSources).filter(({ path, hash }) => ledger.sources[path]?.hash === hash).length;
}

/**
 * Record what the agent read or edited, with each source's current hash. An
 * edited source can change navigation and applyTo conditions, so both are
 * checked again later.
 */
export function recordToolEffects(workspace: Workspace, ledger: Ledger, effects: ToolEffects): Ledger {
  const rereads = ledger.rereads + countRereads(ledger, workspace, effects.readSources);
  const touched = [...effects.readSources, ...effects.editedSources];
  const recorded = addSources({ ...ledger, rereads }, hashSources(workspace, touched), SourceOrigin.read);
  return effects.editedSources.length === 0 ? recorded : forgetConditions({ ...recorded, sourcesEdited: true });
}
