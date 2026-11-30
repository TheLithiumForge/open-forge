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

/** Record every startup source, including natively loaded ones, in `base`. */
export function withStartupSet(workspace: Workspace, startup: StartupSet, base: Ledger = emptyLedger()): Ledger {
  const paths = startup.sources.map((source) => source.path);
  return addSources(base, hashSources(workspace, paths), SourceOrigin.startup);
}
