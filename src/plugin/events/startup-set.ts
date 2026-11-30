import type { ContextSource } from "../context/context-result.ts";
import { addSources, emptyLedger, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { hashSources, type Workspace } from "./workspace.ts";

export type StartupSet = {
  /** Every startup source, in loading order. */
  readonly sources: readonly ContextSource[];
  /** The startup sources the harness doesn't load by itself. */
  readonly deliverable: readonly ContextSource[];
};

/** Read the startup set through the CLI, or undefined when the CLI can't. */
export function loadStartupSet(workspace: Workspace): StartupSet | undefined {
  const sources = workspace.readContext();
  if (sources === undefined) {
    return undefined;
  }
  return { sources, deliverable: sources.filter((source) => !workspace.natives.has(source.path)) };
}

/**
 * Record in `base` the startup sources the agent has: the ones the harness
 * loads by itself and the ones `delivered` in full. A source that was only
 * listed by path isn't loaded, so a later check can deliver it.
 */
export function withStartupSet(workspace: Workspace, startup: StartupSet, delivered: readonly string[], base: Ledger = emptyLedger()): Ledger {
  const deliverable = new Set(startup.deliverable.map((source) => source.path));
  const paths = startup.sources.map((source) => source.path).filter((path) => !deliverable.has(path) || delivered.includes(path));
  return addSources(base, hashSources(workspace, paths), SourceOrigin.startup);
}
