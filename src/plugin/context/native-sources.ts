import { Harness } from "../harness.ts";

export const agentsFile = "AGENTS.md";
export const claudeFile = "CLAUDE.md";

const claudeImportLine = /^@(?<path>\S+)$/u;
const currentDirectoryPrefix = "./";
/** Claude Code starts these built-in subagents without `CLAUDE.md`. */
const agentsWithoutClaudeFile: ReadonlySet<string> = new Set(["Explore", "Plan"]);

/** Paths a `CLAUDE.md` imports with standalone `@path` lines. */
export function claudeImports(claudeText: string): readonly string[] {
  return claudeText
    .split(/\r?\n/u)
    .map((line) => claudeImportLine.exec(line.trim())?.groups?.["path"])
    .filter((path) => path !== undefined)
    .map((path) => (path.startsWith(currentDirectoryPrefix) ? path.slice(currentDirectoryPrefix.length) : path));
}

/**
 * Startup sources the harness already puts in context without the plugin.
 * Claude Code loads what `CLAUDE.md` imports, except in its Explore and Plan
 * subagents, so `subagentType` names the subagent the event is for. Codex and Copilot read `AGENTS.md`.
 */
export function nativelyLoadedPaths(harness: Harness, claudeText: string | undefined, subagentType?: string): ReadonlySet<string> {
  switch (harness) {
    case Harness.claude:
      return new Set(claudeText === undefined || (subagentType !== undefined && agentsWithoutClaudeFile.has(subagentType)) ? [] : claudeImports(claudeText));
    case Harness.codex:
    case Harness.copilot:
      return new Set([agentsFile]);
  }
}
