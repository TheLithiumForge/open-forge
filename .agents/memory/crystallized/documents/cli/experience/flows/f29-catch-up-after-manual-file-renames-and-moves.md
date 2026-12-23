---
open-forge:
  description: Catch up after manual file renames and moves
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F29: Catch up after manual file renames and moves

**Who:** A returning user reorganizing notes without CLI commands.

**Rules and final result:** [Task 79 flows](_flows.md#task-79-flows).

## Starting point

ROUTES has tracked billing/rounding.md and billing/taxes.md, authored incoming links, an outgoing relative link in taxes.md, and readable Git HEAD bytes.

## Flow

| Step | Action                                                                           | Scenario                                                    | State passed forward                                                                         |
| ---: | -------------------------------------------------------------------------------- | ----------------------------------------------------------- | -------------------------------------------------------------------------------------------- |
|    1 | Rename rounding.md in place and move taxes.md into a new invoices/yearly folder. | [X38](../scenarios/experience.md#x38)                       | Two old paths are missing, two new identities are present, and relative links may be broken. |
|    2 | Run `open-forge doctor`.                                                         | [C02-15](../scenarios/commands/c02-doctor.md#task-79-cases) | One safe next action covers proven incoming and source-move corrections.                     |
|    3 | Preview `open-forge repair --automatic --dry-run`.                               | [C06-15](../scenarios/commands/c06-repair.md#task-79-cases) | The plan includes relinks, the new chain and affected Entries.                               |
|    4 | Apply the printed repair command.                                                | [C06-15](../scenarios/commands/c06-repair.md#task-79-cases) | No target choice is required. The same plan completes affected navigation.                   |
|    5 | Run `open-forge doctor` and read both notes through Context.                     | [X38](../scenarios/experience.md#x38)                       | Both notes are reachable and incoming and outgoing links resolve.                            |

## Alternatives and recovery

### Also edit a moved note

A unique score of at least 90 or unique recorded metadata identity may prove the successor. Below the threshold without another strong basis, choose explicitly. See [X43](../scenarios/experience.md#x43).

### No Git, stale record available or removed by Index

Exercise both orders on separate branches. No-Git unique metadata can prove identity before Index. Already-indexed no-Git requires exact intent when no record remains. See [X41](../scenarios/experience.md#x41) and [X42](../scenarios/experience.md#x42).

### Duplicate content or weak guesses

Follow guided Repair, never the same automatic retry. See [X39](../scenarios/experience.md#x39) and [X40](../scenarios/experience.md#x40).
