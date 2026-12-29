import { stringField, type JsonRecord } from "../json/json-value.ts";
import { shellReads, showsWhole } from "./shell-paths.ts";
import { isOutsideAgentsFolder, sourcePaths, workspacePaths, type ToolLocation } from "./tool-location.ts";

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
/** The whole text of a new file, as Claude Code's `Write` and Copilot's `create` pass it. */
const contentFields = ["content", "file_text"] as const;
const commandField = "command";
/** Tool arguments that arrive as plain text instead of a JSON object, such as a Copilot patch, are kept under this field. */
export const rawInputField = "input";
/** Codex passes a patch as `command`. Copilot doesn't document its patch arguments, so plain text and a `patch` field are read too. */
const patchFields = [commandField, rawInputField, "patch"] as const;
const patchFileLine = /^\*\*\* (?:Add File|Update File|Delete File|Move to): (?<path>.+)$/gmu;

/** The sources among `paths` whose whole text the agent has seen in `shown`. */
function seenSources(location: ToolLocation, paths: readonly string[], shown: string): readonly string[] {
  return sourcePaths(location, paths).filter((path) => showsWhole(location.readFile(path), shown));
}

/** A file read tool's path: a source it read in full, or a working file to check for rules. */
function readEffects(location: ToolLocation, filePath: string, response: string): ToolEffects {
  const paths = workspacePaths(location, [filePath]);
  return { ...noEffects, readSources: seenSources(location, paths, response), readFiles: paths.filter(isOutsideAgentsFolder) };
}

/**
 * Every edited path is a working file, and an edited source is also a source
 * change. Editing a source is work on its Markdown file, so its rules apply.
 * An agent that wrote a whole source knows its text as if it had read it.
 */
function editEffects(location: ToolLocation, filePaths: readonly string[], written: string): ToolEffects {
  const paths = workspacePaths(location, filePaths);
  return { ...noEffects, readSources: seenSources(location, paths, written), editedSources: sourcePaths(location, paths), workingFiles: paths };
}

/** The files a read, edit, or patch tool names. A shell command names its files only in the shell's own way. */
export function toolFiles(tool: ToolCall): readonly string[] {
  if (tool.name.toLowerCase() === patchTool) {
    return patchedFiles(tool);
  }
  const file = stringField(tool.input, ...pathFields);
  return file === undefined ? [] : [file];
}

function patchedFiles(tool: ToolCall): readonly string[] {
  const patch = stringField(tool.input, ...patchFields) ?? "";
  return [...patch.matchAll(patchFileLine)].flatMap((match) => match.groups?.["path"] ?? []);
}

/** What a tool call did, judged from its name, input, and output. Relative paths start at `cwd`. */
export function toolEffects(tool: ToolCall, workspace: Omit<ToolLocation, "cwd">, cwd: string = workspace.directory): ToolEffects {
  const location: ToolLocation = { directory: workspace.directory, sourceFolders: workspace.sourceFolders, readFile: workspace.readFile, cwd };
  const name = tool.name.toLowerCase();
  const filePath = stringField(tool.input, ...pathFields);
  const command = stringField(tool.input, commandField) ?? "";
  if (filePath !== undefined) {
    if (readTools.has(name) || (name === editorTool && command === editorViewCommand)) {
      return readEffects(location, filePath, tool.response);
    }
    if (editTools.has(name) || name === editorTool) {
      return editEffects(location, [filePath], stringField(tool.input, ...contentFields) ?? "");
    }
  }
  if (name === patchTool) {
    return editEffects(location, patchedFiles(tool), "");
  }
  if (shellTools.has(name)) {
    return { ...noEffects, ...shellReads(location, command, tool.response) };
  }
  return noEffects;
}

/** What several tool calls of one step did together. */
export function combineEffects(effects: readonly ToolEffects[]): ToolEffects {
  const all = (read: (one: ToolEffects) => readonly string[]): readonly string[] => [...new Set(effects.flatMap(read))];
  return {
    readSources: all((one) => one.readSources),
    editedSources: all((one) => one.editedSources),
    workingFiles: all((one) => one.workingFiles),
    readFiles: all((one) => one.readFiles),
  };
}
