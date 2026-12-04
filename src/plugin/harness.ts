/** Agent harnesses whose hooks this plugin answers. */
export const Harness = {
  claude: "claude",
  codex: "codex",
  copilot: "copilot",
} as const;
export type Harness = (typeof Harness)[keyof typeof Harness];

/** Harness-neutral events. Each harness's hook file maps its own events onto these. */
export const PluginEvent = {
  sessionStart: "session-start",
  prompt: "prompt",
  beforeTool: "before-tool",
  afterTool: "after-tool",
  subagent: "subagent",
  /** Before compaction. Its output steers the summary instead of reaching the agent. */
  preCompact: "pre-compact",
} as const;
export type PluginEvent = (typeof PluginEvent)[keyof typeof PluginEvent];

const harnesses: readonly Harness[] = Object.values(Harness);
const pluginEvents: readonly PluginEvent[] = Object.values(PluginEvent);

export function parseHarness(value: string | undefined): Harness | undefined {
  return harnesses.find((harness) => harness === value);
}

export function parsePluginEvent(value: string | undefined): PluginEvent | undefined {
  return pluginEvents.find((event) => event === value);
}
