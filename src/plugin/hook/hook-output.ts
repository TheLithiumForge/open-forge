import { Harness, PluginEvent } from "../harness.ts";

/** Event names Claude Code and Codex expect in `hookSpecificOutput.hookEventName`. */
export const hookEventName = {
  [PluginEvent.sessionStart]: "SessionStart",
  [PluginEvent.prompt]: "UserPromptSubmit",
  [PluginEvent.beforeTool]: "PreToolUse",
  [PluginEvent.afterTool]: "PostToolUse",
  [PluginEvent.subagent]: "SubagentStart",
  [PluginEvent.preCompact]: "PreCompact",
} as const satisfies Record<PluginEvent, string>;

/** Turn delivered text into the stdout a harness reads from a hook. */
export function renderHookOutput(harness: Harness, event: PluginEvent, text: string): string {
  // Claude Code reads PreCompact stdout as plain summary instructions.
  if (event === PluginEvent.preCompact) {
    return text;
  }
  switch (harness) {
    case Harness.claude:
    case Harness.codex:
      return text === "" ? "" : JSON.stringify({ hookSpecificOutput: { hookEventName: hookEventName[event], additionalContext: text } });
    case Harness.copilot:
      return JSON.stringify(text === "" ? {} : { additionalContext: text });
  }
}
