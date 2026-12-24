---
open-forge:
  description: Accepted detailed command contracts for the current replacement Open Forge CLI after Gate 2 and Gate 3 closeout
  responsibility: Route current command behavior and implementation-boundary contracts without presenting unfinished commands as implemented
  tags: [Memory, Crystallized, CLI, Release, Command, Interface, Contract, CurrentTruth, Evergreen, Architecture]
---

# CLI Command Contracts

The CLI command contracts define what each Open Forge command accepts, does and reports.

For example, the [Cleanup Interface](cleanup/interface.md) tells you what a dry run shows.
The [Cleanup Behavior](cleanup/behavior.md) explains how Cleanup checks the catalogue again before deleting anything.

Gate 2 command definition, Gate 3 Architecture and current-source reconciliation are complete.
The command set includes root `remove`. The CLI is available as a public beta.
Check [Distribution](../distribution.md) for published versions and tested platforms
and [CLI Development](../../../../working/cli-development/_cli-development.md) for implementation and release work.

## Shared Rules

All command pairs follow the [contract roles](../command-contract-set.md#interface-contract).
An Interface gives the inputs and results. Its Behavior gives the steps that produce them.

### Every command

- For options, defaults, repetition and terminal modes, use the [global flags](shared/global-flags/interface.md#accepted-flags).
  Each leaf gives its purpose and Usage. The [help layout](shared/global-flags/interface.md#help-layout) sets the order and format of the other sections.
- For workspace commands, use the [selected layout](../shared-operation-contract.md#workspace-layout).
  Follow the [frontmatter rules](../shared-operation-contract.md#frontmatter-form) when reading or generating metadata.
  Exclude [runtime storage](../shared-operation-contract.md#runtime-storage) before reading sources or searching folders for them.
  Path and transcript examples using `.agents` show the default layout unless marked otherwise.

### Shared Native Report

Every domain result uses the [shared presentation rules](../shared-operation-contract.md#shared-presentation-rules)
and [result coordinates](shared/result-coordinates/interface.md#schema-3-envelope).
The [status table](shared/result-coordinates/interface.md#status-exit-and-stream-coordinates)
sets the process exit and text stream. Format, detail and filtering leave the
status, exit, effects, coverage, order and counts unchanged. Each command gives
its own conditions, headlines and `data` by level. Root effects and recovery
receipts stay complete at every level. There is no alternate envelope or legacy report.

Use the [findings catalogue rules](../shared-operation-contract.md#findings-catalogues)
for errors and warnings. The [wording references](../command-contract-set.md#executable-wording-references)
link stable IDs to the typed factories for each reviewed journey. Where an Interface
gives transcripts by status, each shows one representative text result.
Independently reviewed snapshots and state checks record the output evidence.

### Writing commands

Follow the [typed operation flow](../shared-operation-contract.md#typed-operation-flow)
for preflight, consent, revalidation and verification. The [workspace lock and recovery rules](../shared-operation-contract.md#workspace-lock-and-historical-recovery)
cover runtime files, earlier bundles, drafts and lock failures. Apply the
[recovery rules](../shared-operation-contract.md#recovery-and-cleanup-boundaries)
to the current operation. The [mutation design](../technical-designs/mutation-and-recovery.md)
defines the lock, archive, final-leaf checks and atomic writes.

For Framework Install, Update and Route Init, use the [ownership receipts](../shared-operation-contract.md#ownership-receipts).
For Extension Install, Update and Remove and Library Attach, Sync and Detach,
use the [permission inputs and results](shared/workspace-permissions/interface.md)
and [approval steps](shared/workspace-permissions/behavior.md).

### Workspace checks

Status and Doctor use the same [ownership and target checks](../shared-operation-contract.md#ownership-and-target-checks).
They and Cleanup [read both recovery stores](../shared-operation-contract.md#reading-both-recovery-stores)
using the [schema-v1 attribution rules](../technical-designs/mutation-and-recovery.md#schema-v1-attribution-vocabulary).
Each Interface specifies where its store records appear.

### Implementation evidence

The [CLI Architecture](../architecture.md) sets the implementation rules.
Status, Doctor, Repair, Cleanup, Help, References and Framework Update have no command-local technical design.
For Status, Doctor, Install, Update and the Extension family, Gate 5 must test
source-generated YamlDotNet and STJ serialization, fixed Markdig where used,
real `System.IO`, Native AOT, OS locking, isolated tests and package journeys.
The contracts specify the required evidence. They don't establish that the
implementation passed. The [distributed assets](../distribution.md#staging-packing-and-checksums)
have a deterministic inventory and hashes that identify the embedded Framework
and first-party Extension sources. These say nothing about the files installed in
a particular workspace or the runtime implementation.

## Command families

- Use the [Extension rules](extension/_extension.md#shared-rules) for package sources, installed files and ownership.
- Use the [Library rules](library/_library.md#shared-rules) for source roots, registrations and relative links.
  The [Workspace Libraries design](../technical-designs/workspace-libraries.md) defines the record, inventory, projection and recovery.
- Use the [Route rules](route/_route.md#shared-rules) for source selection, navigation and structural changes.
  Move takes an eligible ordinary unmanaged leaf or category. Remove can also take managed
  content, release its claims and save exclusions under its own safety rules.
- Use the [plain-docs plan](shared/plain-docs/_plain-docs.md), with its strip parts and flatten, for `uninstall` and `export`.
  [`uninstall`](uninstall/_uninstall.md) removes the Framework and Extension files Open Forge installed and still
  recognizes, its managed sections and its state. [`export`](export/_export.md) writes the project as uninstall
  would leave it to a new folder.

The [MVP Architecture](../mvp-architecture.md)
records the frozen `open-forge-old` implementation as historical reference. The
active development records track execution without replacing these contracts.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Route the accepted current root cleanup contracts for lease-validated recovery-bundle and draft deletion](cleanup/_cleanup.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Cleanup #Mutation #Recovery #Safety #CurrentTruth
- [Current Crystallized contract set for stateless ordered context resolution, projection, and explicit link expansion](context/_context.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Context #CurrentTruth
- [Route the accepted current read-only Doctor Interface and Behavior contracts](doctor/_doctor.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Doctor #CurrentTruth
- [Route the export contracts that write the project as uninstall would leave it to a new folder](export/_export.md) - #Memory #Crystallized #CLI #Command #Contract #Export #CurrentTruth
- [Route the accepted current Extension list, inspect, create, install, update, and remove contracts](extension/_extension.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Lifecycle #CurrentTruth
- [Route the accepted current `find` contracts for deterministic source inventory and typed tag or heading discovery](find/_find.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Find #Discovery #Tag #Heading #CurrentTruth
- [Read built-in Open Forge topics without a workspace](help/_help.md) - #Memory #Crystallized #CLI #Command #Contract #Help #CurrentTruth
- [Route the current Crystallized `index` contracts for its public interface, deterministic behavior, and accepted technical design](index-candidate/_index-candidate.md) - #Memory #Crystallized #CLI #Release #Command #Index #Contract #CurrentTruth
- [Route the current install contracts for setup selection, restoration, management establishment and verification](install/_install.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Install #Framework #Lifecycle #CurrentTruth
- [Route the accepted current Workspace Library list, inspect, attach, sync, and detach contracts](library/_library.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Workspace #CurrentTruth
- [Routing-only entrypoint for the accepted current `references` command contracts](references-candidate/_references-candidate.md) - #Memory #Crystallized #CLI #Release #Command #Contract #References #CurrentTruth
- [Remove workspace content through one root command and keep Open Forge from restoring it](remove/_remove.md) - #Memory #Document #CLI #Contract #Remove #CurrentTruth
- [Route the accepted current Repair Interface and Behavior contracts for exact and guided local repair](repair/_repair.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Repair #CurrentTruth
- [Routing-only group entrypoint for the `route` command family](route/_route.md) - #Memory #Crystallized #CLI #Release #Command #Route #Contract #CurrentTruth
- [Permanent route for accepted shared CLI contract sets](shared/_shared.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #CurrentTruth
- [Current Crystallized contract set for workspace status, context-size comparison, root customization, managed Extensions, and recognized recovery bundles](status/_status.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Status #CurrentTruth
- [Route the three tool commands that list, install and remove supported third-party tools](tool/_tool.md) - #Memory #Document #CLI #Tool #CurrentTruth
- [Route the uninstall contracts that take Open Forge back out of a workspace while keeping the files the user wrote](uninstall/_uninstall.md) - #Memory #Crystallized #CLI #Command #Contract #Uninstall #Lifecycle #Mutation #CurrentTruth
- [Route the accepted current root Framework update contracts for trusted managed reconciliation](update/_update.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Update #Framework #Lifecycle #CurrentTruth
