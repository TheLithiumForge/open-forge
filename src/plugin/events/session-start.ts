import { addSources, emptyLedger, listSources, SourceOrigin, type Ledger, type LoadedSource } from "../ledger/ledger.ts";
import {
  arrivalIntroduction,
  compactionIntroduction,
  releasedNotice,
  resumeNotice,
  sameStartupNotice,
  startupIntroduction,
  unavailableNotice,
  visitNotice,
} from "../notices/notice-text.ts";
import { checkSourceChanges } from "./source-changes.ts";
import { loadStartupSet, packStartup, withStartupSet, type StartupSet } from "./startup-set.ts";
import { hashSources, readSources, splitAlreadyRead, type EventResult, type Workspace } from "./workspace.ts";

/** Why a session started, as Claude Code, Codex, and Copilot report it. */
export const SessionSource = {
  startup: "startup",
  new: "new",
  resume: "resume",
  fork: "fork",
  clear: "clear",
  compact: "compact",
} as const;

/**
 * Deliver the startup set and the rules waiting for a working file, and record
 * what went out in full. Sources whose current text the session already read,
 * here or in another workspace, aren't repeated. When that covers all of them,
 * one line says so.
 */
export function freshStart(workspace: Workspace, startup: StartupSet, base?: Ledger): EventResult {
  const { known, fresh } = splitAlreadyRead(workspace, base, startup.deliverable);
  const knownPaths = known.map((source) => source.path);
  if (fresh.length === 0 && known.length > 0) {
    return { ledger: withStartupSet(workspace, startup, { included: knownPaths, listed: [] }, base), sources: [], notices: [sameStartupNotice(workspace.directory)] };
  }
  const delivery = packStartup(workspace, startup, known.length === 0 ? startupIntroduction : arrivalIntroduction(workspace.directory), fresh, []);
  const packed = { included: [...knownPaths, ...delivery.packed.included], listed: delivery.packed.listed };
  return { ledger: withStartupSet(workspace, startup, packed, base), sources: delivery.sources, notices: delivery.notices };
}

/**
 * The agent works in another workspace and touched a file of this one. It has
 * that workspace's startup set, so only the paths that differ here are named.
 */
export function visit(workspace: Workspace, startup: StartupSet, base?: Ledger): EventResult {
  const { known, fresh } = splitAlreadyRead(workspace, base, startup.deliverable);
  const packed = { included: known.map((source) => source.path), listed: fresh.map((source) => source.path) };
  return { ledger: withStartupSet(workspace, startup, packed, base), sources: [], notices: [visitNotice(workspace.directory, packed.listed)] };
}

/** The sources the task loaded beyond the startup set, with their record. */
function taskSources(existing: Ledger, startupPaths: ReadonlySet<string>): [string, LoadedSource][] {
  return Object.entries(existing.sources).filter(([path, source]) => source.origin !== SourceOrigin.startup && !startupPaths.has(path));
}

/**
 * Compaction keeps the startup set and the sources loaded during the latest
 * prompt, delivered again in full, and releases every other loaded source.
 * Only what goes out in full stays recorded as loaded.
 */
function afterCompaction(workspace: Workspace, startup: StartupSet, existing: Ledger): EventResult {
  const loaded = taskSources(existing, new Set(startup.sources.map((source) => source.path)));
  const latest = loaded.filter(([, source]) => source.prompt === existing.prompt);
  const released = releasedNotice(loaded.filter(([, source]) => source.prompt !== existing.prompt).map(([path]) => path));
  const restored = [
    ...startup.deliverable,
    ...readSources(
      workspace,
      latest.map(([path]) => path),
    ),
  ];
  const delivery = packStartup(workspace, startup, compactionIntroduction, restored, [released]);
  const { included, listed } = delivery.packed;
  const base: Ledger = { ...emptyLedger(existing.prompt), generation: existing.generation + 1, pending: existing.pending, sourcesEdited: existing.sourcesEdited };
  const withLatest = latest.reduce((ledger, [path, source]) => {
    const current = hashSources(workspace, [path]);
    return included.includes(path) ? addSources(ledger, current, source.origin) : listed.includes(path) ? listSources(ledger, current, source.origin) : ledger;
  }, base);
  return { ledger: withStartupSet(workspace, startup, delivery.packed, withLatest), sources: delivery.sources, notices: delivery.notices };
}

/** The earlier context is still in the conversation, so only the startup paths and changes are delivered. */
function afterResume(workspace: Workspace, startup: StartupSet, existing: Ledger): EventResult {
  const changes = checkSourceChanges(workspace, existing);
  return { ledger: changes.ledger, sources: [], notices: [resumeNotice(startup.deliverable.map((source) => source.path)), ...changes.notices] };
}

/**
 * The CLI failed. A resumed conversation still holds what it read. A new, a
 * cleared or a compacted one doesn't, so its ledger starts empty, and the next
 * tool call with a working CLI delivers the startup set. After a compaction the
 * task's sources are named, because nothing else would bring them back.
 */
function withoutCli(workspace: Workspace, source: string | undefined, existing: Ledger | undefined): EventResult {
  if (existing !== undefined && (source === SessionSource.resume || source === SessionSource.fork)) {
    return { ledger: existing, sources: [], notices: [unavailableNotice] };
  }
  const lost = source === SessionSource.compact && existing !== undefined ? taskSources(existing, new Set()).map(([path]) => path) : [];
  return { ledger: emptyLedger(workspace.prompt), sources: [], notices: [unavailableNotice, releasedNotice(lost)] };
}

export function startSession(workspace: Workspace, source: string | undefined, existing: Ledger | undefined): EventResult {
  const startup = loadStartupSet(workspace);
  if (startup === undefined) {
    return withoutCli(workspace, source, existing);
  }
  if (existing === undefined || source === SessionSource.clear) {
    return freshStart(workspace, startup);
  }
  if (source === SessionSource.compact) {
    return afterCompaction(workspace, startup, existing);
  }
  if (source === SessionSource.resume || source === SessionSource.fork) {
    return afterResume(workspace, startup, existing);
  }
  return freshStart(workspace, startup);
}
