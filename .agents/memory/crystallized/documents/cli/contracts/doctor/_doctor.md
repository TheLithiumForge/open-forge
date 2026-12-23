---
open-forge:
  description: Route the accepted current read-only Doctor Interface and Behavior contracts
  responsibility: Route the Doctor contracts without adding command meaning or implementation detail
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Doctor, CurrentTruth]
---

# Doctor

Doctor checks six areas of the workspace and reports the problems it finds.

The [Interface](interface.md) lists the findings and the [Behavior](behavior.md) explains how Doctor checks coverage.
Doctor is stateless and read-only. It takes no mutation lock and creates no plan, backup or temporary file.
It makes no Git, lifecycle or repair changes.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Current technology-neutral six-domain diagnosis, findings, coverage, and conformance for `doctor`](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Doctor #Behavior #Diagnosis #Determinism #Safety #CurrentTruth
- [Current accepted read-only interface for complete workspace diagnosis and repair next actions](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Doctor #Interface #Diagnosis #Findings #Safety #CurrentTruth
