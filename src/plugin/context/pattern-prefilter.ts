import type { ConditionedSource } from "./applicability.ts";

/** Characters that begin or end glob syntax in an `applyTo` pattern. */
const globCharacters = ["*", "?", "[", "]", "{", "}"] as const;
const globCharacter = /[*?[\]{}]/u;
const separator = "/";

/** The index in UTF-16 units, as `slice` counts, so a pattern with characters outside the basic plane is cut in the right place. */
function lastGlobIndex(pattern: string): number {
  return Math.max(...globCharacters.map((character) => pattern.lastIndexOf(character)));
}

/**
 * Whether a working file could match an `applyTo` pattern. The CLI decides
 * real matches, so this test only rules out files that can't match: the
 * literal text before the pattern's first glob character must start the path,
 * and the literal text after its last one must end it. A separator beside the
 * glob is dropped, because `**` can stand for no folders at all. Letters are
 * compared without case, because `applyTo` matching is case-insensitive, like
 * an IDE's glob search, so the test stays a superset of the CLI's matches.
 */
export function couldMatch(pattern: string, path: string): boolean {
  const file = path.toLowerCase();
  const first = pattern.search(globCharacter);
  if (first < 0) {
    return pattern.toLowerCase() === file;
  }
  const prefix = pattern.slice(0, first);
  const suffix = pattern.slice(lastGlobIndex(pattern) + 1);
  const literalStart = prefix.endsWith(separator) ? prefix.slice(0, -separator.length) : prefix;
  const literalEnd = suffix.startsWith(separator) ? suffix.slice(separator.length) : suffix;
  return file.startsWith(literalStart.toLowerCase()) && file.endsWith(literalEnd.toLowerCase());
}

/** Conditioned sources whose every condition could match the working file. */
export function candidateSources(conditioned: readonly ConditionedSource[], path: string): readonly ConditionedSource[] {
  return conditioned.filter((source) => source.conditions.every((patterns) => patterns.some((pattern) => couldMatch(pattern, path))));
}
