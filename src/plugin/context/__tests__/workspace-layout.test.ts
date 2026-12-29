import assert from "node:assert/strict";
import { mkdirSync, mkdtempSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { test } from "node:test";
import { agentsFolder } from "../../workspace-path.ts";
import { findWorkspace, loaderName, settingsPath } from "../workspace-layout.ts";

const nestedFolder = join("src", "app", "pages");
const innerWorkspace = join("packages", "inner");

function addFile(root: string, path: string, text = ""): void {
  mkdirSync(join(root, dirname(path)), { recursive: true });
  writeFileSync(join(root, path), text);
}

function withFolder(run: (folder: string) => void): void {
  const folder = mkdtempSync(join(tmpdir(), "open-forge-layout-"));
  try {
    run(folder);
  } finally {
    rmSync(folder, { recursive: true, force: true });
  }
}

test("the workspace is the nearest folder at or above the agent's folder that holds the loader", () => {
  withFolder((root) => {
    addFile(root, agentsFolder + loaderName);
    addFile(join(root, innerWorkspace), agentsFolder + loaderName);
    mkdirSync(join(root, nestedFolder), { recursive: true });
    assert.equal(findWorkspace(root)?.directory, root);
    assert.equal(findWorkspace(join(root, nestedFolder))?.directory, root);
    assert.equal(findWorkspace(join(root, innerWorkspace, "src"))?.directory, join(root, innerWorkspace));
  });
});

test("a context folder chosen at install and registered document folders hold sources too", () => {
  withFolder((root) => {
    addFile(root, settingsPath, JSON.stringify({ mainRoot: "docs", outsideRoutes: ["handbook/team", "../outside"] }));
    assert.deepEqual(findWorkspace(root), { directory: root, sourceFolders: [agentsFolder, "docs/", "handbook/team/"] });
  });
});

test("a project with its own context folder never falls through to the project above it", () => {
  withFolder((root) => {
    const inner = join(root, innerWorkspace);
    addFile(root, agentsFolder + loaderName);
    addFile(inner, settingsPath, JSON.stringify({ mainRoot: "docs/context" }));
    assert.equal(findWorkspace(join(inner, "src"))?.directory, inner);
  });
});

test("a settings file that can't be read leaves the default folder in place", () => {
  withFolder((root) => {
    addFile(root, agentsFolder + loaderName);
    addFile(root, settingsPath, "{ broken");
    assert.deepEqual(findWorkspace(root), { directory: root, sourceFolders: [agentsFolder] });
  });
});
