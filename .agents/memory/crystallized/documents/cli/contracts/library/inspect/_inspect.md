---
open-forge:
  description: Route the accepted read-only Library inspect contracts for one exact library ID
  responsibility: Route Library inspect Interface and Behavior without adding mutation or source-reference authority
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Inspect, Interface, Behavior, ReadOnly, CurrentTruth]
---

# library inspect Command

`open-forge library inspect` has two contracts for comparing one Library.

See the [Interface](interface.md) for ID selection, comparison results and errors.
See the [Behavior](behavior.md) for inventory and comparison order.
The [Library group](../_library.md#shared-rules) defines the rules these contracts share.

## Axioms

- inherited - No local axioms; loaded ancestor entrypoints remain active.

## Entries

- [Accepted technology-neutral behavior for complete Library inventory and exact projection comparison](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Inspect #Behavior #ReadOnly #Determinism #CurrentTruth
- [Accepted public interface for complete Library inventory and exact projection comparison](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Inspect #Interface #ReadOnly #Workspace #CurrentTruth
