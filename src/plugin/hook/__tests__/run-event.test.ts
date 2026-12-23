import assert from "node:assert/strict";
import { test } from "node:test";
import { memoryWorkspace, SourcePath, WorkingFile, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { SessionSource, startSession } from "../../events/session-start.ts";
import { Harness, PluginEvent } from "../../harness.ts";
import type { HookInput } from "../hook-input.ts";
import { runEvent } from "../run-event.ts";

const sessionId = "session-1";
const agentId = "agent-1";

const readTool = (agent: string | undefined): HookInput => ({
  sessionId,
  agentId: agent,
  subagentType: undefined,
  cwd: workspaceDirectory,
  source: undefined,
  tool: { name: "view", input: { path: WorkingFile.readme }, response: "" },
});

test("the first tool event of a session the plugin joined late delivers the startup set", () => {
  const workspace = memoryWorkspace();
  const result = runEvent(PluginEvent.afterTool, Harness.copilot, readTool(undefined), workspace, undefined, true);
  const sessionStart = startSession(workspace, SessionSource.startup, undefined);
  assert.deepEqual(result.notices, sessionStart.notices);
  assert.deepEqual(result.ledger.sources, sessionStart.ledger.sources);
});

test("a Copilot subagent's first tool event records the startup set its start already delivered", () => {
  const workspace = memoryWorkspace();
  const result = runEvent(PluginEvent.afterTool, Harness.copilot, readTool(agentId), workspace, undefined, true);
  assert.deepEqual(result.notices, []);
  assert.ok(result.ledger.sources[SourcePath.loader] !== undefined);
});
