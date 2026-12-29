---
open-forge:
  description: Accepted behavior for route exclude planning, preservation and recovery
  responsibility: Define deterministic route exclude resolution, mutation and verification
  tags: [Memory, Crystallized, CLI, Release, Command, Behavior, Route, Exclude, Mutation, CurrentTruth]
---

# route exclude Behavior Contract

Route Exclude matches the requested path to a Loader row and checks which settings must change.

See the [Route rules](../_route.md#shared-rules). The [Interface](interface.md) defines inputs and results.

## Workspace Layout

Use the same layout-aware target classification as Include. Preserve literal registrations and typed effect kinds, and revalidate the layout under the lease.

## Request Resolution

Use the [registration checks](../_route.md#registration-checks) to validate paths, read the control files and match rows before planning.
Allow a missing file or exact registered outside folder while retaining containment and target-kind checks. A missing folder declaration supplies its logical identity, not permission to inspect an unsafe target or remove content.

Folder deregistration retains the common layout and anchor observations, but does not recursively scan descendants, require the tree to become readable, or restore an anchor. It changes only the matching registration and Loader rows. Explicit Include owns any later re-registration or relisting.

## Planning

Remove all matching declarations and turn a primary-category catalogue off through
loader membership. Plan external deregistration through the settings
root-deregistration planner. Preserve every unrelated authored row.
For folders, use the outside-route deregistration adapter and remove matching rows for the catalogue the directory uses, including a README, and for its earlier catalogues. Preserve an independent file registration, every unrelated registration and authored row order. File exclusion never removes an independent folder registration. Retain before and intended layouts through planning and verification.

Keep target bytes and all writes outside the two control files out of the plan.
