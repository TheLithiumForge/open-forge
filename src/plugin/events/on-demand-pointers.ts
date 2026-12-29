import type { OnDemandMatch } from "../context/on-demand-matches.ts";
import type { Ledger } from "../ledger/ledger.ts";
import { newPointers, recordPointers } from "../ledger/pointers.ts";
import { onDemandNotice } from "../notices/notice-text.ts";

/** The ledger with the pointers recorded, and the notice that names them, empty when there are none. */
export type PointerStep = {
  readonly ledger: Ledger;
  readonly notice: string;
};

/**
 * Point at on-demand sources whose applyTo matches a checked file. Their
 * bodies never go out. A source the session has, loaded or listed, gets no
 * pointer, and a pointer names only files it didn't name before. Reading a
 * pointed source loads it like any other read.
 */
export function pointOnDemand(ledger: Ledger, matches: readonly OnDemandMatch[]): PointerStep {
  const pointers = newPointers(
    ledger,
    matches.map((match) => ({ path: match.path, files: match.matchingPaths })),
  );
  const descriptions = new Map(matches.map((match) => [match.path, match.description]));
  const lines = pointers.map((pointer) => ({ ...pointer, description: descriptions.get(pointer.path) ?? "" }));
  return { ledger: recordPointers(ledger, pointers), notice: onDemandNotice(lines) };
}
