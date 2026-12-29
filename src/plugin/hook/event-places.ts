import { dirname, resolve } from "node:path";
import { findWorkspace, type WorkspaceLayout } from "../context/workspace-layout.ts";
import { toolFile, type ToolCall } from "../events/tool-paths.ts";
import { insideWorkspace } from "../workspace-path.ts";
import type { HookInput } from "./hook-input.ts";

/** One workspace an event reached, with the tool calls that belong to it. */
export type EventPlace = {
  readonly layout: WorkspaceLayout;
  readonly tools: readonly ToolCall[];
  /** The agent's current folder lies outside this workspace, so a notice has to say where its paths start. */
  readonly elsewhere: boolean;
  /** The agent works in another workspace and only touched a file of this one. */
  readonly visited: boolean;
};

/**
 * The workspace of the file a tool touched. An absolute path can reach a
 * second worktree while the agent's folder stays where it was. Then the file's
 * own workspace counts, because its rules are the ones that apply to the file.
 */
function touchedWorkspace(tool: ToolCall, cwd: string, current: WorkspaceLayout | undefined): WorkspaceLayout | undefined {
  const file = toolFile(tool);
  const touched = file === undefined ? undefined : resolve(cwd, file);
  if (touched === undefined || (current !== undefined && insideWorkspace(current.directory, touched) !== undefined)) {
    return current;
  }
  return findWorkspace(dirname(touched)) ?? current;
}

/** The workspaces an event belongs to: the one around the agent's folder, or those its tool calls touched. */
export function eventPlaces({ cwd, tools }: Pick<HookInput, "cwd" | "tools">): readonly EventPlace[] {
  const current = findWorkspace(cwd);
  if (tools.length === 0) {
    return current === undefined ? [] : [{ layout: current, tools, elsewhere: false, visited: false }];
  }
  const places = new Map<string, EventPlace>();
  for (const tool of tools) {
    const layout = touchedWorkspace(tool, cwd, current);
    if (layout !== undefined) {
      const elsewhere = layout.directory !== current?.directory;
      const earlier = places.get(layout.directory)?.tools ?? [];
      places.set(layout.directory, { layout, tools: [...earlier, tool], elsewhere, visited: elsewhere && current !== undefined });
    }
  }
  return [...places.values()];
}
