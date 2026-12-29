import type { PendingCondition, ResolvedSource } from "../context/context-result.ts";

/**
 * Notice wording. Claude Code advises factual statements over imperative
 * instructions in hook context, so each notice says what is true and what
 * the agent can do with it.
 */

export const startupIntroduction =
  "Open Forge loaded this workspace's startup context for this session. The sources below are already read. Follow them, and read one again only when it changes.";

export const startupTooLongIntroduction = "This is an Open Forge workspace. Its startup context is too long for this message, so nothing below is read yet.";

export const compactionIntroduction =
  "Open Forge restored this workspace's startup context after compaction, together with the sources loaded during the latest prompt. The sources below are already read.";

export const subagentIntroduction =
  "Open Forge loaded this workspace's startup context for this subagent. The sources below are already read. Follow them, and read one again only when it changes.";

/** The work reached another workspace, such as a second worktree, whose startup sources the session has already read. */
export function sameStartupNotice(directory: string): string {
  return `The work reached the Open Forge workspace at ${directory}. Its startup context has the same text as the one this session already read, so it applies there too and isn't repeated.`;
}

/** The work reached another workspace, and some of its startup sources differ from what the session has read. */
export function arrivalIntroduction(directory: string): string {
  return `The work reached the Open Forge workspace at ${directory}. The startup sources that have the same text as the ones this session already read apply there too and aren't repeated. The sources below are different there and already read. Follow them for the files of that workspace.`;
}

/** The agent touched a file of another workspace while its own folder stayed where it was. */
export function visitNotice(directory: string, differing: readonly string[]): string {
  return withPaths(
    `This file belongs to the Open Forge workspace at ${directory}. These startup sources there differ from what this session has read. Read them before you change files there:`,
    differing,
  );
}

/** Paths in notices are relative, so a message about a workspace the agent isn't in says where they start. */
export function elsewhereNotice(directory: string): string {
  return `The paths in this message start at ${directory}.`;
}

export const unavailableNotice =
  "This is an Open Forge workspace, but the plugin couldn't load its startup context, because the open-forge CLI is missing or failed. `open-forge --version` shows which. AGENTS.md describes how to load the context by hand.";

function pathList(paths: readonly string[]): string {
  return paths.map((path) => `- ${path}`).join("\n");
}

function withPaths(sentence: string, paths: readonly string[]): string {
  return paths.length === 0 ? "" : `${sentence}\n${pathList(paths)}`;
}

/** One line per rule: the working files its applyTo chain matched, or why the CLI included it with the others. */
function ruleLines(rules: readonly ResolvedSource[]): string {
  return rules
    .map((rule) => {
      if (rule.matchingPaths.length > 0) {
        return `- ${rule.path} applies to ${rule.matchingPaths.join(", ")}`;
      }
      return rule.includedBecause.length === 0 ? `- ${rule.path} is required with them` : `- ${rule.path} is required with them: ${rule.includedBecause.join("; ")}`;
    })
    .join("\n");
}

/**
 * Every harness delivers tool-hook context with the tool's result, so rules
 * for a file arrive after its first edit has run.
 */
export function ruleIntroduction(rules: readonly ResolvedSource[]): string {
  return `These Open Forge sources apply to the working files named beside them through their applyTo conditions. They arrived with the result of the first edit to these files, so that edit was made without them. Check it against them and correct it where it doesn't follow them.\n${ruleLines(rules)}`;
}

/** Rules found through a read arrive with the read's result, before any edit. */
export function readRuleIntroduction(rules: readonly ResolvedSource[]): string {
  return `These Open Forge sources apply to the working files named beside them through their applyTo conditions. Follow them when you change or review these files.\n${ruleLines(rules)}`;
}

/** Rules for the working files whose text the session already read in another workspace, such as a second worktree. */
export function repeatedRulesNotice(rules: readonly ResolvedSource[]): string {
  return rules.length === 0 ? "" : `These Open Forge sources apply too. This session already read the same text in another workspace, so it isn't repeated:\n${ruleLines(rules)}`;
}

/** An on-demand source a rule check points at, with the working files it matches. */
export type PointerLine = {
  readonly path: string;
  readonly description: string;
  readonly files: readonly string[];
};

/** On-demand sources whose applyTo matches a working file. They stay unloaded until the agent reads one. */
export function onDemandNotice(pointers: readonly PointerLine[]): string {
  const files = [...new Set(pointers.flatMap((pointer) => pointer.files))];
  return withPaths(
    `These on-demand Open Forge sources also match ${files.join(", ")} through applyTo. They aren't loaded. Read one when the change needs it:`,
    pointers.map((pointer) => `${pointer.path} - ${pointer.description} (${pointer.files.join(", ")})`),
  );
}

/** Rules the startup set requires once a working file matches, which Context reports as pending without one. */
export function pendingRulesNotice(pending: readonly PendingCondition[]): string {
  return withPaths(
    "These Open Forge rules apply when you create or edit matching files. Read each one before you change a file that matches its patterns:",
    pending.map((condition) => `${condition.source} (applies to ${condition.patterns.join(", ")})`),
  );
}

export function resumeNotice(startupPaths: readonly string[]): string {
  return withPaths(
    "Open Forge loaded this workspace's startup context earlier in this session. These startup sources are in the conversation. Read any that are missing:",
    startupPaths,
  );
}

export function releasedNotice(paths: readonly string[]): string {
  return withPaths(
    "Compaction removed these Open Forge sources, which were loaded before the latest prompt. They are no longer in context. Read one again only if the work returns to it:",
    paths,
  );
}

export function changedNotice(paths: readonly string[]): string {
  return withPaths("These loaded Open Forge sources changed on disk since they were read. The version in context is out of date:", paths);
}

export function goneNotice(paths: readonly string[]): string {
  return withPaths("These loaded Open Forge sources no longer exist. Their content in context no longer applies:", paths);
}

export function parentSourcesNotice(paths: readonly string[]): string {
  return withPaths("The parent session also loaded these Open Forge sources for its task. Read the ones this task needs:", paths);
}

export function staleNavigationNotice(paths: readonly string[]): string {
  return withPaths(
    "Generated Open Forge navigation is out of date after edits to sources in this session. Entries are generated from source frontmatter, so `open-forge index` updates them, and a dry run shows the plan first. It would change:",
    paths,
  );
}

/** Instructions Claude Code uses for its compaction summary. */
export function compactionInstructions(taskSources: readonly string[]): string {
  const keep =
    "Open Forge restores this workspace's startup context and the Open Forge sources loaded during the latest prompt after compaction, so the summary doesn't need their text. Keep which Open Forge sources the current task relied on and why, which applyTo rules applied to which files, and decisions the user accepted.";
  return taskSources.length === 0 ? keep : `${keep}\nOpen Forge sources the task loaded beyond startup:\n${pathList(taskSources)}`;
}

export const noticeSeparator = "\n\n";

/** Join non-empty notices into one delivery. */
export function joinNotices(notices: readonly string[]): string {
  return notices.filter((notice) => notice !== "").join(noticeSeparator);
}
