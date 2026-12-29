import type { ConditionedSource } from "../context/applicability.ts";
import type { ContextResult, ContextSource } from "../context/context-result.ts";
import type { ContextRequest } from "../context/open-forge-cli.ts";
import type { HashedSource, Ledger } from "../ledger/ledger.ts";
import { hashText } from "../context/source-files.ts";

/** What an event needs from the workspace. Tests supply an in-memory one. */
export type Workspace = {
  readonly directory: string;
  /** Workspace-relative folders whose Markdown files are sources. */
  readonly sourceFolders: readonly string[];
  /** Characters of context one hook message can carry. */
  readonly budget: number;
  /** Sources the harness loaded by itself, which the plugin never delivers. */
  readonly natives: ReadonlySet<string>;
  /** Sources the harness loads by itself elsewhere, but not for this agent. They go last, so they never push out the others. */
  readonly last: ReadonlySet<string>;
  /** The agent works in another workspace and only touched a file of this one. */
  readonly visited: boolean;
  /** Whether the session already read a source with the same path and text in another workspace. */
  readonly isReadElsewhere: (source: HashedSource) => boolean;
  readonly readContext: (request?: ContextRequest) => ContextResult | undefined;
  readonly readFile: (path: string) => string | undefined;
  /** Files `open-forge index` would change, or undefined when the CLI can't tell. */
  readonly readIndexPlan: () => readonly string[] | undefined;
  /** Sources whose loading depends on a working file, or undefined when the CLI can't tell. */
  readonly readConditions: () => readonly ConditionedSource[] | undefined;
  /** Whether a workspace-relative path names an existing file. */
  readonly isFile: (path: string) => boolean;
};

/** The ledger after an event, and the notices the event produced. */
export type EventResult = {
  readonly ledger: Ledger;
  readonly notices: readonly string[];
};

/** Hash each path's current content, skipping paths that don't exist. */
export function hashSources(workspace: Workspace, paths: readonly string[]): readonly HashedSource[] {
  return paths.flatMap((path) => {
    const text = workspace.readFile(path);
    return text === undefined ? [] : [{ path, hash: hashText(text) }];
  });
}

/** Read whole files as sources, skipping paths that don't exist. */
export function readSources(workspace: Workspace, paths: readonly string[]): readonly ContextSource[] {
  return paths.flatMap((path) => {
    const text = workspace.readFile(path);
    return text === undefined ? [] : [{ path, text }];
  });
}

/** Split sources into those the session already read with the same text in another workspace, and the rest. */
export function splitReadElsewhere<T extends { readonly path: string }>(
  workspace: Workspace,
  sources: readonly T[],
): { readonly known: readonly T[]; readonly fresh: readonly T[] } {
  const known = new Set(
    hashSources(
      workspace,
      sources.map((source) => source.path),
    )
      .filter(workspace.isReadElsewhere)
      .map((source) => source.path),
  );
  return { known: sources.filter((source) => known.has(source.path)), fresh: sources.filter((source) => !known.has(source.path)) };
}
