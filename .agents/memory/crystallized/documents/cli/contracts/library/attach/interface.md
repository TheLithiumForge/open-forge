---
open-forge:
  description: Define the exact public syntax, source boundary, collision policy, projections, record, and results for `library attach`
  responsibility: Define what attach accepts, creates, preserves, rejects, and reports for one Workspace Library
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Attach, Interface, Mutation, Recovery, Safety, CurrentTruth]
---

# library attach Interface Contract

`open-forge library attach` registers one new Library and links its eligible files into the selected workspace.

See the [Library rules](../_library.md#shared-rules).

## Help

The purpose sentence is: Register a local source folder and link its files into the workspace.

### Usage

```text
open-forge library attach <library-id> <source-root> [options]
```

## Purpose

Each file keeps its source-relative path below the chosen destination root.
For example, a file at `shared/team/review.md` under `shared/team` appears
as a relative symlink at `docs/review.md` with `--to docs`.

## Syntax

```text
open-forge library attach <library-id> <source-root> [--to <workspace-relative-directory>] [--git-ignore <true|false>] [--allow-path <path>...] [--dry-run] [--automatic] [global flags]
```

Attach has no aliases, extra operands, `--force`, `--yes`,
`--apply`, collection selector, per-file remapping flag, glob, copy mode, saved plan,
or generic mutation dispatcher.

## Operands And Repetition

| Operand or flag                       | Role                                                           | Accepted value                                                                                      | Omission and repetition                                                                                                         |
| ------------------------------------- | -------------------------------------------------------------- | --------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------- |
| `<library-id>`                        | Select the new management identity                             | One value matching the [Library ID grammar](../_library.md#library-ids)                             | Required and singleton. A repeated positional value is invalid. An already registered ID is blocked, not last-wins.             |
| `<source-root>`                       | Select the source directory relative to the selected workspace | One portable workspace-relative path satisfying the [source-root rules](../_library.md#source-root) | Required and singleton. A repeated positional value is invalid.                                                                 |
| `--to <workspace-relative-directory>` | Destination root                                               | `.` or a canonical portable child directory                                                         | Defaults to `.`. Singleton; repetition is invalid. Native spaced, equals and colon option-value forms follow the pinned parser. |
| `--git-ignore <true\|false>`          | Select owned ignore rules for projected links                  | One Boolean value                                                                                   | Singleton; repetition is invalid. Interactive omission asks with No as default; unattended and dry-run omission means false.    |
| `--allow-path <path>`                 | Persist shared destination permission                          | A supported workspace-relative file or directory                                                    | Repeat for additional grants; omission uses existing permission or an eligible interactive approval.                            |
| `--dry-run`                           | Write policy                                                   | Boolean flag with no value                                                                          | Application is selected when omitted. Repetition is accepted and idempotent.                                                    |
| `--automatic`                         | Prompt and confirmation policy                                 | Boolean flag with no value                                                                          | Suppress prompts and default omitted ignore intent to false. Bypass final confirmation. Repetition is accepted and idempotent.  |
| Shared global flags                   | Workspace and presentation                                     | Defined by the shared global contract                                                               | Shared defaults and repetition rules apply.                                                                                     |

`--to` selects the recorded destination root; `--git-ignore` selects remembered
ignore intent. Source selection, ownership, collision, containment, recovery
and route-authority checks remain required. A dry run does not grant
application authority.

## Source and destination

Choose a new Library ID. An existing ID blocks
Attach even if the files and links match. Attach checks the complete
[source inventory](../_library.md#source-inventory) and every
[destination mapping](../_library.md#destination-mapping). A collision,
incomplete inventory or unsafe path stops the entire plan.

## Library Git-Ignore Choice

During prompt-capable interactive application, omission of `--git-ignore` asks
whether to ignore projected links. No is the default. Explicit true or false
skips that question. Automatic, JSON, redirected and dry-run requests do not
ask it; omission means false. Resolve the choice after structural admission
and before the single complete permission stage, preview and final confirmation.
Cancellation before application applies nothing.

True persists `gitIgnore: true` in the new Library claim. Missing or false
creates no owned rules and preserves the existing no-ignore serialized shape.
Rules name only exact mapped leaves, anchored to the consumer workspace with
Git metacharacters escaped literally. Default root destinations and shared
folders are supported without ignoring a source tree or unrelated sibling.
The separate Library-owned section contains the ordered union of opted-in
registrations' projected paths. Preserve authored rules outside it, including
equivalent patterns, existing line endings, BOM and the Install-owned section.
Ambiguous, malformed or unsupported owned content blocks a required change.

A required `.gitignore` Create or Replace belongs to the complete plan and
requires its shared destination grant, or explicit `--allow-path .gitignore`.
The ignore choice supplies no permission grant. Reject overlapping planned
link/file targets before prompting, including projection of a root `.gitignore`
that would collide with the required ordinary ignore write. Respect saved
ignore-file removal exclusions rather than recreating it silently.

For a projected root `.gitignore`, explicit true and prompt-capable interactive
omission block before prompts. Report the exact conflict and explicit
`--git-ignore false` next step. Explicit false and unattended omission remain
eligible; they require no ordinary ignore-file write.

Preview reports the actual patterns and ignore-file effect. Guard, recover,
apply and verify that ordinary-file change with the other effects before
publishing ownership last. No source bytes or Git index state are changed.
Git's normal precedence applies, and already tracked files stay tracked.
Ignoring changes neither Open Forge loading nor indexing.

Sync remembers intent and reconciles owned rules with recorded membership.
Detach and root Library Remove release selected owned entries. Root path
Remove releases entries for individual links or a selected directory as
companion metadata under its existing complete confirmed plan. Other owners
and authored rules survive; an explicitly removed ignore file remains removed.

## Consumer Permission

Attach checks every eligible mapped destination.
See [Destination permission](../_library.md#destination-permission) for
grants, prompts, receipts and findings.

Malformed `--to` gives `library-attach.destination-root-invalid` and `invalid-input`.

## Human Output

Library attach resolves its ignore choice and permissions, then shows a plan
review before final confirmation. `--automatic` suppresses prompts and defaults
omitted ignore intent to false. Without it the final confirmation is
`Apply these changes? [y/N]`.

When the final confirmation is required but the invocation is noninteractive or
redirected, Attach returns `invalid-input` (Invalid4) with
`library-attach.confirmation-required` and applies no effect. It never silently
applies a plan. `--automatic` bypasses final confirmation and suppresses the
ignore question, defaulting omitted intent to false. It does not
bypass destination permission, ownership, collision, or safety checks.

`minimal`:

```text
Registered the team-knowledge Library from shared/team.
  Created 12 links under docs
  Updated the Entries section of docs/_docs.md
  Saved a grant for docs to .agents/open-forge.json
```

`minimal`, permission required outside a terminal (stderr):

```text
Cannot attach team-knowledge: docs is outside .agents and no grant allows writing there.
Next: open-forge library attach team-knowledge shared/team --to docs --allow-path docs
```

`minimal`, interrupted after one link (stderr):

```text
Library attach was cancelled. Stopped after 1 of 2 links were created.
  docs/first.md    created
  docs/second.md   not started
  The Library was not recorded. Recovery data: <path>
Next: open-forge doctor
```

`standard` adds `Workspace:`, every link as a row with its target, the
inventory count, and the lock row.

`full` adds the permission evaluation, expected states, and verification
and recovery facts in words.

## Structured Output

`command` is `library attach`.

| Level    | `data`                                                                                                              |
| -------- | ------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, id, sourceFolder, destinationFolder, recorded: bool, permissions { decision, required, missing, saved } }` |
| standard | + `links: [ { path, target } ]`, `inventory { eligible, excluded }`                                                 |
| full     | + `expectedStates`, `verification`, `recovery` details                                                              |

For portable and raw values, see [reported targets](../_library.md#reported-targets).

When a concrete ignore-file change is planned, every detail includes optional
`data.gitIgnore { path, action, paths }`. `path` is `.gitignore`, `action` is
`create` or `replace`, and `paths` is the intended opted-in mapped-path union.
This describes the plan; it does not prove a write occurred. The shared file
effect and verification coordinates report actual application. The member is
omitted when no ignore-file change is planned, preserving the no-ignore shape.

For counts and partial progress, see [Ignore results](../_library.md#ignore-results).

`library-attach.git-ignore-blocked` reports unsafe, ambiguous, excluded or
overlapping required ignore state as `blocked`. `library-attach.git-ignore-unavailable`
reports unavailable required facts as `incomplete`. Both follow the existing
finding detail/filter rules and expose the ordinary ignore-file subject.

## Semantic Results

An application-failure finding uses `Writing failed` when the ignore-file write
fails, or a later failure follows retained or unknown ignore progress.

| Status                  | When                                                                                                               | Headline                                                                                                                                                                              | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | registered and linked, including a new claim formed when the ownership lock was absent                             | `Registered the <id> Library from <source>.`                                                                                                                                          |    0 | stdout |
| completed               | registered, source empty                                                                                           | `Registered the <id> Library from <source>. It has no eligible files yet.`                                                                                                            |    0 | stdout |
| completed (dry run)     | planned                                                                                                            | `Would register the <id> Library from <source>.`                                                                                                                                      |    0 | stdout |
| completed-with-warnings | recovery bundle retained                                                                                           | + family row                                                                                                                                                                          |    2 | stdout |
| incomplete              | source, inventory, Entries or recovery unreadable                                                                  | `The <id> Library could not be attached: <limitation>. Nothing was changed.`                                                                                                          |    3 | stdout |
| invalid-input           | bad ID, missing or non-folder source, bad `--to`, or required final confirmation unavailable without `--automatic` | `Cannot attach <id>: <problem>.`                                                                                                                                                      |    4 | stderr |
| blocked                 | ID already registered, collision, unsafe, links unsupported, permission, lock                                      | `Cannot attach <id>: <reason>.`                                                                                                                                                       |    5 | stderr |
| failed                  | after effects                                                                                                      | Existing family wording; with retained or unknown ignore progress: `Library attach stopped after <n> of <m> changes were verified.`                                                   |    1 | stderr |
| cancelled               | prompt cancellation or Ctrl+C                                                                                      | Before effects: `Library attach was cancelled. Nothing was changed.` With retained or unknown ignore progress: `Library attach was cancelled after <n> of <m> changes were verified.` |  130 | stderr |

### Current merged behavior and open questions

For the difference between the catalogue and the merged command, see [Lock contention](../_library.md#lock-contention).

The links-unsupported situation has no deterministic fixture and remains
unevidenced. Test-owner decision remains open: build a fixture or drop the
situation.

The native interrupted fixture reports 1 of 1 links, while the catalogue's
illustrative text says 1 of 2. Confirm whether the fixture or only the
illustrative count should change.

## Errors And Boundaries

The finding catalogue is:

| Code                                           | Severity | Family                     | Message                                                                                                                                                                                                                                                                                                                                                                 | Next                                                                                              |
| ---------------------------------------------- | -------- | -------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------- |
| library-attach.git-ignore-blocked              | error    | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unsafe required ignore state).                                                                                                                                                                                               |                                                                                                   |
| library-attach.git-ignore-unavailable          | warning  | local                      | [Library Git-ignore wording](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Shared/LibraryGitIgnoreText.cs) (unavailable required ignore facts).                                                                                                                                                                                          |                                                                                                   |
| library-attach.invalid-input                   | error    | invalid-input              |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.confirmation-required           | error    | confirmation-required      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.confirmation-required`).       | `open-forge library attach --automatic`                                                           |
| library-attach.invalid-id                      | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.invalid-id`).                  | none                                                                                              |
| library-attach.library-removed                 | error    | local                      | The selected Library ID is excluded by workspace settings.                                                                                                                                                                                                                                                                                                              | Remove the named ID from `removedLibraries` in `.agents/open-forge.json`, then rerun the command. |
| library-attach.path-excluded                   | info     | local                      | The mapped destination is excluded and remains untouched.                                                                                                                                                                                                                                                                                                               | none                                                                                              |
| library-attach.duplicate-id                    | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.duplicate-id`).                | `open-forge library inspect <id>`                                                                 |
| library-attach.source-root-invalid             | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.source-root-invalid`).         | none                                                                                              |
| library-attach.source-root-unavailable         | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.source-root-unavailable`).     | none                                                                                              |
| library-attach.source-root-blocked             | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.source-root-blocked`).         | none                                                                                              |
| library-attach.destination-root-invalid        | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.destination-root-invalid`).    | none                                                                                              |
| library-attach.destination-collision           | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.destination-collision`).       | choose another `--to` folder                                                                      |
| library-attach.inventory-incomplete            | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.inventory-incomplete`).        | none                                                                                              |
| library-attach.mapping-unavailable             | warning  | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.mapping-unavailable`).         | `open-forge doctor`                                                                               |
| library-attach.mapping-blocked                 | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.mapping-blocked`).             | none                                                                                              |
| library-attach.link-capability-unavailable     | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.link-capability-unavailable`). | none                                                                                              |
| library-attach.consumer-blocked                | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.consumer-blocked`).            | none                                                                                              |
| library-attach.ownership-conflict              | error    | ownership-conflict         |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.ownership-observation           | info     | ownership-observation      |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.record-invalid                  | error    | local                      | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.record-invalid`).              | `open-forge doctor`                                                                               |
| library-attach.record-unavailable              | warning  | lifecycle-unavailable      |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.record-blocked                  | error    | lifecycle-blocked          |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-required             | error    | permission-required        |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-declined             | error    | permission-declined        |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-invalid              | error    | permissions-invalid        |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-unavailable          | warning  | permissions-unavailable    |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-changed              | error    | permissions-changed        |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.permission-write-failed         | error    | permission-write-failed    |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.generated-navigation-blocked    | error    | generated-region-unsafe    |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.generated-navigation-incomplete | warning  | projection-unavailable     |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.lock-unavailable                | error    | workspace-lock-unavailable |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.recovery-unavailable            | warning  | recovery-unavailable       |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.recovery-retained               | warning  | recovery-artifact-retained |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.application-failed              | error    | write-failed               | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Library/Attach/Shared/Wording/LibraryAttachWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`library-attach.application-failed`).          |                                                                                                   |
| library-attach.verification-failed             | error    | verification-failed        |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.operation-failed                | error    | operation-failed           |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |
| library-attach.interrupted                     | error    | interrupted                |                                                                                                                                                                                                                                                                                                                                                                         |                                                                                                   |

### Counts

`linksCreated`, `sectionsUpdated`, `grantsSaved`, `sourceFiles`.

## Scenarios

`attached-inside-agents`, `attached-outside-with-flag`, `permission-prompt`,
`permission-required-non-interactive`, `empty-source`, `duplicate-id` (blocked),
`source-missing` (invalid), `destination-collision` (blocked), `dry-run`,
`links-unsupported` (blocked), `lock-held`, `interrupted-partial`, `invalid-input`.

## Representative Transcripts

Permission retries retain the Library ID, source root, destination, explicit
workspace, Git-ignore choice, existing permission paths, automatic and preview
mode, and presentation options. Add the missing permission paths and quote each
path for the supported shell. Text and JSON use the same command.

### completed

```text
Registered the team-knowledge Library from shared/team-knowledge.
  Created 1 link under .agents/directives
```

### completed-with-warnings

```text
Registered the team-knowledge Library from shared/team-knowledge.
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
The team-knowledge Library could not be attached: <limitation>. Nothing was changed.
```

### invalid-input

```text
Cannot attach team-knowledge: shared/missing is not a folder inside the workspace.
```

### blocked

```text
Cannot attach team-knowledge: A Library with the ID team-knowledge is already registered.
Workspace: <workspace>
Next: open-forge library inspect team-knowledge
```

### failed

```text
Library attach stopped after 0 of 1 links were created.
Workspace: <workspace>
  .agents/directives/review.md  not started
```

### cancelled

```text
Library attach was cancelled. Stopped after 1 of 1 links were created.
Workspace: <workspace>
  .agents/directives/review.md  created
  The Library was not recorded. Recovery data: <recovery-bundle>
Next: open-forge doctor
```

## Related Current Sources

- [library attach Contract Set](_attach.md)
- [library attach Behavior Contract](behavior.md)

## Executable Wording References

CLI help syntax: [`library.attach.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Library/Attach/LibraryAttachText.cs).

<!-- @OpenForgeTextRef library.attach.help.syntax -->
