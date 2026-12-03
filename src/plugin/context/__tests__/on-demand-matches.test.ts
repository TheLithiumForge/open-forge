import assert from "node:assert/strict";
import { test } from "node:test";
import { CliStatus } from "../cli-result.ts";
import { contextCommandName, parseContextResult } from "../context-result.ts";
import { onDemandMatchesField, type OnDemandMatch } from "../on-demand-matches.ts";
import { csharpScopeMatch, SourcePath, WorkingFile } from "../../__tests__/memory-workspace.ts";

/** A context result whose data carries `extra` beside an empty source list. */
const contextResult = (extra: Record<string, unknown>): string => JSON.stringify({ command: contextCommandName, status: CliStatus.completed, data: { sources: [], ...extra } });

const scopeMatch: OnDemandMatch = csharpScopeMatch([WorkingFile.csharp]);

test("a context result carries the on-demand sources that match a working file", () => {
  const standard = { ...scopeMatch, exposedBy: SourcePath.directives, tags: [], conditions: [] };
  assert.deepEqual(parseContextResult(contextResult({ [onDemandMatchesField]: [standard] }))?.onDemandMatches, [scopeMatch]);
});

test("a CLI without the on-demand field yields no pointers and still answers", () => {
  assert.deepEqual(parseContextResult(contextResult({})), { sources: [], pendingConditions: [], onDemandMatches: [] });
  assert.deepEqual(parseContextResult(contextResult({ [onDemandMatchesField]: {} }))?.onDemandMatches, []);
});

test("malformed on-demand items are skipped and the well-formed ones kept", () => {
  const malformed = [
    null,
    SourcePath.csharpScope,
    { ...scopeMatch, path: 1 },
    { ...scopeMatch, description: undefined },
    { ...scopeMatch, id: undefined },
    { ...scopeMatch, matchingPaths: [WorkingFile.csharp, 1] },
    { ...scopeMatch, matchingPaths: [] },
  ];
  assert.deepEqual(parseContextResult(contextResult({ [onDemandMatchesField]: [...malformed, scopeMatch] }))?.onDemandMatches, [scopeMatch]);
});
