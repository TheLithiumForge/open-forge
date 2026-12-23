---
open-forge:
  description: Routing-only entrypoint for the accepted current `references` command contracts
  responsibility: Route the references Interface and Behavior Contracts without defining command meaning
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, References, CurrentTruth]
---

# References

References reports direct links into or out of one source.

Use the [Interface](interface.md) to choose a direction and the [Behavior](behavior.md) to check scan coverage and safety.

## Candidate path

The public command identity is `references`, and the candidate contract set is
located under `contracts/references-candidate/`. The replacement `index` command
has proved the required physical-identity behavior for the final
compatibility-name path `contracts/references/_references.md`: recognizing
`_references.md` does not create a second logical source because the same
physical entrypoint is canonicalized by identity and processed once. Candidate
staging remains until a separate accepted route migration moves the contracts;
the proved conformance behavior does not authorize that migration.

References ships with the public beta CLI. It never loads target bodies into context or fetches external URLs.

## Routing And Help

This entrypoint routes the two local contracts used by `references`. Help for the
operation exposes one required source reference, the exact direction selector,
the incoming source-universe filters, shared global flags, and examples.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Technology-neutral behavior and conformance for direct incoming and outgoing reference inspection](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #References #Behavior #Links #CurrentTruth
- [Current public interface and observable result for direct incoming and outgoing reference facts](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #References #Interface #Links #CurrentTruth
