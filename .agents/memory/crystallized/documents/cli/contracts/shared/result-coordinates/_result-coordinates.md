---
open-forge:
  description: Accepted shared CLI result envelope, source-location, status, exit, stream, and compatibility contracts
  responsibility: Route the public result-coordinate Interface and technology-neutral Behavior contracts
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Shared, Result, JSON, Status, CurrentTruth]
---

# Shared Result Coordinates

Result coordinates connect each command's result to its JSON envelope, source locations, process exit and output streams.

For example, the [Interface](interface.md) maps a status to its exit and stream.
The [Behavior](behavior.md) forms the coordinates from one command result.
The [operation contract](../../../shared-operation-contract.md#repetition-results-and-streams)
says when the mapping applies.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Technology-neutral formation and conformance for the public coordinates shared by CLI results](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Behavior #Result #JSON #Status #Compatibility #CurrentTruth
- [Public schema-3 envelope, source-location, status, exit, stream, and compatibility coordinates shared by CLI results](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Interface #Result #JSON #Status #Compatibility #CurrentTruth
