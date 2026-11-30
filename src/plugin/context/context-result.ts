import { isRecord, type JsonRecord } from "../json/json-value.ts";
import { answeredData } from "./cli-result.ts";

/** One source returned by `open-forge context`, in loading order. */
export type ContextSource = {
  readonly path: string;
  readonly text: string;
};

export const contextCommandName = "context";

function isPart(value: unknown): value is JsonRecord {
  return isRecord(value) && typeof value["part"] === "string";
}

/** A part the source doesn't have, such as absent frontmatter, carries a state and no text. */
function partText(part: JsonRecord): string {
  return typeof part["text"] === "string" ? part["text"] : "";
}

function parseSource(value: unknown): ContextSource | undefined {
  if (!isRecord(value) || typeof value["path"] !== "string" || !Array.isArray(value["parts"])) {
    return undefined;
  }
  const parts: unknown[] = value["parts"];
  if (!parts.every(isPart)) {
    return undefined;
  }
  const texts = parts.map(partText).filter((text) => text !== "");
  return { path: value["path"], text: texts.join("\n") };
}

/**
 * Read the JSON result of `open-forge context --format json`.
 * Returns undefined when the output isn't a readable context result, or the
 * request failed, such as for a selected source that doesn't exist.
 */
export function parseContextResult(stdout: string): readonly ContextSource[] | undefined {
  const sources = answeredData(stdout, contextCommandName)?.["sources"];
  if (!Array.isArray(sources)) {
    return undefined;
  }
  const parsed = sources.map(parseSource);
  return parsed.every((source) => source !== undefined) ? parsed : undefined;
}
