---
open-forge:
  description: Current accepted interface for workspace status, context-size comparison, root customization, managed Extensions, and recognized recovery bundles
  responsibility: Define the new CLI `status` command without turning orientation into diagnosis or duplicating Architecture mechanics
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Status, Interface, Context, Measurement, Extension, Recovery, CurrentTruth]
---

# Status Interface Contract

`status` is a read-only command that reports the setup and context size of one workspace.

See the [shared rules](../_contracts.md#shared-rules).

For example, you can compare what the CLI ships with what your workspace
loads at startup. For a full diagnosis, run `open-forge doctor`.

## Workspace Layout

Status names the context folder for a custom root. Its optional `data.layout` contains `mainRoot` and `loaderPath`, and is omitted for the default layout.

Known outside directory registrations add optional `data.outsideRoutes` at every
JSON detail, in settings declaration order. Each item has canonical directory
`path` without `./` or a trailing slash and directory-observation `state`:
`available`, `missing`, `unsafe` or `unavailable`. Optional boolean `listed` is
true only for a proven direct logical Loader row to the declared canonical
catalogue or an actual recognized entrypoint at that exact directory. A stale
canonical row can establish listing without loading a compatibility source.
Descendant rows and physical aliases do not establish root listing. False
requires complete absence evidence. Omit `listed` when that evidence is unknown.

Omit the collection for a known-empty registration set. Also omit it when the
registration inventory is unknown, retaining the existing typed coverage and
cause. Neither omission invents an observed empty set. Human standard, full and
debug views show a separate Outside routes section after included files when
registrations are represented, distinguishing listed, unlisted and unknown
listing. Existing primary and file-only output stays unchanged when absent.
Directory state, entrypoint validity, loading, ownership and permission remain
separate. Unlisted registration alone is informational. Missing, unsafe or
unavailable registered inventory uses truthful context-inventory diagnosis,
without calling the workspace or installation absent.

## Help

The purpose sentence is: Show whether Open Forge is installed and whether its setup needs attention.

### Usage

```text
open-forge status [options]
```

## Status And Boundary

This current Crystallized Interface Contract defines the inputs, results and public
verification requirements for `status`.

For the JSON schema and numeric exits, see [Shared Result Coordinates](../shared/result-coordinates/interface.md).
Token estimation, recovery bundle identity and Status source placement are
implementation details. See the [CLI Architecture](../../architecture.md).

For the Framework rules behind these measurements, see the
[loading contract](../../../framework/routing/loading.md), [routing model](../../../framework/routing/model.md),
[scope rules](../../../framework/routing/scope.md) and [overwrite rules](../../../framework/routing/overwrites.md).

## Maintenance Orientation

Status reports whether observed generated navigation matches the current sources and identifies incomplete metadata comparisons. It does not complete missing fields, scaffold chains or repair links. Use Doctor for diagnosis and its next action, then preview Index or Repair. Prefilled maintenance tags do not imply acceptance. Context-size figures reflect current source bytes, including installed Skill guidance.

## Purpose

Status answers these questions:

- How much context would the Framework shipped with this CLI load at startup?
- How much context does the Framework load for this workspace at startup now?
- How much context is available in total?
- Which context may load again at continuity boundaries?
- Which continuity sources contribute the most content?
- Which root categories were added or removed relative to the shipped Framework?
- What Framework and Extension lifecycle sections are readable, and which trust
  or lifecycle-coverage state do they report?
- How many Extensions and managed files are recorded, including installed facts
  whose package source is unavailable?
- What bounded Workspace Library record, source-root availability, and registered
  projection-link facts are readable, including their IDs and current, missing,
  changed, blocked, and unavailable counts?
- Which exact-name recovery candidates are present, what path and integrity
  condition does each have, and how many verified finals and incomplete drafts
  are there?

For the conditions that make results repeatable, see [Operation](behavior.md#operation).

## Syntax

```text
open-forge status [global flags]
```

`status` takes no operands or command-specific flags. All [global flags](../shared/global-flags/interface.md)
apply, including workspace selection, format, detail, severity filters, help
and version.

## Workspace

The command uses the exact current working directory or exact
`--workspace <path>` value. It does not search upward, select a Git root, or infer
another workspace from an `AGENTS.md` or `.agents` directory.

A selected directory without Open Forge installed is a valid status subject. If
the absence can be established safely, that uninstalled state is complete. The
`Initial (shipped)` measurement remains measured whenever the
embedded Framework payload is available. For that uninstalled subject, current
startup, Difference, startup percentage, continuity, and root-category facts are
not-applicable, not unavailable. Total available context remains a numeric
physical inventory when it can be measured safely. Lifecycle and recovery facts
retain their own rules. An applicable fact that cannot be measured is
unavailable and makes the result incomplete. A missing, unavailable, or
non-directory workspace is blocked.

## Inspection Boundary

`status` inspects only the facts needed for its summary:

- The canonical workspace entry and supported context files in both primary content locations.
- The declared outside directory registrations, their retained directory and
  entrypoint facts, and eligible registered source inventory.
- Settings `roots`, loader-listed files outside the primary content locations and their catalogue
  descendants, limited to the selected workspace.
- The embedded Framework payload distributed with the running CLI.
- Entrypoints, generated `Entries`, loading tags, and overwrite companions needed
  to calculate startup and continuity context.
- The current `Loader`'s direct root categories.
- One shared read of `.agents/open-forge.lock.json`, with separate Framework,
  Extension, and Library claims, including typed Library roots and mappings.
- Workspace and legacy recovery stores, limited to exact-name final and draft
  candidates for the selected normalized physical workspace path.

The command may enumerate and stream supported context files to measure their
content. It does not build the complete context graph, parse ordinary links or
named sections, validate every route, inspect unrelated workspace files, or
construct a mutation plan.

### Ownership And Current Target Facts

Status follows the shared [ownership and target checks](../../shared-operation-contract.md#ownership-and-target-checks).

Each workspace has its own Library records and registered links. Their checks are separate from Framework and Extension checks.
See [Workspace Libraries](#workspace-libraries) for what Status reads.

If the lock exists but can't be read or understood, for example after a merge
conflict, Status reports one `status.ownership-record-unreadable` warning and
ends `incomplete`. It adds no warning for each fact the lock leaves unknown. In
JSON, `extensions` and `libraries` are then `null` and `frameworkFiles` is
absent. The counts for `Entries` sections, Framework files, Extensions and
Libraries are `null`, with the reason in `limitations`.

## Context Inventory

### Included files

Count registered settings `roots` as listed when a loader row lists the path,
unlisted when no loader row lists it, or missing when no file exists. Missing takes
precedence. Count unregistered loader rows outside the primary content locations separately.
Registrations never switch files on or restore loader rows.

### Context File

The human display uses `Files`. The status inventory has one closed content
boundary:

- The canonical workspace `AGENTS.md` entry when it is an ordinary UTF-8 file.
- Every ordinary UTF-8 Markdown file with a `.md` suffix that is physically
  contained below the selected workspace’s primary content locations.
- Eligible ordinary Markdown in registered outside directories, including
  unlisted registrations. Registration supplies inventory scope and does not
  activate that content or give its folders primary category semantics.
- Active loader-listed text files outside the primary content locations and files reached through
  their catalogue Entries. These files need no Open Forge frontmatter.

The inventory follows these rules:

- Count each canonical workspace-relative path once in an inventory. With
  outside registrations, resolve overlapping inventory, linked-file and
  workspace-entry contributions to physical identity and count each physical
  layer once while retaining all logical loading roles.
- Count a base and its valid overwrite companion as two files because both
  contribute content.
- Exclude an orphan overwrite because it cannot be selected as context by itself.
  Its presence makes the total inventory incomplete rather than silently treating
  it as available context.
- Do not count generated `Entries` separately from the entrypoint that contains
  them.
- Do not count ordinary local link targets outside the primary content locations merely because
  another file links to them.
- Do not count provider bridges, workspace settings, the ownership lock, recovery
  bundles, drafts, or other operational metadata as context.
- Do not count non-Markdown Skill resources or other support files as context.

Malformed Markdown remains measurable when its UTF-8 bytes are readable, even
when route-dependent startup resolution is incomplete. A non-UTF-8 Markdown file
makes the affected inventory incomplete rather than being converted or ignored.

Structured results may use `sources` and ordered source layers where that
precision is needed. Human output keeps `Files` because the displayed counts are
physical files.

### Startup Context

Required files outside the primary content locations follow `#LoadNow`,
`#KeepInMind` and inherited conditions through included catalogues.
Each physical file contributes once.
Conditioned required files remain pending because Status has no working-file
operands. They make the result incomplete while the known contribution remains
measurable. The report names the startup contribution outside the primary content locations.

Status measures the files required when work starts or resumes. These are
the files that [Context returns without a source](../context/interface.md#no-explicit-source).
Status applies the current target-sensitive `#KeepInMind` rules and doesn't
print file content or use the frozen MVP's broader traversal.

### Initial And Current

The startup table has three rows:

| Row                 | Meaning                                                                         |
| ------------------- | ------------------------------------------------------------------------------- |
| `Initial (shipped)` | Startup context resolved from the Framework payload embedded in the running CLI |
| `Current workspace` | Startup context resolved from the selected workspace now                        |
| `Difference`        | Current workspace minus Initial for each metric                                 |

`Initial` is not a saved installation snapshot or previous invocation. Status is
stateless and stores no historical baseline. Updating the CLI may change the
embedded Framework used for this comparison.

Changes in size or content, including additions and removals, don't affect
status on their own. If both operands are numeric, `Difference` is signed,
including zero. If a required operand is unavailable, so is the difference.
If the comparison doesn't apply, the value is `not-applicable`.

### Total Available Context

Total available context is the unique current context-file inventory, including
both startup and on-demand files. It reports files, characters, UTF-8 size, and
estimated tokens.

The displayed startup percentage is:

```text
current startup UTF-8 bytes / total available UTF-8 bytes
```

It shows how much of the available context loads at startup. The remainder is
available for explicit or routed selection. Total available context does not
claim that every file is relevant to one task or that an agent will load all of
it.

The percentage is numeric when current startup and total available UTF-8 bytes
are numeric and the total is greater than zero. When both byte values are zero,
the percentage is not-applicable. A positive current value with a zero total is
an incomplete accounting invariant, so the percentage is unavailable and the
result is incomplete. An unavailable required operand makes the percentage
unavailable.

### Continuity Context

Continuity context is the subset of current startup context that may load again
at a #KeepInMind boundary while the scope remains active. It includes exposed
tagged sources and their applicable visible child closure, with adjacent
overwrites. It does not add untagged ancestors solely for refresh.

The human label is:

```text
May load again later:
```

It may load again after a handoff, context restoration, before closeout, or at
another defined continuity boundary. It is not claimed to load on every model
request, prompt, message, or tool call. Its metrics are a subset of current
startup metrics and must not be added to the startup total.

### Largest Continuity Sources

At `full` and `debug`, text shows the three largest logical continuity sources
by UTF-8 size. If fewer exist, it shows all of them. JSON carries every logical
continuity-source contribution in the same order. The list is absent at `minimal`
and `standard`. A base and its valid overwrite companion count as one source.
Its size is the sum of both ordered layers. It appears once under its
[automatic source ID](../shared/source-references/interface.md).

Order sources by:

1. Descending UTF-8 size.
2. Canonical source ID as the deterministic tie-breaker.

Size measures contribution alone. It doesn't indicate importance, quality
or where a source belongs. Diagnosis and placement advice belong to `doctor`.

## Measurements

Every context row uses the same measurements:

| Metric        | Meaning                                                                          |
| ------------- | -------------------------------------------------------------------------------- |
| `Files`       | Exact context-file path count under the inventory rules above                    |
| `Characters`  | Exact Unicode scalar-value count in the measured file text                       |
| `Size`        | Exact UTF-8 byte length of the same measured file text, displayed with IEC units |
| `Est. tokens` | Deterministic rough estimate from the exact character count                      |

Measurements include complete authored file text, including frontmatter,
generated regions, and overwrite content. They do not include CLI identity
blocks, headings, labels, separators, or other presentation added by a renderer.

The accepted planning estimate is:

```text
estimated tokens = ceiling(characters / 4)
```

Human output uses `about` and can round the value for display. Structured
output keeps the unrounded estimate in `tokens`. This estimate
is not a model tokenizer, billing amount, context-window guarantee, latency
estimate, or provider-specific token count.

If Status can't measure characters or UTF-8 bytes safely, that value is
unavailable and the result is incomplete. Never substitute a partial count
or show an unavailable or inapplicable value as zero. Keep all three states
distinct, including when the measured value is zero.

## Workspace Structure

### Root Categories

A root category is one direct root route exposed by the Loader. Status compares
the current Loader with the Loader embedded in the running CLI:

- `Root categories` is the current count.
- `Added categories` exist in the current Loader but not the embedded Loader.
- `Removed categories` exist in the embedded Loader but not the current Loader.

Added categories follow current Loader order. Removed categories follow embedded
Loader order. Category identity uses its exact root route ID.

Added and removed categories are neutral customization facts. Users may add or
remove root routes, and missing shipped categories remain absent unless a
separate lifecycle operation explicitly restores them.

Status does not report a scope count. Scope is a narrowing role performed by a
routed `slug` in context, not a separately declared file type that can be
counted reliably as a shallow workspace statistic.

### Generated Navigation

If the [metadata checks](behavior.md#metadata-checks) show that readable
but malformed metadata is the only reason Status can't generate `Entries`,
the structural state stays `unavailable`. Status reports one
`status.generated-navigation-metadata-invalid` warning for each affected
source path and cause. It keeps all independently known facts, including
installation, toolkit, context and lifecycle facts.

Unreadable inputs or gaps in coverage still give `incomplete`. Unsafe or
ambiguous inputs give `blocked`. Native Skill metadata and other native
failures still follow their strict rules.

### Extensions And Managed Files

`Extensions` counts distinct installed Extension IDs in trusted `extensions`
lifecycle facts. The lifecycle state remains part of the result:

| Lifecycle state                         | Extensions                      | Managed files                     | Status effect                           |
| --------------------------------------- | ------------------------------- | --------------------------------- | --------------------------------------- |
| `absent`                                | `0 recorded`                    | `none recorded`                   | No status effect alone                  |
| Trusted and empty                       | `0`                             | `none recorded`                   | No status effect alone                  |
| Trusted with records                    | Distinct recorded Extension IDs | States for recorded managed paths | Follows the recorded states             |
| `untrusted`, `incomplete`, or `blocked` | Safe facts or unavailable       | Safe facts or unavailable         | `incomplete` or `blocked` as applicable |

An absent lifecycle section makes no claim about unmanaged extension-like files.
Untrusted or unavailable facts are not converted to empty or trusted counts.

Each lifecycle-recorded managed path contributes once to exactly one state:

| State         | Meaning                                                           |
| ------------- | ----------------------------------------------------------------- |
| `current`     | Current semantic identity matches the current intended payload    |
| `changed`     | Comparable disk content differs from the current intended payload |
| `missing`     | The recorded path does not exist                                  |
| `unavailable` | The target or the intended content can't be read                  |
| `blocked`     | A physical or Markdown check is unsafe                            |

Shared owner sets do not multiply the file count. These are lifecycle facts, not
claims about runtime meaning, user intent, safe replacement, removal authority,
or repairability. Unmanaged files do not enter this summary.

If a package source is unavailable, Status still reports the installed
Extension IDs, owners and paths it can read. Installed files alone can't
show that the package source is current. Standard and higher detail and
structured results keep lifecycle trust and coverage. Minimal text can combine
these with the Extension and managed-file summaries.

### Workspace Libraries

Status reads the `libraries` claims from the same lock snapshot supplied to the
Framework and Extension contributors. Typed IDs, source roots, destination roots,
and source-relative paths derive bounded mapping facts. An absent lock produces
`status.library-ownership-observation` and doesn't change the status. For a lock
that can't be read, see [ownership facts](#ownership-and-current-target-facts).
If only the Library claims in a readable lock can't be interpreted, Status
reports `status.library-record-malformed`, ends `incomplete` and shows
`libraries` as `null`. Status never infers registrations or ownership.

For each recorded Library, Status observes the source root only far enough to
establish workspace-relative lexical and physical containment, an ordinary
directory, and safe real ancestry. No specially named source child is required. It does not enumerate that
source tree to discover unregistered files. `sourceAvailability` is
`available`, `unavailable`, or `not-applicable` and remains separate from
record state.

For each registered mapping, Status observes the destination directory entry
without following it. `current` means a relative file link with the exact raw
target derived from the recorded mapping; `missing` means no destination entry;
`changed` means a safely observed occupant or different target; `blocked` means
unsafe or ambiguous identity, containment, alias, or collision; and
`unavailable` means a required fact could not be read.

Keep the source-relative path and mapped destination path separate. The
automatic source ID comes from the destination and is separate from the
Library ID. For a destination outside the primary content source-reference
rules, `sourceId` is `null`. Neither a management ID nor an empty string can
replace it. Status never reads source bytes, follows a source target,
creates or removes a link or adopts an unregistered link.

The bounded summary exposes the record state, Library IDs, source-root and
source-availability facts, registered-link count, and counts partitioned into
`current`, `missing`, `changed`, `blocked`, and `unavailable`. A safely observed
missing or changed registered link is projection drift and maps to
`completed-with-warnings`; unavailable coverage maps to `incomplete`; unsafe or ambiguous
identity maps to `blocked`. These counts do not claim complete source inventory,
source additions, retirements, or adoption.

### Recovery Bundles

For an absent store, Status reports zero verified finals and zero incomplete
drafts. If it can't read an existing root or the chosen workspace bucket,
the recovery fact is unavailable and Status reports `incomplete`.

Status enumerates only exact deterministic final and draft names directly under
the selected workspace bucket. A final ZIP is `Verified` only when its
source-generated schema-v1 manifest decodes semantically and its exact ordered
entry names and counts, declared lengths and hashes, and exact payload bytes all
validate. A malformed, unsupported, or unreadable exact named final is reported
with its path and `Malformed`, `Unsupported`, or `Unavailable` condition instead
of becoming verified or entering the verified-final count. An exact named draft
is reported with its path as `Incomplete`, enters only the incomplete-draft
count, and never forms a recovery preparation. Unknown names and target-adjacent
files do not enter the result.

For each candidate, Status reports only the kind, path and integrity.
Finals that fail validation count toward neither total.
Status never acquires the workspace lease or treats the workspace lock as a
bundle. Moving a workspace doesn't bind bundles from the old path to
the new one. See [recovery checks](behavior.md#recovery-bundle-accounting)
for safe validation and [Mutation and Recovery](../../technical-designs/mutation-and-recovery.md)
for bundle identity, storage and retention. The separate
[Cleanup operation](../cleanup/interface.md) deletes candidates under a lease.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                                                                                                         | Headline                                                                                                                  | Exit | Stream |
| ----------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | installed, every check complete, nothing needs a look                                                                                                                        | `Open Forge is installed and current.`                                                                                    |    0 | stdout |
| completed               | not installed (no `.agents/loader.md`)                                                                                                                                       | `Open Forge is not installed in <workspace path>.`                                                                        |    0 | stdout |
| completed               | installed, only Info findings (no ownership record)                                                                                                                          | `Open Forge is installed and current.` then the Info rows at `full`                                                       |    0 | stdout |
| completed-with-warnings | changed or missing Framework or Extension files, stale Entries, a proven readable ordinary metadata-invalid generated region, missing Library links, recovery bundle present | `Open Forge is installed, but <N> files need attention.` or `... <N> things need attention.` when a warning is not a file |    2 | stdout |
| incomplete              | a measurement or record could not be read                                                                                                                                    | `Open Forge is installed, but some checks could not finish.`                                                              |    3 | stdout |
| incomplete + warnings   | both                                                                                                                                                                         | `Open Forge is installed, but <N> files need attention and some checks could not finish.`                                 |    3 | stdout |
| invalid-input           | bad flag or operand                                                                                                                                                          | family `invalid-input`: `Cannot check status: <problem>.`                                                                 |    4 | stderr |
| blocked                 | workspace missing, not a directory, unsafe, or a boundary cannot be checked safely                                                                                           | `Cannot check this workspace: <reason>.`                                                                                  |    5 | stderr |
| failed                  | unexpected error                                                                                                                                                             | `Status stopped because of an unexpected error: <reason>.`                                                                |    1 | stderr |
| cancelled               | Ctrl+C                                                                                                                                                                       | `Status was cancelled.`                                                                                                   |  130 | stderr |

### Text by level

`minimal`, healthy:

The bundled Full Core snapshot uses scoped metadata and no workspace additions. Its counts below use Status's character-based token estimate, not a model-specific tokenizer.

```text
Open Forge is installed and current.
  Startup reads 11 of 18 routed files, about 6.6k tokens.
```

`minimal`, healthy with Extensions and a Library:

```text
Open Forge is installed and current.
  Startup reads 19 of 22 routed files, about 8.0k tokens.
  Extensions: development 0.1.0, planning 0.1.0
  Libraries: team-knowledge (12 links)
```

`minimal`, warnings:

```text
Open Forge is installed, but 2 files need attention.
  Warning  .agents/maps/_maps.md         changed since it was installed
  Warning  .agents/patterns/_patterns.md  missing; it was installed by the Framework
  Startup reads 19 of 22 routed files, about 8.0k tokens.
Next: open-forge update
```

`minimal`, incomplete:

```text
Open Forge is installed, but some checks could not finish.
  Startup context could not be measured: .agents/maps/_maps.md could not be read completely.
Next: open-forge doctor
```

`minimal`, not installed:

```text
Open Forge is not installed in D:/work/myrepo.
Next: open-forge install --dry-run
```

`standard` adds, in this order after the findings: `Workspace: <path>`, then

```text
Startup context
  Shipped by this CLI:  19 files, about 8.0k tokens
  This workspace:       19 files, about 8.0k tokens
  May load again later:  4 files, about 1.0k tokens
  All routed files:     22 files, about 9.9k tokens (startup is 81%)
Routes: 8 root categories, 20 Entries sections current
Framework files: 21 current
Extensions: development 0.1.0 (3 files current)
Libraries: team-knowledge, shared/team -> docs (12 links current)
Recovery data: none
```

Lines whose count is zero are omitted (`Recovery data: none` is shown only at
`full`). The difference from the shipped startup context appears only when it
is visible: `Compared with shipped: 2 more files, about 0.4k more tokens`, or
`fewer` when the workspace loads less, such as after Essentials. A token
difference below 50 tokens is omitted. Root categories added or removed appear
as `added: custom` and `removed: patterns` on the Routes line. A route the
workspace settings remove is not expected to have an Entries section, so its
missing entrypoint is not a finding.

`full` adds the numeric counts line, every Framework file with its state,
every Entries section with its state, every Extension file, every Library link with expected and
observed targets, the three largest may-load-again sources, and the recovery
bundle paths with their integrity.

`debug` adds the operational contributor coverage on stderr.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-completed).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Status/__snapshots__/StatusBeforeOutputSnapshotTests/InstalledWorkspace/unreadable-entry-file.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Status/__snapshots__/StatusBeforeOutputSnapshotTests/WorkspaceBoundary/invalid-input.standard.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Status/__snapshots__/StatusBeforeOutputSnapshotTests/WorkspaceBoundary/blocked-workspace.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#status-cancelled).

## Structured Output

### JSON data by level

When included rows or registrations exist, every level adds `data.includedFiles`.
It reports registered listed, unlisted and missing counts, the hand-written loader-row
count, the startup measurement outside the primary content locations and pending included paths.
The [included-files data model](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Models/StatusDataIncludedFiles.cs)
defines its exact fields. Empty or absent `roots` without included rows omit this
member and keep existing text and JSON unchanged.

The independent optional `outsideRoutes` collection follows the Workspace
Layout rules above at every detail. It neither replaces `includedFiles` nor
changes the legacy included-file counters.

| Level    | `data` members                                                                                                                                                                                                                                                                                 |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `installation { state, entryPath, loaderPath }`, `context { startup { shipped, current, difference, mayLoadAgain } each { files, characters, bytes, tokens }, allRouted { same }, startupShare }`, `extensions [ { id, version } ]`, `libraries [ { id, sourceRoot, destinationRoot } ]`       |
| standard | adds `structure { rootCategories { count, added, removed } }`, per-Extension `files { current, changed, missing }`, per-Library `links { current, missing, changed }`                                                                                                                          |
| full     | adds `frameworkFiles [ { path, state } ]`, `entriesSections [ { path, state } ]`, per-Extension `files [ { path, state } ]`, per-Library `links [ { path, state, expectedTarget, observedTarget } ]`, `context.mayLoadAgainSources [...]`, `recovery.candidates [ { path, kind, integrity } ]` |

Scalars are plain numbers or `null`. Every non-current file is also a finding.
For malformed metadata, the [generated navigation warning](#generated-navigation)
uses the existing finding subject and cause. It adds no JSON field or state.

## Semantic Results

### Counts and limitations

Counts (JSON `counts`, text sentence at `standard`): `routedFiles`,
`startupFiles`, `startupTokens`, `mayLoadAgainFiles`, `mayLoadAgainTokens`,
`allTokens`, `startupShare`, `rootCategories`, `entriesSectionsCurrent`,
`entriesSectionsStale`, `entriesSectionsMissing`, `frameworkFilesCurrent`,
`frameworkFilesChanged`, `frameworkFilesMissing`, `extensionsInstalled`,
`librariesRegistered`, `libraryLinksCurrent`, `libraryLinksMissing`,
`libraryLinksChanged`, `recoveryBundles`, `recoveryDrafts`. Unavailable
measurements are `null` with a limitation naming why.

Limitations render at every level as one sentence each, under the findings.

### Next rules

Status shows at most one `Next:` line. A completed check of an uninstalled
workspace suggests `open-forge install --dry-run`. Otherwise, skip findings
whose status is `completed` and use the first applicable group:

1. Framework targets.
2. Extension targets and unavailable Extension sources.
3. Library links and source roots.
4. Generated navigation.
5. Recovery bundles, drafts and catalogue.
6. Other findings.

Within a group, sort by owner or, if absent, by subject in ordinal order.
Use the first finding's action from the [findings catalogue](#findings-catalogue).
If it has none, use `open-forge status --help` for invalid input,
`open-forge status --detail debug` for a failure, `open-forge status` for a
cancellation or `open-forge doctor` otherwise. If there's no applicable finding,
omit the line.

## Errors And Boundaries

### Findings catalogue

Codes gain the `status.` prefix (ledger). Subjects are paths unless stated.

| Code (new)                                   | Severity | Family                  | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                        | Next                                                                                        |
| -------------------------------------------- | -------- | ----------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| status.invalid-input                         | error    | invalid-input           |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.workspace-unavailable                 | error    | workspace-unavailable   |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.workspace-not-directory               | error    | workspace-not-directory |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.workspace-unsafe                      | error    | workspace-unsafe        |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.entry-unavailable                     | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.entry-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | `open-forge doctor`                                                                         |
| status.embedded-framework-unavailable        | warning  | payload-unavailable     |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.context-inventory-incomplete          | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.context-inventory-incomplete`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | `open-forge doctor`                                                                         |
| status.startup-context-unavailable           | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.startup-context-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | `open-forge doctor`                                                                         |
| status.continuity-context-unavailable        | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.continuity-context-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  | `open-forge doctor`                                                                         |
| status.root-categories-unavailable           | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.root-categories-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | `open-forge doctor`                                                                         |
| status.generated-navigation-changed          | warning  | local                   | [`StatusText.MessageRebuildTheEntriesSection`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageRebuildTheEntriesSection), [`StatusText.MessageTheEntriesSectionIsStale`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheEntriesSectionIsStale), [`StatusPhrases.FormatTheEntriesSectionOfIsStale`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheEntriesSectionOfIsStale); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.generated-navigation-changed`).                                                                                                                    | `open-forge index`                                                                          |
| status.generated-navigation-missing          | warning  | local                   | [`SharedPhrases.FormatHasNoEntriesSection`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatHasNoEntriesSection), [`StatusText.MessageRebuildTheEntriesSection`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageRebuildTheEntriesSection), [`StatusText.MessageThereIsNoEntriesSection`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageThereIsNoEntriesSection); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.generated-navigation-missing`).                                                                                                                                    | `open-forge index`                                                                          |
| status.generated-navigation-unavailable      | warning  | local                   | [`StatusText.MessageTheEntriesSectionCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheEntriesSectionCouldNotBeRead), [`StatusPhrases.FormatTheEntriesSectionOfCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheEntriesSectionOfCouldNotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.generated-navigation-unavailable`).                                                                                                                                                                                                                                                            | `open-forge doctor`                                                                         |
| status.generated-navigation-metadata-invalid | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); existing generated-navigation selection with the actual malformed source path and observed cause.                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                             | `open-forge doctor`                                                                         |
| status.generated-navigation-blocked          | error    | generated-region-unsafe |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.framework-ownership-observation       | info     | ownership-observation   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.framework-ownership-observation`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                             |
| status.extension-ownership-observation       | info     | ownership-observation   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-ownership-observation`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                             |
| status.ownership-record-unreadable           | warning  | local                   | [`status.wording.ownership-record-unreadable`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.ownership-record-unreadable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | `Restore .agents/open-forge.lock.json from version control, or resolve its merge conflict.` |
| status.library-ownership-observation         | info     | ownership-observation   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-ownership-observation`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   |                                                                                             |
| status.framework-lifecycle-untrusted         | warning  | lifecycle-unavailable   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.framework-lifecycle-untrusted`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | `open-forge doctor`                                                                         |
| status.framework-lifecycle-incomplete        | warning  | lifecycle-unavailable   |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.framework-lifecycle-blocked           | error    | lifecycle-blocked       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.framework-target-changed              | warning  | local                   | [`SharedText.LabelChangedSinceItWasInstalled`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedText.cs#LabelChangedSinceItWasInstalled), [`StatusText.MessageUpdateTheFrameworkFilesThatNeedAttention`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageUpdateTheFrameworkFilesThatNeedAttention); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.framework-target-changed`).                                                                                                                                                                                                                                                                        | `open-forge update`                                                                         |
| status.framework-target-missing              | warning  | local                   | [`StatusText.LabelMissingItWasInstalledByTheFramework`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#LabelMissingItWasInstalledByTheFramework), [`StatusText.MessageUpdateTheFrameworkFilesThatNeedAttention`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageUpdateTheFrameworkFilesThatNeedAttention); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.framework-target-missing`).                                                                                                                                                                                                                                                      | `open-forge update`                                                                         |
| status.framework-target-unavailable          | warning  | local                   | [`SharedText.LabelCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedText.cs#LabelCouldNotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.framework-target-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | `open-forge doctor`                                                                         |
| status.framework-target-blocked              | error    | local                   | `<path>  could not be checked safely: <it is a link \| its location could not be verified>`                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | `open-forge doctor`                                                                         |
| status.extension-lifecycle-untrusted         | warning  | lifecycle-unavailable   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-lifecycle-untrusted`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   | `open-forge doctor`                                                                         |
| status.extension-lifecycle-incomplete        | warning  | lifecycle-unavailable   |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.extension-lifecycle-blocked           | error    | lifecycle-blocked       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.extension-source-unavailable          | warning  | local                   | `The source of the <id> Extension, <path>, cannot be read, so its files were not compared.` (subject: id)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      | `open-forge extension inspect <id>`                                                         |
| status.extension-target-changed              | warning  | local                   | [`StatusText.MessageUpdateTheExtensionFileThatNeedsAttention`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageUpdateTheExtensionFileThatNeedsAttention), [`StatusPhrases.FormatChangedSinceItWasInstalledBy`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatChangedSinceItWasInstalledBy); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-target-changed`).                                                                                                                                                                                                                                                            | `open-forge extension update <id>`                                                          |
| status.extension-target-missing              | warning  | local                   | [`SharedPhrases.FormatMissingItWasInstalledBy`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatMissingItWasInstalledBy), [`StatusText.MessageUpdateTheExtensionFileThatNeedsAttention`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageUpdateTheExtensionFileThatNeedsAttention); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-target-missing`).                                                                                                                                                                                                                                                                      | `open-forge extension update <id>`                                                          |
| status.extension-target-unavailable          | warning  | local                   | [`SharedText.LabelCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedText.cs#LabelCouldNotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-target-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    | `open-forge doctor`                                                                         |
| status.extension-target-blocked              | error    | local                   | [`StatusPhrases.FormatCouldNotBeCheckedSafely`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatCouldNotBeCheckedSafely); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.extension-target-blocked`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | `open-forge doctor`                                                                         |
| status.recovery-candidate-verified           | warning  | local                   | [`SharedPhrases.FormatARecoveryBundleFromAnEarlierCommandIsKeptAt`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatARecoveryBundleFromAnEarlierCommandIsKeptAt), [`StatusText.MessageARecoveryBundleFromAnEarlierCommandIsKept`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageARecoveryBundleFromAnEarlierCommandIsKept), [`StatusText.MessageReviewAndRemoveTheRecoveryData`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageReviewAndRemoveTheRecoveryData); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-candidate-verified`).                                     | `open-forge cleanup`                                                                        |
| status.recovery-draft-incomplete             | warning  | local                   | [`SharedPhrases.FormatAnUnfinishedRecoveryDraftIsAtACommandDidNotFinish`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatAnUnfinishedRecoveryDraftIsAtACommandDidNotFinish), [`StatusText.MessageAnUnfinishedRecoveryDraftIsPresentACommandDidNotFinish`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageAnUnfinishedRecoveryDraftIsPresentACommandDidNotFinish), [`StatusText.MessageReviewAndRemoveTheRecoveryData`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageReviewAndRemoveTheRecoveryData); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-draft-incomplete`). | `open-forge cleanup --dry-run`                                                              |
| status.recovery-final-malformed              | warning  | local                   | [`StatusText.MessageReviewAndRemoveTheRecoveryData`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageReviewAndRemoveTheRecoveryData), [`StatusText.MessageTheRecoveryBundleIsDamagedAndCannotBeUsed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheRecoveryBundleIsDamagedAndCannotBeUsed), [`StatusPhrases.FormatTheRecoveryBundleAtIsDamagedAndCannotBeUsed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheRecoveryBundleAtIsDamagedAndCannotBeUsed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-final-malformed`).                                        | `open-forge cleanup --dry-run`                                                              |
| status.recovery-final-unsupported            | warning  | local                   | [`StatusText.MessageReviewAndRemoveTheRecoveryData`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageReviewAndRemoveTheRecoveryData), [`StatusText.MessageTheRecoveryBundleWasWrittenByAnUnsupportedVersion`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheRecoveryBundleWasWrittenByAnUnsupportedVersion), [`StatusPhrases.FormatTheRecoveryBundleAtWasWrittenByAnUnsupportedVersion`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheRecoveryBundleAtWasWrittenByAnUnsupportedVersion); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-final-unsupported`).      | `open-forge cleanup --dry-run`                                                              |
| status.recovery-final-unavailable            | warning  | local                   | [`StatusText.MessageTheRecoveryBundleCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheRecoveryBundleCouldNotBeRead), [`StatusPhrases.FormatTheRecoveryBundleAtCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheRecoveryBundleAtCouldNotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-final-unavailable`).                                                                                                                                                                                                                                                                  | `open-forge doctor`                                                                         |
| status.recovery-catalogue-unavailable        | warning  | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.recovery-catalogue-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  | `open-forge doctor`                                                                         |
| status.library-record-malformed              | warning  | local                   | [`SharedPhrases.FormatTheLibrarySectionOfAgentsOpenForgeLockJsonIsInvalid`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatTheLibrarySectionOfAgentsOpenForgeLockJsonIsInvalid); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-record-malformed`).                                                                                                                                                                                                                                                                                                                                                                                                                      | `open-forge doctor`                                                                         |
| status.library-record-unavailable            | warning  | lifecycle-unavailable   | [`StatusText.MessageTheLibrarySectionOfAgentsOpenForgeLockJsonCouldNotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageTheLibrarySectionOfAgentsOpenForgeLockJsonCouldNotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-record-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                              | `open-forge doctor`                                                                         |
| status.library-source-root-invalid           | error    | local                   | `The source folder of the <id> Library, <path>, is not a folder inside the workspace.` (subject: id)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                           | `open-forge library inspect <id>`                                                           |
| status.library-source-root-aliased           | error    | local                   | [`StatusText.MessageInspectTheLibrarySourceAndLinkBoundary`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageInspectTheLibrarySourceAndLinkBoundary), [`StatusPhrases.FormatTheSourceFolderOfTheLibraryResolvesToAnAmbiguousLocation`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheSourceFolderOfTheLibraryResolvesToAnAmbiguousLocation); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-source-root-aliased`).                                                                                                                                                                                                     | `open-forge library inspect <id>`                                                           |
| status.library-source-root-unavailable       | warning  | local                   | [`StatusText.MessageInspectTheLibrarySourceAndLinkBoundary`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageInspectTheLibrarySourceAndLinkBoundary), [`StatusPhrases.FormatTheSourceFolderOfTheLibraryCannotBeRead`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatTheSourceFolderOfTheLibraryCannotBeRead); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-source-root-unavailable`).                                                                                                                                                                                                                                   | `open-forge library inspect <id>`                                                           |
| status.library-projection-missing            | warning  | local                   | [`StatusText.MessageSynchronizeTheMissingLibraryLink`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageSynchronizeTheMissingLibraryLink), [`StatusPhrases.FormatMissingItIsALinkOfTheLibrary`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatMissingItIsALinkOfTheLibrary); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-projection-missing`).                                                                                                                                                                                                                                                                          | `open-forge library sync <id>`                                                              |
| status.library-projection-changed            | warning  | local                   | [`StatusText.MessageInspectTheLibrarySourceAndLinkBoundary`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#MessageInspectTheLibrarySourceAndLinkBoundary), [`StatusPhrases.FormatIsNoLongerTheLinkTheLibraryCreated`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatIsNoLongerTheLinkTheLibraryCreated); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-projection-changed`).                                                                                                                                                                                                                                                  | `open-forge library inspect <id>`                                                           |
| status.library-projection-unavailable        | warning  | local                   | [`SharedText.LabelCouldNotBeChecked`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedText.cs#LabelCouldNotBeChecked); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-projection-unavailable`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | `open-forge doctor`                                                                         |
| status.library-projection-blocked            | error    | local                   | [`StatusPhrases.FormatCouldNotBeCheckedSafely`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusPhrases.cs#FormatCouldNotBeCheckedSafely); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-projection-blocked`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                            | `open-forge doctor`                                                                         |
| status.library-extension-collision           | error    | local                   | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Status/Shared/Wording/StatusWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`status.library-extension-collision`).                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                     | `open-forge doctor`                                                                         |
| status.operation-failed                      | error    | operation-failed        |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |
| status.interrupted                           | error    | cancelled               |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                |                                                                                             |

Rows written as `<path>  <phrase>` are rendered as finding rows with the
phrase as the message; the title is the phrase's first words capitalized
(`Changed since it was installed`).
For metadata warnings, use the actual malformed source path as the subject
and the observed metadata error as the cause.

## Scenarios

### Catalogue situations

`not-installed`, `healthy`, `healthy-with-extension`, `changed-managed-file`,
`missing-managed-file`, `stale-entries`, `recovery-bundle-present`,
`library-link-missing`, `no-ownership-record`, `damaged-ownership-record`,
`unreadable-entry-file`,
`blocked-workspace`, `invalid-input`. Each at `minimal`, `standard`, `full`,
text and JSON.

### Open maintainer questions

The native renderer and the catalogue still disagree on four frozen wording points: the lifecycle-unavailable message, the generated-navigation-blocked message, the cancelled/interrupted message, and the recovery-catalogue-unavailable message. This contract records the current report shape without choosing which spelling is authoritative. **Maintainer decision remains open.**

The renderer limits the JSON list of [continuity sources](#largest-continuity-sources) to three. **Maintainer decision remains open.**

## Non-Goals

Status doesn't assign a score, grade or context budget. It doesn't list every
on-demand source or check every link, fragment, generated region or overwrite.
It doesn't check target-adjacent files for recovery data or report version-control
facts. It never infers Library records or mappings from file names, paths or bytes.

Use Doctor for full diagnosis and recommendations. Status can suggest a
command, but it doesn't list repair or lifecycle plans. It never changes,
repairs, cleans, installs, rolls back or restores files. Exact repair and
cleanup are separate operations that change files.

## Public Verification

- Included paths listed, unlisted and missing, with hand-written loader rows counted
  separately in text and JSON.
- Required included catalogue descendants, duplicate physical files and pending
  conditions in startup measurements.
- Empty and absent settings `roots` retain existing reports and snapshots.

Implementation evidence must cover:

- Exact CWD and `--workspace` selection without discovery.
- Installed, uninstalled, incomplete, and unsafe workspace states.
- Initial startup measurement from the embedded Framework payload.
- Current target-sensitive startup and continuity closure measurement.
- Physical file counting, base and overwrite layers, characters, UTF-8 size, and
  deterministic token estimates.
- Signed current-minus-initial differences, zero differences, unavailable
  operands, non-applicable comparisons, and non-fabricated rendering.
- Total available context and startup percentage, including both-zero,
  unavailable-operand, positive-current/zero-total, and non-applicable cases.
- Continuity as a non-additive startup subset.
- Largest continuity-source combination, ordering, ties, and fewer-than-three
  cases, including every ordered contribution in JSON and omission in minimal
  human output.
- Root-category additions, removals, reordering, and neutral result behavior.
- Absent, trusted, untrusted, incomplete, and blocked lifecycle sections,
  including state retention, absent `0 recorded`, trusted-empty `0`, and
  `none recorded` managed-file summaries.
- Installed Extension IDs, ownership, and recorded paths that remain readable
  when their package source is unavailable.
- Current, changed, missing, and shared managed-file counts.
- Zero and present verified-final and incomplete-draft counts; every exact-name
  candidate's path and integrity condition; malformed, unsupported, and
  unavailable finals excluded from the verified count; and result precedence for
  incomplete drafts, invalid finals, unavailable facts, and unsafe boundaries.
- Empty, arbitrary binary, and large payload-entry validation with exact declared
  lengths and hashes, bounded buffers and memory independent of entry size, and
  no extraction, disclosure, retention, or materialization.
- No live-target hashing, target-state classification, or activity inference
  from bundle contents or the persistent workspace lock file.
- Completed, completed-with-warnings, incomplete, invalid-input, blocked,
  failed, and cancelled outcomes.
- Human and structured output from the same typed result.
- Human result and error stream assignment, one complete JSON result for every
  status, bounded diagnostics on stderr, and minimal one-line `Next:` behavior.
- Repeat invocations producing the same semantic result for unchanged CLI and
  workspace bytes.
- Evidence that status does not parse ordinary links, build the complete content
  graph, inspect unrelated workspace files, or mutate anything.
- Readable ordinary malformed metadata in an otherwise projectable generated
  region remains a warning/Attention2 result with structural `unavailable`, the
  actual source path and cause, and retained known facts; unreadable or
  coverage-incomplete input remains `incomplete`, unsafe or ambiguous input
  remains `blocked`, and native failures remain strict.
- Bounded Workspace Library record, source-root, and registered-link facts,
  including destination-derived source IDs kept separate from Library IDs,
  complete safely observed drift as `completed-with-warnings`, unavailable coverage as
  `incomplete`, unsafe ambiguity or Library/Extension collision as `blocked`,
  and no complete source inventory or adoption.

For direct tests, integration tests and Native AOT checks, see
[Behavioral Conformance](behavior.md#behavioral-conformance).

## Related Current Sources

- [Status Command Contract Set](_status.md)
- [CLI Command Contract Set — Interface Contract](../../command-contract-set.md#interface-contract)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Executable Wording References

CLI help syntax: [`StatusText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusText.cs#HelpSyntax).

## Approved Journey Wording References

- [StatusWording.cs](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs#GeneratedNavigationMetadataInvalid -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs#GeneratedNavigationMetadataInvalidTitle -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs#IncludedFiles -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs#IncludedStartup -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Status/StatusWording.cs#IncludedPending -->

## Recovery Stores

At `full` and `debug`, `data.recovery.stores` lists the [recovery stores](../../shared-operation-contract.md#reading-both-recovery-stores). Existing aggregate recovery fields remain. Text lists candidate paths together and adds warnings for unavailable stores. Empty readable stores do not get separate text rows.
