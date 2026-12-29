import { windowsPlatform } from "../workspace-path.ts";
import type { HashedSource, Ledger } from "./ledger.ts";

export const sessionSchemaVersion = 5;

/**
 * The plugin's record of one session. A session can work in several
 * workspaces, such as two worktrees of a project, so it holds one ledger for
 * each, keyed by the workspace's folder.
 */
export type SessionRecord = {
  readonly schemaVersion: typeof sessionSchemaVersion;
  /** The folder the session started in, or null when the plugin didn't see the start. */
  readonly startedIn: string | null;
  /** The number of the current prompt. A prompt belongs to the conversation, whichever workspace it reaches. */
  readonly prompt: number;
  /** The workspace the latest event belonged to. A session that returns to another one checks its sources again. */
  readonly latest: string | null;
  readonly workspaces: Readonly<Record<string, Ledger>>;
};

export function emptySession(startedIn: string | null = null): SessionRecord {
  return { schemaVersion: sessionSchemaVersion, startedIn, prompt: 0, latest: null, workspaces: {} };
}

/** Windows paths ignore case, and harnesses spell drive letters differently. */
export function workspaceKey(directory: string): string {
  return process.platform === windowsPlatform ? directory.toLowerCase() : directory;
}

/** The workspace's ledger at the session's current prompt, or undefined when the session never reached it. */
export function ledgerFor(session: SessionRecord, directory: string): Ledger | undefined {
  const ledger = session.workspaces[workspaceKey(directory)];
  return ledger === undefined ? undefined : { ...ledger, prompt: session.prompt };
}

export function withLedger(session: SessionRecord, directory: string, ledger: Ledger): SessionRecord {
  const key = workspaceKey(directory);
  return { ...session, latest: key, workspaces: { ...session.workspaces, [key]: ledger } };
}

/** The session after compaction emptied its conversation: only the workspace that gets its context back stays known. */
export function onlyWorkspace(session: SessionRecord, directory: string | undefined): SessionRecord {
  const ledger = directory === undefined ? undefined : ledgerFor(session, directory);
  const emptied = { ...session, workspaces: {} };
  return directory === undefined || ledger === undefined ? emptied : withLedger(emptied, directory, ledger);
}

/**
 * Whether the conversation already holds this source with the same text from
 * another workspace. Worktrees of one project share most sources, so sending
 * them again for each worktree would only repeat them. A ledger's hash is the
 * version the agent read, so a source that changed since doesn't count.
 */
export function isReadElsewhere(session: SessionRecord, directory: string, source: HashedSource): boolean {
  return Object.entries(session.workspaces).some(([other, ledger]) => other !== workspaceKey(directory) && ledger.sources[source.path]?.hash === source.hash);
}
