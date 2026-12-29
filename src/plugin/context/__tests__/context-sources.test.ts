import assert from "node:assert/strict";
import { test } from "node:test";
import { CliStatus } from "../cli-result.ts";
import { contextCommandName, parseContextResult } from "../context-result.ts";
import { agentsFile, claudeImports, nativelyLoadedPaths, readsInstructionFiles } from "../native-sources.ts";
import { isSafeCliArgument } from "../open-forge-cli.ts";
import { Harness } from "../../harness.ts";
import { windowsPlatform } from "../../workspace-path.ts";
import { csharpPattern, SourcePath, WorkingFile } from "../../__tests__/memory-workspace.ts";

const contextResult = (command: string, status: string = CliStatus.incomplete): string =>
  JSON.stringify({
    command,
    status,
    data: {
      sources: [
        {
          path: SourcePath.agents,
          parts: [
            { part: "frontmatter", state: "absent" },
            { part: "body", text: SourcePath.agents },
          ],
        },
      ],
    },
  });

test("a context result yields its sources, skipping parts a source doesn't have", () => {
  assert.deepEqual(parseContextResult(contextResult(contextCommandName))?.sources, [{ path: SourcePath.agents, text: SourcePath.agents, matchingPaths: [], includedBecause: [] }]);
  assert.equal(parseContextResult(contextResult(`${contextCommandName}-other`)), undefined);
  assert.equal(parseContextResult(contextResult(contextCommandName).slice(1)), undefined);
});

test("a standard-detail source carries the working files its applyTo chain matched and why it was included", () => {
  const reason = `#LoadNow from ${SourcePath.csharpScope}`;
  const source = {
    path: SourcePath.csharpRules,
    includedBecause: [reason],
    applicability: { state: "matched", conditions: [], matchingPaths: [WorkingFile.csharp] },
    parts: [{ part: "body", text: SourcePath.csharpRules }],
  };
  const stdout = JSON.stringify({ command: contextCommandName, status: CliStatus.completed, data: { sources: [source] } });
  assert.deepEqual(parseContextResult(stdout)?.sources, [
    { path: SourcePath.csharpRules, text: SourcePath.csharpRules, matchingPaths: [WorkingFile.csharp], includedBecause: [reason] },
  ]);
});

test("a startup result carries the conditions still waiting for a working file", () => {
  const pending = { source: SourcePath.csharpScope, patterns: [csharpPattern] };
  const stdout = JSON.stringify({ command: contextCommandName, status: CliStatus.incomplete, data: { sources: [], pendingConditions: [pending, { source: SourcePath.memory }] } });
  assert.deepEqual(parseContextResult(stdout), { sources: [], pendingConditions: [pending], onDemandMatches: [] });
});

test("a context request the CLI refused yields nothing, even with an empty source list", () => {
  const refused = JSON.stringify({ command: contextCommandName, status: CliStatus.invalidInput, data: { sources: [] } });
  assert.equal(parseContextResult(refused), undefined);
  for (const status of [CliStatus.failed, CliStatus.blocked, CliStatus.cancelled]) {
    assert.equal(parseContextResult(contextResult(contextCommandName, status)), undefined, status);
  }
});

test("Claude Code loads what CLAUDE.md imports with standalone @ lines, Codex and Copilot load AGENTS.md", () => {
  const bridge = [`@${SourcePath.agents}`, `@./${SourcePath.loader}`, `Mentions @someone inline.`].join("\n");
  assert.deepEqual(claudeImports(bridge), [SourcePath.agents, SourcePath.loader]);
  assert.equal(nativelyLoadedPaths(Harness.claude, undefined).size, 0);
  assert.deepEqual([...nativelyLoadedPaths(Harness.claude, bridge)], [SourcePath.agents, SourcePath.loader]);
  assert.deepEqual([...nativelyLoadedPaths(Harness.codex, bridge)], [agentsFile]);
});

test("only Claude Code's Explore and Plan agents start without the project's instruction files", () => {
  assert.deepEqual(
    [undefined, "general-purpose", "Explore", "Plan"].map((subagentType) => readsInstructionFiles(Harness.claude, subagentType)),
    [true, true, false, false],
  );
  assert.ok(readsInstructionFiles(Harness.codex, "Explore"));
});

test("on Windows, CLI arguments are limited to characters its shell reads literally inside double quotes", () => {
  for (const safe of [WorkingFile.csharp, "app/[slug]/(group)/page.tsx", "routes/$id.tsx", "docs/Übersicht, v2 #1 (it's ok).md", "src/a=b~c{d}.ts"]) {
    assert.ok(isSafeCliArgument(safe, windowsPlatform), safe);
  }
  for (const unsafe of ['a"b', "a&b", "%PATH%", "a`b", "a!b", "a^b", "a\\b", "a;b", "a|b", "a<b", "a>b", "a*b", "a\nb", ""]) {
    assert.equal(isSafeCliArgument(unsafe, windowsPlatform), false, unsafe);
  }
});

test("without a shell, every file name reaches the CLI, except one with control characters", () => {
  for (const name of ["routes/$id.tsx", "src/a&b.ts", "docs/100%.md", "notes/what now?.md"]) {
    assert.ok(isSafeCliArgument(name, "linux"), name);
  }
  assert.equal(isSafeCliArgument("a\nb", "linux"), false);
});
