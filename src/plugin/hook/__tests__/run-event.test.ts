import assert from "node:assert/strict";
import { test } from "node:test";
import { memoryWorkspace, messageOf, SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { SessionSource, startSession } from "../../events/session-start.ts";
import { Harness, PluginEvent } from "../../harness.ts";
import type { HookInput } from "../hook-input.ts";
import { runEvent, type PlacedEvent } from "../run-event.ts";

const sessionId = "session-1";
const agentId = "agent-1";

const readTool = (agent: string | undefined): HookInput => ({
  sessionId,
  agentId: agent,
  subagentType: undefined,
  cwd: workspaceDirectory,
  source: undefined,
  tools: [{ name: "view", input: { path: WorkingFile.readme }, response: "" }],
});

const placed = (event: PluginEvent, harness: Harness, input: HookInput): PlacedEvent => ({ event, harness, input, tools: input.tools, isReturning: false });

test("the first tool event of a session the plugin joined late delivers the startup set", () => {
  const workspace = memoryWorkspace();
  const input = readTool(undefined);
  const result = runEvent(placed(PluginEvent.afterTool, Harness.copilot, input), workspace, undefined, true);
  const sessionStart = startSession(workspace, SessionSource.startup, undefined);
  assert.deepEqual(messageOf(result), messageOf(sessionStart));
  assert.deepEqual(result.ledger.sources, sessionStart.ledger.sources);
});

test("a Copilot subagent's first tool event records the startup set its start already delivered", () => {
  const workspace = memoryWorkspace();
  const input = readTool(agentId);
  const result = runEvent(placed(PluginEvent.afterTool, Harness.copilot, input), workspace, undefined, true);
  assert.deepEqual(messageOf(result), []);
  assert.ok(result.ledger.sources[SourcePath.loader] !== undefined);
});

test("a subagent whose start delivered nothing gets the startup set with its first tool", () => {
  const input = readTool(agentId);
  for (const [harness, event] of [
    [Harness.claude, PluginEvent.afterTool],
    [Harness.codex, PluginEvent.beforeTool],
  ] as const) {
    const workspace = memoryWorkspace();
    const result = runEvent(placed(event, harness, input), workspace, undefined, true);
    assert.deepEqual(messageOf(result), messageOf(startSession(workspace, SessionSource.startup, undefined)), harness);
  }
});
