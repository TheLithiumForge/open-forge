import { isAbsolute, relative, sep } from "node:path";

export const agentsFolder = ".agents/";
const parentFolder = "..";
export const windowsPlatform = "win32";

/** Relative path with forward slashes for a descendant of the workspace. */
export function insideWorkspace(directory: string, absolute: string): string | undefined {
  const path = relative(directory, absolute).split(sep).join("/");
  return path === "" || path === parentFolder || path.startsWith(`${parentFolder}/`) || isAbsolute(path) ? undefined : path;
}
