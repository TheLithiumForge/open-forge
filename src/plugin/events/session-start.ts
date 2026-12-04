import { emptyLedger, listSources, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { compactionIntroduction, releasedNotice, resumeNotice, startupIntroduction, unavailableNotice } from "../notices/notice-text.ts";
import { checkSourceChanges } from "./source-changes.ts";
import { loadStartupSet, packStartup, withStartupSet, type StartupSet } from "./startup-set.ts";
import { hashSources, readSources, type EventResult, type Workspace } from "./workspace.ts";

/** Why a session started, as Claude Code, Codex, and Copilot report it. */
export const SessionSource = {
  startup: "startup",
  new: "new",
  resume: "resume",
  fork: "fork",
  clear: "clear",
  compact: "compact",
} as const;

/** Deliver the startup set and the rules waiting for a working file, and record what went out in full. */
export function freshStart(workspace: Workspace, startup: StartupSet, base?: Ledger): EventResult {
  const delivery = packStartup(workspace, startup, startupIntroduction, startup.deliverable, []);
  return { ledger: withStartupSet(workspace, startup, delivery.packed, base), notices: delivery.notices };
}

/**
 * Compaction keeps the startup set and the sources loaded during the latest
 * prompt, delivered again in full, and releases every other loaded source.
 * Only what goes out in full stays recorded as loaded.
 */
function afterCompaction(workspace: Workspace, startup: StartupSet, existing: Ledger): EventResult {
  const startupPaths = new Set(startup.sources.map((source) => source.path));
  const taskSources = Object.entries(existing.sources).filter(([path, source]) => source.origin !== SourceOrigin.startup && !startupPaths.has(path));
  const latest = taskSources.filter(([, source]) => source.prompt === existing.prompt);
  const released = releasedNotice(taskSources.filter(([, source]) => source.prompt !== existing.prompt).map(([path]) => path));
  const restored = [
    ...startup.deliverable,
    ...readSources(
      workspace,
      latest.map(([path]) => path),
    ),
  ];
  const delivery = packStartup(workspace, startup, compactionIntroduction, restored, [released]);
  const { included, listed } = delivery.packed;
  const kept = latest.filter(([path]) => included.includes(path));
  const base: Ledger = { ...existing, sources: Object.fromEntries(kept), listed: {}, pointed: {}, checked: {}, generation: existing.generation + 1 };
  const withLatestListed = latest
    .filter(([path]) => listed.includes(path))
    .reduce((ledger, [path, source]) => listSources(ledger, hashSources(workspace, [path]), source.origin), base);
  return { ledger: withStartupSet(workspace, startup, delivery.packed, withLatestListed), notices: delivery.notices };
}

/** The earlier context is still in the conversation, so only the startup paths and changes are delivered. */
function afterResume(workspace: Workspace, startup: StartupSet, existing: Ledger): EventResult {
  const changes = checkSourceChanges(workspace, existing);
  return {
    ledger: changes.ledger,
    notices: [resumeNotice(startup.deliverable.map((source) => source.path)), ...changes.notices],
  };
}

export function startSession(workspace: Workspace, source: string | undefined, existing: Ledger | undefined): EventResult {
  const startup = loadStartupSet(workspace);
  if (startup === undefined) {
    return { ledger: existing ?? emptyLedger(), notices: [unavailableNotice] };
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
