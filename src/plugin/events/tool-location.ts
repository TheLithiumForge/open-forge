import { isAbsolute, join } from "node:path";
import { agentsFolder, insideWorkspace, windowsPlatform } from "../workspace-path.ts";
import type { Workspace } from "./workspace.ts";

/** Where a tool ran: the workspace, and the agent's current folder, which relative paths start from. */
export type ToolLocation = Pick<Workspace, "directory" | "sourceFolders" | "readFile"> & {
  readonly cwd: string;
};

const markdownExtension = /\.md$/iu;
/** Git Bash writes a Windows drive as /d/ and WSL as /mnt/d/. */
const posixDrivePath = /^\/(?:mnt\/)?(?<drive>[a-z])\/(?<rest>.*)$/iu;

export const isOutsideAgentsFolder = (path: string): boolean => !path.startsWith(agentsFolder);

/** The Markdown files among `paths` that the loader can route: those under .agents, the context folder, or a registered outside route. */
export function sourcePaths({ sourceFolders }: Pick<ToolLocation, "sourceFolders">, paths: readonly string[]): string[] {
  return paths.filter((path) => markdownExtension.test(path) && sourceFolders.some((folder) => path.startsWith(folder)));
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
 * workspace. Relative paths start at the tool's current folder.
 */
function toWorkspacePath(directory: string, raw: string, cwd: string): string | undefined {
  const path = raw.trim().replaceAll("\\", "/");
  const drivePath = windowsDrivePath(path);
  const inside = insideWorkspace(directory, isAbsolute(path) ? path : join(cwd, path));
  return inside ?? (drivePath === undefined ? undefined : insideWorkspace(directory, drivePath));
}

/** Workspace-relative paths of the raw paths a tool named, skipping those outside the workspace. */
export function workspacePaths({ directory, cwd }: Pick<ToolLocation, "directory" | "cwd">, rawPaths: readonly string[]): string[] {
  return rawPaths.flatMap((raw) => toWorkspacePath(directory, raw, cwd) ?? []);
}
