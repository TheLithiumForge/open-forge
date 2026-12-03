import assert from "node:assert/strict";
import { mkdtempSync, readdirSync, rmSync, utimesSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import { csharpConditions, SourcePath, WorkingFile } from "../../__tests__/memory-workspace.ts";
import { addSources, emptyLedger, listSources, queueNotices, SourceOrigin, takePending, updateHashes } from "../ledger.ts";
import { recordPointers } from "../pointers.ts";
import { markChecked, needsRuleCheck, withConditions } from "../rule-checks.ts";
import { parseLedger } from "../ledger-file.ts";
import { ledgerFile, ledgerFolder, ledgerMaxAgeDays, loadLedger, millisecondsPerDay, pruneLedgers, saveLedger, sessionsFolder, temporarySuffix } from "../ledger-store.ts";

const firstHash = "hash-1";
const secondHash = "hash-2";
const notice = "notice";
const sessionId = "session/1";

test("adding a new source raises the generation, adding a loaded one only updates its hash", () => {
  const once = addSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.read);
  const twice = addSources(once, [{ path: SourcePath.memory, hash: secondHash }], SourceOrigin.rule);
  assert.equal(once.generation, 1);
  assert.equal(twice.generation, 1);
  assert.deepEqual(twice.sources[SourcePath.memory], { origin: SourceOrigin.read, prompt: 0, hash: secondHash });
  assert.equal(updateHashes(twice, [{ path: SourcePath.loader, hash: firstHash }]).sources[SourcePath.loader], undefined);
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

test("a saved ledger loads back, and an unexpected file loads as nothing", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const loaded = addSources(emptyLedger(), [{ path: SourcePath.memory, hash: firstHash }], SourceOrigin.startup);
    const listed = listSources(loaded, [{ path: SourcePath.directives, hash: secondHash }], SourceOrigin.startup);
    const pointed = recordPointers(listed, [{ path: SourcePath.csharpScope, files: [WorkingFile.csharp] }]);
    const ledger = withConditions(queueNotices(pointed, [notice]), csharpConditions);
    const file = ledgerFile(folder, sessionId, undefined);
    saveLedger(file, ledger);
    assert.deepEqual(loadLedger(file), ledger);
    assert.equal(parseLedger({ ...ledger, schemaVersion: ledger.schemaVersion + 1 }), undefined);
    assert.equal(parseLedger({ ...ledger, pointed: { [SourcePath.csharpScope]: [1] } }), undefined);
    assert.equal(loadLedger(join(folder, notice)), undefined);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("ledgers untouched for the maximum age are pruned", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const file = ledgerFile(folder, sessionId, undefined);
    saveLedger(file, emptyLedger());
    const old = new Date(Date.now() - (ledgerMaxAgeDays + 1) * millisecondsPerDay);
    utimesSync(file, old, old);
    pruneLedgers(folder, Date.now());
    assert.equal(loadLedger(file), undefined);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
});

test("a ledger that can't be saved is dropped without an error, and leaves no temporary file", () => {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-ledger-"));
  try {
    const blocker = join(folder, notice);
    writeFileSync(blocker, "");
    assert.equal(saveLedger(ledgerFile(join(blocker, sessionsFolder), sessionId, undefined), emptyLedger()), false);
    assert.equal(saveLedger(ledgerFile(folder, sessionId, undefined), emptyLedger()), true);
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
