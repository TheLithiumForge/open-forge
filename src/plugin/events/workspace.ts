import type { ConditionedSource } from "../context/applicability.ts";
import type { ContextResult, ContextSource } from "../context/context-result.ts";
import type { ContextRequest } from "../context/open-forge-cli.ts";
import { hashText } from "../context/source-files.ts";
import type { HashedSource, Ledger } from "../ledger/ledger.ts";

/** What an event needs from the workspace. Tests supply an in-memory one. */
export type Workspace = {
  readonly directory: string;
  /** Workspace-relative folders whose Markdown files are sources. */
  readonly sourceFolders: readonly string[];
  /** Bytes of context this event can still add to its hook message. */
  readonly budget: number;
  /** The number of the session's current prompt. */
  readonly prompt: number;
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

/** The ledger after an event, and what the event adds to its hook message. */
export type EventResult = {
  readonly ledger: Ledger;
  /**
   * Texts that hold whole sources, packed to fit the event's budget. They
   * always go out with this event, because the ledger counts them as read.
   */
  readonly sources: readonly string[];
  /** Facts and lists of paths. One that doesn't fit waits for the next message. */
  readonly notices: readonly string[];
};

/** Hash each path's current content, skipping paths that don't exist. */
export function hashSources(workspace: Pick<Workspace, "readFile">, paths: readonly string[]): readonly HashedSource[] {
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

/** Split sources into those whose current text the session already read, here or in another workspace, and the rest. */
export function splitAlreadyRead<T extends { readonly path: string }>(
  workspace: Workspace,
  ledger: Ledger | undefined,
  sources: readonly T[],
): { readonly known: readonly T[]; readonly fresh: readonly T[] } {
  const paths = sources.map((source) => source.path);
  const isRead = (source: HashedSource): boolean => ledger?.sources[source.path]?.hash === source.hash || workspace.isReadElsewhere(source);
  const known = new Set(
    hashSources(workspace, paths)
      .filter(isRead)
      .map((source) => source.path),
  );
  return { known: sources.filter((source) => known.has(source.path)), fresh: sources.filter((source) => !known.has(source.path)) };
}
