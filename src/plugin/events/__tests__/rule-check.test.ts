import assert from "node:assert/strict";
import { test } from "node:test";
import { csharpConditions, memoryWorkspace, pythonConditions, SourcePath, WorkingFile } from "../../__tests__/memory-workspace.ts";
import type { ResolvedSource } from "../../context/context-result.ts";
import { SourceOrigin, type Ledger } from "../../ledger/ledger.ts";
import { readRuleIntroduction, ruleIntroduction } from "../../notices/notice-text.ts";
import { packSources } from "../../notices/pack-sources.ts";
import { submitPrompt } from "../prompt.ts";
import { checkRules, maxReadFiles } from "../rule-check.ts";
import { SessionSource, startSession } from "../session-start.ts";
import { noEffects } from "../tool-paths.ts";
import { recordToolEffects } from "../tool-use.ts";
import { readSources, type Workspace } from "../workspace.ts";

const csharpRules = [SourcePath.csharpScope, SourcePath.csharpRules];
const rulesForCsharp = () => csharpRules;
const textPattern = "**/*.txt";
/** Room for a rule notice's introduction and a list of paths, but not for a rule's body. */
const pathListBudget = 600;
const oversizedRule = "x".repeat(pathListBudget);

/** Sources as the CLI returns them when their applyTo chains match `files`. */
function matched(workspace: Workspace, paths: readonly string[], files: readonly string[]): ResolvedSource[] {
  return readSources(workspace, paths).map((source) => ({ ...source, matchingPaths: files, includedBecause: [] }));
}

function started(workspace: Workspace): Ledger {
  return startSession(workspace, SessionSource.startup, undefined).ledger;
}

test("reading a working file delivers its applyTo rules before any edit", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions });
  const result = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  const rules = matched(workspace, csharpRules, [WorkingFile.csharp]);
  const expected = packSources(readRuleIntroduction(rules), rules, workspace.budget).text;
  assert.deepEqual(result.notices, [expected]);
  assert.equal(result.ledger.sources[SourcePath.csharpRules]?.origin, SourceOrigin.rule);
});

test("an edit of files with different rules names each rule with the files it applies to", () => {
  const conditions = [...csharpConditions, ...pythonConditions];
  const workspace = memoryWorkspace({ rules: () => [...csharpRules, SourcePath.pythonRules], conditions });
  const result = checkRules(workspace, started(workspace), [WorkingFile.csharp, WorkingFile.python], []);
  const rules = [...matched(workspace, csharpRules, [WorkingFile.csharp]), ...matched(workspace, [SourcePath.pythonRules], [WorkingFile.python])];
  assert.deepEqual(result.notices, [packSources(ruleIntroduction(rules), rules, workspace.budget).text]);
});

test("a read that no unloaded condition could match never runs the CLI check", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions });
  const result = checkRules(workspace, started(workspace), [], [WorkingFile.readme]);
  assert.deepEqual(result.notices, []);
  assert.equal(workspace.requests.length, 0);
});

test("once a file's rules are loaded, another matching file skips the CLI check", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions });
  const first = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  const second = checkRules(workspace, first.ledger, [WorkingFile.otherCsharp], []);
  assert.deepEqual(second.notices, []);
  assert.equal(workspace.requests.length, 1);
});

test("conditions are read once per session and again after the agent edits a source", () => {
  const workspace = memoryWorkspace({ conditions: csharpConditions });
  const first = checkRules(workspace, started(workspace), [], [WorkingFile.readme]);
  checkRules(workspace, first.ledger, [], [WorkingFile.csharp]);
  assert.equal(workspace.conditionReads.count, 1);
  const edited = recordToolEffects(workspace, first.ledger, { ...noEffects, editedSources: [SourcePath.csharpRules] });
  checkRules(workspace, edited, [], [WorkingFile.csharp]);
  assert.equal(workspace.conditionReads.count, 2);
});

test("a file is checked again after a rule changed, also when someone else changed it", () => {
  const conditions = [...pythonConditions];
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions });
  const before = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  assert.deepEqual(before.notices, []);
  conditions.push(...csharpConditions);
  workspace.files.set(SourcePath.directives, `${SourcePath.directives} revised`);
  const prompt = submitPrompt(workspace, before.ledger);
  assert.equal(checkRules(workspace, prompt.ledger, [], [WorkingFile.csharp]).notices.length, 1);
});

test("without known conditions, edited files are still checked and reads are skipped", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp });
  assert.deepEqual(checkRules(workspace, started(workspace), [], [WorkingFile.csharp]).notices, []);
  assert.equal(workspace.requests.length, 0);
  assert.equal(checkRules(workspace, started(workspace), [WorkingFile.csharp], []).notices.length, 1);
});

test("a read that Find couldn't answer stays unchecked, so a later edit of the file asks the CLI", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp });
  const read = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  assert.equal(workspace.requests.length, 0);
  const edited = checkRules(workspace, read.ledger, [WorkingFile.csharp], []);
  assert.equal(workspace.requests.length, 1);
  assert.equal(edited.notices.length, 1);
});

test("a failed context lookup leaves the file unchecked", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions });
  const failing: Workspace = { ...workspace, readContext: () => undefined };
  const failed = checkRules(failing, started(workspace), [WorkingFile.csharp], []);
  assert.equal(checkRules(workspace, failed.ledger, [WorkingFile.csharp], []).notices.length, 1);
});

test("a rule listed only by path is listed, not loaded, and goes out again only after it changes", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions, budget: pathListBudget });
  csharpRules.forEach((path) => workspace.files.set(path, oversizedRule));
  const first = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  assert.equal(first.notices.length, 1);
  assert.deepEqual(
    csharpRules.map((path) => [first.ledger.sources[path], first.ledger.listed[path]?.origin]),
    csharpRules.map(() => [undefined, SourceOrigin.rule]),
  );
  assert.deepEqual(checkRules(workspace, first.ledger, [], [WorkingFile.otherCsharp]).notices, []);
  assert.equal(workspace.requests.length, 1);
  workspace.files.set(SourcePath.csharpRules, `${oversizedRule} revised`);
  const prompted = submitPrompt(workspace, first.ledger).ledger;
  assert.equal(checkRules(workspace, prompted, [], [WorkingFile.csharp]).notices.length, 1);
});

test("after a startup set too large for one message, repeated reads of a conditioned file deliver only its rules, once", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions, budget: pathListBudget * 2 });
  const listedStartup = [SourcePath.directives, SourcePath.memory];
  listedStartup.forEach((path) => workspace.files.set(path, oversizedRule.repeat(2)));
  const ledger = started(workspace);
  assert.deepEqual(
    listedStartup.map((path) => ledger.listed[path]?.origin),
    listedStartup.map(() => SourceOrigin.startup),
  );
  const first = checkRules(workspace, ledger, [], [WorkingFile.csharp]);
  const rules = matched(workspace, csharpRules, [WorkingFile.csharp]);
  assert.deepEqual(first.notices, [packSources(readRuleIntroduction(rules), rules, workspace.budget).text]);
  const second = checkRules(workspace, first.ledger, [], [WorkingFile.csharp]);
  const third = checkRules(workspace, second.ledger, [], [WorkingFile.csharp]);
  assert.deepEqual([second.notices, third.notices], [[], []]);
  assert.equal(workspace.requests.length, 1);
});

test("a named file that doesn't exist is never checked", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp, conditions: csharpConditions });
  workspace.files.delete(WorkingFile.csharp);
  assert.deepEqual(checkRules(workspace, started(workspace), [], [WorkingFile.csharp]).notices, []);
  assert.equal(workspace.requests.length, 0);
});

test("only the first existing files a shell command names are checked", () => {
  const workspace = memoryWorkspace({ rules: () => [], conditions: [{ path: SourcePath.csharpRules, conditions: [[textPattern]] }] });
  const named = Array.from({ length: maxReadFiles + 1 }, (_, index) => `notes/${String(index)}.txt`);
  named.forEach((path) => workspace.files.set(path, path));
  checkRules(workspace, started(workspace), [], ["missing.txt", ...named]);
  assert.deepEqual(workspace.requests.at(-1)?.workingFiles, named.slice(0, maxReadFiles));
});

test("a loaded entrypoint that no longer exists is left out of the CLI check", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp });
  const withScope = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [SourcePath.csharpScope] });
  workspace.files.delete(SourcePath.csharpScope);
  checkRules(workspace, withScope, [WorkingFile.csharp], []);
  assert.deepEqual(workspace.requests.at(-1)?.sources, []);
});

test("reading a loaded source again with the same content counts as a reread", () => {
  const workspace = memoryWorkspace();
  const read = { ...noEffects, readSources: [SourcePath.decision] };
  const once = recordToolEffects(workspace, started(workspace), read);
  const twice = recordToolEffects(workspace, once, read);
  assert.deepEqual([once.rereads, twice.rereads], [0, 1]);
  workspace.files.set(SourcePath.decision, `${SourcePath.decision} revised`);
  assert.equal(recordToolEffects(workspace, twice, read).rereads, twice.rereads);
});
