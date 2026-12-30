---
open-forge:
  description: Accepted Interface for reconciling trusted Extension IDs from one exact source with force and prune boundaries
  responsibility: Define Extension update syntax, source universe, managed selection, normal/force/prune/automatic lifecycle, results, and errors
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Update, Interface, Lifecycle, Ownership, Dependency, Safety, CurrentTruth]
---

# extension update Interface Contract

The `extension update` Interface contract defines how the CLI updates managed packages from one source.

See the [Extension rules](../_extension.md#shared-rules).

For example, Update restores a missing file that the package still declares.
For ownership checks and recovery, see [Behavior](behavior.md).

## Help

The purpose sentence is: Update selected managed Extensions from one reviewed source.

### Usage

```text
open-forge extension update [<stable-id>...] [options]
```

## Ownership Source

If the lock has no receipt for a selected ID, report
`extension-update.lifecycle-observation` without inferring file effects.

An uninterpretable recorded identity, path or dependency also reports
`extension-update.lifecycle-observation`. It names the affected package and
explains that no ownership or file effects were inferred. The next action is
`open-forge extension inspect <affected-id>`. The catalogue's independent
message forms include this warning as well as the unrecorded-ID warning.

## Purpose And Boundary

`extension update` reconciles trusted existing managed Extension IDs with the
current bytes from one explicitly selected source universe. It makes source and
intent explicit. A semantic version is descriptive package metadata; it does not
select a source, negotiate compatibility, or invoke a generic package-manager
operation.

Normal update replaces changed owned current paths, restores missing owned
current paths, and creates safe new files. `--prune` additionally deletes eligible
retired whole files after recovery preparation. `--force` adds no safety bypass.

## Syntax

```text
open-forge extension update [<stable-id>...] [--source <package-or-catalogue-path>] [--all] [--force] [--prune] [--automatic] [--dry-run] [global flags]
```

Use [Global CLI Flags](../../shared/global-flags/interface.md) and the
repeatable [permission option](../_extension.md#consumer-permissions).
`--all` is a package selection, never a package or file glob.

There is no semver-only selector, network update, registry, cache, source
fallback, replacement leaf, reinstall alias, generic apply, saved plan, or
`--yes` flag.

## Workspace, Source, And Required Trust

Use one [package source](../_extension.md#package-sources) for the request.

Update requires:

- recorded Extension ownership for selecting installed IDs and dependencies;
- readable current source bytes for every selected identity and dependency;
- an ordinary contained main-root container, and
- complete affected route-host, generated-navigation, ownership, and
  cross-section preservation facts, subject only to the proven unrelated
  readable ordinary metadata exception defined below.

Missing selected source coverage is `incomplete`. Unsafe physical, route or
competing ownership facts are `blocked`. Unknown lock ownership is informational
and supplies no installed claims.

### Recovery boundary

Update keeps the verified bundle under the
[lifecycle recovery rules](../_extension.md#lifecycle-recovery).

Human text names that bundle as the
source of previous content. Text and JSON Next point at the retained bundle with
`Review previous content in the recovery bundle at <path>.` regardless of Git
tracking. `data.previousContent` is that actual path, matching `recovery.path`,
or null before retention and for unknown recovery. The existing nullable string
field and schema stay unchanged. No Git executable or clean-tree
gate is introduced.

## Selection Rules

| Input             | Meaning                                                                         | Rule                                                                                                         |
| ----------------- | ------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------ |
| `<stable-id>...`  | Select these currently managed package IDs                                      | Repeatable subjects. Unknown, duplicate, or untrusted IDs are invalid, incomplete, or blocked as applicable. |
| `--all`           | Select all currently managed IDs represented by the selected source and closure | Explicit; conflicts with IDs. Missing source coverage is not skipped.                                        |
| `--source <path>` | Select one exact package or catalogue source                                    | Singleton; repetition is invalid.                                                                            |

Apply the [single-package inference rule](../_extension.md#dependency-selection).
For a multi-package source, select exact IDs or `--all`.

## Lifecycle Flags

| Flag          | Role                               | Effect                                                                                                                              |
| ------------- | ---------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| `--force`     | Accepted redundant flag            | Ordinary update already replaces/restores owned current paths; adds no safety bypass.                                               |
| `--prune`     | Retired-content deletion authority | Delete eligible retired managed paths only.                                                                                         |
| `--automatic` | Guided-input policy                | Suppress wizard and apply only safe effects authorized by explicit IDs, `--all`, or permitted single-package manifest-ID inference. |
| `--dry-run`   | Preview policy                     | Use the same plan and preflight, then write nothing.                                                                                |

All Boolean flags repeat idempotently. Force never implies prune. Prune adds only retirement deletion to ordinary update.

### Normal update, `--force`, and `--prune`

Normal update compares current content with the selected source, replaces owned
current paths that differ, restores missing owned current paths, and creates safe
new paths. Formatting-only equivalence does not cause a replacement. An existing
unowned target is never adopted. Without `--prune`, retired paths and receipts
remain and produce `completed-with-warnings`. Retained shared owners block
incompatible rewrites.

`--force` remains accepted but adds no authority to overwrite owned current paths;
ordinary update already does that. It cannot bypass ownership, physical, route,
permission, expected-state, verification or recovery checks and never implies prune.

`--prune` releases selected retired ownership. It deletes a retired whole-file
path only when it exists as an ordinary contained file, the shared allow list
(with implicit primary-content admission) admits it, reserved-path checks pass, and no
remaining owner or route dependency requires it. Changed content is eligible.
Absent paths are never deleted. Out-of-boundary claims cannot authorize deletion.
The verified recovery bundle precedes every deletion.

### `--automatic` and wizard

Argumentless human install/update leaves may open finite wizards. For update the
questions are managed IDs or `--all`, source when needed, and whether to supply
prune authority for retired content. Recommendations are facts, not
authority.

`--automatic` suppresses the wizard and uses explicit IDs or `--all` plus safe
deterministic defaults. It never broadens selection, enables prune, adopts unowned content, or makes a fuzzy choice.
Ordinary owned replacement and restoration follow the explicit update request. JSON and other non-interactive
requests never prompt; missing semantic selection is `invalid-input`, and missing
authority for a requested effect is `blocked`.

## Dependencies, Ownership, And Generated Navigation

Use the recorded [ownership receipts](../_extension.md#ownership-receipts)
and the [target checks](../_extension.md#target-safety) in every mode,
including `--force --prune`. Retained dependents block changes that would strand
them. Orphaned dependencies stay recorded and installed.

For affected `Entries`, apply the [generated navigation rules](../_extension.md#generated-navigation).
If the [unrelated metadata checks](behavior.md#proven-unrelated-readable-metadata)
pass, Update skips just that region without a global warning. A valid
selected change, preview or no-op still gives `completed` / Complete0.
Doctor and Status handle global diagnostics. A malformed, unreadable,
unrepresentable or otherwise unavailable affected boundary, a native Skill
metadata failure, or an unsafe or ambiguous boundary retains the existing strict
result and is never repaired by force or prune.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                                                            | Headline                                                                                                 | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | nothing to change, including a selected no-op beside a proven unrelated readable ordinary metadata-invalid region               | `The <id> Extension is up to date. Nothing to do.` / `All <N> Extensions are up to date. Nothing to do.` |    0 | stdout |
| completed               | valid selected changes, including changes beside a proven unrelated readable ordinary metadata-invalid region                   | `Updated the <id> Extension to <version>.` / `Updated <N> Extensions.`                                   |    0 | stdout |
| completed (dry run)     | planned selected no-op or valid selected changes, including beside a proven unrelated readable ordinary metadata-invalid region | `Would update the <id> Extension to <version>.`                                                          |    0 | stdout |
| completed-with-warnings | retired files kept, ownership cannot be established for a selected ID                                                           | headline + rows                                                                                          |    2 | stdout |
| incomplete              | source, Framework, record, permission or recovery unreadable                                                                    | `The <id> Extension could not be updated: <limitation>. Nothing was changed.`                            |    3 | stdout |
| invalid-input           | bad ID, `--all` with IDs, no selection possible                                                                                 | `Cannot update: <problem>.`                                                                              |    4 | stderr |
| blocked                 | permission, conflict, overlap, lock, target changed                                                                             | `Cannot update <id>: <reason>.`                                                                          |    5 | stderr |
| failed                  | after effects                                                                                                                   | `Extension update stopped after <n> of <m> changes.`                                                     |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                                                                        | `Extension update was cancelled. Nothing was changed.`                                                   |  130 | stderr |

### Text by level

`minimal`:

```text
Updated the development Extension to 0.2.0.
  .agents/workflows/review.md         replaced (new content in this version)
  .agents/workflows/development.md    replaced (you had changed it)
  .agents/workflows/checklist.md      created
  .agents/workflows/old.md            kept; no longer part of the package
  Previous content is in the recovery bundle at <recovery-bundle>.
Next: open-forge extension update development --prune --dry-run
```

`standard` adds `Workspace:`, the source, unchanged files as a count, the
Entries sections updated, the dependency closure, and the grant.

`full` adds both SHA-256 values per changed path and the verification and
recovery facts in words.

Newly delivered package files use `would be created` in previews and `created`
after verified application. This includes files delivered after a category
exclusion is lifted. The operation has current source and delivered ownership
facts, but no earlier source inventory proving that a package version added a
particular file. Use the plain creation labels for both cases rather than
claiming `new in this version`. JSON change actions, comparisons and all effects
remain unchanged.

### Prompts

Multi-select of installed packages when no ID and no `--all`; Permission;
plan review; `Apply these changes? [y/N]`, naming the destructive part when
there is one: `Apply these changes, including deleting <K> files? [y/N]` under
`--prune`, `including replacing <N> existing files` for whole-file
replacements, or both.

### Transcript — completed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-completed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_up-to-date/up-to-date.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-incomplete). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_source-unreadable/source-unreadable.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-invalid-input). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_no-selection-non-interactive/no-selection-non-interactive.minimal.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-blocked). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_lock-held/lock-held.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-failed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_write-failed-partial/write-failed-partial.minimal.txt).

### Transcript — cancelled

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-update-cancelled). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Update/__snapshots__/ExtensionUpdateBeforeOutputSnapshotTests/PackageUpdate_cancelled/cancelled.minimal.txt).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                           |
| -------- | -------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, force, prune, automatic, source { kind, path }, packages: [ { id, from, to } ], previousContent, permissions { ... } }` |
| standard | + `unchanged: [ path ]`, `sections: [ path ]`, `dependencies`                                                                    |
| full     | + per effect `before`, `after`, `relation`, `verification`, `recovery` details                                                   |

## Semantic Results

### Effects wording

As [13](../../../../../../archived/cli-development/tasks/task30-g4/13-update.md), with `(new content in this version)` and `no longer
part of the package`.

### Counts and limitations

`packagesUpdated`, `filesReplaced`, `filesRestored`, `filesCreated`,
`filesDeleted`, `filesKept`, `filesUnchanged`, `sectionsUpdated`.

### Next rules

Confirmation retries and prune previews retain the complete selected request:
all root IDs or `--all`, the source, explicit workspace, existing permission
paths, force and automatic flags, and presentation options. A prune preview adds
`--prune --dry-run`. Only missing confirmation adds `--automatic`. Text and JSON
use the same command, with paths quoted for the supported shell.

## Errors And Boundaries

### Findings catalogue

| Code                                           | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Next                                                             |
| ---------------------------------------------- | -------- | ----------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| extension-update.settings-invalid              | error    | local                         | Required workspace settings are invalid.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | Correct the named settings before retrying.                      |
| extension-update.settings-unavailable          | warning  | local                         | Required workspace settings cannot be observed.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | Restore access before retrying.                                  |
| extension-update.removed-extension             | error    | local                         | A selected package or dependency is excluded.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Clear its removal entry only when restoration is intended.       |
| extension-update.bulk-excluded                 | warning  | local                         | Bulk selection skips an excluded package.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | none                                                             |
| extension-update.path-excluded                 | info     | local                         | An excluded destination remains untouched.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | none                                                             |
| extension-update.excluded-ancestor             | error    | local                         | Selected content requires a missing excluded ancestor.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | Clear all covering exclusions only when restoration is intended. |
| extension-update.invalid-input                 | error    | invalid-input                 | includes `Explicit Extension IDs and --all cannot be combined.`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.selection-required            | error    | selection-required            |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | `open-forge extension list --installed`                          |
| extension-update.interaction-ended             | error    | interaction-ended             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.source-unavailable            | warning  | local                         | [`ExtensionSharedText.LabelTheSelectedSource`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Shared/ExtensionSharedText.cs#LabelTheSelectedSource); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.source-unavailable`).                                                            | none                                                             |
| extension-update.source-invalid                | error    | local                         | [`ExtensionSharedText.LabelTheSelectedSource`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Shared/ExtensionSharedText.cs#LabelTheSelectedSource); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.source-invalid`).                                                                | fix by hand                                                      |
| extension-update.source-overlap                | error    | local                         | [`ExtensionSharedText.LabelTheSelectedSource`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Shared/ExtensionSharedText.cs#LabelTheSelectedSource); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.source-overlap`).                                                                | none                                                             |
| extension-update.source-identity-conflict      | error    | local                         | [`ExtensionSharedText.LabelTheSelectedSource`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Shared/ExtensionSharedText.cs#LabelTheSelectedSource); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.source-identity-conflict`).                                                      | `open-forge extension inspect <id>`                              |
| extension-update.framework-unavailable         | warning  | framework-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.framework-unsafe              | error    | framework-unsafe              |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.lifecycle-unavailable         | warning  | lifecycle-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.lifecycle-blocked             | error    | lifecycle-blocked             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.lifecycle-observation         | warning  | local                         | [`ExtensionUpdatePhrases.FormatIsNotRecordedAsInstalledSoItWasNotUpdated`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdatePhrases.cs#FormatIsNotRecordedAsInstalledSoItWasNotUpdated); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.lifecycle-observation`). | `open-forge extension list --installed`                          |
| extension-update.managed-divergence            | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.managed-divergence`).                                                                                                                                                                                                                                                 | `open-forge extension update <id> --prune --dry-run`             |
| extension-update.ownership-conflict            | error    | ownership-conflict            |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permission-required           | error    | permission-required           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permission-declined           | error    | permission-declined           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permissions-invalid           | error    | permissions-invalid           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permissions-unavailable       | warning  | permissions-unavailable       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permissions-changed           | error    | permissions-changed           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.permission-write-failed       | error    | permission-write-failed       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.target-unsafe                 | error    | target-unsafe                 |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.projection-unavailable        | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                  |
| extension-update.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     |                                                                  |
| extension-update.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.topology-verification-failed  | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Update/Shared/Wording/ExtensionUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-update.topology-verification-failed`).                                                                                                                                                                                                                                       | `open-forge doctor`                                              |
| extension-update.lifecycle-publication-failed  | error    | lifecycle-publication-failed  |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |
| extension-update.interrupted                   | error    | cancelled                     |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                  |

The retired-kept warning has no own code today; it is the `kept` effect row
plus the headline clause. If a code exists in the result for it, map it to
`warning` and the row.

## Scenarios

### Catalogue situations

`up-to-date`, `files-replaced`, `new-version-with-new-files`, `retired-kept`,
`retired-pruned`, `all-packages`, `select-prompt`, `no-selection-non-interactive`,
`permission-required`, `ownership-unknown` (warnings), `dry-run`,
`source-unreadable`, `lock-held`, `write-failed-partial`, `cancelled`.

## Non-Goals And Public Conformance

Update does not install an absent ID, select a source by semver, use a network,
registry, cache, glob, or fallback, adopt unmanaged paths, delete current
expected or unknown content, remove a package source, repair markers, mutate
Framework-owned files, run a formatter, create a saved plan/journal, or create a
Framework uninstall operation.

Conformance must cover exact source universe, IDs/`--all`, dependency closure,
trusted lifecycle and Framework-anchor gates, source-unavailable behavior,
normal/force/prune/automatic semantics, shared ownership, Library-record and
projection collisions, independent no-follow final-leaf guards, retired/final
path boundaries, semantic fingerprints, generated navigation, lifecycle-section
preservation, complete planning, recovery-bundle behavior, dry-run parity, statuses,
streams, JSON, deterministic no-op repetition, and no package-source mutation.
It must also cover the exact unrelated readable ordinary metadata proof for
selected no-op/preview and valid selected changes, preservation of skipped bytes
and malformed children, the absence of a selected-update global warning, reuse of
the proof under lease, and strict refusal for selected or dependency metadata,
native Skill, unreadable, encoding, incomplete, unsafe, ambiguous, and other
projection failures.

## Executable Wording References

CLI help syntax: [`ExtensionUpdateText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdateText.cs#HelpSyntax).

## Approved Journey Wording References

- [ExtensionUpdatePhrases.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdatePhrases.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdatePhrases.cs#FormatWouldUpdateTheExtensionToFromAnEarlierVersionWouldBeKept -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdatePhrases.cs#FormatWouldSaveAGrantForToAgentsOpenForgeJson -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Extension/Update/ExtensionUpdatePhrases.cs#FormatSavedAGrantForToAgentsOpenForgeJson -->
