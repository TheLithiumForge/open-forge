---
open-forge:
  description: Route the accepted current Repair Interface and Behavior contracts for exact and guided local repair
  responsibility: Route the Repair contracts without adding mutation meaning or implementation detail
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Repair, CurrentTruth]
---

# Repair

Repair checks the current diagnosis and applies supported fixes.

The [Interface](interface.md) lists the selection and relink options. The [Behavior](behavior.md) explains how Repair resolves conflicts, verifies the changes and checks the diagnosis again.
Some Doctor findings need a lifecycle command or an authored change. Repair never writes that content or decides ownership.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Current technology-neutral exact and guided Repair lifecycle, safety, recovery, and conformance](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Repair #Behavior #Mutation #Safety #Recovery #CurrentTruth
- [Current accepted interface for automatic, guided, explicit-relink, and dry-run Repair](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Repair #Interface #Mutation #Relink #Safety #CurrentTruth
