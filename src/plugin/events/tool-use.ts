import { addSources, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { forgetConditions } from "../ledger/rule-checks.ts";
import type { ToolEffects } from "./tool-paths.ts";
import { hashSources, type Workspace } from "./workspace.ts";

/** Reads of sources already loaded with the same content, which a duplicate read costs again. */
function countRereads(ledger: Ledger, workspace: Workspace, readSources: readonly string[]): number {
  return hashSources(workspace, readSources).filter(({ path, hash }) => ledger.sources[path]?.hash === hash).length;
}

/**
 * Record the sources the agent read in full, with their current hashes. An edit
 * shows the agent only its own change, so it updates a source only when the
 * agent had its current text before. An edited source can change navigation and
 * applyTo conditions, so both are checked again later.
 */
export function recordToolEffects(workspace: Workspace, ledger: Ledger, effects: ToolEffects): Ledger {
  const rereads = ledger.rereads + countRereads(ledger, workspace, effects.readSources);
  const read = addSources({ ...ledger, rereads }, hashSources(workspace, effects.readSources), SourceOrigin.read);
  const known = effects.editedSources.filter((path) => read.sources[path]?.reported === null);
  const recorded = addSources(read, hashSources(workspace, known), SourceOrigin.read);
  return effects.editedSources.length === 0 ? recorded : forgetConditions({ ...recorded, sourcesEdited: true });
}
