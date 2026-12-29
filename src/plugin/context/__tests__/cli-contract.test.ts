import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { join } from "node:path";
import { test } from "node:test";
import { parseConditionedSources } from "../applicability.ts";
import { parseContextResult, parseRefusedPaths } from "../context-result.ts";
import { parseIndexPlan } from "../index-plan.ts";

/**
 * The CLI's own tests keep its real output in snapshot files. Reading them here
 * means a change of that output that the plugin can't read fails this test,
 * not the next session of someone who uses both.
 */
const commands = join(import.meta.dirname, "..", "..", "..", "cli", "tests", "integration", "OpenForge.Cli.IntegrationTests", "Commands");

function cliOutput(command: string, ...path: readonly string[]): string {
  return readFileSync(join(commands, command, "__snapshots__", ...path), "utf8");
}

test("the plugin reads what the CLI prints for the startup set and the rules that wait for a file", () => {
  const output = cliOutput("Context", "ContextApplyToIntegrationTests", "PendingStartupConditionRendersAtEveryDetail", "pending-startup.json.standard.txt");
  const result = parseContextResult(output);
  assert.deepEqual(
    result?.sources.slice(0, 2).map((source) => source.path),
    ["AGENTS.md", ".agents/loader.md"],
  );
  assert.ok(result?.sources.every((source) => source.text !== ""));
  assert.ok((result?.pendingConditions.length ?? 0) > 0);
});

test("the plugin reads which selected source the CLI refuses, so it can ask again without it", () => {
  const output = cliOutput("Context", "ContextBeforeOutputSnapshotTests", "Selection", "unknown-source.json.standard.txt");
  assert.equal(parseContextResult(output), undefined);
  assert.deepEqual(parseRefusedPaths(output), ["missing/source"]);
});

test("the plugin reads the on-demand sources the CLI names for a file", () => {
  const output = cliOutput("Context", "ContextOnDemandMatchIntegrationTests", "OnDemandMatchesRenderAtEveryDetail", "visible.json.standard.txt");
  assert.deepEqual(
    parseContextResult(output)?.onDemandMatches.map((match) => match.matchingPaths),
    [["src/Game/Board.cs"]],
  );
});

test("the plugin reads which sources wait for a file from Find, and what Index would change", () => {
  const inventory = parseConditionedSources(cliOutput("Find", "FindBeforeOutputSnapshotTests", "Outside_False", "outside-inventory.json.standard.txt"));
  assert.ok(inventory !== undefined && inventory.length > 0 && inventory.every((source) => source.conditions.length > 0));
  const plan = parseIndexPlan(cliOutput("Index", "IndexBeforeOutputSnapshotTests", "GeneratedEntries_dry-run-one-stale", "dry-run-one-stale.json.standard.txt"));
  assert.deepEqual(plan, [".agents/loader.md", ".agents/root/_root.md"]);
});
