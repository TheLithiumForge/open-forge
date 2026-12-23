---
open-forge:
  description: Current maintenance contract for the installable Patterns Core category entrypoint
  responsibility: Preserve Pattern selection, inspectable-shape semantics, recursive scope, source alignment, and deterministic route validity
  tags: [Memory, Document, CurrentTruth, Evergreen, Maintenance, Governance, Payload, Core, Pattern]
---

# Patterns Category Maintenance Contract

## Source

[`src/open-forge/.agents/patterns/_patterns.md`](../../../../../../../src/open-forge/.agents/patterns/_patterns.md) is the canonical installed Patterns entrypoint. The repository [Patterns entrypoint](../../../../../../patterns/_patterns.md) keeps repository-specific wording and local Entries. Shared shape obligations stay aligned without requiring byte equality.

The [current Patterns document](../../../framework/primitives/patterns.md) defines continuing structural reference, deliberate variation, scope, and relationships with other primitives. The [Core primitive model](../../../framework/primitives/model.md#roles) owns the comparative taxonomy.

## Contract

- The question is `## What reusable shape makes related work easy to create and inspect?`.
- Frontmatter uses #Core and #Pattern without a loading tag. The route stays on demand.
- The entrypoint directs agents to check Patterns when creating, changing, or reviewing something with visible structure
- Every routed Pattern defines one recognizable reusable shape and enough scope to judge relevance
- A new Pattern requires an accepted shape that remains useful for future related work
- One-off work, temporary transitions, and unsettled candidates do not become Patterns only because they have structure
- The entrypoint carries the current Patterns document's rules on [showing and labelling a shape](../../../framework/primitives/patterns.md#role), [departing from it](../../../framework/primitives/patterns.md#continuing-reference) and [keeping examples valid](../../../framework/primitives/patterns.md#examples-and-boundaries)
- The entrypoint links related sources, says which bind the shape and asks for links back from sources that apply it.
- Required behavior, procedures, and substantial choice rationale remain in their defining sources
- Binding shape requirements come from a rule or accepted requirement rather than Pattern classification alone.
- Child routes may narrow or preserve positive scope through the ordinary routing contract
- The installable source begins with no opinionated Pattern files

## Verification

- Check the shipped loader leaves Patterns on demand. Compare shared obligations with repository Patterns while retaining its declared local wording differences.
- Manually compare one Pattern with a real artifact. The shape, applicability, fixed parts and permitted variations must be understandable from those two sources. Resource parity does not prove that usability.
