---
open-forge:
  description: Route the accepted current `find` contracts for deterministic source inventory and typed tag or heading discovery
  responsibility: Route the accepted current `find` contracts
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Find, Discovery, Tag, Heading, CurrentTruth]
---

# Find Command Contract Set

## Status And Authority

This folder is the routed Crystallized contract set for the accepted current
`find` command.

## Contract Roles

- [Interface](interface.md) - what you can enter and what `find` returns
- [Behavior](behavior.md) - how `find` checks coverage and builds a repeatable result without changing the workspace
- [Technical Design](technical-design.md) - the chosen .NET Native AOT implementation and its evidence requirements, subject to both contracts and the [CLI Architecture](../../architecture.md)

For `--include` and `--exclude`, see [Find's source filters](interface.md#source-universe-filters).

## Entries

- [Accepted current technology-neutral operation flow, coverage mechanics, and conformance for `find`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Find #Behavior #Discovery #Determinism #Coverage #CurrentTruth
- [Complete accepted current public surface and observable result for deterministic `find` discovery](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Find #Interface #Discovery #Tag #Heading #Filter #Projection #CurrentTruth
- [Accepted current implementation design for deterministic `find` discovery](technical-design.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Find #TechnicalDesign #Implementation #Traceability #CurrentTruth
