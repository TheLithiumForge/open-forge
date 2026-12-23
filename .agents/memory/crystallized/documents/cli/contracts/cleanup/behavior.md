---
open-forge:
  description: Accepted technology-neutral catalogue, deletion, safety, monotonic recovery, and conformance for cleanup
  responsibility: Define how cleanup forms one recognized default-all plan, deletes only verified eligible recovery bundles and drafts, and reports partial results
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Cleanup, Behavior, Mutation, Recovery, Safety, Determinism, CurrentTruth]
---

# Cleanup Behavior Contract

`cleanup` deletes recognized final recovery bundles and drafts for the selected workspace.

Cleanup runs without calling Doctor, Repair, Index, lifecycle, package or Gate 6 operations, even internally.

See the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

Carry and revalidate the layout observation while retaining the recorded recovery locations and existing catalogue-validation rules. Never reinterpret a recovery path through the content layout.

## Operation Flow And Invariants

Cleanup follows one complete typed flow:

```text
validated command input
  -> exact selected workspace and local recovery root
  -> complete current filtered exact-name candidate catalogue
  -> deterministic ordered candidate plan
  -> preflight
  -> dry-run, empty no-op, or same-workspace lease acquisition
  -> final under-lease catalogue and expected-state revalidation
  -> per-bundle-or-draft revalidation and deletion
  -> per-effect verification and monotonic result formation
  -> one typed result
```

The operation satisfies these invariants:

- Bare `cleanup` catalogues all exact-name recovery final and draft candidates
  associated with the selected workspace. It never converts the
  request into artifact selection, a wizard, prompting, or a broad filesystem
  delete.
- An eligible item is either a verified final ordinary file or an ordinary
  exact-name draft in the selected normalized workspace bucket and passes final
  validation while Cleanup holds the same-workspace `WorkspaceLockLease`.
- Apply the [catalogue rules](interface.md#recognized-catalogue) to each store. Never infer attribution or extract a link. If another writer holds the workspace lock, delete nothing.
- Workspace files, raw evidence and snapshots, source and managed content,
  workspace settings, ownership locks and receipts, generated navigation,
  build outputs,
  package caches, logs, unknown support items, and arbitrary filesystem content
  remain outside the catalogue. Cleanup never recursively removes a support
  artifact tree.
- The complete catalogue and deterministic ordered plan exist before the first
  effect. Dry-run and application use the same request, facts, plan, ordering,
  expected-state facts, and preflight.
- An empty catalogue is a verified complete no-op without a lease. No deletion
  begins until Cleanup acquires the same-workspace lease, re-enumerates the
  selected bucket once, filters exact final and draft names, and compares that
  candidate set and its relevant path, kind, and integrity facts with the planned
  catalogue. A new, removed, or changed exact-name candidate or failure to acquire
  the lease prevents deletion in that store. Unknown names remain outside the comparison.
- Once deletion begins, verified deletion is monotonic. Cleanup does not create
  a recovery bundle, staging copy, receipt, journal, or tombstone merely to delete
  an eligible bundle or draft and does not reverse a deletion it has verified.

The last invariant is a cleanup-only support-artifact exception. Other CLI
writes retain their accepted immutable recovery-bundle and residual-preservation
rules.

## Request And Workspace Resolution

Request resolution:

1. Accepts only direct root `cleanup` with `--dry-run` and shared global flags.
2. Rejects operands, artifact IDs and paths, selectors, profiles, age or glob
   expressions, aliases, unknown flags, and generic apply or delete forms.
3. Resolves shared `--help` and `--version` before workspace selection or domain
   work. Command-specific input with either terminal mode is invalid.
4. Collapses repeated `--dry-run` presence to one idempotent Boolean choice.
   Shared flag repetition retains its own contract.
5. Selects exactly the process current working directory or the exact
   `--workspace <path>` value. It does not search parent directories, choose a
   Git or package root, follow a nested `.agents` directory, or infer a
   workspace from an artifact path.

Human, TTY, JSON, and other non-interactive requests reach the same normalized
domain request. No request mode prompts or supplies a missing selector because
cleanup has no selector.

Cleanup uses the existing `WorkspaceLockLease` for cooperating-process
exclusion. It writes no marker, PID, journal, or lock metadata, never deletes
the lock file, and makes no activity inference. Exact lock identity, storage,
handle, and lifetime mechanics follow the [Mutation And Recovery Technical
Design](../../technical-designs/mutation-and-recovery.md).

## Current Facts And Catalogue Coverage

The resolver establishes a complete current catalogue by filtering exact
selected-workspace final and draft names, then determining each candidate's kind
and integrity. The [Mutation And Recovery Technical
Design](../../technical-designs/mutation-and-recovery.md) defines the realization
of names, storage, and schema; the observable facts below are fixed by this
Behavior Contract.

For every exact-name candidate admitted to the catalogue, current facts include:

- final or draft kind and exact-name Open Forge provenance;
- the associated operation, valid immutable typed attribution for a verified
  current-v1 final, and ordered target entries when the bundle requires them;
- exact association with the selected normalized physical workspace path;
- exact direct-child path, deterministic name, and current file kind;
- the deletion verification condition; and
- `Verified`, `Malformed` (including unattributed), `Unsupported`, or `Unavailable`
  semantic integrity for a final, or the exact `Incomplete` draft name and
  ordinary-kind fact for a draft. Draft facts remain path-only.

Verify the ordered ZIP entry names and counts against the manifest, then check the exact payload bytes, lengths and hashes under the catalogue rules. Keep the validated entry state pairs and the Library operation and trusted workspace subject.

The resolver does not use age, extension, suffix, location, proximity,
temporary-looking names, directory membership, or matching bytes as a substitute
for positive provenance. It does not recursively classify arbitrary support
trees.

Unknown or differently named material is preserved and excluded from the
catalogue and its equality checks. If the selected workspace bucket cannot be
enumerated, result formation uses `incomplete`. For each candidate, apply the integrity and deletion rules independently of user content. Attribution contributes only to final integrity. Require the selected bucket and name, command intent, same-workspace lease and final revalidation before deletion.

## Selection And Plan Formation

The planner selects every verified final ordinary file and ordinary exact-name
draft. It retains a readable ordinary malformed final as a non-deletion warning
preservation entry so independently eligible items can proceed. It does not
select a subset to avoid a blocking exact-name candidate, rank items by age or
name, or treat a recommendation as input.

It forms one deterministic ordered plan containing, for each selected bundle or
draft:

- the exact direct-child path, deterministic name, and bundle or draft kind;
- the required same-workspace lease boundary and final integrity condition;
- the deletion effect and exact ordering position; and
- the immediate revalidation and post-deletion verification conditions.

The plan contains no recovery-bundle-creation effect, staging effect, lifecycle
effect, receipt publication, journal, tombstone, or hidden command invocation.
Each planned verified final or ordinary draft is one eligible deletion boundary
only at its exact deterministic path; Cleanup never broadens that boundary to a
containing directory, follows an entry or link, or removes unknown or
user-created content.

No exact-name candidate is silently omitted. A readable ordinary malformed final
remains reported and preserved, is excluded from the deletion plan, and does not
block independently eligible deletion. An unsupported, unavailable, unreadable,
non-ordinary, or unsafe candidate remains reported and preserved, is excluded
from the deletion plan, and blocks deletion in that store. A catalogue coverage failure
before effects is `incomplete` and prevents writes in that store.

## Preflight And Dry Run

Preflight validates the complete plan before the first deletion. It checks every
exact direct-child path and ordinary file kind, semantic final-ZIP validation
where applicable, and deletion verification condition. Before lease acquisition,
it does not claim final deletion eligibility.

Dry-run consumes the exact application request, current candidate catalogue,
plan, ordering, and preflight. It lists every exact-name candidate, its integrity
condition, and either its eligible deletion effect or its blocking preservation
condition. Every planned effect remains contingent on application acquiring the
same-workspace lease and passing final under-lease validation. Dry-run then stops
before lease acquisition, deletion, or any persistent effect. It does not create
a recovery bundle or draft, temporary file, staging copy, receipt, journal,
tombstone, or residual marker. A readable ordinary malformed final remains a
warning preservation condition in the result; planned deletions alone do not
form `completed-with-warnings`.

## Application, Revalidation, And Verification

When application is selected, use one lease across the stores and one frozen
deletion session per store. Apply the following checks separately to each store:

1. If both stores are available and empty, return the verified complete
   no-op without acquiring a lease. Keep unavailable coverage visible.
2. Acquire one live `WorkspaceLockLease` for the exact selected workspace and
   hold it through all deletion and verification work. If acquisition fails or a
   cooperating mutator owns the lease, perform no deletion.
3. Require matching legacy lock authority before deleting from the legacy store.
   Under the lease, re-enumerate each selected store's workspace bucket once, filter the
   same exact final and draft names, and compare the candidate set and its
   relevant path, kind, and integrity facts with the planned catalogue. A new,
   removed, or changed exact-name candidate blocks; unknown or differently named
   items remain outside the comparison.
4. Immediately before each deletion, repeat semantic validation for a final ZIP
   or the exact path/name/kind check for a draft.
5. If the filtered under-lease candidate set differs from the planned catalogue
   or validation fails before the first deletion, stop deletion in that store.
   The result keeps its blocked or incomplete cause. A later ordinary deletion
   or verification failure stops further effects in that store and reports
   prior verified deletions and remaining paths.
6. Delete only the exact current path with ordinary `File.Delete`.
7. Verify absence immediately after each effect, then retain the exact deleted,
   remaining, preserved, and residual paths in the typed result.

Cleanup does not reverse a verified deletion. An unexpected deletion or
verification failure after effects begin stops further effects and forms
`failed`; already verified deletions remain desired effects. A caller
cancellation forms `cancelled` when no stronger unsafe residual condition
applies, with every verified deletion and every remaining or preserved artifact
reported. A later invocation never reuses this plan.

The operation does not create a recovery bundle or draft to justify or reverse
its own eligible bundle or draft deletions. This is the only accepted monotonic
recovery exception and does not alter the recovery behavior of other operations.

## Idempotence And Fresh Repetition

After successful application, a repeat resolves a fresh current filtered
catalogue. If no exact-name candidate exists, it forms a complete verified no-op
without prompting and without a mutation path. A blocking exact-name candidate
is not an empty no-op merely because it is ineligible. Cleanup does not use a
receipt, tombstone, journal, saved plan, absence alone, or prior result to
manufacture provenance.

Unknown, differently named, and otherwise ineligible content remains excluded by
the fresh catalogue and untouched.

## Result Formation And Status

One typed result records the selected workspace, normalized request, complete
filtered exact-name candidate-catalogue facts, deterministic eligible plan,
preflight, lease acquisition and final under-lease candidate/fact comparison when
application reaches deletion, every planned effect, every verified deletion,
remaining and preserved items, residual facts, verification or cancellation
events, and semantic status. The result does not claim that cleanup interpreted
content or migration intent.

Result formation follows the Interface meanings:

- A complete dry-run plan, a complete verified application, and a complete
  verified empty catalogue are `completed` unless a retained readable ordinary
  malformed final supplies the accepted warning condition.
- A readable ordinary malformed final is preserved and reported as a warning;
  independently verified eligible removals may complete, producing
  `completed-with-warnings` (Attention2/exit 2). Planned deletions or other
  preserved exclusions alone do not create that status.
- Safe but incomplete required catalogue enumeration is `incomplete` before
  effects.
- Invalid request input is `invalid-input` before catalogue work.
- Failure to acquire the required same-workspace lease; an unsupported,
  unavailable, unreadable, non-ordinary, or unsafe exact-name candidate; or a
  new, removed, or changed exact-name candidate or relevant fact under lease is
  `blocked` when safe classification is available. A readable ordinary
  malformed final is the narrow warning exception above and is not `blocked` by
  itself.
- An unexpected partial deletion or verification event is `failed`.
- Cancellation without a stronger unsafe residual condition is `cancelled`.

For ordinary conditions, precedence from strongest to weakest is `blocked`,
`incomplete`, `completed-with-warnings`, then `completed`. Invalid input stops
first. `failed` and `cancelled` retain their event meaning.

## Presentation Relationship

Minimal, standard, full, debug, and JSON renderers consume the same typed result.
They do not rerun catalogue enumeration, planning, preflight, deletion, or
verification. Presentation may change framing or density only; it cannot change
the selected default-all catalogue, hide an exact effect, change status, or
erase a remaining or residual item.

## Behavioral Conformance

Run the [public verification cases](interface.md#verification-requirements) in real isolated workspaces. Test filesystem identity, workspace association and both store locations. Also check these cases.

- Check the exact names, file kinds and integrity of all final and draft candidates. Verify both complete and incomplete residual state.
- If local storage is unavailable, report the limit without scanning the workspace recursively.
- After interruption or failure, keep verified deletions and report residual state. Rerun from a fresh catalogue.
- Repeat a complete no-op without deleting a later replacement.
- Test normal status precedence and bounded diagnostics. Rule out any Gate 6 documentation, history or release cleanup.

## Related Sources

- [Cleanup Interface Contract](interface.md)
- [Cleanup Command Contract Set](_cleanup.md)
- [Global CLI Flags Behavior](../shared/global-flags/behavior.md)
- [Doctor Behavior Contract](../doctor/behavior.md)
- [Repair Behavior Contract](../repair/behavior.md)
- [CLI Command Contract Set — Behavior Contract](../../command-contract-set.md#behavior-contract)
- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Recovery Stores

Each store has a frozen plan and deletion session. Local deletion can complete when legacy coverage or matching legacy lock authority is unavailable.
