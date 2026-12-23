---
open-forge:
  description: Current Crystallized contract set for workspace status, context-size comparison, root customization, managed Extensions, and recognized recovery bundles
  responsibility: Route the current Status Interface and Behavior contracts
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Status, CurrentTruth]
---

# Status

Status reports the workspace state and how much context its sources add.

The [Interface](interface.md) shows the summary and the [Behavior](behavior.md) explains how Status counts sources.
Status only reads the workspace, so it doesn't take the mutation lock.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Current technology-neutral Status operation, closed inspection accounting, result formation, and conformance](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Status #Behavior #Determinism #Measurement #Safety #CurrentTruth
- [Current accepted interface for workspace status, context-size comparison, root customization, managed Extensions, and recognized recovery bundles](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Status #Interface #Context #Measurement #Extension #Recovery #CurrentTruth
