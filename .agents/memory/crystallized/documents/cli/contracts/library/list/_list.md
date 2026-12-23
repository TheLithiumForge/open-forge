---
open-forge:
  description: Route the accepted read-only Library list contracts for bounded record and registered-link observations
  responsibility: Route Library list Interface and Behavior without adding source-inventory or mutation authority
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, List, Interface, Behavior, ReadOnly, CurrentTruth]
---

# library list Command

`open-forge library list` has two contracts for checking registered links.

See the [Interface](interface.md) for syntax, link states and results.
See the [Behavior](behavior.md) for bounded record and link checks.
The [Library group](../_library.md#shared-rules) defines the rules these contracts share.

## Axioms

- inherited - No local axioms; loaded ancestor entrypoints remain active.

## Entries

- [Accepted technology-neutral behavior for bounded read-only Library list observations](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #List #Behavior #ReadOnly #Determinism #CurrentTruth
- [Accepted public interface for bounded read-only Library list observations](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #List #Interface #ReadOnly #Workspace #CurrentTruth
