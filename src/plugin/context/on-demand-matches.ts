import { isRecord } from "../json/json-value.ts";

/**
 * A source whose applyTo chain matches a working file but that routing
 * doesn't load, such as an untagged scope. `open-forge context --for` reports
 * it as a pointer, never with its body. `matchingPaths` are the working files
 * it matched.
 */
export type OnDemandMatch = {
  readonly path: string;
  readonly id: string;
  readonly description: string;
  readonly matchingPaths: readonly string[];
};

export const onDemandMatchesField = "onDemandMatches";

const isString = (value: unknown): value is string => typeof value === "string";

function parseMatch(value: unknown): OnDemandMatch[] {
  if (!isRecord(value)) {
    return [];
  }
  const { path, id, description } = value;
  const paths: unknown = value["matchingPaths"];
  if (!isString(path) || !isString(id) || !isString(description) || !Array.isArray(paths)) {
    return [];
  }
  const matchingPaths: unknown[] = paths;
  return matchingPaths.length > 0 && matchingPaths.every(isString) ? [{ path, id, description, matchingPaths }] : [];
}

/**
 * Read a context result's on-demand matches. A CLI older than the field
 * yields none, and a malformed item is skipped, because a pointer is a hint
 * the session can do without.
 */
export function parseOnDemandMatches(value: unknown): readonly OnDemandMatch[] {
  return Array.isArray(value) ? value.flatMap(parseMatch) : [];
}
