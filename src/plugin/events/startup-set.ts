import type { ContextSource, PendingCondition } from "../context/context-result.ts";
import { addSources, emptyLedger, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { budgetBeside } from "../notices/fit-notices.ts";
import { joinNotices, pendingRulesNotice } from "../notices/notice-text.ts";
import { packSources, type PackedSources } from "../notices/pack-sources.ts";
import { hashSources, type Workspace } from "./workspace.ts";

export type StartupSet = {
  /** Every startup source, in loading order. */
  readonly sources: readonly ContextSource[];
  /** The startup sources the harness doesn't load by itself. */
  readonly deliverable: readonly ContextSource[];
  /** Required rules whose applyTo conditions wait for a working file. */
  readonly pending: readonly PendingCondition[];
};

/** Read the startup set through the CLI, or undefined when the CLI can't. */
export function loadStartupSet(workspace: Workspace): StartupSet | undefined {
  const result = workspace.readContext();
  if (result === undefined) {
    return undefined;
  }
  const deliverable = result.sources.filter((source) => !workspace.natives.has(source.path));
  return { sources: result.sources, deliverable, pending: result.pendingConditions };
}

/** A startup delivery: the notices in order, and the packed sources, whose included paths count as loaded. */
export type StartupDelivery = {
  readonly notices: readonly string[];
  readonly packed: PackedSources;
};

/**
 * Pack `sources` after `introduction`, followed by the pending rules and the
 * `companions`, all within one message's budget.
 */
export function packStartup(workspace: Workspace, startup: StartupSet, introduction: string, sources: readonly ContextSource[], companions: readonly string[]): StartupDelivery {
  const following = [pendingRulesNotice(startup.pending), ...companions];
  const packed = packSources(introduction, sources, budgetBeside(workspace.budget, joinNotices(following)));
  return { notices: [packed.text, ...following], packed };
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
