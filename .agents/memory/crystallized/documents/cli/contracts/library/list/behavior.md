---
open-forge:
  description: Accepted technology-neutral behavior for bounded read-only Library list observations
  responsibility: Define List record resolution, source-root checks, no-follow link observation, result formation, and conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, List, Behavior, ReadOnly, Determinism, CurrentTruth]
---

# library list Behavior Contract

List reads the workspace record and checks only the roots and destinations it names.

See the [Library rules](../_library.md#shared-rules).

## Conforming Flow

```text
validated request
  -> exact workspace
  -> bounded lock ownership observation
  -> source-root state and registered-link no-follow observations
  -> deterministic typed result, findings, and status
  -> human or JSON projection of that same result
```

Presentation does not rerun record parsing, source-root checks, link
observation, or status selection. It cannot create a complete inventory or
change an incomplete, blocked, or completed-with-warnings result.

## Resolve the workspace

1. Apply the shared terminal handling for `--help` and `--version`.
2. Resolve the exact current directory or exact `--workspace` directory under
   the shared Global CLI Flags contract. Do not search parent directories or
   infer a workspace from a record path.
3. Reject every domain operand and every operation-specific flag. Library list
   has no domain operand.
4. Form one complete request with the shared presentation and diagnostic facts.

Invalid syntax forms `invalid-input`. An unavailable selected workspace forms the
shared blocked or unavailable workspace result required by the global contract.
No later record fact repairs an invalid request.

Read [Library claims](../_library.md#library-claims) in ordinal order.
Check [source-root availability](../_library.md#source-root) for each Library
and continue to its registered destinations even if the root is unavailable.

## Registered-Link Observation

For each recorded suffix, derive the [destination and expected target](../_library.md#destination-mapping).
Check the parent in the selected workspace and read the final entry without
following it. Keep expected and observed target text only when safe to do so.
Assign the [link state](interface.md#registered-link-observation) from that entry.

Do not resolve the target to inspect its source bytes. Do not search for a
different destination, use a nearby file, or infer a missing path from a source
root. A safely observed `missing` or `changed` link is drift, not proof of a
source addition or retirement.

For an eligible primary-content destination, derive its automatic source ID from the
destination path under the shared source-reference rules. Keep that ID separate
from the Library management ID. If the destination is not an eligible source
kind or its identity cannot be established, retain a null source ID and the
applicable finding.

## Choose the result

Form the complete `ListResult` in the Interface member order after all requested
bounded facts are established. Arrays remain present and are empty only when a
known empty result or stopped stage requires them. `inventory` is
`not-requested` for valid domain execution.

Select status from the highest applicable condition:

1. `cancelled` when caller interruption stops result formation.
2. `failed` for an unexpected operation or result-formation failure.
3. `invalid-input` for request invalidity, including a source root
   that is not an ordinary directory.
4. `blocked` for unsafe or ambiguous identity, containment or link
   facts.
5. `incomplete` for an invalid or unreadable lock, an unavailable layout or
   an incomplete registered-link check.
6. `completed-with-warnings` for a missing or unreadable source root or a
   safely observed missing or changed registered link.
7. `completed` when the bounded facts are complete and safe with no drift, or
   when the lock is absent and List reports `library-list.ownership-observation`.

`cancelled` and `failed` retain their event meaning under the shared result
coordinates. A lower-tier finding never becomes `completed-with-warnings` merely because safe
partial facts are present.

The [report](interface.md#human-output) can suggest a next command. List
never runs that command. Renderers keep findings and unavailable counts distinct
from zero. They don't follow links or enumerate files.

## Lower-Tier Conformance

Unit and Integration evidence should cover:

- exact workspace selection, operand rejection, shared flags, terminal modes,
  and status/stream coordinates;
- missing, malformed, unavailable, duplicate, and unsafe record shapes;
- exact ID grammar, ordinal Library and path ordering, and path equality;
- real ordinary source-root checks without a mandatory child;
- no-follow current, missing, changed, unavailable, and blocked link states;
- destination-derived automatic source IDs kept separate from Library IDs;
- deterministic human/JSON parity and unchanged-state snapshots; and
- completed, completed-with-warnings, incomplete, invalid-input, blocked, failed,
  and cancelled
  formation without a full source inventory.

For public EndToEnd journeys, see the [Interface](interface.md#scenarios).

## Related Current Sources

- [library list Interface Contract](interface.md)
- [Global CLI Flags Behavior Contract](../../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../../shared/source-references/behavior.md)
- [Shared Result Coordinates Behavior Contract](../../shared/result-coordinates/behavior.md)
- [CLI Architecture](../../../architecture.md)
