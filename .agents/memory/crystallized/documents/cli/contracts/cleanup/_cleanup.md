---
open-forge:
  description: Route the accepted current root cleanup contracts for lease-validated recovery-bundle and draft deletion
  responsibility: Route cleanup's public Interface and technology-neutral Behavior without adding bundle policy or another activity mechanism
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Cleanup, Mutation, Recovery, Safety, CurrentTruth]
---

# Cleanup

The root `cleanup` command removes eligible recovery bundles and drafts from the selected workspace.

The [Interface](interface.md) explains which files qualify. There are no operands, artifact selectors or wizard.
The [Behavior](behavior.md) explains how Cleanup checks each store, deletes files under the workspace lock and verifies each deletion. Cleanup has no command-local technical design.

The [Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md) records decision D017A.
[Task 20](../../../../../archived/cli-development/tasks/operations/cleanup.md) records the implementation and test evidence.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Accepted technology-neutral catalogue, deletion, safety, monotonic recovery, and conformance for cleanup](behavior.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Cleanup #Behavior #Mutation #Recovery #Safety #Determinism #CurrentTruth
- [Accepted current public interface for operand-free, lease-validated cleanup of recognized recovery bundles and drafts](interface.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Cleanup #Interface #Mutation #Recovery #Safety #CurrentTruth
