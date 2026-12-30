---
open-forge:
  description: Accepted current public interface for moving one eligible unmanaged routed leaf or complete routed category
  responsibility: Define what `route move` accepts, changes, reports, rejects, and leaves unchanged
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Move, Interface, Mutation, Reference, Safety, CurrentTruth]
---

# route move Interface Contract

`route move` moves one unmanaged routed file or category and updates its references.

Use the [Route rules](../_route.md#shared-rules) for [source selection](../_route.md#move-and-remove) and [final file checks](../_route.md#final-file-checks).

## Workspace Layout

Route Move moves eligible sources within the selected layout. Exact outside source and destination paths must belong to the same available registration. Its directory and its entrypoint are protected. Another file with an entrypoint name beside it is an ordinary page. An unlisted registration retains bounded maintenance without relisting. Short IDs keep their primary mapping, and native restrictions remain unchanged. Outside `SKILL.md` is ordinary Markdown. The command does not relocate the main root.

Move is one operation. The Framework defines routing, physical identity, overwrites and Markdown compatibility. Index defines generated navigation.

## Help

The purpose sentence is: Move one unmanaged routed file or category and update its references.

### Usage

```text
open-forge route move <source-reference> <destination-target> [options]
```

## Purpose And Operation Boundary

Move honors the [shared link scope](../../../shared-operation-contract.md#link-scope). Ignored authored links retain their exact bytes, including inside moved files. Entries naming the moved path or a descendant follow the move in the same expected-state and recovery plan.

For an outside move, readable foreign references establish impact without granting write authority. A required content rewrite outside the selected registration prevents the complete move unless existing authored link scope excludes it. [Comment links](#comment-links) are the exception, also in the Loader. All other Loader bytes and the registration remain unchanged. Existing link-scope settings may follow the move, while removal exclusions keep their literal coordinates.

`route move` moves one eligible ordinary unmanaged logical leaf or one eligible
ordinary unmanaged category to one exact destination. It preserves the selected
subject's authored meaning and complete relative layout, updates every affected
supported local Markdown reference whose existing destination would no longer
resolve to the same intended target after the move, and projects affected
generated navigation in the same operation.

A leaf includes its overwrite companion. A category includes the entire physical tree under its entrypoint.

The command is stateless and deterministic for unchanged workspace bytes and
explicit input. A successful move changes the old source identity into a new
destination identity. Repeating the same move with the consumed old source is
not a verified no-op: it produces the non-mutating exact source-not-found
`invalid-input` result. The operation creates no receipt, tombstone, journal, saved plan, or
history used to manufacture provenance.

## Syntax

```text
open-forge route move <source-reference> <destination-target>
  [--dry-run]
  [global flags]
```

The command path selects the move operation. It requires exactly one source reference and exactly one destination target.

Omitting the source or destination still selects `route move` and produces its
typed `invalid-input` result without workspace mutation. Supplying a third positional
operand is different: the shared shell parser rejects that unmatched input as
`cli.parser.invalid` before Route Move binding, workspace selection, or domain
execution. That shell-owned
failure returns exit `4`, writes no stdout, writes a parser diagnostic to stderr,
and produces no Route Move result, status, finding, or `Next:` envelope. The
diagnostic wording is not part of this command contract.

The command has no `--force`, `--automatic`, `--yes`, `--apply`, `--all`,
`--batch`, `--recursive`, root move mode, alias, saved plan, receipt, or generic
mutation dispatcher. It has no operand-free wizard because the primary subject
cannot be safely selected by enumeration. JSON and other non-interactive use
therefore use the same explicit two-operand request and never prompt.

## Operands And Repetition

| Operand                | Role                                                                        | Accepted value                                                                                              | Omission and repetition                   |
| ---------------------- | --------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- | ----------------------------------------- |
| `<source-reference>`   | Select one existing eligible logical leaf or recognized category entrypoint | One shared automatic source ID or exact `./<workspace-path>` path, narrowed by this command's subject rules | Required. exactly one source subject      |
| `<destination-target>` | Select one exact new leaf target or category entrypoint target              | One exact filesystem target or accepted logical leaf ID for a leaf, or an exact category entrypoint path    | Required; exactly one destination subject |

The destination target is not a source reference. A leaf destination may be an
exact workspace-relative filesystem path within the selected layout, preserving the
explicit path grammar, or an accepted logical leaf ID resolved by the canonical
route rules. For example, `guidance/team/moved-note` maps to
`.agents/guidance/team/moved-note.md`. A logical leaf ID has no `.agents/`
prefix or `.md` suffix, uses slash-separated route segments, and contains no
`.` or `..` segment. Category destinations remain exact filesystem
entrypoint paths; the logical leaf form never invents a category or route.
The parent route must already exist after canonicalization. The destination
does not use a directory operand, a fuzzy target, an automatic destination
inferred from a name, or a target outside the selected workspace. The parser
and physical-identity realization follow the accepted [CLI
Architecture](../../../architecture.md); the exact subject and destination
meaning remain this contract's public boundary.

Ordinary `--help` and `--version` invocations retain their successful shared
terminal short-circuits. Unmatched positional input, unknown symbols, and other
shell-invalid input remain terminal failures under the shared parser policy;
terminal flags do not turn that input into a Route Move result.

Keep the actual compatibility entrypoint filename unless the exact destination requires another allowed entrypoint path.

## Eligible Leaf

An eligible leaf is one ordinary routed Markdown logical source below an existing
valid entrypoint. Its base file and valid adjacent overwrite companion are one
logical subject and move together, preserving base-first layering and adjacency.

The selected leaf is not eligible when it is any of the following:

- an entrypoint, the Loader, or the main root.
- a routed native source such as `SKILL.md`, a non-Markdown resource, or an
  unsupported source kind;
- an orphan or ambiguous overwrite companion;
- a source with any trusted Framework or Extension lifecycle ownership claim;
- a source whose identity, route, containment, collision, or recovery boundary
  cannot be established completely; or
- a source that would create a destination collision, alias, self-move, or
  unsafe containment relationship.

The command does not adopt an existing file, release lifecycle ownership, repair
route meaning, or reinterpret a generated entry as an authored source.

## Eligible Category

An eligible category is selected through one recognized entrypoint. It is eligible only when every item in the [category inventory](../_route.md#category-inventory) passes its checks and is unmanaged. Keep the relative layout of every item. Don't merge independent logical sources or create a second route root.

## Positive Unmanaged Proof

The command reads Framework and Extension ownership from the forgiving
`.agents/open-forge.lock.json` reader. A complete interpretable inventory must
establish that none of the selected logical sources or resources is claimed
before a mutation plan can form. Both whole-file and region receipts protect
their hosts, including portable case aliases. One claim protects the whole
selected category; the operation never skips a claimed member.

Missing, unreadable or uninterpretable ownership does not infer unmanaged state.
It produces `ownership-unavailable` with complete informational status, no plan
or effects, and ownership shown as not-established. The summary explicitly says
that no route changed. Schema/release metadata and stale content hashes are not
gates. Actual ownership, physical safety, route and reference conflicts remain
blocking boundaries. The exact lock expectation is revalidated before and after
mutation. No legacy record is read, migrated or deleted; these commands neither
adopt current content nor release or rewrite ownership.

Path names, routing tags, generated lines, matching bytes and prior command
results cannot independently establish unmanaged status. Framework-aware Route
Init's region receipts remain positive ownership even in a user-authored host.

## Destination Target

The destination kind must match the selected subject:

- A leaf destination is one exact ordinary routed Markdown file target below an
  existing valid parent route, expressed either as an explicit filesystem path
  or as an accepted logical leaf ID that canonicalizes to that path. Its base
  path must be unoccupied, and an existing file, directory, entrypoint, native
  source, overwrite companion, alias, or unsupported resource at that target
  blocks the move.
- A category destination is one exact destination entrypoint path inside a new
  category folder whose parent is an existing valid route. For example, with
  existing parent route `.agents/archive/_archive.md`, destination
  `.agents/archive/guides/_guides.md` identifies new category folder
  `.agents/archive/guides/` and its root entrypoint. Every descendant keeps its
  relative layout below that root. The destination root and its complete
  contained layout must be unoccupied except for paths created by this one move
  plan.

The existing parent route must already be valid and have exactly one recognized
entrypoint. The command canonicalizes an accepted logical leaf ID before these
parent, occupancy, and safety checks. It does not initialize an implicit parent
chain, create a missing parent route, or infer a destination from a familiar
slug. A category root folder may be created as the direct move effect, but no
missing ancestor route is initialized as a side effect.

The command rejects:

- a self-move or a destination that is already the selected source identity;
- a destination inside the selected category source tree;
- lexical or physical aliases, path escapes, or unsafe containment;
- an existing destination, orphan companion, route-identity collision, or
  overwrite conflict;
- a destination whose source kind does not match the selected leaf or category;
  and
- a destination whose parent route or required generated boundary is missing,
  malformed, duplicate, nested, reversed, or otherwise ambiguous.

The operation never silently replaces a destination. It does not normalize a
compatibility filename, merge an overwrite into a base, or use current generated
lines as proof that the destination is free.

## Complete Reference Pass

Use the [workspace scan](../_route.md#reference-coverage) to find links that need a rewrite.

For every exact supported, resolvable local authored reference, the operation
rewrites the destination only when the existing destination would no longer
resolve to the same intended target after the move. The complete rewrite
boundary includes:

- references from outside the moved subject to the moved leaf, category member,
  or resource;
- references from the moved subject to a target outside the moved subject, when
  the source location changes the authored destination needed to reach that
  target; and
- references within the moved subject when the source or target relative layout
  changes and the existing destination would no longer identify the same target.

References between moved items that remain valid under the preserved relative
layout are not rewritten. The operation does not rewrite external URLs, semantic
or fuzzy matches, generated lines as authored prose, or unsupported reference
forms.

Each rewrite preserves the authored label, fragment, valid encoding, surrounding
prose, and unrelated bytes. A local target outside the primary content locations remains eligible
when it is a supported target physically contained by the selected workspace.
The command does not turn such a target into an Open Forge source ID.

The catalogue must be completely enumerated and inspected. If a supported
Markdown source cannot be inspected completely, or a potentially applicable
reference is unsupported or ambiguous, the result is `incomplete` and no write
begins. An unsafe path, physical alias, or containment boundary is `blocked`.
The command never silently leaves a supported reference stale.

### Comment Links

A [comment link](../../shared/source-references/interface.md#comment-links) to a moved item follows it in every file, code included. Move replaces only the path. The marker, fragment, explanation and every other byte stay. The path keeps its author's form: one that starts at the repository root still does, and a `./` or `../` path gets a new relative path. A new path stays readable when its ASCII characters are only letters, digits and `/`, `.`, `_`, `-`, `+` or `@`. Any other path is percent-encoded, as Repair writes it, so it can't end the comment or a quoted text around it.

The marker asks Open Forge to keep this path right, so Move also updates comment links outside the selected registration, in the Loader too. It changes nothing else there. A line that only looks like a comment gets its new path as well, and the preview lists every line that Move would change.

## Generated Navigation

Move projects generated navigation against the hypothetical post-move workspace
through the accepted [Index Behavior Contract](../../index-candidate/behavior.md).
It includes the old and new exposing parent projections and includes the Loader
projection when the moved subject is a Loader-exposed category. Any other
generated region is included only when its direct-child projection changes under
the moved topology.

Generated effects and authored reference rewrites are part of the same move plan.
The result reports them together, and final verification checks the complete
post-move projection rather than treating navigation as a later cleanup step.

Outside authored Entries retain labels, metadata, conditions, duplicates and
order. Only required destinations and containing-source coordinates follow the
move. A row that reaches a routed child of its catalogue is generated, as in
any entrypoint, and follows that child's current metadata. Row and
generated-body changes compose from one original snapshot into one effect,
with no stale source destination or duplicate synthetic row.

## Planning And Effects

Move follows one complete typed mutation flow:

```text
validated source and destination
  -> complete leaf or category inventory
  -> trusted unmanaged proof
  -> complete reference catalogue and intended rewrites
  -> post-move route and generated projection
  -> one ordered complete mutation plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
```

The plan includes every selected source/resource path, destination path,
reference-source replacement, affected generated region, expected state,
verification condition, and recovery requirement.

## Dry Run And Apply

Use `--dry-run` to see the [complete preview](../_route.md#structural-previews) without writing.

Omitting `--dry-run` selects application. The command path and the exact source
and destination subjects are sufficient consent in human, JSON, and other
non-interactive use. The command does not prompt for a second confirmation and
does not accept `--yes`.

The explicit consent covers only the selected leaf or complete category, its
exact destination, supported reference rewrites, and generated projections in
the complete plan. It does not grant ownership, lifecycle, collision,
containment, heading-repair, or recovery bypass authority.

Application checks every existing path the plan could change or remove against current workspace facts. See [application and recovery](behavior.md#application-authority-and-recovery-bundle) for preparation and repeat attempts.

## Human Output

Route move does not ask for confirmation and has no --automatic flag. The complete reference pass is planned before any effect.

`minimal`, leaf with rewritten links:

```text
Moved memory/emerging/ideas/pricing/tiers to .agents/memory/emerging/ideas/pricing/tier-options.md
  .agents/memory/emerging/ideas/pricing/_pricing.md  Entries updated
  Updated 2 links that pointed to the old path:
    .agents/maps/_maps.md:12:3
    .agents/guidance/team.md:40:5
```

`minimal`, category:

```text
Moved the route memory/projects/alpha to .agents/memory/archived/alpha  (6 files)
  .agents/memory/projects/alpha/_alpha.md        -> .agents/memory/archived/alpha/_alpha.md
  .agents/memory/projects/alpha/plan.md          -> .agents/memory/archived/alpha/plan.md
  ...
  .agents/memory/archived/_archived.md  Entries updated
  .agents/memory/projects/_projects.md  Entries updated
  Updated 1 link that pointed to the old paths:
    .agents/maps/_maps.md:20:3
```

`standard` adds `Workspace:` and per rewritten link `<old destination> ->
<new destination>`, plus the overwrite file rows when a pair moved. A dry run
uses `Entries would be updated` and `Would update <N> links that point to the
old path:`. A failed or blocked move lists only completed rewrites under
`Updated`, then `Could not confirm the update of <N> links:` and
`Did not update <N> links that still point to the old path:` for the rest.

`full` adds hashes per effect and the reference scan summary (`28 files
scanned`).

## Structured Output

`command` is `route move`.

| Level    | `data`                                                                                                                                                 |
| -------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| minimal  | `{ mode, subject: "file" \| "route", source { id, path }, destination { id, path }, moved: [ { from, to } ], rewrittenLinks: [ { path, location } ] }` |
| standard | + per link `from`, `to` destinations, `overwrite { from, to }`                                                                                         |
| full     | + per effect `before`, `after`, `scan { filesScanned, occurrences }`                                                                                   |

For a logical leaf request, `destination.id` retains the accepted logical ID
and `destination.path` reports its canonical physical Markdown path. Human
output likewise reports the canonical destination path. An explicit filesystem
request still goes through the same canonical route and safety checks.

## Semantic Results

| Status                  | When                                                                             | Headline                                                      | Exit | Stream |
| ----------------------- | -------------------------------------------------------------------------------- | ------------------------------------------------------------- | ---: | ------ |
| completed               | leaf moved                                                                       | `Moved <id> to <new path>`                                    |    0 | stdout |
| completed               | category moved                                                                   | `Moved the route <id> to <new folder>  (<N> files)`           |    0 | stdout |
| completed (dry run)     | planned                                                                          | `Would move <id> to <new path>`                               |    0 | stdout |
| completed-with-warnings | recovery bundle retained, or a file could not be read for comment links          | + family row                                                  |    2 | stdout |
| incomplete              | catalogue, reference scan or record unreadable                                   | `<id> could not be moved: <limitation>. Nothing was changed.` |    3 | stdout |
| invalid-input           | bad source or destination, self move, destination inside source, consumed source | `Cannot move <ref>: <problem>.`                               |    4 | stderr |
| blocked                 | destination exists, managed source, unsafe, lock                                 | `Cannot move <id>: <reason>.`                                 |    5 | stderr |
| failed                  | after effects                                                                    | `Route move stopped after <n> of <m> changes.`                |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                         | `Route move was cancelled. Nothing was changed.`              |  130 | stderr |

### Current merged behavior and open questions

This command's identity-collision finding is error in the command catalogue but
warning in the shared finding table. The existing error severity was preserved.
Maintainer decision remains open.

The reference-unsafe catalogue requires file:line:column, but the result carries
no coordinates and renders only the path. Maintainer decision remains open.
The reference-scan-incomplete next action also includes internal wording in the
native result although the catalogue gives open-forge doctor alone. Maintainer
decision remains open.

The native path emits the ordinary move or would-move headline plus a warning
row for ownership-unavailable; the retired renderer had a dedicated no-op
headline. Maintainer decision remains open.

## Errors And Boundaries

The finding catalogue is:

| Code                                     | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                       | Next                                |
| ---------------------------------------- | -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------- |
| route-move.invalid-input                 | error    | invalid-input                 |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.invalid-source                | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.invalid-source`).                | `open-forge route list --depth=all` |
| route-move.source-not-found              | error    | unknown-source                | (also the repeated-move case)                                                                                                                                                                                                                                                                                                                                 |                                     |
| route-move.invalid-subject               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.invalid-subject`).               | none                                |
| route-move.invalid-destination           | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.invalid-destination`).           | `open-forge route move --help`      |
| route-move.self-move                     | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.self-move`).                     | none                                |
| route-move.destination-inside-source     | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.destination-inside-source`).     | none                                |
| route-move.workspace-unavailable         | error    | workspace-unavailable         |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.workspace-unsafe              | error    | workspace-unsafe              |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.source-unsafe                 | error    | source-unsafe                 |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.destination-unsafe            | error    | target-unsafe                 |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.destination-occupied          | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.destination-occupied`).          | choose another destination          |
| route-move.destination-parent-missing    | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.destination-parent-missing`).    | `open-forge route init <id>`        |
| route-move.category-unsafe               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.category-unsafe`).               | none                                |
| route-move.route-ambiguous               | error    | route-ambiguous               |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.identity-collision            | error    | identity-collision            | (blocking when the new ID would collide; the prompt resolves source ambiguity)                                                                                                                                                                                                                                                                                |                                     |
| route-move.overwrite-ambiguous           | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.overwrite-ambiguous`).           | fix by hand                         |
| route-move.ownership-claimed             | error    | ownership-claimed             |                                                                                                                                                                                                                                                                                                                                                               | `open-forge update` / the Extension |
| route-move.reference-unsafe              | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.reference-unsafe`).              | fix by hand                         |
| route-move.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.ownership-unavailable         | warning  | lifecycle-unavailable         |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.inspection-incomplete         | warning  | inspection-incomplete         |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.category-inventory-incomplete | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.category-inventory-incomplete`). | `open-forge doctor`                 |
| route-move.reference-coverage-incomplete | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Move/Shared/Wording/RouteMoveWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-move.reference-coverage-incomplete`). | `open-forge doctor`                 |
| route-move.projection-incomplete         | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                        |                                     |
| route-move.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                              |                                     |
| route-move.file-skipped                  | warning  | local                         | `<file> could not be read, so its comment links were not checked.` As info: `<file> is larger than 5 MB, so its comment links were not checked.`                                                                                                                                                                                                              | `open-forge doctor` after a move    |
| route-move.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.target-changed-during-apply   | error    | target-changed-during-apply   |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                               |                                     |
| route-move.interrupted                   | error    | interrupted                   |                                                                                                                                                                                                                                                                                                                                                               |                                     |

For `recovery-conflict`, see [Route recovery and retries](../_route.md#recovery-and-retries).

Counts are:

`filesMoved`, `sectionsUpdated`, `linksRewritten`, `filesScanned`.

## Scenarios

`leaf-move`, `leaf-move-with-rewritten-links`, `category-move`, `dry-run`,
`destination-exists` (blocked), `destination-inside-source` (invalid),
`self-move` (invalid), `managed-source` (blocked), `source-not-found`,
`ambiguous-source-prompt`, `reference-scan-incomplete` (incomplete),
`file-skipped`, `lock-held`, `write-failed-partial`, `cancelled`.

Prompt rules from the catalogue:

Select when the source ID matches several files.

## Representative Transcripts

### completed

```text
Moved guidance/old guide to .agents/archive/new guide.md
Workspace: <workspace>
  .agents/archive/_archive.md  Entries updated
  .agents/guidance/_guidance.md  Entries updated
  Updated 5 links that pointed to the old path:
  .agents/guidance/topics/child.md:8:13
  .agents/guidance/topics/child.overwrite.md:1:35
  README.md:3:13
  README.md:5:23
  notes.md:3:11
```

### completed-with-warnings

```text
Moved guidance/old guide to .agents/guidance/new guide.md
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
guidance/old guide could not be moved: invalid.md could not be checked for links, so the move was not planned. Nothing was changed.
Workspace: <workspace>
  .agents/guidance/old guide.md -> .agents/guidance/new guide.md
Next: open-forge doctor
```

### invalid-input

```text
Cannot move missing: No source has the ID missing.
Workspace: <workspace>
  files scanned: the reference scan was not completed
```

### blocked

```text
Cannot move guidance/old guide: The source and the destination are the same.
Workspace: <workspace>
  files scanned: the reference scan was not completed
```

### failed

```text
Route move stopped after 5 of 9 changes.
Workspace: <workspace>
  Error  .agents/guidance/new guide.md  Write failed
         Writing .agents/guidance/new guide.md failed. Stopped after 5 of 9 changes. Recovery data: <recovery-bundle>.
  .agents/guidance/old guide.md -> .agents/guidance/new guide.md
  Entry updated in .agents/guidance/_guidance.md
  Rewrote 5 links that pointed at the old path:
  .agents/guidance/topics/child.md:8:13
  .agents/guidance/topics/child.overwrite.md:1:35
  README.md:3:13
  README.md:5:23
  notes.md:3:11
Next: open-forge route move "guidance/old guide" ".agents/guidance/new guide.md"
```

### cancelled

```text
Route move was cancelled. Nothing was changed.
Workspace: <workspace>
  Error  guidance/old guide  Route move was cancelled
         Route move was cancelled. Nothing was changed.
  files scanned: the reference scan was not completed
Next: open-forge route move "guidance/old guide" ".agents/guidance/new guide.md"
```

## Related Current Sources

- [route move Command Contract Set](_move.md)
- [route move Behavior Contract](behavior.md)
- [Route group entrypoint](../_route.md)
- [Route Update Interface Contract](../update/interface.md)
- [Route Create Interface Contract](../create/interface.md)
- [Route Init Interface Contract](../init/interface.md)
- [Route Inspect Interface Contract](../inspect/interface.md)
- [Route List Interface Contract](../list/interface.md)
- [CLI Architecture](../../../architecture.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [References Interface Contract](../../references-candidate/interface.md)
- [Doctor Interface Contract](../../doctor/interface.md)
- [Global CLI Flags](../../shared/global-flags/interface.md)
- [CLI Source References](../../shared/source-references/interface.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [CLI Command Contract Set — Interface Contract](../../../command-contract-set.md#interface-contract)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)

## Executable Wording References

CLI help syntax: [`route.move.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Move/RouteMoveText.cs).

<!-- @OpenForgeTextRef route.move.help.syntax -->
