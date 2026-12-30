---
open-forge:
  description: Accepted current technology-neutral resolution, effects, safety, recovery, and conformance for `route move`
  responsibility: Define how `route move` forms one complete leaf or category plan, preserves references, projects navigation, and recovers safely
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Move, Behavior, Mutation, Reference, Safety, Recovery, CurrentTruth]
---

# route move Behavior Contract

Route Move checks that every selected file is unmanaged before it plans destinations and link changes.

Use the [Route rules](../_route.md#shared-rules) for [subject selection](../_route.md#move-and-remove), [reference coverage](../_route.md#reference-coverage) and [structural results](../_route.md#structural-results).

## Workspace Layout

Map IDs through the selected layout while preserving literal operands. Keep existing primary and native selection rules. For an exact outside selection, retain the combined catalogue, included rows and one layout observation. Prove the selected available registration and required unique parent chain independently of Loader membership. Source and destination maintenance directory and anchor coordinates must match ordinally. Protect the registered directory and its root entrypoint. When you move a descendant category with a README catalogue, keep the filename, including its case. Scan README files even when the extension uses uppercase letters so the parent links only to the new location. Revalidate retained physical coordinates, inputs and layout under the lease and before effects.

## Ignored links

Apply the [shared link scope](../../../shared-operation-contract.md#link-scope) before authored-reference projection. Retain ignored occurrences in the plan so post-move verification does not demand a new meaning from preserved links. Revalidate settings under the lease and include remapped entries in the complete effect and recovery plan.

Remap each original ignore entry once. Exact base and overwrite layer destinations take precedence over a category folder-prefix mapping, including canonical entrypoint filename changes. Leaf moves use their layer destinations even when they have no category items. Compatibility entrypoint filenames remain unchanged within the new folder.

## Operation Invariants

`route move` performs one complete structural move for one eligible ordinary
unmanaged logical leaf or one eligible ordinary unmanaged category. For
unchanged workspace bytes and explicit input, it resolves the same subject and
destination, forms the same complete reference and generated-navigation plan,
and produces the same semantic result.

The operation satisfies these invariants:

- The base and any valid overwrite form one logical source and one move effect.
- Incoming links to the category folder or an inventoried nested folder follow that folder's move. Keep folder destinations with or without a trailing slash as authored.
- Positive trusted unmanaged proof covers every selected logical source or
  resource. Absence of one receipt never substitutes for a complete inventory.
- No supported reference that the move could affect is silently left stale.
- No persistent effect begins until the subject, destination, ownership proof,
  reference coverage, generated projection, complete plan, and preflight are
  complete.
- A repeated move using the consumed old source forms exact source-not-found
  `invalid-input` evidence. It does not manufacture a verified no-op from the absence.

## Request Resolution

### Command and workspace

Leave unmatched positions, unknown symbols and parser diagnostics to the shell. See [Syntax](interface.md#syntax) for the third-operand failure.

For a shell-accepted selected command, binding reads the source reference,
destination target, Boolean write-policy flags, and shared global flags against
the [Interface Contract](interface.md#syntax). A missing source or destination
forms the typed Route Move `invalid-input` result before workspace or domain work. A
valid request contains exactly one source reference and one destination target.

Command-local invalid input stops before source resolution. JSON and other
non-interactive modes never prompt for a collision or missing semantic subject.
Ordinary help and version invocations retain the shared successful terminal
short-circuit. Unmatched or unknown input remains shell terminal invalid even
when a terminal flag is present.

## Current Facts And Coverage

### Leaf facts

Alongside the [leaf checks](../_route.md#leaf-checks), collect these facts.

- destination target kind, parent entrypoint, occupancy, alias, collision, and
  containment facts;
- complete interpretable lock ownership inventory and the proof that neither the
  base nor overwrite is claimed;
- old and new exposing parent and Loader projection facts when applicable.

### Category facts

Use the [category inventory](../_route.md#category-inventory) for every item. Also check the following facts.

- lifecycle and positive unmanaged proof for each selected logical source or
  resource;
- destination occupancy and collision facts for the complete preserved relative
  layout; and
- generated boundaries and direct-child projections for the affected old and new
  route surfaces.

### Ownership inventory

Use the [unmanaged ownership checks](interface.md#positive-unmanaged-proof) for every selected logical source and resource. Recheck the exact lock expectation before and after mutation.

## Category Inventory And Identity

For every contained item, check for destination collisions and confirm that the item is unmanaged.

The intended destination maps each category-relative path to the same relative
path below the new destination root. It does not flatten or reorder the tree.
The category's internal relative reference relationships remain valid when their
source and target move together without a relative-layout change.

## Destination Resolution

The destination resolver applies the command-specific target meaning from the
[Interface Contract](interface.md#destination-target):

- A leaf destination is either one exact ordinary routed Markdown filesystem
  path under one existing valid parent route, or one accepted logical leaf ID.
  For the logical form, canonical route resolution maps the slash-separated
  ID without an `.agents/` prefix or `.md` suffix to the physical Markdown
  path; for example, `guidance/team/moved-note` maps to
  `.agents/guidance/team/moved-note.md`. The resolver then applies the same
  parent, occupancy, identity, and safety checks to that canonical path.
  The final segment maps to the Markdown leaf, while each intermediate segment
  must map through an existing valid route parent.
- A category destination is one exact recognized entrypoint path inside a new
  category folder whose parent is one existing valid route. That path names the
  new category root and its entrypoint; the rest of the category layout is
  derived from the source-relative paths.

Logical leaf IDs use slash-separated route segments and reject `.`, `..`,
empty or otherwise unsafe segments. The resolver rejects a missing parent route,
implicit parent initialization, occupied path, orphan companion, overwrite
conflict, route-identity collision, self-move, destination-inside-source,
lexical escape, physical alias, or unsafe identity. It never chooses a
destination by basename, slug similarity, generated order, or likely intent,
and it never invents a category or route.

Destination and reference/generated effect targets receive the same no-follow
final-leaf observation before ordinary physical resolution. A present link,
reparse point, or special final leaf blocks the complete plan, including when an
eligible primary-content leaf is a filesystem projection whose target is contained
by the workspace. Route Move does not follow or write through that projection,
and the decision is independent of Library record authority.

For a category, the destination occupancy check covers every path in the complete
intended layout before the plan is admitted. A destination that would overwrite
any existing file, directory, entrypoint, resource, or overwrite companion
blocks the whole category operation.

## Reference Resolution And Intended Rewrites

The planner compares the old and intended post-move identities and source
locations. It forms a rewrite only when the existing destination would no longer
resolve to the same intended target after the move:

- an outside source points to a moved leaf, category item, or resource;
- a moved source points to a target outside the moved subject and its relative
  destination must change; or
- a moved source and moved target need a new authored destination because their
  relative layout or physical identity relationship changes.

When a source and target both move and their existing relative destination remains
valid, the occurrence is an unchanged observation, not a synthetic rewrite.
External URLs are not local targets and are not rewritten. Unsupported or
ambiguous forms that could apply to the moved meaning prevent complete coverage
and form `incomplete`; unsafe paths or aliases form `blocked`.

An unrelated already-missing local target may remain unchanged only when its
authoring source is literally stationary, its canonical missing-target
coordinates cannot intersect the old/new leaf-plus-overwrite or category
coordinate trees, and its existing target ancestry is proven ordinary and
contained. The planner preserves the literal link and missing-target meaning
for verification. This carveout does not apply to moved-source outgoing missing
links, affected coordinates, unsafe or dangling aliases, malformed targets, or
unproved ancestry; those retain the existing `incomplete` or `blocked` refusal.

Each intended rewrite preserves the visible label, fragment, valid encoding,
surrounding Markdown, and every unrelated byte. The intended file state is the
complete current source bytes with only the exact supported destination literal
changes required by the move. Multiple non-overlapping rewrites in one physical
file coalesce into one complete-file effect with one expected state and one
recovery boundary.

Outside reference coverage remains workspace-wide. A stationary source outside
the selected registration may be read, but a required replacement there blocks
the complete move unless the original authored link scope excludes it or the
replacement is a [comment link](interface.md#comment-links). Existing
link-scope remapping is a separate control-record effect. Registration and
removal exclusions remain unchanged.

## Generated Projection

The projection uses the accepted [Index Behavior Contract](../../index-candidate/behavior.md)
against the hypothetical post-move workspace. It derives topology from intended
physical placement and authored metadata, not from stale generated lines.

The automatic generated target set includes the old exposing parent and the new
exposing parent. If a moved category is exposed directly by the Loader, the
Loader region is included. A moved category may also require a bounded generated
region inside a moved entrypoint when the destination changes the direct-child
projection or its containing-file-relative destination; the planner includes
only such dependency-minimal regions.

The projection validates every required generated boundary, direct-child
metadata fact, destination, and route relationship. It preserves the Entries
heading and bytes outside its generated body. A missing or duplicate heading
boundary blocks the complete plan. A
generated planning failure occurs before any authored move or reference rewrite.

For an outside move, select only affected admitted parents and moved
entrypoints inside the registration. Preserve unlisted state and the Loader's
bytes, apart from the path of a [comment link](interface.md#comment-links).
Project retained authored row destinations through the moved-path map, keeping
labels, conditions, metadata, aliases and order. Compose these changes with the
generated body from the same original snapshot, then combine disjoint authored
prose edits into one effect. The generated body rebuilds every row that reaches
a routed child of its catalogue. Malformed rows or uncertain required structure
refuse the complete plan. Readonly metadata inputs do not acquire write
permission. Final verification checks row meanings, the untouched bytes of rows
that stay authored and the generated projection.

## Selection And Result Formation

After all current facts are complete, the planner forms one intended post-move
workspace state:

- the selected leaf pair or complete category tree is absent at the old layout;
- the selected subject is present at the exact destination layout;
- supported local references have their exact intended destination literals;
- internal references that remain valid are byte-for-byte unchanged;
- affected generated interiors match the authoritative post-move projection; and
- all unrelated authored sources and bytes remain unchanged.

### Move results

- Missing required source or destination and consumed-source exact
  source-not-found are Route Move `invalid-input` results. A third positional operand
  has already stopped as `cli.parser.invalid` at the shell parser and never
  reaches this selector.
- Unsafe or ambiguous ownership, identity, route, destination, generated,
  expected-state, or recovery boundaries are `blocked`.

## Complete Plan And Effects

The complete plan contains all effects before the first persistent effect:

- directory and file moves or deletions needed for the leaf pair or category
  tree;
- destination creation at the exact selected leaf or category target;
- complete-file reference rewrites with expected old bytes and intended new
  bytes; and
- old/new parent and applicable Loader generated-region replacements.

For dry runs, follow the [structural preview rules](../_route.md#structural-previews).

The operation preserves authored bytes outside exact reference literals and
bounded generated interiors. It preserves the category's relative layout,
base/overwrite adjacency, source layering, native and ordinary resource bytes,
and unrelated workspace content. It does not format files, repair metadata,
change route meaning, or create an ownership lock.

## Application Authority And Recovery Bundle

The command path and exact source and destination subjects provide application
consent. Application is otherwise gated by the complete plan and preflight. It
does not prompt and does not accept a confirmation flag.

Follow [Route recovery and retries](../_route.md#recovery-and-retries) for bundle preparation, failure and cleanup.

A verified no-op is not available for an ordinary move whose old source is
missing. The operation must resolve the requested source to form a move; the
consumed-source repeat is exact source-not-found `invalid-input` rather than a
provenance claim.

## Revalidation, Verification, And Recovery

Run the [checks before application](../_route.md#structural-application) under the lease.

Application verifies each moved or created path, each reference replacement, each
generated region, and the preserved logical base/overwrite relationship. Final
verification rebuilds the complete intended route and reference facts from the
post-move workspace and verifies the subject's destination, relative category
layout, absence of the old subject, every intended reference meaning, and every
affected generated projection.

Cancellation is `cancelled` unless a stronger failure applies. A rerun can converge only if the current requested source, destination, ownership, reference, topology and recovery facts allow a new safe operation.

## Presentation Relationship

This presentation relationship applies only after Route Move result formation.
A shell parser failure writes its terminal diagnostic directly under shared
shell policy and never enters Route Move human or JSON rendering.

The result exposes all reference rewrites and generated effects needed to
understand what moved.

## Behavioral Conformance

Run the [structural tests](../_route.md#structural-tests) and the checks below.

### Move checks

- no hidden destination inference;
- shell-owned `cli.parser.invalid` rejection of a third positional operand with
  exit `4`, empty stdout, nonempty stderr, no workspace/domain/lock effect, and no Route Move
  result envelope, while missing required operands remain typed Route Move
  `invalid-input` results;
- preserved relative layout and rejection of lifecycle-managed subjects;
- complete positive unmanaged proof from the Framework ownership and all
  applicable Extension claims, including every missing, malformed, conflicting,
  stale, and incomplete inventory boundary;
- exact destination parent requirements, occupied-target and complete-category
  collision checks, self-move and destination-inside-source rejection, aliases,
  unsafe containment, and no implicit parent initialization;
- complete supported-workspace-Markdown enumeration inside and outside the primary content locations,
  base/overwrite layer coverage, exact incoming and outgoing move rewrites,
  internal-link preservation, external URL preservation, and label, fragment,
  encoding, and unrelated-byte preservation;
- incomplete unsupported or ambiguous potentially applicable reference coverage
  and blocked unsafe identity or containment;
- projection of the new parent and consent through the exact source and destination;
- recovery-bundle storage/readiness, semantic final-ZIP verification, expected-state
  revalidation, per-effect verification, complete postcondition verification,
  retained partial state without restoration, residual preservation, and
  fresh-plan rerun;
- exact source-not-found `invalid-input` for a consumed source.

Direct tests should also check destination mapping and no-op and repeat conditions.

## Related Current Sources

- [route move Interface Contract](interface.md)
- [route move Command Contract Set](_move.md)
- [Route group entrypoint](../_route.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [References Behavior Contract](../../references-candidate/behavior.md)
- [Doctor Behavior Contract](../../doctor/behavior.md)
- [Route Update Behavior Contract](../update/behavior.md)
- [CLI Architecture](../../../architecture.md)
- [CLI Command Contract Set — Behavior Contract](../../../command-contract-set.md#behavior-contract)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)
