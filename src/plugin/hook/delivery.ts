import { Harness, PluginEvent } from "../harness.ts";

/**
 * Whether the harness passes added context to the model on each event.
 * Notices from an event that doesn't deliver wait for the next one that does.
 * Codex 0.164.0 ignored PostToolUse context in one live session on 2026-11-22.
 * Current Codex documentation says PostToolUse and SubagentStart context reach
 * the model, and these entries stay off until a live session confirms that.
 * Copilot drops config hook output for userPromptSubmitted. Pre-compact
 * output steers the summary, so it never carries notices for the agent.
 */
export const deliversContext = {
  [Harness.claude]: {
    [PluginEvent.sessionStart]: true,
    [PluginEvent.prompt]: true,
    [PluginEvent.beforeTool]: false,
    [PluginEvent.afterTool]: true,
    [PluginEvent.subagent]: true,
    [PluginEvent.preCompact]: false,
  },
  [Harness.codex]: {
    [PluginEvent.sessionStart]: true,
    [PluginEvent.prompt]: true,
    [PluginEvent.beforeTool]: true,
    [PluginEvent.afterTool]: false,
    [PluginEvent.subagent]: false,
    [PluginEvent.preCompact]: false,
  },
  [Harness.copilot]: {
    [PluginEvent.sessionStart]: true,
    [PluginEvent.prompt]: false,
    [PluginEvent.beforeTool]: false,
    [PluginEvent.afterTool]: true,
    [PluginEvent.subagent]: true,
    [PluginEvent.preCompact]: false,
  },
} as const satisfies Record<Harness, Record<PluginEvent, boolean>>;

/**
 * The tool phase in which each harness checks applyTo rules for edited files:
 * the phase whose context reaches the model. In every harness that context
 * arrives with the edit's result, so rules follow the first edit.
 */
export const ruleCheckEvent = {
  [Harness.claude]: PluginEvent.afterTool,
  [Harness.codex]: PluginEvent.beforeTool,
  [Harness.copilot]: PluginEvent.afterTool,
} as const satisfies Record<Harness, PluginEvent>;

/**
 * Characters of context each harness keeps from one hook message.
 * Claude Code keeps 10,000 characters and Copilot 10 KB for postToolUse.
 * The Codex hook file raises its limit to 8,000 tokens.
 */
export const ContextBudget = {
  [Harness.claude]: 9_500,
  [Harness.codex]: 30_000,
  [Harness.copilot]: 9_500,
} as const satisfies Record<Harness, number>;
