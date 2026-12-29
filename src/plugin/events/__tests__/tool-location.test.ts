import assert from "node:assert/strict";
import { test } from "node:test";
import { SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { agentsFolder } from "../../workspace-path.ts";
import { isOutsideAgentsFolder, sourcePaths, workspacePaths } from "../tool-location.ts";

const root = { directory: workspaceDirectory, cwd: workspaceDirectory };
const dottedName = "..notes.md";

test("tool paths use forward slashes and exclude the workspace root and outside paths", () => {
  const raw = [`  ${WorkingFile.csharp.replaceAll("/", "\\")}  `, `${workspaceDirectory}/${SourcePath.directives}`, ".", `../${WorkingFile.csharp}`];
  assert.deepEqual(workspacePaths(root, raw), [WorkingFile.csharp, SourcePath.directives]);
});

test("relative tool paths start at the tool's folder and allow names beginning with two dots", () => {
  const cwd = `${workspaceDirectory}/src`;
  const raw = [WorkingFile.csharp.replace("src/", ""), `../${WorkingFile.readme}`, `../../${WorkingFile.readme}`, dottedName];
  assert.deepEqual(workspacePaths({ directory: workspaceDirectory, cwd }, raw), [WorkingFile.csharp, WorkingFile.readme, `src/${dottedName}`]);
});

test("reading a non-Markdown agent file counts as neither a source read nor a working file read", () => {
  const files = [SourcePath.directives, `${agentsFolder}open-forge.json`, SourcePath.agents];
  assert.deepEqual(sourcePaths({ sourceFolders: [agentsFolder] }, files), [SourcePath.directives]);
  assert.deepEqual(files.filter(isOutsideAgentsFolder), [SourcePath.agents]);
});

test("a document in a registered folder is a source and a working file, so rules for documents still reach it", () => {
  const document = "docs/guide.md";
  assert.deepEqual(sourcePaths({ sourceFolders: [agentsFolder, "docs/"] }, [document, WorkingFile.readme]), [document]);
  assert.ok(isOutsideAgentsFolder(document));
});

test("Git Bash and WSL drive paths on Windows resolve inside the same workspace", { skip: process.platform !== "win32" }, () => {
  const directory = "D:\\Projects\\shop";
  const raw = [`/d/Projects/shop/${WorkingFile.csharp}`, `/mnt/d/Projects/shop/${WorkingFile.csharp}`, `/d/Projects/other/${WorkingFile.csharp}`];
  assert.deepEqual(workspacePaths({ directory, cwd: directory }, raw), [WorkingFile.csharp, WorkingFile.csharp]);
});
