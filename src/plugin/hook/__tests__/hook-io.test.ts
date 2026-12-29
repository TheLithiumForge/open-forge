import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { test } from "node:test";
import { fileURLToPath } from "node:url";
import { editorTool, patchTool, rawInputField } from "../../events/tool-paths.ts";
import { Harness, parseHarness, parsePluginEvent, PluginEvent } from "../../harness.ts";
import { isRecord, stringField } from "../../json/json-value.ts";
import { SourcePath, workspaceDirectory } from "../../__tests__/memory-workspace.ts";
import { parseHookInput } from "../hook-input.ts";
import { hookEventName, renderHookOutput } from "../hook-output.ts";

const sessionId = "session-1";
const agentId = "agent-1";
const toolName = "Read";
const toolResponse = "file text";
const copilotHooksFile = join(dirname(fileURLToPath(import.meta.url)), "..", "..", "hooks", "copilot-hooks.json");

test("Claude Code and Codex input uses snake_case fields", () => {
  const stdin = JSON.stringify({ session_id: sessionId, cwd: workspaceDirectory, tool_name: toolName, tool_input: { file_path: SourcePath.memory }, tool_response: toolResponse });
  const input = parseHookInput(stdin, "");
  assert.equal(input.sessionId, sessionId);
  assert.equal(input.cwd, workspaceDirectory);
  assert.deepEqual(input.tools, [{ name: toolName, input: { file_path: SourcePath.memory }, response: toolResponse }]);
});

test("Claude Code reports every tool call of one step together, with the text the model saw", () => {
  const stdin = JSON.stringify({
    session_id: sessionId,
    tool_calls: [
      { tool_name: toolName, tool_input: { file_path: SourcePath.memory }, tool_response: toolResponse },
      { tool_name: "Bash", tool_input: { command: "ls" }, tool_response: [{ type: "text", text: toolResponse }] },
    ],
  });
  assert.deepEqual(parseHookInput(stdin, "").tools, [
    { name: toolName, input: { file_path: SourcePath.memory }, response: toolResponse },
    { name: "Bash", input: { command: "ls" }, response: toolResponse },
  ]);
});

test("Copilot input uses camelCase fields, with tool arguments as a JSON string and a result object", () => {
  const stdin = JSON.stringify({
    sessionId,
    cwd: workspaceDirectory,
    toolName,
    toolArgs: JSON.stringify({ path: SourcePath.memory }),
    toolResult: { textResultForLlm: toolResponse },
  });
  assert.deepEqual(parseHookInput(stdin, "").tools, [{ name: toolName, input: { path: SourcePath.memory }, response: toolResponse }]);
});

test("Copilot tool arguments sent as plain text, such as a patch, are kept as one field", () => {
  const patch = `*** Begin Patch\n*** Add File: ${SourcePath.memory}\n*** End Patch`;
  for (const toolArgs of [patch, JSON.stringify(patch)]) {
    const stdin = JSON.stringify({ sessionId, toolName: patchTool, toolArgs });
    assert.deepEqual(parseHookInput(stdin, "").tools[0]?.input, { [rawInputField]: patch });
  }
});

test("the Copilot after-tool matcher covers its patch and text editor tools", () => {
  const hooks: unknown = JSON.parse(readFileSync(copilotHooksFile, "utf8"));
  const matcher = isRecord(hooks) && isRecord(hooks["hooks"]) && Array.isArray(hooks["hooks"]["postToolUse"]) ? hooks["hooks"]["postToolUse"][0] : undefined;
  const pattern = isRecord(matcher) ? stringField(matcher, "matcher") : undefined;
  // Copilot compiles the matcher as ^(?:PATTERN)$ against the full tool name.
  const matches = new RegExp(`^(?:${pattern ?? ""})$`, "u");
  assert.ok([patchTool, editorTool].every((name) => matches.test(name)));
});

test("an event inside a subagent carries its agent ID in either spelling", () => {
  assert.equal(parseHookInput(JSON.stringify({ session_id: sessionId, agent_id: agentId }), "").agentId, agentId);
  assert.equal(parseHookInput(JSON.stringify({ sessionId, agentId }), "").agentId, agentId);
  assert.equal(parseHookInput(JSON.stringify({ sessionId }), "").agentId, undefined);
});

test("a subagent event carries its type, and a main session started as an agent does not", () => {
  const subagentType = "Explore";
  assert.equal(parseHookInput(JSON.stringify({ session_id: sessionId, agent_id: agentId, agent_type: subagentType }), "").subagentType, subagentType);
  assert.equal(parseHookInput(JSON.stringify({ session_id: sessionId, agent_type: subagentType }), "").subagentType, undefined);
});

test("unreadable input falls back to the process directory and no tool", () => {
  const input = parseHookInput("not json", workspaceDirectory);
  assert.equal(input.cwd, workspaceDirectory);
  assert.deepEqual(input.tools, []);
});

test("Claude Code and Codex output names the event, and empty text prints nothing", () => {
  for (const harness of [Harness.claude, Harness.codex] as const) {
    for (const event of Object.values(PluginEvent).filter((candidate) => candidate !== PluginEvent.preCompact)) {
      assert.deepEqual(JSON.parse(renderHookOutput(harness, event, toolResponse)), {
        hookSpecificOutput: { hookEventName: hookEventName[harness][event], additionalContext: toolResponse },
      });
      assert.equal(renderHookOutput(harness, event, ""), "");
    }
  }
});

test("pre-compact output is plain text, which Claude Code reads as summary instructions", () => {
  assert.equal(renderHookOutput(Harness.claude, PluginEvent.preCompact, toolResponse), toolResponse);
});

test("Copilot output is top-level additional context, or an empty object", () => {
  assert.deepEqual(JSON.parse(renderHookOutput(Harness.copilot, PluginEvent.afterTool, toolResponse)), { additionalContext: toolResponse });
  assert.deepEqual(JSON.parse(renderHookOutput(Harness.copilot, PluginEvent.afterTool, "")), {});
});

test("only known harness and event names are accepted", () => {
  assert.deepEqual(Object.values(Harness).map(parseHarness), Object.values(Harness));
  assert.deepEqual(Object.values(PluginEvent).map(parsePluginEvent), Object.values(PluginEvent));
  assert.equal(parseHarness(undefined), undefined);
  assert.equal(parsePluginEvent(toolName), undefined);
});
