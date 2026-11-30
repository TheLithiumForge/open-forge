import assert from "node:assert/strict";
import { test } from "node:test";
import { CliStatus } from "../cli-result.ts";
import { contextCommandName, parseContextResult } from "../context-result.ts";
import { claudeImports, nativelyLoadedPaths, agentsFile } from "../native-sources.ts";
import { isSafeCliArgument } from "../open-forge-cli.ts";
import { isSourcePath, toWorkspacePath } from "../source-files.ts";
import { Harness } from "../../harness.ts";
import { csharpPattern, SourcePath, workspaceDirectory, WorkingFile } from "../../__tests__/memory-workspace.ts";

const dottedName = "..notes.md";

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
  assert.deepEqual([...nativelyLoadedPaths(Harness.codex, bridge)], [agentsFile]);
});

test("workspace paths are relative with forward slashes, and paths outside the workspace are rejected", () => {
  assert.equal(toWorkspacePath(workspaceDirectory, `${workspaceDirectory}/${WorkingFile.csharp}`), WorkingFile.csharp);
  assert.equal(toWorkspacePath(workspaceDirectory, `../${WorkingFile.csharp}`), undefined);
  assert.ok(isSourcePath(SourcePath.directives));
  assert.equal(isSourcePath(SourcePath.agents), false);
});

test("a relative path starts at the agent's folder, and a name that only begins with two dots stays inside", () => {
  const cwd = `${workspaceDirectory}/src`;
  assert.equal(toWorkspacePath(workspaceDirectory, WorkingFile.csharp.replace("src/", ""), cwd), WorkingFile.csharp);
  assert.equal(toWorkspacePath(workspaceDirectory, `../${WorkingFile.readme}`, cwd), WorkingFile.readme);
  assert.equal(toWorkspacePath(workspaceDirectory, `../../${WorkingFile.readme}`, cwd), undefined);
  assert.equal(toWorkspacePath(workspaceDirectory, dottedName), dottedName);
});

test("a Git Bash or WSL drive path names the same file as its Windows form", { skip: process.platform !== "win32" }, () => {
  const windowsWorkspace = "D:\\Projects\\shop";
  assert.equal(toWorkspacePath(windowsWorkspace, `/d/Projects/shop/${WorkingFile.csharp}`), WorkingFile.csharp);
  assert.equal(toWorkspacePath(windowsWorkspace, `/mnt/d/Projects/shop/${WorkingFile.csharp}`), WorkingFile.csharp);
  assert.equal(toWorkspacePath(windowsWorkspace, `/d/Projects/other/${WorkingFile.csharp}`), undefined);
});

test("CLI arguments are limited to characters both shells read literally inside double quotes", () => {
  for (const safe of [WorkingFile.csharp, "app/[slug]/(group)/page.tsx", "docs/Übersicht, v2 #1 (it's ok).md", "src/a=b~c{d}.ts"]) {
    assert.ok(isSafeCliArgument(safe), safe);
  }
  for (const unsafe of ['a"b', "a&b", "%PATH%", "$(id)", "a`b", "a!b", "a^b", "a\\b", "a;b", "a|b", "a<b", "a>b", "a*b", "a\nb", ""]) {
    assert.equal(isSafeCliArgument(unsafe), false, unsafe);
  }
});
