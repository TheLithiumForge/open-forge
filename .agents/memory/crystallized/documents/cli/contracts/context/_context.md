---
open-forge:
  description: Current Crystallized contract set for stateless ordered context resolution, projection, and explicit link expansion
  responsibility: Route the current Context Interface, Behavior, and subordinate Technical Design
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Context, CurrentTruth]
---

# Context

Context gathers the workspace sources you need for a task.

The [Interface](interface.md) describes what you can request. The [Behavior](behavior.md) explains how Context follows the graph, orders the reads and checks completeness without writing.
The [technical design](technical-design.md) implements both contracts under the [CLI Architecture](../../architecture.md).

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Current technology-neutral closure, graph, projection, result, safety, and conformance behavior for `context`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Context #Behavior #Determinism #Graph #Projection #CurrentTruth
- [Current public interface and observable result for stateless ordered `context` resolution, projection, and explicit link expansion](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Context #Interface #Route #Scope #Projection #Graph #CurrentTruth
- [Accepted context implementation design subordinate to the current CLI Architecture](technical-design.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Context #TechnicalDesign #Implementation #CurrentTruth
