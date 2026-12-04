import type { ConditionedSource } from "../context/applicability.ts";

/** How a source entered the session's context. */
export const SourceOrigin = {
  /** Delivered from the startup set, or loaded natively by the harness. */
  startup: "startup",
  /** Read by the agent through a tool. */
  read: "read",
  /** Delivered because a working file matched its applyTo condition. */
  rule: "rule",
} as const;
export type SourceOrigin = (typeof SourceOrigin)[keyof typeof SourceOrigin];

export type LoadedSource = {
  readonly origin: SourceOrigin;
  /** The prompt number during which the source arrived. */
  readonly prompt: number;
  readonly hash: string;
};

/**
 * A source a notice named by path because its text didn't fit. The agent was
 * pointed at it but hasn't read it, so it isn't loaded. `origin` says which
 * delivery listed it, and `hash` is its content when it was listed.
 */
export type ListedSource = {
  readonly origin: SourceOrigin;
  readonly hash: string;
};

export const ledgerSchemaVersion = 4;

/** The plugin's record of one session. It is disposable and never a source of meaning. */
export type Ledger = {
  readonly schemaVersion: typeof ledgerSchemaVersion;
  readonly prompt: number;
  /** Grows whenever a source is added, so earlier applyTo checks can be redone. */
  readonly generation: number;
  readonly sources: Readonly<Record<string, LoadedSource>>;
  /** Sources a notice listed by path and the agent hasn't read yet. They aren't loaded, and they aren't sent again. */
  readonly listed: Readonly<Record<string, ListedSource>>;
  /**
   * On-demand sources a rule notice pointed at, with the working files it named
   * for each. A pointer is never loaded or listed, and it isn't repeated for a
   * file it already named.
   */
  readonly pointed: Readonly<Record<string, readonly string[]>>;
  /** Working files already checked for applyTo rules, with the generation they were checked at. */
  readonly checked: Readonly<Record<string, number>>;
  /** The workspace's conditioned sources, read once per session. Null until read or after the agent edits a source. */
  readonly conditions: readonly ConditionedSource[] | null;
  /** Reads of sources that were already loaded and unchanged, kept for measuring duplicate reads. */
  readonly rereads: number;
  /** Notices waiting for an event that delivers context. */
  readonly pending: readonly string[];
  /** The agent edited a source since generated navigation was last checked. */
  readonly sourcesEdited: boolean;
};

export type HashedSource = {
  readonly path: string;
  readonly hash: string;
};

export function emptyLedger(): Ledger {
  return {
    schemaVersion: ledgerSchemaVersion,
    prompt: 0,
    generation: 0,
    sources: {},
    listed: {},
    pointed: {},
    checked: {},
    conditions: null,
    rereads: 0,
    pending: [],
    sourcesEdited: false,
  };
}

/**
 * Add sources that aren't loaded yet. Sources already loaded keep their origin
 * and get the new hash. A listed source that is added is no longer listed.
 */
export function addSources(ledger: Ledger, sources: readonly HashedSource[], origin: SourceOrigin): Ledger {
  const next: Record<string, LoadedSource> = { ...ledger.sources };
  const listed: Record<string, ListedSource> = { ...ledger.listed };
  let added = false;
  for (const { path, hash } of sources) {
    const existing = next[path];
    next[path] = existing === undefined ? { origin, prompt: ledger.prompt, hash } : { ...existing, hash };
    added ||= existing === undefined;
    delete listed[path];
  }
  return { ...ledger, sources: next, listed, generation: added ? ledger.generation + 1 : ledger.generation };
}

/** Give loaded sources their new hashes. Paths that aren't loaded are ignored. */
export function updateHashes(ledger: Ledger, sources: readonly HashedSource[]): Ledger {
  const next: Record<string, LoadedSource> = { ...ledger.sources };
  for (const { path, hash } of sources) {
    const existing = next[path];
    if (existing !== undefined) {
      next[path] = { ...existing, hash };
    }
  }
  return { ...ledger, sources: next };
}

/** Record sources a notice listed by path. Listing loads nothing, so the generation stays. */
export function listSources(ledger: Ledger, sources: readonly HashedSource[], origin: SourceOrigin): Ledger {
  const listed: Record<string, ListedSource> = { ...ledger.listed };
  for (const { path, hash } of sources) {
    if (ledger.sources[path] === undefined) {
      listed[path] = { origin, hash };
    }
  }
  return { ...ledger, listed };
}

/** Whether the session has a source, loaded or listed by path, so no notice needs to send it again. */
export function hasSource(ledger: Ledger, path: string): boolean {
  return ledger.sources[path] !== undefined || ledger.listed[path] !== undefined;
}

export function removeSources(ledger: Ledger, paths: readonly string[]): Ledger {
  const removed = new Set(paths);
  const sources = Object.fromEntries(Object.entries(ledger.sources).filter(([path]) => !removed.has(path)));
  return { ...ledger, sources };
}

export function startPrompt(ledger: Ledger): Ledger {
  return { ...ledger, prompt: ledger.prompt + 1 };
}

export function queueNotices(ledger: Ledger, notices: readonly string[]): Ledger {
  return notices.length === 0 ? ledger : { ...ledger, pending: [...ledger.pending, ...notices] };
}

/** Take pending notices for delivery, leaving the queue empty. */
export function takePending(ledger: Ledger): { readonly ledger: Ledger; readonly notices: readonly string[] } {
  return { ledger: { ...ledger, pending: [] }, notices: ledger.pending };
}

export function sourcesWithOrigin(ledger: Ledger, origins: readonly SourceOrigin[]): readonly string[] {
  return Object.entries(ledger.sources)
    .filter(([, source]) => origins.includes(source.origin))
    .map(([path]) => path);
}
