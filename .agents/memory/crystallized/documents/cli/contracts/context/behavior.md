---
open-forge:
  description: Current technology-neutral closure, graph, projection, result, safety, and conformance behavior for `context`
  responsibility: Define how a context request resolves and forms one read-only result without selecting implementation technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Context, Behavior, Determinism, Graph, Projection, CurrentTruth]
---

# Context Behavior Contract

The Context Behavior Contract defines how `context` resolves a request and
builds one read-only result. For example, `--additions-only` compares two sets
of sources from the same invocation.

The [Context contracts](_context.md) follow the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

Carry the combined catalogue's layout, identities and authored inclusion rows
through loading, linked reads and output. Resolve loader links from its actual
directory and keep included aliases. Build one logical source per merged
outside target. Keep the first parent, authored row order and conditions even
when registration also lists the target. Inventory alone can't add a startup
source or make a working path match.

## Operation Invariants

- The same workspace bytes, source operands and flags must give the same
  physical layers, order, content, findings and status.
- Resolve only the requested sources and the relationships the Framework
  exposes. Route order, tags, link proximity, graph structure and goals written
  in prose can't decide relevance or give a source more authority.
- Keep each invocation independent. Follow the [limits on state and effects](interface.md#non-goals).
  A read creates no mutation plan.

## Request Resolution

### Workspace And Source Identity

Use the exact workspace from [Global CLI Flags](../shared/global-flags/behavior.md)
for every operand and local link. Resolve IDs, paths, collisions, display names
and overwrite pairs under [Source References](../shared/source-references/behavior.md).
Reject lexical and physical escapes.

Cross-platform physical identity and containment prevent aliases from creating
duplicate or unsafe nodes. The CLI Architecture defines the accepted case,
Unicode, alias, symlink, hardlink, canonical-identity, and filesystem
realization; this behavior requires the safety property without changing it.

### Startup-Required Closure

Resolve the sources required at task start or resume in
[Framework loading order](../../../framework/routing/loading.md#loading-order).

1. Read the canonical workspace entry and Loader.
2. Follow visible #LoadNow and #KeepInMind entries through loaded parents in
   generated order. For a loaded entrypoint, apply its child loading rules.
3. Place each valid overwrite companion immediately after its base.

Both tags use the same parent and scope boundaries. Neither activates an
otherwise unselected ancestor or scope. Inactive continuity metadata does not
make this closure incomplete solely because it exists elsewhere in the workspace.

### Explicit Route Closure

For each explicit source that has valid route meaning, resolve and add this
closure:

1. Missing parent entrypoints needed to establish the route and inherited
   `Axioms`.
2. The selected source.
3. Its overwrite companion when present.
4. Visible #LoadNow and #KeepInMind descendants exposed by each entrypoint in
   the selected ancestor chain.
5. Applicable scope-local loading required by the current Framework contract.

An explicit source does not activate unrelated sibling or descendant scopes.
For an exact path without a route, include the supported file and any valid
overwrite. Record the exact-path selection and absence of a route. Don't infer
a parent chain, inherited `Axioms` or other route facts.

For several sources, resolve each parent chain separately. Keep each route's
scope, authority and reasons for inclusion separate when combining physical
layers. Route order can't resolve a conflict.

### Invalid And Blocked Resolution

For a known source with unrelated structural findings, continue only if you can
identify both the safe context and what couldn't be checked. Apply the
[result rules](#results-and-failures) to unknown, ambiguous or unsafe references.

## Included Source Reading

Resolve each included destination relative to the catalogue that lists it.
Follow linked Markdown catalogues and read each physical file once. Including
a leaf doesn't start a folder scan. The shared reader gives Context, Find,
References and Route List the same included files.

Selecting an included catalogue exposes its applicable required descendants.
Inherited row conditions apply along its complete parent chain. The authoring
reference is an ordinary explicit operand with an optional overwrite, without a
startup loading reason.

## Working-Path Applicability

Resolve the complete set of [working paths](interface.md#path-scoped-applicability)
lexically against the selected workspace. Reject any path that escapes it.
Match each distinct path once, including planned files. Never infer paths from
Git, earlier invocations, open files or dependencies.

Apply the Framework's [file conditions](../../../framework/routing/loading.md#file-conditions)
top-down. Test only entries reached by a loading tag, a requested source or a
followed link. For an automatic read, at least one path must match the full
chain. Patterns within one condition are alternatives. A child without a
local condition still inherits every ancestor condition.
Use the base's conditions for its overwrite. A match can't open a hidden
ancestor.

For a directly requested or referenced nonmatch, load only the ancestors
needed to read it. Don't automatically load its descendants. Without working
paths, defer conditioned entries that a loading tag would include. Keep each
pending condition for the report. If malformed metadata prevents evaluation,
use the existing metadata finding and incomplete coverage rules.

After resolving the closure and any followed links, collect the
[on-demand matches](interface.md#on-demand-matches) for the same working paths.
Report each source once. A match never joins the closure.

## Additions Beyond Startup

Before resolving sources, apply the [flag repetition rules](interface.md#operation-specific-flags).
For `--additions-only`, require a source operand. Compare only the sets from
this invocation, regardless of what the caller kept from an earlier run.

1. Resolve startup alone, then startup with the requested sources. If you have
   working paths, use the same complete set for both. Otherwise use the
   unfiltered calculation.
2. If link expansion is requested, expand both sets to the same depth.
3. Subtract the startup set from the combined set in order. Exclude a source
   reachable from startup even if a requested route also links to it.
4. Keep the source blocks and findings that explain the additions. Only a
   completely resolved difference can give a [completed empty result](interface.md#additions-beyond-startup).

## Content Graph

Every invocation builds an in-memory graph from the workspace sources needed by
the request. The graph contains:

- Parsed Markdown sources.
- Route and parent-child relationships.
- Loading relationships and inclusion reasons.
- Scope placement.
- Base and overwrite relationships.
- Named sections and source ranges.
- Explicit contained local Markdown links.

Build the graph from human-readable files and discard it after forming the
result. It prevents duplicate parsing and keeps cycle handling consistent.
Other operations can reuse the builder for tag search, checking, indexing,
link repair, move and remove. A quick operation such as `status` shouldn't
build the complete graph. The [CLI Architecture](../../architecture.md)
defines the source structure. The graph never becomes a separate source of truth.
Its lifetime doesn't dictate a private storage format.

## Current Facts And Coverage

The operation may inspect the human-readable workspace sources required by the
resolved request and the relationships represented in the invocation graph. It
must preserve enough current facts to establish:

- The selected workspace and source identities.
- Route parents, selected targets, visible loading, scopes, authorities, and
  inclusion reasons.
- Logical sources and their base-first physical layers.
- Parsed headings, visible heading text, source forms, levels, canonical-form
  evidence, named sections, and section boundaries.
- Explicit local link destinations, incoming links, fragments, external links,
  containment, and resolution findings.
- Exact authored frontmatter and body bytes when those projections are selected.

Check coverage separately for selection, links and requested content. Keep
a record of what couldn't be checked. If that gap can affect selection,
requested content or safety, the result can't be complete.
A projection must never hide a missing startup dependency or make an incomplete
addition look complete.

## Selection And Result Formation

### Closure Before Projection

Resolve startup and requested routes before following links. Apply any
startup subtraction after expansion. Combine the sources in order, keeping
each logical source's physical layers. Project content only after this step.

### Link Traversal

Use the complete pre-expansion closures as the starting points for the
[requested depth](interface.md#explicit-link-expansion). Parse destinations and fragments
under the Framework Markdown and path rules. Exclude links hidden in code
fences or unsupported syntax.

Use the shared resolver for [comment links](../shared/source-references/interface.md#comment-links)
and their fragments. Apply the same depth, deduplication and target reads.
A comment alone never requires a read or creates a route.

Check contained non-Markdown files before selecting Markdown sources. Keep
failed line and symbol checks separate. For each local Markdown link, resolve
the target relative to its source. Check physical containment before selecting
a target inside or outside the primary content locations.

Detect cycles and record every incoming link, including links to an overwrite
layer. Resolve the complete logical source even when the link names the
overwrite. Apply the same content projection to route and link selections.
Follow the [link rules](interface.md#link-rules) for unchecked URLs, file
observations and targets without a source ID.

### Projection

Apply the [requested parts](interface.md#content-projection) in the Interface's
fixed order. Keep the exact authored bytes separate from generated metadata.
Don't rerun selection, link expansion or completeness checks.

Use the same structural heading nodes, text, levels, forms and ranges for the
outline and [exact sections](interface.md#exact-sections). Check matches in
each physical layer separately. Keep both layers when both match. Never choose
among several matches within one layer. Only complete inspection of every
relevant layer can show that a section is absent.

### Overwrite Layering

Use the [shared overwrite rules](../shared/source-references/behavior.md#overwrite-resolution)
to form one logical source. Keep the physical paths and route identity for
[output in layer order](interface.md#overwrites).

### Ordering And Deduplication

Use Framework loading order for the startup-required closure. Append explicit
route closures in operand order, preserving each route's parent, target,
#LoadNow, #KeepInMind, and overwrite order. Append sources reached by following
links in stable breadth-first order by link depth, source order, and document
link order.

For every repeated relationship:

- Emit the source at its first canonical position.
- Retain every inclusion reason.
- Do not repeat authored content.
- Do not treat later selection as higher authority.

Keep routes, loading, scopes, authority and link relationships distinct from
paths, source identities, physical layers, document order and inclusion reasons.

## Results And Failures

Use the [shared status and exit codes](../shared/result-coordinates/interface.md#status-exit-and-stream-coordinates).

- Form `completed` only when resolution, required inspection, requested
  relationships, and requested projections have no unresolved finding. A fully
  resolved zero-source additions difference and an empty heading outline are
  explicit completed results.
- Form `completed-with-warnings` when resolution and inspection are complete but a safe
  finding remains, including a requested section proven absent from one or more
  completely inspected logical sources or an exact target case mismatch.
- Form `incomplete` when safe content is available but a requested relationship
  or projection cannot be established completely, including missing local
  targets, broken fragments, invalid link encodings, unreadable required layers,
  incomplete source inspection, ambiguous sections, or encountered conditioned
  entries deferred because no working paths were supplied.
- Form `invalid-input` for command input or a selected route outside the accepted
  grammar, including an unknown reference, invalid `--content` grammar, invalid
  operation-flag repetition, `--additions-only` without a route, or zero link
  depth. Invalid input stops before operation resolution.
- Form `blocked` when a safe context boundary cannot be established, including
  ambiguous or unsafe source identity, containment, local-target identity, or
  overwrite identity or boundary.
- Form `failed` when an unexpected internal failure prevents normal completion.
- Form `cancelled` when the caller cancels or interrupts before completion.

For multiple ordinary conditions, choose the highest applicable safety or
coverage status in this order: `blocked`, `incomplete`, `completed-with-warnings`,
then `completed`. Preserve every independently safe source and observation that this
boundary allows, and never hide a broken edge. Failed and cancelled retain
their event meanings rather than being replaced by an ordinary finding status.

Build one typed result with the workspace, sources, closures, flags, counts,
findings, limits, view and content. Keep the exact authored bytes, source and
layer order, inclusion reasons and projection coverage. Include the
[working paths and applicability facts](interface.md#json-data-by-level).
Choose the [next action](interface.md#next-rules) from all findings before
filtering by detail or severity.

Text and JSON use that result without rerunning selection, parsing, projection
or verification. Rendering can't change status, completeness, safety or exit
codes. Never silently truncate, summarize, normalize or repair the sources.
Never choose among ambiguous source identities.

## Conformance Evidence

The mandatory caller-visible coverage is listed in the [Interface Contract](interface.md#verification).
Technology-neutral conformance should additionally establish the mechanics
behind those facts:

- Direct tests should prove invocation graph construction, startup and explicit
  closure selection, startup-relative additions, link-depth traversal and cycle
  termination, projection formation, base/overwrite layering, ordering,
  deduplication, completeness, repetition rules, canonical mixed projection
  order, empty results, external unchecked observations, safety/coverage
  precedence, and each semantic status condition.
- Applicability evidence should cover the complete repeated working-path set,
  OR within each condition, AND across ancestor conditions on the same path, OR
  across paths, pending conditions without `--for`, nonmatching explicit or
  referenced sources, hidden ancestors, adjacent overwrite companions, and the
  same filtered startup and combined closures for `--additions-only`.
- Verify pending-condition limitations and `pendingConditions` at every detail
  level, including paths-only projection, while preserving the schema-3 envelope.
- On-demand evidence should cover `visible` and `workspace` scopes, route
  order, chain matching on one path, case-insensitive matching that keeps the
  supplied spelling, the exclusion of loaded sources and overwrite companions,
  `--additions-only`, an empty `onDemandMatches` for a nonmatching path, and
  unchanged status, findings, counts, and exit code.
- Focused integration tests should use real temporary workspaces to cross the
  filesystem, route, Markdown, overwrite, source-identity, link, and containment
  boundaries named by the Interface Contract.
- Repeat invocations with unchanged input should produce the same semantic
  result without relying on retained state.
- Human and structured renderers should consume one result, including partial
  safe output and findings, without rerunning operation stages.

Gate 5 requires executable checks for parsing, output, exits and packaged
execution. See the [verification design](technical-design.md#verification-design)
for the Native AOT requirements and the evidence needed for acceptance. These
requirements don't establish that a suite, schema, exit mapping or packaged
implementation exists.

## Related Current Sources

- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
- [Routing Model](../../../framework/routing/model.md)
- [Route Scope And Inheritance](../../../framework/routing/scope.md)
- [Routing Paths And Identity](../../../framework/routing/paths.md)
- [Overwrite Customization](../../../framework/routing/overwrites.md)
