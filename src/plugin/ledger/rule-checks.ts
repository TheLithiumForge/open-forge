import type { ConditionedSource } from "../context/applicability.ts";
import type { Ledger } from "./ledger.ts";

export function markChecked(ledger: Ledger, workingFiles: readonly string[]): Ledger {
  const checked = { ...ledger.checked, ...Object.fromEntries(workingFiles.map((file) => [file, ledger.generation])) };
  return { ...ledger, checked };
}

export function needsRuleCheck(ledger: Ledger, workingFile: string): boolean {
  return ledger.checked[workingFile] !== ledger.generation;
}

/** Keep the workspace's conditioned sources for the rest of the session. */
export function withConditions(ledger: Ledger, conditions: readonly ConditionedSource[]): Ledger {
  return { ...ledger, conditions };
}

/**
 * A changed source can change any applyTo condition, so the conditions are read
 * again when next needed, and files checked under the old ones are checked again.
 */
export function forgetConditions(ledger: Ledger): Ledger {
  return { ...ledger, conditions: null, generation: ledger.generation + 1 };
}
