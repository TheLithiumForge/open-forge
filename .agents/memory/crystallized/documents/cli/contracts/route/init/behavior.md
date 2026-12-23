---
open-forge:
  description: Accepted current technology-neutral resolution, planning, effects, safety, recovery, and conformance for `route init`
  responsibility: Define how a conforming implementation resolves and safely applies route initialization without selecting technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Init, Entrypoint, Behavior, CurrentTruth]
---

# route init Behavior Contract

Route Init resolves the target chain before it plans missing entrypoints, Framework restoration or navigation changes.

See the [Route rules](../_route.md#shared-rules). The [Interface](interface.md) defines inputs and results. Use [ownership receipts](../../../shared-operation-contract.md#ownership-receipts) for managed files and regions. Follow [Index](../../index-candidate/behavior.md) for generated navigation and the Framework sources for routing and Markdown.

## Workspace Layout

Map package restoration destinations through the layout, bound ancestry at the relevant root and apply ordinal content checks. Generic outside initialization requires the selected registered directory to be available, accepts exact entrypoint operands and stops ancestry and effects at its anchor. It may restore the missing canonical anchor without changing registration or Loader membership. Keep primary short-ID mapping and refuse outside Framework scaffolding. Retain and revalidate the layout observation and physical expectations before effects.

## Operation Invariants

- For unchanged workspace bytes and the same explicit input, resolution selects
  the same missing entrypoints, intended scaffold bytes, generated navigation,
  ordered plan, and semantic result described by the [Interface Contract](interface.md).
- After successful application, invoking the same target without creation
  metadata forms a verified no-op. Metadata flags remain invalid for an existing
  final entrypoint. The no-op is an observation and does not become a synthetic
  effect.
- The operation follows one complete mutation flow. Persistent effects begin only
  after the complete route chain, intended generated projection, ordered plan,
  and preflight have succeeded.
- One blocked or incomplete target prevents the complete operation from
  applying. There is no best-effort or partial-application behavior.
- Existing entrypoints are read-only authored inputs. Only bounded generated
  `Entries` effects required by the intended topology may affect an existing
  entrypoint.
- The generic draft scaffold is command behavior, not a Template instantiation.
  Framework mode copies canonical embedded assets through the neutral
  distribution capability. Neither mode creates the Loader or infers route
  meaning from folder names. Exact canonical restoration may additionally
  change only its reviewed settings exclusions and selected missing payload.
- Request resolution remains explicit and non-wizard. The operation has no
  `--automatic` mode, alias, or inferred current-scope mode.

## Request Resolution

### Workspace and command request

Check the [command and required target](interface.md#syntax), Framework mode and [flag combinations and repetition](interface.md#flags). Reject invalid input before route resolution. Bind [metadata values](../_route.md#metadata-flags) once.

### Target normalization

The resolver uses the shared source-reference interpretation for an automatic ID
or an exact `./<workspace-path>` path, then applies the selected `route init` target mapping in
[Route Target](interface.md#route-target):

- An ID resolves to the intended folder ID in the selected layout and its final
  canonical `_{folder-name}.md` entrypoint path.
- An exact canonical path identifies a missing target only when its filename is
  the final folder's canonical entrypoint filename.
- An exact existing compatibility path is accepted only to preserve that file
  while initializing missing ancestors.
- A compatibility path is never converted into a new canonical sibling.

Resolve the target lexically and physically inside the selected workspace. Reject
empty input, the `loader` ID, `.` or `..` ID segments, unsafe containment, and an
exact missing path with the wrong final filename. A directory, ordinary Markdown
file, Loader, overwrite, `SKILL.md`, or compatibility filename is not an exact
missing-target form. The shared [CLI Source References](../../shared/source-references/behavior.md)
contract supplies exact path detection, quoting, identity, and collision
boundaries; this command does not guess another target shape from filesystem
coincidence.

### Framework alignment and scope labels

For an exact unscoped canonical Core root or Core Memory state, select the
restoration behavior defined by the Interface's Canonical base-route restoration
section before sparse alignment. Observe settings and selected embedded assets,
retain explicit descendant omissions, reject broader excluded ancestors, and
form bounded settings/payload/navigation effects together. Revalidate the exact
settings snapshot under the held workspace lease. Verify all effects before
publishing ownership; claim only new payload files and actual generated regions.
An exact native Skill host omission also suppresses its dependent packaged
resources during restoration. It neither broadens generic exact-file omissions
nor removes existing user files.
Use neutral distribution/settings/mutation primitives, never sibling Install or
Update operation policy. An installed safe Loader remains required; selected
missing roots are allowed. Other Framework targets follow sparse alignment below.

When `--framework` is selected, resolve the embedded Framework payload and
canonical topology through the neutral distribution capability. Require the
actual installed root route, a contained ordinary main-root directory, readable
selected sources, and safe current route/generated-region boundaries. Missing
or unsafe required workspace structure blocks; stored hashes, release metadata,
and ownership availability do not establish or deny that physical boundary.

Read `.agents/open-forge.lock.json` as forgiving ownership evidence. Existing
whole-file claims distinguish managed entrypoints from user-authored inputs;
current payload alignment supplies `sourceAssetPath` only for this invocation.
No earlier record is read, converted, written, or deleted. An absent lock supplies
known empty sharing facts and no claims. An invalid or unreadable existing lock
blocks shared-navigation planning before effects, including dry-run. Recognized
unknown-schema data remains readable; release metadata is not an integrity gate.

One separate neutral embedded-source adapter projects only recognized
`.agents/...` payload assets into canonical base sources for the supplied
workspace. Shared source and topology builders consume those facts. Framework
alignment, scope insertion, scaffold selection, and sparse-chain policy remain
Route Init-local; the adapter is not a general topology, Template, slug, or
mutation engine.

For either operand form, derive the ordered concrete folder chain and require its
first segment to be an exact installed root route. Align exact case-sensitive
non-root canonical Framework segments in their canonical order and treat
inserted segments as scope positions. Require exactly one alignment and a
canonical non-root Framework final segment. A trailing user-only scope belongs
to generic mode. Reject nested root recreation and reordered managed segments.

For ID-form input, convert each inserted scope label by iterating Unicode runes, lowercasing letters
invariantly, preserving digits, collapsing whitespace plus ASCII `_` and `-` to
one `-`, and trimming that separator. Reject other punctuation, control
characters, path separators, empty output, `.` and `..`. Then apply ordinary
portable collision, physical-identity, and containment checks. Exact
`./<workspace-path>` input is already concrete and is never slugged, but its concrete
segments must pass the same unique topology alignment.

The intended Framework chain contains only the requested sparse path. Missing
aligned segments use exact embedded canonical entrypoint assets; missing
inserted scope segments use the generic draft scaffold. Inserted scope
entrypoints remain user-owned. Copied Framework entrypoints and derived generated
regions are the only new Framework ownership receipts. Whole-file paths and
named regions remain distinct; `sourceAssetPath` is current output evidence and
is not stored in the lock. The operation adds no instance grouping.

### Chain selection

Inspect every primary target folder from its first segment, or every selected
outside folder from its registered anchor, through the final target folder in
chain order. For each folder, establish the current recognized entrypoint set:

1. Exactly one recognized entrypoint is an existing authored input to preserve
   and use.
2. No recognized entrypoint produces one planned canonical entrypoint.
3. More than one recognized entrypoint blocks the complete request.

The recognized set includes the canonical filename and the existing compatibility
filenames defined by the [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md).
Do not normalize, rename, rewrite, or create a canonical sibling beside one
existing compatibility entrypoint.

Inspect ordinary routed files and physical path identities for route collisions.
An automatic-ID collision with an intended entrypoint, or an identity that would
make two route subjects indistinguishable, blocks. Exact path input can resolve
which source reference was selected, but it cannot make an ambiguous route
structurally valid.

The chain may be detached below the relevant primary content root. Never create the loader. If a
valid Loader exposes or can expose the first route folder, include the Loader's
generated region in the same parent mutation. If no Loader exists, keep the first
entrypoint detached. A present Loader relationship that is ambiguous or unsafe
blocks instead of being ignored.

Enforce the [flag limits](interface.md#flags) before planning a change to the chain.

### Draft metadata resolution

Build the [draft metadata](interface.md#draft-metadata) for each missing entrypoint. Derive ancestor descriptions from their paths. Apply the requested metadata only to a missing final target. Store its sorted, ordinal-distinct atomic patterns as a quoted string list.

The resolver records draft versus explicit metadata provenance for each created
entrypoint. It does not obtain metadata from a Template, filename meaning, or
folder semantics, and it does not invent a fallback.

Read and write metadata under the [frontmatter rules](../../../shared-operation-contract.md#frontmatter-form). Keep supplied fields and their value grammar. `applyTo` retains
its dual-location rule. Unknown root fields, including `rune`, supply no Open
Forge metadata and bounded generated-region editing preserves their bytes.

The resolver records the intended tag list for every new entrypoint. After a safe
complete plan and preflight, any new entrypoint whose intended tags contain the
exact `NeedsAuthoring` tag remains `completed` at exit 0. The
`route-init.needs-authoring` finding is informational, contributes nothing to
status or exit code, and renders as the advisory placeholder sentence; JSON
sets `needsAuthoring: true`. Existing unchanged entrypoints are not new, and an
unchanged existing `NeedsAuthoring` tag does not change a verified no-op.
Planned changes alone do not form `completed-with-warnings`, and the resolver
does not score health or semantic quality.

## Shared Scaffolding for Maintenance

Route Init shares scaffold composition and the planned entrypoint chain with Route Create, Index and Repair. [Forgiving Maintenance](../../../technical-designs/forgiving-maintenance.md#entrypoint-chain-completion-in-index) defines missing-chain facts and how to determine membership. Maintenance provides its own prefilled metadata and never clears exclusions through this helper. Index provides prefilled category metadata and `Notes in <folder-id>`. Explicit Route Init keeps draft descriptions, `NeedsAuthoring`, final-only metadata flags, its advisory text and `--framework` restoration permissions.

The exact inherited marker and leading workspace metadata form remain. Index never clears exclusions or creates an omitted root through this helper. Route Init's human output, finding codes, effect kinds, JSON values and flags do not change. Do not call Route Init from Index or import its private planning namespace.

## Current Facts And Coverage

The complete current-fact set for one plan includes:

- The selected workspace and the normalized target identity and canonical path.
- The selected generic or Framework mode and, for Framework mode, exact embedded
  inventory, canonical topology alignment, safe Loader and applicable root state, and
  source-asset provenance.
- Every folder in the target chain and its canonical or recognized
  compatibility entrypoint state.
- Ordinary routed files and physical identities that could collide with intended
  entrypoints.
- The exact Loader state and whether its relationship to the first target folder
  is valid, absent, ambiguous, or unsafe.
- Existing authored entrypoint bytes, metadata, generated ownership boundaries,
  and direct routed children that the intended topology may expose.
- The metadata required to represent every existing direct child in each planned
  generated region.
- The expected current source and destination facts needed for collision,
  revalidation, application, and recovery.

Framework-mode ownership observation retains the exact lock snapshot for
revalidation. Publication preserves unselected Framework receipts and the
Extension and Library sections. A planned lock write follows verified target
effects and uses the existing public state-file outcome. Identical ownership
is preserved; an unavailable write is skipped with no publication claim. No-op
observations do not invent ownership for files they did not create. Final
verification checks actual target effects without treating an unrecorded receipt
as a failed content write.

Selection and projection do not treat current generated lines as an independent
route inventory or metadata fallback. The complete [Index Behavior Contract](../../index-candidate/behavior.md)
projection derives generated navigation from current topology and authored
metadata, and the parent operation applies it to the complete intended
post-initialization topology.

Missing, empty, malformed, ambiguous, or mechanically inconsistent metadata
needed for an intended generated region prevents a complete plan before any
write. The operation does not omit an existing child or invent fallback metadata.
When safe authority and containment are established but required inspection or
planning coverage cannot finish, form `incomplete` and begin no write. Unsafe or
ambiguous authority, identity, containment, route, collision, or generated
ownership boundaries form `blocked`; a present malformed or ambiguous generated
boundary remains blocked and `route init` does not repair it.

The operation preserves authored bytes and compatibility filenames outside the
bounded generated regions it is explicitly allowed to update. The CLI
Architecture's accepted fixed Markdown and source-generated YAML paths realize
the parser and serialization boundary; any implementation must still produce the
public canonical scaffold and generated-region behavior.

## Selection And Result Formation

Resolve the chain in first-to-final order and form one intended post-write route
topology before planning effects. In generic mode, each missing folder contributes
one canonical entrypoint with its fixed scaffold and a valid empty generated
region. In Framework mode, each missing scope contributes that same draft shape,
while each missing aligned Framework segment contributes its canonical embedded
asset with a destination-local generated region. Each existing folder contributes
its preserved entrypoint and current authored facts.

The generated projection then includes, when applicable:

- Every new direct child entrypoint under its intended parent.
- The first new entrypoint under a valid exposing Loader.
- Existing direct routed children in a newly routable folder.

Use the complete [Index Behavior Contract](../../index-candidate/behavior.md) projection for generated
line shape, destination containment, ordering, heading ownership, and the
verification and recovery-disposition relationship. The route-init operation owns the
complete intended topology and its combined result; it does not start a hidden
public `index` command or perform a second independent projection.

Classify the complete intended state as changed or unchanged from current bytes.
An unchanged complete chain is a verified no-op with no mutation path. A changed
chain produces one typed result after dry-run preflight, application and final
verification, or retained partial-state reporting. The semantic conditions for `completed`, `completed-with-warnings`,
`incomplete`, `invalid-input`, `blocked`, `failed`, and `cancelled` are exactly those
in the [Interface Contract](interface.md#semantic-results); this Behavior
Contract does not add another result or choose numeric exits. A complete plan
with any new exact `NeedsAuthoring` tag remains `completed` for a safe preview or a
completed and verified application, carrying the informational finding and
`needsAuthoring: true`. Post-verification recovery deletion
`Failed`/positively observed `Retained` also forms `completed-with-warnings`;
`Failed`/`Unknown` forms `failed`. A complete plan without that marker is
`completed` when no other status
condition applies. Existing unchanged marker content and planned changes alone
do not change the no-op or successful result to `completed-with-warnings`; an unexpected
application or verification failure remains `failed`.

Aggregate status precedence is `failed`, `cancelled`, `invalid-input`, `blocked`,
`incomplete`, `completed-with-warnings`, then `completed`. Invalid input still stops before
operation resolution; the complete precedence governs one formed result when
several retained conditions coexist.

## Effects

The operation follows this complete typed flow:

```text
validated route target, mode, and applicable metadata
  -> current chain and compatibility facts
  -> complete intended entrypoint chain
  -> generated-navigation projection
  -> complete ordered mutation plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
```

### Complete plan

Build the full ordered plan before the first persistent effect. It contains the
new directories, new entrypoint files, applicable canonical restoration
payload/settings effects, and bounded replacements of existing
machine-owned generated interiors required by the intended topology. A blocked
target or projection fact prevents all effects. Safe facts that do not provide
the required inspection or planning coverage form `incomplete` and also prevent
all effects. There is no partial or best-effort application.

Keep directory creation separate from file Create/Replace/Delete and limit it
to directories in the intended route chain or selected canonical payload
subtree. A generic plan that starts without
the selected main root exposes that exact path as its first ordinary directory-create effect.
After acquiring the local workspace lease, the shared applier confirms the
path is missing, creates and verifies it, and reports its actual residual state.
Cancellation or lock contention before acquisition creates nothing. Framework
mode requires an existing safe Framework root and therefore never creates an
absent main root.

While holding the workspace lease, apply every explicitly planned missing
directory parent-first through the shared capability. Each belongs to the intended ancestry for
the relevant content location: immediately revalidate the missing target and its exact contained
physical parent, call ordinary `Directory.CreateDirectory`, then verify the
resulting contained ordinary directory. Do not remove, rename, claim, or format
existing user content. A directory has no recovery entry; after contention,
later failure, or interruption, it remains and is reported as residual state.
The operation never rolls it back, compensates for it, or removes it.

Generated-navigation effects are part of this same parent plan. They use the
complete [Index Behavior Contract](../../index-candidate/behavior.md) projection, ordering, generated
boundary, verification, and recovery behavior. Compatible authored and
generated effects for the same physical file remain one bounded planned effect
under that contract. The operation never invokes a hidden `index` subprocess.

### Dry-run parity

Dry-run and application use the same normalized request, current route and
compatibility facts, intended entrypoint state and scaffold bytes, intended
topology, generated projection, ordered plan, expected-state facts, preflight,
and semantic status conditions. Dry-run stops before recovery-bundle creation, directory
or file creation, replacement, formatting, or any other persistent effect. Report all [preview effects](interface.md#dry-run-and-apply) and exact diffs in both text and JSON. Keep unrelated authored bytes and private recovery material out of the report.

### Application

Omitting `--dry-run` selects application. The explicit command and target are
confirmation for the missing route chain, planned generated interiors and,
for canonical restoration, its selected missing payload and exact settings
exclusion changes. Application does not prompt and does not accept `--yes`.

Before the first effect, preflight checks every planned new-path collision,
planned existing path, route relationship, metadata fact, generated boundary,
containment fact, expected-state condition, and recovery-bundle condition
required by the Interface Contract. A verified no-op has no affected mutation
path and therefore does not need a bundle.

Application first acquires the persistent local workspace lease, then
immediately revalidates the complete plan and prepares and verifies the complete
local recovery bundle when an existing-target effect requires one. It applies
and verifies the separate parent-first directory effects, beginning with missing
the main root in generic mode, and only then begins the planned file and
bounded-region effects with their own immediate target revalidation. Bundle
preparation completes before every workspace effect.

After preflight, the same placeholder rule applies to both modes: a dry-run or
application that creates an entrypoint with exact `NeedsAuthoring` remains
`completed` and carries the informational finding and `needsAuthoring: true`.
Every new entrypoint with complete intended metadata and no exact marker also
remains `completed` when no other status condition applies.

## Safety And Recovery

Directory and file creation need no recovery entries. Follow [Route recovery and retries](../_route.md#recovery-and-retries) for bundle preparation, failure and cleanup.

### Revalidation and bounded writes

Immediately before application, recheck the complete source, destination,
collision, route, metadata, generated-boundary, and expected-state facts. Recheck
volatile target facts immediately before each replacement. Apply complete planned
bytes, not an in-place authored edit, and preserve all bytes outside the planned
generated interiors. The generated-region replacement must retain the safe
replacement and identity properties required by the [Index Behavior Contract](../../index-candidate/behavior.md)
contract; no weaker fallback is introduced when those properties cannot be
established.

Verify each applied effect. After all effects complete, rebuild the route
projection from the final chain and verify the final entrypoint chain, intended
scaffold representation, and generated navigation. A final mismatch is not a
successful initialization.

### Recovery and concurrency

If the remaining state is safe, a fresh run converges on the intended route state and reports a verified no-op. See [Dry Run And Apply](interface.md#dry-run-and-apply) for the next action when cleanup and `NeedsAuthoring` both apply.

An unexpected application or post-write verification failure remains `failed`.
Caller cancellation or interruption is `cancelled` only when no stronger
failure remains. An `incomplete` or `blocked` result never begins a write.

## Presentation Relationship

Form one typed result after request validation, incomplete or blocked planning,
dry-run preflight, application verification, or retained partial-state reporting.
Human and structured renderers
consume that result and do not rerun planning, application, verification, or
semantic interpretation.

The result builder preserves the Interface-owned property order, chain order,
effect execution order, tag argument order, unique ordinal unchanged paths, and
finding code/target/cause order. It derives the envelope status and at most one
next action once from that ordered finding set. It never broadens nullable
coordinates, exposes unrelated lifecycle bytes, or reconstructs target
operand-form provenance.

The [Interface Contract](interface.md) owns the exact human examples, minimal-detail and
full-detail presentation requirements, structured facts, semantic statuses, error
meaning, and stream allocation. minimal-detail rendering retains workspace, selection
method, and target identity when available, application or preview, status,
completeness, safety, created and unchanged paths, generated-navigation effects,
draft paths, and at most one required `Next:` line from this result. Structured
rendering retains the same identity and at most one required `Next:` action.
Debug or structured presentation may expose bounded planning and preflight
evidence, but default human output does not expose successful internal stage
names.

## Conformance Evidence

Implementation evidence must cover the following behavior and safety obligations
in addition to the caller-visible [Interface Contract](interface.md):

- ID and exact canonical-path target resolution, including spaces, Unicode, and
  unsafe segments.
- Exact required-target parsing without a wizard, `--automatic`, alias, or an
  inferred current-scope mode.
- Generic and Framework mode selection, invalid metadata combinations, and
  idempotent repeated `--framework`.
- Exact canonical root/Memory-state restoration with missing roots, complete
  native Skill payload, necessary ancestors, retained descendant omissions,
  explicit selected exclusion clearing, broader-ancestor refusal, unknown
  settings preservation, settings snapshot revalidation, authored occupants,
  bounded navigation, honest payload/settings projection and repeat no-op.
- Unique embedded canonical-topology alignment for both ID-form and exact-path
  input, with zero, one, multiple, and consecutive scopes; scopes before and
  between managed segments; reordered segment, nested-root, ambiguous-alignment,
  and trailing-user-scope handling.
- Scope-label casing, digits, Unicode letters, separator collapse, invalid
  punctuation and path separators, empty output, exact-path non-slugging, and
  post-conversion collision checks.
- Actual installed-root safety and current embedded-source alignment, sparse-chain-only
  creation, exact managed asset bytes, draft user scope bytes,
  destination-local generated navigation, per-target `sourceAssetPath`, and no
  whole-file Framework claim for a scope entrypoint.
- Forgiving absent and recognized unknown-schema lock reads, preserved unselected
  receipts, no adoption of existing unowned files and skipped-write truth.
  Invalid or unreadable existing sharing policy blocks before effects.
- Singleton rejection for repeated `--description` and `--responsibility`,
  including equal values; ordered repeated `--tag` values with exact duplicate,
  empty, and syntax validation; idempotent repeated Boolean write-policy flags;
  and the shared global-flag repetition rules.
- One missing target, several missing ancestors, and a complete verified no-op
  chain.
- Detached chains, valid Loader exposure, absent Loader handling, and proof that
  the operation never creates the loader.
- Existing canonical and each recognized compatibility entrypoint filename,
  including preservation without canonical sibling creation.
- Multiple-entrypoint, ordinary-file automatic-ID, portable-path, and physical
  identity collisions.
- Exact fixed scaffold bytes, literal visible slug titles, draft descriptions,
  `NeedsAuthoring`, inherited `Axioms`, and valid generated regions.
- Final description, responsibility addition and omission, tag replacement and
  ordering, `applyTo` final-target scope and sorted, ordinal-distinct atomic
  output from expressions, partial metadata, duplicate and invalid field
  values, and metadata
  provenance for every created entrypoint.
- Workspace-form authoring, dual-form reading, opaque `rune` preservation,
  and scoped precedence when an explicit `open-forge` key is present.
- Existing direct children in a newly routable folder and blocking when child
  metadata needed by the intended generated region is missing.
- Optional `applyTo` field absence from ancestor scaffolds, quoted-list output
  in the workspace's form on the final target, and existing mode and target restrictions.
- Automatic generated effects formed against the complete intended topology and
  the complete [Index Behavior Contract](../../index-candidate/behavior.md) projection.
- Dry-run and application parity for request, current facts, intended state,
  generated projection, ordered plan, preflight, and semantic status conditions;
  complete effects and exact bounded diffs in dry-run with no persistent effects.
- Informational `NeedsAuthoring` handling for draft ancestors and a draft final
  target, with `completed` at exit 0 and `needsAuthoring: true`, plus
  `completed-with-warnings` for `Failed`/positively observed `Retained` recovery
  only; planned changes alone or unchanged existing marker content do not form
  `completed-with-warnings`.
- Complete status when every new entrypoint has complete intended metadata and
  no exact `NeedsAuthoring` marker.
- Verified no-op formation before recovery-bundle preparation.
- Separate parent-first directory effects under the held workspace lease, with
  immediate missing-target and physical-parent revalidation, ordinary BCL
  creation, post-verification, retained residuals, and no rollback,
  compensation, removal, recovery protocol, P/Invoke, or hostile same-user
  creator-identity guarantee.
- Generic-mode missing-main-root planning/reporting as the first ordinary
  lease-bound directory effect, cancellation/contention before workspace
  effects, later residual behavior, and Framework-mode refusal when trusted
  Install state is absent.
- [Bundle and Cleanup checks](../_route.md#recovery-and-retries) for the current workspace.
- Expected-state changes before and during application, safe creation and
  replacement, final route-projection verification, retained partial state
  without restoration, residual preservation, unexpected concurrent edits, and
  rerun convergence.
- Seven semantic results, including safe `incomplete` with no write, blocked
  unsafe or ambiguous authority or safety, `Failed`/positively observed
  `Retained` recovery `completed-with-warnings`, and failed application,
  post-write-verification, or `Failed`/`Unknown` recovery outcomes.
- minimal-detail retention of workspace and target identity, application or preview,
  status, completeness, safety, created and unchanged paths, generated effects,
  draft paths, and at most one required `Next:` line.
- Shared stream and diagnostic rules for one typed result at every status.

Gate 5 must check the Interface data graph, schema compatibility, process status, parser, serialization, file identity, concurrency, source limits and recovery bundle identity. Test repetition, all statuses including warnings, streams, preview, minimal detail, safety and recovery.

## Related Current Sources

- [Route Init Interface Contract](interface.md)
- [route init Command Contract Set](_init.md)
- [CLI Command Contract Set — Behavior Contract](../../../command-contract-set.md#behavior-contract)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [Index Behavior Contract](../../index-candidate/behavior.md)
- [CLI Architecture](../../../architecture.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)
- [Canonical Markdown Syntax](../../../../framework/markdown/syntax.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Loading And Refreshing Context](../../../../framework/routing/loading.md)
- [Route Scope And Inheritance](../../../../framework/routing/scope.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Templates](../../../../framework/primitives/templates.md)
