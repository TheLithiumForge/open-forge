import assert from "node:assert/strict";
import { test } from "node:test";
import { SourcePath } from "../../__tests__/memory-workspace.ts";
import { CliStatus } from "../cli-result.ts";
import { indexCommandName, parseIndexPlan } from "../index-plan.ts";

const plan = (command: string, data: unknown, status: string = CliStatus.completed): string => JSON.stringify({ command, status, data });

test("an Index dry run yields every path it would change, once each", () => {
  const data = {
    changes: [{ path: SourcePath.directives }, { path: SourcePath.memory }],
    metadata: [{ path: SourcePath.directives }],
    entrypoints: [{ path: SourcePath.csharpScope }],
  };
  assert.deepEqual(parseIndexPlan(plan(indexCommandName, data)), [SourcePath.directives, SourcePath.memory, SourcePath.csharpScope]);
});

test("a current workspace yields no paths, and other output yields nothing", () => {
  assert.deepEqual(parseIndexPlan(plan(indexCommandName, { changes: [], metadata: [], entrypoints: [] })), []);
  assert.equal(parseIndexPlan(plan(`${indexCommandName}-other`, {})), undefined);
  assert.equal(parseIndexPlan(""), undefined);
  assert.equal(parseIndexPlan(plan(indexCommandName, { changes: [] }, CliStatus.failed)), undefined);
});
