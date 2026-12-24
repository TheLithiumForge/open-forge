---
open-forge:
  description: Define the technology-neutral record checks, verified planning, application, verification, and recovery behavior for `library detach`
  responsibility: Define how one complete detach plan is formed, guarded, applied, verified, or refused without source availability
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Detach, Behavior, Mutation, Recovery, Safety, Determinism, CurrentTruth]
---

# library detach Behavior Contract

Detach checks each destination against its recorded mapping without opening the source.

See the [Library rules](../_library.md#shared-rules).

## Operation flow

```text
validated library ID, workspace, record, and flags
  -> exact selected library record and mapped destination path set
  -> source-independent derived relative targets
  -> complete no-follow destination and generated-region facts
  -> one verified ordered mutation plan
  -> effect-free preflight
  -> dry-run or lease-bound application
  -> under-lock revalidation and no-follow final checks
  -> typed recovery preparation, monotonic effects, and verification
  -> lock publication with the selected registration removed
  -> one typed result with residual truth
```

Record the exclusion for a valid ID even without a registration. A previous exclusion
doesn't show that Detach succeeded. If the absent ID is already excluded,
verify the no-op. Combine any saved permission grant with the exclusion in
one settings effect. Verify it before deleting links.

## Resolve the request

Validate the [Library ID and command inputs](../_library.md#library-ids) before looking up the registration.

The selected workspace is the exact current workspace or exact shared
`--workspace` value. The consumer `.agents` path and each recorded destination
path are resolved within that workspace. The resolver never searches for a
source root, substitutes a Git root, or accepts an external destination.

Read the [Library claims](../_library.md#library-claims). Validate each recorded
source path as a portable string without checking physical source containment.
Block any mapping that can't give a safe destination in this workspace.

## Destination checks

Derive each [destination and target](../_library.md#destination-mapping).
Check each parent component without following links or reparse points.
The existing `.agents` control directory must have no linked or reparse ancestry.
A missing required root or parent blocks all affected mappings. Reject
special entries, external transitions, aliases and unknown states. Apply
the [occupant rules](interface.md#exact-registered-occupants) without
resolving the source or reading its bytes.

For a removed destination, plan only the [navigation and registration changes](interface.md#record-changes)
allowed for that path. If no existing route exposes it, skip navigation.

## Complete Plan And Preflight

The ordered plan contains only:

- the removal exclusion and any approved grant in one settings change before link deletion;
- exact relative-file-link `Delete` effects for registered links whose raw
  target matches, including dangling links;
- permitted bounded generated-region replacements;
- a required ordinary ignore-file Replace; and
- an ordinary lock creation or replacement as the final publication
  effect.

Include all recorded mappings, no-follow parent and leaf checks and raw
target comparisons in [preflight](../_library.md#preview-and-application).
Preview reports each exact deletion, including dangling links, every retained
missing or changed ordinary destination, generated changes, record effects and
blockers. Retained destinations give `Attention2` even in preview.

## Owned Ignore Cleanup

Derive the surviving opted-in mapped-path union without source enumeration.
For a selected opted-in Library, validate the separate owned section and form
only its required ordinary ignore-file change with the exact prior snapshot.
Preserve authored bytes and other owners. A safely observed absent ignore file
needs no recreation. The [Interface](interface.md#owned-ignore-cleanup) retains
the existing permission boundary for a required write.

Include this effect in complete plan comparison, final reobservation, recovery,
source protection, application, verification and partial reporting. Verify it
after the selected content/navigation effects and before record publication.
It is companion state in the same plan, not an after-hook or implicit rollback.

## Application and recovery

Under the lease, recheck the selected record and each raw target. Verify
that retained ordinary files and missing leaves stay untouched. Neither gets
a link effect or an entry in [Library recovery](../_library.md#library-recovery).
Never follow the source to verify it.

Follow the shared [publication order](../_library.md#lock-publication). Check
the selected registration's absence or retention, including an empty Libraries
section after the final removal. Report `Attention2` for retained destinations
after the safe effects and registration change verify. A warning can't bypass
a failed check.

## Conformance Evidence

Apply the [shared checks](../_library.md#conformance) and the cases below.

### Detach checks

- exact parser and shared-flag behavior, ID grammar, unregistered-ID exclusions,
  and no source-root operand;
- normalized lock publication and registration properties, sorting, duplicate and malformed-record
  handling, selected-record resolution, and final-registration removal;
- source-independent behavior with missing source roots, files, and link
  targets, exact dangling links, positively missing and changed-ordinary
  retention, raw-target derivation, and no source-byte
  storage, read, write, or follow effect;
- no-follow consumer containment, real ordinary parents, missing-leaf and
  changed-ordinary `Attention2` handling, exact raw-target and leaf identity,
  different-link detection, ordinary and special occupants, aliases,
  Extension/lifecycle/library ownership, and hard-block refusal;
- all shared semantic statuses, stream and JSON parity, retained-destination
  `completed-with-warnings`/`Attention2`, exact source and occupant-byte
  preservation, and useful error actions.

For the public journeys, see the [Interface](interface.md#scenarios).

## Related Current Sources

- [library detach Contract Set](_detach.md)
