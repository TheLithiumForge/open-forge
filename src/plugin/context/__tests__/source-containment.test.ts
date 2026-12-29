import assert from "node:assert/strict";
import { mkdirSync, mkdtempSync, rmSync, symlinkSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import { SourcePath } from "../../__tests__/memory-workspace.ts";
import { agentsFolder } from "../../workspace-path.ts";
import { isWorkspaceFile, readWorkspaceFile } from "../source-files.ts";

const workspaceFolder = "workspace";
const outsideFolder = "outside";
const linkedFolder = `${agentsFolder}linked`;
const linkedSource = `${linkedFolder}/secret.md`;
const outsideText = "outside the workspace";
/** A junction needs no extra rights on Windows and is a directory link elsewhere. */
const directoryLink = "junction";

test("a source that resolves through a link outside the workspace is never read", () => {
  const root = mkdtempSync(join(tmpdir(), "open-forge-containment-"));
  try {
    const workspace = join(root, workspaceFolder);
    const outside = join(root, outsideFolder);
    mkdirSync(join(workspace, agentsFolder), { recursive: true });
    mkdirSync(outside);
    writeFileSync(join(outside, "secret.md"), outsideText);
    writeFileSync(join(workspace, SourcePath.loader), SourcePath.loader);
    symlinkSync(outside, join(workspace, linkedFolder), directoryLink);
    assert.equal(readWorkspaceFile(workspace, SourcePath.loader), SourcePath.loader);
    assert.equal(readWorkspaceFile(workspace, linkedSource), undefined);
    assert.equal(isWorkspaceFile(workspace, linkedSource), false);
  } finally {
    rmSync(root, { recursive: true, force: true });
  }
});
