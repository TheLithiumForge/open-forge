import assert from "node:assert/strict";
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { test } from "node:test";
import { loaderPath, workspaceRoot } from "../open-forge-cli.ts";

const nestedFolder = join("src", "app", "pages");
const innerWorkspace = join("packages", "inner");

function addLoader(root: string): void {
  mkdirSync(join(root, dirname(loaderPath)), { recursive: true });
  writeFileSync(join(root, loaderPath), "");
}

test("the workspace root is the nearest folder at or above the agent's folder that holds the loader", () => {
  const root = mkdtempSync(join(tmpdir(), "open-forge-root-"));
  try {
    addLoader(root);
    addLoader(join(root, innerWorkspace));
    mkdirSync(join(root, nestedFolder), { recursive: true });
    assert.equal(workspaceRoot(root), root);
    assert.equal(workspaceRoot(join(root, nestedFolder)), root);
    assert.equal(workspaceRoot(join(root, innerWorkspace, "src")), join(root, innerWorkspace));
  } finally {
    rmSync(root, { recursive: true, force: true });
  }
});
