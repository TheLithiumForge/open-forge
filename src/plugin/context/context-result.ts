import { isRecord, isString, parseJson, type JsonRecord } from "../json/json-value.ts";
import { answeredData } from "./cli-result.ts";
import { onDemandMatchesField, parseOnDemandMatches, type OnDemandMatch } from "./on-demand-matches.ts";

/** One source returned by `open-forge context`, in loading order. */
export type ContextSource = {
  readonly path: string;
  readonly text: string;
};

/**
 * A source as `open-forge context --detail standard` returns it. `matchingPaths`
 * are the working files that satisfy its whole applyTo chain, empty for a
 * source without one, and `includedBecause` says why the CLI included it.
 */
export type ResolvedSource = ContextSource & {
  readonly matchingPaths: readonly string[];
  readonly includedBecause: readonly string[];
};

export const contextCommandName = "context";

function stringList(value: unknown): readonly string[] {
  return Array.isArray(value) ? value.filter(isString) : [];
}

function isPart(value: unknown): value is JsonRecord {
  return isRecord(value) && typeof value["part"] === "string";
}

/** A part the source doesn't have, such as absent frontmatter, carries a state and no text. */
function partText(part: JsonRecord): string {
  return typeof part["text"] === "string" ? part["text"] : "";
}

function parseSource(value: unknown): ResolvedSource | undefined {
  if (!isRecord(value) || typeof value["path"] !== "string" || !Array.isArray(value["parts"])) {
    return undefined;
  }
  const parts: unknown[] = value["parts"];
  if (!parts.every(isPart)) {
    return undefined;
  }
  const texts = parts.map(partText).filter((text) => text !== "");
  const applicability = value["applicability"];
  return {
    path: value["path"],
    text: texts.join("\n"),
    matchingPaths: isRecord(applicability) ? stringList(applicability["matchingPaths"]) : [],
    includedBecause: stringList(value["includedBecause"]),
  };
}

/** An applyTo condition of a required source that waits for a working file, as Context reports it without one. */
export type PendingCondition = {
  readonly source: string;
  readonly patterns: readonly string[];
};

/**
 * The sources Context returned in loading order, the conditions still waiting
 * for a working file, and the on-demand sources that match a working file
 * without being loaded.
 */
export type ContextResult = {
  readonly sources: readonly ResolvedSource[];
  readonly pendingConditions: readonly PendingCondition[];
  readonly onDemandMatches: readonly OnDemandMatch[];
};

function parsePending(value: unknown): PendingCondition[] {
  if (!isRecord(value) || typeof value["source"] !== "string") {
    return [];
  }
  const patterns = stringList(value["patterns"]);
  return patterns.length === 0 ? [] : [{ source: value["source"], patterns }];
}

/**
 * The paths a refused request names, such as a README that Git ignores. They
 * can be left out, because the CLI doesn't know them as sources.
 */
export function parseRefusedPaths(stdout: string): readonly string[] {
  const result = parseJson(stdout);
  const findings = isRecord(result) ? result["findings"] : undefined;
  const subjects = Array.isArray(findings) ? findings.map((finding: unknown) => (isRecord(finding) ? finding["subject"] : undefined)) : [];
  return subjects.flatMap((subject) => (isRecord(subject) && typeof subject["path"] === "string" ? [subject["path"]] : []));
}

/**
 * Read the JSON result of `open-forge context --format json`.
 * Returns undefined when the output isn't a readable context result, or the
 * request failed, such as for a selected source that doesn't exist.
 */
export function parseContextResult(stdout: string): ContextResult | undefined {
  const data = answeredData(stdout, contextCommandName);
  const sources = data?.["sources"];
  if (data === undefined || !Array.isArray(sources)) {
    return undefined;
  }
  const parsed = sources.map(parseSource);
  const pending = data["pendingConditions"];
  const pendingConditions = Array.isArray(pending) ? pending.flatMap(parsePending) : [];
  const onDemandMatches = parseOnDemandMatches(data[onDemandMatchesField]);
  return parsed.every((source) => source !== undefined) ? { sources: parsed, pendingConditions, onDemandMatches } : undefined;
}
