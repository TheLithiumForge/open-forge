---
open-forge:
  description: Accepted current public interface for operand-free, lease-validated cleanup of recognized recovery bundles and drafts
  responsibility: Define cleanup's exact syntax, default-all catalogue, deletion authority, observable effects, statuses, and boundaries
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Cleanup, Interface, Mutation, Recovery, Safety, CurrentTruth]
---

# Cleanup Interface Contract

`cleanup` deletes recognized final recovery bundles and drafts for the selected workspace.

See the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

Cleanup continues to inspect the fixed workspace and legacy recovery stores with a custom context folder. The folder choice adds no cleanup target.

For the checks before each deletion and the recovery exception, see the [Cleanup Behavior](behavior.md).

## Help

The purpose sentence is: Delete recognized completed recovery bundles and drafts for the selected workspace.

### Usage

```text
open-forge cleanup [options]
```

## Purpose And Operation Boundary

`cleanup` removes every verified recovery final or ordinary exact-name draft
associated with one exact selected workspace when the complete candidate set
remains eligible after final validation under the same-workspace lease. Bare
`cleanup` discovers the current filtered exact-name candidate catalogue and
applies one complete deletion plan per store. It does
not accept an artifact operand or selector, and it does not interpret user
content, migration intent, or recovery strategy.

The command is a direct root operation. Human, JSON, TTY, and other
non-interactive invocations use the same catalogue and deletion domain. A TTY
does not add a wizard or confirmation step. `--dry-run` is the only preview or
review mechanism.

## Syntax

```text
open-forge cleanup [--dry-run] [global flags]
```

The command has no child operations, aliases, or positional operands. The
shared [Global CLI Flags Interface](../shared/global-flags/interface.md) defines
`--workspace <path>`, `--format json`, `--detail <minimal|standard|full|debug>`, `--detail debug`,
`--help`, and `--version`. Their grammar, defaults, repetition, composition,
and terminal behavior apply without local redefinition.

`--help` and `--version` stop before workspace selection and cleanup work.
Command-specific input is invalid with either terminal mode.

## Operands And Selection

Cleanup accepts no operands. Artifact IDs, paths, filenames, directory values,
selectors, globs, age expressions, profiles, and saved-plan references are not
alternate selection forms; they are invalid input.

The bare command catalogues workspace and legacy exact-name recovery candidates under the
boundary below. Only verified finals and ordinary exact-name drafts are selected
for deletion. Application deletes a selected candidate only after acquiring the
same-workspace lease and repeating final catalogue and expected-state validation.
It does not select all files,
support-artifact lookalikes, or a user-selected subset. There is no wizard,
prompt, confirmation flow, explicit-selection mode, or `--automatic` mode. JSON
and every non-interactive invocation use this same exact-name default-all
behavior.

## Flags

| Flag                | Role                       | Value                          | Omission                | Repetition and composition                                                                                      |
| ------------------- | -------------------------- | ------------------------------ | ----------------------- | --------------------------------------------------------------------------------------------------------------- |
| `--dry-run`         | Write policy               | Boolean                        | Application is selected | Repeats idempotently. It changes only whether effects are applied and never changes the catalogue or authority. |
| Shared global flags | Workspace and presentation | Defined by the shared contract | Shared defaults apply   | Shared repetition, ordering, composition, and terminal rules apply.                                             |

Cleanup has no `--force`, `--yes`, `--apply`, `--automatic`, age filter, glob,
recursive selector, artifact selector, saved plan, cleanup profile, or generic
delete flag. `--dry-run` is not an implicit plan command.

## Recognized Catalogue

| Artifact kind    | Candidate and eligibility facts                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        |
| ---------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Exact-name final | Semantic source-generated current schema-v1 validation, including the required immutable typed attribution, determines `Verified`, `Malformed`, `Unsupported`, or `Unavailable`. Only a `Verified` ordinary file is deletion-eligible. A readable ordinary `Malformed` final is reported as a warning, preserved, and may coexist with independently eligible removals; it is never deleted. Every other integrity or file-kind condition, including unsupported, unavailable, non-ordinary, unsafe, or unreadable state, is reported, preserved, and blocks deletion. |
| Exact-name draft | An ordinary direct-child file is exact-name, path-only `Incomplete` support data, never a recovery preparation, and is deletion-eligible; observers do not inspect or use its bytes for attribution. A non-ordinary or otherwise unsafe exact-name draft is reported, preserved, and blocks deletion.                                                                                                                                                                                                                                                                  |

A final needs schema `1`, valid immutable [attribution](../../technical-designs/mutation-and-recovery.md#schema-v1-attribution-vocabulary), allowed state pairs and valid ordered entries and payloads. A missing or invalid attribution makes a schema-1 final `Malformed`. An unknown version is `Unsupported`. Cleanup accepts no unknown value or fallback attribution. Never infer attribution, migrate, rewrite, repair or adopt a final. Cleanup recognizes only current schema v1. It has no v2, second reader, compatibility path or migration path.

For a Library final, require `producer: library` and operation `attach`, `sync` or `detach`. The subject kind must be `workspace` and its identity must equal the selected workspace key. An `ordinary-create` entry has prior state `Missing` and no prior payload. For `relative-file-link-create` and `relative-file-link-delete`, require the exact `relative-file-symbolic-link` kind and raw relative target with `/` separators. Reject absolute targets.

These facts check integrity only. Deletion also requires the exact bucket and name, cleanup intent, the same-workspace lease, a fresh enumeration under that lease and final semantic validation. Cleanup never extracts, resolves or follows a recorded link, reads source bytes as payload, applies or restores an entry, calls Repair or deletes a Library projection, Library record or source path.

Semantic final validation may stream each ZIP payload entry through fixed bounded
buffers solely to validate the exact declared length and lowercase SHA-256.
These create and link entries have no source payload. Link validation uses only the recorded kind and raw `/`-separated relative target.
Cleanup never extracts, discloses, renders, logs, returns, retains, or
materializes payload bytes, and validation memory remains independent of payload
size.

The selected workspace bucket and its exact final and draft names are
deterministic from the normalized physical workspace path key and operation ID.
Unknown or differently named direct children remain outside the filtered
candidate catalogue and its equality checks; they and all content outside that
bucket remain untouched.

Cooperating-process exclusion uses the existing same-workspace
`WorkspaceLockLease` through the persistent reusable lock file and
`FileShare.None`. If a cooperating mutator owns the lease, Cleanup performs no
deletion. Cleanup writes no marker, PID, journal, or lock metadata.

The catalogue excludes workspace files, raw evidence and snapshots, source
files, managed Framework or Extension content, workspace settings, ownership
locks and receipts, generated navigation, build outputs, package caches, logs, arbitrary
support files, lookalike items, and arbitrary filesystem content. Cleanup does
not recursively delete a support-artifact tree or infer provenance from a
parent directory.

## Deletion Consent And Preservation

Omitting `--dry-run` is explicit consent to discard every verified final and
ordinary exact-name draft for the selected workspace that remains eligible after
final under-lease validation. The command does not inspect user content to decide
whether it should be preserved, and it does not infer migration or recovery
intent.

The exact selected-workspace bucket, deterministic direct-child name, semantic
final validation when applicable, explicit command, and held same-workspace
lease supply deletion authority. Valid attribution only contributes to final
integrity and never supplies deletion authority. Lease contention prevents
acquisition and therefore all deletion. Any item whose current
facts are unknown or unsafe remains visible and untouched. A bundle associated
with an original workspace path after a workspace move is reportable but is not
auto-bound to the selected path and is not eligible through that selected path.

## Planning, Dry Run, And Application

Cleanup forms one complete filtered exact-name candidate catalogue and one
deterministic deletion plan per store before effects. Each catalogue includes every exact
named final or draft path and its observed kind and integrity condition. The plan
includes only verified final ordinary files and ordinary exact-name drafts, with
the required same-workspace lease boundary, deletion verification condition, and
result effect. Apply the [eligibility rules](#recognized-catalogue) separately in each store. If an exact-name candidate has changed, report it, keep it and stop deletion in that store.

`--dry-run` uses the same candidate catalogue, plan, deterministic ordering,
expected-state facts, and preflight as application. It lists every exact-name
candidate and identifies each eligible planned effect or blocking condition as
contingent on application acquiring the same-workspace lease and passing final
under-lease validation. It writes nothing,
acquires no lease, creates no recovery bundle or other cleanup artifact. A
readable ordinary `Malformed` final remains a warning preservation condition in
the dry-run result and does not prevent independently eligible effects from
being listed; planned deletions alone do not create `completed-with-warnings`.

Two available empty store catalogues form a verified complete no-op without a lease.
Before any deletion, Cleanup acquires one live same-workspace
`WorkspaceLockLease` and holds it through deletion and verification. It then
re-enumerates the selected bucket once under that lease, filters the same exact
final and draft names, and compares that candidate set and its relevant current
path, kind, and integrity facts with the planned catalogue. A new, removed, or
changed exact-name candidate blocks deletion; an unknown or differently named
item remains outside the comparison. Each final ZIP repeats the semantic
validation above immediately before effect; each draft repeats its exact
path/name/kind check. Cleanup calls ordinary `File.Delete` for each validated
path and verifies absence. If lease acquisition fails, a cooperating mutator owns
the lease, or the filtered under-lease candidate set differs from the planned
catalogue, Cleanup performs no deletion in that store. A later ordinary deletion or
verification failure stops deletion in that store and reports already verified deletions
and remaining paths.

Once deletion begins, cleanup has a narrow monotonic support-artifact
exception. It does not create a recovery bundle, staging copy, receipt, journal,
or tombstone just to delete eligible bundles or drafts, and it does not reverse
a deletion that it has already verified. This exception applies only to
cleanup; it does not weaken recovery for any other CLI write.

On failure or interruption, already verified deletions remain valid desired
effects. Unprocessed, remaining, and currently unsafe artifacts stay visible,
and residual facts are reported. A later invocation forms a fresh catalogue and
does not replay a saved plan.

## Recovery Store Boundaries

Each store uses the deterministic selected-workspace bucket and exact names
derived from the normalized physical workspace path. Manifest workspace
association and valid current-v1 attribution are required to verify a final.
They are not required to catalogue a draft or an invalid final.
The catalogue is a direct-child read, not a recursive workspace scan.

Cleanup never extracts, binds, restores, rolls back, or compensates for target effects. After a workspace move, it can report a bundle for the original path. Unknown, mismatched, differently keyed or differently named items stay outside the catalogue and untouched.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                                | Headline                                                                                                                                                   |   Exit | Stream           |
| ----------------------- | --------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- | -----: | ---------------- |
| completed               | empty catalogue                                                                                     | `No recovery data to remove.`                                                                                                                              |      0 | stdout           |
| completed               | removed                                                                                             | `Removed <N> recovery bundles and <K> unfinished drafts.` (omit a zero part; singular forms)                                                               |      0 | stdout           |
| completed (dry run)     | planned                                                                                             | `Would remove <N> recovery bundles and <K> unfinished drafts.`                                                                                             |      0 | stdout           |
| completed-with-warnings | readable ordinary malformed final retained; any independently eligible items are handled separately | normal cleanup headline plus the retained-candidate warning                                                                                                |      2 | stdout           |
| incomplete              | a store could not be read completely and nothing was removed                                        | `The recovery store could not be read completely. Nothing was removed.`                                                                                    |      3 | stdout           |
| incomplete or blocked   | one store was cleaned and the other could not be                                                    | `Removed <n> of <m> observed items. Other recovery stores could not be cleaned safely.` A preview says `Would remove`.                                     | 3 or 5 | stdout or stderr |
| invalid-input           | operand or bad flag                                                                                 | family                                                                                                                                                     |      4 | stderr           |
| blocked                 | Workspace lock acquisition failed                                                                   | Use the cause-specific `workspace-lock-unavailable` wording in the [shared operation contract](../../shared-operation-contract.md#shared-message-families) |      5 | stderr           |
| blocked                 | unsupported, unavailable, unreadable, non-ordinary, unsafe, or changed candidate                    | Identifies the preserved candidate and its actual blocking cause; states that nothing was removed.                                                         |      5 | stderr           |
| blocked                 | catalogue changed under the lock                                                                    | `Cannot clean up: the recovery store changed while cleanup was running. Nothing was removed.`                                                              |      5 | stderr           |
| failed                  | a deletion or verification failed after effects                                                     | `Cleanup stopped after removing <n> of <m> items.`                                                                                                         |      1 | stderr           |
| cancelled               | Ctrl+C                                                                                              | `Cleanup was cancelled after removing <n> of <m> items.` / `... Nothing was removed.`                                                                      |    130 | stderr           |

### Text by level

`minimal`, removed:

```text
Removed 2 recovery bundles and 1 unfinished draft.
  <store>/myrepo-2026-09-13T21-04-11.zip
  <store>/myrepo-2026-09-13T21-09-52.zip
  <store>/myrepo-2026-09-13T21-11-30.draft
```

`minimal`, dry run: the same rows under `Would remove ...` and `No files were
changed.`

`minimal`, partial (stderr):

```text
Cleanup stopped after removing 1 of 3 items.
  <path-1>   removed
  <path-2>   could not be removed: <reason>
  <path-3>   not started
Next: open-forge cleanup
```

`standard` adds `Workspace:` and per row the kind and origin: `(bundle from
update, verified)`, `(unfinished draft from extension install)`, and rows for
items seen but not eligible (`<path>  left in place: not recognized`).

`full` adds the lock and final-check facts in words and each item's
integrity check.

A readable ordinary malformed final is shown as a warning and remains in
place; independently verified eligible items may still be removed. Unsupported,
unavailable, unreadable, non-ordinary, unsafe, and changed candidates retain
the blocking result and no-delete rule.

### Transcript â€” completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-completed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Cleanup/__snapshots__/CleanupBeforeOutputSnapshotTests/RecoveryCatalogue/nothing-to-remove.minimal.txt).

### Transcript â€” completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-completed-with-warnings).

### Transcript â€” incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Cleanup/__snapshots__/CleanupBeforeOutputSnapshotTests/StoreUnreadable/store-unreadable.minimal.txt).

### Transcript â€” invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Cleanup/__snapshots__/CleanupBeforeOutputSnapshotTests/InvalidInput/invalid-input.standard.txt).

### Transcript â€” blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Cleanup/__snapshots__/CleanupBeforeOutputSnapshotTests/RecoveryCatalogue/lock-held.minimal.txt).

### Transcript â€” failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-failed).

### Transcript â€” cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#cleanup-cancelled). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Cleanup/__snapshots__/CleanupBeforeOutputSnapshotTests/CancelledBetweenRealDeletionStages/cancelled-partial.minimal.txt).

## Structured Output

### JSON data by level

| Level    | `data`                                                                               |
| -------- | ------------------------------------------------------------------------------------ |
| minimal  | `{ mode, items: [ { path, kind: "bundle" \| "draft", outcome } ] }`                  |
| standard | + per item `origin` (command), `integrity`, plus `notEligible: [ { path, reason } ]` |
| full     | + `lock`, `finalCheck` in words                                                      |

## Semantic Results

### Effects wording

`<path>  removed` / `would be removed` / `could not be removed: <reason>` /
`not started` / `left in place: <reason>`.

### Counts and limitations

`bundlesRemoved`, `draftsRemoved`, `itemsLeftInPlace`.

### Next rules

Partial, lock or changed -> `open-forge cleanup`; damaged -> a sentence;
completed -> none.

## Errors And Boundaries

### Findings catalogue

| Code                                   | Severity | Family                     | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | Next                           |
| -------------------------------------- | -------- | -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------ |
| cleanup.invalid-input                  | error    | invalid-input              |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |
| cleanup.workspace-unavailable          | error    | workspace-unavailable      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |
| cleanup.workspace-not-directory        | error    | workspace-not-directory    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |
| cleanup.workspace-unsafe               | error    | workspace-unsafe           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |
| cleanup.workspace-lock-unavailable     | error    | workspace-lock-unavailable | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.workspace-lock-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                | `open-forge cleanup`           |
| cleanup.catalogue-incomplete           | warning  | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.catalogue-incomplete`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | `open-forge doctor`            |
| cleanup.store-validation-unavailable   | warning  | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs) (`cleanup.store-validation-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 | `open-forge doctor`            |
| cleanup.recovery-final-malformed       | warning  | local                      | [`CleanupPhrases.FormatIsDamagedAndWasLeftInPlace`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatIsDamagedAndWasLeftInPlace); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.recovery-final-malformed`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | remove it by hand after review |
| cleanup.recovery-final-unsupported     | error    | local                      | [`CleanupPhrases.FormatWasWrittenByAnUnsupportedVersionAndWasLeftInPlace`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatWasWrittenByAnUnsupportedVersionAndWasLeftInPlace); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.recovery-final-unsupported`).                                                                                                                                                                                                                                                                                                                                                                                                                               | remove it by hand after review |
| cleanup.recovery-final-unavailable     | error    | local                      | [`CleanupPhrases.FormatCouldNotBeReadAndWasLeftInPlace`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatCouldNotBeReadAndWasLeftInPlace); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.recovery-final-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | none                           |
| cleanup.recovery-draft-unsafe          | error    | local                      | [`CleanupPhrases.FormatIsNotAnOrdinaryFileAndWasLeftInPlace`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatIsNotAnOrdinaryFileAndWasLeftInPlace); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.recovery-draft-unsafe`).                                                                                                                                                                                                                                                                                                                                                                                                                                                              | none                           |
| cleanup.catalogue-changed-during-apply | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.catalogue-changed-during-apply`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | `open-forge cleanup`           |
| cleanup.candidate-changed-during-apply | error    | local                      | [`CleanupPhrases.FormatChangedWhileCleanupWasRunningAndWasLeftInPlace`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatChangedWhileCleanupWasRunningAndWasLeftInPlace); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.candidate-changed-during-apply`).                                                                                                                                                                                                                                                                                                                                                                                                                                 | `open-forge cleanup`           |
| cleanup.deletion-failed                | error    | local                      | [`CleanupPhrases.RemovalFailedPath`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#RemovalFailedPath); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.deletion-failed`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | `open-forge cleanup`           |
| cleanup.verification-failed            | error    | local                      | [`CleanupText.LabelCouldNotBeRemoved`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupText.cs#LabelCouldNotBeRemoved), [`CleanupText.LabelStillExistsAfterRemoval`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupText.cs#LabelStillExistsAfterRemoval), [`CleanupPhrases.FormatStillExistsAfterRemoval`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#FormatStillExistsAfterRemoval), [`CleanupPhrases.RemovalFailureReason`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupPhrases.cs#RemovalFailureReason); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Cleanup/Shared/Wording/CleanupWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`cleanup.verification-failed`). | `open-forge cleanup`           |
| cleanup.operation-failed               | error    | operation-failed           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |
| cleanup.interrupted                    | error    | cancelled                  |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                |

## Scenarios

### Catalogue situations

`nothing-to-remove`, `two-bundles-one-draft`, `dry-run`, `damaged-bundle`,
`lock-held`, `store-unreadable`, `deletion-failed-partial`, `cancelled-partial`,
`invalid-input`.

## Non-Goals And Technical Boundary

Cleanup does not:

- accept artifact operands, IDs, paths, selectors, a wizard, prompts,
  confirmation flags, age or glob filters, recursive arbitrary cleanup, saved
  plans, profiles, or generic filesystem deletion;
- interpret user content, migration intent, or whether a recovery bundle is still useful
  to a person;
- delete unknown, differently keyed, differently named, or non-ordinary items;
- remove raw evidence or snapshots, source or managed
  content, workspace settings, ownership locks or receipts, generated navigation,
  build output,
  package caches, logs that are not positively identified as one of the listed
  cleanup artifact kinds, or arbitrary support files;
- run Doctor, Repair, Index, Framework or Extension lifecycle, package cleanup,
  or Gate 6 documentation, history, or release cleanup as a hidden operation;
- apply or restore a recovery entry, or delete a Library projection, Library
  record, or source path;
- create a replacement recovery bundle, staging copy, receipt, journal, or tombstone for
  cleanup, reverse a verified deletion, or replay a saved plan; or
- create or write an activity marker, PID, journal, lock metadata, or another
  activity mechanism; or
- change the accepted Architecture.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md) define
the structured schema and process-status mapping. The [CLI
Architecture](../../architecture.md) defines cleanup's cross-cutting artifact
identity, filesystem, concurrency, and runtime structure. The development
implementation follows these decisions; Task 20 records its verification.

## Verification Requirements

Conformance evidence must cover:

- exact root syntax, no operands, no wizard or prompts, shared flags, terminal
  modes, and idempotent Boolean repetition;
- exact CWD and `--workspace` selection without parent or marker discovery;
- filtered exact-name candidate formation, semantic final-ZIP integrity,
  deletion eligibility only for verified finals and ordinary drafts, warning
  preservation of a readable ordinary malformed final with independent eligible
  removal, and blocking preservation of unsupported, unavailable, unreadable,
  non-ordinary, or unsafe exact-name candidates;
- representative payload validation with exact declared
  lengths and hashes, bounded buffers and memory independent of entry size, and
  no extraction, disclosure, retention, or materialization;
- current-v1 typed validation for an ordinary prior-missing `Create` with no
  prior payload and relative-file-link `Create` or `Delete` entries with exact
  link kind and raw `/`-separated relative target, including Library attribution
  `library`/`attach`, `library`/`sync`, and `library`/`detach` with a trusted
  `workspace` subject matching the selected workspace key; no link following,
  source-byte payload reads, entry application, restoration, Repair invocation,
  or Library projection, record, or source deletion;
- selected-workspace bucket association, exact direct-child file kind, and one
  under-lease re-enumeration comparing the filtered candidate set and relevant
  current facts with the planned catalogue;
- preservation and comparison exclusion of unknown, user-created, differently
  named, differently keyed, mismatched, and arbitrary support content, plus no
  deletion under cooperating-mutation lease contention;
- default-all filtered exact-name candidate-catalogue formation, deterministic
  ordering, complete contingent plan formation, preflight, exact dry-run
  candidate-plan parity, and no dry-run writes or lease acquisition;
- unavailable legacy storage, deterministic bundle identity, workspace-local recovery and no version-control checks;
- empty no-lease no-op, one held same-workspace `WorkspaceLockLease` before every
  deletion, one filtered-candidate catalogue and relevant-fact comparison under
  that lease, unknown-name exclusion from equality, no deletion when a
  cooperating mutator owns the lease, and no marker, PID, journal, or
  lock-metadata write;
- immediate final semantic validation, ordinary `File.Delete`, absence
  verification, monotonic partial application, residual reporting,
  interruption, and fresh-catalogue rerun;
- all seven statuses, the accepted reachable `completed-with-warnings` warning
  condition, human stream rules, complete JSON parity, exact effect visibility,
  and no mixed JSON stdout; and
- no Doctor, Repair, Index, lifecycle, package, build, arbitrary filesystem, or
  Gate 6 cleanup side effects.

## Related Sources

- [Global CLI Flags Interface](../shared/global-flags/interface.md)
- [Global CLI Flags Behavior](../shared/global-flags/behavior.md)
- [Doctor Interface Contract](../doctor/interface.md)
- [Repair Interface Contract](../repair/interface.md)
- [CLI Command Contract Set â€” Interface Contract](../../command-contract-set.md#interface-contract)
- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Executable Wording References

CLI help syntax: [`CleanupText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Cleanup/CleanupText.cs#HelpSyntax).

## Recovery Stores

At `full` and `debug`, `data.stores` lists the [recovery stores](../../shared-operation-contract.md#reading-both-recovery-stores) with `safety`, `revalidation` and `verification`. Candidate rows carry their integrity and outcome. Existing aggregate fields remain. Local deletion can complete when legacy coverage or matching legacy lock authority is unavailable. The result reports completed effects and retained or unknown items even when its aggregate status is incomplete or blocked. Text reports planned or completed deletions, retained items and findings. The separate store records are JSON data.
