---
open-forge:
  description: Route the current Crystallized `index` contracts for its public interface, deterministic behavior, and accepted technical design
  responsibility: Route the current `index` contracts in candidate `contracts/index-candidate/` staging without changing command meaning
  tags: [Memory, Crystallized, CLI, Release, Command, Index, Contract, CurrentTruth]
---

# Index

Index rebuilds generated `Entries` from routed files and their metadata.

See the [Interface](interface.md) for inputs and effects and the [Behavior](behavior.md) for the checks before writing.
The [technical design](technical-design.md) follows both contracts and the [CLI Architecture](../../architecture.md).

## Candidate paths

The public command is `index`. Its contracts stay in `contracts/index-candidate/`.
Index has passed the physical identity check for `contracts/index/_index.md`.
Even if traversal reaches that entrypoint several times, Index must process the same physical file exactly once.
Changing this route still requires a separate migration decision.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Current Crystallized deterministic behavior, mutation lifecycle, safety, recovery, and conformance for `index`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Index #Behavior #CurrentTruth
- [Current Crystallized public interface for rebuilding bounded generated `Entries` from routed topology and authored metadata](interface.md) - #Memory #Crystallized #CLI #Release #Command #Index #Interface #CurrentTruth
- [Current accepted technical design for the current `index` command](technical-design.md) - #Memory #Crystallized #CLI #Release #Command #Index #TechnicalDesign #CurrentTruth
