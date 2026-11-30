import { parseContextResult } from "../context/context-result.ts";
import { isSourcePath } from "../context/source-files.ts";
import { isWorkingFile, workspacePaths, type ToolLocation } from "./tool-location.ts";

const cliName = "open-forge";
const sourceInText = /[^\s'"`;|&<>()]*\.agents[\\/][^\s'"`;|&<>()]*?\.md\b/giu;
const contextHeader = /^=== (?<path>\S+)(?: \([^)]*\))? ===$/gmu;
/** Shell words that can't be part of a plain path, and characters a glob would expand. */
const shellWordBreak = /[\s'"`;|&<>()=,]+/u;
const globWord = /[*?[\]{}$]/u;
const optionPrefix = "-";
/** A long script has many words; only the first ones are tried as file names. The rule check caps the files that exist. */
const maxNamedWords = 512;
const byteOrderMark = /^\uFEFF/u;
const lineBreak = /\r\n?/gu;

/** Text with Unix line ends and no surrounding whitespace, as shells and harnesses may print it differently. */
function plainText(text: string): string {
  return text.replace(byteOrderMark, "").replace(lineBreak, "\n").trim();
}

/** Words of a shell command that could name a working file. The caller checks that each exists. */
function namedFiles(location: ToolLocation, command: string): string[] {
  const words = command.split(shellWordBreak).filter((word) => word !== "" && !word.startsWith(optionPrefix) && !globWord.test(word));
  return [...new Set(workspacePaths(location, words.slice(0, maxNamedWords)).filter(isWorkingFile))];
}

/**
 * Sources a shell command named and whose whole text its output shows. Naming a
 * source, as `git status -- <path>` does, doesn't put it in context.
 */
function shownSources(location: ToolLocation, command: string, response: string): string[] {
  const output = plainText(response);
  const named = workspacePaths(
    location,
    [...command.matchAll(sourceInText)].map((match) => match[0]),
  ).filter(isSourcePath);
  return named.filter((path) => {
    const text = plainText(location.readFile(path) ?? "");
    return text !== "" && output.includes(text);
  });
}

/** Sources an `open-forge context` run printed, in text or JSON form. */
function printedSources(location: ToolLocation, command: string, response: string): string[] {
  if (!command.includes(cliName)) {
    return [];
  }
  const headers = [...response.matchAll(contextHeader)].flatMap((match) => match.groups?.["path"] ?? []);
  const fromJson = (parseContextResult(response.trim())?.sources ?? []).map((source) => source.path);
  return workspacePaths(location, [...headers, ...fromJson]).filter(isSourcePath);
}

/** What a shell command read: sources its output showed, and working files it names, which may not exist. */
export type ShellReads = {
  readonly readSources: readonly string[];
  readonly readFiles: readonly string[];
};

export function shellReads(location: ToolLocation, command: string, response: string): ShellReads {
  const readSources = [...new Set([...shownSources(location, command, response), ...printedSources(location, command, response)])];
  return { readSources, readFiles: namedFiles(location, command) };
}
