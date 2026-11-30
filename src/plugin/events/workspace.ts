import type { ConditionedSource } from "../context/applicability.ts";
import type { ContextSource, ResolvedSource } from "../context/context-result.ts";
import type { ContextRequest } from "../context/open-forge-cli.ts";
import type { HashedSource, Ledger } from "../ledger/ledger.ts";
import { hashText } from "../context/source-files.ts";

/** What an event needs from the workspace. Tests supply an in-memory one. */
export type Workspace = {
  readonly directory: string;
  /** Characters of context one hook message can carry. */
  readonly budget: number;
  /** Sources the harness loads by itself, which the plugin never delivers. */
  readonly natives: ReadonlySet<string>;
  readonly readContext: (request?: ContextRequest) => readonly ResolvedSource[] | undefined;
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
