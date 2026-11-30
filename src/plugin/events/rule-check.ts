import { isSafeCliArgument } from "../context/open-forge-cli.ts";
import { candidateSources } from "../context/pattern-prefilter.ts";
import { addSources, SourceOrigin, sourcesWithOrigin, type Ledger } from "../ledger/ledger.ts";
import { markChecked, needsRuleCheck, withConditions } from "../ledger/rule-checks.ts";
import { readRuleIntroduction, ruleIntroduction } from "../notices/notice-text.ts";
import { packSources } from "../notices/pack-sources.ts";
import { hashSources, type EventResult, type Workspace } from "./workspace.ts";

const entrypointPrefix = "_";
/** A shell command can name many files; only the first existing ones are checked as read files. */
export const maxReadFiles = 32;

/**
 * An entrypoint selects its scope, so loaded entrypoints are the only sources
 * the applyTo check passes to the CLI. The CLI adds the startup set itself.
 */
function isEntrypoint(path: string): boolean {
  return (path.split("/").at(-1) ?? "").startsWith(entrypointPrefix);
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
 * source that isn't loaded could match it. Without known conditions, it could.
 */
function couldAddRules(ledger: Ledger, file: string): boolean {
  if (ledger.conditions === null) {
    return true;
  }
  return candidateSources(ledger.conditions, file).some((source) => ledger.sources[source.path] === undefined);
}

/**
 * Deliver the applyTo rules for working files the agent edited or read that
 * aren't loaded yet. Each file is checked once per ledger generation, and the
 * CLI runs only when a conditioned source that isn't loaded could match.
 */
export function checkRules(workspace: Workspace, ledger: Ledger, editedFiles: readonly string[], readFiles: readonly string[]): EventResult {
  const pending = (file: string): boolean => needsRuleCheck(ledger, file) && isSafeCliArgument(file);
  const edited = [...new Set(editedFiles)].filter(pending);
  const read = [...new Set(readFiles)].filter((file) => !edited.includes(file) && pending(file) && workspace.isFile(file)).slice(0, maxReadFiles);
  if (edited.length === 0 && read.length === 0) {
    return { ledger, notices: [] };
  }
  const known = withKnownConditions(workspace, ledger);
  // Without known conditions, each check costs a CLI run, so only edited files are checked. Reads stay unchecked for a later edit.
  const answerable = known.conditions === null ? edited : [...edited, ...read];
  const files = answerable.filter((file) => couldAddRules(known, file));
  // The CLI refuses the whole request when one selected source is gone, so only entrypoints it can read are passed.
  const selected = sourcesWithOrigin(known, [SourceOrigin.read, SourceOrigin.rule]).filter((path) => isEntrypoint(path) && isSafeCliArgument(path) && workspace.isFile(path));
  const result = files.length === 0 ? [] : workspace.readContext({ sources: selected, workingFiles: files })?.sources;
  if (result === undefined) {
    return { ledger: known, notices: [] };
  }
  const additions = result.filter((source) => known.sources[source.path] === undefined);
  const introduction = files.some((file) => edited.includes(file)) ? ruleIntroduction(additions) : readRuleIntroduction(additions);
  const packed = packSources(introduction, additions, workspace.budget);
  // Only bodies that went out count as loaded. While a rule is only listed by path, its files stay unchecked, so the next read or edit lists or delivers it again.
  const withRules = addSources(known, hashSources(workspace, packed.included), SourceOrigin.rule);
  const checked = packed.listed.length === 0 ? answerable : answerable.filter((file) => !files.includes(file));
  return { ledger: markChecked(withRules, checked), notices: packed.text === "" ? [] : [packed.text] };
}
