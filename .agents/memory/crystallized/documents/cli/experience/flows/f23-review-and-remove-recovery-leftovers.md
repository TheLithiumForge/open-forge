---
open-forge:
  description: "Review and remove recovery leftovers"
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F23: Review and remove recovery leftovers

**Who:** A maintainer cleaning up after completed work.

**Rules:** [Running a flow](_flows.md#running-a-flow).

## Review adjustment

Retain an unrecognized or damaged recovery candidate with a warning while independently identified eligible leftovers can be removed. Never delete an ambiguous candidate merely to complete cleanup.

Task 86 implements separate store coverage and cleanup authority. Check both stores against the [Cleanup expectations](../scenarios/commands/c07-cleanup.md#task-86-runtime-expectations).

## Starting point

RECOVERY with independently identified eligible complete bundles and a draft, no active need to recover from them.

## Flow

| Step | Action                       | Scenario                                              | State passed forward                                                                 |
| ---: | ---------------------------- | ----------------------------------------------------- | ------------------------------------------------------------------------------------ |
|    1 | open-forge cleanup --dry-run | [C07-03](../scenarios/commands/c07-cleanup.md#c07-03) | The exact proposed recovery removals are visible without deleting evidence.          |
|    2 | open-forge cleanup           | [C07-02](../scenarios/commands/c07-cleanup.md#c07-02) | Only eligible selected leftovers are removed; workspace source content stays intact. |
|    3 | open-forge cleanup           | [C07-01](../scenarios/commands/c07-cleanup.md#c07-01) | A complete empty catalogue produces the command’s no-op response.                    |

## Alternatives and recovery

### Damaged candidate

Retain and name a readable ordinary malformed final with a warning while removing independently eligible candidates. An unsupported, unavailable or unsafe candidate prevents deletion in its store.

Scenarios: [C07-04](../scenarios/commands/c07-cleanup.md#c07-04).

### Store unreadable

Unknown inventory is not an empty catalogue. Report its store and cause. Eligible deletion in the other store can still complete.

Scenarios: [C07-06](../scenarios/commands/c07-cleanup.md#c07-06).

### Deletion partly fails

Report what is already gone and what remains; a retry starts from actual state.

Scenarios: [C07-07](../scenarios/commands/c07-cleanup.md#c07-07).

## Final result

The user knows which recovery material was removed and that source content was not part of cleanup.
