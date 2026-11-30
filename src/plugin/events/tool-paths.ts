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
export const patchTool = "apply_patch";
/**
 * Copilot's text editor tool. GitHub lists it among edit tools without
 * documenting its arguments. They follow the text editor tool it comes from:
 * `path`, and a `command` that is `view` for a read and an edit otherwise.
 */
export const editorTool = "str_replace_editor";
const editorViewCommand = "view";

const pathFields = ["file_path", "notebook_path", "path"] as const;
const commandField = "command";
/** Tool arguments that arrive as plain text instead of a JSON object, such as a Copilot patch, are kept under this field. */
export const rawInputField = "input";
/** Codex passes a patch as `command`. Copilot doesn't document its patch arguments, so plain text and a `patch` field are read too. */
const patchFields = [commandField, rawInputField, "patch"] as const;
const patchFileLine = /^\*\*\* (?:Add File|Update File|Delete File|Move to): (?<path>.+)$/gmu;

/** A file read tool's path: a source it read, or a working file to check for rules. */
function readEffects(location: ToolLocation, filePath: string): ToolEffects {
  const paths = workspacePaths(location, [filePath]);
  return { ...noEffects, readSources: paths.filter(isSourcePath), readFiles: paths.filter(isWorkingFile) };
}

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
  if (name === editorTool && filePath !== undefined) {
    return command === editorViewCommand ? readEffects(location, filePath) : editEffects(workspacePaths(location, [filePath]));
  }
  if (readTools.has(name) && filePath !== undefined) {
    return readEffects(location, filePath);
  }
  if (editTools.has(name) && filePath !== undefined) {
    return editEffects(workspacePaths(location, [filePath]));
  }
  if (name === patchTool) {
    const patch = stringField(tool.input, ...patchFields) ?? "";
    return editEffects(
      workspacePaths(
        location,
        [...patch.matchAll(patchFileLine)].flatMap((match) => match.groups?.["path"] ?? []),
      ),
    );
  }
  if (shellTools.has(name)) {
    return { ...noEffects, ...shellReads(location, command, tool.response) };
  }
  return noEffects;
}
