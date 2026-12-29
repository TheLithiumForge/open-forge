import type { ContextSource, PendingCondition } from "../context/context-result.ts";
import { addSources, emptyLedger, listSources, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { budgetBeside } from "../notices/fit-notices.ts";
import { joinNotices, pendingRulesNotice, startupTooLongIntroduction } from "../notices/notice-text.ts";
import { packedParts, packSources, type PackedSources } from "../notices/pack-sources.ts";
import { hashSources, type EventResult, type Workspace } from "./workspace.ts";

export type StartupSet = {
  /** Every startup source, in loading order. */
  readonly sources: readonly ContextSource[];
  /** The startup sources the harness doesn't load by itself, in the order they go out. */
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
  const missing = result.sources.filter((source) => !workspace.natives.has(source.path));
  const deliverable = [...missing.filter((source) => !workspace.last.has(source.path)), ...missing.filter((source) => workspace.last.has(source.path))];
  return { sources: result.sources, deliverable, pending: result.pendingConditions };
}

/** A startup delivery: its part of the message, and the packed sources, whose included paths count as loaded. */
export type StartupDelivery = Pick<EventResult, "sources" | "notices"> & {
  readonly packed: PackedSources;
};

/**
 * Pack `sources` after `introduction`, followed by the pending rules and the
 * `companions`, all within the event's budget.
 */
export function packStartup(workspace: Workspace, startup: StartupSet, introduction: string, sources: readonly ContextSource[], companions: readonly string[]): StartupDelivery {
  const following = [pendingRulesNotice(startup.pending), ...companions];
  const packed = packSources(introduction, sources, budgetBeside(workspace.budget, joinNotices(following)), startupTooLongIntroduction);
  const parts = packedParts(packed);
  return { sources: parts.sources, notices: [...parts.notices, ...following], packed };
}

/**
 * Record in `base` the startup sources the agent has: the ones the harness
 * loads by itself and the ones `packed` included in full. The ones it only
 * listed by path are recorded as listed, not loaded, so no later notice
 * sends them again as rules.
 */
export function withStartupSet(
  workspace: Workspace,
  startup: StartupSet,
  packed: Pick<PackedSources, "included" | "listed">,
  base: Ledger = emptyLedger(workspace.prompt),
): Ledger {
  const deliverable = new Set(startup.deliverable.map((source) => source.path));
  const paths = startup.sources.map((source) => source.path);
  const loaded = paths.filter((path) => !deliverable.has(path) || packed.included.includes(path));
  const listed = paths.filter((path) => packed.listed.includes(path));
  const recorded = listSources(addSources(base, hashSources(workspace, loaded), SourceOrigin.startup), hashSources(workspace, listed), SourceOrigin.startup);
  return { ...recorded, arrived: base.arrived || !workspace.visited };
}
