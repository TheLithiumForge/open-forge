---
open-forge:
  description: Define the exact public syntax, complete-inventory requirement, reconciliation effects, record, and results for `library sync`
  responsibility: Define what sync accepts, creates, retires, preserves, rejects, and reports for one registered Workspace Library
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Sync, Interface, Mutation, Recovery, Safety, CurrentTruth]
---

# library sync Interface Contract

`open-forge library sync` compares one registered Library with its current source files and updates its links.

See the [Library rules](../_library.md#shared-rules).

## Help

The purpose sentence is: Bring a registered Library's links into agreement with its source files.

### Usage

```text
open-forge library sync <library-id> [options]
```

## Purpose

Sync creates missing links and removes only verified retired links. Changes
to source bytes appear through existing links without a copy or replacement.

## Syntax

```text
open-forge library sync <library-id> [--allow-path <path>...] [--dry-run] [--automatic] [global flags]
```

Only the recorded `sourceRoot` selects the source for the [Library ID](../_library.md#library-ids). Sync rejects `--prune`.

## Operand And Repetition

| Operand or flag       | Role                                      | Accepted value                                                          | Omission and repetition                                                                                                                   |
| --------------------- | ----------------------------------------- | ----------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------- |
| `<library-id>`        | Select one registered management identity | One value matching the [Library ID grammar](../_library.md#library-ids) | Required and singleton. An unknown ID in readable ownership is invalid; unavailable required ownership blocks effects.                    |
| `--allow-path <path>` | Save a shared grant                       | Workspace-relative file or directory                                    | Repeat for each grant. See [Consumer Permission](#consumer-permission).                                                                   |
| `--dry-run`           | Write policy                              | Boolean flag with no value                                              | Application is selected when omitted. Repetition is accepted and idempotent.                                                              |
| `--automatic`         | Confirmation policy                       | Boolean flag with no value                                              | Suppress prompts and bypass final confirmation. Without this flag, final confirmation is required. Repetition is accepted and idempotent. |
| Shared global flags   | Workspace and presentation                | Defined by the shared global contract                                   | Shared defaults and repetition rules apply.                                                                                               |

No flag adds retirement authority, bypasses expected-link proof, chooses a
source root, or changes record ownership. Sync never treats a recommendation
or a matching unregistered link as permission to adopt it.

## Source selection

Sync uses the [Library claim](../_library.md#library-claims) for the exact
ID. If the recorded source is unavailable or the [inventory](../_library.md#source-inventory)
is incomplete, Sync reports the unavailable source and returns `incomplete`
(exit 3) without changes.

## Reconciliation Effects

Let the complete current eligible path set be `P` and the selected record's
registered path set be `R`. Both sets use the same portable source-relative
strings. Both sets use the recorded destination root; Sync cannot change it.

| Relationship | Destination fact                                                                                                                   | Sync effect                                                                                                                                                                                                          |
| ------------ | ---------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `P ∩ R`      | Exact registered relative file symlink remains at the mapped destination and its raw target is the derived target                  | Preserve the link and record path.                                                                                                                                                                                   |
| `P ∩ R`      | Destination leaf is missing and its parent path is safe                                                                            | Create the exact relative file symlink and retain a `registered-link-restored` Attention finding. The warning also applies to a dry run, which writes nothing.                                                       |
| `P ∩ R`      | Destination is an ordinary file for the current registered mapping                                                                 | Preserve the ordinary bytes and retain the mapping. Continue only independent safe mapping effects; with such effects the result is `incomplete` and names the retained destination, otherwise block the whole Sync. |
| `P ∩ R`      | Destination is a directory, different link, special entry, unsafe path, unknown state, or separately owned path                    | Block the whole Sync.                                                                                                                                                                                                |
| `P \ R`      | Destination leaf is exactly missing and its parent path is safe                                                                    | Create a new exact relative file symlink and add the path to the record.                                                                                                                                             |
| `P \ R`      | Any destination occupant exists or is unsafe, including an unregistered matching link                                              | Block the whole Sync.                                                                                                                                                                                                |
| `R \ P`      | Destination is the exact registered relative symlink with the derived raw target, whether its source target is present or dangling | Delete only that exact link and remove the path from the record.                                                                                                                                                     |
| `R \ P`      | Destination is positively missing, even with safe no-follow parents                                                                | Block the whole Sync because the registered link cannot be proven for retirement.                                                                                                                                    |
| `R \ P`      | Destination is an ordinary file, directory, different link, special entry, unsafe path, unknown state, or separately owned path    | Block the whole Sync.                                                                                                                                                                                                |

If a source file becomes ineligible, apply the retirement rule. Any other
unsafe or unavailable mapping stops all effects with `blocked` or `incomplete`
as applicable. Sync never uses a warning to bypass an unsafe mutation
precondition. It does not sweep unregistered consumer files, and it leaves local
siblings untouched.

## Record changes

Additions and retirements can change [generated navigation](../_library.md#generated-navigation).
Keep both roots and replace the selected registration's paths with the sorted
current set, subject to [removal settings](../_library.md#removal-settings).

## Owned Ignore Rules

Sync preserves the optional `gitIgnore` intent established by
[Attach](../attach/interface.md#library-git-ignore-choice), including intent on
every surviving Library claim. Missing or false keeps the existing no-ignore
behavior. There is no new Sync choice or flag.

For an opted-in registration, reconcile the separate Library-owned section
against the intended exact mapped paths. Source additions gain literal anchored
rules and retirements lose them; surviving owners and authored rules remain
intact. An ignore-only change is a real plan effect, even when links and the
ownership receipt need no change. A required `.gitignore` write uses the existing
shared permission stage and can be granted with `--allow-path .gitignore`.

Observe, guard, recover, apply and verify the ordinary Create or Replace before
ownership publication. Unsafe, ambiguous or changed required ignore facts block
the complete request; unavailable facts make it incomplete with no effects.
Respect saved ignore-file removal exclusions
instead of silently recreating it. Dry-run reports the same proposed change
without effects. No source bytes, Git process or index state are changed.

## Consumer Permission

Sync checks the union of current and registered destinations, including
unchanged links, retirements and retained ordinary files.
See [Destination permission](../_library.md#destination-permission) for
grants, prompts, receipts and findings.

## Human Output

Library sync shows a plan review before final confirmation. `--automatic` suppresses prompts and bypasses final confirmation. Without it the prompt is `Apply these changes? [y/N]`. Permission prompts for new links remain separate.

When the final confirmation is required but the invocation is noninteractive or
redirected, Sync returns `invalid-input` (Invalid4), reports
`library-sync.confirmation-required`, and writes nothing. `--automatic` does not
bypass destination permission, ownership, collision, source-inventory, or
safety checks.

`minimal`:

```text
Synchronized team-knowledge: 2 links added, 1 removed, 10 unchanged.
  Added    docs/new-a.md
  Added    docs/new-b.md
  Removed  docs/old.md   (its source file is gone)
  Updated the Entries section of docs/_docs.md
```

`minimal`, changed destination (stderr):

```text
Cannot synchronize team-knowledge: docs/review.md is no longer the link the Library created. Nothing was changed.
  It is now an ordinary file. Move it away or restore the link, then rerun.
Next: open-forge library inspect team-knowledge
```

At minimal detail, an incomplete result with independent safe effects names
the retained destination and shows those effects. Its headline is
`<id> could not be fully synchronized: <limitation>.`; it does not claim that
nothing changed. A restored registered link retains its warning alongside the
normal synchronization headline. Preview reports planned effects without claiming
application.

`standard` adds `Workspace:`, the unchanged links as one count line, targets
per changed link, and the lock row.

`full` adds the inventory, expected states, verification and recovery facts.

## Structured Output

`command` is `library sync`.

| Level    | `data`                                                                                |
| -------- | ------------------------------------------------------------------------------------- |
| minimal  | `{ mode, id, sourceFolder, destinationFolder, permissions { ... } }` plus the effects |
| standard | + `unchanged: [ path ]`, per effect `target`                                          |
| full     | + `inventory`, `expectedStates`, `verification`, `recovery` details                   |

For portable and raw values, see [reported targets](../_library.md#reported-targets).

A required ordinary `.gitignore` change appears in `data.effects` and in the
shared envelope's file effects. Full detail includes its expected state and
verification facts. An ignore-only change remains an effect even when every
registered link is unchanged. Planned effects do not prove application.

For counts and partial progress, see [Ignore results](../_library.md#ignore-results).

`library-sync.git-ignore-blocked` reports unsafe, ambiguous or excluded required
ignore state as `blocked`. `library-sync.git-ignore-unavailable` reports
unavailable required facts as `incomplete`. Both follow the existing detail and
filter rules.

## Semantic Results

| Status                  | When                                                                                                                            | Headline                                                                                                                                                                          | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | nothing to change                                                                                                               | `The <id> Library is up to date. Nothing to do.`                                                                                                                                  |    0 | stdout |
| completed               | changes other than a repaired current registered link                                                                           | `Synchronized <id>: <A> links added, <R> removed, <U> unchanged.` (omit zero parts)                                                                                               |    0 | stdout |
| completed (dry run)     | planned without a warning                                                                                                       | `Would synchronize <id>: <A> links to add, <R> to remove.`                                                                                                                        |    0 | stdout |
| completed               | no ownership record                                                                                                             | `No ownership record exists, so <id> cannot be synchronized. Nothing was changed.`                                                                                                |    0 | stdout |
| completed-with-warnings | a current registered link was missing and was restored; dry run retains the same warning without writes                         | `Synchronized <id>: <A> links added, <R> removed, <U> unchanged.` plus the retained warning row                                                                                   |    2 | stdout |
| completed-with-warnings | recovery bundle retained                                                                                                        | + family row                                                                                                                                                                      |    2 | stdout |
| incomplete              | changed ordinary current registered destination retained while independent safe effects applied                                 | `<id> could not be fully synchronized: <limitation>.` plus effect rows                                                                                                            |    3 | stdout |
| incomplete              | source unavailable or inventory/fact unreadable                                                                                 | `<id> could not be synchronized: <source unavailable or limitation>. Nothing was changed.`                                                                                        |    3 | stdout |
| invalid-input           | bad or unknown ID, extra operand, or required final confirmation unavailable without `--automatic`                              | `Cannot synchronize <ref>: <problem>.`                                                                                                                                            |    4 | stderr |
| blocked                 | changed destination with no independent safe effect, retired link missing, collision, permission, lock, or other unsafe mapping | `Cannot synchronize <id>: <reason>. Nothing was changed.`                                                                                                                         |    5 | stderr |
| failed                  | after effects                                                                                                                   | `Library sync stopped after <n> of <m> changes.`                                                                                                                                  |    1 | stderr |
| cancelled               | prompt cancellation or Ctrl+C                                                                                                   | Before effects: `Library sync was cancelled. Nothing was changed.` With retained or unknown ignore progress: `Library sync was cancelled after <n> of <m> changes were verified.` |  130 | stderr |

### Current merged behavior and open questions

The accepted meaning treats a missing current registered link as safe repair:
the link may be recreated after complete preflight and the result is
completed-with-warnings (Attention2), including a dry-run warning with no
writes. A missing retired link remains blocked because its deletion cannot be
proven. The command differs in one case: a dry run that would restore a link
shows the warning but returns `completed` with exit 0. The maintainer decision
remains open.

For a lock held by another process, see [Lock contention](../_library.md#lock-contention).

## Errors And Boundaries

The finding catalogue is:

| Code                                         | Severity | Family                     | Message                                                                                                                                                                                                                                                                                                                                                           | Next                                                                                              |
| -------------------------------------------- | -------- | -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| library-sync.git-ignore-blocked              | error    | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unsafe required ignore state).                                                                                                                                                                                         |                                                                                                   |
| library-sync.git-ignore-unavailable          | warning  | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unavailable required ignore facts).                                                                                                                                                                                    |                                                                                                   |
| library-sync.invalid-input                   | error    | invalid-input              |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.confirmation-required           | error    | confirmation-required      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.confirmation-required`).       | `open-forge library sync --automatic`                                                             |
| library-sync.invalid-id                      | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.invalid-id`).                  | `open-forge library list`                                                                         |
| library-sync.library-removed                 | error    | local                      | The selected Library ID is excluded by workspace settings.                                                                                                                                                                                                                                                                                                        | Remove the named ID from `removedLibraries` in `.agents/open-forge.json`, then rerun the command. |
| library-sync.path-excluded                   | info     | local                      | The mapped destination is excluded and remains untouched.                                                                                                                                                                                                                                                                                                         | none                                                                                              |
| library-sync.unknown-id                      | error    | unknown-id                 |                                                                                                                                                                                                                                                                                                                                                                   | `open-forge library list`                                                                         |
| library-sync.ownership-observation           | info     | ownership-observation      |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.record-invalid                  | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.record-invalid`).              | `open-forge doctor`                                                                               |
| library-sync.record-unavailable              | warning  | lifecycle-unavailable      |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.record-blocked                  | error    | lifecycle-blocked          |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.source-root-invalid             | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.source-root-invalid`).         | none                                                                                              |
| library-sync.source-root-unavailable         | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.source-root-unavailable`).     | none                                                                                              |
| library-sync.source-root-blocked             | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.source-root-blocked`).         | none                                                                                              |
| library-sync.inventory-incomplete            | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.inventory-incomplete`).        | none                                                                                              |
| library-sync.mapping-unavailable             | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.mapping-unavailable`).         | `open-forge doctor`                                                                               |
| library-sync.mapping-blocked                 | error    | local                      | `<destination path> is <an ordinary file \| a folder \| a different link> and is not the link the Library created.`                                                                                                                                                                                                                                               | `open-forge library inspect <id>`                                                                 |
| library-sync.destination-collision           | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.destination-collision`).       | none                                                                                              |
| library-sync.retired-link-missing            | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.retired-link-missing`).        | `open-forge library inspect <id>`                                                                 |
| library-sync.registered-link-restored        | warning  | local                      |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.link-capability-unavailable     | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.link-capability-unavailable`). | none                                                                                              |
| library-sync.consumer-blocked                | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Sync/Shared/Wording/LibrarySyncWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-sync.consumer-blocked`).            | none                                                                                              |
| library-sync.ownership-conflict              | error    | ownership-conflict         |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-required             | error    | permission-required        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-declined             | error    | permission-declined        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-invalid              | error    | permissions-invalid        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-unavailable          | warning  | permissions-unavailable    |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-changed              | error    | permissions-changed        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.permission-write-failed         | error    | permission-write-failed    |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.generated-navigation-blocked    | error    | generated-region-unsafe    |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.generated-navigation-incomplete | warning  | projection-unavailable     |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.lock-unavailable                | error    | workspace-lock-unavailable |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.recovery-unavailable            | warning  | recovery-unavailable       |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.recovery-retained               | warning  | recovery-artifact-retained |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.application-failed              | error    | write-failed               |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.verification-failed             | error    | verification-failed        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.operation-failed                | error    | operation-failed           |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |
| library-sync.interrupted                     | error    | interrupted                |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                   |

### Counts

`linksAdded`, `linksRemoved`, `linksUnchanged`, `sectionsUpdated`.

## Scenarios

`up-to-date`, `links-added`, `links-removed`, `both`, `dry-run`,
`unknown-id` (invalid), `changed-occupant` (blocked when no independent safe
effect; incomplete when a current registered mapping is retained alongside
safe effects), `registered-link-gone` (completed-with-warnings),
`source-unreadable` (incomplete with no effects), `permission-required`,
`no-ownership-record` (info), `lock-held`, `write-failed-partial`, `cancelled`.

## Representative Transcripts

### completed

```text
The team-knowledge Library is up to date. Nothing to do.
```

### completed-with-warnings

```text
Synchronized team-knowledge: 1 link added.
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
team-knowledge could not be synchronized: some files under shared/team-knowledge could not be listed. Nothing was changed.
```

### invalid-input

```text
Cannot synchronize unknown: The Library ID is not registered.
Next: open-forge library list
```

### blocked

```text
Cannot synchronize team-knowledge: .agents/directives/review.md is no longer the link the Library created. Nothing was changed.
  It is now an ordinary file. Move it away or restore the link, then rerun.
Next: open-forge library inspect team-knowledge
```

### failed

```text
Library sync stopped after 1 of 2 changes.
  Added    .agents/directives/review.md
```

### cancelled

```text
Library sync was cancelled. Nothing was changed.
```

## Related Current Sources

- [library sync Contract Set](_sync.md)
- [library sync Interface Contract](interface.md)

## Executable Wording References

CLI help syntax: [`LibrarySyncText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Sync/LibrarySyncText.cs#HelpSyntax).

## Approved Journey Wording References

- [LibrarySyncPhrases.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Sync/LibrarySyncPhrases.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Library/Sync/LibrarySyncPhrases.cs#FormatCouldNotBeFullySynchronized -->
