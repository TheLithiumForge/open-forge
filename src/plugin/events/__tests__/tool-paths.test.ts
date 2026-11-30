import assert from "node:assert/strict";
import { test } from "node:test";
import { SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { CliStatus } from "../../context/cli-result.ts";
import { noEffects, toolEffects, type ToolCall } from "../tool-paths.ts";

const call = (name: string, input: ToolCall["input"], response = ""): ToolCall => ({ name, input, response });
const effects = (tool: ToolCall) => toolEffects(tool, workspaceDirectory);
const subfolder = "src";
const csharpFileName = WorkingFile.csharp.slice(subfolder.length + 1);
/** More words than a caller checks as read files, so the file's position in the command can't hide it. */
const manyWords = 40;

test("file read tools split read sources from read working files", () => {
  assert.deepEqual(effects(call("Read", { file_path: `${workspaceDirectory}/${SourcePath.memory}` })).readSources, [SourcePath.memory]);
  assert.deepEqual(effects(call("view", { path: SourcePath.memory })).readSources, [SourcePath.memory]);
  assert.deepEqual(effects(call("Read", { file_path: WorkingFile.csharp })), { ...noEffects, readFiles: [WorkingFile.csharp] });
});

test("a shell command names working files for the caller to check, without options, globs, or sources", () => {
  const reader = "Get-Content";
  const command = `${reader} -Raw '${WorkingFile.csharp}' src/*.cs ${SourcePath.memory}`;
  assert.deepEqual(effects(call("PowerShell", { command })).readFiles, [reader, WorkingFile.csharp]);
});

test("a file named after many other words of a shell command is still found", () => {
  const command = `echo ${Array.from({ length: manyWords }, (_, index) => `word${String(index)}`).join(" ")} && cat ${WorkingFile.csharp}`;
  assert.ok(effects(call("Bash", { command })).readFiles.includes(WorkingFile.csharp));
});

test("a relative path starts at the agent's current folder, which can be below the workspace root", () => {
  const fromSubfolder = (tool: ToolCall) => toolEffects(tool, workspaceDirectory, `${workspaceDirectory}/${subfolder}`);
  assert.deepEqual(fromSubfolder(call("Bash", { command: `cat ${csharpFileName}` })).readFiles, ["src/cat", WorkingFile.csharp]);
  assert.deepEqual(fromSubfolder(call("apply_patch", { command: `*** Update File: ${csharpFileName}` })).workingFiles, [WorkingFile.csharp]);
  assert.deepEqual(fromSubfolder(call("Read", { file_path: `${workspaceDirectory}/${SourcePath.memory}` })).readSources, [SourcePath.memory]);
});

test("an edited file is a working file, and an edited source is also a source change", () => {
  assert.deepEqual(effects(call("Edit", { file_path: WorkingFile.csharp })), { ...noEffects, workingFiles: [WorkingFile.csharp] });
  assert.deepEqual(effects(call("create", { path: SourcePath.decision })), { ...noEffects, editedSources: [SourcePath.decision], workingFiles: [SourcePath.decision] });
});

test("a Codex patch yields every added, updated, deleted, and moved path", () => {
  const patch = ["*** Begin Patch", `*** Update File: ${WorkingFile.csharp}`, `*** Move to: ${WorkingFile.readme}`, `*** Add File: ${SourcePath.decision}`, "*** End Patch"].join(
    "\n",
  );
  const result = effects(call("apply_patch", { command: patch }));
  assert.deepEqual(result.workingFiles, [WorkingFile.csharp, WorkingFile.readme, SourcePath.decision]);
  assert.deepEqual(result.editedSources, [SourcePath.decision]);
});

test("a shell command records the sources it names", () => {
  const command = `Get-Content -LiteralPath '${SourcePath.memory}'; cat ${SourcePath.loader.replaceAll("/", "\\")}`;
  assert.deepEqual(effects(call("Bash", { command })).readSources, [SourcePath.memory, SourcePath.loader]);
});

test("an open-forge context run records the sources it printed, in text or JSON", () => {
  const text = [`=== ${SourcePath.directives} (directives) ===`, "body", `=== ${SourcePath.memory} ===`].join("\n");
  assert.deepEqual(effects(call("PowerShell", { command: "open-forge context" }, text)).readSources, [SourcePath.directives, SourcePath.memory]);
  const json = JSON.stringify({ command: "context", status: CliStatus.completed, data: { sources: [{ path: SourcePath.decision, parts: [] }] } });
  assert.deepEqual(effects(call("Bash", { command: "open-forge context --format json" }, json)).readSources, [SourcePath.decision]);
});

test("headers in output of other commands are not mistaken for loaded sources", () => {
  const text = `=== ${SourcePath.directives} ===`;
  assert.deepEqual(effects(call("Bash", { command: "echo hello" }, text)).readSources, []);
});
