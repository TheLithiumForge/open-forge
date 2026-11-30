import { isRecord, parseJson, stringField } from "../json/json-value.ts";

export const indexCommandName = "index";

/** The planned groups in an Index dry run: Entries changes, metadata, and new entrypoints. */
const planGroups = ["changes", "metadata", "entrypoints"] as const;

function groupPaths(value: unknown): string[] {
  return Array.isArray(value) ? value.flatMap((entry) => (isRecord(entry) ? (stringField(entry, "path") ?? []) : [])) : [];
}

/**
 * Read the JSON result of `open-forge index --dry-run --format json` as the
 * paths Index would change. An empty list means navigation is current.
 */
export function parseIndexPlan(stdout: string): readonly string[] | undefined {
  const result = parseJson(stdout);
  if (!isRecord(result) || result["command"] !== indexCommandName || !isRecord(result["data"])) {
    return undefined;
  }
  const data = result["data"];
  return [...new Set(planGroups.flatMap((group) => groupPaths(data[group])))];
}
