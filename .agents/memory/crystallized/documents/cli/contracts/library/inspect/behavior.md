---
open-forge:
  description: Accepted technology-neutral behavior for complete Library inventory and exact projection comparison
  responsibility: Define Inspect subject resolution, eligible inventory, registered/observed comparison, result formation, and conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Inspect, Behavior, ReadOnly, Determinism, CurrentTruth]
---

# library inspect Behavior Contract

Inspect compares the union of registered and eligible paths without following destination links.

See the [Library rules](../_library.md#shared-rules).

## Conforming Flow

```text
validated request
  -> exact workspace and one Library ID
  -> readable ownership and source-root facts
  -> complete eligible source inventory
  -> exact registered/observed projection comparison
  -> typed result, findings, and semantic status
  -> human or JSON projection of that same result
```

Renderers do not rerun inventory, link observation, comparison, or status
selection. They cannot drop an unavailable relation or turn safe drift into an
exact projection.

## Resolve the subject

1. Apply shared terminal handling for `--help` and `--version`.
2. Resolve the exact current directory or exact `--workspace` directory under
   the shared Global CLI Flags contract.
3. Validate the one required [Library ID](../_library.md#library-ids). Reject
   missing, extra or malformed operands as `invalid-input`.
4. Match the ID exactly against the [Library claims](../_library.md#library-claims).
   Never choose by order, path or resemblance.
5. Check the [source root](../_library.md#source-root), then build its
   [complete inventory](../_library.md#source-inventory).

## Registered And Observed Facts

Compare the registered paths and the eligible inventory in ordinal order.
For each member of their union, match the portable paths exactly. Derive its
[destination and expected target](../_library.md#destination-mapping), then
check the destination entry without following its target. Keep the observed
relative target only when its identity is safe and unambiguous. Assign the
[comparison relation](interface.md#registered-and-observed-projection).

Apply the [Windows link rules](../_library.md#windows-links). Report an unreadable
matching link as `changed` with `library-inspect.link-changed`. Compare paths
and links without inferring equality from bytes, nearby paths, source names
or directory order. A complete empty inventory can give an exact empty comparison.

## Choose the result

Form the complete `InspectResult` in the Interface member order after subject,
record, source-root, inventory, and projection facts are established. Keep
registered and observed paths separate. Keep arrays present; a known empty
inventory is distinct from an unavailable inventory.

Select status from the highest applicable condition:

1. `cancelled` when caller interruption stops result formation.
2. `failed` for an unexpected operation or result-formation failure.
3. `invalid-input` for invalid syntax, missing or unknown ID in readable ownership, or a
   source root that is not an ordinary directory.
4. `blocked` for unsafe or ambiguous identity, containment, mapping, or
   link facts.
5. `incomplete` for malformed registrations, an unavailable workspace layout, or unavailable or incomplete
   source-root, inventory or destination facts.
6. `completed-with-warnings` when inventory and comparison are complete and safe and at least
   one relation is `added`, `retired`, `missing`, or `changed`.
7. `completed` for an exact comparison with no drift or a missing or unavailable
   lock reported as `library-inspect.ownership-observation` without a selection.

The [report](interface.md#human-output) can group related comparison rows
but must keep unmatched registered or eligible paths. Inspect never runs a
suggested next command. An incomplete inventory can't justify removing or
ignoring a registered path.

## Lower-Tier Conformance

Unit and Integration evidence should cover:

- exact subject and shared-flag resolution, terminal modes, and result
  coordinates;
- known and unknown record members, duplicate identities, paths and expected links;
- source-root containment, ordinary-directory, missing, unavailable, and
  unsafe states;
- complete eligibility admission and exclusion, including ordinary files and
  special or link entries;
- destination-derived automatic IDs kept separate from Library IDs;
- current, added, retired, missing, changed, unavailable, and blocked relations;
- deterministic ordinal ordering, human/JSON parity, and unchanged-state
  snapshots; and
- completed, completed-with-warnings, incomplete, invalid-input, blocked, failed,
  and cancelled
  formation without partial-inventory success claims.

For public EndToEnd journeys, see the [Interface](interface.md#scenarios).

## Related Current Sources

- [library inspect Interface Contract](interface.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [Shared Result Coordinates Behavior Contract](../../shared/result-coordinates/behavior.md)
- [CLI Architecture](../../../architecture.md)
