---
open-forge:
  description: Accepted public interface for complete Library inventory and exact projection comparison
  responsibility: Define Library inspect syntax, lock ownership subject, inventory, comparisons, results, errors, and conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Inspect, Interface, ReadOnly, Workspace, CurrentTruth]
---

# library inspect Interface Contract

`open-forge library inspect` compares one registered Library's eligible source files with its registered paths and destination links.

See the [Library rules](../_library.md#shared-rules).

## Help

The purpose sentence is: Compare one Library's source files with its destination links.

### Usage

```text
open-forge library inspect <library-id> [options]
```

## Purpose

For example, an eligible path absent from the registration is an addition.
For a bounded check of registered paths, see [List](../list/interface.md).

## Syntax And Subject

```text
open-forge library inspect <library-id> [global flags]
```

Supply exactly one [Library ID](../_library.md#library-ids). It must match
a [registration](../_library.md#library-claims) in the selected workspace.
A path, automatic source ID or source root can't replace the ID. Inspect
accepts only [global flags](../../shared/global-flags/interface.md). It has
no `--all`, source selector, inventory filter, link selector or mutation flag.

Inspect checks the recorded [source root](../_library.md#source-root) and
needs a complete [inventory](../_library.md#source-inventory) for comparison.

## Registered And Observed Projection

The registered projection is the exact `paths` array for the selected Library.
The observed projection contains the complete eligible inventory's destination
paths and the no-follow observation of each corresponding consumer entry.

For each destination, Inspect records whether:

| Relation      | Meaning                                                                                                                               |
| ------------- | ------------------------------------------------------------------------------------------------------------------------------------- |
| `current`     | The eligible source exists, the path is registered, and the destination is the expected relative file link.                           |
| `added`       | The complete eligible source inventory contains a path absent from the registered record.                                             |
| `retired`     | The registered record contains a path absent from the complete eligible source inventory.                                             |
| `missing`     | The source path is eligible and registered, but its destination entry is absent.                                                      |
| `changed`     | The source path is eligible and registered, but the destination occupant or link target differs from the expected relative file link. |
| `unavailable` | A required source or destination fact cannot be established completely.                                                               |
| `blocked`     | Source, destination, link, containment, or mapping identity is unsafe or ambiguous.                                                   |

The exact comparison is set equality over canonical source and destination paths
plus the expected link and the observed relative-link identity. An exact match has
no additions, retirements, missing links or changed links.
For target separators and Windows links, see the [comparison rules](behavior.md#registered-and-observed-facts).

## Human Output

`minimal`, attention:

```text
team-knowledge needs a sync: 3 files differ between shared/team and docs.
  Warning  docs/new-a.md      not linked yet; new in the source folder
  Warning  docs/old.md        linked, but its source file is gone
  Warning  docs/review.md     missing
Next: open-forge library sync team-knowledge --dry-run
```

`standard` adds `Workspace:` and every file with its relation (`current`,
`new in the source folder`, `source file gone`, `missing`, `changed`).

`full` adds expected and observed link targets and the inventory count.

## Structured Output

`command` is `library inspect`.

| Level    | `data`                                                                                                                                                              |
| -------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ id, sourceFolder, destinationFolder, current: bool, files: [ { sourcePath, destinationPath, relation } ] }` (only non-current files at minimal; all at standard) |
| standard | all files                                                                                                                                                           |
| full     | + per file `expectedTarget`, `observedTarget`, `inventory { eligible, excluded }`                                                                                   |

For portable and raw values, see [reported targets](../_library.md#reported-targets).

## Semantic Results

| Status                  | When                                                                      | Headline                                                                                         | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------ | ---: | ------ |
| completed               | inventory equals the links                                                | `<id> is current: <N> files from <source> are linked under <destination>.`                       |    0 | stdout |
| completed               | empty source and no links                                                 | `<id> is current. The source folder <source> has no eligible files and no links are registered.` |    0 | stdout |
| completed               | missing or unavailable ownership lock                                     | `No ownership record exists, so <id> cannot be inspected.`                                       |    0 | stdout |
| completed-with-warnings | additions, retirements, missing or changed links                          | `<id> needs a sync: <K> files differ between <source> and <destination>.`                        |    2 | stdout |
| incomplete              | source or comparison incomplete, invalid record or unusable registrations | `<id> could not be inspected completely: <limitation>.`                                          |    3 | stdout |
| invalid-input           | bad or unknown ID or a source root that is a file                         | `Cannot inspect <ref>: <problem>.`                                                               |    4 | stderr |
| blocked                 | unsafe mapping, containment or link                                       | `Cannot inspect <id>: <reason>.`                                                                 |    5 | stderr |
| failed                  | unexpected error                                                          | `Library inspect stopped because of an unexpected error: <reason>.`                              |    1 | stderr |
| cancelled               | Ctrl+C                                                                    | `Library inspect was cancelled.`                                                                 |  130 | stderr |

### Current merged behavior and open questions

For a Library whose destination is the workspace root, the merged minimal
headline is team-knowledge is current: 1 file from shared/team is linked under ..
The catalogue examples use a named destination folder such as docs and do not
specify root-destination wording. Maintainer decision remains open.

The shared native renderer emits a title line and a message line for findings;
the catalogue examples show short-form finding lines. The shared renderer is the
current behavior and this contract does not choose alternate wording.

An unreadable source currently produces two inventory-incomplete findings. The
catalogue does not decide whether those observations should be collapsed.
Maintainer decision remains open.

## Errors And Boundaries

The finding catalogue is:

| Code                                    | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                                | Next                                     |
| --------------------------------------- | -------- | --------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------- |
| library-inspect.invalid-id              | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.invalid-id`).              | `open-forge library list`                |
| library-inspect.unknown-id              | error    | unknown-id            |                                                                                                                                                                                                                                                                                                                                                                        | `open-forge library list`                |
| library-inspect.record-invalid          | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.record-invalid`).          | `open-forge doctor`                      |
| library-inspect.record-unavailable      | warning  | lifecycle-unavailable |                                                                                                                                                                                                                                                                                                                                                                        |                                          |
| library-inspect.record-blocked          | error    | lifecycle-blocked     |                                                                                                                                                                                                                                                                                                                                                                        |                                          |
| library-inspect.ownership-observation   | info     | ownership-observation |                                                                                                                                                                                                                                                                                                                                                                        |                                          |
| library-inspect.source-root-invalid     | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.source-root-invalid`).     | none                                     |
| library-inspect.source-root-unavailable | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.source-root-unavailable`). | none                                     |
| library-inspect.source-root-blocked     | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.source-root-blocked`).     | none                                     |
| library-inspect.inventory-incomplete    | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.inventory-incomplete`).    | none                                     |
| library-inspect.path-added              | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.path-added`).              | `open-forge library sync <id> --dry-run` |
| library-inspect.path-retired            | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.path-retired`).            | `open-forge library sync <id> --dry-run` |
| library-inspect.link-missing            | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.link-missing`).            | `open-forge library sync <id> --dry-run` |
| library-inspect.link-changed            | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.link-changed`).            | fix by hand                              |
| library-inspect.link-blocked            | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Inspect/Shared/Wording/LibraryInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-inspect.link-blocked`).            | `open-forge doctor`                      |
| library-inspect.operation-failed        | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                                        |                                          |
| library-inspect.interrupted             | error    | interrupted           |                                                                                                                                                                                                                                                                                                                                                                        |                                          |

### Counts

`sourceFiles`, `linksCurrent`, `filesAdded`, `filesRetired`, `linksMissing`, `linksChanged`.

## Scenarios

`current`, `added-source-files`, `retired-source-files`, `missing-links`,
`changed-links`, `empty-source`, `source-unreadable` (incomplete),
`unknown-id` (invalid), `no-ownership-record` (info), `invalid-id`, `blocked-mapping`.

## Representative Transcripts

### completed

```text
team-knowledge is current: 1 file from shared/team is linked under ..
Workspace: <workspace>
```

### completed-with-warnings

```text
team-knowledge needs a sync: 1 file differs between shared/team and ..
Workspace: <workspace>
  Warning  .agents/directives/review.md  Registered link is missing
         .agents/directives/review.md  missing
Next: open-forge library sync team-knowledge --dry-run
```

### incomplete

```text
team-knowledge could not be inspected completely: Some files under shared/team could not be listed, so the comparison could not finish.
Workspace: <workspace>
  Warning  .agents/directives/review.md  Source inventory is incomplete
         Some files under shared/team could not be listed, so the comparison could not finish.
  Warning  shared/team  Source inventory is incomplete
         Some files under shared/team could not be listed, so the comparison could not finish.
```

### invalid-input

```text
Cannot inspect unknown: No Library has the ID unknown.
Next: open-forge library list
```

### blocked

```text
Cannot inspect team-knowledge: .agents/linked/review.md  could not be checked safely: The Library destination parent is not a real ordinary directory.
Workspace: <workspace>
  Error  .agents/linked/review.md  Registered link is blocked
         .agents/linked/review.md  could not be checked safely: The Library destination parent is not a real ordinary directory.
```

### failed

```text
Library inspect stopped because of an unexpected error: <reason>.
```

### cancelled

```text
Library inspect was cancelled.
```

## Related Current Sources

- [library inspect Behavior Contract](behavior.md)
- [Library group entrypoint](../_library.md)
- [Library list Interface Contract](../list/interface.md)
- [Workspace Libraries Technical Design](../../../technical-designs/workspace-libraries.md)
- [Global CLI Flags Interface Contract](../../shared/global-flags/interface.md)
- [CLI Source References Interface Contract](../../shared/source-references/interface.md)
- [Shared Result Coordinates Interface Contract](../../shared/result-coordinates/interface.md)
- [CLI Architecture](../../../architecture.md)

## Executable Wording References

CLI help syntax: [`library.inspect.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Inspect/LibraryInspectText.cs).

<!-- @OpenForgeTextRef library.inspect.help.syntax -->
