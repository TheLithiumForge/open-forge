import assert from "node:assert/strict";
import { test } from "node:test";
import { csharpScopeMatch, memoryWorkspace, messageOf, pythonConditions, SourcePath, untaggedCsharpScope, WorkingFile } from "../../__tests__/memory-workspace.ts";
import type { ResolvedSource } from "../../context/context-result.ts";
import type { OnDemandMatch } from "../../context/on-demand-matches.ts";
import { listSources, SourceOrigin, type Ledger } from "../../ledger/ledger.ts";
import { budgetBeside } from "../../notices/fit-notices.ts";
import { onDemandNotice, ruleIntroduction } from "../../notices/notice-text.ts";
import { packSources } from "../../notices/pack-sources.ts";
import { checkRules } from "../rule-check.ts";
import { SessionSource, startSession } from "../session-start.ts";
import { noEffects } from "../tool-paths.ts";
import { recordToolEffects } from "../tool-use.ts";
import { hashSources, readSources, type Workspace } from "../workspace.ts";

function started(workspace: Workspace): Ledger {
  return startSession(workspace, SessionSource.startup, undefined).ledger;
}

/** The notice that points at the C# scope for `files`. */
function scopePointer(files: readonly string[]): string {
  const match = csharpScopeMatch(files);
  return onDemandNotice([{ path: match.path, description: match.description, files }]);
}

/** A CLI that reports the C# scope as on demand for every request, whatever the session selected. */
const alwaysPointing = { ...untaggedCsharpScope, onDemand: (): readonly OnDemandMatch[] => [csharpScopeMatch([WorkingFile.csharp])] };

test("reading a file that only an on-demand scope matches points at the scope without loading it", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  const result = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  assert.deepEqual(messageOf(result), [scopePointer([WorkingFile.csharp])]);
  assert.deepEqual(
    [result.ledger.sources[SourcePath.csharpScope], result.ledger.listed[SourcePath.csharpScope], result.ledger.pointed[SourcePath.csharpScope]],
    [undefined, undefined, [WorkingFile.csharp]],
  );
});

test("an edit of a file that only an on-demand scope matches points at the scope too", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  assert.deepEqual(messageOf(checkRules(workspace, started(workspace), [WorkingFile.csharp], [])), [scopePointer([WorkingFile.csharp])]);
});

test("a pointer-only file is checked once per generation and its pointer isn't repeated", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  const first = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  const again = checkRules(workspace, checkRules(workspace, first.ledger, [], [WorkingFile.csharp]).ledger, [], [WorkingFile.csharp]);
  assert.deepEqual([messageOf(again), workspace.requests.length], [[], 1]);
  const grown = recordToolEffects(workspace, again.ledger, { ...noEffects, readSources: [SourcePath.decision] });
  assert.deepEqual([messageOf(checkRules(workspace, grown, [], [WorkingFile.csharp])), workspace.requests.length], [[], 2]);
});

test("a pointer names only the matching files it didn't name before", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  const first = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]);
  const second = checkRules(workspace, first.ledger, [WorkingFile.csharp, WorkingFile.otherCsharp], []);
  assert.deepEqual(messageOf(second), [scopePointer([WorkingFile.otherCsharp])]);
  assert.deepEqual(second.ledger.pointed[SourcePath.csharpScope], [WorkingFile.csharp, WorkingFile.otherCsharp]);
});

test("a source the session has loaded or listed gets no pointer", () => {
  const workspace = memoryWorkspace(alwaysPointing);
  const loaded = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [SourcePath.csharpScope] });
  const listed = listSources(started(workspace), hashSources(workspace, [SourcePath.csharpScope]), SourceOrigin.rule);
  for (const ledger of [loaded, listed]) {
    const result = checkRules(workspace, ledger, [WorkingFile.csharp], []);
    assert.equal(messageOf(result).includes(scopePointer([WorkingFile.csharp])), false);
    assert.equal(result.ledger.pointed[SourcePath.csharpScope], undefined);
  }
});

test("reading a pointed scope loads it, and the next check delivers its required rules", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  const pointed = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]).ledger;
  const read = recordToolEffects(workspace, pointed, { ...noEffects, readSources: [SourcePath.csharpScope] });
  assert.equal(read.sources[SourcePath.csharpScope]?.origin, SourceOrigin.read);
  const result = checkRules(workspace, read, [WorkingFile.csharp], []);
  assert.deepEqual(workspace.requests.at(-1)?.sources, [SourcePath.csharpScope]);
  const rules: ResolvedSource[] = readSources(workspace, [SourcePath.csharpRules]).map((source) => ({ ...source, matchingPaths: [WorkingFile.csharp], includedBecause: [] }));
  assert.deepEqual(messageOf(result), [packSources(ruleIntroduction(rules), rules, workspace.budget).text]);
  assert.equal(result.ledger.sources[SourcePath.csharpRules]?.origin, SourceOrigin.rule);
});

test("pointers follow the rule notice when a check adds rules too", () => {
  const workspace = memoryWorkspace({ ...untaggedCsharpScope, rules: () => [SourcePath.pythonRules], conditions: [...untaggedCsharpScope.conditions, ...pythonConditions] });
  const result = checkRules(workspace, started(workspace), [WorkingFile.csharp, WorkingFile.python], []);
  const rules: ResolvedSource[] = readSources(workspace, [SourcePath.pythonRules]).map((source) => ({ ...source, matchingPaths: [WorkingFile.python], includedBecause: [] }));
  const pointer = scopePointer([WorkingFile.csharp]);
  assert.deepEqual(messageOf(result), [packSources(ruleIntroduction(rules), rules, budgetBeside(workspace.budget, pointer)).text, pointer]);
});

test("compaction forgets pointers, so a later check points at the scope again", () => {
  const workspace = memoryWorkspace(untaggedCsharpScope);
  const pointed = checkRules(workspace, started(workspace), [], [WorkingFile.csharp]).ledger;
  const compacted = startSession(workspace, SessionSource.compact, pointed).ledger;
  assert.deepEqual(compacted.pointed, {});
  assert.deepEqual(messageOf(checkRules(workspace, compacted, [], [WorkingFile.csharp])), [scopePointer([WorkingFile.csharp])]);
});
