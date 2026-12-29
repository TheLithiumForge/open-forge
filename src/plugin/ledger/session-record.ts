import { windowsPlatform } from "../workspace-path.ts";
import type { HashedSource, Ledger } from "./ledger.ts";

export const sessionSchemaVersion = 5;
/** `startedIn` for a session that started in a folder outside every workspace. */
export const outsideWorkspaces = "";

/**
 * The plugin's record of one session. A session can work in several
 * workspaces, such as two worktrees of a project, so it holds one ledger for
 * each, keyed by the workspace's folder.
 */
export type SessionRecord = {
  readonly schemaVersion: typeof sessionSchemaVersion;
  /** The workspace the session started in, or null when the plugin didn't see the start. */
  readonly startedIn: string | null;
  readonly workspaces: Readonly<Record<string, Ledger>>;
  /** The time until which tool calls leave a failed CLI alone, or zero while it works. */
  readonly cliPausedUntil: number;
};

export function emptySession(startedIn: string | null = null): SessionRecord {
  return { schemaVersion: sessionSchemaVersion, startedIn, workspaces: {}, cliPausedUntil: 0 };
}

/** Windows paths ignore case, and harnesses spell drive letters differently. */
export function workspaceKey(directory: string): string {
  return process.platform === windowsPlatform ? directory.toLowerCase() : directory;
}

export function ledgerFor(session: SessionRecord, directory: string): Ledger | undefined {
  return session.workspaces[workspaceKey(directory)];
}

export function withLedger(session: SessionRecord, directory: string, ledger: Ledger): SessionRecord {
  return { ...session, workspaces: { ...session.workspaces, [workspaceKey(directory)]: ledger } };
}

/** The session after its conversation was emptied: only the workspace that gets its context back stays known. */
export function onlyWorkspace(session: SessionRecord, directory: string | undefined): SessionRecord {
  const ledger = directory === undefined ? undefined : ledgerFor(session, directory);
  const emptied = { ...session, workspaces: {} };
  return directory === undefined || ledger === undefined ? emptied : withLedger(emptied, directory, ledger);
}

/** Whether the harness loaded this workspace's own instruction files. It does so only where the session started. */
export function isStartingWorkspace(session: SessionRecord, directory: string): boolean {
  return session.startedIn === null || session.startedIn === workspaceKey(directory);
}

/**
 * Whether the conversation already holds this source with the same text from
 * another workspace. Worktrees of one project share most sources, so sending
 * them again for each worktree would only repeat them.
 */
export function isReadElsewhere(session: SessionRecord, directory: string, source: HashedSource): boolean {
  return Object.entries(session.workspaces).some(([other, ledger]) => other !== workspaceKey(directory) && ledger.sources[source.path]?.hash === source.hash);
}
