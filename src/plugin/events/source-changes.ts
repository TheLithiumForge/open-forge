import { hashText } from "../context/source-files.ts";
import { markReported, removeSources, SourceOrigin, type HashedSource, type Ledger, type ListedSource } from "../ledger/ledger.ts";
import { forgetConditions } from "../ledger/rule-checks.ts";
import { changedNotice, goneNotice } from "../notices/notice-text.ts";
import type { EventResult, Workspace } from "./workspace.ts";

/**
 * Keep listed sources current. A gone one is dropped. A changed rule is
 * dropped too, and the generation grows, so the next check of a matching file
 * lists or delivers its new version. A changed startup source stays listed
 * with its new hash, because the startup set never returns as rules.
 */
function refreshListed(workspace: Workspace, ledger: Ledger): Ledger {
  const listed: Record<string, ListedSource> = {};
  let dropped = false;
  for (const [path, source] of Object.entries(ledger.listed)) {
    const text = workspace.readFile(path);
    const hash = text === undefined ? undefined : hashText(text);
    if (hash !== undefined && (hash === source.hash || source.origin === SourceOrigin.startup)) {
      listed[path] = { ...source, hash };
    } else {
      dropped = true;
    }
  }
  return { ...ledger, listed, generation: dropped ? ledger.generation + 1 : ledger.generation };
}

/**
 * Compare every loaded source with the file on disk. A changed source is
 * reported once, and the ledger keeps the version the agent read. A missing
 * source is reported and dropped. Both can change which rules apply, so the
 * conditions are read again.
 */
export function checkSourceChanges(workspace: Workspace, ledger: Ledger): EventResult {
  const changed: HashedSource[] = [];
  const gone: string[] = [];
  for (const [path, source] of Object.entries(ledger.sources)) {
    const text = workspace.readFile(path);
    const hash = text === undefined ? undefined : hashText(text);
    if (hash === undefined) {
      gone.push(path);
    } else if (hash !== source.hash && hash !== source.reported) {
      changed.push({ path, hash });
    }
  }
  const current = refreshListed(workspace, removeSources(markReported(ledger, changed), gone));
  return {
    ledger: changed.length + gone.length === 0 ? current : forgetConditions(current),
    sources: [],
    notices: [changedNotice(changed.map((entry) => entry.path)), goneNotice(gone)].filter((notice) => notice !== ""),
  };
}
