---
open-forge:
  description: Accepted current Interface for trusted managed Framework reconciliation with force and prune boundaries
  responsibility: Define update's exact syntax, current/intended comparison, bounded authority, results, errors, and read-only boundaries
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Update, Framework, Interface, Lifecycle, Safety, Recovery, CurrentTruth]
---

# Update Interface Contract

The Update Interface Contract defines how you run `open-forge update` to bring a managed Framework installation in line with the files bundled in the running CLI.

See the [shared rules](../_contracts.md#shared-rules).

For example, Update replaces an edited managed file. It keeps files from earlier releases unless you request `--prune`. See [Update Behavior](behavior.md) for how Update checks and applies one complete plan.

## Workspace Layout

Update reconciles mapped installed destinations and does not recreate a default loader in a custom-root workspace. A lone missing selected loader remains eligible for restoration under the ordinary rules.

Outside registration adds no package destination or ownership. Root Update preserves registrations, exact unlisted state and authored row policy without relisting or restoring outside content. This lifecycle operation remains distinct from `route update`, which changes selected source metadata.

## Status And Authority

This is the current Crystallized Interface Contract for root `update`.

Use [Install](../install/interface.md) to set up management or verify an exact match. Initial `install --force` can't update a managed installation. Update requires a trusted managed state. It can't establish a missing or unknown installation or adopt an untracked one.

The [implementation evidence rules](../_contracts.md#implementation-evidence) list the checks required at Gate 5.

## Help

The purpose sentence is: Update files Open Forge manages to the version bundled in this CLI.

### Usage

```text
open-forge update [options]
```

## Syntax

```text
open-forge update [--force] [--prune] [--automatic] [--dry-run] [global flags]
```

`update` is a direct root command with no operands. It accepts no source, package, package version, range, saved plan or `--yes`. There is no `framework` group, root `init`, generic `apply` or Framework remove or uninstall command.

See [global flags](../shared/global-flags/interface.md) for accepted values, defaults, repetition, terminal behavior and errors. `--help` and `--version` stop before workspace selection or Update work.

## Workspace And Source

Update uses the exact current directory or the directory you give with `--workspace`. It never searches for a nearby Framework.

The running CLI's embedded Framework is the only source. Update doesn't consult a network, registry, cache, catalogue, version solver or fallback source, or negotiate compatibility. If a required source fact is safely unavailable, the result is `incomplete`. A malformed or unsafe source identity gives `blocked`.

The distribution's deterministic inventory and hashes identify the bundled Framework and first-party Extension assets. They don't verify the workspace installation or the runtime implementation.

## Ownership And Current State

Update uses only `.agents/open-forge.lock.json` for ownership. Files elsewhere are normal workspace content. The schema-v1 lock has a common envelope and separate `framework`, `extensions` and `libraries` sections. Update changes only `framework`. If ownership changes, Update writes one deterministic document and keeps the meaning of the other sections. An unchanged lock needs no write.

If Update can't interpret recorded destinations, it reports `update.ownership-observation` as information with status `completed` and infers no effects. The [ownership checks](behavior.md#trusted-lifecycle-resolution) still apply in every mode.

Only verified Framework file or authorized region effects can add receipts. The single `lifecycle` result reports publication when planned, preservation when unchanged and `none` with `not-requested` when skipped. See [stored ownership](../../technical-designs/lifecycle-provenance.md#stored-ownership) for what the lock records. Update stores no plan, runtime history, journal, recovery evidence or session there.

### Local Route Adoption

If the workspace meets the [adoption requirements](behavior.md#local-route-adoption), Update can complete missing required native Skill fields and required resource catalogue documents. It keeps valid and unknown frontmatter, optional fields, body bytes, encoding, newline style and companions.

Local documents stay separate from Framework comparisons. They have no Framework source-asset path, don't count as bundled payload and get no whole-file Framework receipt. A verified generated `Entries` region can get its own receipt. Updating navigation in an existing Framework host keeps that host's ownership.

## Current And Intended Comparison

| Current fact                                                    | Ordinary Update                                                                  | With `--prune`                                |
| --------------------------------------------------------------- | -------------------------------------------------------------------------------- | --------------------------------------------- |
| Semantic equality                                               | No-op; preserve formatting                                                       | Same                                          |
| Edited owned current content                                    | Replace after recovery preparation                                               | Same                                          |
| Missing owned current target                                    | Restore                                                                          | Same                                          |
| Safe absent new payload target                                  | Create and record actual effect                                                  | Same                                          |
| Missing ordinary payload parent in an installed Framework       | Plan and create the directory before its selected content                        | Same                                          |
| Present retired whole file                                      | Preserve with a warning; result is `completed-with-warnings`                     | Delete only inside the shared safety boundary |
| Absent retired path                                             | No deletion or recreation                                                        | May release obsolete receipt; no deletion     |
| Region-only receipt                                             | Rewrite named region; preserve outside bytes                                     | Never delete the host                         |
| Eligible local route needs required metadata or route structure | Plan its exact local document bytes without claiming Framework payload ownership | Same                                          |

For how Update compares current and planned content, see [comparison states](behavior.md#comparison-states). Update applies [file, directory and category exclusions](behavior.md#normal-plan) before planning writes. Excluded content and receipts stay unchanged. For an installed Framework with a readable registration, preview and results show each required directory creation alongside the file effects.

## Flags

| Flag                | Role                               | Value                          | Omission                                 | Repetition and composition                                                                     |
| ------------------- | ---------------------------------- | ------------------------------ | ---------------------------------------- | ---------------------------------------------------------------------------------------------- |
| `--force`           | Accepted flag; no extra authority  | Boolean                        | Ordinary replacement/restoration applies | Repeats idempotently. It never grants prune or another bypass.                                 |
| `--prune`           | Retired-content deletion authority | Boolean                        | Preserve retired content                 | Repeats idempotently. Ordinary update effects still apply.                                     |
| `--automatic`       | Guided-input policy                | Boolean                        | Human mode may confirm the complete plan | Repeats idempotently. It selects only deterministic safe effects already authorized by update. |
| `--dry-run`         | Preview write policy               | Boolean                        | Apply after the same preflight           | Repeats idempotently. It writes nothing and cannot prove application or recovery.              |
| Shared global flags | Workspace and presentation         | Defined by the shared contract | Shared defaults                          | Shared rules apply.                                                                            |

### Prune

Only `--prune` permits deletion of an exact, trusted retired Framework path with a whole-file receipt. An edited retired file is still eligible. Its presence alone gives no ownership. Framework, Extension, user and external-manager ownership stay separate.

Shared `allowInstallPaths` applies to every manager. The primary content locations are implicit. Reserved paths, unsafe physical identity, a shared or competing claim, a route dependency, an unknown path or an unsafe host block deletion. Deletion requires verified recovery preparation.

## Generated Navigation

Update derives affected `Entries` bodies from the [planned workspace](behavior.md#planned-workspace) under the [Index rules](../index-candidate/interface.md). Generated navigation is separate from authored Framework content and doesn't make the file package-owned. Update keeps existing headings and outside bytes. Neither `--force` nor `--prune` can repair unsafe headings.

## Removal Limits

The root Remove command can remove selected Framework content; it does not
uninstall the entire Framework. The main root and fixed `.agents` controls remain protected.
Manual guidance must never recommend deleting either content location wholesale. A future
Framework uninstall requires a separate product and safety review.

## Recovery

Before replacing or deleting existing content, Update protects the previous bytes under the [recovery rules](behavior.md#preflight-application-verification-and-recovery). After verification, it keeps the bundle and reports its exact path. Successful retention by itself gives `completed` with exit `0`. When a
bundle is available, text and JSON use the same [Next action](#next-rules) regardless of Git tracking. Update never runs Git. Actual failure or unsafe residuals take priority. A kept retired file also takes priority over the bundle review.

`data.previousContent` is the retained bundle path, matching `recovery.path`. Before retention and for unknown recovery it is null. This uses the existing nullable string field.

Update never restores targets automatically. Run [Cleanup](../cleanup/_cleanup.md) to delete eligible bundles. If you move a workspace, Doctor or Cleanup can report bundles from the original root, but neither automatically associates them with the new root or restores them.

## Human Output

### Statuses and headlines

| Status                  | When                                                      | Headline                                                                                                                                                    | Exit | Stream |
| ----------------------- | --------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | nothing to change                                         | `The Framework is up to date. Nothing to do.`                                                                                                               |    0 | stdout |
| completed               | files replaced, restored or deleted                       | `Changed <N> source files.` (`Changed 1 source file.`)                                                                                                      |    0 | stdout |
| completed (dry run)     | changes planned                                           | `Would change <N> source files.`                                                                                                                            |    0 | stdout |
| completed               | no ownership record (Info observation)                    | `No ownership record exists, so update cannot tell which files it manages. Nothing was changed.`                                                            |    0 | stdout |
| completed-with-warnings | retired files kept without `--prune`                      | `Changed <N> source files. <K> files from an earlier version were kept.` or `The Framework is up to date, but <K> files from an earlier version were kept.` |    2 | stdout |
| completed               | verified finalized recovery bundle retained               | + recovery family row                                                                                                                                       |    0 | stdout |
| incomplete              | bundled Framework, record, target or recovery unreadable  | `Update could not start: <limitation>. Nothing was changed.`                                                                                                |    3 | stdout |
| invalid-input           | bad input; confirmation unavailable                       | families                                                                                                                                                    |    4 | stderr |
| blocked                 | invalid record, conflict, unsafe target, prune ineligible | `Cannot update: <reason>.`                                                                                                                                  |    5 | stderr |
| failed                  | after effects                                             | `Update stopped after <n> of <m> changes.`                                                                                                                  |    1 | stderr |
| cancelled               | prompt refused, Ctrl+C                                    | `Update was cancelled. Nothing was changed.`                                                                                                                |  130 | stderr |

### Text by level

`minimal`, changes:

```text
Changed 3 source files.
  .agents/guidance/_guidance.md     replaced
  .agents/patterns/_patterns.md     restored
  .agents/workflows/_workflows.md   replaced
  Previous content is in the recovery bundle at <recovery-bundle>.
```

`minimal`, retired kept:

```text
Changed 1 source file. 1 file from an earlier version was kept.
  .agents/guidance/_guidance.md     replaced
  .agents/guidance/old-advice.md    kept; no longer part of this release
Next: open-forge update --prune --dry-run  (preview deleting it)
```

`minimal`, dry run:

```text
Would change 3 source files.
  .agents/guidance/_guidance.md     would be replaced
  .agents/patterns/_patterns.md     would be restored
  .agents/workflows/_workflows.md   would be replaced
No files were changed.
```

At every text detail level, migration rows give the source count and each path's planned action. The [migration outcome](behavior.md#result-formation) determines the label. Use `Migrated` for `applied` and `Planned migration` for `planned`.

`standard` adds `Workspace:`, every other Framework file as `  <path>  unchanged`
grouped after the changed rows as one count line (`18 files unchanged`), the
Entries sections rewritten as rows, and the lock row.

`full` adds the current and shipped SHA-256 per changed path, the source
asset path, the bundled Framework identity and fingerprint, and the recovery
and verification facts in words.

### Prompts

If Update needs to write, it asks once in an interactive text run unless you chose `--automatic`. It accepts `y` and `yes` after trimming whitespace and ignoring case. Refusal, end of input or cancellation gives `cancelled` without a lease, recovery bundle or workspace write.

Update skips the prompt and reads no input for a verified no-op, an effect-free `completed-with-warnings` result or a dry run. The same applies to automatic mode, JSON and redirected or otherwise non-interactive runs. If Update needs to write and can't prompt, you need `--automatic` or the result is `invalid-input`.

Plan review at `minimal` then `Apply these changes? [y/N]`. The question
names the destructive part when there is one:
`Apply these changes, including deleting <K> files? [y/N]` under `--prune`,
`Apply these changes, including replacing <N> existing files? [y/N]` for
whole-file replacements, or both, such as
`Apply these changes, including replacing 2 existing files and deleting 3 files? [y/N]`.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-completed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Update/__snapshots__/UpdateBeforeOutputSnapshotTests/UpToDate/up-to-date.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-incomplete).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-invalid-input).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-blocked).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#update-cancelled).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                                    |
| -------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, force, prune, automatic, previousContent: "<retained-bundle-path>" \| null, lockPath }`                                          |
| standard | + `unchanged: [ { path } ]`, `entriesSections: [ { path, state } ]`                                                                       |
| full     | + per-effect `before`, `after`, `sourceAssetPath`, `relation { current, shipped }`, `source { id, version, fingerprint }`, `verification` |

If there are migration rows, `data.migrations` is present at every detail level;
when there are none, the property is omitted. The schema-3 array is sorted by
ordinal path and each row has exactly `path`, `actions`, `fields`, `derivation`,
and `outcome`, in that order. Actions use `metadata-completed`,
`entrypoint-created`, `entries-section-added`, and `navigation-updated`.
Derivation items have `field` and `source`; sources use
`existing-description`, `existing-title`, `heading`, `relative-path`,
`directory-name`, and `required-tag`. Outcomes are `planned` or `applied`.
Fields and derivation describe metadata keys only; migration rows carry no
authored metadata values and are not ownership receipts or history.

## Semantic Results

### Effects wording

Each row names the actual change. A whole-file replacement reads `replaced`,
with `(your previous file is in the recovery bundle)` only while that bundle is
retained. A refreshed section in an existing file says what changed instead.

| Relation (current, shipped)  | Action    | Row                                                           |
| ---------------------------- | --------- | ------------------------------------------------------------- |
| changed whole file           | replaced  | `<path>  replaced`                                            |
| Open Forge section added     | section   | `<path>  Open Forge section added, your content was kept`     |
| Open Forge section refreshed | section   | `<path>  Open Forge section updated`                          |
| missing                      | restored  | `<path>  restored (it was missing)`                           |
| new in this release          | created   | `<path>  created (new in this release)`                       |
| retired, `--prune`           | deleted   | `<path>  deleted (no longer part of this release)`            |
| retired, no `--prune`        | kept      | `<path>  kept; no longer part of this release`                |
| format-only difference       | unchanged | counted; at `full`: `<path>  unchanged (line endings differ)` |
| Entries section rewritten    | section   | `<path>  Entries updated`                                     |
| lock                         | record    | `.agents/open-forge.lock.json  ownership record updated`      |

Dry-run rows use the preview form, such as `would be replaced`,
`Entries would be updated` and `ownership record would be updated`. Each
section edit appears once. If Update replaces text outside the `Entries` section
of a catalogue, the row says `replaced`, even when its `Entries` change too.
Replacement counts include only planned
replacements in a preview and verified replacements after application.
When a recovery bundle is retained, every detail level says
`Previous content is in the recovery bundle at <actual path>.`
A preview says `Previous content will be kept in a recovery bundle.` only
when its protected paths guarantee recovery preparation. Git diff may review
tracked changes. It is not presented as a source of previous content.

The human headline counts distinct planned source file effects in a preview
and distinct verified source file effects after application. Local Skill files
remain user-owned and are included in this neutral total. The confirmation
review preserves the migration ownership facts and the same planned count.
Ownership-record publication is separate. Per-path rows use the Task 76 labels,
including `metadata completed, your content was kept`, `local entrypoint created`
and `Entries updated`, with their preview forms. JSON count fields and summary
values retain their existing meanings.

### Counts and limitations

`filesReplaced`, `filesRestored`, `filesCreated`, `filesDeleted`,
`filesKept`, `filesUnchanged`, `sectionsUpdated`.

### Next rules

Retired kept -> `open-forge update --prune --dry-run`; confirmation ->
`--automatic`; successful retained recovery with no other next action ->
`Review previous content in the recovery bundle at <path>.`; actual failure or unsafe residual -> `open-forge doctor` /
`open-forge cleanup`; no record -> `open-forge doctor`; otherwise none.

The `update.recovery-artifact-retained` warning applies to recovery retained
after a partial or failed operation; successful verified retention uses the
`completed` result above.

## Errors And Boundaries

### Findings catalogue

| Code                                | Severity | Family                       | Message                                                                                                                                                                                                                                                                                                                                  | Next                                  |
| ----------------------------------- | -------- | ---------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------- |
| update.invalid-input                | error    | invalid-input                |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.confirmation-required        | error    | confirmation-required        |                                                                                                                                                                                                                                                                                                                                          | `open-forge update --automatic`       |
| update.workspace-unavailable        | error    | workspace-unavailable        |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.workspace-unsafe             | error    | workspace-unsafe             | also lock unavailable                                                                                                                                                                                                                                                                                                                    |                                       |
| update.payload-unavailable          | warning  | payload-unavailable          |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.payload-invalid              | error    | payload-invalid              |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.lifecycle-missing            | warning  | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.lifecycle-missing`).         | `open-forge doctor`                   |
| update.lifecycle-unavailable        | warning  | lifecycle-unavailable        |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.lifecycle-blocked            | error    | lifecycle-blocked            |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.ownership-observation        | info     | ownership-observation        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.ownership-observation`).     | `open-forge doctor`                   |
| update.ownership-conflict           | error    | ownership-conflict           |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.target-unavailable           | warning  | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.target-unavailable`).        | `open-forge doctor`                   |
| update.target-unsafe                | error    | target-unsafe                |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.source-provenance-invalid    | error    | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.source-provenance-invalid`). | `open-forge doctor`                   |
| update.fingerprint-unsupported      | error    | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.fingerprint-unsupported`).   | `open-forge doctor`                   |
| update.retired-content-preserved    | warning  | local                        | row `<path>  kept; no longer part of this release`                                                                                                                                                                                                                                                                                       | `open-forge update --prune --dry-run` |
| update.retirement-ineligible        | error    | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.retirement-ineligible`).     | fix by hand                           |
| update.projection-unavailable       | warning  | projection-unavailable       |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.generated-region-unsafe      | error    | generated-region-unsafe      |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.plan-blocked                 | error    | local                        | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Update/Shared/Wording/UpdateWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`update.plan-blocked`).              | `open-forge doctor`                   |
| update.recovery-conflict            | error    | recovery-conflict            |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.recovery-unavailable         | warning  | recovery-unavailable         |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.recovery-artifact-retained   | warning  | recovery-artifact-retained   |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.write-failed                 | error    | write-failed                 |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.verification-failed          | error    | verification-failed          |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.lifecycle-publication-failed | error    | lifecycle-publication-failed |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.recovery-failed              | error    | recovery-failed              |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.operation-failed             | error    | operation-failed             |                                                                                                                                                                                                                                                                                                                                          |                                       |
| update.interrupted                  | error    | cancelled                    |                                                                                                                                                                                                                                                                                                                                          |                                       |

## Scenarios

### Catalogue situations

`up-to-date`, `changed-file-replaced`, `missing-file-restored`,
`retired-kept`, `retired-pruned`, `dry-run-changes`, `no-ownership-record`,
`confirmation-unavailable`, `write-failed-partial`, `cancelled`, `invalid-input`.

### Open maintainer questions

The native up-to-date report includes a `Workspace: <workspace>` echo when `--workspace` is explicit, although the catalogue's minimal one-line example omits it. This contract records the native echo and leaves the precedence question unresolved. **Maintainer decision remains open.**

## Other Limits

Update doesn't replace arbitrary user, Extension, shared, unknown, retired-only or route-unsafe content. It doesn't repair lifecycle headings, rewrite overwrite companions, change an external source or `.temp/`, or add runtime behavior. See [formatter advice](behavior.md#formatter-advice) for the limits on formatting.

## Implementation Checks

The [ownership design](../../technical-designs/lifecycle-provenance.md) defines serialization and current source alignment. The [mutation design](../../technical-designs/mutation-and-recovery.md) defines locking, recovery bundles and temporary artifacts. The [CLI
Architecture](../../architecture.md) owns parser roles, filesystem identity and
containment invariants, concurrency boundaries, diagnostics, and Native AOT
structure. Gate 5 must prove those boundaries, the shared result schema and exit
mapping from the [Shared Result
Coordinates](../shared/result-coordinates/interface.md), and the embedded
inventory/hash realization from the [Embedded Payload Technical
Design](../../technical-designs/embedded-payload.md).

## Public Conformance

Evidence covers syntax, the confirmation matrix, current/intended comparison,
ordinary owned replacement/restoration, explicit prune, removed categories,
unknown ownership, shared allow-list and other-owner boundaries, reserved and
physical paths, region-only hosts, and stale or absent receipts. Recovery tests
assert preparation before deletion, prior bytes, successful retention and review
advice. Both output views retain one truthful publication result, exact effects,
findings and verification. Repetition and dry-run remain effect-free when
appropriate. Managed and Native AOT checks exercise real filesystem behavior.

## Executable Wording References

CLI help syntax: [`update.help.syntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Update/UpdateText.cs).

<!-- @OpenForgeTextRef update.help.syntax -->
