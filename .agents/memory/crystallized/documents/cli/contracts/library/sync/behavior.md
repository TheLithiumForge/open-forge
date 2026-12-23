---
open-forge:
  description: Define the technology-neutral inventory, reconciliation, planning, application, verification, and recovery behavior for `library sync`
  responsibility: Define how one complete sync plan is formed, guarded, applied, verified, or refused
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Sync, Behavior, Mutation, Recovery, Safety, Determinism, CurrentTruth]
---

# library sync Behavior Contract

Sync compares the complete source inventory with the recorded paths before it plans any retirement.

See the [Library rules](../_library.md#shared-rules).

## Operation flow

```text
validated library ID, workspace, record, and flags
  -> exact selected record and recorded source root
  -> complete current eligible source inventory
  -> current-versus-registered path sets
  -> every destination, parent, raw-target, and generated-region fact
  -> one deterministic ordered reconciliation plan
  -> effect-free preflight
  -> dry-run or lease-bound application
  -> under-lock revalidation and no-follow final checks
  -> typed recovery preparation, monotonic effects, and verification
  -> record publication last and one typed result
```

Apply [removal settings](../_library.md#removal-settings) before changing any
mapping. For example, root `remove` releases one owned link and records its
destination. Sync leaves that path absent while updating the others. Excluded
paths are not restored, changed, pruned or newly claimed.

## Resolve the request

Validate the [Library ID and command inputs](../_library.md#library-ids) before looking up the registration.

Use the current workspace or exact `--workspace` directory. Don't search parents
or substitute a Git root. Select the [Library claim](../_library.md#library-claims)
by ID. With a missing lock, report the ownership observation and stop without
effects. Check the recorded [source root](../_library.md#source-root). An
incomplete [inventory](../_library.md#source-inventory) stops all effects with
`incomplete` and an unavailable-source message.

## Set Reconciliation

Apply the [Windows link rules](../_library.md#windows-links). In preview or
application, report an unreadable matching link as `library-sync.mapping-blocked`
with no effects. Never upgrade it or report it as current.

Let `P` be the complete current eligible source path set and `R` be the
selected library's registered `paths` set. Both sets use canonical source-relative strings. The recorded destination root
derives all consumer leaves. Sync forms `P ∩ R`, `P \\ R`, and `R \\ P` in
deterministic portable-path order before planning effects.

Check every [destination mapping](../_library.md#destination-mapping), then
apply the [reconciliation table](interface.md#reconciliation-effects). A source
that becomes an entrypoint, overwrite companion, lifecycle or manager control,
link or special entry leaves `P`. Require complete inventory and exact link
identity before retiring it. Never sweep paths outside both sets.

## Navigation and record

For additions and retirements, plan [generated navigation](../_library.md#generated-navigation).
If a required region is missing, ambiguous, changed or unsafe, stop with
`blocked` or `incomplete` as the facts require. Build the intended versioned
record from the [resulting paths](interface.md#record-changes).

## Owned Ignore Reconciliation

Preserve selected and surviving registrations' optional ignore intent. When
selected intent is true, derive the intended union of opted-in mapped leaves
from ownership facts; other Library sources need no inventory. Validate and
rewrite only the recognized Library-owned section, preserving authored and
Install bytes. The [Interface](interface.md#owned-ignore-rules) defines the
permission and exclusion boundary.

Carry an ordinary ignore-file change paired with its exact prior snapshot
through whole-plan comparison, permission, lease reobservation, recovery,
application, verification and result formation. A prior-missing Create uses
the existing reversible ordinary-file recovery kind. Include ignore-only
changes in effect detection. Verify the change before publishing ownership;
drift or failure never becomes successful no-op or early record publication.

## Complete Plan And Preflight

The ordered plan contains only:

- an approved settings create or replace before content changes;
- real ordinary parent-directory Create effects required by new or missing
  links;
- relative-file-link Create effects for exact missing destinations;
- relative-file-link Delete effects for retired destinations whose registered
  raw target is exact;
- permitted bounded generated-region replacements;
- a required ordinary ignore-file Create or Replace; and
- one ordinary consumer-record Replace effect when the sorted record changes.

Include inventory coverage, both sets, all collision checks and exact missing
or registered targets in [preflight](../_library.md#preview-and-application).
A missing retired link blocks the whole plan. A retained current ordinary
file still requires permission and ownership checks. Preview reports every
creation, retirement, generated change, record change and blocker. It keeps
the restored-link warning and names any retained path with `incomplete`.

## Application and recovery

Under the lease, compare both `P` and `R` and recheck every raw target.
Revalidate a retained ordinary file without changing it or including it in
[Library recovery](../_library.md#library-recovery). Fresh unsafe or unavailable
conditions at an effect target stop all further changes. Keeping one changed
file never lets Sync continue past another unsafe mapping.

Follow the shared [publication order](../_library.md#lock-publication). A no-op
requires an exact inventory, record, registered links and navigation with
no ignore change. Don't write a record for a no-op. Count only independent
safe effects when a changed ordinary file stays in place.

## Conformance Evidence

Apply the [shared checks](../_library.md#conformance) and the cases below.

### Sync checks

- exact parser and shared-flag behavior, singleton ID, no source-root operand,
  terminal modes, and unknown-ID invalidity;
- forgiving lock reads and registration properties, sorting, duplicates, malformed-record
  preservation, source-root/path validation, and namespace separation from
  automatic source IDs;
- strict source-root lexical and physical containment, ordinary source/destination
  directories, no-link/reparse ancestry, aliases, per-effect source-tree
  exclusion, complete inventory, inaccessible-subtree `incomplete`, and
  every excluded entry;
- complete-before-retirement set formation, `P ∩ R`, `P \\ R`, and `R \\ P`
  effects, missing-current-link restoration with Attention2, exact raw-target
  retirement including dangling links, missing-retired-link blocking,
  changed-ordinary-current-mapping retention with independent safe effects and
  Incomplete3 naming, no-independent-work blocking, other unsafe/unavailable
  no-effect boundaries, local-sibling preservation, and no adoption;
- destination containment, real parent-directory support, relative-file-link
  identity, no copy fallback, Extension/lifecycle/library ownership, and
  two-library collisions;
- complete no-op, Attention2/`completed-with-warnings`, Incomplete3 with
  retained destination or source-unavailable truth, Invalid4 for noninteractive
  confirmation without `--automatic`, `blocked`, `failed`, and `cancelled`
  result mapping with human/JSON parity and useful actions.

For the public journeys, see the [Interface](interface.md#scenarios).

## Related Current Sources

- [library sync Contract Set](_sync.md)
