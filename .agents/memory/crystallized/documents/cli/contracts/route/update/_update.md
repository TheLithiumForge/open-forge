---
open-forge:
  description: Routing-only entrypoint for the accepted `route update` command contracts
  responsibility: Route `route update` help to its Interface, Behavior, and bounded Technical Design
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Route, Update, Metadata, Template, Mutation, TechnicalDesign, CurrentTruth]
---

# route update

Update patches routed metadata or adds Template content to an eligible empty body.

See the [Interface](interface.md) for the metadata flags and the [Behavior](behavior.md) for patching and verification.

The [technical design](technical-design.md) defines the `CLI-EDGE-016` check for an attached empty value and the edits that keep authored `applyTo` placement and unrelated bytes.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Accepted current technology-neutral resolution, effects, safety, recovery, and conformance for `route update`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Update #Behavior #Metadata #Template #Mutation #CurrentTruth
- [Accepted current public interface for patching one existing routed Markdown source and completing a protected Template body when eligible](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Update #Interface #Metadata #Template #Mutation #CurrentTruth
- [Define Route Update's bounded parser exception and byte-preserving applicability metadata patch](technical-design.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Update #TechnicalDesign #Parser #EdgeCase #Metadata #Mutation #CurrentTruth
