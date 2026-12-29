import assert from "node:assert/strict";
import { test } from "node:test";
import { csharpConditions, csharpPattern, SourcePath, WorkingFile } from "../../__tests__/memory-workspace.ts";
import { findCommandName, parseConditionedSources, pendingState } from "../applicability.ts";
import { CliStatus } from "../cli-result.ts";
import { candidateSources, couldMatch } from "../pattern-prefilter.ts";

const unconditionedState = "unconditioned";
const folderPattern = "src/**";
const exactPattern = "package.json";
const classPattern = "src/[A-Z]*.cs";
const bracePattern = "src/*.{cs,ts}";
/** A character outside the basic plane takes two UTF-16 units, which the pattern's cut points must count. */
const emojiPattern = "docs/😀/**/*.md";
const emojiFile = "docs/😀/guide/intro.md";

const result = (command: string, matches: unknown[], status: string = CliStatus.completed): string => JSON.stringify({ command, status, data: { matches } });
const match = (path: string, state: string, patterns: readonly string[][]) => ({
  path,
  applicability: { state, conditions: patterns.map((list) => ({ source: path, patterns: list })), matchingPaths: [] },
});

test("Find's standard result yields each pending source with its condition chain", () => {
  const matches = [match(SourcePath.csharpRules, pendingState, [[folderPattern], [csharpPattern]]), match(SourcePath.memory, unconditionedState, []), { path: SourcePath.loader }];
  assert.deepEqual(parseConditionedSources(result(findCommandName, matches)), [{ path: SourcePath.csharpRules, conditions: [[folderPattern], [csharpPattern]] }]);
  assert.equal(parseConditionedSources(result(`${findCommandName}-other`, matches)), undefined);
  assert.equal(parseConditionedSources(""), undefined);
});

test("a failed Find yields no inventory rather than an empty one", () => {
  assert.equal(parseConditionedSources(result(findCommandName, [], CliStatus.failed)), undefined);
  assert.deepEqual(parseConditionedSources(result(findCommandName, [], CliStatus.completedWithWarnings)), []);
});

test("a pattern could match a file only when its literal start and end fit", () => {
  assert.equal(couldMatch(csharpPattern, WorkingFile.csharp), true);
  assert.equal(couldMatch(csharpPattern, WorkingFile.csharp.split("/").at(-1) ?? ""), true);
  assert.equal(couldMatch(csharpPattern, WorkingFile.readme), false);
  assert.equal(couldMatch(folderPattern, WorkingFile.csharp), true);
  assert.equal(couldMatch(folderPattern, WorkingFile.readme), false);
  assert.equal(couldMatch(exactPattern, exactPattern), true);
  assert.equal(couldMatch(exactPattern, WorkingFile.readme), false);
  assert.equal(couldMatch(classPattern, WorkingFile.csharp), true);
  assert.equal(couldMatch(bracePattern, WorkingFile.readme), false);
  assert.equal(couldMatch(emojiPattern, emojiFile), true);
});

test("a pattern could match a file whose letters differ only in case", () => {
  assert.equal(couldMatch(csharpPattern, WorkingFile.csharp.toUpperCase()), true);
  assert.equal(couldMatch(folderPattern.toUpperCase(), WorkingFile.csharp), true);
  assert.equal(couldMatch(exactPattern, exactPattern.toUpperCase()), true);
  assert.equal(couldMatch(exactPattern, WorkingFile.readme.toLowerCase()), false);
});

test("a source is a candidate only when every condition in its chain could match", () => {
  const chained = [{ path: SourcePath.csharpRules, conditions: [[exactPattern], [csharpPattern]] }];
  assert.deepEqual(candidateSources(chained, WorkingFile.csharp), []);
  assert.deepEqual(candidateSources(csharpConditions, WorkingFile.csharp), csharpConditions);
});

test("Unicode case variants reach the CLI for exact paths and glob patterns", () => {
  // .NET's ordinal case-insensitive matcher treats capital and final sigma as equal.
  assert.equal(couldMatch("docs/Σ.md", "docs/ς.md"), true);
  assert.equal(couldMatch("docs/Σ*.md", "docs/ςheet.md"), true);
});
