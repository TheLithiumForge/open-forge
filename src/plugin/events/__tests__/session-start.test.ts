import assert from "node:assert/strict";
import { test } from "node:test";
import { csharpPattern, memoryWorkspace, SourcePath, startupPaths, tinyBudget } from "../../__tests__/memory-workspace.ts";
import { addSources, SourceOrigin, startPrompt, type Ledger } from "../../ledger/ledger.ts";
import { changedNotice, joinNotices, pendingRulesNotice, releasedNotice, resumeNotice, unavailableNotice } from "../../notices/notice-text.ts";
import { SessionSource, startSession } from "../session-start.ts";
import { hashSources, type Workspace } from "../workspace.ts";

const deliverable = startupPaths.filter((path) => path !== SourcePath.agents);

/** A session that read the decision in prompt 1 and the checkpoint in prompt 2. */
function sessionWithTaskSources(workspace: Workspace): Ledger {
  const started = startSession(workspace, SessionSource.startup, undefined).ledger;
  const first = addSources(startPrompt(started), hashSources(workspace, [SourcePath.decision]), SourceOrigin.read);
  return addSources(startPrompt(first), hashSources(workspace, [SourcePath.checkpoint]), SourceOrigin.read);
}

test("a fresh session records the whole startup set and delivers what the harness doesn't load", () => {
  const workspace = memoryWorkspace();
  const result = startSession(workspace, SessionSource.startup, undefined);
  assert.deepEqual(Object.keys(result.ledger.sources), startupPaths);
  assert.ok(deliverable.every((path) => result.notices.join("").includes(path)));
  assert.equal(result.notices.join("").includes(`=== ${SourcePath.agents} ===`), false);
});

test("compaction keeps the latest prompt's sources and releases earlier ones", () => {
  const workspace = memoryWorkspace();
  const result = startSession(workspace, SessionSource.compact, sessionWithTaskSources(workspace));
  assert.deepEqual(Object.keys(result.ledger.sources).sort(), [...startupPaths, SourcePath.checkpoint].sort());
  assert.ok(result.notices.includes(releasedNotice([SourcePath.decision])));
  assert.ok(result.notices.some((notice) => notice.includes(`=== ${SourcePath.checkpoint} ===`)));
});

test("a clear starts over with only the startup set", () => {
  const workspace = memoryWorkspace();
  const result = startSession(workspace, SessionSource.clear, sessionWithTaskSources(workspace));
  assert.deepEqual(Object.keys(result.ledger.sources), startupPaths);
});

test("a resume lists the startup paths and reports sources that changed meanwhile", () => {
  const workspace = memoryWorkspace();
  const ledger = sessionWithTaskSources(workspace);
  workspace.files.set(SourcePath.decision, `${SourcePath.decision} revised`);
  const result = startSession(workspace, SessionSource.resume, ledger);
  assert.deepEqual(result.notices, [resumeNotice(deliverable), changedNotice([SourcePath.decision])]);
});

test("a startup set larger than the budget arrives as an ordered path list", () => {
  const workspace = memoryWorkspace({ budget: tinyBudget * 100 });
  const text = startSession(workspace, SessionSource.startup, undefined).notices.join("");
  assert.ok(text.length <= workspace.budget);
  assert.ok(text.indexOf(SourcePath.directives) < text.indexOf(SourcePath.memory));
});

test("startup sources listed only by path aren't recorded as loaded, while natively loaded ones are", () => {
  const workspace = memoryWorkspace({ budget: tinyBudget * 100 });
  workspace.files.set(SourcePath.memory, "x".repeat(workspace.budget));
  const ledger = startSession(workspace, SessionSource.startup, undefined).ledger;
  assert.ok(ledger.sources[SourcePath.agents] !== undefined);
  assert.equal(ledger.sources[SourcePath.memory], undefined);
});

test("without the CLI, the session start says so and records nothing", () => {
  const result = startSession(memoryWorkspace({ cliUnavailable: true }), SessionSource.startup, undefined);
  assert.deepEqual(result.notices, [unavailableNotice]);
  assert.deepEqual(result.ledger.sources, {});
});

test("rules waiting for a working file are named after the startup sources, within the budget", () => {
  const pendingConditions = [{ source: SourcePath.csharpScope, patterns: [csharpPattern] }];
  const workspace = memoryWorkspace({ pendingConditions, budget: tinyBudget * 100 });
  const notices = startSession(workspace, SessionSource.startup, undefined).notices;
  assert.equal(notices.at(-1), pendingRulesNotice(pendingConditions));
  assert.ok(joinNotices(notices).length <= workspace.budget);
});
