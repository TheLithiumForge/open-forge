import { existsSync, readFileSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { isRecord, isString, parseJson, stringField } from "../json/json-value.ts";
import { agentsFolder, insideWorkspace } from "../workspace-path.ts";

/** Settings stay in `.agents` also when the context folder is another one. */
export const settingsPath = `${agentsFolder}open-forge.json`;
export const loaderName = "loader.md";
/** The CLI's record of what it installed. */
const lockPath = `${agentsFolder}open-forge.lock.json`;
const mainRootSetting = "mainRoot";
const outsideRoutesSetting = "outsideRoutes";

/** Where a workspace keeps its Open Forge sources. */
export type WorkspaceLayout = {
  readonly directory: string;
  /** Workspace-relative folders, each ending in a slash, whose Markdown files are sources. */
  readonly sourceFolders: readonly string[];
};

/** A folder from the settings with a trailing slash, or undefined when it isn't inside the workspace. */
function settingsFolder(directory: string, value: unknown): string | undefined {
  const inside = isString(value) ? insideWorkspace(directory, join(directory, value)) : undefined;
  return inside === undefined ? undefined : `${inside}/`;
}

function readSettings(directory: string): { readonly mainRoot: string; readonly outsideRoutes: readonly string[] } {
  let settings: unknown;
  try {
    settings = parseJson(readFileSync(join(directory, settingsPath), "utf8"));
  } catch {
    // A workspace set up by hand has no settings file.
  }
  if (!isRecord(settings)) {
    return { mainRoot: agentsFolder, outsideRoutes: [] };
  }
  const outside = settings[outsideRoutesSetting];
  return {
    mainRoot: settingsFolder(directory, stringField(settings, mainRootSetting)) ?? agentsFolder,
    outsideRoutes: Array.isArray(outside) ? outside.flatMap((folder) => settingsFolder(directory, folder) ?? []) : [],
  };
}

function hasAny(directory: string, paths: readonly string[]): boolean {
  return paths.some((path) => existsSync(join(directory, path)));
}

/**
 * The layout of a folder where Open Forge is installed: one with a settings
 * file, or with a loader in `.agents` when it was set up by hand. An
 * installation counts even when its loader is missing, so a project never gets
 * the rules of another project above it.
 */
function layoutAt(directory: string): WorkspaceLayout | undefined {
  if (!hasAny(directory, [settingsPath, lockPath, agentsFolder + loaderName])) {
    return undefined;
  }
  const { mainRoot, outsideRoutes } = readSettings(directory);
  return { directory, sourceFolders: [...new Set([agentsFolder, mainRoot, ...outsideRoutes])] };
}

/** The nearest workspace at or above `directory`, or undefined outside one. */
export function findWorkspace(directory: string): WorkspaceLayout | undefined {
  const current = resolve(directory);
  const parent = dirname(current);
  return layoutAt(current) ?? (parent === current ? undefined : findWorkspace(parent));
}

/**
 * The nearest workspace from `directory` up to, but without, the folder `outer`.
 * Only a folder with the CLI's own files counts, because a project can hold a
 * loader as a template or a test fixture that isn't meant for its agents.
 */
export function findNestedWorkspace(directory: string, outer: string): WorkspaceLayout | undefined {
  const current = resolve(directory);
  if (insideWorkspace(outer, current) === undefined) {
    return undefined;
  }
  return hasAny(current, [settingsPath, lockPath]) ? layoutAt(current) : findNestedWorkspace(dirname(current), outer);
}
