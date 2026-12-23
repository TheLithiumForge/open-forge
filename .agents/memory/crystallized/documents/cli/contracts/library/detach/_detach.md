---
open-forge:
  description: Route the public detach contract for removing one complete registered Workspace Library projection without touching its source
  responsibility: Route the detach Interface and Behavior Contracts without adding library lifecycle or filesystem design
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Detach, Mutation, Recovery, Safety, CurrentTruth]
---

# library detach Contract Set

`open-forge library detach` has two contracts for removing a Library.

See the [Interface](interface.md) for source-independent removal, retained files and results.
See the [Behavior](behavior.md) for record selection, destination checks and verification.
The [Library group](../_library.md#shared-rules) defines the rules these contracts share.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Define the technology-neutral record checks, verified planning, application, verification, and recovery behavior for `library detach`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Detach #Behavior #Mutation #Recovery #Safety #Determinism #CurrentTruth
- [Define the exact public syntax, source-independent link checks, verified effects, record, and results for `library detach`](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Detach #Interface #Mutation #Recovery #Safety #CurrentTruth
