import type { ContextSource } from "../context/context-result.ts";
import { messageSize } from "./message-size.ts";

/** Sources packed into one text: whole sources while they fit, then the rest as paths. */
export type PackedSources = {
  readonly text: string;
  readonly included: readonly string[];
  readonly listed: readonly string[];
};

const remainderIntroduction = "These sources didn't fit here. Read them next, in this order:";
const blockSeparator = "\n\n";

function sourceBlock(source: ContextSource): string {
  return `=== ${source.path} ===\n${source.text}`;
}

function remainderBlock(sources: readonly ContextSource[]): string[] {
  return sources.length === 0 ? [] : [[remainderIntroduction, ...sources.map((source) => `- ${source.path}`)].join("\n")];
}

function joinedSize(blocks: readonly string[]): number {
  return messageSize(blocks.join(blockSeparator));
}

/**
 * Pack sources in order after an introduction, within `budget` bytes.
 * A source goes in whole only when it fits together with the list of the
 * sources after it. Packing stops at the first that doesn't, so order holds.
 * `whenNoneFits` introduces the list of paths when not even the first one fits.
 */
export function packSources(introduction: string, sources: readonly ContextSource[], budget: number, whenNoneFits: string = introduction): PackedSources {
  if (sources.length === 0) {
    return { text: "", included: [], listed: [] };
  }
  const blocks = [introduction];
  let count = 0;
  for (const source of sources) {
    const candidate = [...blocks, sourceBlock(source), ...remainderBlock(sources.slice(count + 1))];
    if (joinedSize(candidate) > budget) {
      break;
    }
    blocks.push(sourceBlock(source));
    count += 1;
  }
  const rest = sources.slice(count);
  return {
    text: [...(count === 0 ? [whenNoneFits] : blocks), ...remainderBlock(rest)].join(blockSeparator),
    included: sources.slice(0, count).map((source) => source.path),
    listed: rest.map((source) => source.path),
  };
}

/** The packed text as part of a message. With whole sources it has to go out now, as a bare list of paths it can wait. */
export function packedParts({ text, included }: PackedSources): { readonly sources: readonly string[]; readonly notices: readonly string[] } {
  const parts = text === "" ? [] : [text];
  return included.length > 0 ? { sources: parts, notices: [] } : { sources: [], notices: parts };
}
