import { isRecord, parseJson, type JsonRecord } from "../json/json-value.ts";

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
 * Returns undefined when the output isn't a readable context result.
 */
export function parseContextResult(stdout: string): readonly ContextSource[] | undefined {
  const result = parseJson(stdout);
  if (!isRecord(result) || result["command"] !== contextCommandName || !isRecord(result["data"])) {
    return undefined;
  }
  const sources = result["data"]["sources"];
  if (!Array.isArray(sources)) {
    return undefined;
  }
  const parsed = sources.map(parseSource);
  return parsed.every((source) => source !== undefined) ? parsed : undefined;
}
