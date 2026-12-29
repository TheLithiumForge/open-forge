---
open-forge:
  description: Accepted Interface for establishing managed Extension packages, resolving dependencies, and applying only eligible initial force
  responsibility: Define Extension install syntax, source universe, selection, management establishment, trust, ownership, effects, results, and errors
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Install, Interface, Lifecycle, Ownership, Dependency, Safety, CurrentTruth]
---

# extension install Interface Contract

The `extension install` Interface contract defines how the CLI installs packages and their required dependencies.

See the [Extension rules](../_extension.md#shared-rules).

If a managed package differs from its source, Install directs you to Update.
For dependency order and verification, see [Behavior](behavior.md).

## Help

The purpose sentence is: Install selected Extensions and their required dependencies.

### Usage

```text
open-forge extension install [<stable-id>...] [options]
```

## Ownership Source

If a selected package's recorded dependencies or paths change, use
`extension update`. If Install skips a lock write, target effects can still
proceed. Record verification is `not-requested`. After target effects, Install
checks a planned or preserved readable receipt again.

## Purpose And Boundary

`extension install` establishes managed ownership for explicitly selected absent
Extension package IDs and their exact dependency closure. It may verify an exact
trusted managed installation as a no-op. It is not ordinary managed update.

An existing managed ID with changed, missing, retired, or source-divergent state
is not reconciled by install. It returns the facts and directs the caller to
`open-forge extension update`. `--force` does not change that rule. An installed
ID without current source bytes cannot claim an exact no-op.

Install uses one selected source universe, one dependency closure, one route
projection, one payload plan, and one Extension lifecycle-section publication.
It never removes or rewrites the package source.

## Syntax

```text
open-forge extension install [<stable-id>...] [--source <package-or-catalogue-path>] [--all] [--force] [--automatic] [--dry-run] [global flags]
```

Use [Global CLI Flags](../../shared/global-flags/interface.md) and the
repeatable [permission option](../_extension.md#consumer-permissions).
Install adds no aliases, `--yes`, version selector, package manager mode or
replacement leaf.

## Workspace And Framework Anchor

Install needs the [Framework anchor and route hosts](../_extension.md#target-safety).
If a required check gives `incomplete` or `blocked`, nothing is installed.
An unrelated readable malformed
ordinary-metadata host outside the selected package's affected ancestor closure
may instead be reported as an unavailable projection host and omitted from
generated effects; all otherwise available topology projections remain in the
plan. The selected package is still applied with a visible
`extension-install.metadata-projection-skipped` Attention2 finding. This narrow
skip never covers unreadable or unsafe metadata, native Skill malformed
requirements, selected/affected hosts, or a missing anchor. The installed anchor
includes the existing selected main-root container, so Extension Install
cannot form a plan or create the main root when that container is absent. This does
not change the shared directory-creation capability: after the anchor is
established, this command may use it only for explicitly planned missing
descendant directories beneath the workspace for admitted targets.

## Source Universe

Use one [package source](../_extension.md#package-sources) for the selected
roots and all their dependencies. The [dependency rules](../_extension.md#dependency-selection)
define when the manifest supplies the ID. For multiple packages, select
exact IDs or `--all`.

## Selection And Flags

| Input             | Role                                                                          | Repetition and composition                                                                                                                          |
| ----------------- | ----------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------- |
| `<stable-id>...`  | Explicit root package IDs                                                     | Repeatable positional subjects. Duplicate IDs are invalid rather than last-wins.                                                                    |
| `--source <path>` | One exact package or catalogue source                                         | Singleton; repetition is invalid.                                                                                                                   |
| `--all`           | Select all applicable available package roots in the selected source universe | Boolean and idempotent. It conflicts with explicit IDs. It never means all files or all sources.                                                    |
| `--force`         | Eligible initial-occupant replacement authority                               | Boolean and idempotent. It never updates managed divergence or adopts old bytes.                                                                    |
| `--automatic`     | Guided-input policy                                                           | Boolean and idempotent. It suppresses interaction but never chooses among packages, broadens to `--all`, or adds force, prune, adoption, or bypass. |
| `--dry-run`       | Preview policy                                                                | Boolean and idempotent. It shares the application plan and writes nothing.                                                                          |

### Initial force

Normal install may write an absent package footprint only when every target is
safely absent and ownership, route, containment, marker, source, and recovery
facts are complete. An exact current source destination already
occupied before management is an eligible initial occupant only when no trusted
owner or competing manager, route collision, marker ambiguity, containment risk,
or recovery collision exists.

`--force` may replace only that exact eligible current source-footprint occupant.
It writes current package bytes and records only the verified new state. It does
not adopt the occupant's old bytes, override another owner, repair a marker,
replace a route collision, or bypass recovery. A known user-owned, Framework-
owned, Extension-owned, unknown, or ambiguous path is not force-eligible.
For an ownership conflict or protected-path refusal, minimal blocked output
retains the exact occupied `finding.Target` path and unchanged cause; it never
collapses the refusal to a count-only headline.

Managed divergence remains blocked and directs to `extension update`, even with
`--force`.

### Automatic and wizard behavior

Omitted `--source` always selects the embedded catalogue. The command never asks
the caller to choose that deterministic default.

A prompt-capable human request may ask only for one unresolved multi-package
selection or one eligible initial-force choice. The selection prompt makes
the complete finite package inventory navigable through the shared checkbox
selection view. If keys are unavailable, enter choice numbers separated by
whitespace or enter `all` in any letter case.
The selected rows resolve to exact stable package IDs as the selected roots. The prompt
repeats locally after an invalid answer and displays the complete dependency
closure after selection. Dependencies are required by the selected roots and
cannot be deselected. The initial-force prompt grants authority only for the
exact eligible initial occupants displayed for that request.

Empty line input or end-of-input during package selection cancels without writes.
End-of-input during the initial-force prompt gives `invalid-input` without writes. Caller
cancellation during either prompt is a no-write `cancelled` result. A caller
may decline eligible initial force; that leaves the occupants unchanged and
returns `blocked`. After selection, any required permission approval, and any
initial-force consent, an effectful non-dry-run plan asks
`Apply these changes? [y/N]` unless `--automatic`. `--force` supplies only
initial-force authority; it does not supply the final apply confirmation. Dry-run
and a verified no-op bypass write confirmation.

JSON, `--automatic`, and other non-interactive requests never prompt. An effectful
apply in JSON or another non-interactive mode requires `--automatic`; without it
nothing is applied or written. A missing
package selection in a multi-package source is `invalid-input`, and an eligible
occupant without explicit `--force` is `blocked`. `--automatic` never asks these
missing-input or force questions. It uses only explicit IDs, explicit `--all`, or
the permitted single-package manifest-ID inference plus deterministic safe effects.
It grants neither selection nor force and never broadens selection, adds
replacement, adoption, ownership, or a safety bypass.

## Lifecycle Identity, Ownership, And Generated Navigation

Install publishes the selected [ownership receipt](../_extension.md#ownership-receipts)
last. See [verification order](behavior.md#preflight-dry-run-application-and-recovery)
for the checks before and after publication.

Managed ownership is stable package ID plus its declared dependency and path
membership. Source and version are descriptive receipt metadata. No stored hash,
workspace binding or policy establishes currentness. Matching paths or bytes do
not transfer ownership of manually copied or externally managed files.

For shared files, compare [content and path compatibility](../_extension.md#content-comparison)
across all owners.

A missing, duplicate, reversed, nested or ambiguous required `Entries`
section blocks Install. Force can't repair it.

Every package payload target must be a canonical portable workspace-relative
file. Validate complete closure, exact consumer grants for external files, and
all protected destination rules before permission or content effects. The
established Framework anchor keeps the main root itself outside both payload and
directory-effect sets. Only declared missing ordinary parents beneath the
workspace can be directory-create effects; an external grant covers the exact
file and does not grant ownership of its parents or siblings.

## Recovery Boundary

After final verification, Install deletes only its own bundle under the
[lifecycle recovery rules](../_extension.md#lifecycle-recovery).
If a failed deletion leaves a confirmed bundle and there's also a finite
lifecycle observation, show both facts. Cleanup guidance gets the one next action.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                                         | Headline                                                                                                               | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | one package                                                                                                  | `Installed the <id> Extension.`                                                                                        |    0 | stdout |
| completed               | with dependencies                                                                                            | `Installed the <id> Extension and <N> packages it requires: <ids>.`                                                    |    0 | stdout |
| completed               | several selected                                                                                             | `Installed <N> Extensions: <ids>.`                                                                                     |    0 | stdout |
| completed               | already installed and equal                                                                                  | `The <id> Extension is already installed and matches the package. Nothing to do.`                                      |    0 | stdout |
| completed (dry run)     | planned                                                                                                      | `Would install the <id> Extension.` (variants as above)                                                                |    0 | stdout |
| completed-with-warnings | no content directory, isolated unrelated malformed projection host, lifecycle observation, retained recovery | `Nothing was installed from <source>: the package has no content directory.` / install headline + visible finding rows |    2 | stdout |
| incomplete              | selected/required source, Framework, route host, permissions or recovery unreadable                          | `The <id> Extension could not be installed: <limitation>. Nothing was changed.`                                        |    3 | stdout |
| invalid-input           | bad ID, invalid package, no selection possible, prompt ended                                                 | `Cannot install: <problem>.`                                                                                           |    4 | stderr |
| blocked                 | permission required or declined, existing file, changed since install, conflict, lock, target changed        | `Cannot install <id>: <reason>.`                                                                                       |    5 | stderr |
| failed                  | after effects                                                                                                | `Extension install stopped after <n> of <m> changes.`                                                                  |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                                                     | `Extension install was cancelled. Nothing was changed.`                                                                |  130 | stderr |

### Text by level

`minimal`, with dependencies:

```text
Installed the orchestration Extension and 2 packages it requires: planning, project-documents.
  Created 9 files under .agents/workflows, .agents/patterns and .agents/templates
  Updated the Entries section of 3 files
  Saved a grant for tools/review to .agents/open-forge.json
```

`minimal`, permission required outside a terminal (stderr):

```text
Cannot install team-tools: it writes outside .agents and no grant allows that.
  tools/review   (directory: everything under it)
  Or add "tools/review" to allowInstallPaths in .agents/open-forge.json.
Next: open-forge extension install team-tools --allow-path tools/review
```

`minimal`, no content (exit 2):

```text
Nothing was installed from ./mypkg: the package has no content directory.
  Package files belong under ./mypkg/content/.agents/.
```

`minimal`, existing file without `--force` (stderr):

```text
Cannot install my-tools: 1 file already exists where the package would write.
  .agents/workflows/review.md
Preview replacing it.
Next: open-forge extension install my-tools --force --dry-run
```

`standard` adds `Workspace:`, the source, every created file as a row with
its package, the grant scope, and the
dependency order.

`full` adds the unchanged Entries sections, the permission evaluation, the
Framework fingerprint, recovery and verification facts in words.

Every generated Entries target and its effect outcome remain visible at
`minimal`, including blocked, failed and cancelled effects. An effect that did
not start reads `not started`.

An isolated unrelated malformed ordinary-metadata finding remains visible in
minimal apply, dry-run, and verified no-op output. It names the exact source or
projection host and cause, while preserving the selected package effects and
all other available topology projections. It never presents an unreadable or
unsafe boundary as skippable.

### Prompts

Per [04](../../../../../../archived/cli-development/tasks/task30-g4/04-interaction-system.md), when applicable the prompt order is:
multi-select when the source has several packages and no ID was given; Permission
for paths outside the primary content locations. initial-force consent for eligible existing files
(`Allow replacing the 1 existing file listed above? [y/N]`). Plan review and
final apply confirmation follow. The final question is `Apply these changes? [y/N]`,
or `Apply these changes, including replacing <N> existing files? [y/N]` when the
plan replaces whole files. Initial-force consent and final apply confirmation are
distinct, and `--force` skips only the former.

### Transcript — completed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-completed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_single-package/single-package.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-completed-with-warnings). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_no-content-directory/no-content-directory.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-incomplete). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_source-unreadable/source-unreadable.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-invalid-input). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_no-selection-non-interactive/no-selection-non-interactive.minimal.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-blocked). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_lock-held/lock-held.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-failed). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PartialWriteFailure/write-failed-partial.minimal.txt).

### Transcript — cancelled

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-install-cancelled). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_cancelled/cancelled.minimal.txt).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                                                                                        |
| -------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, force, automatic, source { kind, path }, packages: [ { id, version, selected: bool, requiredBy: [...] } ], permissions { decision, required: [...], missing: [...], saved: bool } }` |
| standard | + per effect `owner`, `sections: [ path ]`, `selection { method } `                                                                                                                           |
| full     | + `entriesUnchanged: [ path ]`, `frameworkFingerprint`, `verification`, `recovery` details                                                                                                    |

## Semantic Results

### Effects wording

Created files: at `minimal` counted by directory (`Created 3 files under
.agents/workflows`), at `standard` rows `<path>  created (<package>)`;
replaced existing files always rows `<path>  replaced (your previous file is
in the recovery bundle)`; `Updated the Entries section of <path>` (`minimal`
counts them when more than three); `Saved a grant for <path> to
.agents/open-forge.json`; at `standard`, the lock row follows its lifecycle:
`ownership record would be updated` in a preview, `ownership record updated`
after verified publication, and no success claim on a blocked, no-op or
unverified result. Dry run: `Would
create`, `Would update`, `Would save`. Partial: `created`, `not started`,
`final state unknown`.

### Counts and limitations

`packagesInstalled`, `filesCreated`, `filesReplaced`, `sectionsUpdated`,
`grantsSaved`.

## Errors And Boundaries

### Findings catalogue

| Code                                            | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                                           | Next                                                             |
| ----------------------------------------------- | -------- | ----------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| extension-install.settings-invalid              | error    | local                         | Required workspace settings are invalid.                                                                                                                                                                                                                                                                                                                                          | Correct the named settings before retrying.                      |
| extension-install.settings-unavailable          | warning  | local                         | Required workspace settings cannot be observed.                                                                                                                                                                                                                                                                                                                                   | Restore access before retrying.                                  |
| extension-install.removed-extension             | error    | local                         | A selected package or dependency is excluded.                                                                                                                                                                                                                                                                                                                                     | Clear its removal entry only when restoration is intended.       |
| extension-install.path-excluded                 | info     | local                         | An excluded destination remains untouched.                                                                                                                                                                                                                                                                                                                                        | none                                                             |
| extension-install.excluded-ancestor             | error    | local                         | Selected content requires a missing excluded ancestor.                                                                                                                                                                                                                                                                                                                            | Clear all covering exclusions only when restoration is intended. |
| extension-install.invalid-input                 | error    | invalid-input                 |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.selection-required            | error    | selection-required            |                                                                                                                                                                                                                                                                                                                                                                                   | `open-forge extension list`                                      |
| extension-install.interaction-ended             | error    | interaction-ended             | (status `cancelled`; record the classification change)                                                                                                                                                                                                                                                                                                                            |                                                                  |
| extension-install.source-unavailable            | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Install/Shared/Wording/ExtensionInstallWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-install.source-unavailable`).           | none                                                             |
| extension-install.source-invalid                | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Install/Shared/Wording/ExtensionInstallWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-install.source-invalid`).               | fix by hand                                                      |
| extension-install.package-content-missing       | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Install/Shared/Wording/ExtensionInstallWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-install.package-content-missing`).      | none                                                             |
| extension-install.framework-unavailable         | warning  | framework-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.framework-unsafe              | error    | framework-unsafe              |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.lifecycle-unavailable         | warning  | lifecycle-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.lifecycle-blocked             | error    | lifecycle-blocked             |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.lifecycle-observation         | info     | ownership-observation         |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.managed-divergence            | error    | managed-divergence            |                                                                                                                                                                                                                                                                                                                                                                                   | `open-forge extension update <id>`                               |
| extension-install.package-contents-changed      | error    | managed-divergence            | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Install/Shared/Wording/ExtensionInstallWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-install.package-contents-changed`).     | `open-forge extension update <id>`                               |
| extension-install.initial-force-required        | error    | target-occupied               | row per existing file                                                                                                                                                                                                                                                                                                                                                             | `open-forge extension install <id> --force --dry-run`            |
| extension-install.ownership-conflict            | error    | ownership-conflict            |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permission-required           | error    | permission-required           |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permission-declined           | error    | permission-declined           |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permissions-invalid           | error    | permissions-invalid           |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permissions-unavailable       | warning  | permissions-unavailable       |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permissions-changed           | error    | permissions-changed           |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.permission-write-failed       | error    | permission-write-failed       |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.target-unsafe                 | error    | target-unsafe                 | includes reserved paths: `<path> is reserved for Open Forge's own files.`                                                                                                                                                                                                                                                                                                         |                                                                  |
| extension-install.projection-unavailable        | warning  | projection-unavailable        | Required projection could not be established; remains incomplete.                                                                                                                                                                                                                                                                                                                 |                                                                  |
| extension-install.metadata-projection-skipped   | warning  | metadata-projection-skipped   | Exact readable malformed source whose unrelated host projection was skipped; retain cause.                                                                                                                                                                                                                                                                                        |                                                                  |
| extension-install.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                                            |                                                                  |
| extension-install.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                                  |                                                                  |
| extension-install.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.topology-verification-failed  | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/Install/Shared/Wording/ExtensionInstallWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-install.topology-verification-failed`). | `open-forge doctor`                                              |
| extension-install.lifecycle-publication-failed  | error    | lifecycle-publication-failed  |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |
| extension-install.interrupted                   | error    | cancelled                     |                                                                                                                                                                                                                                                                                                                                                                                   |                                                                  |

## Scenarios

### Catalogue situations

`single-package`, `with-dependencies`, `select-from-source-prompt`,
`no-selection-non-interactive` (invalid-input), `permission-required-non-interactive`
(blocked), `permission-prompt-always`, `permission-prompt-once`,
`allow-path-flag`, `existing-file-without-force` (blocked), `with-force`,
`already-installed` (no-op), `changed-since-install` (blocked, points at
update), `no-content-directory` (warnings),
`unrelated-readable-malformed-metadata` (warning with selected effects),
`dry-run`, `source-unreadable`, `lock-held`, `write-failed-partial`, `cancelled`.

### Open maintainer questions

The catalogue says `--all cannot be combined with package IDs.`; the native command says `Explicit Extension IDs and --all cannot be combined.` The same wording conflict is present in Extension Update and is kept unresolved. The no-content case is current native behavior: `Nothing was installed from <extension-source>: the package has no content directory.` followed by the required content-path row. **Maintainer decision remains open.**

## Next rules

When required permissions are missing, preserve both existing permission
options. In text, place the settings alternative before the runnable `Next:`
action, which remains the final text line. Preserve the exact option strings
and the structured `Next` action and reason.

Force previews and permission retries preserve the complete typed request:
every selected root ID or `--all`, `--source`, an explicit `--workspace`,
existing `--allow-path` grants, authority flags, preview mode and presentation
options. Quote each path for the supported shell. A force action adds
`--force --dry-run`, and a permission action adds the missing `--allow-path`.
Only missing confirmation adds `--automatic`. Text and JSON carry the same
formed command. Category restoration and package Update previews also retain
the selected workspace, and package Update retains the source.

## Non-Goals And Public Conformance

Install does not update managed divergence, delete retired content, remove a
package source, select IDs by automatic inference from a multi-package source,
use semver to choose a source, access a network/registry/cache, adopt unmanaged
content, mutate Framework ownership, repair markers, run a formatter, use a
hidden `index` command, or create a saved plan/journal.

Conformance must cover exact source universe and ID rules, explicit `--all`,
single-package inference, dependency-first closure and failures, Framework-anchor
and route-host prerequisites, isolated unrelated readable malformed projection
hosts with preserved available topology, absent/no-op/divergent/initial-force states,
automatic and exact bounded prompt behavior, trusted/untrusted/absent handling,
shared owners, Library-record and projection collisions, independent no-follow
final-leaf guards, semantic fingerprints, generated navigation, eligible
workspace-relative payload targets, rejection before planning, directory effects
limited to missing descendants beneath the workspace for admitted targets,
reserved paths, exact occupied target paths in minimal refusal output, complete planning, dependency-first target/generated effects, topology
verification, last-effect Extension lifecycle publication, final target and
lifecycle rereads, local recovery-bundle storage and verification, typed
post-verification deletion state/disposition facts, dry-run parity, the exact
ordered result and finite findings, seven statuses/streams, JSON, no mutation of
sources and no runtime or shipping claim.

## Executable Wording References

CLI help syntax: [`extension.install.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Install/ExtensionInstallText.cs).

<!-- @OpenForgeTextRef extension.install.help.syntax -->

## Approved Journey Wording References

- [ExtensionInstallPhrases.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/Install/ExtensionInstallPhrases.cs)
  <!-- @OpenForgeTextRef extension.install.phrase.ownership-conflict -->

### Excluded Package Files And Dependency Counts

Report existing excluded-path facts for each partly excluded package in every text detail level. On Essentials, Planning says `Planning's starter files would be skipped because Templates is left out.` The applied receipt uses `were skipped`. Other categories name the actual package, excluded file count and category. File-only exclusions retain their existing path findings. Keep enabled files, package records and JSON shape unchanged. Use the same category-restoration and package-update guidance below.

Human previews and results use `1 package it requires` and `2 packages it requires` with the same dependency IDs and order. A fully excluded package is recorded as installed with no owned paths. When every selected package file is excluded and ownership publication is planned or verified, the headline says `Would record the core-templates Extension without its files, because Templates is left out.` or `Recorded the core-templates Extension without its files, because Templates is left out.` Substitute the actual package IDs and excluded categories from plan facts, with plural forms for several packages or categories. Name a left-out Framework folder inside a category, such as a Memory state, by its route ID, such as `memory/emerging`. Keep the skipped count, for example `All 8 package files from core-templates were skipped.` Omit separate lines that repeat the headline's exclusions or record outcome. A verified repeat says `Already recorded the core-templates Extension without its files, because Templates is left out.` It retains its no-op status and effects. A partly excluded closure keeps the normal installation headline and explains each fully excluded package below it.

For each fully or partly excluded package with known category exclusions, human output supplies the complete next step:

```text
To add its files, restore Templates and update the package:
  open-forge route init templates --framework --dry-run
  open-forge extension update core-templates --dry-run
```

Substitute the actual categories and package ID from plan facts. Print a Route Init preview for each category, followed by that package's Update preview. File-only or directory-only exclusions retain their destination explanation without guessing a category.

After restoring the category, Install still blocks and directs to Update. When the selected package has the same recorded source, version and dependencies, its record has no paths or regions, and all its current package destinations are absent, say `core-templates is already installed without its files. Update it to add them.` with `Next: open-forge extension update core-templates`. This describes the empty file record without claiming historical exclusion evidence. Other file or dependency mismatches retain their existing explanation and update action. Exclusions, ownership, JSON facts, statuses and exits stay unchanged. A declined reviewed Install plan reports cancellation with no completed Entries-update row unless an effect was verified.
