---
open-forge:
  description: Current Crystallized deterministic behavior, mutation lifecycle, safety, recovery, and conformance for `index`
  responsibility: Define how the current `index` operation resolves, projects, applies, verifies, and recovers without choosing technology
  tags: [Memory, Crystallized, CLI, Release, Command, Index, Behavior, CurrentTruth]
---

# Index Behavior Contract

Index is a maintenance command that plans, applies and verifies changes to routed Markdown.

See the [shared rules](../_contracts.md#shared-rules).

For example, if a note lacks tags, Index plans the missing field before it
builds the parent entry. The plan then covers both files.

## Workspace Layout

Retain the layout through discovery, selection and navigation projection. Validate the original observation under the lease before applying changes. Native Skill traversal stays at `.agents/skills`.

Discover registered outside inventory through that same observation. Keep exact selected logical coordinates distinct from physical aliases. Outside effects require the selected available registration, ordinary target safety and physical containment within it. Registration grants no package ownership or implicit package destination.

## Status And Boundary

This is the current Crystallized behavior for `index`. The [Interface](interface.md)
defines the public inputs and results. The [Technical Design](technical-design.md)
defines the implementation. The CLI is available as a public beta. Current implementation and release work
are recorded separately in CLI Development.

## Operation flow

The operation follows one complete typed flow:

```text
validated input
  -> one complete SourceCatalogue
  -> neutral generated-navigation formation and metadata coverage
  -> normalized logical selection and target closure
  -> expected generated bodies for every executable region
  -> ordered mutation plan retaining any not-established skipped region
  -> preflight
  -> dry-run or application
  -> verification and retained-recovery reporting
  -> one typed result
```

Index uses the [shared operation flow](../../shared-operation-contract.md#typed-operation-flow).
Reading and selecting sources grants no permission to write. The complete
selection, expected contents, ordered plan and preflight must succeed before
persistent effects begin. With unchanged bytes, current facts and inputs,
Index repeats the same selection, output order and semantic result.
A verified no-op is an observation and never creates a write effect.

## Forgiving Maintenance

Before building the generated rows, check the chosen roots, settings exclusions,
management and private routes. Keep exclusions in place. For every eligible
Markdown file, classify each field as present, absent, malformed or unavailable.
Derive only absent fields, keep existing spans and verify the resulting metadata.
Use the shared scaffold to add required ancestors to the intended membership,
then build direct-child navigation from the intended bytes.

The [maintenance design](../../technical-designs/forgiving-maintenance.md)
defines eligibility, defaults, scaffold content and the wire format. Route Init's
draft defaults and restoration policy don't apply. Completion permits no
replacement of supplied values, whole-file formatting, managed authored-content
changes or restoration. In eligible user-owned Skill packages, complete missing
root `name` and `description` in `SKILL.md` and missing ordinary Markdown
metadata. Never create package entrypoints.

If a maintained folder has only a README as its
[entrypoint](../../../framework/markdown/compatibility.md#accepted-new-cli-entrypoint-filenames),
update only `## Entries`. Keep existing frontmatter and use the first heading when
the description is missing. A README with no page beside it and no `## Entries`
stays as it is until there is something to list. An existing catalogue keeps its
role, so a README beside it still follows the rules for a normal page.

If the loader names an earlier entrypoint of a registered folder, name the folder
and that file, and advise `open-forge route include <folder>`. Index doesn't
change the row, because loader rows outside the main root are hand-written.

For a readable malformed ordinary source, follow the
[skip rule](../../technical-designs/forgiving-maintenance.md#malformed-input).
Omit its row and leave its bytes and dependent work untouched. For a malformed
entrypoint, this includes its own generated region. Keep independent siblings
and branches in the plan. A page that is not UTF-8 text and a native Skill without
valid metadata are skipped the same way. Unavailable or unsafe inputs keep their
separate checks.

Within a registered outside directory, use generic `Workspace` defaults. Keep
permission to read metadata and maintain bounded `Entries` separate from
permission to complete fields. Neither file-only inclusion nor an authored
link leaving the tree allows maintenance. The row of a page that is itself a link
only has the link's file name, unless a line already lists it. That line stays. The
file behind the link isn't read.

## Route Sharing

Before formation, read `framework.gitIgnoredRoutes` from the ownership lock.
Each record pairs a private directory with its shared direct entrypoint. Apply
[route sharing](../../shared-operation-contract.md#route-sharing) even to
explicit operands. Exclude nested private entrypoints and overwrite metadata
from reads for projection and never write the omitted files.

An absent lock or absent records mean no privacy policy. An unreadable or invalid
existing lock blocks Index without effects, and the message names the lock and
says to restore it. Validate recognized paths and records and recheck the exact
lock under the workspace lease before writing. Index doesn't interpret general
Gitignore rules for the context folder. Below a registered outside folder it
leaves out what those rules name and every repository of its own, as the
[maintenance design](../../technical-designs/forgiving-maintenance.md) describes. Other local readers, including
Context, Find and References, still see private content.
[Install configuration](../install/behavior.md#configuration-planning)
sets up or restores the record.

## Selection

Collapse repeated `--dry-run` flags into one Boolean choice. Resolve the
[workspace](interface.md#workspace) through the
[global flags](../shared/global-flags/behavior.md) and check it before resolving
routes. A directory alone doesn't establish a Loader or topology.

Build one complete `SourceCatalogue`. Keep the intended sources, topology, Loader,
confirmed alias groups, ambiguities and issues together. Use the immutable
[formation](../../technical-designs/generated-navigation.md#formation) for
selection and projection. Form the topology without reading document bodies
or generated lines. Keep the selection, findings, status and write policy in
Index.

Apply the [source selection rules](interface.md#selection) to direct routed
relationships. Resolve parent and descendant dependencies before planning.
Complete eligible rooted gaps first. A gap without a qualifying chain keeps
a complete lower tree detached. If a leaf's exposing chain can't be established
safely, block the request.

Without a Loader, form zero intended roots. An exact registered selection can
still complete its required chain within its known outside directory. Never
add the Loader as the anchor's exposing parent. Don't read unrelated outside
metadata through primary roots. Bare Index leaves unlisted outside trees
untouched. If a required outside directory is unavailable, block the selected
effects without changing the primary layout or widening selection.

Resolve [overwrite references](../shared/source-references/behavior.md) to
their bases before projection and planning. Union the resulting selections,
then apply the [physical identity rules](interface.md#physical-identity-conformance)
before sorting targets by workspace-relative containing-file path in ordinal order.

### Skill catalogues

After default, Loader or entrypoint selection, use the existing formation to
find native Skills structurally reachable under `.agents/skills`, including
routed scopes. Check only the immediate child directories of each package for
`_{folder-name}.md`, `index.md`, `_index.md`, `references.md` or `_references.md`.
Add each catalogue's normal entrypoint selection once. If none exists, add
nothing. Keep the usual physical `WORKSPACE` containment, order, alias and
ambiguity checks.

Don't follow authored Markdown links, recurse through gaps or scan the
workspace for catalogues. This search leaves Loader and runtime route facts
unchanged. A native `SKILL.md` is never a target region, even if it has an
authored `Entries` section. Keep native metadata validation and the existing
safe-skip rules.

### Result selection

Record only safe logical sources. For automatic selection, record the Loader.
For explicit selection, record the resolved operands. Use the Interface's
finite origin and scope values. Discard raw operands and order sources by
path, then ID, using ordinal comparison.

## Projection

Use the [projection rules](interface.md#authoritative-projection) to validate
each target's direct children, route identities and authored metadata before
completing the plan. Include every eligible direct child regardless of working
files. Index takes no `--for` input.

Never treat a malformed supplied value as missing. A tag that can't be written
is left out of the row by name and doesn't make the page malformed.

Validate each destination and its containment before accepting the expected
[generated lines](interface.md#generated-lines), including the empty body.
Compare those bytes with the current body only after the shared Markdown
parser finds a unique [generated region](interface.md#generated-regions).
Once replacement is safe, replace the route rows, put them first and keep every
[line a person wrote](../../../framework/markdown/routes.md#generated-regions) after them.
Preserve all outside bytes except separately planned absent fields. See
[Markdown and byte handling](technical-design.md#markdown-yaml-and-byte-boundaries)
for parsing, compatibility, encoding and line endings.

For a missing section, add a heading and empty list to a copy using the file's
line ending. Parse it again. Require one complete section at EOF before planning
an insertion there. A missing Loader list uses the primary roots. An existing
empty list stays empty. Never infer outside membership from a registration.

## Complete Planning

Record every selected region's state before the first write. An unsafe target,
a failed read or a concurrent change prevents all updates. Independent safe work
proceeds only past a `MetadataSkipped` source or an ambiguous section. Keep an
unavailable region as `not-established`. If only malformed ordinary sources
need attention, return `incomplete` without effects.

For a readable file with an ambiguous section, record one
`GeneratedRegionUnsafe` warning and omit all edits to that file. Its parent lists
the file by what it says on disk. Preview warns
once for each skipped file and shows the safe edits.

Planning classifies each selected region as `update` when its current bounded
body differs from the expected body, or `unchanged` when the bytes already
match.

Unchanged regions are verified observations. They are never rewritten and do
not receive a new timestamp merely to represent a successful invocation.

Combine edits to each physical target into one final effect. Include every
expected body in the ordered plan. Create required entrypoints with their
final `Entries`, outermost first. Apply metadata and existing-region changes
in canonical order. Call no public commands.

## Dry-run parity

Use the same plan, expected state, no-follow checks and complete preflight
for preview and application. Stop a preview before creating any recovery,
staging or temporary file. Pass each planned update's exact before and
expected bodies to the [report](interface.md#text-by-level). Neither format
exposes unrelated authored bytes or private recovery material.
See [`--dry-run`](interface.md#--dry-run) for status and warning rules.

## Application and recovery

Immediately before application, recheck the complete plan's source and destination
facts under the workspace lease. Apply the [shared recovery rules](../../shared-operation-contract.md#recovery-and-cleanup-boundaries).
For Index, only existing-target `Replace`, `ReplaceGeneratedRegion` and
`Delete` effects need preparation. Create-only and no-op plans don't resolve
recovery storage. A collision or failed bundle check blocks all effects.

Successful preparation starts application. If a target then changes, stop new
effects, report `index.target-changed-during-apply`, leave that region
`not-started` and keep the final bundle. Report an unexpected concurrent
edit as residual state and keep the edit.

Immediately before each replacement, recheck volatile facts and the final
leaf without following it. Replace the file with its complete planned bytes
in the same directory, then verify them. Never edit in place or fall back to
a weaker write after an identity or atomicity check fails.

After all effects complete, the operation rebuilds the selected authoritative
projection and verifies every available selected generated body against the
original expected bytes and canonical, automatic, and physical identities.
For a skipped `Entries` section, require the same source, physical path, reason
and cause. An original skipped metadata region may remain unavailable only for the same
source, parent, metadata problem, and exact cause. A new skipped source, a
read or unsafe failure, a changed identity, or a body mismatch fails fresh
validation; the operation never ignores all fresh findings or skips every
unavailable region.

If application or verification fails, stop new effects and report `failed`
with every residual target and bundle. An interruption gives `cancelled`
unless a stronger failure applies. After preparation and before bundle deletion,
keep the verified bundle and report its exact path on either outcome. A hard stop after closed-file readback can
leave complete old or new files and bundle evidence. There is no directory
entry, storage or power-loss durability promise.

### Recovery results

After whole-command verification, delete only this operation's recognized
bundle and map the result. `Deleted`
with `Removed` gives `removed` and, absent other findings, `completed`.
For `Failed` with positive `Retained`, report
`index.recovery-artifact-retained`, the exact path and cleanup guidance.
This gives `completed-with-warnings` unless a stronger finding applies.
For `Failed` with `Unknown`, report `index.recovery-failed`, `failed` and recovery `unknown`.
Keep `Blocked` and `Cancelled` as neutral M1 facts until Index maps the event.

Use `not-required` for preview, a no-op or no existing target. Use
`not-created` for required recovery when creation was never confirmed.
`retained` requires confirmed presence and the exact path. When the outcome can't be established, use
`unknown` and include a path only when M1 gives one exact observed or expected
support path. Otherwise use `null`. Never infer current file contents from a
bundle. A fresh run plans from current facts and converges when the state
is safe. Index saves no undo instructions.

## Shared Projection Consumption

Every later CLI write that can change routing or indexed metadata consumes the
same neutral formation and Generated Navigation projection facts. It does not
start a hidden subprocess or invoke the public parser recursively. The owning
mutation command supplies its intended post-write sources and owns its selection,
complete parent plan, ordering, command result, and orchestration through M1.
Index is not a universal coordinator, and Generated Navigation is never an
applier.

### Intended post-write state

A parent mutation first establishes its complete intended authored result. It
then builds generated-navigation effects from that hypothetical post-write
workspace before any persistent effect begins.

Automatic target selection includes exactly the generated regions whose
direct-child projection can change.

The accepted [`route move`](../route/move/behavior.md) and `route remove`
operations consider both current and intended topology so each affected
exposing parent is included: move includes its old and new parents, while remove
includes its old parent. A Loader projection is included when the selected
subject is a Loader-exposed category. These route operations own their subject,
ownership, reference, and complete mutation plans. Index supplies only the
public orchestration for its own command. The neutral formation and
generated-navigation projection supply shared facts and perform no mutation.

When either route operation selects a category, its category plan may contain
many physically contained entrypoints and resources, but the generated
projection remains one dependency of that operation's one plan and one
recovery/verification boundary. It is not a series of independently committed
leaf index operations, and `index` does not expose a category batch mutation
surface.

Creating an entrypoint includes its own canonical generated region and every
parent region needed to expose it.

Automatic maintenance is dependency-minimal. It does not select the explicit
command's descendant recovery closure or rebuild the complete workspace unless
the parent operation's intended effects require that complete scope.

### One parent mutation

Authored and generated effects form one complete preflighted parent plan.

Compatible changes to the same physical file coalesce into one exact file
replacement rather than competing writes.

A parent dry run includes every generated-region diff.

Application orders generated effects after the authored facts they depend on,
then verifies the complete parent operation.

Generated planning failure blocks before the first parent write. Generated
application or verification failure stops new effects, retains the verified
recovery bundle, and reports the complete parent mutation's residual target
states; it does not restore an earlier effect.

The parent result contains generated-navigation results as typed postcondition
evidence. Human output summarizes that evidence in ordinary language. JSON
keeps the complete structured evidence in the same result document.

Writing a generated body never schedules another indexing pass. An unchanged
automatic projection remains a verified no-op without creating an effect.

## Typed Result And Ordering

Form one typed result after preflight for preview, after verification or
recovery for application, or at an earlier failure. Include the ordered facts
for the request, resolved sources, target selection, topology and metadata
coverage, per-region changes, preflight and effects, verification, recovery,
residual state, findings, status and next actions. Renderers use that result
without rerunning Index or changing its status.

Use the [public report](interface.md#structured-output) for JSON. Keep
the internal region facts distinct from the fields printed at each level.
Each region records `source`, `action`, optional `beforeEntryCount`, optional
`expectedEntryCount`, optional `change` and `outcome` in that order.

A region with action `not-established` has no counts or change and outcome
`not-established`; `unchanged` has both counts, no change, and
`already-current`; `update` has a non-null expected count and a change. Its
before count is the number of lines with a link, including one that can't be read.
It is null when there was no section to count; human output renders that as
`unknown`, never `0`. Dry-run updates are
`not-requested`; an apply stopped before a target is `not-started`; known applied
but unverified is `applied`; known applied and verified is `verified`; and
unprovable disposition is `unknown`. Counts are exactly `regions`, `updates`,
`unchanged`, `applied`, `verified`; applied counts update outcomes `applied` and
`verified`, verified counts `already-current` and `verified`, and
`updates + unchanged <= regions`.

Order the 27 [findings](interface.md#findings-catalogue) by code in the
order of the catalogue. For a tie, sort `sourceOccurrence` with `null` first, then
positive integers in ascending order. Compare `source.path`, `source.id`
and `cause` ordinally, in that order.

Each finding takes its code's status. Precedence is `failed` > `cancelled` >
`invalid-input` > `blocked` > `incomplete` > `completed-with-warnings` >
`completed`. A completed result has no findings. An optional metadata warning
or retained recovery artifact can give `completed-with-warnings`. Choose the
typed next action from the status and first matching finding without
interpolating raw operands. The report follows the [Next rules](interface.md#next-rules).

## Behavioral Conformance

### Required cases

- Complete-catalogue, present/missing Loader, intended-root uniqueness, missing-
  intermediate detached, entrypoint, leaf, overwrite, repeated Boolean write-
  policy, duplicate, overlapping, compatible-alias collapse, incompatible-alias
  blocking, and deferred portable-equivalence behavior.
- Filesystem-derived direct children independent of current generated lines.
- Eligible ordinary absent-field completion, excluded observed-value fallback, strict native metadata, readable malformed skip behavior and supplied-value preservation.
- Declared `applyTo` patterns in the suffix after tags, no inherited-condition
  expansion, complete inventory independent of a task working-file set, and
  unchanged unconditioned entry lines.
- Canonical linked and empty entry lines, destination containment, ordinal
  ordering, and stable output bytes.
- Valid stale bodies, malformed bodies inside a valid heading body, and every invalid
  heading boundary.
- Byte preservation outside generated interiors and explicitly inserted absent metadata fields.
- Complete planning, exact dry-run diffs, independent safe-region execution,
  exact skipped metadata identity/cause, no persistent dry-run effects, and
  dry-run proof that optional warnings do not create recovery artifacts.
- Verified no-op behavior before bundle preparation.
- Existing-target bundle preparation and readback verification, unknown and
  colliding bundle protection, all-before-first-effect readiness, success-only
  cleanup, failure retention/reporting, and support-artifact nonrecursive scope.
- Expected-state changes before and during application.
- No-follow final-leaf observation before ordinary resolution, at initial
  preflight, under-lease revalidation, and immediately before each generated
  replacement, including a regression proving that Index never writes through
  or deletes a Library projection.
- Safe replacement, matching preparation enforcement, per-effect verification,
  complete semantic verification, residual preservation, interruption, and
  rerun convergence without automatic restoration.
- Automatic creation, metadata change, move, remove, Framework, and Extension
  plans against intended post-write state.
- Parent dry-runs and results that include generated effects without recursive
  command invocation, while preserving the owning command's one typed result and
  keeping Index orchestration and Generated Navigation facts in their accepted
  boundaries.
- Exact 27 finding-code/status mappings and order, status precedence, next-action
  matrix, reduced JSON order, region/recovery finite-state coherence, counts, and
  non-truncating generated-interior diff identity.

Direct tests should prove the relevant selection, projection, ordering, heading,
effect-planning, status, and no-op concerns. Focused integration tests should
use real temporary rooted and detached source trees, local recovery bundles
and drafts, filesystem failures, concurrency changes, and parent mutations. A
small suite that runs the built Native AOT process must prove parsing, exact
dry-run output, human and structured results, exit behavior, and packaged
execution. Current implementation evidence is recorded in Working Memory rather
than duplicated in this normative contract.
