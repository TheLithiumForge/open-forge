---
open-forge:
  description: Accepted current technology-neutral contract for deterministic route create resolution, effects, safety, recovery, and conformance
  responsibility: Define how route create resolves current facts, forms one complete result, applies bounded effects, and recovers safely
  tags: [Memory, Crystallized, CLI, Release, Command, Behavior, Route, Create, Template, Mutation, CurrentTruth]
---

# route create Behavior Contract

Route Create plans the new file and its parent navigation together before writing either.

See the [Route rules](../_route.md#shared-rules). The [Interface](interface.md) defines repetition, the seven statuses, streams and report contents.

## Workspace Layout

Build destinations from the layout and stop ancestor traversal at the relevant primary content root or selected outside anchor. Apply ordinal authority checks and revalidate the layout under the lease.

For an exact outside destination, retain its available registered boundary and existing recognized anchor through discovery, planning and verification. One existing canonical or recognized compatibility entrypoint can supply that anchor. Preserve its filename and create no canonical sibling. Missing and ambiguous anchors remain blocked. A missing declared catalogue destination in the Loader does not replace outside admission when exactly one recognized anchor exists. Keep that authored row unchanged and retain other Loader safety boundaries. Stop ancestry at that anchor, preserve unlisted membership and add no Loader row. Keep implicit package permission separate from explicit route maintenance. The same observation must support each selected physical target before snapshots and effects.

## Operation Invariants

- For the same workspace bytes and explicit input, resolution selects the same
  target, forms the same intended destination and generated navigation, and
  returns the same semantic result. See [Purpose](interface.md#purpose).
- The operation creates one ordinary routed Markdown file inside one existing
  recognized route root. Primary roots retain Loader recognition, while outside roots use their available registration and existing anchor. It may create a missing intermediate directory
  chain and canonical entrypoints below that root, but it never restores the
  root anchor itself. See [File Target](interface.md#file-target).
- The destination has its own explicitly supplied metadata in the workspace's
  form, possibly empty, and independently maintained content. Template frontmatter,
  route identity, ownership, future changes,
  receipts, origin fields, update relationships, and hidden ownership markers
  do not transfer. See [Destination Metadata](interface.md#destination-metadata)
  and [Template Selection](interface.md#template-selection).
- The operation never overwrites an existing target. An identical complete
  result is a verified no-op; a different existing target blocks. See [Existing
  Target](interface.md#existing-target).
- The parent generated navigation is planned from the hypothetical post-create
  workspace and belongs to the same complete operation as destination creation.
  See [Generated Navigation](interface.md#generated-navigation).
- Planning establishes one complete safe plan before the first persistent
  effect. One blocker prevents every effect; there is no partial-application or
  best-effort mode. See [Planning And Effects](interface.md#planning-and-effects).
- A normal creation with description and tags supplied, valid Template
  instantiation, safe dry-run with planned changes, generated-navigation effect,
  or verified identical-target no-op is `completed`. Omitted optional metadata
  forms the Attention2 `route-create.optional-metadata` warning and the public
  `completed-with-warnings` result. Recovery deletion still forms
  `completed-with-warnings` only after successful final verification when the
  artifact is positively observed as `Retained`. A warning alone creates no
  directory or file effect; no-op classification requires no planned directory
  or file changes.

## Request Resolution

Request resolution establishes one explicit workspace, one ordinary-file target,
zero or more valid destination metadata fields, and at most one valid Template
before planning can continue. Omitted optional metadata is accepted; supplied
blank or invalid values remain invalid.

Check the [command flags](interface.md#flags) and bind [metadata values](../_route.md#metadata-flags) before planning. Create has no wizard or automatic mode.

### Source references

The [CLI Source References Behavior Contract](../../shared/source-references/behavior.md) determines whether an existing-source
reference is an automatic ID or an exact `./<workspace-path>` path. It defines ID
segments, exact-path detection, quoting, containment, source identity, spaces,
Unicode, collisions, overwrite identity, and canonical reporting. `route create`
adds only the mapping from a target ID to one ordinary Markdown path described
in [File Target](interface.md#file-target). It does not guess another target
shape from filesystem coincidence.

The exact target path is normalized to the selected workspace’s canonical
workspace-relative reporting form and must remain lexically and physically inside
that workspace. A directory, Loader, recognized entrypoint, overwrite
companion, native `SKILL.md`, non-Markdown resource, unsafe identity, path escape, or
other unsupported kind cannot become the ordinary-file target. Backslash input,
case compatibility, filesystem aliases, and exact physical identity follow the
accepted CLI Architecture boundary recorded in [Interface Status And
Authority](interface.md#status-and-authority).

### Parent route

The resolver first classifies the target's nearest existing route root. An
existing Loader-recognized primary root or available registered outside anchor admits a missing intermediate chain below it.
The resolver records planned missing directories, from outer to inner,
and canonical entrypoints without writing. Each planned entrypoint uses that
folder's automatic ID as its heading, inherits Axioms from the accepted root
route, and has generated `Entries` containing only its direct children.

An existing recognized parent retains its one recognized entrypoint. A safely
existing ordinary directory below the recognized root may receive a new
canonical entrypoint; it need not be recreated. Canonical and accepted
compatibility entrypoint names are recognized input; existing entrypoint
filenames remain the parent representation. The command does
not rename, normalize, or choose among multiple recognized entrypoints.

Use the [file target rules](interface.md#file-target) to distinguish an unknown root from a missing required parent. Check for a conflicting child entrypoint or another source with the same route identity. An exact path resolves source selection only. It can't make an ambiguous route or indistinguishable child identities safe.

An orphan overwrite companion at the intended base path is a blocking fact. The
operation does not adopt, delete, or reinterpret it. The [Overwrite
Customization](../../../../framework/routing/overwrites.md)
contract remains authoritative for the pair's identity and ownership boundary.

### Destination metadata

The resolver accepts omitted `--description` and `--tag` values. It rejects an
empty or whitespace-only supplied description, an empty supplied tag, a
duplicate exact tag, a tag that violates canonical tag syntax, or a tag with a
`#` prefix. It retains repeated tag argument order. It records the
`route-create.optional-metadata` Attention2 warning when description or tags are
omitted; it does not replace them with inferred values.

It adds `responsibility` only for a non-empty value. It omits the field for the
exact empty value `--responsibility ""` and rejects a whitespace-only value.
There is no destination-removal flag because the destination does not yet
exist. The resolver validates supplied syntax and values only; it does not
derive, correct, summarize, or judge values from the target, parent, Template,
body, or another routed source. See [Destination Metadata](interface.md#destination-metadata)
and [Errors](interface.md#errors-and-boundaries).

`--apply-to` supplies the expressions described in Request Resolution. The
resolver writes the resulting atomic patterns as a quoted-string `applyTo` list
in the workspace's form. Supplied fields and their value grammar remain
unchanged. Omission leaves the field
absent and does not add an `optional-metadata` warning.

### Template resolution

When `--template` is omitted, no Template source is selected and the intended
destination is metadata-only unless its selected route or component contract
requires more content.

For `--template`, resolve the existing source and check [Template eligibility](interface.md#template-selection) before copying. Strip its own frontmatter. Copy the body without evaluating or replacing prompts. Keep no origin, receipt, update relationship or hidden ownership marker. This implements [one-time instantiation](../../../../framework/primitives/templates.md) for Create.

## Current Facts And Coverage

The source universe is the selected workspace and the bounded route and source
facts needed to prove one complete creation plan:

- The requested target reference, its resolved target ID and canonical ordinary
  Markdown path, its parent folders, containment, and physical identity.
- The classified existing primary root or registered outside anchor and every folder relationship needed to
  establish the final parent, including the missing intermediate chain,
  canonical or compatibility representation, missing or duplicate entrypoints,
  child-entrypoint collisions, route-identity collisions, and orphan overwrite
  evidence.
- The automatic IDs, inherited Axioms, direct-child topology, and expected
  canonical entrypoint bytes for each new intermediate folder.
- The current target path, any existing bytes or unsupported path kind, and the
  current explicit metadata and Template input used to form intended bytes.
- The selected Template's base source, exact classification, frontmatter/body
  boundary, route, and overwrite relationship when a Template is supplied.
- Each existing generated boundary and the authored metadata of every direct
  routed sibling needed by the complete projection. Omitted destination
  description and tags remain absent in these facts; no ancestor receives leaf
  metadata by inference.
- The current generated body as comparison input, without treating it as the
  source of route identity or metadata.
- Recovery-bundle storage, preparation, provenance, and collision facts, and
  expected-state facts for every planned existing replacement.

Filesystem topology and authored metadata, rather than current generated lines,
define the expected navigation. The complete [Index Behavior Contract](../../index-candidate/behavior.md)
projection derives each direct-child set, uses only metadata that actually
exists, produces canonical generated lines, orders them by canonical
containing-file-relative destination using ordinal comparison, and compares each
expected body with its current heading-owned body. It never fabricates
description, tags, or responsibility for a child or copies leaf metadata to an
ancestor.

Fact coverage is complete only when the root, missing-chain topology, every
required Entries boundary, sibling metadata, target identity, Template identity,
containment, and expected state are safe to use. If safe facts are available but
required inspection or planning coverage cannot complete, result formation is
`incomplete` and no write begins. The operation does not use incomplete coverage
to create a partial plan. Ambiguous Entries headings, unsafe destinations,
unsupported identities, orphan or ambiguous
overwrites, or another unsafe or ambiguous safety or authority fact make the
complete request `blocked` before writes. A missing Entries section and a sibling
that can't be read follow the
[Route navigation rules](../_route.md#generated-navigation). An unknown root remains the
invalid-input boundary stated above. The operation does not repair an ambiguous
Entries heading or continue with unsafe facts.

The operation resolves these facts from the current workspace before planning
and rechecks every target, source, Template, route, and collision fact
immediately before application. Parser, serialization, filesystem, and
physical-identity mechanics follow the accepted CLI Architecture.

## Selection And Result Formation

Selection forms one complete intended destination before it forms generated
effects:

- The destination frontmatter contains only the explicitly supplied destination
  metadata in the workspace's form. Omitted fields are absent. Empty metadata
  is valid, including an empty mapping in scoped form.
- Without a Template, the destination contains only that canonical frontmatter
  and the canonical trailing line ending, unless the selected route or
  component contract requires more content.
- With a Template, the destination contains the explicitly supplied destination
  frontmatter followed by the copied Template body after the Template
  frontmatter has been removed. Placeholder substitution, Template metadata,
  and continuing Template lifecycle state are absent.
- The expected generated regions are then formed from the hypothetical
  post-create workspace through the complete Index projection. They expose each
  direct child from its actual identity and supplied metadata and change no
  authored bytes outside bounded generated interiors.

Compare both destination and generated navigation with current bytes. Apply the [existing target rules](interface.md#existing-target). Only a match on both gives a verified no-op with no affected path or bundle.

The operation returns one typed result. It forms the public semantic result
according to [Semantic Results](interface.md#semantic-results):

- `completed` is formed when dry-run establishes the complete safe plan, or when
  application and final verification complete, including normal creation with
  description and tags supplied, valid Template instantiation,
  generated-navigation effects, and an identical-target no-op without an
  optional-metadata finding. A safe dry-run with planned changes is also
  `completed` when that finding is absent.
- `completed-with-warnings` is formed when description or tags are omitted and
  the `route-create.optional-metadata` Attention2 finding is emitted, or when
  post-verification recovery deletion returns `Failed` with positively observed
  disposition `Retained`. Planned changes, valid Template prompts,
  generated-navigation effects, and authoring-quality questions do not form it.
- `incomplete` is formed when safe facts are available but required inspection
  or planning coverage cannot complete. No mutation begins.
- `invalid-input` is formed for command input, metadata, Template reference, flag use,
  or target shape that does not follow the Interface.
- `blocked` is formed when a valid request cannot establish or apply one safe
  complete creation plan because safety or authority is unsafe or ambiguous.
  No mutation begins.
- `failed` is formed for an unexpected application or verification failure after
  a persistent effect begins, or post-verification recovery deletion
  `Failed`/`Unknown`. `Failed`/positively observed `Retained` is the distinct
  recovery `completed-with-warnings` case.
- `cancelled` is formed when the caller cancels before completion and no
  unexpected application or verification failure changes the result.

The result retains workspace and selection facts, target and parent identity,
metadata, Template evidence, intended and generated effects, dry-run,
recovery-bundle and application facts, verification, bundle provenance, and
retained partial-state facts, changed and residual targets, coverage observations
and availability conditions, semantic status,
completeness and safety state, and at most one required `Next:` action when
applicable. It does not contain a diagnosis or recommendation. Human and
structured renderers consume this one result and do not rerun resolution,
planning, application, or verification.

For ordinary operation conditions, status precedence is
`blocked` > `incomplete` > `completed-with-warnings` > `completed`. Invalid input stops before
operation resolution and forms `invalid-input`. Failed and cancelled results retain
their event meaning.

## Effects

The operation follows one visible typed mutation flow:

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

The complete plan is ordered as `Directory*` outer-to-inner, `Entrypoint*`
outer-to-inner, the new `RoutedFile`, and then existing `GeneratedRegion*`
replacements in deterministic path order. It contains no Loader-root creation,
Template semantic adaptation, sibling formatting, overwrite-companion change,
or authored change outside planned generated interiors. A blocker prevents
every effect.

### Generated projection

Plan the destination and every new intermediate entrypoint first. Then use [Index](../../index-candidate/behavior.md) to project only the generated regions that depend on that intended state.

The new file's own authored `applyTo` set, when supplied, is projected after
tags using the suffix defined by the [Index Interface Contract](../../index-candidate/interface.md#generated-lines).
Index does not synthesize inherited patterns into that entry.

The complete plan blocks before writes when an existing Entries boundary is
missing or duplicate; when a direct sibling has malformed metadata or lacks required readable facts; when a
destination is unsafe; or when another Index projection blocker exists. It
never creates a file or intermediate route that cannot safely represent its
direct children.

Every planned generated replacement preserves its heading and every byte
outside the bounded generated interior. Authored sources and overwrite
companions remain unchanged unless a planned generated interior is the only
machine-owned region affected.

### Dry-run and application effects

Dry-run and application use the same resolved request, current facts, intended
destination and entrypoint bytes, generated projection, ordered planner,
expected-state facts, preflight, and status formation. Stop the [dry run](interface.md#dry-run-and-apply) before any persistent effect, including bundle creation and formatting. Apply only planned effects in order. Create directories, entrypoints and the destination only at safe absent paths. Restrict existing-file replacements to the generated body.

Compatible changes to one physical generated target are one planned exact
replacement, not competing writes. Generated effects depend on the authored
destination facts and are applied as part of the same parent mutation. A
generated planning failure blocks before the first parent write. Before
post-verification deletion begins, a generated application or verification
failure stops new effects, reports ordinary effect facts and the actual residual
draft or final path, and does not restore an earlier effect.

## Safety And Recovery

### Authority and recovery bundle

The request doesn't allow overwrite, force, adoption, deletion, ownership changes, heading repair or unrelated formatting. See [Dry Run And Apply](interface.md#dry-run-and-apply).

Check each new directory, entrypoint and destination path for collisions. Follow [Route recovery and retries](../_route.md#recovery-and-retries) for preparation, failure and cleanup.

### Revalidation and verification

Immediately before application, the operation rechecks every target, source,
Template, route, collision, generated-boundary, and expected-state fact. It
applies complete planned bytes through the accepted safe replacement boundary,
verifies each effect, and then verifies destination identity, explicit metadata,
copied body or metadata-only state, parent route exposure, and complete
generated navigation. It never falls back to a weaker replacement after a
safety or identity check fails.

### Failure, interruption, and concurrency

Partial or uncertain effect state is reported from observed per-effect facts.
An unresolved effect remains uncertain and is never presented as absent,
verified, or fully completed.

An unexpected application or verification failure after a persistent effect begins is `failed`, even if reporting residual state succeeds. Cancellation before completion is `cancelled` unless a stronger failure applies.

## Presentation Relationship

One typed result feeds text and JSON at every detail level. The exact public blocks, minimal-detail retention
rules, Template identification, changed-path reporting, and structured fields
remain in [Human Output](interface.md#human-output) and [Structured
Output](interface.md#structured-output). Presentation selection does not change
target resolution, planning, effects, verification, observations, availability
conditions, semantic status, or process result.

`--format json` disables prompts and renders the same complete result without rerunning
any operation stage. minimal-detail and structured results
retain at most one required `Next:` action. Exact structured schema fields and
compatibility rules are defined by the [Shared Result
Coordinates](../../shared/result-coordinates/interface.md).

The human renderer does not name successful internal stages by default.
`--detail debug` and structured output may expose planning and preflight evidence
under the shared output contract. Human rendering uses warning findings for the
`completed-with-warnings` semantic status while structured output retains the
status value `completed-with-warnings`. minimal-detail rendering retains the workspace, selection method, and
target identity when available, preview or application mode, status,
completeness and safety, supplied Template identity, affected paths,
generated-navigation effects, and exact preview effects or diffs, with at most
one required `Next:` action. Structured rendering retains the same identity and
next-action limit. Complete results have no `Next:` action. Incomplete and
direct errors name corrections; failed and cancelled results name ordinary
recovery when needed. Presentation does not add diagnosis or recommendations.

## Conformance Evidence

Gate 5 executable proof must cover the complete Interface and Behavior without
introducing a permanent requirement-ID system or changing accepted Architecture.
Public input and output evidence is listed in
[Interface Verification](interface.md). The following evidence
covers the semantic, projection, effect, safety, recovery, and process
obligations:

- Existing-root classification, unknown-root invalid-input behavior, missing
  intermediate directory creation, canonical entrypoint creation with automatic
  ID headings and inherited Axioms, and direct-child Entries projection are
  covered. No leaf metadata is copied to an ancestor.
- Existing generated effects are planned against intended post-create bytes and
  use the complete Index projection.
- `--apply-to` expression parsing into atomic patterns during binding, sorting
  and deduplication for Create output, quoted-list metadata in the workspace's form, and an
  absent field and warning-free result when omitted.
- Singleton repetition of `--description`, `--responsibility`, and
  `--template` is rejected even for equal values; optional repeated tags retain
  order and reject empty or duplicate values when supplied; explicit blank
  values remain invalid; repeated Boolean write-policy flags are idempotent;
  shared global-flag behavior is unchanged.
- Complete dry-run output uses the same request, facts, intended bytes,
  generated projection, plan, preflight, and status formation as application,
  has no persistent dry-run effects, reports the optional-metadata Attention2
  warning when applicable, and keeps the warning separate from effect planning.
- Safe incomplete coverage produces no write, while unsafe or ambiguous safety
  or authority produces `blocked` rather than `incomplete`.
- Normal creation with supplied optional metadata, valid Template
  instantiation, generated-navigation effects, and verified identical-target
  no-ops without an optional-metadata finding are `completed`; omitted optional
  metadata is the Attention2 `completed-with-warnings` case;
  `Failed`/positively observed `Retained` recovery is also
  `completed-with-warnings`; Template placeholders are not inspected and
  authoring quality is not inferred.
- Verified no-op behavior occurs before recovery-bundle preparation.
- [Bundle and Cleanup checks](../_route.md#recovery-and-retries) for the current workspace.
- Expected-state changes, ordered directory/entrypoint/file/generated-region
  effects, safe creation and replacement, final route verification, retained
  partial or uncertain state without restoration, residual preservation, and
  rerun convergence are covered.
- Parent route exposure and generated navigation are verified after the
  destination effect, including direct sibling metadata, bounded generated
  ownership, and no fabricated ancestor metadata.
- Template body copying is verified after frontmatter removal, without
  substitution or placeholder inspection, destination metadata transfer, or a
  retained lifecycle relationship.
- An existing identical target, an existing different target, an unsupported
  target, and an orphan target overwrite produce the Interface-defined result
  without unintended mutation.
- Human and structured results are rendered from one typed result, with no
  rerun of planning, application, or verification. Check the shared stream rules.
- minimal-detail output retains the accepted workspace and target identity,
  preview/application, status, completeness and safety, supplied Template
  identity, affected paths, generated-navigation effects, exact preview
  effects or diffs, and at most one required `Next:`. Complete results have no
  `Next:`; incomplete and direct errors name corrections, and failed or
  cancelled results name ordinary recovery without diagnosis or
  recommendations.

Gate 5 evidence should include direct semantic checks, real filesystem boundary
checks, and built-process checks for the public result. The [CLI
Architecture](../../../architecture.md) defines parser, concrete serialization,
filesystem, lock, concurrency, and source boundaries; exact recovery-bundle
identity mechanics live in the [Mutation And Recovery Technical
Design](../../../technical-designs/mutation-and-recovery.md). This contract does
not change them.

Shared scaffold composition supplies canonical missing entrypoints and intended membership. Route Create retains its draft metadata, source selection, exclusions, no-follow and expected-state policies. It does not invoke Route Init or Index.

## Related Current Sources

- [route create Command Contract Set](_create.md)
- [Route Init Behavior Contract](../init/behavior.md)
- [Route Update Behavior Contract](../update/behavior.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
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
- [CLI Command Contract Set — Behavior Contract](../../../command-contract-set.md#behavior-contract)
- [CLI Contract Document Templates](../../../../../../../templates/cli/documents/_documents.md)
- [Interface Contract](interface.md)
