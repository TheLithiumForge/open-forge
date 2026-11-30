import { parseContextResult } from "../context/context-result.ts";
import { agentsFolder, isSourcePath, toWorkspacePath } from "../context/source-files.ts";
import { stringField, type JsonRecord } from "../json/json-value.ts";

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
const cliName = "open-forge";
const patchFileLine = /^\*\*\* (?:Add File|Update File|Delete File|Move to): (?<path>.+)$/gmu;
const sourceInText = /[^\s'"`;|&<>()]*\.agents[\\/][^\s'"`;|&<>()]*?\.md\b/giu;
const contextHeader = /^=== (?<path>\S+)(?: \([^)]*\))? ===$/gmu;
/** Shell words that can't be part of a plain path, and characters a glob would expand. */
const shellWordBreak = /[\s'"`;|&<>()=,]+/u;
const globWord = /[*?[\]{}$]/u;
const optionPrefix = "-";
/** A long script has many words; only the first ones are tried as file names. The rule check caps the files that exist. */
const maxNamedWords = 512;

const isWorkingFile = (path: string): boolean => !path.startsWith(agentsFolder);

/** Where the tool ran: the workspace root, and the agent's current folder, which relative paths start from. */
type ToolLocation = {
  readonly directory: string;
  readonly cwd: string;
};

function workspacePaths(location: ToolLocation, rawPaths: readonly string[]): string[] {
  return rawPaths.flatMap((raw) => toWorkspacePath(location.directory, raw.trim().replaceAll("\\", "/"), location.cwd) ?? []);
}

/**
 * Every edited path is a working file, and an edited source is also a source
 * change. Editing a source is work on its Markdown file, so its rules apply.
 */
function editEffects(paths: readonly string[]): ToolEffects {
  return { ...noEffects, editedSources: paths.filter(isSourcePath), workingFiles: paths };
}

/** Words of a shell command that could name a working file. The caller checks that each exists. */
function shellNamedFiles(location: ToolLocation, command: string): string[] {
  const words = command.split(shellWordBreak).filter((word) => word !== "" && !word.startsWith(optionPrefix) && !globWord.test(word));
  return [...new Set(workspacePaths(location, words.slice(0, maxNamedWords)).filter(isWorkingFile))];
}

/** Sources a shell command names, and the sources an `open-forge context` run printed. */
function shellReads(command: string, response: string): string[] {
  const named = [...command.matchAll(sourceInText)].map((match) => match[0]);
  if (!command.includes(cliName)) {
    return named;
  }
  const printed = [...response.matchAll(contextHeader)].flatMap((match) => match.groups?.["path"] ?? []);
  const fromJson = (parseContextResult(response.trim()) ?? []).map((source) => source.path);
  return [...named, ...printed, ...fromJson];
}

export function toolEffects(tool: ToolCall, directory: string, cwd: string = directory): ToolEffects {
  const location: ToolLocation = { directory, cwd };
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
    const reads = [...new Set(workspacePaths(location, shellReads(command, tool.response)).filter(isSourcePath))];
    return { ...noEffects, readSources: reads, readFiles: shellNamedFiles(location, command) };
  }
  return noEffects;
}
