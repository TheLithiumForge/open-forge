---
open-forge:
  description: Accepted current public interface for patching one existing routed Markdown source and completing a protected Template body when eligible
  responsibility: Define what a caller may enter and observe from `route update` without selecting implementation technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Update, Interface, Metadata, Template, Mutation, CurrentTruth]
---

# route update Interface Contract

`route update` changes selected metadata or adds Template content to an eligible empty body.

See the [Route rules](../_route.md#shared-rules). Apply the [final file checks](../_route.md#final-file-checks) to the source and every generated navigation target.

## Workspace Layout

Metadata and Template selection work in both primary content locations and in an available registered outside route. Exact outside operands keep their `./path` identity, including for an unlisted registration. A file include grants no maintenance. Outside effects stay inside the selected boundary and preserve authored Loader rows. Short IDs retain their primary mapping.

## Status And Authority

The [CLI Architecture](../../../architecture.md) defines System.CommandLine binding, the fixed Markdig pipeline, source-generated serialization, BCL-first filesystem access, locking, recovery, testing, Native AOT, runtime and source layout. Gate 5 also checks the byte-preservation and compatibility requirements below.

The [canonical Markdown syntax](../../../../framework/markdown/syntax.md)
defines destination metadata. The [Template contract](../../../../framework/primitives/templates.md)
defines why copied starting content creates no continuing Template ownership.
The [Markdown compatibility boundary](../../../../framework/markdown/compatibility.md)
defines existing entrypoint filenames the command recognizes and preserves.

See the [Behavior](behavior.md) for patching, planning and verification.

## Help

The purpose sentence is: Change selected metadata or add Template content to an eligible empty body.

### Usage

```text
open-forge route update <source-reference> [options]
```

## Purpose

`route update` changes explicitly selected Open Forge metadata on one existing
routed Markdown source. It may also copy one Template body when the destination
contains valid frontmatter and no authored body.

The operation is a field patch, not whole-file replacement. Omitted metadata
fields remain unchanged. An existing authored body remains byte-for-byte
unchanged even when `--template` is supplied.

Given the same workspace bytes and explicit input, the command produces the same
intended source and generated navigation. Repeating a successful update against
that state returns verified byte-level no-op facts. A protected Template request
retains `completed-with-warnings` when its explicit body intent remains unapplied; all other
successful repeated updates are `completed` verified no-ops.

## Syntax

```text
open-forge route update <source-reference>
  [--description <text>]
  [--responsibility <text>]
  [--tag=<tag>]...
  [--apply-to <glob>]...
  [--clear-apply-to]
  [--template <template-reference>]
  [--dry-run]
  [global flags]
```

The shared [CLI Source References](../../shared/source-references/interface.md) contract defines
the existing source and Template reference grammar, exact paths, quoting,
collisions, and overwrite identity.

`--description`, `--responsibility`, and `--tag` patch destination metadata.
`--apply-to` replaces the destination's complete local `applyTo` list.
`--clear-apply-to` removes its local declarations. They are mutually exclusive.
`--template` selects optional starting body content. `--dry-run` is the
write-policy preview.

The `--apply-to` option description is:

`Replace the complete local applyTo list. Separate patterns with commas or repeat this option.`

At least one metadata operation (`--description`, `--responsibility`, `--tag`,
`--apply-to`, or `--clear-apply-to`) or `--template` is required. The command
has no whole-body value, implicit Template, Template machine-name registry,
wizard, automatic mode, `--no-responsibility`, `--yes`, `--force`, replacement
mode, alias, or other command-specific flag.

## Operands

`<source-reference>` is one required source operand. It uses one of the shared
reference forms:

```text
<source-id>
.agents/<path>
./.agents/<path>
./<workspace-path>
```

The prefix determines whether the value is an automatic source ID or an exact
workspace-relative path. The complete grammar, quoting, exact-match,
collision, containment, and overwrite rules remain in [CLI Source References](../../shared/source-references/interface.md).

## Flags

| Flag                              | Role                               | Value                                                                                                 | Omission                                              | Repetition and composition                                                                                                                                  |
| --------------------------------- | ---------------------------------- | ----------------------------------------------------------------------------------------------------- | ----------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--description <text>`            | Selection of destination metadata  | One description value; empty or whitespace-only is invalid                                            | The destination `description` remains unchanged       | Singleton. Any repetition is invalid, even when the repeated value is equal. No last-wins behavior.                                                         |
| `--responsibility <text>`         | Selection of destination metadata  | One responsibility value; whitespace-only is invalid; exact `""` removes the key                      | The destination `responsibility` remains unchanged    | Singleton. Any repetition is invalid, even when the repeated value is equal. No last-wins behavior.                                                         |
| `--tag=<tag>`                     | Selection of destination metadata  | One canonical tag without the `#` prefix                                                              | The destination tag list remains unchanged            | Repeatable. Supplied values replace the complete tag list in command-line order; duplicate exact tags and an empty supplied set are invalid.                |
| `--apply-to <glob>`               | Selection of destination metadata  | One workspace-relative glob expression                                                                | The destination's local declarations remain unchanged | Repeatable. Each occurrence is one expression. Atomic patterns are appended in first-seen order with duplicates removed. Conflicts with `--clear-apply-to`. |
| `--clear-apply-to`                | Selection of destination metadata  | Boolean flag with no value                                                                            | No local declaration is removed                       | Singleton. Conflicts with `--apply-to`. Removes only the target's local declarations.                                                                       |
| `--template <template-reference>` | Selection of starting body content | One automatic Template ID or exact `./<workspace-path>` path for an existing routed Markdown Template | No Template body is selected                          | Singleton. Any repetition is invalid, even when the repeated reference is equal. No last-wins behavior.                                                     |
| `--dry-run`                       | Write policy                       | Boolean flag with no value                                                                            | Application is selected                               | Repetition is accepted and idempotent; it does not add authority or precedence.                                                                             |

Reject a second `--description`, `--responsibility` or `--template` even with the same value. Repeating `--clear-apply-to` has no further effect. Repeated `--tag` values form one complete replacement list in argument order.

### Metadata flag effects

Each supplied metadata flag changes only its named destination field. The exact
patch rules are defined in [Metadata Patch](#metadata-patch).

### Applicability flag effects

`--apply-to` replaces the full local `applyTo` list on the target. Each
occurrence is one expression. The command parses each occurrence once, flattens
its atomic patterns, and retains their first-seen order while removing
duplicates. It does not replace or copy a condition from an ancestor.
`--clear-apply-to` removes local declarations only. Omitting both flags
preserves them. Supplying both is invalid.

For example, set or clear local patterns with:

```text
open-forge route update <source-reference> --apply-to "**/*.cs" --apply-to "tests/*.cs"
open-forge route update <source-reference> --clear-apply-to
```

Clearing local declarations leaves any ancestor condition unchanged.

### Template and write-policy effects

`--template` makes the body-completion decision in [Template Body Completion](#template-body-completion).
`--dry-run` uses the application boundaries in [Dry Run And Apply](#dry-run-and-apply).

## Target Source

The source reference must resolve to one existing routed Markdown base source.
It may identify an ordinary routed Markdown file or a recognized entrypoint.
The Loader, `SKILL.md`, a non-Markdown resource, a detached unsupported file,
and an orphan overwrite are invalid targets.

Selecting a valid base ID, base path, or overwrite path resolves the complete
logical source under the shared source-reference contract. `route update`
changes the base file only. It never changes the overwrite companion.

An existing canonical or compatibility entrypoint is updated in place. The
command does not rename it, create a canonical sibling, or treat compatibility
spelling as permission to migrate the route.

Canonical entrypoint authoring uses `_{folder-name}.md`. The new CLI recognizes
these existing compatibility entrypoint filenames in their containing-folder
context. See [entrypoint filenames](../../../../framework/markdown/compatibility.md#accepted-new-cli-entrypoint-filenames). For a README catalogue, edit existing metadata in place. If it has no Open Forge metadata, direct the reader to its line in the list that shows it, or to add frontmatter before requesting a metadata edit. When
exactly one recognized entrypoint exists, its automatic ID is the containing
folder ID, its actual filename is preserved, and generated navigation uses its
actual relative path. More than one recognized entrypoint makes the route
structurally ambiguous for this mutation.

The target must have safely parseable document boundaries. Existing Open Forge
metadata is edited where it was authored. Any explicit `open-forge` key reserves
scoped inspection and never falls back to root. Otherwise existing root Open
Forge fields select root metadata. Malformed or ambiguous metadata blocks writes.

When no Open Forge metadata exists, a request supplying a complete non-empty
description and at least one valid tag may create it in the workspace's form.
Route Update reads settings only for that creation, and plan revalidation
compares the settings observation. The existing canonical empty-map enrichment
also requires the complete description and tags. Responsibility follows the
existing set and exact-empty removal rules. Partial creation or enrichment is
invalid. Full intended-metadata validation remains in force.

The complete intended source must remain valid under the contract for its source
type. Updating an entrypoint therefore preserves or establishes the required
title, Axioms meaning, `Entries` section, and generated region under the
current [Routed Markdown Representation](../../../../framework/markdown/routes.md)
contract.

## Metadata Patch

Each supplied field replaces only that field in the destination's selected
metadata location:

- `--description <text>` replaces `description`.
- Repeated `--tag=<tag>` values replace the complete tag list in argument order.
- `--responsibility <text>` adds or replaces `responsibility`.
- `--responsibility ""` removes the `responsibility` key.
- `--apply-to <glob>` values replace the complete local `applyTo` list.
- `--clear-apply-to` removes the target's local `applyTo` declaration or
  declarations and leaves ancestor conditions unchanged.

See [applicability errors](../_route.md#applicability-errors) for the cause when a path segment is empty.

Omitted supported fields remain unchanged. There is no default description,
responsibility, or tag list.

Use the [metadata flags](../_route.md#metadata-flags) for the accepted descriptions, responsibilities and tags. `description` and tags cannot be removed because the source must
retain the metadata required for indexing.

`applyTo` accepts one quoted expression or a quoted-string list in flow or block
form, at the frontmatter root or in the scoped `open-forge` mapping. A scalar
string is parsed as one expression. Each list entry is one atomic pattern and is
not split at commas. Expressions and atomic patterns use the workspace-relative
grammar in the [route create Interface
Contract](../create/interface.md#destination-metadata). The command reads both
locations when present, including root `applyTo` when a scoped mapping exists.
Equivalent declarations compare the sets of atomic pattern texts and represent
one local set. A set operation
updates each existing declaration in place and preserves its location. A clear
removes every local declaration. Conflicting declarations are invalid and block
mutation. When no declaration exists and a set is requested, the command adds a
quoted list in the target's selected metadata location. Existing declarations
retain their locations, including equivalent dual declarations. Empty strings,
empty lists, nulls, and
non-string values are invalid. The existing complete-metadata prerequisite
remains in force.

An actual applicability change appears in the existing `changes` array as field
`applyTo`, with normalized local patterns before and after the operation. A
clear has no after declaration. No standalone result field is added.

For metadata creation and empty-map enrichment, the accepted patch is a bounded
exact-span insertion of the complete supplied description and tag list, plus
responsibility when supplied. It preserves unrelated YAML, unsupported fields,
the Markdown body, line endings, and encoding. It does not reserialize the
whole document or permit arbitrary non-empty flow mappings, aliases, duplicate
ownership maps, or other ambiguous layouts. Partial enrichment is not a new
general update mode: a request that does not supply the complete description and
tag set is rejected, and all existing required-metadata validation remains.

The command preserves unrelated top-level frontmatter and unsupported scoped
metadata when it can do so safely. It never deletes or reinterprets an unknown
field merely because the current canonical writer would not create it. If safe
preservation cannot be established, the update blocks. Block-mapping updates,
metadata creation, and canonical empty-map enrichment use the accepted parser
and canonical field emitter with bounded exact-span patches. None rewrites the whole
document. All command-local mechanics
must be proven at Gate 5.

The command validates field syntax and presence. It does not derive, summarize,
correct, or judge semantic values from filenames, bodies, Templates, generated
entries, or overwrite companions. A later `doctor` operation may report
meaning-quality diagnostics separately.

## Template Body Completion

`--template` takes the automatic ID or exact `./<workspace-path>` path of one existing routed Markdown Template. Follow [Template selection](../create/interface.md#template-selection) for classification, collisions, overwrite checks and the body to copy. Copy only the body, without placeholder substitution or a record of its origin.

Template frontmatter never changes destination metadata. Only explicit metadata
flags patch the destination.

The target body is the bytes after its frontmatter closing delimiter:

- When it contains only whitespace, the command replaces that whitespace with
  the Template body using canonical frontmatter-to-body separation.
- When it contains any authored non-whitespace byte, the command preserves the
  complete body byte-for-byte and does not apply the Template body.

This rule does not compare headings or attempt to decide whether existing prose
is finished. Any authored body is enough to protect it.

Metadata patches still apply when an authored body prevents Template copying. If
`--template` is supplied, the target has authored non-whitespace body content, and
all required facts and safety conditions are complete, the result is the one
finite `completed-with-warnings` condition. Metadata and generated-navigation effects still
apply when requested, and the command safely previews or applies and verifies
those effects. The authored body remains byte-for-byte unchanged.

When `--template` is the only requested input and the target body already has
authored content, the result retains verified byte-level no-op and effect facts
and explains why the Template body was not applied, but its semantic status is
`completed-with-warnings` because the explicit Template intent remains unapplied. Dry-run has
the same status and observation. It is not a failure and does not claim that the
existing body matches the Template. Invalid Template input, a Template overwrite
companion, a malformed or unsafe target, an unavailable or mismatched recovery
bundle, or an invalid
generated boundary keeps its existing `invalid-input`, `blocked`, or `failed` result;
none becomes `completed-with-warnings`. Other successful changes and no-ops are `completed`.

For an entrypoint target with a frontmatter-only body, the selected Template
body must produce a complete valid entrypoint representation after insertion.
For an ordinary routed file, it must produce valid Markdown under the selected
route's applicable contracts. A Template that cannot produce a valid intended
target blocks before writes.

The copied body becomes independently maintained destination content. Later
Template changes never update it. The destination stores no continuing Template
receipt, origin field, update relationship, or hidden ownership marker.

## Body And Generated Preservation

When the target already has an authored body, every body byte remains unchanged.
This includes titles, prose, links, whitespace, line endings, generated section headings,
and generated interiors in the target itself.

Generated navigation may still change in a different bounded region:

- Changing a source description, tags, or `applyTo` updates its exposing
  parent's generated entry.
- Completing a frontmatter-only entrypoint from a valid Template may establish
  its own generated region and update its exposing parent.
- Responsibility-only and ordinary-body-only changes do not affect generated
  entry text.

Apply the [Route navigation rules](../_route.md#generated-navigation) to these changes.

If a required generated ownership boundary, sibling projection, or route
relationship is ambiguous, the complete update blocks before writes. The command
does not apply metadata first and leave navigation stale.

## Existing State And No-Ops

The planner compares the complete intended target and automatic generated effects
with current bytes.

- A supplied field already holding the exact intended value is unchanged.
- Removing an already absent responsibility is unchanged.
- An `applyTo` set already equal to the normalized local set and a clear with no
  local declaration are verified no-ops. Neither rewrites bytes.
- A supplied Template body is protected rather than compared or recopied when
  authored target content is present.
- An unchanged generated projection creates no effect.

A request whose complete intended state already exists returns a verified no-op,
and the command never rewrites unchanged bytes merely to normalize formatting or
timestamps. The one exception to the ordinary `completed` semantic result is a
supplied Template intentionally protected by authored body content: its
byte-level no-op or effect facts remain verified, but its semantic status is
`completed-with-warnings` as defined under [Semantic Results](#semantic-results).

## Planning And Effects

The operation follows the accepted typed mutation flow:

```text
validated target, field patch, and optional Template
  -> current target, route, and Template facts
  -> complete intended destination bytes
  -> generated-navigation projection
  -> complete ordered mutation plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
```

The plan contains at most one destination replacement plus the
dependency-minimal generated-navigation replacements required by the metadata or
route representation change. Compatible changes to the same physical file
coalesce into one exact replacement.

One blocker prevents every effect. The command has no partial-application or
best-effort mode. It preserves siblings, overwrite companions, authored body
content, compatibility filenames, and bytes outside planned generated interiors.

## Dry Run And Apply

`--dry-run` and application use the same normalized request, target and Template
facts, intended bytes, generated projection, planner, expected-state facts,
preflight, and semantic status. Dry-run shows every exact intended destination
and generated effect, including the full effect evidence for metadata changes
and the body-protection observation, then writes nothing.

Omitting `--dry-run` selects application. The explicit target and patch flags
confirm only the described field changes, eligible Template body changes, and
generated region changes. The command does not prompt and does not accept
`--yes`.

An update checks only the paths the complete plan would replace. See [Safety and recovery](behavior.md#safety-and-recovery) for revalidation and verification.

When the one protected-Template completed-with-warnings condition applies, application still
completes and verifies every requested metadata and generated-navigation effect.
When no replacement effect is needed, it retains the verified byte-level no-op
facts without preparing a bundle. An unexpected failure after a write is
`failed`, not `completed-with-warnings`.

If recovery deletion returns `Failed` with a confirmed `Retained` artifact and the Template body is protected, keep the Template-protection facts in the report. Give only the cleanup action.

## Human Output

Route update is non-interactive; it does not ask for confirmation and has no --automatic flag.

`minimal`:

```text
Updated memory/emerging/ideas/pricing/tiers
  description: "Pricing tier options" -> "Pricing tiers and their tradeoffs"
  tags: #Idea -> #Idea #Pricing
  .agents/memory/emerging/ideas/pricing/tiers.md  metadata updated
  .agents/memory/emerging/ideas/pricing/_pricing.md  Entries updated
```

`minimal`, responsibility removed: `  responsibility: "Define the tiers" -> (removed)`.

`minimal`, Template protected:

```text
Updated memory/emerging/ideas/pricing/tiers, but the Template body was not copied.
  description: "Pricing tier options" -> "Pricing tiers and their tradeoffs"
  The file already has content, which was kept. The Template templates/memory/idea was not copied.
```

Each routed file row names its change: `metadata updated`, `Template body
added`, or `metadata updated and Template body added`, with preview forms such
as `metadata would be updated` in a dry run. Failure and not-started outcomes
keep their failure wording. `standard` adds `Workspace:`, the path and the
Template path when used.

`full` adds the before and after hashes and the full frontmatter before and
after.

## Structured Output

`command` is `route update`.

| Level    | `data`                                                                                                                                                                            |
| -------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, target { id, path }, changes: [ { field, before, after } ], template { id, path, applied } \| null, listedIn }`. Applicability changes use the existing `changes` array. |
| standard | same                                                                                                                                                                              |
| full     | + `frontmatterBefore`, `frontmatterAfter`, per effect `before`, `after`                                                                                                           |

The shared schema-3 envelope and command-local `data` shape are unchanged.
Applicability results use the existing `changes` array.

## Semantic Results

| Status                  | When                                          | Headline                                                        | Exit | Stream |
| ----------------------- | --------------------------------------------- | --------------------------------------------------------------- | ---: | ------ |
| completed               | fields changed                                | `Updated <id>`                                                  |    0 | stdout |
| completed               | already at the requested values               | `<id> already has these values. Nothing to do.`                 |    0 | stdout |
| completed (dry run)     | planned                                       | `Would update <id>`                                             |    0 | stdout |
| completed-with-warnings | Template body not copied (file has content)   | `Updated <id>, but the Template body was not copied.`           |    2 | stdout |
| completed-with-warnings | recovery bundle retained                      | + family row                                                    |    2 | stdout |
| incomplete              | source or Template unreadable                 | `<id> could not be updated: <limitation>. Nothing was changed.` |    3 | stdout |
| invalid-input           | no patch, bad value, bad Template, bad target | `Cannot update <id>: <problem>.`                                |    4 | stderr |
| blocked                 | unsafe frontmatter, ambiguity, lock           | `Cannot update <id>: <reason>.`                                 |    5 | stderr |
| failed                  | after effects                                 | `Route update stopped after <n> of <m> changes.`                |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                      | `Route update was cancelled. Nothing was changed.`              |  130 | stderr |

## Errors And Boundaries

The finding catalogue is:

| Code                                       | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                            | Next                                |
| ------------------------------------------ | -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ----------------------------------- |
| route-update.invalid-input                 | error    | invalid-input                 |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.invalid-target                | error    | unknown-source                | `<ref> is not a routed source that can be updated.` when known but ineligible                                                                                                                                                                                                                                                                                      | `open-forge route list --depth=all` |
| route-update.invalid-patch                 | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.invalid-patch`).                | corrected command                   |
| route-update.invalid-template              | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.invalid-template`).             | `open-forge find --tag Template`    |
| route-update.workspace-unavailable         | error    | workspace-unavailable         |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.workspace-unsafe              | error    | workspace-unsafe              |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.target-unsafe                 | error    | target-unsafe                 |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.route-ambiguous               | error    | route-ambiguous               |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.identity-collision            | error    | identity-collision            | (the prompt resolves it in a terminal)                                                                                                                                                                                                                                                                                                                             |                                     |
| route-update.frontmatter-unsafe            | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.frontmatter-unsafe`).           | fix by hand                         |
| route-update.metadata-preservation-unsafe  | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.metadata-preservation-unsafe`). | fix by hand                         |
| route-update.template-unsafe               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.template-unsafe`).              | none                                |
| route-update.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.template-body-protected       | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.template-body-protected`).      | none                                |
| route-update.inspection-incomplete         | warning  | inspection-incomplete         |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.projection-incomplete         | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.template-unavailable          | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Update/Shared/Wording/RouteUpdateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-update.template-unavailable`).         | none                                |
| route-update.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                             |                                     |
| route-update.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                   |                                     |
| route-update.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.target-changed-during-apply   | error    | target-changed-during-apply   |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                    |                                     |
| route-update.interrupted                   | error    | interrupted                   |                                                                                                                                                                                                                                                                                                                                                                    |                                     |

For `recovery-conflict`, see [Route recovery and retries](../_route.md#recovery-and-retries).

Counts are:

`fieldsChanged`, `sectionsUpdated`.

## Scenarios

`description-changed`, `tags-replaced`, `responsibility-removed`,
`template-applied`, `template-body-protected` (warnings), `no-change`,
`dry-run`, `no-patch` (invalid), `unknown-source`, `ambiguous-id-prompt`,
`lock-held`, `write-failed-partial`, `cancelled`.

Prompt rules from the catalogue:

Select when the ID matches several files (see 04).

## Representative Transcripts

### completed

```text
Updated memory/project-alpha/overview
Workspace: <workspace>
  description: "Before overview" -> "After overview"
  Entry updated in .agents/memory/project-alpha/_project-alpha.md
```

### completed-with-warnings

```text
Updated memory/project-alpha/overview, but the Template body was not copied.
Workspace: <workspace>
  description: "Before overview" -> "After overview"
  The file already has content, which was kept. The Template templates/route was not copied.
  Entry updated in .agents/memory/project-alpha/_project-alpha.md
```

### incomplete

```text
memory/project-alpha/overview could not be updated: <limitation>. Nothing was changed.
```

### invalid-input

```text
Cannot update memory/project-alpha/overview: Nothing to update: pass --description, --responsibility, --tag or --template.
Next: open-forge route update --help
```

### blocked

```text
Cannot update docs/guide: docs/guide could match more than one route.
Workspace: <workspace>
Next: open-forge route list --depth=all
```

### failed

```text
Route update stopped after 1 of 2 changes.
Workspace: <workspace>
  description: "Before overview" -> "After overview"
Next: open-forge route update memory/project-alpha/overview --description "After overview"
```

### cancelled

```text
Route update was cancelled. Nothing was changed.
Workspace: <workspace>
Next: open-forge route update memory/project-alpha/overview --description "After overview"
```

## Related Current Sources

- [route update Behavior Contract](behavior.md)
- [route update Command Contract Set](_update.md)
- [Global CLI Flags](../../shared/global-flags/interface.md)
- [CLI Source References](../../shared/source-references/interface.md)
- [Context Interface Contract](../../context/interface.md)
- [Status Interface Contract](../../status/interface.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [Route Init Interface Contract](../init/interface.md)
- [Route Create Interface Contract](../create/interface.md)
- [CLI Architecture](../../../architecture.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [CLI Command Contract Set — Interface Contract](../../../command-contract-set.md#interface-contract)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [CLI Contract Document Templates](../../../../../../../templates/cli/documents/_documents.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)
- [Canonical Markdown Syntax](../../../../framework/markdown/syntax.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Loading And Refreshing Context](../../../../framework/routing/loading.md)
- [Route Scope And Inheritance](../../../../framework/routing/scope.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Templates](../../../../framework/primitives/templates.md)

## Executable Wording References

CLI help syntax: [`route.update.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Update/RouteUpdateText.cs).

<!-- @OpenForgeTextRef route.update.help.syntax -->
