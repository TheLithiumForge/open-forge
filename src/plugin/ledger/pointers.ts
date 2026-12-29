import { hasSource, type Ledger } from "./ledger.ts";

/** An on-demand source to point at, with the working files it matches that no earlier pointer named. */
export type Pointer = {
  readonly path: string;
  readonly files: readonly string[];
};

/**
 * The pointers still worth sending: sources the session doesn't have, loaded
 * or listed, each with only the files no earlier pointer named for it.
 */
export function newPointers(ledger: Ledger, candidates: readonly Pointer[]): readonly Pointer[] {
  return candidates.flatMap(({ path, files }) => {
    const named = ledger.pointed[path] ?? [];
    const fresh = files.filter((file) => !named.includes(file));
    return hasSource(ledger, path) || fresh.length === 0 ? [] : [{ path, files: fresh }];
  });
}

/** Record pointers that went out. Pointing loads nothing, so the generation stays. */
export function recordPointers(ledger: Ledger, pointers: readonly Pointer[]): Ledger {
  const pointed: Record<string, readonly string[]> = { ...ledger.pointed };
  for (const { path, files } of pointers) {
    pointed[path] = [...new Set([...(pointed[path] ?? []), ...files])];
  }
  return { ...ledger, pointed };
}
