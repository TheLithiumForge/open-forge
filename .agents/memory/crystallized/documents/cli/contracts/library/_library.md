---
open-forge:
  description: Route the accepted current Workspace Library list, inspect, attach, sync, and detach contracts
  responsibility: Provide Library group help, define the shared source-root boundary, and route child contracts without defining operation behavior
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Workspace, CurrentTruth]
---

# library Command Group

## Status And Authority

This is the accepted current Crystallized routing entrypoint for the
`open-forge library` command group. The group exposes one stable command order
and does not perform a library operation in its bare form. The child contract
sets define the operation meaning; this entrypoint defines only group routing,
help order, and the shared boundary.

The exact command and help order is:

1. `open-forge library list [global flags]`
2. `open-forge library inspect <library-id> [global flags]`
3. `open-forge library attach <library-id> <source-root> [--to <workspace-relative-directory>] [--git-ignore <true|false>] [--allow-path <path>...] [--dry-run] [--automatic] [global flags]`
4. `open-forge library sync <library-id> [--dry-run] [--automatic] [global flags]`
5. `open-forge library detach <library-id> [--dry-run] [--automatic] [global flags]`

The five child contract sets are routed by this group in the order above.
`list` and `inspect` are read-only; `attach`, `sync`, and `detach` have their
own command-local contracts and mutation boundaries. No additional Library
command or alias is implied by this group.

## Shared Library Boundary

Workspace Libraries register a contained source root for one consumer workspace
and recursively expose eligible source files below a recorded destination root
through individual relative file links. The [Source Root](#source-root) rules below define that root. Optional Attach `--to` defaults to the workspace root (`.`). The source root and the consumer workspace retain separate identities.
Library registrations come from the `libraries` claims in
`.agents/open-forge.lock.json`, alongside separate Framework and Extension claims.
Each Library records its ID, source root, destination root, source-relative
paths and optional ignore intent. The lock is an ownership receipt and never gates a command. Unavailable
claims are reported without adopting matching links. Library IDs remain separate
from automatic source IDs and are not source-reference operands.

The [Workspace Libraries Technical Design](../../technical-designs/workspace-libraries.md)
is the shared realization source for this group. It is linked here by its
accepted relative path and is not authored by this contract pack.

Both routed read-only commands use the shared [Global CLI Flags](../shared/global-flags/interface.md),
the shared [Result Coordinates](../shared/result-coordinates/interface.md), and
the shared source-ID derivation in [CLI Source References](../shared/source-references/interface.md).
They do not acquire a lock, create recovery state, or mutate a workspace,
record, source, or link.

### Source Root

These rules apply to List, Inspect, Attach and Sync. [Detach](detach/behavior.md)
does not require the source root to exist.

The source root is a non-empty canonical portable workspace-relative directory,
strictly contained by the selected workspace lexically and physically. It has
no absolute, empty, backslash, `.` or `..` segment and no portable alias. Every
ancestor and the selected root must be a real ordinary directory, without
symlink, junction or reparse ancestry. No specially named child is required.
The selected directory itself scopes the recursively discovered eligible files.

An absent or non-directory source root is `invalid-input` for Attach. For an existing
registration, unavailable or missing source facts make Inspect or Sync
`incomplete`; a readable non-directory root is `invalid-input`. Unsafe containment,
linked ancestry or ambiguous identity is `blocked`. List reports only bounded
root availability and does not enumerate descendants. An incomplete source is
never an empty source inventory.

The consumer workspace and its existing ordinary `.agents` control directory
remain consumer-owned. These operations do not create or replace either root.
The destination root may be an ancestor of a contained source root, including
`.`. Actual destination leaves and every mutation target must remain outside
all selected and registered source trees. This per-leaf check preserves source
contents without forbidding workspace-root projection.

## Child Contract Sets

- [`list/`](list/_list.md) reports bounded consumer-record and registered-link
  observations without a complete source inventory.
- [`inspect/`](inspect/_inspect.md) inventories one source root completely and
  compares its eligible projection with the exact registered paths and links.
- [`attach/`](attach/_attach.md) registers one contained source root and creates
  its declared projections under its own mutation contract.
- [`sync/`](sync/_sync.md) reconciles one registered library with a complete
  current source inventory under its own mutation contract.
- [`detach/`](detach/_detach.md) removes one registered library projection
  under its own mutation contract without touching its source.

The group entrypoint does not duplicate any child Interface or Behavior
Contract, and it does not define the mutation commands' plans or effects.

## Axioms

- inherited - No local axioms; loaded ancestor entrypoints remain active.

## Entries

- [Route the public attach contract for registering one contained Workspace Library and projecting its complete eligible inventory](attach/_attach.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Attach #Mutation #Recovery #Safety #CurrentTruth
- [Route the public detach contract for removing one complete registered Workspace Library projection without touching its source](detach/_detach.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Detach #Mutation #Recovery #Safety #CurrentTruth
- [Route the accepted read-only Library inspect contracts for one exact library ID](inspect/_inspect.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Inspect #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the accepted read-only Library list contracts for bounded record and registered-link observations](list/_list.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #List #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the public sync contract for reconciling one registered Workspace Library with its complete current inventory](sync/_sync.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Sync #Mutation #Recovery #Safety #CurrentTruth
