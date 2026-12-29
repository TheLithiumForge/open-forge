import assert from "node:assert/strict";
import { mkdtempSync, readdirSync, rmSync, utimesSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import { csharpConditions, SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { addSources, emptyLedger, listSources, markReported, queueNotices, SourceOrigin, takePending } from "../ledger.ts";
import { recordPointers } from "../pointers.ts";
import { markChecked, needsRuleCheck, withConditions } from "../rule-checks.ts";
import { parseSession } from "../ledger-file.ts";
import { ledgerFile, ledgerFolder, ledgerMaxAgeDays, loadSession, millisecondsPerDay, pruneLedgers, saveSession, sessionsFolder, temporarySuffix } from "../ledger-store.ts";
import { emptySession, ledgerFor, onlyWorkspace, withLedger } from "../session-record.ts";

const firstHash = "hash-1";
const secondHash = "hash-2";
const notice = "notice";
const sessionId = "session/1";
const worktree = "/worktrees/feature";

test("adding a new source raises the generation, adding a loaded one only updates its hash", () => {
  const once = addSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.read);
  const twice = addSources(once, [{ path: SourcePath.memory, hash: secondHash }], SourceOrigin.rule);
  assert.equal(once.generation, 1);
  assert.equal(twice.generation, 1);
  assert.deepEqual(twice.sources[SourcePath.memory], { origin: SourceOrigin.read, prompt: 0, hash: secondHash, reported: null });
});

test("a reported change keeps the version the agent read, until it reads the new one", () => {
  const read = addSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.read);
  const reported = markReported(read, [
    { path: SourcePath.memory, hash: secondHash },
    { path: SourcePath.loader, hash: secondHash },
  ]);
  assert.deepEqual(reported.sources, { [SourcePath.memory]: { origin: SourceOrigin.read, prompt: 0, hash: firstHash, reported: secondHash } });
  assert.equal(addSources(reported, [{ path: SourcePath.memory, hash: secondHash }], SourceOrigin.read).sources[SourcePath.memory]?.reported, null);
});

test("listing a source loads nothing, and loading a listed source moves it out of the list", () => {
  const listed = listSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.rule);
  assert.equal(listed.generation, 0);
  assert.equal(listed.sources[SourcePath.memory], undefined);
  const loaded = addSources(listed, [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.read);
  assert.equal(loaded.listed[SourcePath.memory], undefined);
  assert.equal(loaded.sources[SourcePath.memory]?.origin, SourceOrigin.read);
});

test("a working file is checked again after the generation grows", () => {
  const checked = markChecked(emptyLedger(), [WorkingFile.csharp]);
  assert.equal(needsRuleCheck(checked, WorkingFile.csharp), false);
  const grown = addSources(checked, [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.read);
  assert.equal(needsRuleCheck(grown, WorkingFile.csharp), true);
});

test("queued notices are taken once", () => {
  const taken = takePending(queueNotices(emptyLedger(), [notice]));
  assert.deepEqual(taken.notices, [notice]);
  assert.deepEqual(takePending(taken.ledger).notices, []);
});

test("a saved session loads back, and an unexpected file loads as nothing", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const loaded = addSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.startup);
    const listed = listSources(loaded, [{ path: SourcePath.directives, hash: secondHash }], SourceOrigin.startup);
    const pointed = recordPointers(listed, [{ path: SourcePath.csharpScope, files: [WorkingFile.csharp] }]);
    const ledger = withConditions(queueNotices(pointed, [notice]), csharpConditions);
    const file = ledgerFile(folder, sessionId, undefined);
    const session = withLedger(emptySession(worktree), worktree, ledger);
    saveSession(file, session);
    assert.deepEqual(loadSession(file), session);
    assert.equal(parseSession({ ...session, schemaVersion: session.schemaVersion + 1 }), undefined);
    assert.equal(parseSession({ ...session, workspaces: { [worktree]: { ...ledger, pointed: { [SourcePath.csharpScope]: [1] } } } }), undefined);
    assert.equal(loadSession(join(folder, notice)), undefined);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("ledgers untouched for the maximum age are pruned", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const file = ledgerFile(folder, sessionId, undefined);
    saveSession(file, emptySession());
    const old = new Date(Date.now() - (ledgerMaxAgeDays + 1) * millisecondsPerDay);
    utimesSync(file, old, old);
    pruneLedgers(folder, Date.now());
    assert.equal(loadSession(file), undefined);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("a ledger that can't be saved is dropped without an error, and leaves no temporary file", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const blocker = join(folder, notice);
    writeFileSync(blocker, "");
    assert.equal(saveSession(ledgerFile(join(blocker, sessionsFolder), sessionId, undefined), emptySession()), false);
    assert.equal(saveSession(ledgerFile(folder, sessionId, undefined), emptySession()), true);
    assert.deepEqual(
      readdirSync(folder).filter((name) => name.endsWith(temporarySuffix)),
      [],
    );
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("a temporary file left by a stopped save is pruned with the old ledgers", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const leftover = `${ledgerFile(folder, sessionId, undefined)}.1${temporarySuffix}`;
    writeFileSync(leftover, "");
    const old = new Date(Date.now() - (ledgerMaxAgeDays + 1) * millisecondsPerDay);
    utimesSync(leftover, old, old);
    pruneLedgers(folder, Date.now());
    assert.deepEqual(readdirSync(folder), []);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("the ledger folder comes from the first plugin data variable the harness sets", () => {
  assert.equal(ledgerFolder({}), undefined);
  assert.equal(ledgerFolder({ CLAUDE_PLUGIN_DATA: tmpdir() }), join(tmpdir(), sessionsFolder));
});

test("emptying a conversation forgets what it read in every workspace except the one that gets its context back", () => {
  const session = [workspaceDirectory, worktree].reduce((record, directory) => withLedger(record, directory, emptyLedger()), emptySession());
  const kept = onlyWorkspace(session, worktree);
  assert.equal(ledgerFor(kept, workspaceDirectory), undefined);
  assert.deepEqual(ledgerFor(kept, worktree), emptyLedger());
  assert.deepEqual(onlyWorkspace(session, undefined).workspaces, {});
});
