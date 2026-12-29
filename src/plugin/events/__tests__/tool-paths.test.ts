import assert from "node:assert/strict";
import { test } from "node:test";
import { memoryWorkspace, SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { CliStatus } from "../../context/cli-result.ts";
import { editorTool, noEffects, patchTool, rawInputField, toolEffects, type ToolCall } from "../tool-paths.ts";

const call = (name: string, input: ToolCall["input"], response = ""): ToolCall => ({ name, input, response });
const workspace = memoryWorkspace();
const effects = (tool: ToolCall) => toolEffects(tool, workspace);
/** What a shell prints for a source: its text with Windows line ends and a trailing line break. */
const printed = (path: string): string => `${(workspace.files.get(path) ?? "").replaceAll("\n", "\r\n")}\r\n`;
const subfolder = "src";
const csharpFileName = WorkingFile.csharp.slice(subfolder.length + 1);
/** More words than a caller checks as read files, so the file's position in the command can't hide it. */
const manyWords = 40;

test("file read tools split read sources from read working files", () => {
  assert.deepEqual(effects(call("Read", { file_path: `${workspaceDirectory}/${SourcePath.memory}` }, printed(SourcePath.memory))).readSources, [SourcePath.memory]);
  assert.deepEqual(effects(call("view", { path: SourcePath.memory }, printed(SourcePath.memory))).readSources, [SourcePath.memory]);
  assert.deepEqual(effects(call("Read", { file_path: WorkingFile.csharp })), { ...noEffects, readFiles: [WorkingFile.csharp] });
});

test("a source counts as read only when the output shows all of it, with or without line numbers", () => {
  const text = "# Rule\n\nFirst part.\n\nThe important part.\n";
  const reader = memoryWorkspace();
  reader.files.set(SourcePath.memory, text);
  const read = (response: string) => toolEffects(call("Read", { file_path: SourcePath.memory }, response), reader).readSources;
  assert.deepEqual(read("1\t# Rule\n2\t\n3\tFirst part.\n4\t\n5\tThe important part.\n6\t"), [SourcePath.memory]);
  assert.deepEqual(read("1\t# Rule\n2\t\n3\tFirst part."), []);
  assert.deepEqual(read("Permission to read this file was denied."), []);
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
  const fromSubfolder = (tool: ToolCall) => toolEffects(tool, workspace, `${workspaceDirectory}/${subfolder}`);
  assert.deepEqual(fromSubfolder(call("Bash", { command: `cat ${csharpFileName}` })).readFiles, ["src/cat", WorkingFile.csharp]);
  assert.deepEqual(fromSubfolder(call("apply_patch", { command: `*** Update File: ${csharpFileName}` })).workingFiles, [WorkingFile.csharp]);
  assert.deepEqual(fromSubfolder(call("Read", { file_path: `${workspaceDirectory}/${SourcePath.memory}` }, printed(SourcePath.memory))).readSources, [SourcePath.memory]);
});

test("an edited file is a working file, and an edited source is also a source change", () => {
  assert.deepEqual(effects(call("Edit", { file_path: WorkingFile.csharp })), { ...noEffects, workingFiles: [WorkingFile.csharp] });
  assert.deepEqual(effects(call("create", { path: SourcePath.decision })), { ...noEffects, editedSources: [SourcePath.decision], workingFiles: [SourcePath.decision] });
});

test("a Codex patch yields every added, updated, deleted, and moved path", () => {
  const patch = ["*** Begin Patch", `*** Update File: ${WorkingFile.csharp}`, `*** Move to: ${WorkingFile.readme}`, `*** Add File: ${SourcePath.decision}`, "*** End Patch"].join(
    "\n",
  );
  const result = effects(call(patchTool, { command: patch }));
  assert.deepEqual(result.workingFiles, [WorkingFile.csharp, WorkingFile.readme, SourcePath.decision]);
  assert.deepEqual(result.editedSources, [SourcePath.decision]);
});

test("a Copilot patch sent as plain text yields its paths", () => {
  const patch = ["*** Begin Patch", `*** Add File: ${WorkingFile.csharp}`, "*** End Patch"].join("\n");
  assert.deepEqual(effects(call(patchTool, { [rawInputField]: patch })).workingFiles, [WorkingFile.csharp]);
});

test("Copilot's text editor tool reads with its view command and edits with the others", () => {
  assert.deepEqual(effects(call(editorTool, { command: "view", path: WorkingFile.csharp })), { ...noEffects, readFiles: [WorkingFile.csharp] });
  assert.deepEqual(effects(call(editorTool, { command: "str_replace", path: WorkingFile.csharp })), { ...noEffects, workingFiles: [WorkingFile.csharp] });
});

test("a shell command reads the sources it names whose whole text its output shows", () => {
  const command = `Get-Content -LiteralPath '${SourcePath.memory}'; cat ${SourcePath.loader.replaceAll("/", "\\")}`;
  workspace.files.set(SourcePath.memory, [SourcePath.memory, SourcePath.loader].join("\n"));
  const output = [printed(SourcePath.memory), printed(SourcePath.loader)].join("");
  assert.deepEqual(effects(call("Bash", { command }, output)).readSources, [SourcePath.memory, SourcePath.loader]);
});

test("a shell command that only names a source doesn't read it", () => {
  const command = `git status -- ${SourcePath.memory}`;
  assert.deepEqual(effects(call("Bash", { command }, `modified: ${SourcePath.memory}`)).readSources, []);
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
