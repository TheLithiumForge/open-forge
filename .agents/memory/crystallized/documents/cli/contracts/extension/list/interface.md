---
open-forge:
  description: Accepted read-only Interface for listing installed and available Extension packages from one exact source universe
  responsibility: Define extension list syntax, Installed and Available sections, trust states, source handling, results, and errors
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, List, Interface, ReadOnly, Source, Lifecycle, CurrentTruth]
---

# extension list Interface Contract

The `extension list` Interface contract defines how the CLI lists installed and available packages.

See the [Extension rules](../_extension.md#shared-rules).

It keeps a separate row in each section when an ID appears in both.
For ownership checks and row order, see [Behavior](behavior.md).

## Help

The purpose sentence is: List installed Extensions and Extensions available from a bundled or local source.

### Usage

```text
open-forge extension list [options]
```

## Purpose And Boundary

`list` answers which Extension packages are installed and which are available.
It keeps those facts in separate sections. Availability never implies
installation, a matching ID never proves ownership, and an installed fact does
not disappear because its package source is unavailable.

The current `list` operation is stateless, read-only, and deterministic. It does not
inspect package contents beyond the selected source facts needed for the list,
does not form a mutation plan, and does not replace `status` or `doctor`.

## Syntax

```text
open-forge extension list [--installed] [--available] [--source <package-or-catalogue-path>] [global flags]
```

`list` has no operands, `--all`, `--automatic`, `--dry-run`, `--force`,
`--prune`, wizard or mutation flag. Use [Global CLI Flags](../../shared/global-flags/interface.md)
for shared options, including accepted no-ops.

## Source And Workspace

Use the [package source rules](../_extension.md#package-sources).
Installed rows come from workspace receipts even if the selected source
can't be read. A missing document or section is not, by itself, proof of an
empty installed set; complete inspection is required before reporting safe
absence.

## Section Filters

| Input         | Meaning                                   | Omission and composition                                                                                                                                                                                                                                               |
| ------------- | ----------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--installed` | Render only the Installed section         | Omitted means include Installed unless `--available` is the only filter. Repeating is invalid under singleton value-free selection rules unless the command's Boolean repetition rule accepts idempotence; the command accepts repeated Boolean presence idempotently. |
| `--available` | Render only the Available section         | Omitted means include Available unless `--installed` is the only filter. It composes with `--installed` back to both sections.                                                                                                                                         |
| `--source`    | Select one exact available-package source | Omitted selects the embedded catalogue. It is a singleton and repetition is invalid.                                                                                                                                                                                   |

With both flags or neither, show Installed followed by Available.
Repeating a Boolean flag has no additional effect. There is no last-wins rule.

## Ownership Observation

The existing `coverage.lifecycleTrust` field reports the lock observation:

- `trusted`: a complete, unambiguous Extension ownership observation;
- `incomplete`: missing, malformed, unreadable or ambiguous ownership; and
- `absent`: a complete observation contains no recorded Extension packages.

Only established receipts produce Installed rows. An unavailable lock retains
incomplete installed coverage and empty rows, with the informational
`extension-list.ownership-observation` finding (`severity: info`). Its subject
is `.agents/open-forge.lock.json`; its cause explains the unavailable claims.
The finding does not raise aggregate status or select a recovery action. Empty
rows do not establish that manually copied packages are absent. Counts count
emitted rows; coverage remains independent.

The lock is the only state input. Old state files are unrelated user content,
and List neither reads nor changes them. No persisted hashes, workspace binding,
or payload-derived adoption participate in the observation. An unavailable
package source never erases an installed row and keeps its existing finding.

## Human Output

### Statuses and headlines

| Status                  | When                                                                          | Text                                                                                                                                       | Exit | Stream |
| ----------------------- | ----------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ | ---: | ------ |
| completed               | sections listed                                                               | the two blocks below                                                                                                                       |    0 | stdout |
| completed               | no ownership record                                                           | blocks; the Installed block reads `Installed  (no ownership record, so installed packages cannot be listed)` and an Info finding at `full` |    0 | stdout |
| completed-with-warnings | an installed package's source is missing, or its files changed or are missing | rows with a note, warning rows                                                                                                             |    2 | stdout |
| incomplete              | the source or a manifest could not be read                                    | the safe rows plus warning rows                                                                                                            |    3 | stdout |
| invalid-input           | bad flag, invalid `--source` package                                          | `Cannot list Extensions: <problem>.`                                                                                                       |    4 | stderr |
| blocked                 | source overlaps the workspace, unsafe path                                    | `Cannot list Extensions: <reason>.`                                                                                                        |    5 | stderr |
| failed                  | unexpected error                                                              | `Extension list stopped because of an unexpected error: <reason>.`                                                                         |    1 | stderr |
| cancelled               | Ctrl+C                                                                        | `Extension list was cancelled.`                                                                                                            |  130 | stderr |

### Selected manifest failures

When the selected package or catalogue cannot be read because one manifest
fails, keep the selected source identity and name the exact failed manifest in
the error. When Available is selected, the headline is
`Available Extensions could not be listed from <path>.` Installed-only selection
keeps its existing headline; the precise finding and recovery instruction remain.
The finding and available-packages explanation use these known facts:

| Reason            | Message                                                           | Next instruction                                             |
| ----------------- | ----------------------------------------------------------------- | ------------------------------------------------------------ |
| Invalid manifest  | `<path> is not a valid Extension manifest.`                       | Check the manifest's required fields and values, then retry. |
| Invalid UTF-8     | `<path> is not valid UTF-8.`                                      | Save the manifest as UTF-8, then retry.                      |
| Access denied     | `<path> could not be read: permission was denied.`                | Check read access to the named file, then retry.             |
| File in use       | `<path> could not be read because it is in use.`                  | Close the program holding the file, then retry.              |
| Other I/O failure | `<path> could not be read because a filesystem operation failed.` | Check that the file is accessible, then retry.               |

These instructions are sentence actions, not executable commands. Invalid
manifest includes required-field/value failures, not only invalid JSON syntax.
Do not infer a sharing failure from arbitrary I/O errors. Keep raw diagnostic
causes at their existing full/debug surfaces. Existing codes, statuses, selected
source fields, streams, JSON schema and read-only behavior remain unchanged.
Failures without these manifest facts retain their existing messages.

### Text by level

`minimal`:

Illustrative single row, not the complete catalogue:

```text
planning 0.4.0  Record ideas, investigate questions, preserve decisions, and organize tasks, plans, backlogs, and checkpoints
```

The complete bundled inventory is in the [first-party Extension catalogue](../../../../../../../../src/extensions/README.md).

When a completed Extension List result selects only the generic available-package
installation hint, `minimal` text omits that `Next:` line. JSON and text at
`standard`, `full`, and `debug` retain it. Corrective, warning, and incomplete-
result actions retain their existing selection and visibility.

`Installed  none` is shown when nothing is installed. The `Available` heading names
the source: `(bundled with this CLI)` or `(from <path>)`. An installed
package already in the available list is shown once in each block; the
Available row adds `installed` when versions match or `installed: 0.1.0`
when they differ. A package with `(N packages)` bundles that many.

`standard` adds `Workspace:`, the source path, and per Available row its
dependencies (`needs: planning, project-documents`).

`full` adds per Installed row the file count and the recorded source, and
the lock coverage sentence.

### Transcript — completed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-completed).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-incomplete).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-invalid-input). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/List/__snapshots__/ExtensionListBeforeOutputSnapshotTests/InvalidBoundary/invalid-input.minimal.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-blocked). [Matching reviewed capture](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/List/__snapshots__/ExtensionListBeforeOutputSnapshotTests/InvalidBoundary/source-blocked.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#extension-list-cancelled).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                         |
| -------- | ------------------------------------------------------------------------------------------------------------------------------ |
| minimal  | `{ source { kind, path }, installed: [ { id, version, note } ], available: [ { id, version, name, description, packages } ] }` |
| standard | + per available `dependencies: [...]`                                                                                          |
| full     | + per installed `files`, `recordedSource`, `coverage`                                                                          |

## Semantic Results

### Counts and limitations

`installed`, `available`.

## Errors And Boundaries

### Findings catalogue

| Code                                 | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                       | Next                                                                                      |
| ------------------------------------ | -------- | --------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- |
| extension-list.invalid-input         | error    | invalid-input         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                                           |
| extension-list.workspace-unavailable | error    | workspace-unavailable |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                                           |
| extension-list.source-invalid        | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/List/Shared/Wording/ExtensionListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-list.source-invalid`).                                                                                                                                                                                    | the matching manifest instruction above when manifest facts are available; otherwise none |
| extension-list.source-blocked        | error    | local                 | `<path> cannot be used as a source: <it is inside the workspace \| it resolves to an unsafe location>.`                                                                                                                                                                                                                                                                                                                                                                                                                                       | none                                                                                      |
| extension-list.source-unavailable    | warning  | local                 | [`ExtensionListText.LabelSourceUnavailable`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/List/ExtensionListText.cs#LabelSourceUnavailable); [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Extension/List/Shared/Wording/ExtensionListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`extension-list.source-unavailable`). | the matching manifest instruction above when manifest facts are available; otherwise none |
| extension-list.ownership-observation | info     | ownership-observation |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                                           |
| extension-list.operation-failed      | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                                           |
| extension-list.interrupted           | error    | cancelled             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               |                                                                                           |

Row notes for installed packages come from the lock and target checks:
`source missing` (the recorded source cannot be read), `files changed`,
`files missing`. Each also produces a warning finding with the package as
subject: `The <id> Extension's source <path> cannot be read.`, `<N> files
installed by <id> have changed since installation.`, `<N> files installed by
<id> are missing.` with `Next: open-forge extension inspect <id>`.

## Scenarios

### Catalogue situations

`none-installed`, `one-installed`, `installed-only`, `available-only`,
`explicit-source`, `no-ownership-record` (info), `source-unreadable`
(incomplete), `installed-source-missing` (warnings), `source-invalid`,
`source-blocked`, `invalid-input`.

### Open maintainer questions

The native command emits `extension-list.installed-source-missing` for an installed package whose recorded source is missing, but the catalogue has no row for that code. The contract records the current warning and does not decide whether to add the row or change the code. **Maintainer decision remains open.**

## Non-Goals And Public Conformance

`list` does not select package IDs for a lifecycle operation, infer ownership
from path or fingerprint, resolve dependencies for installation, mutate a
source or workspace, repair lifecycle evidence, run `status` or `doctor`, or
execute an index operation.

Conformance must cover exact workspace and source selection, embedded versus
explicit source, package/catalogue distinction, source disjointness, both
section filters and their composition, trusted/incomplete/absent states, source-unavailable installed facts, deterministic ordering, all
seven statuses, human/JSON parity and streams, no prompts, and no persistent
effect.

## Executable Wording References

CLI help syntax: [`ExtensionListText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Extension/List/ExtensionListText.cs#HelpSyntax).
