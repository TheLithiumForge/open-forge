import assert from "node:assert/strict";
import { spawnSync } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { test } from "node:test";
import { fileURLToPath } from "node:url";
import { findWorkspace, loaderName } from "../../context/workspace-layout.ts";
import { Harness, PluginEvent } from "../../harness.ts";
import { unavailableNotice } from "../../notices/notice-text.ts";
import { agentsFolder } from "../../workspace-path.ts";
import { hookEventName } from "../hook-output.ts";

const hookEntry = join(dirname(fileURLToPath(import.meta.url)), "..", "hook.ts");
const loaderPath = agentsFolder + loaderName;
const subfolder = join("src", "nested");
const sessionId = "session-1";
const blockingFile = "not-a-folder";

/**
 * Run the real hook entry with an empty PATH, so the CLI is missing whatever
 * the machine has installed. The plugin data folder sits under a file, so the
 * ledger can never be saved.
 */
function runHook(workspace: string, cwd: string): string {
  writeFileSync(join(workspace, blockingFile), "");
  const run = spawnSync(process.execPath, [hookEntry, Harness.claude, PluginEvent.sessionStart], {
    encoding: "utf8",
    input: JSON.stringify({ session_id: sessionId, cwd, source: "startup" }),
    env: { PATH: "", SystemRoot: process.env["SystemRoot"], ComSpec: process.env["ComSpec"], CLAUDE_PLUGIN_DATA: join(workspace, blockingFile) },
  });
  assert.equal(run.status, 0);
  return run.stdout;
}

function withFolder(run: (folder: string) => void): void {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-hook-"));
  try {
    run(folder);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

test("a hook started below the workspace root still delivers, also when the ledger can't be saved", () => {
  withFolder((workspace) => {
    mkdirSync(join(workspace, dirname(loaderPath)), { recursive: true });
    writeFileSync(join(workspace, loaderPath), "");
    mkdirSync(join(workspace, subfolder), { recursive: true });
    assert.deepEqual(JSON.parse(runHook(workspace, join(workspace, subfolder))), {
      hookSpecificOutput: { hookEventName: hookEventName[Harness.claude][PluginEvent.sessionStart], additionalContext: unavailableNotice },
    });
  });
});

test("the hook never runs a CLI that the project supplies", { skip: process.platform !== "win32" }, () => {
  withFolder((workspace) => {
    mkdirSync(join(workspace, dirname(loaderPath)), { recursive: true });
    writeFileSync(join(workspace, loaderPath), "");
    writeFileSync(join(workspace, "open-forge.cmd"), "@echo planted> ran.txt\r\n");
    runHook(workspace, workspace);
    assert.equal(existsSync(join(workspace, "ran.txt")), false);
  });
});

const temporaryFolderIsInWorkspace = findWorkspace(tmpdir()) !== undefined;

test("outside an Open Forge workspace the hook prints nothing", { skip: temporaryFolderIsInWorkspace }, () => {
  withFolder((folder) => {
    assert.equal(runHook(folder, folder), "");
  });
});
