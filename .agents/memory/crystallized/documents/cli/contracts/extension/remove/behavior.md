---
open-forge:
  description: Accepted technology-neutral Extension removal behavior for ownership release, shared owners, final-owner deletion, and recovery
  responsibility: Define remove's deterministic trusted-fact flow, complete deletion and release plan, verification, recovery, and result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Remove, Behavior, Ownership, Safety, Recovery, CurrentTruth]
---

# extension remove Behavior Contract

The `extension remove` Behavior contract defines how the CLI checks dependencies and file ownership before removing a package.

See the [Extension rules](../_extension.md#shared-rules).

A missing file needs only a receipt change. An edited final-owner file needs a verified recovery bundle before deletion.
For package selection and deletion results, see the [Interface](interface.md).

## Complete Typed Flow

```text
validated managed IDs
  -> exact workspace and ownership-record state
  -> fresh ownership, dependency, route, generated, and current-byte facts
  -> shared retention, final-owner deletion, and missing-path release
  -> one complete ownership-release/removal plan
  -> preflight
  -> dry-run or application
  -> expected-state revalidation
  -> per-effect and whole-operation verification
  -> Extension-section publication and recovery-bundle disposition
  -> one typed result
```

Stop the whole removal if a dependent would be stranded, a route is unsafe
or ownership is ambiguous or unknown. If Remove can't access storage for its required
bundle, return `incomplete` before effects. If the current preparation is
malformed, mismatched or collides with another artifact, return `blocked`.

## Request And Workspace Resolution

Resolve terminal help/version before workspace inspection. Parse exact stable
IDs; reject duplicate IDs, missing noninteractive selection, and unknown options.
`--prune` is an unknown option. `--automatic` disables prompts; `--dry-run`
previews without writes. Select the exact workspace under the shared workspace
contract. Prompt-capable human mode may ask for package IDs. There is no
changed-content policy question.

## Trust And Source-Independent Facts

Read Extension identities, dependencies, paths, and regions from
`.agents/open-forge.lock.json`. A proven-absent ownership source, or a valid
readable lock with no selected record, means no recorded claims.
A malformed or unavailable ownership source or record is unknown.
Return `incomplete` before dependency or path planning, with the exact
ownership-record subject and raw cause, and perform no effects, writes, recovery,
or publication. Never fall back to legacy claims or treat unknown as empty.
Current payload and matching bytes never establish ownership. Package source may
be gone.

Any intended-content observation uses the selected payload rendered in the
workspace's frontmatter form before applying the existing comparison policy.

Derive shared owners from the per-extension path lists. If differently spelled
receipts alias the same portable path, report the uninterpretable ownership and
perform no effects; exact string lookup must not turn another owner's file into
final-owner content. Apply the [Library path checks](../_extension.md#target-safety).
If a mapping can't be interpreted, report an ownership observation and stop without
effects. Persist and verify the selected
IDs in `.agents/open-forge.json` before content changes. When a permission grant
is also saved, combine both settings changes against the original observation.
Settings and lock prior states enter the same verified recovery bundle
before deletion. Earlier state files remain untouched.

Removal never clears an exclusion.
When removal updates navigation, existing excluded hosts keep their exact bytes.

## Current Identity And Removal Classification

Capture fresh exact bytes and physical identity for eligible existing paths.
No persisted fingerprint or changed-content distinction participates.

Apply the [removal classifications](interface.md#ownership-dependencies-and-removal-effects)
to each path. Use the full set of recorded owners when deciding which files to keep.

Check [permissions](../_extension.md#consumer-permissions), reserved paths,
ordinary ancestors and physical containment. Never
delete `.agents/open-forge.json`, `.agents/open-forge.lock.json`, or descendants
of either, even when a stale receipt claims them. Never delete a Framework or
Library path, a region-only host, or an unowned target.

An unsafe or unauthorized target blocks the complete plan.

## Dependencies, Routes, And Intended Topology

Reject removal when a retained dependent would be stranded. A dependency that
becomes orphaned remains recorded and installed; no automatic orphan prune is
formed. Reject removal when a route host cannot be safely removed while retained
routed descendants depend on it.

Form one hypothetical post-remove workspace with selected ownership releases,
eligible final-owner deletions and preserved shared, user and Framework content.
Compute [generated navigation](../_extension.md#generated-navigation) from
that state. Leave package sources and the Framework section out of the plan.

## Complete Plan

Form one complete immutable plan containing selected ownership release,
dependencies, path classifications and actions, generated topology, target
changes, state publication, expected-state guards, recovery targets, and final
verification. A final-owner path always maps to Delete; no prune authority or
Keep-as-unmanaged action remains.

## Preflight, Dry-Run, Application, And Recovery

Preflight validates IDs, dependencies, owner sets, current exact
facts, route and generated boundaries, cross-section preservation,
expected state, deletion safety, verification, and recovery-bundle readiness.
Follow [lifecycle recovery](../_extension.md#lifecycle-recovery).
Preview the same deletion intent, selected ownership release, shared
retention, final-owner deletions, generated effects, lifecycle publication
and bundle requirements. A preview can't verify application.

Application revalidates all volatile facts,
applies safe dependency/ownership transitions and file/generated effects under
identity guards, verifies each and the complete postcondition, then publishes
the Extension section atomically while preserving unrelated sections
semantically. A selected lifecycle semantic change is source-generated as one
deterministic canonical UTF-8 whole-document representation; formatting,
ordering, and line-ending trivia may be normalized. A semantic no-op publishes
no lifecycle write.

After whole-operation success, reread the prepared bundle. A missing or
invalid bundle fails final verification. Keep a valid bundle for review
before explicit Cleanup. Its payload protects edited bytes.

## Repeated Remove And Result Formation

If no selected IDs have claims, plan only the settings changes still needed.
If the IDs are already excluded and there's no grant to save, return a
verified no-op. A retained bundle doesn't prevent that result.

Form one typed result with workspace, selection, dependencies, classifications,
shared retention, final-owner deletion, missing-path release, generated effects,
state publication, recovery path, verification, and findings. The Interface
owns presentation, statuses, streams, and JSON ordering. The `prune` field is
absent from both JSON views and human output.

## Behavioral Conformance

Test the [Interface cases](interface.md#non-goals-and-public-conformance).
Include retained-dependent blocking and no legacy fallback. Reject stale claims outside allowed destinations and deletion without
verified preparation. Check that the final bundle contains all prior bytes
before deletion and that edited bytes can still be recovered after success.
Run the supported managed and Native AOT verification gates.
