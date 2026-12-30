---
open-forge:
  description: Accepted current public contract for creating one ordinary routed Markdown file with optional metadata and optional Template body content
  responsibility: Define what route create accepts, creates, reports, rejects, and leaves unchanged
  tags: [Memory, Crystallized, CLI, Release, Command, Interface, Route, Create, Template, Mutation, CurrentTruth]
---

# route create Interface Contract

`route create` creates one routed Markdown file below an existing root route.

See the [Route rules](../_route.md#shared-rules).

## Workspace Layout

Short target IDs map to the selected layout. Exact `./<workspace-path>` operands stay literal and must satisfy this command’s content boundary.

An exact destination may select an available registered outside boundary with an existing recognized anchor, including an unlisted route. One existing canonical or recognized compatibility entrypoint can supply that anchor. Preserve its filename and create no canonical sibling. Missing and ambiguous anchors remain blocked. A Loader row naming the missing canonical catalogue does not prevent Create when one recognized outside anchor exists. Preserve that row unchanged. Keep the chain inside that boundary and leave Loader membership unchanged. A missing outside anchor points to its exact canonical entrypoint in the Init continuation. Registration grants no package ownership or implicit package destination. Outside folder names add no primary category semantics.

## Status And Authority

The current [Template contract](../../../../framework/primitives/templates.md)
defines one-time instantiation and ownership transfer. The [canonical Markdown
syntax](../../../../framework/markdown/syntax.md)
defines destination metadata. The [routing model](../../../../framework/routing/model.md)
defines how the parent entrypoint exposes the created file.

### Architecture-constrained realization

Gate 5 requires the implementation to follow the [CLI Architecture](../../../architecture.md). This contract defines command-specific repetition, statuses and streams. No command option overrides another.

#### Implementation checks

- YAML and Markdown realization uses the Architecture's accepted source-
  generated YAML path and fixed Markdown pipeline while preserving the byte,
  compatibility, and canonical-syntax requirements below.
- Filesystem APIs, physical identity, symlink and junction behavior, case and
  Unicode rules, containment implementation, and test seams must satisfy the
  Architecture's BCL-first and real-filesystem boundary. Exact atomic-file
  mechanics follow the [Mutation And Recovery Technical
  Design](../../../technical-designs/mutation-and-recovery.md).
- Follow the same design for bundle names and collisions. Recheck expected state and keep unexpected concurrent edits. Follow the Architecture for the workspace lock and cross-platform concurrency.

## Help

The purpose sentence is: Create one routed Markdown file below an existing root route.

### Usage

```text
open-forge route create <file-target> [options]
```

## Shared Scaffolding

Route Create uses the same neutral entrypoint composition and intended-chain scaffolding as Route Init, Index and Repair. Its missing parents retain Route Create's draft defaults and its own creation policy. Index instead derives category metadata for manually created notes. [Forgiving Maintenance](../../../technical-designs/forgiving-maintenance.md) defines the shared mechanics without changing Route Create's syntax or effects.

## Purpose

`route create` creates one ordinary routed Markdown file inside an existing
recognized route root. Primary roots retain Loader recognition. Outside roots use their available registration and existing recognized anchor. Its final parent may already exist or may be a
missing intermediate folder within that root. It can create a metadata-only
source or copy the body of one explicit Template into the new destination.

The destination receives its own authored metadata and becomes independent. The
Template's frontmatter, route identity, ownership, and future changes never
transfer to it.

Given the same workspace bytes and explicit input, the command selects the same
target, produces the same intended file and generated navigation, and returns
the same semantic result. Repeating it against an identical existing result
returns a verified no-op.

## Syntax

```text
open-forge route create <file-target>
  [--description <text>]
  [--tag=<tag>]...
  [--apply-to <glob>]...
  [--responsibility <text>]
  [--template <template-reference>]
  [--dry-run]
  [global flags]
```

`--description`, `--responsibility`, `--tag`, and `--apply-to` define
destination metadata.
`--template` selects optional starting body content. `--dry-run` is the write-
policy preview.

The command has no implicit Template, Template machine-name registry, stdin
mode, content-value flag, `--yes`, `--force`, overwrite mode,
`--no-responsibility`, wizard, automatic mode, or alias.

## Operands

The file target is the required positional operand. Its complete accepted forms
are defined in [File Target](#file-target). It is not a directory operand or a
general external filesystem path.

## Flags

The command-specific flags have these public states and meanings:

- `--description <text>` is optional and defines destination `description` when
  supplied. Omission is valid and is reported as optional metadata missing.
- Repeated `--tag=<tag>` values optionally define destination `tags` in argument
  order. Omission is valid and is reported as optional metadata missing.
- Repeated `--apply-to <glob>` values optionally define the destination's
  `applyTo` patterns. Each occurrence supplies a comma-separated expression.
  Omission leaves the field absent and does not produce a missing-metadata
  warning.
- `--responsibility <text>` is optional and defines destination
  `responsibility` when its value is non-empty.
- `--template <template-reference>` is optional and selects starting body
  content from one existing routed Markdown Template.
- `--dry-run` selects the write-policy preview described in [Dry Run And
  Apply](#dry-run-and-apply).

Reject a second `--description`, `--responsibility` or `--template` even with the same value.

## File Target

A file target identifies one intended ordinary Markdown file through one of
these forms:

```text
<source-id>
.agents/<folders>/<filename>.md
./.agents/<folders>/<filename>.md
./docs/team/<filename>.md
```

For this operation, an ID maps to an ordinary Markdown path:

```text
open-forge route create memory/crystallized/decisions/cache-policy \
  --description "Why the cache policy was chosen" \
  --tag=Memory \
  --tag=Decision
```

The target path is:

```text
.agents/memory/crystallized/decisions/cache-policy.md
```

An exact path must name the same ordinary Markdown target shape. A directory,
Loader, canonical or compatibility entrypoint filename, overwrite companion,
native `SKILL.md`, or non-Markdown resource is invalid. An outside `SKILL.md` follows the ordinary Markdown classification and receives no native Skill metadata.

The shared [CLI Source References](../../shared/source-references/interface.md) contract defines
ID segments, exact path detection, quoting, containment, and result identity.
`route create` adds only the deterministic ordinary-file mapping above.

The final parent folder may already contain exactly one recognized entrypoint,
or it may need a canonical entrypoint within a chain below an existing
Loader-recognized primary root or registered outside anchor. Safely existing ordinary intermediate directories may
be reused. For missing route structure, the command creates only absent directories
and canonical entrypoints from the root toward the final parent. Each new
entrypoint uses its automatic ID heading, inherited Axioms, and generated
direct-child Entries. Existing recognized entrypoints retain their actual
filenames.

Within an outside route, the registration supplies the exact boundary and an unlisted anchor remains usable. Create keeps its existing required-anchor policy and creates only missing descendants below it. Restoring a missing anchor is a separate Init or Index operation. Target fields remain supplied-only and new entrypoints keep Create's draft policy, without Index metadata completion.

An unknown or unrecognized root is invalid input with process status 4 and never
advises `route init`. A missing Framework or other required existing boundary
retains the `route-create.parent-missing` boundary and its existing `route init`
next action.

An existing child entrypoint or another source with the same route identity
blocks creation. Exact path input can disambiguate source selection, but it
cannot authorize a structurally ambiguous route or create two direct children
that cannot retain distinct identities.

An orphan overwrite companion at the intended base path blocks. The command
does not adopt, delete, or reinterpret it.

## Destination Metadata

Use the workspace's form without changing the supplied fields or their grammar.

Scoped-form example:

```yaml
---
open-forge:
  description: Why the cache policy was chosen
  responsibility: Record the accepted choice and its durable rationale
  tags: [Memory, Decision]
  applyTo: ["src/**/*.cs", "tests/*.cs"]
---
```

Only explicitly supplied destination fields are written. An omitted description
or tag list is absent. The command never fabricates description, tags, or
responsibility or `applyTo` from a filename, parent, Template, Template body, or
another routed source. Metadata may be empty when no destination field is
supplied, including an empty mapping in scoped form.

Use the [metadata flags](../_route.md#metadata-flags) for descriptions, tag values and optional responsibility. A non-empty `--responsibility` adds the field.
There is no separate removal flag because the destination does not exist yet.

`applyTo` is written in the workspace's form as a quoted-string list with one
atomic pattern per entry. The [File Conditions
syntax](../../../../framework/markdown/syntax.md#file-conditions) defines
expressions, atomic patterns, and their validation. Duplicate normalized
patterns appear once in the authored list.

See [applicability errors](../_route.md#applicability-errors) for the cause when a path segment is empty.

The command validates syntax and supplied values. It does not inspect Template
placeholders or infer authoring quality. Semantic accuracy remains authored
responsibility. Omitting description or tags produces the
`route-create.optional-metadata` Attention2 warning after a successful create or
dry run; the warning alone is not a file or directory effect.

## Template Selection

`--template` accepts the automatic ID or exact `./<workspace-path>` path of one existing
routed Markdown Template:

```text
open-forge route create memory/crystallized/decisions/cache-policy \
  --template templates/memory/decision \
  --description "Why the cache policy was chosen" \
  --tag=Memory \
  --tag=Decision
```

The Template reference follows the shared existing-source grammar. A collision
requires exact-path disambiguation. JSON and non-interactive use never prompt.

The selected source must be ordinary routed Markdown whose base frontmatter
contains the exact canonical `Template` tag. The tag provides a deterministic
source classification for this operation. It does not create a Templates root
route, activate another primitive contract, or grant the source authority over
the destination. The selected source's loaded route and content still define
how the Template should be used.

An entrypoint, Loader, overwrite companion, or ordinary routed file without
that classification is invalid. A Template with an overwrite companion also
blocks because one-file instantiation has no accepted rule for collapsing two
authored layers into one body. Create or select a standalone Template with the
intended body instead. An orphan or ambiguous overwrite blocks for the same
operation.

The command copies Template body content after removing the Template source's
own frontmatter. It does not perform semantic placeholder substitution. Visible
Template prompts remain in the copied body; the command does not inspect them or
infer authoring quality from them.

Template frontmatter describes and classifies the Template source. None of it
becomes destination metadata. Supplied destination metadata has no precedence
relationship with Template metadata because the two sources answer different
questions; omitted destination metadata remains absent.

The copied body is starting content only. The result stores no Template
receipt, origin field, update relationship, or hidden ownership marker. Later
Template changes do not update the destination.

When `--template` is omitted, the destination contains only canonical
frontmatter and the canonical trailing line ending. A metadata-only routed file
is valid unless its selected route or component contract requires more content.
`route update --template` may later add a Template body while the file remains
frontmatter-only.

The [Framework Templates](../../../../framework/primitives/templates.md)
contract defines one-time instantiation, independent destination content, and
relinquished Template authority. This command keeps its Template selection and
body rules local; it does not create a route-family shared Template contract.

## Existing Target

The command never overwrites an existing target.

When the target exists, the command resolves the complete intended bytes from
the current explicit input:

- If the existing bytes and required generated navigation already match, return
  a verified no-op.
- If the existing target differs, block and direct the caller to `route update`
  or an explicit future replacement operation.
- If the existing path has an unsupported kind, unsafe identity, or ambiguous
  route relationship, block.

An existing identical file is not adopted as CLI-managed content. The no-op
states only that this creation request is already satisfied.

## Generated Navigation

The command plans generated `Entries` for the hypothetical post-create workspace
before any persistent effect. It updates the existing exposing parent when one
is present and creates canonical entrypoints for missing intermediate folders.
Every new entrypoint has its automatic-ID heading, inherited Axioms, and
generated direct-child Entries. A generated child entry reflects only the
child's actual identity and explicitly supplied metadata; it never fabricates
description, tags, or responsibility and never copies leaf metadata to an
ancestor.

Apply the [Route navigation rules](../_route.md#generated-navigation) to these changes.

Ambiguous Entries headings in an existing region, unsafe destinations, an unknown
root, or another projection blocker prevents creation before writes. The command does not create a file or route
chain that cannot be safely represented.

## Planning And Effects

The operation follows the accepted typed mutation flow:

```text
validated target, optional metadata, and optional Template
  -> parent route and Template facts
  -> missing-directory and entrypoint facts
  -> complete intended destination and generated-entry bytes
  -> complete ordered mutation plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
```

The report follows the [plan order](behavior.md#effects). One blocker prevents every effect.
The command has no partial-application or best-effort mode.

The command preserves every existing user-owned source outside planned bounded
generated interiors. It does not create a missing Loader root, format siblings,
adapt the Template semantically, change overwrite companions, or copy leaf
metadata to ancestors.

## Dry Run And Apply

With `--dry-run`, Create shows every planned new directory and canonical entrypoint, the
complete new file, generated-navigation effects, and every exact existing-file
diff, then writes nothing. A warning for omitted optional metadata creates no
effect; a no-op is reported only when no directory or file change is planned.

Omitting `--dry-run` selects application. The explicit command, target, supplied
metadata, and optional Template confirm creation of the planned directories,
entrypoints, destination, and replacement of only planned machine-owned
generated interiors. The command does not prompt and does not accept `--yes`.

Only replacements of existing generated regions need recovery payloads. See [Safety and recovery](behavior.md#safety-and-recovery) for collision checks and verification.

## Human Output

Route create is one non-interactive mutation: it does not ask for confirmation and has no --automatic flag.

`minimal`, created:

```text
Created .agents/memory/emerging/ideas/pricing/tiers.md  (memory/emerging/ideas/pricing/tiers)
  Listed in .agents/memory/emerging/ideas/pricing/_pricing.md
```

`minimal`, from a Template:

```text
Created .agents/memory/emerging/ideas/pricing/tiers.md  (memory/emerging/ideas/pricing/tiers)
  Body copied from the Template templates/memory/idea
  Listed in .agents/memory/emerging/ideas/pricing/_pricing.md
```

There is no pinned exact transcript for omitted optional metadata until runtime
evidence is accepted. The renderer reports the
`route-create.optional-metadata` warning finding and any supplied metadata; it
does not invent metadata values.

`standard` adds `Workspace:`, the supplied metadata fields, warning findings,
and the Template path.

`full` adds the new file's content verbatim under a `--- <path> (new file)
---` header and the before and after hashes of the parent's Entries section.

## Structured Output

`command` is `route create`.

| Level    | `data`                                                                                                                                                                 |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, target { id, path }, listedIn, template { id, path } \| null }`                                                                                               |
| standard | + `metadata { description, responsibility, tags }`. Omitted description and responsibility are `null`, tags remain an array, and `applyTo` appears only when supplied. |
| full     | + `content`, per section `before`, `after`, `verification`                                                                                                             |

## Semantic Results

| Status                  | When                                                     | Headline                                                              | Exit | Stream |
| ----------------------- | -------------------------------------------------------- | --------------------------------------------------------------------- | ---: | ------ |
| completed               | created with no optional-metadata finding                | `Created <path>  (<id>)`                                              |    0 | stdout |
| completed               | identical file already present with no finding           | `<path> already has the requested content. Nothing to do.`            |    0 | stdout |
| completed (dry run)     | planned with no optional-metadata finding                | `Would create <path>  (<id>)`                                         |    0 | stdout |
| completed-with-warnings | optional metadata omitted or recovery bundle retained    | + family row                                                          |    2 | stdout |
| incomplete              | template, parent or record unreadable                    | `The file could not be created: <limitation>. Nothing was changed.`   |    3 | stdout |
| invalid-input           | explicitly invalid supplied metadata, unknown/bad target | `Cannot create the routed file: <problem>.` (all problems in one run) |    4 | stderr |
| blocked                 | exists with different content, unsafe, ambiguous, lock   | `Cannot create <path>: <reason>.`                                     |    5 | stderr |
| failed                  | after effects                                            | `Route create stopped after <n> of <m> changes.`                      |    1 | stderr |
| cancelled               | Ctrl+C                                                   | `Route create was cancelled. Nothing was changed.`                    |  130 | stderr |

## Errors And Boundaries

The finding catalogue is:

| Code                                       | Severity | Family                        | Message                                                                                                                                                                                                                                                                                                                                                                                                                         | Next                                                                                   |
| ------------------------------------------ | -------- | ----------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------- |
| route-create.invalid-input                 | error    | invalid-input                 |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.invalid-target                | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.invalid-target`).                                                                            | `open-forge route create --help`                                                       |
| route-create.invalid-metadata              | error    | local                         | `--description is empty.` / `--tag <value> is empty.` / `--tag <value> is repeated.` / `--tag <value> is not a valid tag.` / an `--apply-to <glob>` pattern problem, joined with `and`. An empty path segment adds `Use docs/** to match files under docs/.` once                                                                                                                                                               | corrected command                                                                      |
| route-create.optional-metadata             | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Selection/RouteCreateReportSelector.cs): distinguish preview, verified creation, and already-current optional metadata.                                                                                                                                                                                          | `open-forge route update <target id>`; add an optional description or tag when useful. |
| route-create.invalid-template              | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.invalid-template`).                                                                          | `open-forge find --tag Template`                                                       |
| route-create.parent-missing                | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.parent-missing`); retained only for a missing Framework or other required existing boundary. | `open-forge route init <parent id>`                                                    |
| route-create.workspace-unavailable         | error    | workspace-unavailable         |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.workspace-unsafe              | error    | workspace-unsafe              |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.target-unsafe                 | error    | target-unsafe                 |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.target-content-differs        | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.target-content-differs`).                                                                    | `open-forge route update <id>`                                                         |
| route-create.route-ambiguous               | error    | route-ambiguous               |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.identity-collision            | error    | identity-collision            | (blocking: the new ID would collide)                                                                                                                                                                                                                                                                                                                                                                                            | choose another name                                                                    |
| route-create.metadata-unsafe               | error    | metadata-unsafe               |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.template-unsafe               | error    | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.template-unsafe`).                                                                           | none                                                                                   |
| route-create.generated-region-unsafe       | error    | generated-region-unsafe       |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.workspace-lock-unavailable    | error    | workspace-lock-unavailable    |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.target-changed                | error    | target-changed                |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.recovery-conflict             | error    | recovery-conflict             |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.inspection-incomplete         | warning  | inspection-incomplete         |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.metadata-incomplete           | warning  | metadata-incomplete           |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.projection-incomplete         | warning  | projection-unavailable        |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.template-unavailable          | warning  | local                         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Create/Shared/Wording/RouteCreateWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-create.template-unavailable`).                                                                      | none                                                                                   |
| route-create.recovery-unavailable          | warning  | recovery-unavailable          |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.recovery-history              | warning  | recovery-history              | Recovery data from an earlier run remains at {path}. It does not block this operation.                                                                                                                                                                                                                                                                                                                                          |                                                                                        |
| route-create.recovery-coverage-unavailable | warning  | recovery-coverage-unavailable | Recovery history at {path} could not be checked completely: {cause}. Current workspace validation still applies.                                                                                                                                                                                                                                                                                                                |                                                                                        |
| route-create.recovery-artifact-retained    | warning  | recovery-artifact-retained    |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.target-changed-during-apply   | error    | target-changed-during-apply   |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.write-failed                  | error    | write-failed                  |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.verification-failed           | error    | verification-failed           |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.recovery-failed               | error    | recovery-failed               |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.operation-failed              | error    | operation-failed              |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |
| route-create.interrupted                   | error    | interrupted                   |                                                                                                                                                                                                                                                                                                                                                                                                                                 |                                                                                        |

For `recovery-conflict`, see [Route recovery and retries](../_route.md#recovery-and-retries).

Counts are:

`filesCreated`, `sectionsUpdated`.

## Scenarios

`created`, `created-from-template`, `dry-run`, `already-matching` (no-op),
`missing-description`, `missing-tag`, `missing-both` (optional-metadata warnings),
`invalid-target`, `parent-missing`,
`exists-with-different-content` (blocked),
`template-unknown`, `lock-held`, `write-failed-partial`, `cancelled`.

## Representative Transcripts

### completed

```text
Created .agents/memory/project-alpha/overview.md  (memory/project-alpha/overview)
Workspace: <workspace>
  Listed in .agents/memory/project-alpha/_project-alpha.md
```

### completed-with-warnings

```text
Created .agents/memory/project-alpha/overview.md  (memory/project-alpha/overview)
  Warning  <recovery-bundle>  Recovery artifact retained
```

### incomplete

```text
The file could not be created: <limitation>. Nothing was changed.
```

### blocked

```text
Cannot create .agents/memory/project-alpha/overview.md: .agents/memory/project-alpha/overview.md already exists with different content.
Workspace: <workspace>
Add a description or tags when useful. See open-forge route update --help.
```

### failed

```text
Route create stopped after 1 of 2 changes.
Workspace: <workspace>
  Error  .agents/memory/project-alpha/_project-alpha.md  Write failed
         Writing .agents/memory/project-alpha/_project-alpha.md failed. Stopped after 1 of 2 changes. Recovery data: <recovery-bundle>.
  Created .agents/memory/project-alpha/overview.md
  .agents/memory/project-alpha/_project-alpha.md  not started
Next: open-forge route create memory/project-alpha/overview --description "Overview" --tag CurrentTruth
```

### cancelled

```text
Route create was cancelled. Nothing was changed.
Workspace: <workspace>
  Error  memory/project-alpha/overview  Route create was cancelled
         Route create was cancelled. Nothing was changed.
         open-forge route create
```

For an existing target that differs, the next action opens Route Update help. It
does not invent metadata values for the user.

## Related Current Sources

- [route create Command Contract Set](_create.md)
- [Route Init Interface Contract](../init/interface.md)
- [Route Update Interface Contract](../update/interface.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [Global CLI Flags](../../shared/global-flags/interface.md)
- [CLI Source References](../../shared/source-references/interface.md)
- [CLI Architecture](../../../architecture.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Templates](../../../../framework/primitives/templates.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)
- [Canonical Markdown Syntax](../../../../framework/markdown/syntax.md)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [CLI Command Contract Set — Interface Contract](../../../command-contract-set.md#interface-contract)
- [CLI Contract Document Templates](../../../../../../../templates/cli/documents/_documents.md)
- [Behavior Contract](behavior.md)

## Executable Wording References

CLI help syntax: [`RouteCreateText.HelpSyntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateText.cs#HelpSyntax).

## Approved Journey Wording References

- [RouteCreateWording.cs](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#OptionalMetadataTitle -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#WouldCreateWithoutOptionalMetadata -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#CreatedWithoutOptionalMetadata -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#CurrentWithoutOptionalMetadata -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#OptionalMetadataMissing -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#AddOptionalDescriptionOrTag -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Route/Create/RouteCreateWording.cs#OptionalMetadataNext -->
