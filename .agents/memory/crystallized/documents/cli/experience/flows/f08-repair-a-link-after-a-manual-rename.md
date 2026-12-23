---
open-forge:
  description: Repair a link after a manual rename
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F08: Repair a link after a manual rename

**Who:** A maintainer who renames a note in the file manager.

**Rules and final result:** [Task 79 flows](_flows.md#task-79-flows).

## Starting point

LINKS has a tracked billing/rounding.md with an authored incoming link and a readable last committed version.

## Flow

| Step | Action                                                                                | Scenario                                                    | State passed forward                                                               |
| ---: | ------------------------------------------------------------------------------------- | ----------------------------------------------------------- | ---------------------------------------------------------------------------------- |
|    1 | Inspect `open-forge references guidance/billing/rounding`.                            | [C10-01](../scenarios/commands/c10-references.md#c10-01)    | The incoming occurrence and expected literal are known.                            |
|    2 | Rename rounding.md to money-rounding.md by hand.                                      | [X37](../scenarios/experience.md#x37)                       | The old path is missing and the new bytes are identical.                           |
|    3 | Run `open-forge doctor`.                                                              | [C02-15](../scenarios/commands/c02-doctor.md#task-79-cases) | Doctor proves one successor and prints `open-forge repair --automatic`.            |
|    4 | Run `open-forge repair --automatic --dry-run`, then its printed apply command.        | [C06-14](../scenarios/commands/c06-repair.md#task-79-cases) | The uniquely proven link and affected Entries are updated without a target choice. |
|    5 | Run `open-forge references guidance/notes --direction out`, then `open-forge doctor`. | [X37](../scenarios/experience.md#x37)                       | The link resolves, its label survives and Doctor is clean.                         |
|    6 | Run `open-forge repair --automatic` again.                                            | [C06-01](../scenarios/commands/c06-repair.md#c06-01)        | A verified no-op has no extra effects.                                             |

## Alternatives and recovery

### Several strong candidates or title-only evidence

Keep the original literal until a user selects an exact target. See [X39](../scenarios/experience.md#x39) and [X40](../scenarios/experience.md#x40).

### No Git or Index already ran

Use unique old metadata when available. Without any old identity, use explicit relink intent. See [X41](../scenarios/experience.md#x41) and [X42](../scenarios/experience.md#x42).

### Required affected navigation is unsafe

The combined plan must stop before writing. Unrelated damage stays visible without blocking independent work. See [X16](../scenarios/experience.md#x16).
