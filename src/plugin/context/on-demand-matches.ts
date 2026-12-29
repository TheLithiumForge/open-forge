import { isRecord, isString } from "../json/json-value.ts";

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
 * Read valid pointers from the optional on-demand matches array. A missing
 * array yields no pointers. A malformed item is skipped individually.
 */
export function parseOnDemandMatches(value: unknown): readonly OnDemandMatch[] {
  return Array.isArray(value) ? value.flatMap(parseMatch) : [];
}
