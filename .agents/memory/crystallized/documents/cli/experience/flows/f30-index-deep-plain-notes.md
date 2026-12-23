---
open-forge:
  description: Index deep plain notes
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F30: Index deep plain notes

**Who:** A maintainer who nests new notes in folders without learning entrypoint conventions.

**Rules and final result:** [Task 79 flows](_flows.md#task-79-flows).

## Starting point

ROUTES has the Memory root and Crystallized state. No platform/payments/stripe folder or entrypoint exists.

## Flow

| Step | Action                                                                                                                       | Scenario                                                    | State passed forward                                                                                |
| ---: | ---------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
|    1 | Write `.agents/memory/crystallized/platform/payments/stripe/node.md` without frontmatter.                                    | [X34](../scenarios/experience.md#x34)                       | Three missing scope boundaries lead to a plain note.                                                |
|    2 | Run `open-forge doctor`.                                                                                                     | [C02-14](../scenarios/commands/c02-doctor.md#task-79-cases) | Doctor names missing navigation files and prints Index.                                             |
|    3 | Run `open-forge index --dry-run`.                                                                                            | [C05-14](../scenarios/commands/c05-index.md#task-79-cases)  | All three canonical creates, category metadata and direct-child Entries are visible without writes. |
|    4 | Run `open-forge index`.                                                                                                      | [X34](../scenarios/experience.md#x34)                       | The note is described, every folder has one entrypoint and the entire route is reachable.           |
|    5 | Run `open-forge context memory/crystallized/platform/payments/stripe/node`, then `open-forge doctor` and `open-forge index`. | [X34](../scenarios/experience.md#x34)                       | The body is readable, Doctor is clean and Index is a byte no-op.                                    |

## Alternatives and recovery

### Metadata form, title fallback or partial header

Run root and scoped forms, a headingless note and partial metadata as separate branches. See [X32](../scenarios/experience.md#x32) and [X33](../scenarios/experience.md#x33).

### Empty, private, removed or package folders

No scaffold is created for resources alone or excluded content. See [X35](../scenarios/experience.md#x35).

### Malformed sibling

Complete the valid note, keep the malformed file untouched, then follow its exact edit-and-index action. See [X44](../scenarios/experience.md#x44).
