---
open-forge:
  description: Define the exact public syntax, source-independent link checks, verified effects, record, and results for `library detach`
  responsibility: Define what detach accepts, removes, preserves, rejects, and reports for one complete registered Workspace Library
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Detach, Interface, Mutation, Recovery, Safety, CurrentTruth]
---

# library detach Interface Contract

`open-forge library detach` records removal of one Library and removes its exact registered links without touching the source.

See the [Library rules](../_library.md#shared-rules).

## Help

The purpose sentence is: Remove a Library's registration and destination links while keeping its source files.

### Usage

```text
open-forge library detach <library-id> [options]
```

## Purpose

Detach is one whole-library request with no selector-based partial form. It is
source-independent in the first release and does not require the recorded source
root, source file or link target to exist. It can remove an exact dangling
link, and [Library recovery](../_library.md#library-recovery) can recreate it.

Removal also records the Library ID in `removedLibraries` in
`.agents/open-forge.json`. Verify this settings change before link deletion and
publish registration removal last. A valid unregistered ID can be excluded;
an absent, already excluded ID is a no-op. Restore by explicitly clearing the ID
and any covering destination exclusions, then attaching the library again.

## Syntax

```text
open-forge library detach <library-id> [--allow-path <path>...] [--dry-run] [--automatic] [global flags]
```

Use the [Library ID](../_library.md#library-ids) even when the source or registration is missing.

## Operand And Repetition

| Operand or flag       | Role                                   | Accepted value                                                          | Omission and repetition                                                                                                                   |
| --------------------- | -------------------------------------- | ----------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| `<library-id>`        | Select one library management identity | One value matching the [Library ID grammar](../_library.md#library-ids) | Required and singleton. An unregistered ID records the exclusion; an absent, already excluded ID is a no-op.                              |
| `--allow-path <path>` | Save a shared grant                    | Workspace-relative file or directory                                    | Repeat for each grant. See [Consumer Permission](#consumer-permission).                                                                   |
| `--dry-run`           | Write policy                           | Boolean flag with no value                                              | Application is selected when omitted. Repetition is accepted and idempotent.                                                              |
| `--automatic`         | Confirmation policy                    | Boolean flag with no value                                              | Suppress prompts and bypass final confirmation. Without this flag, final confirmation is required. Repetition is accepted and idempotent. |
| Shared global flags   | Workspace and presentation             | Defined by the shared global contract                                   | Shared defaults and repetition rules apply.                                                                                               |

The library ID supplies record selection only. It does not select a source
reference, route, or destination outside the selected workspace.

## Source independence

Detach checks the [recorded paths](../_library.md#library-claims) and derives
the [destination and target](../_library.md#destination-mapping) without
opening the source. A missing parent blocks the request. Detach creates no
parents or links and leaves directories and local siblings untouched. It does not
sweep an unregistered link or any unlisted consumer path.
Current destination permission is required even for a dangling link.
Recovery bytes can't supply it.

## Exact Registered Occupants

For each recorded mapping, detach distinguishes these current destination
facts:

| Destination fact                                                                                                                                      | Detach treatment                                                                                                                   |
| ----------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| Registered relative file symlink matching the derived target under the [separator rules](../_library.md#windows-links)                                | Plan one deletion using the exact observed raw target. Never follow it, even if dangling.                                          |
| Positively missing leaf with safe no-follow parents                                                                                                   | `Attention2`; preserve the path and bytes, remove other exact links, and release the selected registration after remaining checks. |
| Changed ordinary file with safe no-follow parents                                                                                                     | `Attention2`; preserve the ordinary bytes, remove other exact links, and release the selected registration after remaining checks. |
| Directory, different link, junction, special entry, changed raw target, unsafe parent, alias, unknown state, or separately owned/conflicting occupant | Block the request and preserve every occupant and the record.                                                                      |

## Record changes

If removing a link changes [generated navigation](../_library.md#generated-navigation),
a missing, ambiguous, changed or unsafe required region blocks the request.
Remove only the selected registration. Removing the last one leaves an empty
Libraries section in the shared lock.

## Owned Ignore Cleanup

When the selected Library has the optional ignore intent established by
[Attach](../attach/interface.md#library-git-ignore-choice), Detach releases its
entries from the separate Library-owned section. Preserve authored rules, the
Install section and entries for surviving Libraries. If the ignore file is
already absent, removal can release the claim without recreating it.

A required ordinary `.gitignore` Replace uses the complete Library permission
stage, including its exact file grant or `--allow-path .gitignore`. Whole-Library
root Remove delegates to this same contract. Unsafe or ambiguous required ignore
facts produce `blocked`; unavailable required facts produce `incomplete`, without
effects. Guard and recover exact prior bytes;
apply and verify cleanup before final ownership publication. Dry-run reports
the actual change without writing. No source inventory or Git operation is added.

## Consumer Permission

Detach checks every registered destination in the plan, including missing
leaves and changed ordinary files that it keeps. It never revokes saved grants.
Choosing once saves no grant. Detach still records the removal exclusion.
See [Destination permission](../_library.md#destination-permission) for
grants, prompts, receipts and findings.

Permission retries keep the ID, explicit workspace, existing grants, automatic
and dry-run choices and presentation options. They add every missing exact
file grant and use the shared shell quoting helper in text and JSON.

## Human Output

Library detach lists every link in the plan before final confirmation. `--automatic`
suppresses prompts and bypasses final confirmation. Without it the prompt is
`Apply these changes, including removing <N> links? [y/N]`. Permission prompts for links outside the primary content locations
remain separate. In a noninteractive invocation, when final confirmation is
required and `--automatic` is absent, the result is `Invalid4` with
`library-detach.confirmation-required`; no link or record effect is applied.

`minimal`:

```text
Detached team-knowledge: removed 12 links under docs. Source files in shared/team were kept.
  Updated the Entries section of docs/_docs.md
```

At minimal detail, a positively absent registered destination produces a
visible warning on stdout alongside the detach headline. Only exact links
actually removed contribute to the removal count; the absent destination has
no delete effect. Selected registration release is reported from its verified
publication.

`standard` adds `Workspace:`, every removed link as a row, and the lock row
(`.agents/open-forge.lock.json  registration removed`).

`full` adds expected states, verification and recovery facts.

## Structured Output

`command` is `library detach`.

| Level    | `data`                                                                                                       |
| -------- | ------------------------------------------------------------------------------------------------------------ |
| minimal  | `{ mode, id, sourceFolder, destinationFolder, registrationRemoved: bool, permissions { ... } }` plus effects |
| standard | per effect `target`                                                                                          |
| full     | + `expectedStates`, `verification`, `recovery` details                                                       |

For portable and raw values, see [reported targets](../_library.md#reported-targets).

A required ordinary `.gitignore` cleanup appears in `data.effects` and in the
shared envelope's file effects. Full detail includes its expected state and
verification facts. Planned effects do not prove application; verified cleanup
precedes ownership publication.

For counts and partial progress, see [Ignore results](../_library.md#ignore-results).

`library-detach.git-ignore-blocked` reports unsafe or ambiguous required ignore
state as `blocked`. `library-detach.git-ignore-unavailable` reports unavailable
required facts as `incomplete`. Both follow the existing detail and filter rules.

## Semantic Results

| Status                            | When                                                                                                                         | Headline                                                                                                                                                                              | Exit | Stream |
| --------------------------------- | ---------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed                         | detached                                                                                                                     | `Detached <id>: removed <N> links under <destination>. Source files in <source> were kept.`                                                                                           |    0 | stdout |
| completed                         | zero links, removal already recorded and ownership readable                                                                  | `Detached <id>. It had no links.`                                                                                                                                                     |    0 | stdout |
| completed                         | zero links and new removal intent                                                                                            | `Recorded removal intent for Library <id>.`                                                                                                                                           |    0 | stdout |
| completed (dry run)               | planned without a retained missing/changed-ordinary warning                                                                  | `Would detach <id>: remove <N> links under <destination>.`                                                                                                                            |    0 | stdout |
| completed (dry run)               | zero links and new removal intent                                                                                            | `Would record removal intent for Library <id>.`                                                                                                                                       |    0 | stdout |
| completed                         | no ownership record and ID already excluded                                                                                  | `No ownership record exists, so <id> cannot be detached. Nothing was changed.`                                                                                                        |    0 | stdout |
| completed-with-warnings           | positively missing or changed ordinary destination retained; or recovery bundle retained                                     | `Detached <id>: removed <N> links under <destination>.` + warning rows; retained bytes are named                                                                                      |    2 | stdout |
| completed-with-warnings (dry run) | positively missing or changed ordinary destination observed                                                                  | `Would detach <id>: remove <N> links under <destination>.` + warning rows; no writes                                                                                                  |    2 | stdout |
| incomplete                        | unusable Library registrations in a readable lock, or Entries or recovery unreadable                                         | `<id> could not be detached: <limitation>. Nothing was changed.`                                                                                                                      |    3 | stdout |
| invalid-input                     | malformed ID, extra operand, required final confirmation unavailable without `--automatic`                                   | `Cannot detach <ref>: <problem>.`                                                                                                                                                     |    4 | stderr |
| blocked                           | alternate/different link, directory, alias, unsafe or unknown state, separately owned/conflicting occupant, permission, lock | `Cannot detach <id>: <reason>. Nothing was changed.`                                                                                                                                  |    5 | stderr |
| failed                            | after effects                                                                                                                | Existing family wording; with retained or unknown ignore progress: `Library detach stopped after <n> of <m> changes were verified.`                                                   |    1 | stderr |
| cancelled                         | prompt cancellation or Ctrl+C                                                                                                | Before effects: `Library detach was cancelled. Nothing was changed.` With retained or unknown ignore progress: `Library detach was cancelled after <n> of <m> changes were verified.` |  130 | stderr |

### Current merged behavior and open questions

For a lock held by another process, see [Lock contention](../_library.md#lock-contention).

The catalogue assigns record-invalid to incomplete with exit 3. The operation
returns blocked with exit 5 for a lock it can't read or decode, and incomplete
with exit 3 for unusable registrations in a readable lock. See
[Library claims](../_library.md#library-claims). Maintainer decision remains open.

The accepted mapping boundary treats a changed ordinary destination as
`Attention2` with preserved bytes and safe remaining effects, while a
directory, alternate link, alias, unsafe state, or conflicting occupant stays
`blocked`. The result should retain the occupant kind; any implementation
qualification remains deferred.

The accepted noninteractive confirmation boundary is `Invalid4` with
`library-detach.confirmation-required` and no effects unless `--automatic` is
present. Any implementation qualification remains deferred.

The interrupted-after-effects native cause differs from the catalogue's
cancellation case. Maintainer decision remains open.

## Errors And Boundaries

The finding catalogue is:

| Code                                           | Severity | Family                     | Message                                                                                                                                                                                                                                                                                                                                                                 | Next                                    |
| ---------------------------------------------- | -------- | -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------- |
| library-detach.git-ignore-blocked              | error    | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unsafe required ignore state).                                                                                                                                                                                               |                                         |
| library-detach.git-ignore-unavailable          | warning  | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unavailable required ignore facts).                                                                                                                                                                                          |                                         |
| library-detach.invalid-input                   | error    | invalid-input              |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.confirmation-required           | error    | confirmation-required      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.confirmation-required`).       | `open-forge library detach --automatic` |
| library-detach.invalid-id                      | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.invalid-id`).                  | `open-forge library list`               |
| library-detach.unknown-id                      | error    | unknown-id                 |                                                                                                                                                                                                                                                                                                                                                                         | `open-forge library list`               |
| library-detach.ownership-observation           | info     | ownership-observation      |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.record-invalid                  | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.record-invalid`).              | `open-forge doctor`                     |
| library-detach.record-unavailable              | warning  | lifecycle-unavailable      |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.record-blocked                  | error    | lifecycle-blocked          |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.registered-link-missing         | warning  | local                      | The registered destination is positively absent; no bytes were removed, safe exact links may still be removed, and registration may be released.                                                                                                                                                                                                                        | `open-forge library inspect <id>`       |
| library-detach.mapping-blocked                 | error    | local                      | `<path> is <an ordinary file \| a folder \| a different link> and is not the link the Library created.` Ordinary-file drift is an `Attention2` retained-destination warning; other kinds block.                                                                                                                                                                         | `open-forge library inspect <id>`       |
| library-detach.destination-protected           | error    | local                      | `<path> is protected, owned by the source, or registered to another Library.`                                                                                                                                                                                                                                                                                           | `open-forge library list`               |
| library-detach.mapping-unavailable             | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.mapping-unavailable`).         | `open-forge doctor`                     |
| library-detach.link-capability-unavailable     | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.link-capability-unavailable`). | none                                    |
| library-detach.consumer-blocked                | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Detach/Shared/Wording/LibraryDetachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-detach.consumer-blocked`).            | none                                    |
| library-detach.ownership-conflict              | error    | ownership-conflict         |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-required             | error    | permission-required        |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-declined             | error    | permission-declined        |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-invalid              | error    | permissions-invalid        |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-unavailable          | warning  | permissions-unavailable    |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-changed              | error    | permissions-changed        |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.permission-write-failed         | error    | permission-write-failed    |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.generated-navigation-blocked    | error    | generated-region-unsafe    |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.generated-navigation-incomplete | warning  | projection-unavailable     |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.lock-unavailable                | error    | workspace-lock-unavailable |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.recovery-unavailable            | warning  | recovery-unavailable       |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.recovery-retained               | warning  | recovery-artifact-retained |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.application-failed              | error    | write-failed               |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.verification-failed             | error    | verification-failed        |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.operation-failed                | error    | operation-failed           |                                                                                                                                                                                                                                                                                                                                                                         |                                         |
| library-detach.interrupted                     | error    | interrupted                |                                                                                                                                                                                                                                                                                                                                                                         |                                         |

### Counts

`linksRemoved`, `sectionsUpdated`.

## Scenarios

`detached`, `detached-no-links`, `dry-run`, unregistered-ID exclusion,
`registered-link-gone` (completed-with-warnings, `Attention2`),
`changed-occupant` (ordinary file: completed-with-warnings, `Attention2`; unsafe
or alternate occupant: blocked),
`permission-required`, `no-ownership-record` (info), `lock-held`,
`write-failed-partial`, `cancelled`.

## Representative Transcripts

### completed

```text
Detached team-knowledge: removed 1 link under .. Source files in shared/team-knowledge were kept.
```

### completed-with-warnings

```text
Detached team-knowledge: removed 1 link under ..
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
team-knowledge could not be detached: <limitation>. Nothing was changed.
```

### invalid-input

Malformed Library IDs are invalid input. A valid unregistered ID records an exclusion without deleting content.

### blocked

```text
Cannot detach team-knowledge: .agents/directives/review.md is an ordinary file and is not the link the Library created. Nothing was changed.
Workspace: <workspace>
Next: open-forge library inspect team-knowledge
```

### failed

```text
Library detach stopped after 0 of 1 links were removed.
Workspace: <workspace>
Next: open-forge library detach team-knowledge --detail debug
```

### cancelled

```text
Library detach was cancelled. Nothing was changed.
Workspace: <workspace>
Next: open-forge library detach team-knowledge
```

## Related Current Sources

- [library detach Contract Set](_detach.md)
- [library detach Interface Contract](interface.md)

## Executable Wording References

Report each changed settings file once. Say `settings updated` only for a verified settings change, and `settings would be updated` for a preview. A blocked or repeated unchanged request makes no settings-update claim. Keep the planned and observed effect facts in JSON.

CLI help syntax: [`LibraryDetachText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Detach/LibraryDetachText.cs#HelpSyntax).

## Approved Journey Wording References

- [LibraryDetachWording.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Detach/LibraryDetachWording.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Library/Detach/LibraryDetachWording.cs#RegisteredLinkMissing -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Library/Detach/LibraryDetachWording.cs#RetainedDestination -->
