---
open-forge:
  description: Accepted current shared source-reference Interface and Behavior contract set
  responsibility: Route the accepted source-reference contract files while keeping their Interface and Behavior roles separate
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Source, Reference, CurrentTruth]
---

# CLI Source References

A source reference identifies a source by automatic ID or exact path.

If an ID matches several sources, use the [Interface](interface.md) to choose
an exact path. The [Behavior](behavior.md) explains how the CLI checks the
identity and reports collisions.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Accepted current technology-neutral resolution and conformance for shared CLI source references](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Source #Reference #Behavior #CurrentTruth
- [Accepted current caller-visible contract for shared CLI source references](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Source #Reference #Interface #CurrentTruth
