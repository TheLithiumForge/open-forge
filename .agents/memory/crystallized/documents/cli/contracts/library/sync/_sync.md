---
open-forge:
  description: Route the public sync contract for reconciling one registered Workspace Library with its complete current inventory
  responsibility: Route the sync Interface and Behavior Contracts without adding library lifecycle or filesystem design
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Sync, Mutation, Recovery, Safety, CurrentTruth]
---

# library sync Contract Set

`open-forge library sync` has two contracts for updating a Library.

See the [Interface](interface.md) for source availability, reconciliation effects and results.
See the [Behavior](behavior.md) for path sets, collision checks and verification.
The [Library group](../_library.md#shared-rules) defines the rules these contracts share.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Define the technology-neutral inventory, reconciliation, planning, application, verification, and recovery behavior for `library sync`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Sync #Behavior #Mutation #Recovery #Safety #Determinism #CurrentTruth
- [Define the exact public syntax, complete-inventory requirement, reconciliation effects, record, and results for `library sync`](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Sync #Interface #Mutation #Recovery #Safety #CurrentTruth
