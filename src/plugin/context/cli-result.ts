import { isRecord, parseJson, type JsonRecord } from "../json/json-value.ts";

/**
 * The `status` of a CLI JSON result. Completed results, with or without
 * warnings, and incomplete ones (exit codes 0, 2, and 3) carry a full answer.
 * Failed, invalid, blocked, and cancelled requests (1, 4, 5, and 130) carry
 * none, even when their `data` looks like an empty answer.
 */
export const CliStatus = {
  completed: "completed",
  completedWithWarnings: "completed-with-warnings",
  incomplete: "incomplete",
  failed: "failed",
  invalidInput: "invalid-input",
  blocked: "blocked",
  cancelled: "cancelled",
} as const;
export type CliStatus = (typeof CliStatus)[keyof typeof CliStatus];

const answeredStatuses: ReadonlySet<unknown> = new Set<CliStatus>([CliStatus.completed, CliStatus.completedWithWarnings, CliStatus.incomplete]);

/** Whether the CLI itself failed, as with settings it can't read. A refused request is something else: the next one may work. */
export function hasFailed(stdout: string): boolean {
  const result = parseJson(stdout);
  return !isRecord(result) || result["status"] === CliStatus.failed;
}

/** The `data` of a CLI JSON result from `command` that answered the request, or undefined for anything else. */
export function answeredData(stdout: string, command: string): JsonRecord | undefined {
  const result = parseJson(stdout);
  if (!isRecord(result) || result["command"] !== command || !answeredStatuses.has(result["status"])) {
    return undefined;
  }
  return isRecord(result["data"]) ? result["data"] : undefined;
}
