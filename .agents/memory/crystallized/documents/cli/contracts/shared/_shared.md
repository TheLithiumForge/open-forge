---
open-forge:
  description: Permanent route for accepted shared CLI contract sets
  responsibility: Route accepted shared contracts while keeping their Interface and Behavior roles separate
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Shared, CurrentTruth]
---

# Shared CLI Contracts

The shared contracts define inputs and results that several Open Forge commands use.

For example, every command accepts global flags. Only commands that declare
source filters accept `--include` and `--exclude`. Other commands reject them as unknown.

## Contract Roles

- [Global flags](global-flags/_global-flags.md) select the workspace, presentation and terminal actions.
- [Source references](source-references/_source-references.md) identify sources by ID or path.
- [Source filters](source-universe-filters/_source-universe-filters.md) select the logical sources a command considers.
- [Result coordinates](result-coordinates/_result-coordinates.md) give the envelope, source locations, status, exit, streams and compatibility rules.
- [Plain docs](plain-docs/_plain-docs.md) give the plan, selection flags and strip parts that `uninstall` and `export` share.
- [Workspace permissions](workspace-permissions/_workspace-permissions.md) apply where a command opts in to exact path grants, approval, reporting and publication.

These accepted contracts live permanently in
`.agents/memory/crystallized/documents/cli/contracts/shared/`. The child pages
route to them. Link directly to the Interface for public meaning or the
Behavior for resolution and conformance. The [command rules](../_contracts.md#shared-rules)
apply to each pair.

The contracts are independent of technology. The [CLI Architecture](../../architecture.md)
sets the rules for binding, filesystem access, physical identity, runtime and
test evidence. Shared features use [CLI Technical Designs](../../technical-designs/_technical-designs.md)
without a command-local design.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Accepted current shared global-flag Interface and Behavior contract set](global-flags/_global-flags.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Global #Flag #CurrentTruth
- [Route the plain-docs plan that uninstall and export share, with its selection flags, strip parts and flatten](plain-docs/_plain-docs.md) - #Memory #Crystallized #CLI #Command #Contract #Strip #Uninstall #Export #Shared #CurrentTruth
- [Accepted shared CLI result envelope, source-location, status, exit, stream, and compatibility contracts](result-coordinates/_result-coordinates.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Result #JSON #Status #CurrentTruth
- [Accepted current shared source-reference Interface and Behavior contract set](source-references/_source-references.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Source #Reference #CurrentTruth
- [Permanent route for the shared operation-specific source-universe filter contracts](source-universe-filters/_source-universe-filters.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Shared #Source #Universe #Filter #CurrentTruth
- [Route the accepted shared authored destination permission contracts](workspace-permissions/_workspace-permissions.md) - #Memory #Crystallized #CLI #Contract #Shared #Permission #CurrentTruth
