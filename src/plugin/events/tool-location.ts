import { agentsFolder, toWorkspacePath } from "../context/source-files.ts";
import type { Workspace } from "./workspace.ts";

/** Where a tool ran: the workspace, and the agent's current folder, which relative paths start from. */
export type ToolLocation = Pick<Workspace, "directory" | "readFile"> & {
  readonly cwd: string;
};

export const isWorkingFile = (path: string): boolean => !path.startsWith(agentsFolder);

/** Workspace-relative paths of the raw paths a tool named, skipping those outside the workspace. */
export function workspacePaths(location: ToolLocation, rawPaths: readonly string[]): string[] {
  return rawPaths.flatMap((raw) => toWorkspacePath(location.directory, raw.trim().replaceAll("\\", "/"), location.cwd) ?? []);
}
