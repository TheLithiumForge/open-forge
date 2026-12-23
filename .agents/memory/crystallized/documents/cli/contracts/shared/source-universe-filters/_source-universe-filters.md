---
open-forge:
  description: Permanent route for the shared operation-specific source-universe filter contracts
  responsibility: Route the shared Interface and Behavior contracts for repeatable source-universe selection
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Shared, Source, Universe, Filter, CurrentTruth]
---

# Shared Source-Universe Filters

Source filters select the logical sources a command searches.

The public beta supports them in `find` and `references`. The [Interface](interface.md)
defines the selectors and the facts a command reports about them. The [Behavior](behavior.md)
explains how to resolve and expand selectors and combine the results safely.

## Scope Boundary

Each command defines its status, whether the filters apply, the default set
of sources, required coverage and output rows.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Technology-neutral resolution, expansion, set formation, safety, determinism, and conformance for shared source-universe filters](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Source #Universe #Filter #Behavior #Determinism #CurrentTruth
- [Shared caller-visible contract for operation-specific source-universe selection](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Source #Universe #Filter #Interface #CurrentTruth
