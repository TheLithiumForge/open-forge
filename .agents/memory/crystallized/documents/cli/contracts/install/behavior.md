---
open-forge:
  description: Current install rules for setup selection, additive restoration, bounded frontmatter conversion, management establishment and recovery
  responsibility: Define how install resolves selections and Framework facts, plans one safe establishment or configuration, and forms its result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Install, Framework, Behavior, Determinism, Lifecycle, Safety, Recovery, CurrentTruth]
---

# Install Behavior Contract

Install is the operation that plans, applies and verifies the Framework setup in one workspace.
It writes nothing on a verified no-op with no migration. When a selected route needs
metadata or navigation, it can complete that work in the same plan.

See the [shared rules](../_contracts.md#shared-rules).

## Layout Planning

Read the layout once and plan the layout chosen for first installation.
Before taking the lease, reject an [invalid destination or root change](interface.md#context-folder).
A custom root can already contain files. Check each path component for a missing
or safely contained directory. Map payload destinations before exclusions,
ownership checks and rendering. Keep native Skills and controls at their fixed
paths. The default layout keeps its adoption rules.

Carry both observed and intended layouts in the plan. Validate the observation under the lease before settings or target effects, then verify the intended layout after application. A hand edit moves nothing. Shared drift and ownership handling follows the [layout contract](../../shared-operation-contract.md#workspace-layout). Counts and first-directory examples below describe the default layout.

Outside registrations survive intended-layout construction, and copied observations retain their outside directory facts and expectations. Ordinary Install, configure and form conversion preserve authored outside row bytes, metadata, conditions, aliases, mutual order and first-reaching policy, including stale targets and exact unlisted state. Primary rows retain generated ordering, so absolute mixed-row positions are not fixed. These operations do not relist, scaffold or restore an outside anchor.

## Status And Boundary

This is the accepted current Crystallized Behavior Contract for the root
`open-forge install` operation.

The [Interface Contract](interface.md) defines inputs, public states, output,
errors, examples and limits. The Framework, routing, maintenance, Index and
global flag contracts define their respective rules. The [Shared Result
Coordinates](../shared/result-coordinates/interface.md) define the JSON schema
and exit codes. The [CLI Architecture](../../architecture.md) defines the
implementation shared by commands. This contract doesn't report Gate 5 results.

## Operation Flow And Invariants

Install follows one complete typed flow:

```text
validated command input
  -> exact workspace and embedded Framework source
  -> recognized footprint and ownership receipts
  -> current/intended comparison
  -> authoritative generated-navigation projection
  -> complete ordered establishment plan
  -> preflight
  -> dry-run or application
  -> expected-state revalidation
  -> per-effect and whole-operation verification
  -> lifecycle publication and recovery-disposition reporting
  -> one typed result
  -> human or structured rendering
```

No effect begins until the complete footprint, current facts, management state,
intended state, generated projection, expected bytes, recovery-bundle identity
and preparation readiness, verification conditions, and preservation conditions
are known. One
blocked, incomplete, ambiguous, or unsafe selected effect blocks the whole
plan. Install never applies a safe subset around a blocked target.

For unchanged payload, workspace bytes, explicit input, and relevant external
facts, the operation resolves the same classification, plan, status, and result.
Filesystem enumeration order, matching bytes, route names, tags, provider
resemblance, and current generated lines are never hidden selection inputs.

## Request Resolution

1. Check the direct root [syntax](interface.md#syntax) and reject unsupported forms.
2. Resolve terminal modes before workspace or domain work.
3. Collapse each repeated Boolean flag to one value regardless of order.
4. Resolve the exact [workspace and source](interface.md#exact-workspace-and-source).
5. Apply the [flag rules](interface.md#flags) to the preset, frontmatter and route
   values before setup selection.
6. Keep automatic mode, force and preview independent. A preview plans the same
   authorized changes as application.

Resolve setup before planning. After successful preflight, apply the
[confirmation rules](interface.md#human-confirmation) before taking a lease
or writing. Form [retry commands](interface.md#next-rules) from typed
workspace, setup and output choices.

## Configuration Planning

When [Link Scope](../../shared-operation-contract.md#link-scope) calls for the archive default, include it in the same settings effect and recovery entry as the other choices. Keep existing declarations and unknown properties.

Resolve setup selection through the existing Shell prompt contracts before
planning or exact-no-op admission. Selection observes concrete settings,
ordinary route presence and the Install-owned Git-ignore section. It does not
write files. Preserve one resolved immutable selection in the request and plan.
Use [Setup selection](interface.md#setup-selection) for the wizard order,
metadata question, form-only configuration and unattended defaults.

Keep the resolved selection and prior route actions for the [text recap](interface.md#prompts).
They add no settings, planned effects or JSON fields.

Ordinary first setup selection retains the existing safe initial-establishment
and bounded adoption rules below, using the prospective selected settings.
It also retains their ownership publication for safely installed replacements
and preserved canonical bases. Settings and ignore files remain authored inputs.
For preset checks and initial adoption, `InstallLayoutPlanner` uses the loader
snapshots and managed host pointers from the same layout read. Recorded
Framework, Extension or Library ownership, a managed pointer to a loader or a
loader whose first top-level H1 reads `Open Forge Loader`
counts as an existing installation. Keep the shared layout checks in that case.

Without that evidence, first Install can use an occupied folder. Ignore only
the missing or conflicting loader issues from that read. Keep the file and
directory checks, including the original expectations for both loader paths.
Save the personal loader at the chosen destination with all its text and lists
in its companion. A personal loader outside that destination stays in place.

Loader absence alone does not establish initial-adoption eligibility when a
Framework receipt already identifies an established installation. Explicit
`--configure` uses additive preservation with the narrow frontmatter conversion
exception below, rather than initial replacement or adoption authority.

Plan authored settings, selected payload, required ancestors, affected generated
navigation and the bounded Git-ignore section together. Use the existing
settings codec so unrelated and unknown JSON members survive. Do not persist a
preset identifier. Keep original settings and ignore snapshots as preconditions,
while prospective topology uses the planned settings. Add retains narrower
omissions. A broad Memory exclusion may be replaced by the complete explicit
state selection, preserving the states the user chose to omit.

Route configuration has a distinct additive admission before ordinary managed
divergence. It creates missing eligible selected defaults and retains occupied
authored files, overwrite companions and compatible route hosts. Existing
unselected managed targets retain their ordinary identity checks. It never
replaces an edited managed payload as an implicit Update or interprets matching
bytes as proof of ownership. Selected missing scaffolding may be recreated after
checkout with or without an ownership file when the existing loader and host
boundaries are safely recognized. Competing manager claims, ambiguous topology,
unsafe paths or invalid document boundaries still block the complete plan.

For [Configure conversion](interface.md#configure-conversion), compare each owned
eligible delivered target with the payload rendered in both forms. Use only
the replacement allowed by that comparison. Plan the settings write and all
conversions together for review, recovery, safety and permission checks.

Remove records the selected omission and releases only Framework receipts for
the supplied defaults in that selected canonical subtree. It does not delete
files, remove user-owned records, release Extension/Library ownership, or release
unrelated scoped Framework claims. Publish one final Framework ownership
projection after verification instead of combining release/publication effects.

Git-ignore selection uses one marked Install-owned section containing anchored
contents patterns (`/<directory>/*`) followed by an exception for the actual
direct entrypoint (`!/<entrypoint>`). Reuse a unique compatible host. Existing
whole-directory patterns remain recognized and upgrade during configuration.
Preserve all bytes outside that section. Add and Remove
clear only the selected route's Install-owned pattern, not unrelated user rules.
Malformed, duplicated or ambiguous section boundaries block safely. Changes
participate in ordinary file expectations, preflight, complete recovery,
lease-bound revalidation and verified application. The whole ignore file never
becomes Framework-owned. Invoke no Git subprocess and untrack no existing file.

Create or restore selected routes and settings, then verify them. Publish and
verify `framework.gitIgnoredRoutes` in `.agents/open-forge.lock.json` before
applying Gitignore. Failed registration leaves Gitignore unapplied and reports
the verified earlier effects. An absent lock can be rebuilt.

Install's shared generated navigation uses the recorded or prospective sharing
policy. It retains the shared entrypoint and parent link while omitting private
children, nested entrypoints and overwrite metadata. Local discovery remains
complete. [Index](../index-candidate/behavior.md#route-sharing) defines the matching
indexing boundary.

Settings and ignore changes participate in no-op detection, reported effects,
counts, recovery and final verification. A stale settings, ignore, payload,
projection or ownership snapshot stops the plan before any affected write.
Confirmation continues exactly that complete plan. Repeating the same concrete
configuration produces no effects. Ordinary repeat Install retains its prior
exact verification and divergence behavior.

## Exact Workspace And Payload

Check the workspace's lexical containment, physical identity and required
access before lifecycle work. Block escaping paths and never substitute a
package root or nearby source tree.

For normal Install, resolve the embedded inventory through the neutral
Framework reader. The operation
validates current destination identity, supported file kinds, source identity,
and containment. Safely unavailable payload coverage is `incomplete`; malformed,
ambiguous, or unsafe source identity is `blocked`. Force cannot make an
unavailable or unsafe source usable.

Read only the [recognized footprint](interface.md#recognized-framework-footprint),
the authored topology and metadata needed for affected generated regions
and recognized recovery evidence outside the ownership lock.
Exclude the repository `.temp/` directory.

For setup, also read the settings exclusions and Install's Git-ignore section
as separate effects. For Configure conversion, read available source bytes
for eligible delivered files, including scoped copies. Apply the shared
rendering rules and existing permissions only to the allowed conversion.

## Ownership checks

Before forming adoption candidates, read Framework, Extension and Library
claims with the forgiving workspace reader. An absent lock gives empty
sharing facts and no claims. If an existing lock is invalid or unreadable,
Install can't determine route sharing and must stop before effects, even with
`--force`. During setup, if Configure first encounters an unavailable lock while
choosing the setup, it returns `incomplete`. An invalid lock or an unreadable
lock found by layout planning is `blocked`.
An unknown schema number alone doesn't block recognized data.
If a competing claim can't be ruled out, don't adopt the candidate.
Matching files give no ownership. Leave old state files alone without reading,
migrating or deleting them.

See [Stored ownership](../../technical-designs/lifecycle-provenance.md#stored-ownership)
for the lock format, route-sharing limits and facts kept out of the lock.
The lock also stores no plan.

Root Install selects only its current embedded destinations and supported managed
blocks. Existing Framework receipts outside that subset are preserved without
reading their content or making their absence a root Install failure. Source
release metadata in a receipt does not participate in currentness.

For a new host file, record only its managed block as a region even if
Install created the file. Use the [receipt types](interface.md#ownership-receipt-boundary)
for generated navigation and whole files. Keep other sections, unaffected
Framework claims and verified ownership on no-ops.

Normal Install plans one best-effort publication after target verification.
Skip an identical receipt or a change the writer can't form safely.
For a planned write, include the exact prior state in preflight, revalidation,
recovery preparation and verified application. A replacement protects the exact
prior lock bytes in the same recovery bundle. Report one state-file effect.

A known Extension claim at a selected Framework path remains an ownership
conflict, including portable case aliases and claims on a region's host.
Force cannot overwrite that destination.

## Initial Workspace Adoption

On first setup or a [verified managed base](#managed-adoption), complete
only the missing compatible metadata and entrypoints needed for routing.
Apply the ownership checks before choosing candidates. Check known claims
under each manager's lifecycle rules. Ownership never expands the candidate set.
Before any write, block a competing claim, payload collision outside the allowed
exceptions, conflicting input or unsafe physical path with a precise finding.
Leave a candidate page that can't be used unchanged, and go on with the rest. This
covers malformed metadata, text that isn't UTF-8 and an ambiguous `Entries` section.
Name each such page with its reason and the next step, `open-forge index`. An existing
catalogue that a selected category has to reuse still blocks when it can't be read.
Two sources with the same automatic ID, or a companion without its base, never
block, because every path stays clear.

The candidate set is limited to existing Markdown sources and missing
entrypoints in the selected standard route subtree that are required for
routability. During first establishment, it reuses a unique recognized
entrypoint in place unless that unowned file occupies the exact shipped category entrypoint path. At that exact
path, Install preserves its authored content in the adjacent `.overwrite.md`
companion and installs the Framework base without requiring `--force`.
The `## Entries` section and its heading are only left out when every line in it is
a row that the installed list has too, the empty row or a retired guard. Otherwise
the whole section stays in the companion, because it may be a person's text. An
existing companion is retained after the preserved content so its precedence
survives. The companion remains user owned, while the installed base receives
Framework ownership. Both effects use exact observations and the existing
recovery and verification pipeline. A repeated Install does not migrate the
content again. Excluded or unsafe preservation destinations block preflight.
It creates only the
missing canonical `_{folder-name}.md` route source required by the selected
topology, or adds a missing `## Entries` section where required. It honors
`removedFiles` and removed defaults. Ordinary catalogue observation may read
other safe sources under its existing selection rules, but unrelated content is
not adopted or normalized. Outside junction targets are never followed.

The prospective metadata edit adds only missing compatible required fields.
It preserves existing valid fields, unknown YAML members, body bytes, encoding,
newline style, field order, overwrite companions, binary content and user ownership. It
does not fill optional fields that remain allowed to be absent. Conflicting or
unsafe inputs block the complete preflight with a
finding tied to the affected path or field.

For a missing required description, take the first usable value.

### Description sources

1. Existing description
2. Existing title
3. First top-level H1 heading
4. Workspace-relative path

For native `SKILL.md` files, keep the native format and behavior. Complete
missing required fields only when you can derive their values.
Derive a missing required `name` from the Skill
directory basename. Don't add an `open-forge:` wrapper or `Entries` to a
native Skill. Install leaves
complete native fields, including optional `license`, untouched. This also
applies to an unowned native Skill at a bundled `SKILL.md` destination: preserve
that Skill instead of installing the bundled file or requiring `--force`. Resource
catalogues under `references` remain within the accepted Task 47 selection
boundary.

For other routes, add a required tag only if the new completion
actually needs ordinary classification. The only permitted synthesized search
tag is `Workspace`. Do not infer loading, behavior, authority, or state tags.

Form the prospective bytes and topology before [generating navigation](#generated-navigation).
Keep the shared Index parser, selector and projector unchanged.
Payload-owned targets stay separate
from user-adoption targets. Migrated sources and new local resource entrypoints
do not receive whole-file Framework ownership. A verified generated
`Entries` region may retain its separate region receipt.

The metadata and entrypoint effects join the same complete Install plan. An
existing source edit uses exact prior bytes, revalidation, the existing recovery
bundle, application, and post-verification. A created entrypoint uses the
existing create effect. Install does not add automatic rollback or change
recovery retention.

On a managed root, a generated Entries host updated to expose a newly observed
selected-route source records a `navigation-updated` migration at that host,
even when the native source itself needed no metadata edit. Preserve the host's
existing ownership in its current region or whole-file form. `UserOwnedPaths`
describes ownership classification; it is not a synonym for migration rows.

## File comparison

For supported parseable Markdown and frontmatter kinds, the operation uses the
`open-forge-markdown-v1` conservative parser/AST-derived, syntax-aware semantic
fingerprint. It:

- preserves Unicode and semantic text without blanket ASCII conversion,
  Unicode loss, case folding, or unsupported normalization;
- preserves headings, tags, links and destinations, managed-host boundary
  meaning, inline text,
  code-block content, and semantically significant whitespace;
- normalizes line endings and only parser-proven formatting trivia;
- excludes derived generated `Entries` interiors from authored identity while
  retaining the Entries heading and outside bytes; and
- fails closed when syntax or equivalence is unsupported or ambiguous.

Unsupported, binary, and unparseable kinds use exact-byte comparison. No
fingerprint, comparison policy, or workspace binding is persisted in ownership.

Every invocation captures current exact bytes freshly for the plan, bounded diff,
expected-state revalidation, bundle payload, write verification, and recovery.
If
current and intended semantic fingerprints are equal while exact
bytes differ only in parser-proven formatting trivia, the operation reports a
formatting-only observation and does not treat it as divergence or rewrite it
under install.

Use the [formatter advice rules](interface.md#non-goals-and-architecture-boundary).
Advice can't change the plan.

## Management Classification

The classifier evaluates every recognized target and managed region together:

### Safely absent

Normal planning may establish management only when complete inspection proves
all four facts:

1. No Framework receipt selects a target in the closed base Install subset.
2. No exact current payload destination is occupied.
3. No recognized canonical or exact legacy `AGENTS.md` or supported `CLAUDE.md`
   managed host exists.
4. No current unresolved or uninspectable recovery evidence blocks Install.

Recheck each verified recovery final against its recorded prior and intended
file identities. A complete prior state is restored. A complete intended state
is applied. A safely observed different identity supersedes the old recovery
snapshot. These finals remain available as history and do not block Install.
A mixture of exact prior and intended states still represents partial recovery
and blocks. Incomplete drafts, invalid finals, unavailable observations and
unsafe target objects also block. Apply this check during planning and again
under the workspace lease. Do not use age, timestamps or a Git branch name to
decide relevance. Install does not delete or replay historical bundles.

Existing hosts with no managed-host boundary candidate and unrelated user-owned
`.agents` content do not alone defeat this state. An unavailable absence fact
is `incomplete`; partial, malformed, ambiguous, colliding, or occupied evidence
is `blocked` when unsafe. Neither writes.

### Trusted exact managed state

A Framework receipt selects the base footprint, and its current source content
matches the running payload rendered in the workspace's frontmatter form under
the existing operation-time comparison policy. Source inventory hashes retain
repository-byte identity. Current generated navigation also matches the intended
projection. Install forms
a verified no-op and preserves unrelated scoped ownership and content. It does not invent a write to normalize timestamps, formatting,
provenance, or unrelated bytes. `--force` and `--automatic` do not change the
no-op.

### Managed adoption

When a managed workspace gains a compatible source in a selected route, verify
each selected non-user payload target's authored fingerprint and required
managed blocks with the existing readers. Exclude planned `UserOwnedPaths` only
from this check. Missing, replaced or changed authored targets fail it.
A generated `Entries` fingerprint can differ only when the authored fingerprint
matches and the plan records `navigation-updated` for that path.
Check the exact generated span before writing.

If scoped adoption or the navigation it needs has effects, classify the plan
as `ManagedAdoption`. Otherwise keep `TrustedExact` and the verified no-op.
See [Initial workspace adoption](interface.md#initial-workspace-adoption) for
the schema-3 values. Only verified managed targets and planned `UserOwnedPaths`
bypass the initial occupancy check on this path. First setup separately
protects unowned category entrypoints. Other occupied payload files still
follow [the force rules](interface.md#--force).

Revalidate the ownership snapshot and rebuild the plan under the lease.
Keep all application checks, including final exact-byte verification for
every intended target, even user-owned ones.

### Managed divergence

A selected authored managed target is divergent when its content differs from
the running payload or a selected expected path is missing. A generated region
that differs from the intended projection is also divergent unless its authored
host verifies and the difference is exactly the bounded navigation migration
for the scoped adoption above. A stale source version or an unselected scoped
claim does not establish divergence.
Outside Configure's limited form conversion, stop without a mutation plan.
The [management states](interface.md#management-states) give the public result
with or without force.

### Eligible initial occupant

An exact current payload destination or supported managed block may be an
eligible initial occupant only when no known ownership receipt or competing
manager claims it and all route, source, physical-identity, containment,
managed-host boundary, bundle identity and recovery-bundle facts are safe. A
known user-owned or Extension-owned path, route collision, ambiguous managed
block, unknown path, or unsafe boundary is not eligible.

If force selects the exact occupant, protect its previous bytes through
recovery. Keep surrounding host bytes. Only the verified new source can
establish management. A matching pre-existing file gains no whole-file
receipt just because a no-op verifies its bytes.

## Generated navigation

For a safe establishment or eligible force request, the planner first forms one
hypothetical post-install workspace from current authored content, permitted
payload effects, and eligible prospective metadata and route completions. It
preserves user routes, Memory, overwrite companions, intentionally absent
defaults, Extension content, and all bytes outside exact planned target or
generated-region spans.

After adoption candidates have their prospective bytes and source facts, the
generated-navigation projector uses the [Index rules](../index-candidate/behavior.md) to derive every
affected `Entries` body from that hypothetical authored topology and metadata.
It does not use current generated lines as topology or metadata and does not
copy generated interiors from the embedded payload. A lifecycle plan cannot
invoke a hidden `index` operation or change shared Index acceptance.

For an existing section, only the body of one unique top-level `## Entries`
section may change. A missing section may be added only by a planned
`entries-section-added` action on an eligible route source with an unambiguous
insertion point. A person's catalogue with a duplicate or ambiguous heading stays
unchanged and is named. Existing headings and all bytes outside a changed body remain unchanged.
Retired guard comments inside a rewritten body are removed by the shared
generated-navigation projection.

Root and provider resolution admits only an absent host where creation is
supported, an existing host with no boundary candidate for bounded append, or
one complete canonical heading and footer pair or exact legacy comment pair for
bounded replacement. It recognizes boundaries from
Markdig parsed root-level blocks and typed source spans. Fenced code blocks,
quoted blocks, nested lists, and inline examples do not delimit a host. Missing,
reversed, duplicate, mixed, or otherwise ambiguous boundaries block before any
write. A heading without its named footer never captures the user suffix or the
end of the file. Install emits the canonical heading and footer form for new or
eligible replacement hosts. A managed legacy host is managed divergence even
when its instruction or import body matches, so it remains blocked and directs
the caller to Update. Install never replaces host bytes outside the managed
block.

## Complete Plan And Preflight

The one ordered plan records, for every effect:

- exact logical and physical target identity and containment;
- creation or eligible initial replacement kind;
- complete expected current and intended bytes or bounded interiors;
- current expected-state and revalidation conditions;
- generated projection and lifecycle-section effects;
- recovery-bundle readiness, identity, and collision facts;
- per-effect and whole-operation verification;
- exact bundle identity, provenance, success-removal, and residual-reporting
  facts.

Preflight validates all source, target, route, ownership, containment,
managed-host boundary,
cross-section, expected-state, recovery-bundle, verification, and preservation
facts. Each `Replace` or `ReplaceGeneratedRegion` must match the one verified
bundle preparation. `Create` and semantic or byte no-ops have no recovery
entry. A plan with only creates or no-ops doesn't resolve recovery storage.
A verified no-op has no mutation path.

Apply the [automatic mode limits](interface.md#--automatic) to the same plan.
Before any workspace effect, acquire the [workspace lock](../../technical-designs/mutation-and-recovery.md#persistent-workspace-lock).
An active handle blocks the plan. The lock gives no lifecycle rights or
recovery history.

## Dry-Run Parity

Dry-run uses the same normalized request, fresh current facts, ownership
receipts, classification, intended state, prospective adoption bytes, generated
projection, complete plan, and preflight as application. It reports all safe
creations, eligible force effects, planned migrations, bounded generated and
managed-region changes, lifecycle publication that would occur after
verification, preserved content, and recovery readiness.

At minimal detail, identify the planned lock effect separately from
[installed file and directory counts](interface.md#counts-and-limitations).

Stop before any persistent effect, including temporary files.
Keep the same pre-effect status as application. Because dry-run performs no effects,
it never produces an apply-time `failed` or `cancelled` result. A planning or
read failure and caller cancellation before effects retain their own event
meaning.

## Application and recovery

When application is selected:

1. Continue only if any required confirmation succeeded. Use the reviewed plan.
2. Acquire the local workspace lease. Cancellation before acquisition creates
   no workspace effect.
3. Revalidate the complete plan and all volatile source, target, ownership,
   containment, managed-host boundary, section, and expected-state facts.
4. If the plan replaces an existing target, prepare and verify the single
   [recovery bundle](../../technical-designs/mutation-and-recovery.md#recovery-bundle)
   before any workspace effect. Only the verified final ZIP can cover the
   replacements. See [Recovery](interface.md#recovery) for pre-effect results.
5. Apply every explicitly planned missing directory parent-first through the
   shared directory capability. In the default layout, missing `.agents` is the first ordinary
   directory-create effect; its later planned directories are descendants.
   Immediately revalidate each missing target and its exact contained physical
   parent, call ordinary `Directory.CreateDirectory`, then verify the exact
   resulting contained ordinary directory.
6. Revalidate each file or bounded-region target immediately before its effect.
7. Apply complete planned file or bounded-region bytes through the accepted safe
   replacement property. Do not edit in place or weaken the property after a
   check fails.
8. Verify each payload, root/provider, generated-region, and lifecycle effect.
9. Rebuild and verify the complete recognized Framework result and preservation
   boundaries as one operation.
10. Publish and verify the planned Framework receipts, then report the actual
    outcome. During configuration, apply the deferred Gitignore effect only
    after verifying registration. Then verify the whole result.
11. After final verification, delete only the positively recognized bundle
    created for this operation. `Deleted`/`Removed` permits normal completion.
    `Failed`/positively observed `Retained` keeps target effects successful and
    produces `completed-with-warnings`, the exact residual path,
    and cleanup guidance. `Failed`/`Unknown` produces `failed` and reports an exact expected path only when the
    deletion result provides one.

Install has no target deletion effect. Directory creation uses ordinary BCL
filesystem calls without P/Invoke or its own recovery protocol. It gives no assurance about
the identity of a hostile creator acting as the same user. A verified directory
has no recovery entry. Install never rolls it back, compensates for it or
removes it. Report it as residual state after a later failure or cancellation.

Before post-verification deletion begins, an application, verification,
lifecycle-publication, or cancellation outcome stops new effects and reports
the actual residual draft or final path; a valid final remains when preparation
completed. The foundation never restores a target automatically or derives
current target state from recovery provenance. A closed final ZIP may remain
after abrupt process termination, without an executable crash or power-loss
guarantee. An unexpected concurrent edit is preserved and reported as residual
state. An unsafe residual is `failed`; caller cancellation is `cancelled` only
when no stronger failure remains. Cleanup owns exact named final and draft
deletion under its separate lease-bound contract. A later
invocation forms a fresh plan and never replays a saved plan, receipt, journal,
history, or progress record.

## Docs Folder Registration

Resolve the [docs folder answer](interface.md#context-folder) with the other setup
choices. Validate the existing directory against the outside-route path rules
before planning.

Registration runs only after Install's application returns a complete result. It is composed in the root host from the folder Include operation and runs that operation's own plan, workspace lease, expected-state checks, application and recovery. Install never imports Route's private support. A non-complete Install skips registration and reports it as not attempted. A registration failure, interruption or unexpected exception is reported with its cause and the retry command. It never rolls back the installed files and never changes Install's status, findings or exit.

## Result Formation And Streams

The operation forms one typed result after invalid input, classification,
preflight, dry-run, verified application, interruption, or recovery. Human and
JSON renderers consume that result and do not rerun lifecycle work.

Build one ordered result with mode, force, automatic, embedded source identity,
destination classification, managed footprint counts, ordered effects, internal
migration rows, lifecycle, recovery, verification and ordered findings.
Source identity, classification and footprint counts are each nullable as a unit.
Include every required top-level property for every status. Collections are
never null. Use the [JSON detail rules](interface.md#json-data-by-level) for
empty migration rows. Don't repeat the envelope's command, status, workspace
or next action. Keep effect residuals as `none`, `retained` or `unknown` so
previews, partial failures and uncertain outcomes stay distinct.

The result retains exact workspace and selection method, normalized flags,
source identity, recognized payload footprint, separate user-adoption targets,
ownership and management classification, semantic current and intended facts,
generated projection, effects, migrations, preserved content, lifecycle
publication, recovery-bundle facts, verification, residuals, and at most one
next action.

Apply the [status rules](interface.md#statuses-and-headlines) from highest to lowest.

### Normal precedence

1. `blocked`
2. `incomplete`
3. `completed-with-warnings`
4. `completed`

Only a failed post-verification deletion with a confirmed retained bundle
produces `completed-with-warnings`. Planned effects, migrations, formatting
differences, force and automatic mode don't add warnings.

No status claims a runtime implementation or
shipping evidence.

## Behavioral Conformance

The pinned Skill Creator process acceptance uses the public read-only fixture
from `anthropics/skills` commit
`8a1541c4a3ffa5a20a5a91de0dcf3f0bab1d1ef4`, subtree `skills/skill-creator`,
tree `d482eba557f7b2035c8a83589809628b96f6f40e`. Its verified manifest SHA256
is `DEE669A0BE312D756B0F0E7EC00294F4D7FB71557C99B1EDA93F53086333C064`; it
contains 18 regular blobs totaling 224,992 bytes. The upstream root `LICENSE`
is absent at this commit. Preserve its provenance evidence and do not require
or substitute one. The actual subtree `LICENSE.txt` is retained (SHA256
`BC6B3AF2F331CBC7FB0DA1344EFB2CBE5877A31498B4D70DBC7000F3405A1362`). The
original native `SKILL.md` has `name` and `description`, no `license`, and
SHA256 `DCD4803E61E913E6FC27294184CD3A71F09F5E924FF20C8A9A20173E7B3C2BCF`.
The first ordinal Markdown reference is
`.agents/skills/skill-creator/references/schemas.md` with original SHA256
`8E8876180A8989B406A4D3EDDDf875B04CDFD5805CC8616686D552B11CE4455F`. Use the
separate ready cache/manifest, never execute downloaded instructions or
scripts, and do not edit the immutable cache. The allowed public read-only
sources are `api.github.com` and `raw.githubusercontent.com`.

The following exact argv are confirmed by installed CLI help. The process
harness sets cwd to the isolated workspace and uses an artifact-owned
`OPENFORGE_DATA_HOME`:

```text
install --automatic --dry-run --format json --detail full
install --automatic --format json --detail full
install
index --dry-run --format json --detail full
index --format json --detail full
context .agents/skills/skill-creator/SKILL.md --content frontmatter,body --format json --detail full
route list .agents/skills/skill-creator/SKILL.md --depth=all --format json --detail full
route inspect .agents/skills/skill-creator/SKILL.md --format json --detail full
context .agents/skills/skill-creator/references/schemas.md --content body --format json --detail full
```

Index applies when `--dry-run` is omitted and has no `--automatic` option. A
`references .agents/skills/skill-creator/SKILL.md --direction both --format
json --detail full` call may supplement authored-link inspection; it does not
replace the explicit reference-body Context command. Inspect only actual
Markdown links and report unresolved upstream links without altering valid
third-party content.

**A, brownfield:** use the intact 18-file subtree in a pre-existing workspace
with no Open Forge entrypoints. Automatic JSON dry-run must write nothing;
plain interactive Install runs through the Windows TTY harness with cwd set to
the workspace and input `y\r`. Verify exit, text `Migrated` paths, source
preservation, native semantics, and additive catalogue files. Read Skill
Context, route list/inspect, and the explicit `schemas.md` body. Automatic JSON
repeat must have zero effects and absent-or-empty `data.migrations`; default
Index dry-run must require no additional catalogue repair. A separate intact
copy runs the automatic JSON dry-run/apply pair to prove planned and applied
schema-3 migration facts. Hash all upstream files after Install and Index and
list additive catalogues separately.

Use separate explicit test mutations of the native Skill frontmatter only:
`missingFM` removes the original frontmatter while retaining the original body;
`mutated-pinned-skill-partial-name-license` retains the original `name`, adds
`license: Task70-fixture-sentinel`, and omits `description`. The sentinel is a
preservation probe, not upstream license metadata. Every other fixture byte,
including `LICENSE.txt`, stays unchanged. The earlier minimal MIT-license
regression remains separately identified.

**B, managed root:** in a separate workspace, perform a normal fresh Framework
Install with plain interactive `install` through the Windows TTY harness and
input `y\r`, then copy the intact subtree under
`.agents/skills/skill-creator`. Before adoption, capture these commands in
order, with streams, exits, and per-file source hashes:

```text
index --dry-run --format json --detail full
index --format json --detail full
context .agents/skills/skill-creator/SKILL.md --content frontmatter,body --format json --detail full
route inspect .agents/skills/skill-creator/SKILL.md --format json --detail full
route list .agents/skills/skill-creator/SKILL.md --depth=all --format json --detail full
context .agents/skills/skill-creator/references/schemas.md --content body --format json --detail full
```

Promptly report any failed or incomplete pre-Install result with exact argv,
exit, and findings. Do not waive it, add metadata or entrypoints manually, or
change Index. Continue evidence-only adoption when safe. Run automatic JSON
Install dry-run and plain interactive Install with `y\r` through the Windows
TTY harness. Plain Install must adopt through the verified managed-base path
without force. After Install, rerun Skill Context, route inspect/list, and the
explicit `schemas.md` body read. Verify source preservation and catalogues.
Automatic JSON repeat must have zero effects and no migration rows; default
Index dry-run must show zero additional catalogue repair. Capture cwd, argv,
TTY mode, input, raw streams, numeric exits, before/after hashes, and candidate
runtime/source hashes. Candidate provenance includes the selected executable,
every published `OpenForge.Cli*.dll`, runtime configuration and dependency
files, version marker, test assembly, and full candidate source inventory. At
least one plain Install uses a real TTY.

Before QA, the Task70 owner freezes both scenarios, fixture provenance, and
these exact command forms in the task acceptance record. Do not rerun the
historical public beta 4 baseline in this packet. The historical
`r_b714963066ce` ambiguity remains unresolved.

A conforming implementation must demonstrate:

- exact request normalization, terminal handling, Boolean repetition, and workspace
  selection without discovery;
- closed embedded-payload footprint and rejection of arbitrary providers,
  operands, route coincidence, tags, and matching-byte ownership inference;
- source/payload set and byte parity plus published Native AOT resource access
  away from the checkout;
- all four safe-absence facts, trusted exact no-op, verified managed-base
  adoption with `ManagedAdoption` / `managed-adoption`, managed authored
  divergence block with `update` next action, eligible initial occupant, and
  force-only initial replacement;
- forgiving ownership reads and isolation, including absent and unreadable
  locks, unavailable sources, unsupported or ambiguous schemas, ignored old
  records and skipped unavailable publication without inferred ownership.
- bounded initial workspace adoption, with ownership observed before candidate
  formation, required fields only, exact description and native name derivation,
  no invented reserved tags, no outside-junction traversal, and precise
  malformed, ambiguous, conflicting, and colliding input blocks;
- nullable operation-time `sourceAssetPath` on selected effects, separate
  whole-file and region receipts, and preservation of unselected scoped claims;
- syntax-aware semantic fingerprints, exact operation-time bytes, format-only
  observations, generated-interior exclusion, and fail-closed equivalence;
- one intended topology and current Index projection;
- prospective adoption bytes formed before that projection, with payload-owned
  targets separate from user-adoption targets and no shared Index or parser
  relaxation;
- managed-base verification that separates authored payload identity from
  scoped generated navigation, preserves existing ownership, and keeps the
  force exception limited to verified managed targets and `UserOwnedPaths`;
- bounded generated sections and canonical or legacy root/provider boundaries;
  no hidden subprocess;
- canonical `# Open Forge` and standalone footer output for both hosts, exact
  legacy boundary input, source/dogfood parity, unchanged bytes outside the
  managed span, and blocked incomplete, reversed, duplicate, mixed, or
  ambiguous boundaries;
- complete preflight, local schema-v1 recovery-bundle preparation and verification,
  exact prior-byte preservation, expected-state revalidation, per-effect and
  whole-operation verification, typed post-verification deletion
  state/disposition facts, residual reporting, and fresh rerun;
- the exact one-prompt matrix, no-write refusal/end-of-input/cancellation,
  direct automatic rerun guidance for non-prompt-capable human writes, and no
  prompt in dry-run, no-op, automatic, JSON, or redirected modes;
- separate parent-first directory effects under the held workspace lease, with
  immediate missing-target and physical-parent revalidation, ordinary BCL
  creation, post-verification, retained residuals, and no rollback,
  compensation, removal, or recovery entry;
- the exact visible missing-`.agents` first ordinary directory effect after
  local lease acquisition, including planning/reporting, immediate
  revalidation and verification, pre-effect cancellation/contention, and
  retained residuals after later failure;
- dry-run/application parity with no persistent dry-run effects;
- pinned real Skill Creator brownfield and already-managed-root process
  acceptance, including the pre-Install default Index result, plain TTY
  confirmation, automatic JSON dry-run/apply, Context and route/reference
  inspection, repeated zero-effect Install, and zero-repair default Index dry-run;
- schema-3 migration rows with exact actions, fields, derivation sources,
  planned/applied outcomes, omitted public no-op migrations, and verified-only applied rows;
- seven statuses, including `Failed`/positively observed `Retained` recovery
  `completed-with-warnings` and `Failed`/`Unknown` recovery `failed`, streams, one typed result,
  JSON stdout, bounded diagnostics, and one next action;
- no formatter execution or persisted formatter state;
- [Gate 5 implementation evidence](../_contracts.md#implementation-evidence);
- no runtime implementation or shipping claim.

## Deliberately Removed Framework Destinations

Apply `removedCategories`, `removedFiles`, and removed defaults from authored
settings. A category such as `skills` excludes embedded targets beneath
`.agents/skills/`. Each `removedFiles` entry is one exact canonical
workspace-relative file destination; it has no glob or recursive-directory
meaning.
When that exact file is a native `SKILL.md` host, Framework payload selection also
omits its packaged resources below the same Skill directory. Those resources
depend on the host. This does not broaden generic file exclusions or delete
existing user files.
The concrete destination is
excluded from whole-file and generated-region planning, including root managed
hosts. Without explicit configuration, do not recreate excluded files, change
settings, or infer new ownership for them. Existing user content and prior
receipts outside actual selected effects
remain preserved. If an excluded missing entrypoint makes another selected route
unreachable, report a structural blocker instead of recreating it. Required loader
and root host anchors are otherwise not categories.
