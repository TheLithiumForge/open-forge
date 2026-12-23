---
open-forge:
  description: Accepted technology-neutral Extension update behavior for trusted source reconciliation, force, prune, shared owners, and recovery
  responsibility: Define update's deterministic source and lifecycle resolution, one complete plan, bounded effects, verification, and result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Update, Behavior, Dependency, Ownership, Safety, Recovery, CurrentTruth]
---

# extension update Behavior Contract

The `extension update` Behavior contract defines how the CLI compares managed files with the selected source before planning changes.

See the [Extension rules](../_extension.md#shared-rules).

Before pruning a retired path, Update checks whether another owner still needs it.
For source selection and pruning, see the [Interface](interface.md).

## Persistent Exclusions

Apply the [removal settings](../../remove/interface.md#keep-removed-and-restore)
to package selection and concrete destinations. Explicitly selected excluded
package IDs are blocked; bulk updates skip them. An excluded required dependency
blocks its parent. Preserve existing excluded files and claims, and omit excluded
destinations from replacement, prune, generated-region and new-ownership effects.
Do not recreate a missing excluded ancestor needed by selected content. Force
and automatic mode do not clear exclusions. Revalidate the exact settings
observation under the workspace lease.

## Ownership Source

Read supported fields with the forgiving ownership codec. Use the recorded
stable IDs, dependencies and paths to find the [selected receipts](../_extension.md#ownership-receipts).
Missing, malformed or unreadable records never authorize deletion.

An installed package with no delivered paths remains interpretable, including
when exclusions suppressed its complete payload. Recorded dependencies still
require recorded package identities. If identities, paths or dependencies cannot
be interpreted, name the affected package from the observed receipts and offer
`open-forge extension inspect <package-id>`. Infer no ownership or file effects.

## Complete Typed Flow

```text
validated IDs or --all and exact source
  -> exact workspace and source disjointness
  -> Framework anchor and route-host coverage
  -> trusted Extension section and dependency closure
  -> current/intended semantic comparison
  -> intended authored topology and generated projection
  -> one complete dependency-first plan
  -> preflight
  -> dry-run or application
  -> expected-state revalidation
  -> per-effect and whole-operation verification
  -> lifecycle publication and recovery-bundle disposition
  -> one typed result
```

No safe subset applies when a selected root, dependency, path, owner, route,
section, source, or recovery boundary is incomplete, blocked, ambiguous, or
unsafe.

## Request And Source Resolution

Validate [selection](interface.md#selection-rules) and independent Boolean
flags. Reject terminal conflicts. Use the [package source](../_extension.md#package-sources)
for every selected ID. Require readable source facts for each. Never infer
a missing, duplicate, malformed or conflicting ID from a folder. Return
an invalid or blocked result as applicable.

Apply the [target checks](../_extension.md#target-safety). Only the
unrelated metadata case below can excuse an unavailable generated region. It does
not relax any selected or dependency boundary.

## Proven Unrelated Readable Metadata

An unavailable `MetadataInvalid` generated region may be treated as unrelated to
one selected Update only after exact typed evidence proves all of these facts:

1. The affected closure is derived from the original selected package paths,
   including exclusions, retired paths, admission-affected paths, ancestors, and
   direct projected dependencies through the existing formation.
2. The unavailable region itself is outside that closure. Every malformed direct
   child is also outside that closure, is ordinary Markdown or
   a recognized entrypoint, and has successfully read current bytes. Every other
   direct child observation is usable. Native Skill metadata never qualifies.
3. A pure counterfactual re-projection that changes only those malformed ordinary
   metadata facts to `Missing`, with the eligible automatic-ID fallback, has no
   other projection blocker.

When the proof succeeds, skip only that unavailable region from generated effects
and generated `Entries`. Preserve its exact on-disk bytes and malformed child,
retain every other projection, and continue all global catalogue safety,
alias/collision, selected-scope, dependency, read, encoding, ownership, and
admission checks. Keep [the selected result](interface.md#dependencies-ownership-and-generated-navigation)
separate from global diagnostics. This exception changes only the generated
region. It is not an arbitrary scope filter or early success. Run the normal selected-plan verification, ownership, no-op, recovery,
invalid-input and JSON schema checks.

If any proof fact is missing or false, the existing strict result remains in
force. Selected or dependency metadata, native Skill metadata, unreadable or
encoding failures, incomplete or unrepresentable coverage, unsafe or ambiguous
boundaries, and any other projection blocker are not skipped or demoted.

## Semantic Comparison

Resolve [dependencies](../_extension.md#dependency-selection) before planning
effects. Report missing, malformed or unreadable ownership without inferring
claims.

For each selected package path and owner set, collect current exact bytes and
semantic facts and compare current state with intended source. Distinguish unchanged, new, changed, missing, retired, shared, unknown,
and source-unavailable paths.

Intended content is the selected payload rendered in the workspace's frontmatter
form before the existing comparison policy is applied. Invalid settings retain
the existing invalid or unavailable boundary.

Use the [shared comparison rules](../_extension.md#content-comparison)
for current and intended files.

## Ownership And Intended Topology

A managed package owns exact target-relative paths recorded in the trusted
section. Shared owners are explicit and retain compatible files when one owner
is removed later. Equal semantic content does not adopt an unowned existing file.
Retained dependents, route-host descendants, Framework ownership, user ownership,
unknown content, and other manager claims remain safety boundaries.

Form one hypothetical post-update workspace from current authored content plus
only effects admitted by the selected normal/force/prune authority. Preserve
user routes, overwrite companions, Framework files, unknown paths, and
intentionally absent defaults. Compute [generated navigation](../_extension.md#generated-navigation)
from that state. Discard stale package lines.

## Normal, Force, Prune, And Automatic Plans

Form the plan from the [lifecycle flags](interface.md#lifecycle-flags).
Keep the affected paths and receipts for retired content unless `--prune`
authorizes release. Even with prune, check each deletion against the current
owner set, route dependencies and allowed destinations. Automatic mode
neither adds force nor changes ownership on its own. Keep and report divergence
outside the authorized effects. Skipping an unrelated region neither adopts
its content nor establishes its health.

## Plan, Preflight, And Dry-Run

The complete plan records source and target identity, dependency order, manifest
facts, current/intended fingerprints, current exact bytes, owner sets,
route and generated effects, lifecycle publication, expected-state guards,
affected paths, recovery-bundle readiness, per-effect verification, and final
cleanup handling. Follow [lifecycle recovery](../_extension.md#lifecycle-recovery).
Show all selected safe, force-authorized and prune-authorized effects and
the bounded diff in the preview. Preview can't verify application, publication
or recovery.

## Application, Verification, And Recovery

Preflight checks the exact source, workspace, Framework anchor, lifecycle
section, package IDs, dependency closure, paths, owners, routes, generated
markers, containment and expected bytes. Once the current operation has
prepared its bundle, exactly one catalogue candidate must match its identity.
Other verified final bundles do not invalidate it.
Immediately before effects, revalidate
all volatile facts. Any under-lease topology recomputation repeats the same
unrelated-readable-metadata proof from fresh typed facts and cannot broaden the
excluded region. Apply dependency-first payload and generated effects, then
publish the selected Extension ownership transition after target effects verify,
then verify the whole operation. Preserve unrelated sections and receipts.
A skipped lock publication reports that fact without claiming a record write.

After target and lock verification, verify the retained bundle's identity
and report its path as [previous content](interface.md#recovery-boundary).

## Result Formation And Conformance

Form one typed result with exact source/workspace, selected roots and closure,
trust/coverage, current/intended facts, safe/preserved/overwritten/
restored/deleted/shared effects, generated projection, lifecycle publication,
recovery-bundle/verification, status, and one next action. Human and JSON
renderers consume it once. Use the Interface seven statuses, ordinary precedence,
streams, and one-result JSON rule.

Test the [Interface cases](interface.md#non-goals-and-public-conformance)
with route-host gates, reserved paths, retained dependents, trusted, untrusted
and absent records, expected-state
checks, interruption, verification, no formatter, human and JSON parity
and strict refusal of unrepresentable
projection failures.

A recognized recovery residual does not block an effect-free repeat, and
unavailable history coverage only warns. The current operation's preparation must
still match exactly. A write-free repeat leaves the retained review bundle untouched.
