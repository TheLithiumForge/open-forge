import assert from "node:assert/strict";
import { test } from "node:test";
import { memoryWorkspace, messageOf, SourcePath, startupPaths, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { SourceOrigin, type Ledger } from "../../ledger/ledger.ts";
import { changedNotice, compactionInstructions, goneNotice, parentSourcesNotice, staleNavigationNotice } from "../../notices/notice-text.ts";
import { SessionSource, startSession } from "../session-start.ts";
import { checkNavigation, prepareCompaction, submitPrompt } from "../prompt.ts";
import { startSubagent } from "../subagent.ts";
import { checkRules } from "../rule-check.ts";
import { recordToolEffects } from "../tool-use.ts";
import type { Workspace } from "../workspace.ts";
import { noEffects, toolEffects } from "../tool-paths.ts";

const rulesForCsharp = () => [SourcePath.csharpScope, SourcePath.csharpRules];
const markdownPattern = "**/*.md";

function started(workspace: Workspace): Ledger {
  return startSession(workspace, SessionSource.startup, undefined).ledger;
}

test("a prompt reports a changed source once and drops a deleted one", () => {
  const workspace = memoryWorkspace();
  const ledger = started(workspace);
  workspace.files.set(SourcePath.directives, `${SourcePath.directives} revised`);
  workspace.files.delete(SourcePath.memory);
  const first = submitPrompt(workspace, ledger);
  assert.deepEqual(first.notices, [changedNotice([SourcePath.directives]), goneNotice([SourcePath.memory])]);
  assert.equal(first.ledger.sources[SourcePath.memory], undefined);
  assert.deepEqual(submitPrompt(workspace, first.ledger).notices, []);
});

test("a read through a tool is recorded with the read origin", () => {
  const workspace = memoryWorkspace();
  const response = workspace.files.get(SourcePath.decision) ?? "";
  const read = toolEffects({ name: "Read", input: { file_path: `${workspaceDirectory}/${SourcePath.decision}` }, response }, workspace);
  const ledger = recordToolEffects(workspace, started(workspace), read);
  assert.equal(ledger.sources[SourcePath.decision]?.origin, SourceOrigin.read);
});

test("editing a source the agent hasn't read in full doesn't count as reading it", () => {
  const workspace = memoryWorkspace();
  const edit = toolEffects({ name: "Edit", input: { file_path: SourcePath.decision }, response: "" }, workspace);
  assert.equal(recordToolEffects(workspace, started(workspace), edit).sources[SourcePath.decision], undefined);
  const text = "# Choice\n\nWe keep the first one.\n";
  workspace.files.set(SourcePath.decision, text);
  const write = toolEffects({ name: "Write", input: { file_path: SourcePath.decision, content: text }, response: "" }, workspace);
  assert.equal(recordToolEffects(workspace, started(workspace), write).sources[SourcePath.decision]?.origin, SourceOrigin.read);
});

test("applyTo rules for an edited file are delivered once and recorded with the rule origin", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp });
  const first = checkRules(workspace, started(workspace), [WorkingFile.csharp], []);
  assert.deepEqual(
    [SourcePath.csharpScope, SourcePath.csharpRules].map((path) => first.ledger.sources[path]?.origin),
    [SourceOrigin.rule, SourceOrigin.rule],
  );
  assert.equal(first.sources.length, 1);
  assert.deepEqual(messageOf(checkRules(workspace, first.ledger, [WorkingFile.csharp], [])), []);
});

test("an edit to a source checks the rules for its Markdown file", () => {
  const writingRules = SourcePath.pythonRules;
  const workspace = memoryWorkspace({ rules: () => [writingRules], conditions: [{ path: writingRules, conditions: [[markdownPattern]] }] });
  const edit = toolEffects({ name: "Edit", input: { file_path: SourcePath.decision }, response: "" }, workspace);
  const result = checkRules(workspace, recordToolEffects(workspace, started(workspace), edit), edit.workingFiles, edit.readFiles);
  assert.deepEqual(workspace.requests.at(-1)?.workingFiles, [SourcePath.decision]);
  assert.equal(result.ledger.sources[writingRules]?.origin, SourceOrigin.rule);
});

test("the rule check passes only loaded entrypoints from the task, since the CLI adds the startup set", () => {
  const workspace = memoryWorkspace({ rules: () => [] });
  const withScope = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [SourcePath.csharpScope, SourcePath.decision], editedSources: [] });
  checkRules(workspace, withScope, [WorkingFile.csharp], []);
  assert.deepEqual(workspace.requests.at(-1)?.sources, [SourcePath.csharpScope]);
});

test("a file whose name can't be passed to the CLI is never checked", () => {
  const workspace = memoryWorkspace({ rules: rulesForCsharp });
  assert.deepEqual(checkRules(workspace, started(workspace), [`${WorkingFile.csharp}\n`], []).notices, []);
  assert.equal(workspace.requests.length, 0);
});

test("a subagent gets the startup set and the paths of the parent's task sources", () => {
  const workspace = memoryWorkspace();
  const parent = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [SourcePath.decision], editedSources: [] });
  const result = startSubagent(workspace, parent);
  assert.deepEqual(Object.keys(result.ledger.sources), startupPaths);
  assert.equal(result.notices.at(-1), parentSourcesNotice([SourcePath.decision]));
});

test("after the agent edits a source, the next prompt reports navigation Index would change, once", () => {
  const workspace = memoryWorkspace({ indexPlan: [SourcePath.directives] });
  const edited = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [], editedSources: [SourcePath.csharpRules] });
  const first = submitPrompt(workspace, edited);
  assert.deepEqual(first.notices, [staleNavigationNotice([SourcePath.directives])]);
  assert.deepEqual(checkNavigation(workspace, first.ledger).notices, []);
});

test("when the Index dry run fails, the navigation check stays pending for the next prompt", () => {
  const workspace = memoryWorkspace({ indexPlanUnavailable: true });
  const edited = recordToolEffects(workspace, started(workspace), { ...noEffects, editedSources: [SourcePath.csharpRules] });
  assert.equal(submitPrompt(workspace, edited).ledger.sourcesEdited, true);
});

test("without source edits, the navigation check doesn't run", () => {
  const workspace = memoryWorkspace({ indexPlan: [SourcePath.directives] });
  assert.deepEqual(submitPrompt(workspace, started(workspace)).notices, []);
});

test("compaction instructions name the sources the task loaded beyond startup", () => {
  const workspace = memoryWorkspace();
  const ledger = recordToolEffects(workspace, started(workspace), { ...noEffects, readSources: [SourcePath.decision], editedSources: [] });
  assert.deepEqual(prepareCompaction(ledger).notices, [compactionInstructions([SourcePath.decision])]);
});
