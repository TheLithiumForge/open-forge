import { Harness, PluginEvent } from "../harness.ts";

/** Event names Codex expects in `hookSpecificOutput.hookEventName`. Claude Code's differ only after tools. */
const codexEventName = {
  [PluginEvent.sessionStart]: "SessionStart",
  [PluginEvent.prompt]: "UserPromptSubmit",
  [PluginEvent.beforeTool]: "PreToolUse",
  [PluginEvent.afterTool]: "PostToolUse",
  [PluginEvent.subagent]: "SubagentStart",
  [PluginEvent.preCompact]: "PreCompact",
} as const satisfies Record<PluginEvent, string>;

export const hookEventName = {
  [Harness.codex]: codexEventName,
  [Harness.claude]: { ...codexEventName, [PluginEvent.afterTool]: "PostToolBatch" },
} as const satisfies Record<typeof Harness.codex | typeof Harness.claude, Record<PluginEvent, string>>;

/** Turn delivered text into the stdout a harness reads from a hook. */
export function renderHookOutput(harness: Harness, event: PluginEvent, text: string): string {
  // Claude Code reads PreCompact stdout as plain summary instructions.
  if (event === PluginEvent.preCompact) {
    return text;
  }
  switch (harness) {
    case Harness.claude:
    case Harness.codex:
      return text === "" ? "" : JSON.stringify({ hookSpecificOutput: { hookEventName: hookEventName[harness][event], additionalContext: text } });
    case Harness.copilot:
      return JSON.stringify(text === "" ? {} : { additionalContext: text });
  }
}
