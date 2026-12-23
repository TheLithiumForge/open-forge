---
open-forge:
  description: Accepted public interface for bounded read-only Library list observations
  responsibility: Define Library list syntax, lock ownership input, source-root and link states, results, and conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, List, Interface, ReadOnly, Workspace, CurrentTruth]
---

# library list Interface Contract

`open-forge library list` reports registered Libraries, their source folders and the state of each registered destination link.

See the [Library rules](../_library.md#shared-rules).

## Help

The purpose sentence is: List registered Libraries and their link status.

### Usage

```text
open-forge library list [options]
```

## Purpose

List checks registered links without reading their targets. It can report drift,
but it can't discover source additions or retirements. For a full comparison,
use [Inspect](../inspect/interface.md).

## Syntax

```text
open-forge library list [global flags]
```

List accepts only [global flags](../../shared/global-flags/interface.md).
It takes no Library ID, source ID, path or write policy. It reads the
[Library claims](../_library.md#library-claims) and checks each recorded
[source root](../_library.md#source-root) without scanning its files.

## Registered-Link Observation

For every path in a Library's `paths` array, the command observes only the
destination directory entry derived from that source suffix and the recorded destination root. It does not follow the
destination to read source bytes or to discover unregistered files.

The observation is one of:

| State         | Meaning                                                                                                                                                     |
| ------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `current`     | The destination is a relative file link and its stored target matches the expected relative link under the [separator rules](../_library.md#windows-links). |
| `missing`     | No destination entry is present.                                                                                                                            |
| `changed`     | A destination entry is safely observable but is not the expected relative file link.                                                                        |
| `unavailable` | The destination fact cannot be read completely.                                                                                                             |
| `blocked`     | Link type, identity, containment, or alias meaning is unsafe or ambiguous.                                                                                  |
| `not-started` | An earlier boundary prevented observation.                                                                                                                  |

`sourceId` in a path observation is the normal destination-derived automatic
source ID when the destination is an eligible primary-content file. It is retained
separately from `library.id`; the Library ID is never substituted for it.

## Human Output

`minimal`, current:

```text
team-knowledge    shared/team -> docs   12 links current
```

`minimal`, attention:

```text
1 Library registered. 1 link needs attention.
  team-knowledge    shared/team -> docs   11 links current, 1 missing
    Warning  docs/review.md   missing
Next: open-forge library sync team-knowledge
```

`standard` adds `Workspace:` and every registered link with its state.

`full` adds expected and observed link targets per link and the record
coverage sentence.

## Structured Output

`command` is `library list`.

| Level    | `data`                                                                                                         |
| -------- | -------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ libraries: [ { id, sourceFolder, destinationFolder, links { current, missing, changed, unavailable } } ] }` |
| standard | + per Library `links: [ { path, state } ]`                                                                     |
| full     | + per link `expectedTarget`, `observedTarget`, `sourceId`; `recordCoverage`                                    |

For portable and raw values, see [reported targets](../_library.md#reported-targets).

## Semantic Results

| Status                  | When                                                                       | Text                                                                                    | Exit | Stream |
| ----------------------- | -------------------------------------------------------------------------- | --------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | none registered                                                            | `No Libraries are registered.` + `Next: open-forge library attach <id> <source-folder>` |    0 | stdout |
| completed               | all links current                                                          | rows                                                                                    |    0 | stdout |
| completed               | no ownership record                                                        | `No ownership record exists, so Libraries cannot be listed from it.` (Info; exit 0)     |    0 | stdout |
| completed-with-warnings | a registered link is missing or changed, or a source folder cannot be read | `<N> Libraries registered. <K> links need attention.` then rows                         |    2 | stdout |
| incomplete              | invalid or unreadable record, unavailable layout or unreadable link fact   | rows plus warning rows                                                                  |    3 | stdout |
| invalid-input           | bad flag or a source root that is a file                                   | `Cannot list Libraries: <problem>.`                                                     |    4 | stderr |
| blocked                 | unsafe identity, containment or link                                       | `Cannot list Libraries: <reason>.`                                                      |    5 | stderr |
| failed                  | unexpected error                                                           | `Library list stopped because of an unexpected error: <reason>.`                        |    1 | stderr |
| cancelled               | Ctrl+C                                                                     | `Library list was cancelled.`                                                           |  130 | stderr |

## Errors And Boundaries

The finding catalogue is:

| Code                                 | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                       | Next                              |
| ------------------------------------ | -------- | --------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------- |
| library-list.invalid-record          | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.invalid-record`).          | `open-forge doctor`               |
| library-list.record-unavailable      | warning  | lifecycle-unavailable | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.record-unavailable`).      | `open-forge doctor`               |
| library-list.record-blocked          | error    | lifecycle-blocked     |                                                                                                                                                                                                                                                                                                                                                               |                                   |
| library-list.ownership-observation   | info     | ownership-observation |                                                                                                                                                                                                                                                                                                                                                               |                                   |
| library-list.source-root-invalid     | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.source-root-invalid`).     | `open-forge library inspect <id>` |
| library-list.source-root-unavailable | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.source-root-unavailable`). | `open-forge library inspect <id>` |
| library-list.source-root-blocked     | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.source-root-blocked`).     | none                              |
| library-list.link-missing            | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.link-missing`).            | `open-forge library sync <id>`    |
| library-list.link-changed            | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.link-changed`).            | `open-forge library inspect <id>` |
| library-list.link-unavailable        | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.link-unavailable`).        | `open-forge doctor`               |
| library-list.link-blocked            | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/List/Shared/Wording/LibraryListWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-list.link-blocked`).            | `open-forge doctor`               |
| library-list.operation-failed        | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                               |                                   |
| library-list.interrupted             | error    | interrupted           |                                                                                                                                                                                                                                                                                                                                                               |                                   |

### Counts

`libraries`, `linksCurrent`, `linksMissing`, `linksChanged`, `linksUnavailable`.

## Scenarios

`none-registered`, `one-current`, `link-missing`, `link-changed`,
`no-ownership-record` (info), `source-folder-missing` (warnings),
`record-invalid` (incomplete), `record-unreadable` (incomplete), `link-blocked`
(blocked), `invalid-input`.

## Representative Transcripts

### completed

```text
Workspace: <workspace>
  team-knowledge  shared/team -> .  1 link current
```

### completed-with-warnings

```text
1 Library registered. 1 link needs attention.
Workspace: <workspace>
  Warning  .agents/directives/review.md  Registered link is missing
         .agents/directives/review.md  missing
  team-knowledge  shared/team -> .  0 links current, 1 missing
Next: open-forge library sync team-knowledge
```

### incomplete

```text
Library registration could not be checked completely.
Workspace: <workspace>
  Warning  .agents/open-forge.lock.json  Library record is unavailable
         The Library section of .agents/open-forge.lock.json could not be read.
  libraries: .agents/open-forge.lock.json could not be read.
  links current: .agents/open-forge.lock.json could not be read.
  links missing: .agents/open-forge.lock.json could not be read.
  links changed: .agents/open-forge.lock.json could not be read.
  links unavailable: .agents/open-forge.lock.json could not be read.
Next: open-forge doctor
```

### invalid-input

The catalogue example uses an invalid record. The current command reports
that case as `incomplete`.

```text
Cannot list Libraries: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
Workspace: <workspace>
  Error  .agents/open-forge.lock.json  Library record is invalid
         The Library section of .agents/open-forge.lock.json is invalid: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
  libraries: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
  links current: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
  links missing: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
  links changed: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
  links unavailable: 'm' is an invalid start of a value. LineNumber: 0 | BytePositionInLine: 0.
Next: open-forge doctor
```

### blocked

```text
Cannot list Libraries: The Library destination parent is not a real ordinary directory.
Workspace: <workspace>
  Error  .agents/linked/review.md  Registered link is blocked
         .agents/linked/review.md  could not be checked safely: The Library destination parent is not a real ordinary directory.
  team-knowledge  shared/team -> .  0 links current, 1 unavailable
Next: open-forge doctor
```

### failed

```text
Library list stopped because of an unexpected error: <reason>.
```

### cancelled

```text
Library list was cancelled.
```

## Related Current Sources

- [library list Behavior Contract](behavior.md)
- [Library group entrypoint](../_library.md)
- [Workspace Libraries Technical Design](../../../technical-designs/workspace-libraries.md)
- [Global CLI Flags Interface Contract](../../shared/global-flags/interface.md)
- [CLI Source References Interface Contract](../../shared/source-references/interface.md)
- [Shared Result Coordinates Interface Contract](../../shared/result-coordinates/interface.md)
- [CLI Architecture](../../../architecture.md)

## Executable Wording References

CLI help syntax: [`library.list.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/List/LibraryListText.cs).

<!-- @OpenForgeTextRef library.list.help.syntax -->
