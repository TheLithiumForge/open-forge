import { isRecord, parseJson, stringField } from "../json/json-value.ts";

export const findCommandName = "find";

/** Find reports a conditioned source as pending when no working file was supplied. */
export const pendingState = "pending";

/**
 * A source with an `applyTo` condition. `conditions` holds the pattern list of
 * every source in its route chain that declares one. A working file must match
 * one pattern from each list.
 */
export type ConditionedSource = {
  readonly path: string;
  readonly conditions: readonly (readonly string[])[];
};

const isString = (value: unknown): value is string => typeof value === "string";

function patternLists(value: unknown): string[][] {
  if (!Array.isArray(value)) {
    return [];
  }
  return value.flatMap((condition) => (isRecord(condition) && Array.isArray(condition["patterns"]) ? [condition["patterns"].filter(isString)] : []));
}

function conditionedSource(match: unknown): ConditionedSource[] {
  if (!isRecord(match) || !isRecord(match["applicability"])) {
    return [];
  }
  const path = stringField(match, "path");
  const applicability = match["applicability"];
  const conditions = patternLists(applicability["conditions"]);
  return path === undefined || applicability["state"] !== pendingState || conditions.length === 0 ? [] : [{ path, conditions }];
}

/**
 * Read the JSON result of `open-forge find --detail standard --format json` as
 * the sources whose loading depends on a working file. Unconditioned sources
 * and malformed conditions are left out, as the CLI leaves them out of matches.
 */
export function parseConditionedSources(stdout: string): readonly ConditionedSource[] | undefined {
  const result = parseJson(stdout);
  if (!isRecord(result) || result["command"] !== findCommandName || !isRecord(result["data"])) {
    return undefined;
  }
  const matches = result["data"]["matches"];
  return Array.isArray(matches) ? matches.flatMap(conditionedSource) : undefined;
}
