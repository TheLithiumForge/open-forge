import type { ContextResult } from "../context/context-result.ts";
import { isSafeCliArgument } from "../context/open-forge-cli.ts";
import { candidateSources } from "../context/pattern-prefilter.ts";
import { addSources, hasSource, listSources, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { markChecked, needsRuleCheck, withConditions } from "../ledger/rule-checks.ts";
import { budgetBeside } from "../notices/fit-notices.ts";
import { joinNotices, readRuleIntroduction, repeatedRulesNotice, ruleIntroduction } from "../notices/notice-text.ts";
import { packedParts, packSources } from "../notices/pack-sources.ts";
import { pointOnDemand } from "./on-demand-pointers.ts";
import { hashSources, splitAlreadyRead, type EventResult, type Workspace } from "./workspace.ts";

/** A folder's catalogue is `_{folder}.md`, or a document that was there before: a README, an index or a references page. */
const entrypointName = /^(?:_.*|readme|index|references)\.md$/iu;
/** The answer when no file needs the CLI. */
const nothingToCheck: ContextResult = { sources: [], pendingConditions: [], onDemandMatches: [] };
/** A shell command can name many files; only the first existing ones are checked as read files. */
export const maxReadFiles = 32;

/**
 * An entrypoint selects its scope, so loaded entrypoints are the only sources
 * the applyTo check passes to the CLI. The CLI adds the startup set itself.
 */
function isEntrypoint(path: string): boolean {
  return entrypointName.test(path.split("/").at(-1) ?? "");
}

/** The ledger with the workspace's conditioned sources, read through the CLI the first time. */
function withKnownConditions(workspace: Workspace, ledger: Ledger): Ledger {
  if (ledger.conditions !== null) {
    return ledger;
  }
  const conditions = workspace.readConditions();
  return conditions === undefined ? ledger : withConditions(ledger, conditions);
}

/**
 * Whether the CLI check could add anything for this file: some conditioned
 * source that the session doesn't have, loaded or listed, could match it.
 * Without known conditions, it could.
 */
function couldAddRules(ledger: Ledger, file: string): boolean {
  if (ledger.conditions === null) {
    return true;
  }
  return candidateSources(ledger.conditions, file).some((source) => !hasSource(ledger, source.path));
}

/**
 * Deliver the applyTo rules for working files the agent edited or read that
 * aren't loaded yet, then point at the on-demand sources that also match them.
 * Each file is checked once per ledger generation, and the CLI runs only when
 * a conditioned source the session doesn't have could match.
 */
export function checkRules(workspace: Workspace, ledger: Ledger, editedFiles: readonly string[], readFiles: readonly string[]): EventResult {
  const pending = (file: string): boolean => needsRuleCheck(ledger, file) && isSafeCliArgument(file);
  const edited = [...new Set(editedFiles)].filter(pending);
  const read = [...new Set(readFiles)].filter((file) => !edited.includes(file) && pending(file) && workspace.isFile(file)).slice(0, maxReadFiles);
  if (edited.length === 0 && read.length === 0) {
    return { ledger, sources: [], notices: [] };
  }
  const known = withKnownConditions(workspace, ledger);
  // Without known conditions, each check costs a CLI run, so only edited files are checked. Reads stay unchecked for a later edit.
  const answerable = known.conditions === null ? edited : [...edited, ...read];
  const files = answerable.filter((file) => couldAddRules(known, file));
  // The CLI refuses the whole request when one selected source is gone, so only entrypoints it can read are passed.
  const selected = sourcesWithOrigin(known, [SourceOrigin.read, SourceOrigin.rule]).filter((path) => isEntrypoint(path) && isSafeCliArgument(path) && workspace.isFile(path));
  const result = files.length === 0 ? nothingToCheck : workspace.readContext({ sources: selected, workingFiles: files });
  if (result === undefined) {
    return { ledger: known, sources: [], notices: [] };
  }
  // Sources the session already has, including startup sources listed by path, are never sent again as rules.
  const additions = result.sources.filter((source) => !hasSource(known, source.path));
  const { known: repeated, fresh } = splitAlreadyRead(workspace, known, additions);
  // Pointers name sources that aren't sent as rules now, so they don't depend on how the rules pack.
  const pointers = pointOnDemand(
    known,
    result.onDemandMatches.filter((match) => !additions.some((source) => source.path === match.path)),
  );
  const introduction = files.some((file) => edited.includes(file)) ? ruleIntroduction(fresh) : readRuleIntroduction(fresh);
  const companions = joinNotices([repeatedRulesNotice(repeated), pointers.notice]);
  const packed = packSources(introduction, fresh, budgetBeside(workspace.budget, companions));
  // Only bodies that went out count as loaded. A rule that fit only as a path is listed, so it goes out again only when it changes or after compaction.
  const loaded = [...repeated.map((source) => source.path), ...packed.included];
  const delivered = addSources(pointers.ledger, hashSources(workspace, loaded), SourceOrigin.rule);
  const withRules = listSources(delivered, hashSources(workspace, packed.listed), SourceOrigin.rule);
  const parts = packedParts(packed);
  return { ledger: markChecked(withRules, answerable), sources: parts.sources, notices: [...parts.notices, companions].filter((notice) => notice !== "") };
}
