---
open-forge:
  description: Accepted current public interface for removing one routed leaf or complete routed category and remembering the removal
  responsibility: Define what `route remove` accepts, removes, reports, rejects, and leaves unchanged
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Remove, Interface, Mutation, Reference, Safety, CurrentTruth]
---

# route remove Interface Contract

`route remove` removes one routed file or category and records the removal.

Use the [Route rules](../_route.md#shared-rules) for [source selection](../_route.md#move-and-remove) and [final file checks](../_route.md#final-file-checks).

## Workspace Layout

Route Remove accepts eligible content in the selected layout and exact eligible descendants of an available outside registration. Unlisted registrations and recognized compatibility anchors retain bounded maintenance without relisting. Outside identities keep their exact `./path` form, and outside `SKILL.md` is ordinary Markdown. Protect every registered directory, containing ancestor and the folder's entrypoint, including an absent canonical one and an entrypoint selected through its overwrite. Another file with an entrypoint name beside it is an ordinary page. While the folder has no entrypoint, protect every recognized name, because it may have been the entrypoint. Category exclusions retain actual directory coordinates.

## Link scope

Remove honors the [shared link scope](../../../shared-operation-contract.md#link-scope). Ignored authored links remain written as they were. Link-scope entries naming the removed path or a descendant are dropped in the same settings effect that records removal intent.

Outside content effects stay within the selected ordinal registration. Readable foreign references establish impact without granting write authority. A required surviving foreign content or Loader row edit prevents the complete removal. Admitted outside Entries drop only proven removed targets and preserve surviving labels, tags, conditions, duplicates, order and bytes. Loader, registration and independent file includes remain unchanged. Settings, ownership and recovery retain their separate bookkeeping boundaries.

Remove is one operation. The Framework defines routing, physical identity, overwrites and Markdown compatibility. Index defines generated navigation.

## Help

The purpose sentence is: Remove one routed file or category and remember the removal.

### Usage

```text
open-forge route remove <source-reference> [options]
```

Help states that safety checks can allow Framework- and Extension-managed removal. A writing plan asks for confirmation unless `--automatic` is supplied. Details distinguishes ordinary leaf eligibility from a complete category, explains exclusions and ownership release, and keeps the reference, recovery, and incomplete-scan boundaries. Move retains its unmanaged-only restriction.

## Purpose And Operation Boundary

`route remove` removes one eligible ordinary logical leaf or one
eligible ordinary category, including Framework- or Extension-managed content.
It removes the complete selected physical
subject, updates affected generated navigation in the same operation, and
detaches every supported incoming authored Markdown link from outside the
removed subject by replacing that link with its visible label as plain authored
text.

A leaf includes its overwrite companion. A category includes the entire physical tree under its entrypoint.

A repeat with unchanged inputs and workspace bytes gives the same result. A repeated remove is a verified no-op only when exact intended absence is independently established with complete trusted ownership, topology, reference and generated-projection evidence, with no orphan companion, residual incoming reference or stale generated region. Otherwise the applicable missing, invalid, incomplete or blocked result is returned. Absence alone does not prove that an earlier remove succeeded. See [known absent target](#known-absent-target) for the result.

Persistent exclusions tell managers what to leave removed. They don't show that the target is absent or an earlier removal succeeded. For an absent target in primary content, Remove doesn't add a missing exclusion. For an absent outside target, a missing exclusion returns `invalid-input`.

Leaf removal records exact file paths, including an existing overwrite. Category
removal records its directory, covering future descendants; a root category also
records its category name. These authored settings are verified before content
changes. Restore content by clearing all covering exclusions from
`.agents/open-forge.json` and explicitly running its installer or updater.

## Syntax

```text
open-forge route remove <source-reference>
  [--dry-run]
  [--automatic]
  [global flags]
```

The command path selects the remove operation. It requires exactly one source reference.

The command has no `--force`, `--yes`, `--apply`, `--all`,
`--batch`, `--recursive`, root remove mode, alias, saved plan, receipt, or
generic mutation dispatcher. It has no operand-free wizard because the primary
subject cannot be safely selected by enumeration. JSON and other
non-interactive use therefore use the same explicit request; a final confirmation
is still required unless `--automatic` is supplied.

## Operand And Repetition

| Operand              | Role                                                                        | Accepted value                                                                                              | Omission and repetition              |
| -------------------- | --------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- | ------------------------------------ |
| `<source-reference>` | Select one existing eligible logical leaf or recognized category entrypoint | One shared automatic source ID or exact `./<workspace-path>` path, narrowed by this command's subject rules | Required. exactly one source subject |

## Eligible Leaf

An eligible leaf is one ordinary routed Markdown logical source below an existing
valid entrypoint. Its base file and valid adjacent overwrite companion are one
logical subject and are removed together, preserving the pair's identity until
the complete effect is applied.

The selected leaf is not eligible when it is any of the following:

- an entrypoint, the Loader, or the main root.
- a routed native source such as `SKILL.md`, a non-Markdown resource, or an
  unsupported source kind;
- an orphan or ambiguous overwrite companion;
- a source whose identity, route, containment, collision, reference, or recovery
  boundary cannot be established completely; or
- a source whose removal would leave a supported incoming reference that cannot
  be safely detached.

Removal releases the matching ownership claims and records persistent removal
intent. It does not adopt an existing file, repair route meaning, or reinterpret
a generated entry as an authored source.

## Eligible Category

An eligible category is selected through one recognized entrypoint. Remove the entire [category inventory](../_route.md#category-inventory) as one subject. It is eligible only when every item passes the inventory checks and its reference and recovery classification is complete.

A nested `.git` directory or worktree-pointer file blocks removal of the whole
category. Ordinary files such as `.gitignore` do not trigger this guard.

## Ownership And Persistent Removal

The command reads ownership from `.agents/open-forge.lock.json`. A complete,
interpretable inventory identifies every Framework and Extension claim to the
selected files and generated regions. Explicit route removal releases all such
claims to the deleted paths, even when several packages share a file. Package
registrations and unrelated claims remain intact. Removing an Extension by ID
retains files shared with another owner under its separate lifecycle contract.

A missing lock is known empty and supplies no claims. Unreadable or
uninterpretable ownership cannot authorize removal.
It produces `ownership-unavailable` with blocked status, no plan or effects,
and ownership shown as not-established. The summary explicitly says that no
route changed. Schema/release metadata and stale content hashes do not establish
or invalidate an otherwise interpretable claim. Physical safety, unknown
ownership, route and reference conflicts remain
blocking boundaries. Settings and the exact lock expectation are revalidated
under the workspace lease. The intended ownership release is published only
after content and navigation effects have been verified. No legacy record is
read, migrated or deleted.

Path names, routing tags, generated lines, matching bytes and prior command
results do not establish ownership. Library projections remain outside this
operation; select an individual owned link with root `remove --kind path`.

## Complete Reference Pass And Detachment

Find incoming links with the [workspace scan](../_route.md#reference-coverage).

For every exact supported incoming local Markdown link from outside the selected
subject to the removed leaf, category member, or resource, the operation
replaces the complete link with its visible label as plain authored text. It
preserves the surrounding prose, whitespace, punctuation, and unrelated bytes.
Each detachment is a planned effect and is surfaced in dry-run and final human
and JSON results with its source location, original target, and visible label.

References originating inside the removed subject disappear with that subject.
They are not rewritten or detached in a surviving source. References that do
not target the removed subject remain unchanged.

External URLs are not local incoming references and are not changed. Unsupported
or ambiguous link forms that could target the removed subject, a transformation
that would lose surrounding prose, or an unsafe target identity blocks the
operation with no writes. If the supported Markdown catalogue cannot be
completely enumerated or inspected, the result is `incomplete` and no write
begins. The command never silently leaves a supported incoming link pointing at
the removed subject.

### Comment Links

In a Markdown file, Remove takes the marker and the path of a [comment link](../../shared/source-references/interface.md#comment-links) to the removed subject out and keeps its explanation in the comment. A comment on one line that holds nothing else goes completely. The report lists these with the detached links.

Remove never edits a comment in code, because text in a string or a data block can look like a comment. It also leaves a Markdown comment outside the selected registration and one whose explanation would become a comment link of its own. The result names each of them as `route-remove.comment-remains` and finishes as `completed-with-warnings`.

## Generated Navigation

Remove projects generated navigation against the hypothetical post-remove
workspace through the accepted [Index Behavior Contract](../../index-candidate/behavior.md).
It includes the old exposing parent projection and includes the Loader
projection when the removed subject is a Loader-exposed category. Any other
generated region is included only when its direct-child projection changes under
the removed topology.

Generated effects, incoming-link detachments, and subject removal are part of the
same plan. The result reports them together, and final verification checks the
complete post-remove projection rather than treating navigation as a later
cleanup step.

## Planning And Effects

Remove follows one complete typed mutation flow:

```text
validated source
  -> complete leaf or category inventory
  -> complete ownership and persistent-exclusion plan
  -> complete reference catalogue and intended detachments
  -> post-remove route and generated projection
  -> one ordered complete mutation plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
```

The plan includes every selected source/resource path, incoming-reference
detachment, affected generated region, expected state, verification condition,
and recovery requirement.

## Dry Run And Apply

Use `--dry-run` to see the [complete preview](../_route.md#structural-previews) without writing.

Omitting `--dry-run` selects application. The command path and the exact source
subject select the operation, but a prompt-capable terminal receives a plan
review followed by `Apply these changes, including deleting <N> files? [y/N]` unless
`--automatic` is supplied. JSON, redirected, and other non-interactive requests
without `--automatic` form the command-specific confirmation-required
invalid-input result before effects. The command does not accept `--yes`.

The explicit consent covers only the selected leaf or complete category, its
incoming-link detachments, and generated projections in the complete plan. It
does not grant ownership, lifecycle, collision, containment, heading-repair, or
recovery bypass authority.

Application checks every existing path the plan could change or remove against current workspace facts. See [application and recovery](behavior.md#application-authority-and-recovery-bundle) for preparation and confirmation.

## Human Output

`--automatic` bypasses only final confirmation. See [Dry Run And Apply](#dry-run-and-apply) for the review and prompt.

`minimal`:

```text
Removed .agents/memory/emerging/ideas/pricing/tiers.md
  Entry removed from .agents/memory/emerging/ideas/pricing/_pricing.md
  Detached 1 link that pointed at it; the link text was kept:
    .agents/maps/_maps.md:12:3
  The deleted file is kept in a recovery bundle at <recovery-path>.
Next: open-forge cleanup  (after reviewing the bundle)
```

`minimal`, category:

```text
Removed the route memory/projects/alpha  (6 files)
  .agents/memory/projects/alpha/_alpha.md
  .agents/memory/projects/alpha/plan.md
  ...
  Entry removed from .agents/memory/projects/_projects.md
  The deleted files are kept in a recovery bundle at <recovery-path>.
Next: open-forge cleanup  (after reviewing the bundle)
```

When the bundle was removed after verification (the ordinary case for route
remove), the bundle sentence and `Next` are omitted. Record in the ledger
which case applies; the contract says the bundle is deleted after
verification.

`standard` adds `Workspace:` and per detached link the text that remained
(`[Tiers](tiers.md) -> Tiers`).

`full` adds hashes and the scan summary.

## Structured Output

`command` is `route remove`.

| Level    | `data`                                                                                                                |
| -------- | --------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, subject: "file" \| "route", source { id, path }, removed: [ path ], detachedLinks: [ { path, location } ] }` |
| standard | + per link `before`, `after` text                                                                                     |
| full     | + per effect `before`, `after`, `scan { filesScanned, occurrences }`                                                  |

The schema is unchanged for a proven absence. Its `removed`,
`detachedLinks`, `effects`, `findings`, and `recovery` values are empty or
none as defined by the shared result schema, and the result records no
workspace write or recovery bundle.

## Semantic Results

| Status                  | When                                                                                               | Headline                                                           | Exit | Stream |
| ----------------------- | -------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------ | ---: | ------ |
| completed               | target known absent under complete safe coverage                                                   | `Nothing to do for <source>.`                                      |    0 | stdout |
| completed               | leaf removed                                                                                       | `Removed <path>`                                                   |    0 | stdout |
| completed               | category removed                                                                                   | `Removed the route <id>  (<N> files)`                              |    0 | stdout |
| completed (dry run)     | planned                                                                                            | `Would remove <path>` / `Would remove the route <id>  (<N> files)` |    0 | stdout |
| completed-with-warnings | recovery bundle retained, a comment still points to the removed file, or a file could not be read  | + family row                                                       |    2 | stdout |
| incomplete              | catalogue, scan or record unreadable                                                               | `<id> could not be removed: <limitation>. Nothing was changed.`    |    3 | stdout |
| invalid-input           | bad source, the Loader, an orphan overwrite file, or missing source without complete absence proof | `Cannot remove <ref>: <problem>.`                                  |    4 | stderr |
| blocked                 | unavailable required ownership, a link that cannot be detached safely, unsafe path, lock           | `Cannot remove <id>: <reason>.`                                    |    5 | stderr |
| failed                  | after effects                                                                                      | `Route remove stopped after <n> of <m> changes.`                   |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                                           | `Route remove was cancelled. Nothing was changed.`                 |  130 | stderr |

### Known absent target

When complete safe coverage proves that the requested target is absent, Route
Remove returns `completed` at exit 0 with the source-specific headline
`Nothing to do for <source>.`. It has no effects, workspace writes, lock
infrastructure, recovery bundle, or finding. The source is the requested
identity, or its resolved source ID when one is available. An unknown or
incompletely acquired target, ambiguous or unsafe path, ownership boundary, or
other unproven absence retains the applicable invalid-input, incomplete, or
blocked result; it is never converted into absence or success.

## Errors And Boundaries

The finding catalogue is:

| Code                                       | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                             | Next                                                                                   |
| ------------------------------------------ | -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| route-remove.invalid-input                 | error    | invalid-input                 |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.invalid-source                | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.invalid-source`).                | `open-forge route list --depth=all`                                                    |
| route-remove.source-not-found              | error    | unknown-source                | retained for unknown or unproven absence; a proven no-op emits no finding                                                                                                                                                                                                                                                                                           |                                                                                        |
| route-remove.invalid-subject               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.invalid-subject`).               | none                                                                                   |
| route-remove.workspace-unavailable         | error    | workspace-unavailable         |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.workspace-unsafe              | error    | workspace-unsafe              |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.source-unsafe                 | error    | source-unsafe                 |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.category-unsafe               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.category-unsafe`).               | none                                                                                   |
| route-remove.route-ambiguous               | error    | route-ambiguous               |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.identity-collision            | error    | identity-collision            | (the prompt resolves it in a terminal)                                                                                                                                                                                                                                                                                                                              |                                                                                        |
| route-remove.overwrite-ambiguous           | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.overwrite-ambiguous`).           | fix by hand                                                                            |
| route-remove.ownership-claimed             | error    | ownership-claimed             | Ownership claims remain beyond the accepted removal plan.                                                                                                                                                                                                                                                                                                           | Inspect the reported ownership conflict and rerun the same removal after resolving it. |
| route-remove.reference-unsafe              | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.reference-unsafe`).              | fix by hand                                                                            |
| route-remove.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.ownership-unavailable         | error    | lifecycle-unavailable         | Required ownership could not be established; no route changed.                                                                                                                                                                                                                                                                                                      | Repair the ownership record, then rerun.                                               |
| route-remove.settings-unavailable          | error    | local                         | Required workspace settings could not be established; no route changed.                                                                                                                                                                                                                                                                                             | Repair the settings, then rerun.                                                       |
| route-remove.protected-target              | error    | local                         | The selected route overlaps protected control state or a registered Library source.                                                                                                                                                                                                                                                                                 | Select an unprotected route.                                                           |
| route-remove.inspection-incomplete         | warning  | inspection-incomplete         |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.category-inventory-incomplete | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.category-inventory-incomplete`). | `open-forge doctor`                                                                    |
| route-remove.reference-coverage-incomplete | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Remove/Shared/Wording/RouteRemoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-remove.reference-coverage-incomplete`). | `open-forge doctor`                                                                    |
| route-remove.projection-incomplete         | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                              |                                                                                        |
| route-remove.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                    |                                                                                        |
| route-remove.comment-remains               | warning  | local                         | `It points to <destination>.`                                                                                                                                                                                                                                                                                                                                       | `Update or remove this link in <path> at line <line>, column <column>.`                |
| route-remove.file-skipped                  | warning  | local                         | `<file> could not be read, so its comment links were not checked.` As info: `<file> is larger than 5 MB, so its comment links were not checked.`                                                                                                                                                                                                                    | `open-forge doctor` after a removal                                                    |
| route-remove.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.target-changed-during-apply   | error    | target-changed-during-apply   |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |
| route-remove.interrupted                   | error    | interrupted                   |                                                                                                                                                                                                                                                                                                                                                                     |                                                                                        |

### Counts

`filesRemoved`, `sectionsUpdated`, `linksDetached`, `filesScanned`.

## Scenarios

`leaf-removed`, `leaf-with-detached-links`, `category-removed`, `dry-run`,
`source-not-found` (proven absence -> completed no-op; otherwise refusal), `comment-remains`, `file-skipped`,
`managed-source` (removed with persistent exclusion and claim release), `unsafe-link-detach`
(blocked), `ambiguous-source-prompt`, `reference-scan-incomplete`, `lock-held`,
`write-failed-partial`, `cancelled`.

Prompt rules from the catalogue:

If the source ID matches several files, prompt for a choice. The plan review lists every deletion before confirmation. The catalogue adds `--automatic` in 04.

## Representative Transcripts

### completed

```text
Removed .agents/guidance/old guide.md
  Removed .agents/guidance/old guide.overwrite.md
  Entry removed from .agents/guidance/_guidance.md
  Detached 1 link that pointed at it; the link text was kept:
    README.md:1:8
```

The proven missing-source no-op is also completed:
`Nothing to do for guidance/old guide.`

### completed-with-warnings

```text
Removed .agents/guidance/old guide.md
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
guidance/old guide could not be removed: unreadable.md could not be checked for links, so the removal was not planned. Nothing was changed.
Next: open-forge doctor
```

### invalid-input

```text
Cannot remove guidance/old guide: The source is not a source ID or a path under .agents.
```

### blocked

```text
Cannot remove guidance/old guide: .agents/open-forge.lock.json could not be read completely.
Workspace: <workspace>
  Error  <workspace>/.agents/open-forge.lock.json  Ownership record is unavailable
         .agents/open-forge.lock.json could not be read completely.
```

### failed

```text
Route remove stopped after 2 of 4 changes.
Workspace: <workspace>
  .agents/guidance/old guide.md  not started
  .agents/guidance/old guide.overwrite.md  not started
  Entry removed from .agents/guidance/_guidance.md
  Detached 1 link that pointed at it; the link text was kept:
    README.md:1:8
  The deleted files are kept in a recovery bundle at <recovery-bundle>.
Next: open-forge cleanup  (after reviewing the bundle)
```

### cancelled

```text
Route remove was cancelled. Nothing was changed.
Workspace: <workspace>
Next: open-forge route remove guidance/note
```

If you cancel a source choice, [Route retries](../_route.md#recovery-and-retries) ask again.

At minimal detail, a planned persistent exclusion reads
`Would record this removal in .agents/open-forge.json so updates keep this file removed.`
A category or directory uses `folder` instead of `file`. The absence of claims
needing release is shown from standard detail. When claims change, every detail
level names the manager and affected paths.

## Related Current Sources

- [route remove Interface Contract](interface.md)
- [route remove Command Contract Set](_remove.md)
- [Route group entrypoint](../_route.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [CLI Architecture](../../../architecture.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [References Behavior Contract](../../references-candidate/behavior.md)
- [Doctor Behavior Contract](../../doctor/behavior.md)
- [Route Update Behavior Contract](../update/behavior.md)
- [CLI Command Contract Set — Interface Contract](../../../command-contract-set.md#interface-contract)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)

## Executable Wording References

CLI help syntax: [`RouteRemoveText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Remove/RouteRemoveText.cs#HelpSyntax).

## Approved Journey Wording References

- [RouteRemoveText.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Remove/RouteRemoveText.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Remove/RouteRemoveText.cs#MessageNothingToDoForSource -->
