import { createHash } from "node:crypto";
import { existsSync, readFileSync, statSync } from "node:fs";
import { isAbsolute, join, relative, sep } from "node:path";

export const agentsFolder = ".agents/";
export const markdownExtension = ".md";
const parentFolder = "..";
const hashAlgorithm = "sha256";
const windowsPlatform = "win32";
/** Git Bash writes `D:\x` as `/d/x`, and WSL as `/mnt/d/x`. */
const posixDrivePath = /^\/(?:mnt\/)?(?<drive>[a-z])\/(?<rest>.*)$/iu;

function insideWorkspace(directory: string, absolute: string): string | undefined {
  const path = relative(directory, absolute).split(sep).join("/");
  return path === "" || path === parentFolder || path.startsWith(`${parentFolder}/`) || isAbsolute(path) ? undefined : path;
}

/** The Windows form of a Git Bash or WSL drive path, or undefined for any other path or platform. */
function windowsDrivePath(rawPath: string): string | undefined {
  const groups = process.platform === windowsPlatform ? posixDrivePath.exec(rawPath)?.groups : undefined;
  const drive = groups?.["drive"];
  const rest = groups?.["rest"];
  return drive === undefined || rest === undefined ? undefined : `${drive}:/${rest}`;
}

/**
 * Workspace-relative path with forward slashes, or undefined outside the
 * workspace. A relative path starts at `base`, the folder the agent works in.
 */
export function toWorkspacePath(directory: string, rawPath: string, base: string = directory): string | undefined {
  const drivePath = windowsDrivePath(rawPath);
  const inside = insideWorkspace(directory, isAbsolute(rawPath) ? rawPath : join(base, rawPath));
  return inside ?? (drivePath === undefined ? undefined : insideWorkspace(directory, drivePath));
}

/** A Markdown file under `.agents/`, which the loader can route. */
export function isSourcePath(path: string): boolean {
  return path.startsWith(agentsFolder) && path.endsWith(markdownExtension);
}

export function isWorkspaceFile(directory: string, path: string): boolean {
  const absolute = join(directory, path);
  return existsSync(absolute) && statSync(absolute).isFile();
}

export function readWorkspaceFile(directory: string, path: string): string | undefined {
  return isWorkspaceFile(directory, path) ? readFileSync(join(directory, path), "utf8") : undefined;
}

export function hashText(text: string): string {
  return createHash(hashAlgorithm).update(text).digest("hex");
}
