import { dirname, resolve } from "node:path";
import { findNestedWorkspace, findWorkspace, type WorkspaceLayout } from "../context/workspace-layout.ts";
import { toolFiles, type ToolCall } from "../events/tool-paths.ts";
import { insideWorkspace } from "../workspace-path.ts";
import type { HookInput } from "./hook-input.ts";

/** One workspace an event reached, with the tool calls that touched it. */
export type EventPlace = {
  readonly layout: WorkspaceLayout;
  readonly tools: readonly ToolCall[];
  /** The agent's current folder lies outside this workspace, so a notice has to say where its paths start. */
  readonly elsewhere: boolean;
  /** The agent works in another workspace and only touched a file of this one. */
  readonly visited: boolean;
};

/**
 * The workspaces whose rules apply to a file. An absolute path can reach a
 * second worktree while the agent's folder stays where it was. Then the file's
 * own workspace counts. A file in a project installed inside the current
 * workspace belongs to both, because the outer rules cover the inner files too.
 */
function fileWorkspaces(file: string, cwd: string, current: WorkspaceLayout | undefined): readonly WorkspaceLayout[] {
  const folder = dirname(resolve(cwd, file));
  if (current === undefined || insideWorkspace(current.directory, resolve(cwd, file)) === undefined) {
    return [findWorkspace(folder) ?? current].filter((layout) => layout !== undefined);
  }
  return [current, findNestedWorkspace(folder, current.directory)].filter((layout) => layout !== undefined);
}

/** The workspaces an event belongs to: the one around the agent's folder, and those its tool calls touched. */
export function eventPlaces({ cwd, tools }: Pick<HookInput, "cwd" | "tools">): readonly EventPlace[] {
  const current = findWorkspace(cwd);
  if (tools.length === 0) {
    return current === undefined ? [] : [{ layout: current, tools, elsewhere: false, visited: false }];
  }
  const places = new Map<string, EventPlace>();
  for (const tool of tools) {
    const files = toolFiles(tool);
    const touched = files.length === 0 ? [current].filter((layout) => layout !== undefined) : files.flatMap((file) => fileWorkspaces(file, cwd, current));
    for (const layout of new Map(touched.map((found) => [found.directory, found])).values()) {
      const elsewhere = layout.directory !== current?.directory;
      const earlier = places.get(layout.directory)?.tools ?? [];
      places.set(layout.directory, { layout, tools: [...earlier, tool], elsewhere, visited: elsewhere && current !== undefined });
    }
  }
  return [...places.values()];
}
