import { parseContextResult } from "../context/context-result.ts";
import { isOutsideAgentsFolder, sourcePaths, workspacePaths, type ToolLocation } from "./tool-location.ts";

const cliName = "open-forge";
const markdownInText = /[^\s'"`;|&<>()]+?\.md\b/giu;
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
  return [...new Set(workspacePaths(location, words.slice(0, maxNamedWords)).filter(isOutsideAgentsFolder))];
}

/**
 * Whether a tool's output shows every line of a source. A failed read shows
 * none and a partial one misses some. Readers may number the lines, so each
 * line is looked for by itself.
 */
export function showsWhole(source: string | undefined, output: string): boolean {
  const lines = plainText(source ?? "")
    .split("\n")
    .map((line) => line.trim())
    .filter((line) => line !== "");
  return lines.length > 0 && lines.every((line) => output.includes(line));
}

/**
 * Sources a shell command named and whose whole text its output shows. Naming a
 * source, as `git status -- <path>` does, doesn't put it in context.
 */
function shownSources(location: ToolLocation, command: string, response: string): string[] {
  const named = workspacePaths(
    location,
    [...command.matchAll(markdownInText)].map((match) => match[0]),
  );
  return sourcePaths(location, named).filter((path) => showsWhole(location.readFile(path), response));
}

/** Sources an `open-forge context` run printed, in text or JSON form. */
function printedSources(location: ToolLocation, command: string, response: string): string[] {
  if (!command.includes(cliName)) {
    return [];
  }
  const headers = [...response.matchAll(contextHeader)].flatMap((match) => match.groups?.["path"] ?? []);
  const fromJson = (parseContextResult(response.trim())?.sources ?? []).map((source) => source.path);
  return sourcePaths(location, workspacePaths(location, [...headers, ...fromJson]));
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
