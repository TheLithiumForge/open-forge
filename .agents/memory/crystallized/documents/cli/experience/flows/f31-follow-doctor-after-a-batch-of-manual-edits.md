---
open-forge:
  description: Follow Doctor after a batch of manual edits
  tags: [Memory, Document, CLI, UserFlow, Evergreen]
---

# F31: Follow Doctor after a batch of manual edits

**Who:** A returning user catching up after several file-manager edits.

**Rules and final result:** [Task 79 flows](_flows.md#task-79-flows).

## Starting point

A clean ROUTES workspace has tracked notes and authored links. It includes a folder with compatibility index.md so renaming that folder preserves its entrypoint identity.

## Flow

| Step | Action                                                                                                                                                | Scenario                                                    | State passed forward                                                                      |
| ---: | ----------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- | ----------------------------------------------------------------------------------------- |
|    1 | Rename one file, move one across folders, add deep plain and partial notes, delete a referenced note, and rename the compatibility-entrypoint folder. | [X47](../scenarios/experience.md#x47)                       | All changes exist together. Keep independent before-byte oracles for retained files.      |
|    2 | Run `open-forge doctor` and preview its safe Repair command.                                                                                          | [C02-18](../scenarios/commands/c02-doctor.md#task-79-cases) | Proven identity fixes are selected without guessing the deleted note.                     |
|    3 | Apply Repair and follow its next Index action for unrelated new notes.                                                                                | [C06-21](../scenarios/commands/c06-repair.md#task-79-cases) | Links and affected Entries are current. Unrelated chains and metadata are then completed. |
|    4 | Follow the printed exact edit for the deleted note: remove or intentionally replace the authored link.                                                | [X45](../scenarios/experience.md#x45)                       | The user supplies the deletion meaning. The CLI never recreates the note.                 |
|    5 | Run the printed final Doctor command, then repeat Index and automatic Repair.                                                                         | [X47](../scenarios/experience.md#x47)                       | Doctor has complete coverage with no warnings or errors. Repetition changes no bytes.     |

## Alternatives and recovery

### A whole canonical-entrypoint folder is renamed

When Git proves the old canonical entrypoint moved with the folder, rename it to the new canonical name and keep its description, Axioms and body. Without proof, Index creates a new entrypoint and Doctor explains how to preserve the old rules before deleting the old file. See [X46](../scenarios/experience.md#x46).

### Add malformed frontmatter or ambiguous successors

Follow safe effects first, then the precise authoring edit or guided choice, then Doctor. Do not reset the workspace between commands. See [X44](../scenarios/experience.md#x44) and [X39](../scenarios/experience.md#x39).

### No Git or already-indexed batch

Preserve exact manual relink intent for identities that can no longer be proven. Verify the remaining printed continuation still reaches clean Doctor. See [X41](../scenarios/experience.md#x41) and [X42](../scenarios/experience.md#x42).
