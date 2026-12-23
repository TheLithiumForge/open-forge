---
open-forge:
  description: Write a plain note and let indexing help
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F03: Write a plain note and let indexing help

**Who:** A maintainer who writes ordinary Markdown directly.

**Rules and final result:** [Task 79 flows](_flows.md#task-79-flows).

## Starting point

ROUTES has guidance and no my-note.md. Keep the plain note body as the preservation oracle.

## Flow

| Step | Action                                                                            | Scenario                                                    | State passed forward                                                     |
| ---: | --------------------------------------------------------------------------------- | ----------------------------------------------------------- | ------------------------------------------------------------------------ |
|    1 | Write `.agents/guidance/my-note.md` with a heading and body, without frontmatter. | [X02](../scenarios/experience.md#x02)                       | The original body is known.                                              |
|    2 | Run `open-forge index --dry-run`.                                                 | [X04](../scenarios/experience.md#x04)                       | Missing fields and navigation are previewed with zero writes.            |
|    3 | Run `open-forge index`.                                                           | [X02](../scenarios/experience.md#x02)                       | Description and category tags are inserted, and guidance lists the note. |
|    4 | Run `open-forge context guidance/my-note`, then the printed `open-forge doctor`.  | [C02-13](../scenarios/commands/c02-doctor.md#task-79-cases) | The body is readable and metadata warnings are gone.                     |
|    5 | Run `open-forge index` again.                                                     | [C05-13](../scenarios/commands/c05-index.md#task-79-cases)  | A verified no-op preserves all bytes.                                    |

## Alternatives and recovery

### Partial metadata or another form

Fill only missing fields. New headers use the workspace's form. Retain supplied values, comments, unknown keys and body bytes. A partial header in the other form is completed in its existing form. See [X03](../scenarios/experience.md#x03) and [X32](../scenarios/experience.md#x32).

### Heading absent

Use sentence-case filename description. See [X33](../scenarios/experience.md#x33).

### Malformed or unreadable source

Malformed ordinary metadata stays untouched with one skip finding. Independent valid notes are completed. Follow the precise edit-and-index instruction. Required read denial remains a distinct limit. See [X05](../scenarios/experience.md#x05).
