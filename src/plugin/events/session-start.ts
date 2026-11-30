import { emptyLedger, SourceOrigin, type Ledger } from "../ledger/ledger.ts";
import { compactionIntroduction, releasedNotice, resumeNotice, startupIntroduction, unavailableNotice } from "../notices/notice-text.ts";
import { budgetBeside } from "../notices/fit-notices.ts";
import { packSources } from "../notices/pack-sources.ts";
import { checkSourceChanges } from "./source-changes.ts";
import { loadStartupSet, withStartupSet, type StartupSet } from "./startup-set.ts";
import { readSources, type EventResult, type Workspace } from "./workspace.ts";

/** Why a session started, as Claude Code, Codex, and Copilot report it. */
export const SessionSource = {
  startup: "startup",
  new: "new",
  resume: "resume",
  fork: "fork",
  clear: "clear",
  compact: "compact",
} as const;

function freshStart(workspace: Workspace, startup: StartupSet): EventResult {
  return {
    ledger: withStartupSet(workspace, startup),
    notices: [packSources(startupIntroduction, startup.deliverable, workspace.budget).text],
  };
}

/**
 * Compaction keeps the startup set and the sources loaded during the latest
 * prompt, delivered again in full, and releases every other loaded source.
 */
function afterCompaction(workspace: Workspace, startup: StartupSet, existing: Ledger): EventResult {
  const startupPaths = new Set(startup.sources.map((source) => source.path));
  const taskSources = Object.entries(existing.sources).filter(([path, source]) => source.origin !== SourceOrigin.startup && !startupPaths.has(path));
  const latest = taskSources.filter(([, source]) => source.prompt === existing.prompt);
  const released = releasedNotice(taskSources.filter(([, source]) => source.prompt !== existing.prompt).map(([path]) => path));
  const base: Ledger = { ...existing, sources: Object.fromEntries(latest), checked: {}, generation: existing.generation + 1 };
  const kept: Ledger = withStartupSet(workspace, startup, base);
  const restored = [
    ...startup.deliverable,
    ...readSources(
      workspace,
      latest.map(([path]) => path),
    ),
  ];
  return {
    ledger: kept,
    notices: [packSources(compactionIntroduction, restored, budgetBeside(workspace.budget, released)).text, released],
  };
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
