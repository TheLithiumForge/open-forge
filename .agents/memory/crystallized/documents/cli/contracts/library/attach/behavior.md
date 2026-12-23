---
open-forge:
  description: Define the technology-neutral inventory, planning, application, verification, and recovery behavior for `library attach`
  responsibility: Define how one complete attach plan is formed, guarded, applied, verified, or refused
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Attach, Behavior, Mutation, Recovery, Safety, Determinism, CurrentTruth]
---

# library attach Behavior Contract

Attach checks the complete source tree and every destination before it creates a link.

See the [Library rules](../_library.md#shared-rules).

## Operation flow

```text
validated library ID, source root, workspace, and flags
  -> complete physical source and consumer boundary facts
  -> complete eligible source inventory
  -> ownership observation, duplicate-ID fact, and every destination collision fact
  -> derived source/destination mappings
  -> permitted generated-region projection and intended record
  -> one deterministic ordered mutation plan
  -> effect-free preflight
  -> dry-run or lease-bound application
  -> under-lock revalidation and no-follow final checks
  -> typed recovery preparation, monotonic effects, and verification
  -> record publication last and one typed result
```

Attach never applies a subset. A duplicate ID, collision, incomplete source
fact or unsafe target stops the plan before effects. Matching files, links or
old records never justify adopting a destination.

## Resolve the workspace

Resolve the workspace and global flags through the shared operation boundary.
Require one Library ID and one source-root operand. Parse the single optional
`--to` through its distinct destination-root grammar; omission and explicit `.`
select the workspace root. Resolve all relative coordinates against that selected
workspace and retain the normalized mapping in the request and record.

Check the [source root](../_library.md#source-root) and build the complete
[source inventory](../_library.md#source-inventory). Apply the
[removal settings](../_library.md#removal-settings) to the ID and destinations.

## New registration

Read the [Library claims](../_library.md#library-claims). An existing ID blocks
Attach. A missing lock starts with no registrations. The missing-lock finding
can still appear on success. Even with both roots supplied, Attach can't
replace malformed ownership with a new inventory. An unreadable, aliased or
nonordinary publication target prevents all effects.

Check every [destination mapping](../_library.md#destination-mapping), including
its ancestors and aliases. Form only the permitted [navigation changes](../_library.md#generated-navigation).

## Plan ignore rules

The [Interface](interface.md#library-git-ignore-choice) defines exact choice,
omission and permission rules. Ask only after structural checks. Keep the
choice in each fresh plan so approval can't transfer to another choice.

For opted-in attachment, derive literal anchored rules from the intended mapped
leaves and preserve the intent on all surviving claims. Observe the consumer
ignore file without following its final component; keep its exact ordinary
snapshot or prior absence. Validate the separate owned section and all effect
overlaps before permission or confirmation. A required write joins the complete
permission targets and plan as an ordinary file effect, never as a generated
Markdown region or an unreported follow-up.

The effect participates in plan comparison, no-follow revalidation, recovery,
source protection, receipts and partial reporting. Verify it after link and
navigation effects and before final ownership publication. Dry-run reports its
actual paths and bytes without probing effectful capabilities or writing anything.

## Intended Record And Plan

Insert the new registration and its complete sorted path list in the intended
versioned record. Keep all prior registrations. A missing lock can be created
only after the requested changes verify.

The ordered plan contains only declared effects:

- the approved consumer permission create/replace, verified before all other effects;
- real ordinary parent-directory creation required by declared mappings;
- relative-file-link creation at each missing destination;
- bounded replacement of each permitted pre-existing generated region;
- an ordinary ignore-file Create or Replace when the selected intent requires it; and
- ordinary consumer-record creation or replacement as the last publication
  effect.

The command resolves every effect's expected state and verification condition
before preflight. It does not include a source-file copy, source mutation,
Loader rewrite, route creation, broad directory adoption, or unselected
consumer path.

## Preflight And Dry Run

Include the complete inventory and every collision check in [preflight](../_library.md#preview-and-application).
Preview reports all links, directories, generated regions, lock bytes and blockers.

## Application and recovery

Use [Library recovery](../_library.md#library-recovery) and the shared
[publication order](../_library.md#lock-publication). Verify the source topology
without putting source bytes into recovery. A link can't authorize a path
absent from the intended record. Safe read-side drift can give
`completed-with-warnings`. Only a fresh invocation can replan. An unsafe
occupant or changed expected state before mutation gives `blocked`.

## Conformance Evidence

Apply the [shared checks](../_library.md#conformance) and the cases below.

### Attach checks

- exact parser and shared-flag behavior, ID grammar and duplicate blocking;
- source-root lexical/physical containment, ordinary directory identity,
  protected source trees, link/reparse ancestry, aliases, and invalid
  source forms;
- complete inventory, inaccessible-subtree `incomplete`, every exclusion,
  ordinary-file coverage, and no source-byte effect;
- derived source/destination path sets, derived relative raw targets, real
  parent directories, local sibling preservation, no copy fallback, collision
  categories, and Extension/lifecycle/library ownership;
- heading preservation, consumer destination identity and intact authored bytes;
- normalized lock creation/replacement, no extra fields, sorting,
  known-empty missing ownership, no effects for malformed or unavailable required
  ownership or an unreadable/aliased/nonordinary publication, registered-ID collision blocking,
  no adoption from matching links or legacy records, and record-publication-last
  ordering;
- all shared semantic statuses, stream and JSON parity, retained recovery
  `completed-with-warnings`, and useful error actions.

For the public journeys, see the [Interface](interface.md#scenarios).

## Related Current Sources

- [library attach Contract Set](_attach.md)
