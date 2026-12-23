---
open-forge:
  description: Accepted current technology-neutral resolution, effects, safety, recovery, and conformance for `route update`
  responsibility: Define how a conforming implementation resolves one routed-source update and forms, applies, verifies, or recovers its complete result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Update, Behavior, Metadata, Template, Mutation, CurrentTruth]
---

# route update Behavior Contract

Route Update checks the stored metadata and body before it plans a patch.

See the [Route rules](../_route.md#shared-rules). The [Interface](interface.md) defines repetition, statuses, previews, streams and reports.

## Workspace Layout

Select through the retained layout observation. Primary ancestry keeps its existing boundaries. An outside target requires an available registration, current ordinary leaf and retained physical mapping, with every effect inside the selected boundary. Keep structural maintenance separate from Loader membership and package permission. Revalidate the original observation and expected inputs under the lease.

## Operation Invariants

`route update` performs one complete bounded update of one existing routed
Markdown base source. A conforming implementation follows this conceptual flow:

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

For unchanged workspace bytes and explicit input, resolution, intended bytes,
generated navigation, plan, effects, evidence, and semantic result are
deterministic. A successful application repeated against unchanged state
converges to the verified byte-level no-op defined by the [Interface
Contract](interface.md#existing-state-and-no-ops).

The operation is a field patch rather than whole-file replacement. It changes
the base file of the resolved logical source, never its overwrite companion,
and protects an authored target body byte-for-byte. Generated navigation is a
separate bounded dependency effect governed by the complete [Index Behavior Contract](../../index-candidate/behavior.md)
contract.

No persistent effect begins until the complete target, Template decision,
current facts, intended destination, generated projection, ordered plan, and
preflight are established. One blocker prevents every effect. There is no
partial-application or best-effort path.

The operation consumes the neutral no-follow logical-leaf guard for the base
target and every generated-region target. The guard inspects each logical final
leaf before ordinary physical resolution, at initial preflight, during
under-lease revalidation, and immediately before its effect. A present link,
reparse point, or special final leaf is `blocked`; Route Update never follows,
writes, or deletes a Library projection, and this decision does not depend on a
Library record.

## Request Resolution

### Command and workspace

Check the [command and source operand](interface.md#syntax) and require at least one operation. Validate [flag repetition and conflicts](interface.md#flags) before resolving the source. Bind [metadata values](../_route.md#metadata-flags) once, keeping the first occurrence of each atomic pattern.

### Source identity and target kind

The resolver passes the source operand through the [CLI Source References](../../shared/source-references/behavior.md)
grammar without guessing whether it is an ID or path. It accepts the automatic
ID and exact workspace-path forms described by the Interface, resolves exact
matches and collisions under the shared contract, and records the requested and
resolved identities.

When the reference names a valid base, base path, or adjacent overwrite path,
resolution forms one logical source with its base and overwrite layers. The
mutation target is the base file. The overwrite remains a separate user-owned
layer and is never an effect target. An orphan or ambiguous overwrite cannot
establish the logical source.

Within primary content, the resolver admits one existing ordinary routed Markdown
file or recognized entrypoint. An exact registered outside selection may use an
unlisted route when the required existing parent relationships are safe and
unambiguous. It does not initialize missing anchors or invent a route. Outside
`SKILL.md` is ordinary Markdown. The resolver rejects the Loader, native
`SKILL.md`, non-Markdown resources, detached unsupported files and other target kinds excluded by the
[Interface Contract](interface.md#target-source). An existing canonical or
recognized compatibility entrypoint retains its actual filename and route
identity. The resolver does not create a canonical sibling or turn compatibility
input into a rename request.

Before resolving ordinary physical identity, the resolver obtains the no-follow
observation of the selected final leaf. A link, reparse point, or special final
leaf cannot become an ordinary Markdown or entrypoint target through its
resolved destination. Stable contained directory-link ancestry remains governed
by the ordinary filesystem path contract.

### Frontmatter and field patch

Check the [target and its metadata](interface.md#target-source) before patching. Only read settings to create missing metadata. Compare that observation during plan revalidation. The complete intended source must still be valid for its ordinary file or entrypoint form.

The field patch is resolved as a set of explicitly supplied operations. Omitted
fields retain their current values. Supplied description, responsibility, and
tag values follow the replacement, addition, exact-empty removal, validation,
and required-metadata rules in [Metadata Patch](interface.md#metadata-patch).
Read and validate both possible `applyTo` locations. Normalize every pattern before comparing the sets. Apply the requested patch to each local declaration as the Interface specifies. For creation or empty-map enrichment, patch only the exact spans. Reject a partial enrichment request before writing.

The resolver preserves unrelated top-level and unsupported scoped metadata when
safe preservation can be established. It does not derive, summarize, correct,
or judge field meaning from filenames, bodies, Templates, generated entries, or
overwrite companions.

An invocation with no metadata operation and no Template operation forms the
public `invalid-input` result. Invalid field syntax, invalid tags, required-metadata
removal, unsafe preservation, or a malformed target boundary forms the public
invalid or blocked result required by the Interface, before any mutation plan
can be applied.

### Template resolution

When `--template` is supplied, the resolver uses the shared existing-source
grammar and the `route create` selection boundary named by the [Interface Contract](interface.md#template-body-completion).
After the source checks, read only the body after the Template frontmatter. Copy it literally only when the target body contains no non-whitespace byte. If the body is protected, still process requested metadata patches. Store no Template ownership or lifecycle data.

For a frontmatter-only entrypoint, the inserted Template body must establish a
complete valid entrypoint representation. For an ordinary routed file, it must
establish valid Markdown under the selected route's applicable contracts. An
invalid intended representation blocks the complete plan.

## Current Facts And Coverage

Before planning, the operation establishes the complete facts needed for one
safe update and its dependency-minimal generated navigation:

- The exact selected workspace, source reference form, automatic ID, canonical
  base path, compatibility form, and logical overwrite layers.
- The base target's readable bytes, source kind, route relationship, leading
  frontmatter boundary, selected metadata location, supported and unrelated
  metadata, body bytes, and
  entrypoint structure when applicable. The facts include whether the scoped
  `open-forge` value is the safely parsed canonical `open-forge: {}` mapping eligible for narrow
  enrichment, its exact metadata span, and the surrounding bytes, line-ending,
  and encoding facts needed for preservation.
- The settings observation and selected form only when creating absent metadata.
- The current destination metadata and the exact field operations requested by
  the invocation.
- The selected Template's identity, route, source classification, overwrite
  relationship, frontmatter boundary, body bytes, and valid intended use when a
  Template is supplied.
- The exposing parent and any target entrypoint generated region whose direct
  projection can change, including the target's own generated region when
  eligible Template completion establishes one.
- No-follow final-leaf observations for the base target and every planned
  generated-region destination.
- The current authoritative routed topology, authored descriptions and tags,
  generated boundaries, sibling projections, route identities, and actual
  compatibility destinations needed by the [Index Behavior Contract](../../index-candidate/behavior.md)
  projection.
- The expected current bytes, recovery-bundle readiness, and volatile target
  facts needed for preflight and later revalidation.

For an eligible empty mapping, current facts also prove that the requested
description and tag list are complete and valid before any exact-span patch is
formed. A non-empty flow mapping, alias, duplicate ownership map, malformed
boundary, or ambiguous layout is not treated as an enrichment candidate.

Current generated entries are comparison input. Filesystem topology and authored
source metadata remain authoritative for the generated projection. The operation
does not let stale generated lines add, hide, or order a routed source.

The operation distinguishes incomplete coverage from an unsafe boundary. When
safe facts are available but required inspection or planning coverage cannot
finish, it forms `incomplete` and no write begins. When source identity, route
meaning, entrypoint structure, frontmatter boundaries, Template classification,
generated ownership, sibling projection, containment, expected state, or
recovery readiness is ambiguous or unsafe, it forms `blocked` under the existing
boundary rules and no write begins. The operation never guesses, applies
metadata first, or leaves generated navigation stale. A changed source or
destination after planning invalidates the plan before stale intent can replace
it; a failure after a write is `failed` under the existing recovery rules.

### Architecture-constrained realization

The following realization details are intentionally not repeated as command-local
technology choices. They must satisfy their linked current authorities and the
observable requirements in this contract:

- Exact YAML and Markdown parser behavior, compatibility parsing, frontmatter
  preservation mechanics, line endings, encoding, heading and link handling,
  and canonical serialization.
- Exact filesystem APIs, physical identity, symlink and junction behavior, case
  and Unicode rules, containment implementation, and test seams follow the [CLI
  Architecture](../../../architecture.md). Exact atomic-file mechanics follow the
  [Mutation And Recovery Technical
  Design](../../../technical-designs/mutation-and-recovery.md).
- The neutral no-follow final-leaf observation is a Framework filesystem fact.
  Route Update consumes it at every stated lifecycle boundary and does not add
  a Library-specific ownership lookup or a link-following fallback.
- Exact recovery-bundle filenames, collision-handling mechanics, and related
  recovery implementation follow the Mutation And Recovery Technical Design.
- Lock scope, stale-lock handling, and broader cross-platform concurrency
  mechanics. Expected-state revalidation and preservation of unexpected
  concurrent edits remain current safety requirements. Exact lock mechanics
  follow the Mutation And Recovery Technical Design within the Architecture's
  accepted workspace-lock boundary.
- Exact .NET modules, parser and serializer ownership, shared graph or mutation
  boundaries, and other implementation source boundaries.

These realization details do not weaken the current observable requirements for
safe containment, byte preservation, expected-state checks, same-directory
replacement, verification, or recovery.

## Selection And Result Formation

### Intended destination

The operation forms one complete intended destination from the current target,
the explicit field patch, and the Template body decision. It changes only
explicitly supplied metadata fields, replaces or clears only the target's local
`applyTo` declarations, removes `responsibility` only for the
exact-empty request, retains unrelated metadata when safe, and preserves the
target body whenever authored content protects it. A Template body is copied
only into an eligible whitespace-only body and becomes independent destination
content.

The intended destination must satisfy the source-type contract, including the
required title, Axioms meaning, `Entries` section, and generated region of
an entrypoint. Its bytes are not normalized beyond the bounded representation
needed by the requested field patch or eligible body completion.

When metadata creation or empty-map enrichment is selected, intended bytes use
only the exact field spans or required insertion boundary with complete supplied
fields. Unrelated YAML and body bytes, line endings, and encoding remain
unchanged. The operation does not serialize the whole document, accept a
non-empty flow mapping or alias as an empty map, merge duplicate ownership
maps, or treat partial enrichment as valid.

When an explicitly requested normalized applicability set already matches, or
`--clear-apply-to` finds no local declaration, the operation preserves the target
bytes and plans no applicability effect.

### Generated projection

After the intended destination is established, the operation projects generated
navigation against the hypothetical post-update workspace. It uses the [Index Behavior Contract](../../index-candidate/behavior.md)
rules for authoritative topology, authored metadata, direct-child projection,
ordering, generated boundaries, bounded interiors, verification, and recovery.

Outside projection keeps authored Loader rows byte-for-byte, including their
loading tags, conditions and order. It never relists a registration or extends
write authority to a readable foreign source. Required generated changes remain
inside the selected outside boundary. Authored outside Entries retain their
independent labels, metadata, conditions and order when source fields change.
A row that reaches a routed child of its catalogue is generated and follows
that child's changed fields.

The dependency-minimal generated effects are:

- A description, tag, or `applyTo` change may change the generated entry in the
  exposing parent.
- Completing a frontmatter-only entrypoint from a valid Template may establish
  that entrypoint's own generated region and change its exposing parent's entry.
- A responsibility-only change and an ordinary-body-only change do not change
  generated entry text.

The operation blocks when it cannot establish a required generated boundary,
sibling projection, or route relationship. It never starts a hidden `index`
subprocess or schedules a second indexing pass.

### Comparison and plan formation

The planner compares the complete intended destination and every automatic
generated effect with current bytes. It classifies exact equality as an
unchanged observation and a byte difference as a replacement effect.

- An explicitly supplied field already at its intended value creates no field
  effect.
- Removing an already absent responsibility creates no effect.
- A protected target body is not compared with or recopied from the Template.
- An unchanged generated projection creates no effect.

The complete plan contains at most one destination replacement and the
dependency-minimal generated-region replacements required by the intended
metadata or route representation. Changes to the same physical file coalesce
into one exact replacement. Unchanged bytes receive no rewrite, formatting pass,
or timestamp-only effect.

A complete intended state with no replacement effects forms verified byte-level
no-op facts. When the caller supplied `--template` and authored non-whitespace
body content protects the target, those facts remain available but the semantic
status is `completed-with-warnings` because the explicit Template intent was not applied.
The public semantic conditions for `completed`, `completed-with-warnings`, `incomplete`,
`invalid-input`, `blocked`, `failed`, and `cancelled` remain exactly those in
[Semantic Results](interface.md#semantic-results); Behavior does not define
another status or an exit mapping.

The status formation rules are deterministic:

- `completed` is formed for a complete safe dry-run plan or a completed and
  verified application, including ordinary changes and all other verified
  no-ops, when the protected-Template `completed-with-warnings` condition does not apply.
  Planned changes alone do not create `completed-with-warnings`.
- `completed-with-warnings` is formed for the complete protected-Template condition above or
  post-verification recovery deletion `Failed`/positively observed `Retained`
  after verified target effects. In apply mode, requested metadata and generated effects complete and verify when
  present. In dry-run, only the protected-Template condition can form
  `completed-with-warnings`, because recovery deletion does not run. A Template-only request
  may have no replacement effect and still forms `completed-with-warnings`.
- `incomplete` is formed when safe facts are available but required inspection or
  planning coverage cannot finish. No mutation begins.
- `invalid-input` is formed for input, field, Template-reference, repetition, or
  target-kind violations. `blocked` is formed for a valid request whose safe
  complete plan cannot be established because an unsafe or ambiguous boundary
  remains. Neither is converted to `completed-with-warnings`.
- `failed` is formed when an application or verification failure after effects
  begin, post-verification recovery deletion `Failed`/`Unknown`, or another
  unexpected failure after a write prevents completion. `cancelled` retains its cancellation meaning when
  no unexpected application or verification failure changes the result.

## Effects

### Complete planning and preflight

The operation resolves every target and dependency, establishes every expected
fact, forms every intended byte sequence, and completes the ordered plan before
the first persistent effect. A blocker in the destination, Template, route,
generated projection, recovery-bundle readiness, containment, or expected
state blocks the complete plan. Safe but unfinished inspection or planning
coverage forms `incomplete` before any effect. There is no partial-application or
best-effort mode.

Initial preflight inspects the final logical leaf of every destination effect
without following it. A present link, reparse point, or special final leaf
blocks the complete plan. This applies even when the leaf resolves to a
contained Markdown source or when a Library record is absent; Route Update does
not follow or write through that projection.

The plan preserves siblings, overwrite companions, compatibility filenames,
authored target body content, and all bytes outside planned generated interiors.
It coalesces compatible changes to one physical file rather than scheduling
competing writes.

### Dry-run parity

Dry-run and application use the same normalized request, target resolution,
current facts, field patch, Template decision, intended bytes, generated
projection, planner, expected-state facts, preflight, and semantic status.
Dry-run stops before recovery-bundle creation, temporary file creation, replacement,
formatting, or another persistent effect. It still performs the same no-follow
leaf observations as application.

Dry-run rendering exposes every exact intended destination and bounded generated
diff required by the complete plan, plus the body-protection observation when an
authored body prevents Template copying. It does not expose unrelated authored
bytes or private recovery material. It reports no persistent file changes and
does not claim verification of bytes that were not written. A protected Template
request has the same `completed-with-warnings` status and observation as application; planned
changes alone do not create `completed-with-warnings`.

### Application

When `--dry-run` is absent, the explicit target and patch request confirms only
the described metadata changes, eligible Template body completion, and planned
generated-region changes. The operation does not prompt and does not accept
`--yes`.

Generated effects are applied after the authored facts they depend on, then the
complete parent operation is verified. Before each authored or generated effect,
the operation repeats the no-follow final-leaf and expected-state checks.
A generated planning failure blocks before the first destination write. A
generated application or verification failure retains the verified recovery
bundle and reports the complete update plan's residual state; it does not
restore earlier effects.

Each replacement uses the complete planned file bytes through a safe
same-directory replacement property. The operation does not edit the target in
place or fall back to a weaker write after an atomicity or identity check fails.
It never replaces bytes outside the intended destination or generated interior.
For metadata creation and empty-map enrichment, planned file bytes differ only
at the exact field spans or required insertion boundary. The operation never
obtains them by whole-document
reserialization.

After each replacement, the effect target bytes are verified. After all effects,
the operation verifies the requested field states, the authored-body protection
or Template-body-copy decision, source-type validity, compatibility filename
preservation, and the complete generated projection.

When the protected-Template condition is complete, the operation preserves the
authored body byte-for-byte and forms `completed-with-warnings` after the selected metadata
and generated effects have completed and verified. A Template-only request may
have no replacement effect, but retains verified byte-level no-op facts and the
same `completed-with-warnings` status because the explicit Template body was not applied.

## Safety And Recovery

Follow [Route recovery and retries](../_route.md#recovery-and-retries) for bundle preparation, failure and cleanup.

### Revalidation and verification

Immediately before application under the held lease, the operation rechecks
every target, source, Template, route, generated fact, and other expected-state
fact in the complete plan. It also repeats the no-follow observation of every
logical final leaf. Volatile target facts and that leaf observation are rechecked
immediately before each replacement. The operation does not allow a stale plan
or a link, reparse point, or special leaf to replace a changed target.

Apply complete planned bytes by safe same-directory replacement. Verify each effect, then check the requested fields, the decision to keep or copy the body, route validity and generated navigation. Rebuild navigation from the post-update topology and metadata.

### Failure, interruption, and rerun

Any unexpected failure after a write, including an application or verification failure, is `failed`. An interruption is `cancelled` unless an unexpected application or verification failure changes the result. Before bundle deletion, report the normal effect facts alongside the residual path.

A fresh plan converges when the remaining state is safe. See [Dry Run And Apply](interface.md#dry-run-and-apply) for the next action when cleanup and Template protection both apply.

## Presentation Relationship

The operation forms one typed result after invalid or blocked resolution, safe but
incomplete coverage, dry-run preflight, application verification, recovery,
interruption, or verified no-op.
Human and structured renderers consume that same result. They do not rerun
resolution, planning, application, or verification and do not reinterpret its
semantic status.

The [Interface Contract](interface.md) owns the exact human blocks, minimal-detail and
full-detail content, structured facts, accepted stream allocations, and semantic
result meanings. Behavior supplies the result evidence for workspace, selection
method, and target identity, field state (including normalized `applyTo` before
and after values when an applicability operation changes metadata), Template
decision, preservation, completeness and safety, intended effects, exact preview effects, preflight,
recovery-bundle, application, verification, recovery, residual targets, observations,
availability conditions, and at most one required `Next:` action without defining
another output shape. JSON uses the one complete stdout result and bounded stderr
diagnostics required by the Interface.

## Conformance Evidence

The public obligations in [Interface Verification](interface.md)
remain in force. Behavioral evidence must prove the following without selecting
one parser, filesystem API, recovery-bundle filename, lock strategy, or source-module
boundary:

- Exact source-ID, base-path, and overwrite-path resolution, logical base-only
  mutation, canonical and compatibility entrypoint preservation, unsupported
  target rejection, detached-file rejection, orphan handling, collisions, and
  ambiguous route blocking.
- Exact selected metadata location and field spans, supported-field addition,
  unrelated-metadata preservation, malformed and duplicate boundary blocking,
  field omission, replacement, exact-empty responsibility removal, required
  metadata protection, tag ordering, duplicate rejection, and invalid values.
  The sole empty-mapping enrichment path requires complete description and tags
  (with the existing responsibility set/remove rules), patches one exact metadata
  span, preserves unrelated YAML/body bytes, line endings, and encoding, and
  rejects partial enrichment, non-empty flow mappings, aliases, duplicate
  ownership maps, and whole-file rewrites.
- Applicability scalar, flow-list, and block-list parsing and path-pattern
  validation. Equivalent declarations update and clear as one set. Conflicting
  declarations block mutation. Replacement and removal affect only local
  declarations. Identical sets and absent clears preserve bytes. Unrelated YAML,
  body, comments, line endings, and mutation safety are preserved without
  whole-document rewriting.
- Singleton rejection for repeated `--description`, `--responsibility`,
  `--clear-apply-to`, and `--template` values, mutually exclusive
  `--apply-to` and `--clear-apply-to`, normalized distinct local pattern sets,
  accepted complete tag-list replacement, idempotent
  Boolean repetition, and unchanged shared-global repetition and composition
  without last-wins or precedence behavior.
- Template source classification, ID and exact-path selection, collision and
  overwrite blocking, frontmatter stripping, no-substitution behavior, no
  provenance or continuing ownership, frontmatter-only whitespace insertion,
  ordinary-file validity, entrypoint validity, and authored-body protection.
- Byte-for-byte preservation of authored titles, prose, links, whitespace, line
  endings, generated section headings, and generated interiors whenever the body is
  protected, including prose, headings, comments, markers, and whitespace
  variants.
- Template-only protected-body byte-level no-op formation with `completed-with-warnings` status,
  metadata application alongside protection, exact intended-state comparison,
  unchanged-field observations, absent-responsibility removal observations, and
  unchanged generated projections without synthetic effects.
- Authoritative post-update generated projection, direct parent effects,
  entrypoint self-region completion, dependency-minimal target selection,
  ordering, generated-boundary validation, compatibility destinations, and
  preservation of bytes outside generated interiors.
- Complete plan formation before effects, one-blocker all-effects blocking,
  same-physical-file coalescing, exact dry-run parity and bounded diffs, and no
  persistent dry-run artifacts. Dry-run and apply must share request, facts,
  intended bytes, generated projection, plan, preflight, status, and full effect
  evidence, while dry-run writes nothing.
- All seven statuses, including safe-but-incomplete coverage with no writes,
  unsafe or ambiguous blocked boundaries, post-write or `Failed`/`Unknown`
  recovery failed behavior, ordinary complete changes and no-ops, and the
  protected-Template and `Failed`/positively observed `Retained` recovery
  completed-with-warnings conditions. Planned changes alone must not form
  `completed-with-warnings`.
- Verified no-op behavior before recovery-bundle preparation and local bundle
  storage, semantic final-ZIP verification, unknown/mismatched artifact
  protection, collision handling, typed post-verification deletion
  state/disposition facts, and exact named lease-bound Cleanup.
- Expected-state revalidation before application and before each replacement,
  safe same-directory replacement, no weaker fallback, per-effect verification,
  complete semantic verification, retained partial state without restoration,
  concurrent-edit preservation, residual evidence, interruption, and fresh-plan
  rerun convergence.
- Formation of one typed result and rendering of human and structured output
  from that result without a second operation run. Check the shared stream rules and minimal-detail identity, mode, status, completeness, safety, field,
  Template, protection, path, effect, exact-preview, and at-most-one-Next
  evidence. No result proposes overwriting authored body content.

Direct tests should prove request resolution, field-patch semantics, Template
classification and body decisions, byte preservation, no-op formation,
authoritative generated projection, plan ordering, dry-run parity, effect
boundaries, statuses, stream allocation, minimal-detail next-action limits, and
recovery conditions. Focused integration tests should
use real temporary routed workspaces, ordinary and compatibility entrypoints,
overwrite pairs and orphans, local recovery bundles,
filesystem failures, expected-state changes, concurrent edits, and generated
parent effects. Gate 5 executable proof should prove command parsing, exact
dry-run output, human and structured rendering from one result, the [Shared
Result Coordinates](../../shared/result-coordinates/interface.md)
status-preserving process completion, Native AOT execution, and packaged
execution without adding another command-local implementation choice.

## Related Current Sources

- [route update Interface Contract](interface.md)
- [route update Command Contract Set](_update.md)
- [CLI Architecture](../../../architecture.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [Context Behavior Contract](../../context/behavior.md)
- [Status Behavior Contract](../../status/behavior.md)
- [Route Init Behavior Contract](../init/behavior.md)
- [Route Create Behavior Contract](../create/behavior.md)
- [CLI Command Contract Set — Behavior Contract](../../../command-contract-set.md#behavior-contract)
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
