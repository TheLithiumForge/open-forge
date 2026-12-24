import assert from "node:assert/strict";
import { existsSync, lstatSync, mkdirSync, rmSync } from "node:fs";
import { isAbsolute, join, relative as relativePath, sep } from "node:path";

// Release commands reset their output first. An output that is, holds or sits inside the input would delete it.
export function assertSeparateDirectories(input: string, output: string): void {
  const within = (parent: string, child: string) => {
    const path = relativePath(parent, child);
    return path === "" || (path !== ".." && !path.startsWith(`..${sep}`) && !isAbsolute(path));
  };
  assert.ok(!within(input, output) && !within(output, input), "Release input and output directories must be separate.");
}

export function validateOutput(root: string, relative: string): string {
  const segments = relative.split(/[\\/]/u);
  assert.ok(!isAbsolute(relative) && segments[0] === "artifacts" && segments.length > 1);
  assert.ok(segments.every((segment) => segment !== "" && segment !== "." && segment !== ".."));
  let current = root;
  for (const segment of segments) {
    current = join(current, segment);
    const status = lstatSync(current, { throwIfNoEntry: false });
    assert.ok(!status?.isSymbolicLink(), `Generated output must not traverse a symbolic link: ${current}`);
  }
  return current;
}

export function removeOutputs(root: string, paths: readonly string[]): void {
  const targets = paths.map((path) => validateOutput(root, path));
  for (const target of targets) if (existsSync(target)) rmSync(target, { recursive: true, force: true });
}

export function resetOutput(root: string, path: string): string {
  removeOutputs(root, [path]);
  const target = join(root, path);
  mkdirSync(target, { recursive: true });
  return target;
}
