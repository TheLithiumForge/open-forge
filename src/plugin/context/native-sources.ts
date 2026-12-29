import { Harness } from "../harness.ts";

export const agentsFile = "AGENTS.md";
export const claudeFile = "CLAUDE.md";

const claudeImportLine = /^@(?<path>\S+)$/u;
const currentDirectoryPrefix = "./";
/** Claude Code starts these built-in subagents without `CLAUDE.md`. */
const agentsWithoutClaudeFile: ReadonlySet<string> = new Set(["Explore", "Plan"]);

/** Whether the harness gives this agent the project's own instruction files. `subagentType` names the subagent, if any. */
export function readsInstructionFiles(harness: Harness, subagentType: string | undefined): boolean {
  return harness !== Harness.claude || subagentType === undefined || !agentsWithoutClaudeFile.has(subagentType);
}

/** Paths a `CLAUDE.md` imports with standalone `@path` lines. */
export function claudeImports(claudeText: string): readonly string[] {
  return claudeText
    .split(/\r?\n/u)
    .map((line) => claudeImportLine.exec(line.trim())?.groups?.["path"])
    .filter((path) => path !== undefined)
    .map((path) => (path.startsWith(currentDirectoryPrefix) ? path.slice(currentDirectoryPrefix.length) : path));
}

/**
 * Startup sources the harness puts in context without the plugin, in the
 * workspace where the session starts. Claude Code loads what `CLAUDE.md`
 * imports. Codex and Copilot read `AGENTS.md`.
 */
export function nativelyLoadedPaths(harness: Harness, claudeText: string | undefined): ReadonlySet<string> {
  switch (harness) {
    case Harness.claude:
      return new Set(claudeText === undefined ? [] : claudeImports(claudeText));
    case Harness.codex:
    case Harness.copilot:
      return new Set([agentsFile]);
  }
}
