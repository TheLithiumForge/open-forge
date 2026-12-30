---
open-forge:
  description: Accepted Interface for releasing selected Extension ownership with safe final-owner deletion and retained recovery
  responsibility: Define remove's exact syntax, managed-ID selection, final-owner deletion, effects, results, and errors
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Remove, Interface, Ownership, Safety, CurrentTruth]
---

# extension remove Interface Contract

The `extension remove` Interface contract defines how the CLI releases selected package ownership.

See the [Extension rules](../_extension.md#shared-rules).

If another owner still needs a file, Remove keeps it.
For shared paths and recovery, see [Behavior](behavior.md).

## Help

The purpose sentence is: Remove selected Extension ownership and eligible files while keeping shared paths.

### Usage

```text
open-forge extension remove [<stable-id>...] [options]
```

## Purpose And Boundary

`remove` releases selected Extension ownership recorded in
`.agents/open-forge.lock.json`. Exact path receipts authorize eligible final-owner
deletion. Region receipts authorize only changes to the generated region, never
deletion of its host file. Apply the [permission rules](../_extension.md#consumer-permissions)
even to shared paths.

Package source bytes are not required and are never removed. Framework-owned,
Library-owned, unowned, reserved, and route-unsafe content is protected.

Record every valid selected package ID in `removedExtensions` in
`.agents/open-forge.json`, including an ID that is not currently installed.
Verify that settings effect before content changes and publish ownership release
last. Subsequent install/update operations honor the ID, including when another
package requests it as a dependency. To restore, explicitly clear the ID and any
covering path exclusions, then install the package. An absent, already excluded
package needs no new effect unless an explicit grant needs saving.

## Syntax

```text
open-forge extension remove [<stable-id>...] [--automatic] [--dry-run] [global flags]
```

Explicit managed stable-ID operands are required for direct, JSON, and other
non-interactive application. Argumentless human `remove` may open a finite
wizard to select managed IDs. There is no `--source`, `--all`, `--force`, package
path, semver selector, or `--yes` option on this command. Use root `remove` to
select an ordinary path or managed route directly.

Use [Global CLI Flags](../../shared/global-flags/interface.md) and the
repeatable [permission option](../_extension.md#consumer-permissions).

## Required Workspace Facts And Source Independence

The target is the exact current workspace or exact `--workspace` value. Remove
does not discover another root or package source. It reads Extension ownership and dependencies from the generated lock, and
route, generated-navigation, physical identity, and exact bytes from current files.

Remove may proceed without a healthy current Framework only when those complete
trusted Extension facts can still be established, including route-host and
cross-section preservation facts. A truly absent ownership claim (or a valid
readable lock with no record for the selected ID) permits a settings-only
exclusion. It is a no-op when the ID is already excluded and no grant needs saving. A malformed or
unavailable ownership record is not absence: it is
`incomplete`, performs no managed mutation, and preserves the exact
ownership-record subject and raw cause. Other missing required facts remain
`incomplete` or `blocked` and perform no managed mutation.

A missing claim permits no deletion. Saving an exclusion doesn't show
that an earlier removal succeeded. If the ownership record is malformed or
unavailable, even minimal output keeps its exact subject and raw cause.

### Recovery boundary

Remove follows the [lifecycle recovery rules](../_extension.md#lifecycle-recovery).

After final verification, re-read and verify the prepared bundle, retain it,
and report recovery state `retained` with its exact `residualPath`. Successful
retention does not by itself change the result to `completed-with-warnings` or imply a failure. The bundle contains edited
bytes that Git may never have recorded. Retained history does not block later unrelated mutations. An absent-ID
Remove no-op requires no mutation and may still complete. Missing or invalid
prepared recovery at final verification is a failure.

## Selection And Flags

| Input            | Role                      | Rule                                              |
| ---------------- | ------------------------- | ------------------------------------------------- |
| `<stable-id>...` | Select managed packages   | Repeatable IDs; duplicates are invalid.           |
| `--automatic`    | Disable prompts           | Does not choose packages or bypass safety checks. |
| `--dry-run`      | Preview the complete plan | Performs no writes or recovery preparation.       |

Ambiguous portable path aliases in the lock produce an ownership observation
and no effects. Shared-owner lookup must never make another owner's aliased
file eligible for final-owner deletion.

`--prune` is removed. The parser reports it as an unknown option, including in
JSON and automatic requests. No public `prune` result field remains.

## Wizard, Direct, And Automatic Behavior

Prompt-capable human requests may select managed package IDs. Direct and
automatic requests require explicit IDs. Every mode plans the same final-owner
deletion; there is no changed-content Keep/Delete question.

## Ownership, Dependencies, And Removal Effects

Derive owners from the lock's per-extension path lists. Apply the
[target checks](../_extension.md#target-safety) and validate the selected IDs,
dependencies, complete owner sets, shared allow list, reserved paths, physical
containment, no-follow final leaf, route-host safety, expected bytes, and
recovery readiness before any effects.

A retained dependent blocks removal of its dependency. An orphan remains
installed. A route host with retained routed descendants cannot be deleted.

- `shared` maps to `retain-shared`: release selected owners and retain the file.
- `final-owner` maps to `delete`: delete an eligible existing ordinary file,
  including edited content, after recovery preparation.
- `missing` maps to `release-ownership`: release the receipt without a deletion
  effect. Absence does not prove a prior successful operation.

Unknown, unowned, other-manager-owned, reserved, unsafe, or unauthorized targets
are never deleted. `.agents/open-forge.json` and `.agents/open-forge.lock.json`,
including their descendants, are reserved regardless of Extension claims.
If Remove can't map a Library path, it reports an ownership observation
and performs no effects.

For affected `Entries`, follow [generated navigation](../_extension.md#generated-navigation).

## Lifecycle Trust And Semantic Identity

The ownership lock records receipts, not content baselines. Removal performs no
changed-versus-unchanged classification and publishes no such distinction.
Exact current bytes are still required for expected-state revalidation,
verification, and recovery.

Report the verified [ownership release](../_extension.md#ownership-receipts)
in the existing state-file outcome. Recovery lists the lock when it covers
replacement and leaves earlier state files out.
A skipped ownership write never authorizes additional deletion.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                   | Headline                                                                                                                                  | Exit | Stream |
| ----------------------- | -------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | removed                                                                                | `Removed the <id> Extension.` / `Removed <N> Extensions: <ids>.`                                                                          |    0 | stdout |
| completed               | proven-absent ownership or valid readable lock has no record for the ID                | `No files are recorded for <id>, so there is nothing to remove.`                                                                          |    0 | stdout |
| completed (dry run)     | planned                                                                                | `Would remove the <id> Extension.`                                                                                                        |    0 | stdout |
| completed-with-warnings | a dependency remains installed and is no longer needed                                 | `Removed the <id> Extension. <dependency> remains installed and is no longer needed by it.`                                               |    2 | stdout |
| incomplete              | malformed or unavailable ownership record, or route, permission or recovery unreadable | `The <id> Extension could not be removed: <limitation>. Nothing was changed.`; minimal retains the ownership-record subject and raw cause |    3 | stdout |
| invalid-input           | bad ID, duplicate IDs, no selection possible                                           | `Cannot remove: <problem>.`                                                                                                               |    4 | stderr |
| blocked                 | another installed package needs it, permission, conflict, lock                         | `Cannot remove <id>: <reason>.`                                                                                                           |    5 | stderr |
| failed                  | after effects                                                                          | `Extension remove stopped after <n> of <m> changes.`                                                                                      |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                               | `Extension remove was cancelled. Nothing was changed.`                                                                                    |  130 | stderr |

### Text by level

`minimal`:

```text
Removed the toolkit Extension.
  .agents/changed.md     deleted
  .agents/unchanged.md   deleted
  .agents/shared.md      kept, still owned by survivor
  .agents/missing.md     was already gone; its ownership was released
  Updated the Entries section of .agents/loader.md
  The deleted files are kept in a recovery bundle at <recovery-path>.
Next: open-forge cleanup
```

`minimal`, unavailable ownership record (stdout):

```text
The toolkit Extension could not be removed: The ownership record is unavailable: <raw cause>. Nothing was changed.
```

The finding subject remains the exact ownership-record path or record identity;
`<raw cause>` is not replaced with “no claims” or another missing-state alias.

`minimal`, dependent blocks (stderr):

```text
Cannot remove planning: the orchestration Extension still needs it.
Next: open-forge extension remove orchestration planning
```

`standard` adds `Workspace:`, per row the owners before and after, the
removal order, and the lock row.

`full` adds the unchanged Entries sections and the recovery and
verification facts in words.

### Prompts

Multi-select of installed packages with `needed by` marks; plan review
listing every deletion; `Apply these changes, including deleting <N> files? [y/N]`.

### Transcript — completed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-completed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Remove/__snapshots__/ExtensionRemoveBeforeOutputSnapshotTests/PackageRemoval_single-package/single-package.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-completed-with-warnings). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Remove/__snapshots__/ExtensionRemoveBeforeOutputSnapshotTests/PackageRemoval_orphaned-dependency/orphaned-dependency.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-incomplete).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-invalid-input). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Remove/__snapshots__/ExtensionRemoveBeforeOutputSnapshotTests/PackageRemoval_not-installed/not-installed.minimal.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-blocked).

### Transcript — failed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-failed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Remove/__snapshots__/ExtensionRemoveBeforeOutputSnapshotTests/PackageRemoval_write-failed-partial/write-failed-partial.minimal.txt).

### Transcript — cancelled

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-remove-cancelled). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Remove/__snapshots__/ExtensionRemoveBeforeOutputSnapshotTests/PackageRemoval_cancelled/cancelled.minimal.txt).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                          |
| -------- | ------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, automatic, packages: [ { id } ], orphaned: [ id ], permissions { ... } }` plus every effect with `owner` and `keptFor` |
| standard | + `removalOrder`, per effect `ownersBefore`, `ownersAfter`                                                                      |
| full     | + `entriesUnchanged`, `verification`, `recovery` details                                                                        |

## Semantic Results

### Effects wording

`<path>  deleted`, `<path>  kept, still owned by <owners>`, `<path>  was
already gone; its ownership was released`, `Updated the Entries section of
<path>`, lock `updated`. Dry run: `would delete`, `would keep`, `would
release`. Partial: `deleted`, `not started`, `final state unknown`.

### Counts and limitations

`packagesRemoved`, `filesDeleted`, `filesKept`, `filesReleased`, `sectionsUpdated`.

## Errors And Boundaries

### Findings catalogue

| Code                                           | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | Next                                                                       |
| ---------------------------------------------- | -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------- |
| extension-remove.settings-invalid              | error    | local                         | Removal intent cannot be recorded in invalid settings.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Correct the named settings before retrying.                                |
| extension-remove.settings-unavailable          | warning  | local                         | Required workspace settings cannot be observed.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Restore access before retrying.                                            |
| extension-remove.path-excluded                 | info     | local                         | An excluded generated navigation host was left unchanged.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | Clear all covering exclusions before explicitly rebuilding its navigation. |
| extension-remove.invalid-input                 | error    | invalid-input                 | includes `<id> is listed twice.`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                                                            |
| extension-remove.selection-required            | error    | selection-required            |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | `open-forge extension list --installed`                                    |
| extension-remove.interaction-ended             | error    | interaction-ended             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.ownership-observation         | info     | ownership-observation         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Remove/Shared/Wording/ExtensionRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-remove.ownership-observation`).                                                                                                                                                                                                                                      | none                                                                       |
| extension-remove.lifecycle-observation         | warning  | local                         | [`ExtensionRemovePhrases.FormatRemainsInstalledAndIsNoLongerNeededBy`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Remove/ExtensionRemovePhrases.cs#FormatRemainsInstalledAndIsNoLongerNeededBy); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Remove/Shared/Wording/ExtensionRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-remove.lifecycle-observation`). | `open-forge extension remove <dependency>`                                 |
| extension-remove.dependency-blocked            | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Remove/Shared/Wording/ExtensionRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-remove.dependency-blocked`).                                                                                                                                                                                                                                         | `open-forge extension remove <dependent> <id>`                             |
| extension-remove.framework-unavailable         | warning  | framework-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.framework-unsafe              | error    | framework-unsafe              |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.lifecycle-unavailable         | warning  | lifecycle-unavailable         | malformed or unavailable ownership record; retain the explicit record subject and raw cause at minimal                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |                                                                            |
| extension-remove.lifecycle-blocked             | error    | lifecycle-blocked             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.ownership-conflict            | error    | ownership-conflict            |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permission-required           | error    | permission-required           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permission-declined           | error    | permission-declined           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permissions-invalid           | error    | permissions-invalid           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permissions-unavailable       | warning  | permissions-unavailable       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permissions-changed           | error    | permissions-changed           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.permission-write-failed       | error    | permission-write-failed       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.target-unsafe                 | error    | target-unsafe                 |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.projection-unavailable        | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.recovery-artifact-retained    | warning  | recovery-artifact-retained    | (only when cleanup after success failed; an intentionally kept bundle is not this)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           |                                                                            |
| extension-remove.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       |                                                                            |
| extension-remove.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             |                                                                            |
| extension-remove.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.topology-verification-failed  | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Remove/Shared/Wording/ExtensionRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-remove.topology-verification-failed`).                                                                                                                                                                                                                               | `open-forge doctor`                                                        |
| extension-remove.lifecycle-publication-failed  | error    | lifecycle-publication-failed  |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |
| extension-remove.interrupted                   | error    | cancelled                     |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              |                                                                            |

An applied removal receipt reports the dependency as subject: `<dependency> remains installed and is no longer needed by <id>.` It may offer a dependency-removal command only after verified removal. A preview says `<dependency> would remain installed after removing <id>.` Its finding action says `After applying this removal, you can preview removing <dependency> too.` Text shows this advice once at every detail level, including standard. The immediate next action applies the selected removal. Text and JSON keep the same dependency facts, counts and exits.

## Scenarios

### Catalogue situations

`single-package`, `shared-file-kept`, `missing-file-released`,
`orphaned-dependency` (warnings), `dependent-blocks` (blocked), `select-prompt`,
`no-selection-non-interactive`, `not-installed` (proven-absent/no claims),
`unknown-ownership` (incomplete, no effects), `dry-run`,
`permission-required`, `lock-held`, `write-failed-partial`, `cancelled`.

## Non-Goals And Public Conformance

Remove does not fetch or modify package source, install/update packages, delete
unowned or other-manager files, infer receipts from current payload, remove
orphans automatically, repair malformed boundaries, run a formatter, or create
a transaction journal.

Conformance covers selection modes, source independence, proven-absent and
stale lock state, malformed/unavailable ownership as incomplete zero-effect
results with exact record subject/cause, dependencies, shared owners, final-owner deletion of edited bytes,
reserved paths, allow-list rejection, no-follow guards, missing-path release,
recovery ordering and retained exact bytes, dry-run parity, no-op behavior,
unknown `--prune`, statuses, streams and both JSON and human views.

## Next rules

Next-action reasons remain separate from runnable command strings at every
detail level in text and JSON. An explicit workspace stays in cleanup and
dependency-removal actions.

A preview with retained dependencies offers the complete selected-removal apply
request. It preserves the selected IDs, workspace, grants and presentation
options, removes the preview flag, and keeps automatic mode only when supplied.
Text and JSON carry the same command. Dependency-removal actions require a
verified applied receipt.

## Executable Wording References

CLI help syntax: [`ExtensionRemoveText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Remove/ExtensionRemoveText.cs#HelpSyntax).

## Approved Journey Wording References

- [ExtensionRemovePhrases.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Remove/ExtensionRemovePhrases.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Extension/Remove/ExtensionRemovePhrases.cs#FormatOwnershipRecordUnavailable -->

### Human Removal Preview

The preview names every Extension in the selected removal closure. One package keeps `Would remove the planning Extension.` Multiple packages use `Would remove 2 Extensions: planning, workflows.` in the same order as the selected IDs. The result, deletion effects, dependency rules, structured output, statuses and exits remain unchanged.
