---
open-forge:
  description: Current public interface and observable result for stateless ordered `context` resolution, projection, and explicit link expansion
  responsibility: Define what a context caller may enter and observe without selecting implementation technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Context, Interface, Route, Scope, Projection, Graph, CurrentTruth]
---

# Context Interface Contract

The Context Interface Contract defines what you can pass to `context` and
what the command returns.

See the [shared rules](../_contracts.md#shared-rules).

Run `open-forge context` to read required startup sources in order. Add source
references to read the context for those routes in the same workspace.

## Workspace Layout

Context starts at the selected loader and reads native Skills at their fixed location. Exact `./<workspace-path>` operands select custom-root files and registered outside sources. Short IDs retain their category-relative meaning. Outside registration supplies discovery, not startup loading. Authored rows retain their conditions, order and first-reaching parent when their targets also enter the registered inventory.

## Status And Authority

This is the current Crystallized [Interface Contract](../../command-contract-set.md#interface-contract)
for the accepted [Context command](_context.md).

Use [Shared Result Coordinates](../shared/result-coordinates/interface.md) for
the JSON schema and process exits. The [CLI Architecture](../../architecture.md)
sets the source, runtime and filesystem rules for the
[Technical Design](technical-design.md). Neither changes this contract.

The [Framework loading contract](../../../framework/routing/loading.md)
defines loading behavior. The [routing model](../../../framework/routing/model.md),
[scope rules](../../../framework/routing/scope.md),
[path rules](../../../framework/routing/paths.md), and
[overwrite rules](../../../framework/routing/overwrites.md)
define the Framework meaning consumed by this command.

## Help

The purpose sentence is: Read startup instructions and the required context for selected sources.

### Usage

```text
open-forge context [<source-reference>...] [options]
```

## Syntax

```text
open-forge context [source-reference...]
  [--for=<workspace-relative-path>]...
  [--additions-only]
  [--content=<part>[,<part>...]]
  [--follow-links=<positive-depth|all>]
  [--on-demand-matches=<visible|workspace>]
  [global flags]
```

Source references are separate positional operands:

```text
open-forge context route-a .agents/directives/security.md
```

Do not encode several sources as a comma-separated flag. A separate operand
keeps each source independently parsable, completable, and reportable.

Use [Source References](../shared/source-references/interface.md) for ID and
path syntax, quoting, collisions and disambiguation. `context` has no child
operation, alias, alternate spelling or extra global flag.

### Operands

| Operand               | State                                    | Accepted value                                           | Omission                             | Repetition and order                                                                                                                                                                                              |
| --------------------- | ---------------------------------------- | -------------------------------------------------------- | ------------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `source-reference...` | Optional. Required by `--additions-only` | One shared source ID or exact workspace path per operand | Resolve the startup-required closure | Each source is a separate shell value. Route closures follow operand order. Repeated or overlapping physical sources are emitted once at their first canonical position while every inclusion reason is retained. |

### Operation-Specific Flags

| Flag                                       | Role          | Accepted value                                            | Omission                                                                    | Repetition, ordering, and composition                                                                                                                                 |
| ------------------------------------------ | ------------- | --------------------------------------------------------- | --------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--for=<workspace-relative-path>`          | Applicability | One workspace-relative file path                          | Preserve unconditioned loading behavior                                     | Repeatable. The complete supplied path set is evaluated together; duplicate normalized paths have no extra effect.                                                    |
| `--additions-only`                         | Selection     | Boolean flag with no value                                | Include the startup-required closure together with explicit route additions | Requires at least one explicit source. Repetition is accepted and idempotent.                                                                                         |
| `--content=<part>[,<part>...]`             | Projection    | One comma-separated content value using the grammar below | `frontmatter,body`                                                          | Parts are composable and idempotent. Repeat a part without additional effect. The flag itself may not be repeated. Flag order does not change canonical output order. |
| `--follow-links=<positive-depth\|all>`     | Selection     | A positive integer depth or `all`                         | Do not follow ordinary outgoing links                                       | Zero is invalid. Repetition is invalid, including repeated values that are equal and values that conflict.                                                            |
| `--on-demand-matches=<visible\|workspace>` | Projection    | `visible` or `workspace`, exact and case-sensitive        | `visible`                                                                   | Repetition is invalid, including equal values. Affects only the `onDemandMatches` report and only when `--for` is supplied.                                           |

Use [Global CLI Flags](../shared/global-flags/interface.md) for the six shared
flags, including workspace selection and reporting. Each workspace-aware
result identifies the exact workspace and how it was chosen.

## Path-Scoped Applicability

Give one `--for` per working file, including files you plan to create. Use
paths relative to the workspace. The command rejects paths that escape it.
Only the paths you name count as working files. Patterns match them regardless
of case, as [File Conditions](../../../framework/markdown/syntax.md#file-conditions)
defines, but paths that differ only in case stay separate. See
[working-path evaluation](behavior.md#working-path-applicability) for how
Context filters automatic reads.

| State           | When it applies                                                                             |
| --------------- | ------------------------------------------------------------------------------------------- |
| `unconditioned` | You gave working paths and the source has no effective condition. All paths are compatible. |
| `matched`       | At least one path matches the whole chain of conditions.                                    |
| `unmatched`     | You gave paths and none matches the whole chain.                                            |
| `pending`       | The source has a valid condition and you gave no working paths.                             |
| `invalid`       | Malformed metadata prevents evaluation. The metadata finding makes the result incomplete.   |

You can still read a nonmatching source directly or by reference with the ancestors needed
to check it. This doesn't automatically load its children. Sources without
conditions keep their normal loading behavior.

Without working paths, the command defers each conditioned entry it encounters
that a loading tag would include. A deferred entry makes the result `incomplete`
with exit 3 and a reported limitation. So does a conditioned source reached
through a followed link. Requesting a conditioned source directly leaves it
`pending`, but doesn't by itself make the result incomplete. If that source is a
catalogue, its entries inherit the condition, so its #LoadNow and #KeepInMind
entries are deferred too.

For example, parent `src/**` and child
`**/*.cs` conditions apply together to `src/Order.cs`; neither `src/readme.md`
nor `tests/Order.cs` satisfies both on the same path. Supplying `--for` does not
change source references, projection, or the shared schema-3 envelope. It adds
only `data.onDemandMatches`.

### On-demand matches

When `--for` is supplied, the result also names on-demand matches: sources
whose complete condition chain, their own condition and every conditioned
ancestor's, matches at least one supplied path but which the combined closure
did not load. They are pointers, never loaded bodies, and they change no
status, finding, limitation, count, or exit code. A source with no condition
anywhere in its chain never appears.

- `visible`, the default, lists entries that a loaded catalogue's Entries
  expose and whose loading tag would not select them.
- `workspace` lists every routed source in the default Find universe, including
  descendants of unselected scopes and tagged entries below them. Archived
  Memory stays in that universe, as it does for Find.

Matches follow route traversal order: Entries rows in order, with a
catalogue's rows right after the row that lists it. Overwrite companions never
appear on their own. With `--additions-only`, the combined startup-plus-explicit
closure, including followed links, decides what counts as loaded.

## Context Resolution

### No Explicit Source

```text
open-forge context
```

With no source operand, you get the sources required at task start or resume
in Framework order. Together they form the [startup-required closure](behavior.md#startup-required-closure).

### Explicit Sources

```text
open-forge context memory/crystallized/documents
```

Each routed source adds its [route closure](behavior.md#explicit-route-closure)
to startup, including the required ancestors and applicable descendants.
For a supported file outside a route, the source block reports the exact-path
selection and the absence of a route. The result includes any valid overwrite.

### Several Sources

```text
open-forge context \
  memory/project-a/crystallized/documents \
  directives/security
```

The routes keep separate scopes and authority. A source they share appears
once with every reason it was included.

### Source Errors

An unknown reference gives `invalid-input`. An unsafe or ambiguous reference
gives `blocked`. For a known source with unrelated structural findings, you can
still get safe context with `completed-with-warnings` or `incomplete` if the
command can say what it couldn't check.

## Additions Beyond Startup

```text
open-forge context route-a --additions-only
```

With at least one source operand, `--additions-only` returns just the sources
that the requested routes and optional links add to startup. It keeps the
source blocks and findings needed to explain them. The [ordered difference](behavior.md#additions-beyond-startup)
uses the same working files and link depth for both sets in this invocation.

If the complete calculation finds no additions, you get an empty `completed`
result. Omitting all source operands instead gives `invalid-input`.

## Content Projection

### Flag

```text
--content=<part>[,<part>...]
```

Choose the parts to display for every source in one comma-separated value.
The output follows this order regardless of the order in `--content`.

1. Emit the operation-level `paths` projection first when `paths` is selected.
2. Emit each selected logical source and its physical layers in resolved order.
3. Within each physical layer, emit selected parts in this order: generated
   `metadata`, authored `frontmatter`, `headings`, authored `body`, and then
   requested sections.

Requested sections follow document order within each physical layer.
The CLI adds source information even when you omit `metadata`, except for
`paths` alone. This framing never changes the authored bytes.

Supported parts:

| Part             | Result                                                          |
| ---------------- | --------------------------------------------------------------- |
| `metadata`       | CLI-generated source metadata without authored content          |
| `paths`          | Ordered physical-layer path projection without authored content |
| `frontmatter`    | Complete authored YAML frontmatter                              |
| `headings`       | Parsed heading outline without section bodies                   |
| `body`           | Complete Markdown after frontmatter                             |
| `section:<name>` | Exact named Markdown section from each source                   |

The default is:

```text
--content=frontmatter,body
```

This returns complete authored source content without requiring a flag.

`metadata`, `paths`, and `headings` are projections of the `context` operation.
The CLI does not expose standalone provenance or outline commands, and `source`
is not a content part. CLI-generated source metadata uses `metadata`.

### Source Metadata

The result keeps these facts for each physical layer.

```text
Path
ID
Route
Scope
Inclusion reason
Order
Layer
```

`Layer` is `base` or `overwrite`. The CLI generates this information separately
from authored YAML. With `--content=metadata`, you get generated metadata
without authored content. The report still includes applicable findings and
the summary at the requested detail.

Minimal text identifies each layer by its path and available ID. Standard text
adds the reasons for inclusion. Full text adds the order, layer and any route
and scope. Required findings and next actions stay available. For JSON, see
[fields by detail level](#json-data-by-level).

### Ordered Paths

```text
open-forge context --content=paths
```

`paths` lists the resolved physical layers in order, without authored content
or headings. It keeps the selection, findings and coverage unchanged.

Minimal human view emits one canonical workspace-relative path per line in
context order:

```text
.agents/loader.md
.agents/memory/_memory.md
.agents/memory/working/_working.md
```

Standard text adds the workspace and available summary above the same paths.
The following example illustrates the facts behind the ordered rows.

```text
1  .agents/loader.md
   ID: loader
   Layer: base
   Included because: startup

2  .agents/memory/_memory.md
   ID: memory
   Layer: base
   Included because: #LoadNow from .agents/loader.md
```

An empty set is reported as empty only after complete resolution. With `paths` alone,
the rows replace the usual source blocks. If you also request `metadata`, you
get both the ordered paths and generated source information.

For example:

```text
open-forge context \
  memory/project-alpha/crystallized/documents \
  --additions-only \
  --content=metadata
```

returns metadata blocks without frontmatter or bodies. Illustrative excerpt:

```text
Context

Workspace: D:/work/example
Sources: 3; coverage complete
Content: metadata
Startup context included: no; additions only: yes

Path: .agents/memory/project-alpha/_project-alpha.md
ID: memory/project-alpha
Route: memory/project-alpha
Scope: project-alpha
Inclusion reason: ancestor of the selected source
Order: 1
Layer: base

Path: .agents/memory/project-alpha/crystallized/_crystallized.md
ID: memory/project-alpha/crystallized
Route: memory/project-alpha/crystallized
Scope: project-alpha
Inclusion reason: ancestor of the selected source
Order: 2
Layer: base

Path: .agents/memory/project-alpha/crystallized/documents/_documents.md
ID: memory/project-alpha/crystallized/documents
Route: memory/project-alpha/crystallized/documents
Scope: project-alpha
Inclusion reason: selected source
Order: 3
Layer: base

Path: .agents/memory/project-alpha/crystallized/documents/_documents.overwrite.md
ID: memory/project-alpha/crystallized/documents
Route: memory/project-alpha/crystallized/documents
Scope: project-alpha
Inclusion reason: overwrite companion of the selected source
Order: 4
Layer: overwrite
```

The paths and values are illustrative. Without `--additions-only`, the result
also includes the task-start context before route additions. With no explicit
source, `--content=metadata` returns metadata blocks for the task-start context.

### Frontmatter

```text
open-forge context --content=frontmatter
```

`frontmatter` returns the complete authored metadata block. It does not return a
normalized or reconstructed replacement. Missing or malformed required metadata
remains visible as a finding.

### Body

```text
open-forge context --content=body
```

`body` returns all Markdown after the frontmatter boundary. It does not silently
truncate, summarize, or remove generated regions.

### Headings

```text
open-forge context directives/public-facing-writing --content=headings
```

`headings` returns the parsed heading outline for every emitted physical layer
without returning section bodies. It uses the same structural heading nodes,
visible text, levels, source forms, and source ranges as exact section
projection.

Minimal human view emits one authored heading per line in document order with
enough indentation or heading markers to preserve level:

```text
# Writing
## Instructions
```

Full text adds the physical layer and 1-based line number. The parsed heading
also records the source form and whether it follows Open Forge syntax.
The following example illustrates those facts.

```text
base  line 7  level 1  ATX  canonical  Writing
base  line 9  level 2  ATX  canonical  Instructions
```

JSON includes heading text and level. Full detail adds the line number.
Duplicate headings stay separate. A layer without headings gives a complete
empty outline without a missing-section finding.

### Exact Sections

```text
open-forge context --content=section:Axioms
```

`section:<name>` returns the complete parsed Markdown section whose structural
heading has visible text matching `<name>`. The heading and its content continue
until the next parsed heading of the same or higher level, or the end of the
document.

The operation recognizes CommonMark ATX and Setext heading nodes, levels, source
forms, and source ranges. No other public heading form is accepted. The CLI does
not guess a heading from malformed text that is not represented as an accepted
heading node.

Visible heading text is the concatenation of parsed inline content as a reader
sees it. Text, decoded character entities, soft breaks, hard breaks, and inline
code content contribute visible text. Emphasis and strong markers do not. Link
and image labels contribute visible text; destinations and titles do not. Raw
inline HTML and HTML blocks do not contribute visible heading text. Consecutive
whitespace created by heading inline structure is collapsed to one ASCII space,
and leading or trailing whitespace is removed before comparison.

Names match the complete visible heading text through ordinal,
culture-independent case-insensitive comparison. Matching ignores case but does
not apply Unicode normalization, slugs, fragments, substrings, fuzzy matching,
or semantic equivalence. The result preserves authored spelling and identifies
the heading level, source form when available, and whether it satisfies
canonical Open Forge ATX syntax.

Broader structural parsing does not make every accepted heading form a canonical
Framework semantic section. Component contracts still decide whether a heading
such as `Axioms` or `Instructions` has active Framework meaning.

Quote the complete shell value when a section name contains spaces:

```text
open-forge context --content="section:Current State"
```

Comma separates content parts. A backslash escapes a comma or another backslash
inside a section name:

```text
open-forge context --content="section:Rules\, Limits,body"
```

This selects the exact `Rules, Limits` section and the complete body.

Several sections compose in one flag:

```text
open-forge context \
  --content=section:Axioms,section:Instructions
```

The result preserves source order and document order. Repeating the same section
part does not duplicate output.

When neither layer contains a requested section, the source remains present with
a named missing-section finding. If every relevant layer was inspected
completely, the known absence produces `completed-with-warnings`: selection and inspection are
complete, but the requested projection is not available for that source. This
rule also applies when one of several requested sections is known absent or one
of several selected sources lacks the section.

A matching base section and matching overwrite section are both valid and emit
in layer order with separate physical paths. When more than one heading within
the same physical layer matches the requested name, that layer's section
projection is ambiguous and the result is `incomplete` rather than choosing one
occurrence. An unambiguous section in the other layer may still be emitted with
that finding. An unreadable layer or incomplete parse is also `incomplete`
because the command cannot prove absence.

Minimal human output retains result and projection coverage plus each affected
source and missing or ambiguous section name. Standard and structured output add
layer, location, evidence, and every independently available section.

Section projection does not change route selection, loading, or link-expansion
completeness. It has its own projection coverage and may change semantic status
as defined above. It changes only emitted authored content.

### Valid Combinations

```text
--content=metadata
--content=paths
--content=frontmatter
--content=headings
--content=body
--content=frontmatter,body
--content=section:Axioms
--content=headings,section:Axioms
--content=paths,headings
--content=frontmatter,section:Axioms
--content=section:Axioms,section:Instructions
```

Empty parts, unknown parts, or a section with an empty name are invalid.
Whitespace around comma-separated parts is ignored. Whitespace inside a section
name is preserved. A trailing escape is invalid. An escape before any character
other than a comma or backslash is invalid. An unquoted shell value that becomes
several arguments is invalid.

You can combine `metadata` with other parts. For example, this requests
generated metadata and the complete body.

```text
--content=metadata,body
```

`paths` is similarly composable but remains an operation-level ordered projection
rather than authored content from each source.

## Explicit Link Expansion

### Flag

```text
--follow-links=<positive-depth|all>
```

The flag adds local Markdown targets to the source set. It also checks
[comment links](../shared/source-references/interface.md#comment-links).
The [shared link scope](../../shared-operation-contract.md#link-scope)
excludes some outgoing links. You can still select and read their source.

Examples:

```text
open-forge context route-a --follow-links=1
open-forge context route-a --follow-links=2
open-forge context route-a --follow-links=all
```

Positive integers count link edges from sources selected before link expansion.
Those seed sources are the complete startup and explicit-route closures before
ordinary links are added:

- `1` adds direct local link targets.
- `2` also adds direct local links from the depth-1 targets.
- Higher values continue to the stated depth.
- `all` follows the complete reachable local-link closure.

Zero is invalid because it would normally mean no traversal. Omitting the flag
already means that no ordinary links are followed.

### Link Rules

Expansion follows only explicit local Markdown destinations inside the
workspace. It doesn't change which content parts you get. The
[traversal rules](behavior.md#link-traversal) define target checks and cycles.

External HTTP and HTTPS links appear as unchecked observations. Context never
fetches or selects their targets. Skipping a fetch, encountering a cycle or
finding a duplicate link doesn't by itself change completeness or status.

For contained non-Markdown files, use the [shared file and fragment checks](../../shared-operation-contract.md#authored-local-destinations).
A valid link stays in `links` with resolution `complete` and `followed: false`.
Its body stays out of the result and coverage stays complete. Invalid line
ranges and missing symbols give separate findings.

A link to an overwrite records the target layer and returns the complete pair.
For links outside the primary content locations, use the [shared ID rules](../shared/source-references/interface.md#accepted-forms).
A target without an established logical source has no automatic ID. Its source
block reports the path and the absence of an ID.

```text
ID: none
Path: <canonical workspace-relative path>
```

Structured output uses a null ID and the canonical workspace-relative path. Such
a target is link-standard content, not a source-reference operand, route, or
managed Open Forge source.

### Link Findings

A missing target, broken fragment, case mismatch, containment escape, invalid
encoding or ambiguous local target always gives a finding. You still get each
independently safe source and observation where possible. See
[results and failures](behavior.md#results-and-failures) for status and precedence.

## Overwrites

A base and adjacent `{name}.overwrite.md` companion form one logical source with
ordered layers. The overwrite is never independently selected, indexed, or
followed as another route.

The base is emitted first. When bodies or sections include overwrite content,
human output uses a clear boundary:

```text
=== .agents/guidance/note.md (guidance/note) ===
<base content>

=== .agents/guidance/note.overwrite.md (guidance/note, overwrite) ===
<overwrite content>
```

Structured output keeps base and overwrite as separate ordered layers with their
physical paths and shared route identity.

An orphan or ambiguous overwrite cannot establish valid route meaning. It
produces a `blocked` result when its logical identity or boundary is unsafe or
ambiguous rather than an independent source.

## Ordering And Deduplication

You get startup sources first, then requested routes in operand order, then
linked sources in breadth-first order. The [ordering rules](behavior.md#ordering-and-deduplication)
keep the first position and every reason for each source.

## Included Workspace Files

Active included rows use the loader's order, loading tags and conditions. A linked
Markdown file with `## Entries` is a catalogue. Every physical file is read once.
Select an included file by exact path, such as `context ./CONTRIBUTING.md`.
An exact `.agents/` path to an unrouted file, such as `context .agents/README.md`,
returns it and its adjacent overwrite. It is never added to startup reads by itself.

## Human Output

### Text by level

Unavailable counts are stated once in human text. JSON retains every null count
and its limitation. A file that was not read has no empty content delimiter.
Successfully read authored content keeps its exact bytes.

For a known missing startup root, minimal text says:

```text
Startup context is unavailable in <workspace>.
This folder has no .agents/loader.md.
Choose your project with --workspace, or preview an installation here.
Next: open-forge install --dry-run
```

Standard and full detail retain the distinct missing or unreadable findings.
The install preview applies to a known absence, not unsafe or unreadable
existing state. Incomplete results remain on stdout with exit 3.

With `--for` and at least one on-demand match, every detail level adds a section
after the sources and before any links section. It starts with a blank line and
the heading `On-demand sources matching --for (not loaded):`. Each match follows
in route order on one line indented by two spaces: its path, then
` - <description>` when it has one, then its matching paths in parentheses,
separated by `, `. The last line is
`Load one with: open-forge context <first match id> --for <path>`. When the
workspace was chosen explicitly, `--workspace <path>` comes before `--for`.
Without matches the section is omitted.

```text
On-demand sources matching --for (not loaded):
  .agents/directives/csharp/_csharp.md - C# rules (src/Game/Board.cs)
Load one with: open-forge context directives/csharp --for <path>
```

A missing `--for` value says `Option --for needs one workspace file path.`
and `For example: open-forge context --for src/app.cs`, followed by
`Next: open-forge context --help`. The example does not assert that the file
exists. Invalid `--on-demand-matches` values say `Invalid --on-demand-matches value: <value>. Use visible or workspace.`
Unknown source IDs name the value and point to
`open-forge route list --depth all`. Invalid results remain on stderr with
exit 4. A headline's finding sentence is not repeated beneath it.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-completed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextBeforeOutputSnapshotTests/Selection/paths.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-completed-with-warnings). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextBeforeOutputSnapshotTests/Selection/section-missing.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextBeforeOutputSnapshotTests/Selection/unreadable-source.minimal.txt).

[Pending condition on a child of an explicitly selected source](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextApplyToIntegrationTests/UnknownWorkingPathsReportPendingConditionWithContentProjection/pending-selected-source.minimal.txt)
shows `open-forge context rules '--content=metadata,paths' --detail minimal --for <path>` as the next action.

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextBeforeOutputSnapshotTests/Selection/invalid-content.minimal.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Context/__snapshots__/ContextBeforeOutputSnapshotTests/Selection/ambiguous-source.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#context-cancelled).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                                                                                                                                                                                   |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ sources: [ { path, id, layer: "base" \| "overwrite", parts: [ { part, text \| headings: [ ... ] \| paths: [ ... ] } ] } ], workingPaths?: [ ... ], pendingConditions?: [ { source, patterns: [ ... ] } ], onDemandMatches?: [ { path, id, description, matchingPaths: [ ... ] } ] }`  |
| standard | + per source `includedBecause: [ ... ]`, `route`, `scope`, and, when applicable, `applicability: { state, conditions: [ { source, patterns: [ ... ] } ], matchingPaths: [ ... ] }`. Per on-demand match `exposedBy`, `tags: [ ... ]` and `conditions: [ { source, patterns: [ ... ] } ]` |
| full     | + `order`, headings with `line`, `links: [ { from, location, destination, resolvedPath, resolution, followed } ]`, and the same optional per-source `applicability`                                                                                                                      |

Text values are exact; JSON escaping is the serializer's.

## Semantic Results

Root
effects and recovery receipts retain their complete result facts at every detail
level; command-owned data follows the catalogue's level rows.

When you supply working paths, every level echoes the resolved `workingPaths`.
For each [applicability state](#path-scoped-applicability), `matchingPaths`
lists only paths that satisfy the declared chain, spelled as you gave them. It
is empty for pending and unconditioned sources. Pending sources keep their
conditions. At levels that show `applicability`, omit it only for an
unconditioned source when you omit `--for`. If pending conditions make the
result incomplete, every level lists their `{ source, patterns }` pairs in
`pendingConditions`, even for paths alone.

With `--for`, every level has `onDemandMatches`, which is empty when nothing
matches. Without `--for`, the field is absent. `id` and `description` are null
when the source has none. `exposedBy` names the loaded catalogue whose Entries
list the source. It is null in `workspace` mode when no loaded source lists it.

### Counts and limitations

`sources`, `tokens`, `bytes`, `linksFollowed`, `linksNotFollowed`.

### Next rules

Choose the first applicable action:

1. Invalid link depth, invalid `--on-demand-matches` value or missing `--for`
   value: `open-forge context --help`.
2. Known missing startup loader: `open-forge install --dry-run`.
3. Invalid source: `open-forge route list --depth all`.
4. Only line-range or symbol findings: a sentence naming the authored destination
   and source location to fix by hand. Each such finding also carries that sentence.
5. Unavailable closure, source, link or projection facts, including invalid
   `applyTo` metadata: `open-forge doctor`.
6. Pending `applyTo` conditions: `open-forge context [<source-reference>...] --for <path>`.
   Keep every explicitly requested source reference in request order, quote it
   for the supported shell, and preserve the request's other options.
   For `context rules`, suggest `open-forge context rules --for <path>`.
   With no selected sources, suggest `open-forge context --for <path>`.
   Supply the files you are working on so `applyTo` conditions can be evaluated.
7. Case mismatch: `open-forge repair --automatic`.
8. Otherwise, no next action.

A closure failure keeps priority when pending conditions are also present.
Detail and severity filtering do not change the selected action.

Text and JSON carry the same next command and reason. Each workspace-dependent
action retains an explicitly selected workspace with shell quoting. A known
missing loader therefore suggests `open-forge install --workspace '<selected workspace>' --dry-run`.
Omit `--workspace` when it was not supplied. Keep every finding, unavailable
count and limitation in JSON. An unsafe or unreadable existing loader retains
its diagnostic action.

## Errors And Boundaries

### Findings catalogue

| Code                              | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                              | Next                                                                                                                                            |
| --------------------------------- | -------- | --------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------- |
| context.applicability-pending     | warning  | local                 | [`context.message.applyto-could-not-be-evaluated-without-for`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs), [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs), [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.applicability-pending`)                                                                                                                     | `open-forge context [<source-reference>...] --for <path>`, preserving each requested reference and option, with quoting for the supported shell |
| context.applicability-invalid     | warning  | local                 | [`context.message.applyto-invalid`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs), [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs)                                                                                                                                                                                                                                                                                                                                                     | `open-forge doctor`                                                                                                                             |
| context.invalid-working-path      | error    | local                 | [`context.message.for-must-have-one-workspace-file-path`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs), [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs)                                                                                                                                                                                                                                                                                                                               | none                                                                                                                                            |
| context.invalid-input             | error    | invalid-input         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.invalid-source            | error    | unknown-source        | [`ContextText.LabelTheRequestedSource`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#LabelTheRequestedSource); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.invalid-source`).                                                                                                                          | `open-forge route list --depth all`                                                                                                             |
| context.invalid-content           | error    | local                 | [`ContextPhrases.FormatContentIsNotAKnownPartUseMetadataPathsFrontmatterHeadingsBodyOrSectionName`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatContentIsNotAKnownPartUseMetadataPathsFrontmatterHeadingsBodyOrSectionName); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.invalid-content`). | none                                                                                                                                            |
| context.invalid-link-depth        | error    | local                 | [`ContextText.InvalidFollowLinks`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#InvalidFollowLinks); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.invalid-link-depth`).                                                                                                                                | `open-forge context --help`                                                                                                                     |
| context.invalid-on-demand-matches | error    | local                 | [`ContextText.InvalidOnDemandMatches`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#InvalidOnDemandMatches); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.invalid-on-demand-matches`).                                                                                                                 | `open-forge context --help`                                                                                                                     |
| context.workspace-unavailable     | error    | workspace-unavailable |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.workspace-unsafe          | error    | workspace-unsafe      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.source-ambiguous          | error    | source-ambiguous      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.source-unsafe             | error    | source-unsafe         |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.overwrite-ambiguous       | error    | local                 | [`SharedPhrases.FormatCouldBelongToMoreThanOneBaseFile`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatCouldBelongToMoreThanOneBaseFile); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.overwrite-ambiguous`).                                                                                    | fix by hand                                                                                                                                     |
| context.target-ambiguous          | error    | local                 | [`ContextPhrases.FormatTheLinkAtCouldPointToMoreThanOneFileItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtCouldPointToMoreThanOneFileItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.target-ambiguous`).                                            | fix by hand                                                                                                                                     |
| context.target-unsafe             | error    | local                 | [`ContextPhrases.FormatTheLinkAtPointsOutsideTheWorkspaceItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtPointsOutsideTheWorkspaceItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.target-unsafe`).                                                   | none                                                                                                                                            |
| context.closure-unavailable       | warning  | local                 | [`ContextPhrases.FormatTheStartupFilesCouldNotBeResolved`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheStartupFilesCouldNotBeResolved); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.closure-unavailable`).                                                                               | `open-forge doctor`                                                                                                                             |
| context.layer-unavailable         | warning  | local                 | [`ContextPhrases.FormatCouldNotBeReadSoItWasNotIncluded`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatCouldNotBeReadSoItWasNotIncluded); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.layer-unavailable`).                                                                                   | `open-forge doctor`                                                                                                                             |
| context.invalid-encoding          | warning  | local                 | [`ContextPhrases.FormatIsNotValidUtf8SoItWasNotIncluded`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatIsNotValidUtf8SoItWasNotIncluded); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.invalid-encoding`).                                                                                    | fix the file                                                                                                                                    |
| context.markdown-unavailable      | warning  | local                 | [`ContextPhrases.FormatCouldNotBeParsedAsMarkdownSoItsWasNotProduced`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatCouldNotBeParsedAsMarkdownSoItsWasNotProduced); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.markdown-unavailable`).                                                      | `open-forge doctor`                                                                                                                             |
| context.target-missing            | warning  | local                 | [`ContextPhrases.FormatTheLinkAtPointsToWhichDoesNotExistItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtPointsToWhichDoesNotExistItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.target-missing`).                                                  | `open-forge doctor`                                                                                                                             |
| context.line-out-of-range         | warning  | local                 | [wording](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | fix by hand                                                                                                                                     |
| context.symbol-missing            | warning  | local                 | [wording](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               | fix by hand                                                                                                                                     |
| context.fragment-missing          | warning  | local                 | [`ContextPhrases.FormatTheLinkAtPointsToWhichHasNoHeadingItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtPointsToWhichHasNoHeadingItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.fragment-missing`).                                                | `open-forge doctor`                                                                                                                             |
| context.link-encoding-invalid     | warning  | local                 | [`ContextPhrases.FormatTheLinkAtHasAnEncodingThatCannotBeResolvedItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtHasAnEncodingThatCannotBeResolvedItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.link-encoding-invalid`).                           | fix by hand                                                                                                                                     |
| context.target-unreadable         | warning  | local                 | [`ContextPhrases.FormatTheLinkAtPointsToWhichCouldNotBeReadItWasNotFollowed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtPointsToWhichCouldNotBeReadItWasNotFollowed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.target-unreadable`).                                           | none                                                                                                                                            |
| context.section-ambiguous         | warning  | local                 | [`ContextPhrases.FormatHasMoreThanOneSectionNamedNoneWasIncluded`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatHasMoreThanOneSectionNamedNoneWasIncluded); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.section-ambiguous`).                                                                 | fix by hand                                                                                                                                     |
| context.projection-unavailable    | warning  | local                 | [`SharedPhrases.FormatTheOfCouldNotBeProduced`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatTheOfCouldNotBeProduced); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.projection-unavailable`).                                                                                                   | `open-forge doctor`                                                                                                                             |
| context.identity-collision        | warning  | identity-collision    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.target-case-mismatch      | warning  | local                 | [`ContextPhrases.FormatTheLinkAtIsWrittenButTheFileIsNamed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextPhrases.cs#FormatTheLinkAtIsWrittenButTheFileIsNamed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.target-case-mismatch`).                                                                          | `open-forge repair --automatic`                                                                                                                 |
| context.frontmatter-missing       | warning  | local                 | `<path> has no frontmatter.` (only when `frontmatter` was requested for a routed source; never for AGENTS.md or the Loader)                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          | none                                                                                                                                            |
| context.section-missing           | warning  | local                 | [`SharedPhrases.FormatHasNoSectionNamed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatHasNoSectionNamed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Context/Shared/Wording/ContextWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`context.section-missing`).                                                                                                                      | none                                                                                                                                            |
| context.operation-failed          | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |
| context.interrupted               | error    | cancelled             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                      |                                                                                                                                                 |

## Scenarios

### Catalogue situations

`startup`, `one-source`, `additions-only`, `paths`, `headings`, `section`,
`frontmatter-missing-host` (AGENTS.md; no finding), `section-missing`,
`follow-links`, `broken-followed-link`, `unknown-source` (invalid-input),
`ambiguous-source` (blocked), `unreadable-source` (incomplete), `invalid-content`.

## Non-Goals

Context is stateless and read-only. It never creates or consumes a session,
receipt, cache key or `--since` state. It doesn't change the workspace, including generated
regions. It doesn't repair files, links, indexes or overwrites. It never silently summarizes,
paraphrases or truncates requested content.

Name the routes you need. Context doesn't infer relevance or authority from
links or a goal written in prose. It doesn't search for related content or
perform tag, literal, fuzzy,
semantic, vector or ranked search. It doesn't rank
[on-demand matches](#on-demand-matches) or choose among them. They are
`applyTo` facts, listed in route order.

Tag discovery belongs to the accepted search capability. Structural checking and
repair belong to their own operations.

## Verification

Gate 5 executable proof must cover:

- Exact CWD and `--workspace` selection.
- IDs, exact paths, collisions, and disambiguation from the shared Source
  References contract.
- Startup closure ordering.
- Parent-scoped #KeepInMind behavior for entrypoints and ordinary files.
- Inactive continuity exclusion and explicitly selected scope loading.
- Single and multiple route closures.
- Sparse and nested scopes.
- Base and overwrite ordering and orphan failure.
- `--additions-only` set difference and invalid no-route use.
- Every content part and valid combination.
- On-demand matches in `visible` and `workspace` modes: chain matching,
  excluded tagged and loaded sources, case-insensitive matching, absence
  without `--for`, the text section, and invalid or repeated
  `--on-demand-matches` values.
- Repeated `--additions-only`, invalid repeated `--follow-links` values,
  repeated `--content`, idempotent parts within one `--content` value, and the
  shared source-operand and global repetition rules.
- Canonical mixed projection order with operation-level paths first, resolved
  source and layer order, metadata/frontmatter/headings/body/section order,
  document order for requested sections, and exact authored bytes.
- A fully resolved empty additions difference, an empty heading outline,
  unchecked external URLs that are not selected or fetched, and cycles or
  duplicate links that do not change status by themselves.
- Deterministic blocked, incomplete, completed-with-warnings, completed,
  invalid-input, failed, and cancelled classification, safety/coverage
  precedence, preservation of safe
  content and observations, and visible broken edges.
- Minimal and standard metadata, paths, headings, and authored-content framing.
- Parsed CommonMark ATX and Setext headings; visible-text and
  case-insensitive matching; exact section boundaries; canonical-form evidence;
  missing sections; duplicate headings within one layer; and matching base and
  overwrite sections.
- Link depths 1, 2, a higher bounded value, and `all`.
- Link cycles, duplicate targets, fragments, external links, broken links, and
  containment failures.
- Stable ordering and inclusion reasons.
- Human and structured output from the same typed result.
- Primary human status streams, one structured JSON result on stdout for every
  status, and bounded diagnostics on stderr without human text in JSON stdout.
- Repeat invocations producing the same semantic result for unchanged input.

Use the [conformance checks](behavior.md#conformance-evidence) for direct and
integration tests and the [verification design](technical-design.md#verification-design)
for process, package and Native AOT evidence.

## Related Current Sources

- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
- [Context On-Demand Matches Decision](../../../../decisions/framework/context-on-demand-matches.md)

## Executable Wording References

Invalid link-depth values say `Invalid --follow-links value: -1. Use a positive number or all.` Substitute the escaped supplied value and retain `Next: open-forge context --help`.

CLI help syntax: [`ContextText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#HelpSyntax).

On-demand match text: [`context.heading.on-demand-matches`, `context.wording.on-demand-load-hint`, `context.message.invalid-on-demand-matches-value` and `context.title.invalid-on-demand-matches`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs).

<!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#HeadingOnDemandMatches -->
<!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#TitleInvalidOnDemandMatches -->
<!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Context/ContextText.cs#OnDemandLoadHint -->
