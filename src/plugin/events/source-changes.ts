import { hashText } from "../context/source-files.ts";
import { removeSources, updateHashes, type HashedSource, type Ledger } from "../ledger/ledger.ts";
import { changedNotice, goneNotice } from "../notices/notice-text.ts";
import type { EventResult, Workspace } from "./workspace.ts";

/**
 * Compare every loaded source with the file on disk. A changed source is
 * reported once and gets its new hash. A missing source is reported and dropped.
 */
export function checkSourceChanges(workspace: Workspace, ledger: Ledger): EventResult {
  const changed: HashedSource[] = [];
  const gone: string[] = [];
  for (const [path, source] of Object.entries(ledger.sources)) {
    const text = workspace.readFile(path);
    if (text === undefined) {
      gone.push(path);
    } else if (hashText(text) !== source.hash) {
      changed.push({ path, hash: hashText(text) });
    }
  }
  return {
    ledger: removeSources(updateHashes(ledger, changed), gone),
    notices: [changedNotice(changed.map((entry) => entry.path)), goneNotice(gone)].filter((notice) => notice !== ""),
  };
}
