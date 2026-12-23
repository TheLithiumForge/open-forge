---
open-forge:
  description: Current Crystallized Memory purpose, accepted authority, consolidation, replacement history, and optional Decisions and Documents roles
  responsibility: Define what makes accepted durable Memory valid without claiming that every authoritative result belongs in Memory
  tags: [Memory, Document, CurrentTruth, Evergreen, Framework, MemoryModel, Crystallized, Authority, Consolidation]
---

# Crystallized Memory

## State Contract

[Crystallized Memory](../../../../../../src/open-forge/.agents/memory/crystallized/_crystallized.md) contains accepted durable state within its stated scope.

It keeps one coherent current representation for each distinct question and scope. When accepted state changes, agents update, split, merge, or reshape the existing authoritative source rather than creating a competing current copy.

Other accepted results may live in matching #Core `routes`, source code, declared external systems, or scoped Crystallized `routes`. The [Memory authority boundary](model.md#authority-boundary) determines the appropriate destination.

## Rationale And Current Records

Optional Extensions provide two distinct accepted roles:

- [Decisions](../../../../../../src/extensions/planning/content/.agents/memory/crystallized/decisions/_decisions.md) from the Planning Extension preserve accepted rationale for important choices
- [Documents](../../../../../../src/extensions/project-documents/content/.agents/memory/crystallized/documents/_documents.md) from the Project Documents Extension integrate coherent current records or route to systems that hold them

These optional Decisions and Documents `routes` follow the universal [route-scope contract](../routing/scope.md). Their selected `route` chain determines their subject without changing either role.

Overlapping Decisions are consolidated, reshaped, or linked when their accepted rationale is compatible. Material divergence or competing accepted rationale is discussed instead of being merged silently. Rationale behind a replaced choice is archived or linked when it remains useful.

A Decision links forward to the authoritative source that expresses its result, and that source links back when the rationale helps future work. The [accepted-state contract](../truth.md#current-views-decisions-and-history) defines what Documents and Decisions each hold.

Copy-ready creation sources belong in [Templates](../primitives/templates.md), not in the Documents `route`.

Decisions and Documents are optional customizable child roles supplied by Extensions, not additional Memory states.

## Related Current Sources

- [Memory model](model.md)
- [Memory transitions](transitions.md)
- [Route scope and inheritance](../routing/scope.md)
- [Crystallized runtime maintenance](../../maintenance/payload/agents/memory/crystallized/_crystallized.md)
- [Accepted state and synchronization](../truth.md)
