import { createHash } from "node:crypto";
import { readFileSync, realpathSync, statSync } from "node:fs";
import { join } from "node:path";
import { insideWorkspace } from "../workspace-path.ts";

const hashAlgorithm = "sha256";

/**
 * The real path of a workspace file, or undefined when it is missing, not a
 * file, or resolves through a symbolic link or junction to a place outside the
 * workspace. The CLI refuses such paths, so the plugin never reads or hashes them.
 */
function containedFile(directory: string, path: string): string | undefined {
  try {
    const real = realpathSync.native(join(directory, path));
    return insideWorkspace(realpathSync.native(directory), real) !== undefined && statSync(real).isFile() ? real : undefined;
  } catch {
    return undefined;
  }
}

export function isWorkspaceFile(directory: string, path: string): boolean {
  return containedFile(directory, path) !== undefined;
}

export function readWorkspaceFile(directory: string, path: string): string | undefined {
  const file = containedFile(directory, path);
  return file === undefined ? undefined : readFileSync(file, "utf8");
}

export function hashText(text: string): string {
  return createHash(hashAlgorithm).update(text).digest("hex");
}
