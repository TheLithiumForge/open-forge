import { isSourcePath } from "../context/source-files.ts";
import { stringField, type JsonRecord } from "../json/json-value.ts";
import { shellReads } from "./shell-paths.ts";
import { isWorkingFile, workspacePaths, type ToolLocation } from "./tool-location.ts";

/** One tool call as the hook sees it, with the harness's field names removed. */
export type ToolCall = {
  readonly name: string;
  readonly input: JsonRecord;
  /** The tool's text output, empty before the tool runs. */
  readonly response: string;
};

/** What one tool call did to Open Forge sources and working files. */
export type ToolEffects = {
  readonly readSources: readonly string[];
  readonly editedSources: readonly string[];
  /** Files the tool created or edited, including sources, which Markdown rules can match. */
  readonly workingFiles: readonly string[];
  /** Working files the tool read, or that a shell command names. They may not exist. */
  readonly readFiles: readonly string[];
};

export const noEffects: ToolEffects = { readSources: [], editedSources: [], workingFiles: [], readFiles: [] };

/** Tool names in lower case: Claude Code and Codex, then Copilot. */
const readTools = new Set(["read", "view"]);
const editTools = new Set(["edit", "write", "multiedit", "notebookedit", "create"]);
const shellTools = new Set(["bash", "powershell"]);
const patchTools = new Set(["apply_patch"]);

const pathFields = ["file_path", "notebook_path", "path"] as const;
const commandField = "command";
const patchFileLine = /^\*\*\* (?:Add File|Update File|Delete File|Move to): (?<path>.+)$/gmu;

/**
 * Every edited path is a working file, and an edited source is also a source
 * change. Editing a source is work on its Markdown file, so its rules apply.
 */
function editEffects(paths: readonly string[]): ToolEffects {
  return { ...noEffects, editedSources: paths.filter(isSourcePath), workingFiles: paths };
}

/** What a tool call did, judged from its name, input, and output. Relative paths start at `cwd`. */
export function toolEffects(tool: ToolCall, workspace: Omit<ToolLocation, "cwd">, cwd: string = workspace.directory): ToolEffects {
  const location: ToolLocation = { directory: workspace.directory, readFile: workspace.readFile, cwd };
  const name = tool.name.toLowerCase();
  const filePath = stringField(tool.input, ...pathFields);
  const command = stringField(tool.input, commandField) ?? "";
  if (readTools.has(name) && filePath !== undefined) {
    const paths = workspacePaths(location, [filePath]);
    return { ...noEffects, readSources: paths.filter(isSourcePath), readFiles: paths.filter(isWorkingFile) };
  }
  if (editTools.has(name) && filePath !== undefined) {
    return editEffects(workspacePaths(location, [filePath]));
  }
  if (patchTools.has(name)) {
    return editEffects(
      workspacePaths(
        location,
        [...command.matchAll(patchFileLine)].flatMap((match) => match.groups?.["path"] ?? []),
      ),
    );
  }
  if (shellTools.has(name)) {
    return { ...noEffects, ...shellReads(location, command, tool.response) };
  }
  return noEffects;
}
