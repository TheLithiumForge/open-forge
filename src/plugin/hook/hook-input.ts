import { rawInputField, type ToolCall } from "../events/tool-paths.ts";
import { isRecord, parseJson, stringField, type JsonRecord } from "../json/json-value.ts";

export type HookInput = {
  readonly sessionId: string;
  /** Set for events inside a Claude Code or Copilot subagent, whose ledger is kept apart from the parent's. */
  readonly agentId: string | undefined;
  /** The kind of subagent, such as Explore. Undefined outside a subagent. */
  readonly subagentType: string | undefined;
  readonly cwd: string;
  /** Why the session started: startup, new, resume, fork, clear, or compact. */
  readonly source: string | undefined;
  /** The tool calls the event is about. Claude Code reports every call of one step together. */
  readonly tools: readonly ToolCall[];
};

const unknownSession = "unknown";

/** Copilot sends tool arguments as a JSON string, and a patch tool may send plain text, which is kept as one field. */
function toolInput(value: unknown): JsonRecord {
  const parsed = typeof value === "string" ? (parseJson(value) ?? value) : value;
  if (typeof parsed === "string") {
    return { [rawInputField]: parsed };
  }
  return isRecord(parsed) ? parsed : {};
}

/** Claude Code sends text or a list of content blocks, Codex text or `{ stdout }`, and Copilot `{ textResultForLlm }`. */
function toolResponse(value: unknown): string {
  if (typeof value === "string") {
    return value;
  }
  if (Array.isArray(value)) {
    return value.flatMap((block) => (isRecord(block) ? (stringField(block, "text") ?? []) : [])).join("\n");
  }
  return isRecord(value) ? (stringField(value, "stdout", "textResultForLlm", "text_result_for_llm") ?? "") : "";
}

function toolCall(input: JsonRecord): ToolCall | undefined {
  const name = stringField(input, "tool_name", "toolName");
  if (name === undefined) {
    return undefined;
  }
  return {
    name,
    input: toolInput(input["tool_input"] ?? input["toolArgs"]),
    response: toolResponse(input["tool_response"] ?? input["toolResult"]),
  };
}

/** Claude Code lists the calls of one step in `tool_calls`. The other harnesses describe one call in the input itself. */
function toolCalls(input: JsonRecord): readonly ToolCall[] {
  const batch = input["tool_calls"];
  return (Array.isArray(batch) ? batch.filter(isRecord) : [input]).flatMap((call) => toolCall(call) ?? []);
}

/** Read hook input from Claude Code and Codex (snake_case) or Copilot (camelCase). */
export function parseHookInput(stdin: string, fallbackCwd: string): HookInput {
  const parsed = parseJson(stdin);
  const input = isRecord(parsed) ? parsed : {};
  const agentId = stringField(input, "agent_id", "agentId");
  return {
    sessionId: stringField(input, "session_id", "sessionId") ?? unknownSession,
    agentId,
    // Claude Code also sends agent_type for a main session started with --agent, which is not a subagent.
    subagentType: agentId === undefined ? undefined : stringField(input, "agent_type", "agentType"),
    cwd: stringField(input, "cwd") ?? fallbackCwd,
    source: stringField(input, "source"),
    tools: toolCalls(input),
  };
}
