---
open-forge:
  description: Compact flow list for maintainer validation before new tests
  tags: [Memory, Document, CLI, Review]
---

# Flow Validation

Validate these user outcomes before new end-to-end tests are implemented. The table gives the selection of every flow:

- F01 to F24 adapt the supplied collection. All 24 were retained, eleven of them improved.
- F25 and F26 are recommended additions.
- F27 and F28 are additions requested by the maintainer on 2026-10-08 for the per-workspace frontmatter form.
- F29 to F31 are additions from Task 79.

The [assessment](assessment.md) lists the disposition of the supplied scenarios.

| Flow                                                                                | User outcome                                                                                                                   | Selection            |
| ----------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------ | -------------------- |
| [F01](flows/f01-install-and-confirm-the-workspace-is-ready.md)                      | Install Core and confirm the workspace is ready.                                                                               | Retained             |
| [F02](flows/f02-paste-a-native-skill-and-use-it.md)                                 | Paste a native Skill and retrieve it with support files intact.                                                                | Retained             |
| [F03](flows/f03-write-a-plain-note-and-let-indexing-help.md)                        | Complete absent metadata in a plain or partial note while keeping its body and supplied fields.                                | Retained, improved   |
| [F04](flows/f04-copy-a-template-and-keep-the-new-document-independent.md)           | Copy a Template into Memory and keep the copy independent.                                                                     | Retained             |
| [F05](flows/f05-create-and-refine-a-nested-scope.md)                                | Create and refine nested guidance without unnecessary parent setup.                                                            | Retained, improved   |
| [F06](flows/f06-work-in-the-intended-workspace.md)                                  | Run commands against the explicitly intended workspace.                                                                        | Retained             |
| [F07](flows/f07-find-the-relevant-guidance-without-loading-everything.md)           | Find relevant guidance without loading unrelated material.                                                                     | Retained             |
| [F08](flows/f08-repair-a-link-after-a-manual-rename.md)                             | Repair a proven manual rename without choosing a target and refresh affected Entries.                                          | Retained             |
| [F09](flows/f09-move-a-route-and-preserve-links-in-one-operation.md)                | Move guidance while preserving authored links.                                                                                 | Retained, improved   |
| [F10](flows/f10-remove-a-route-without-deleting-authored-meaning.md)                | Remove a route while retaining surrounding authored text; repeat safely.                                                       | Retained, improved   |
| [F11](flows/f11-install-update-and-remove-a-package-with-dependencies.md)           | Install, update and remove a package with dependencies.                                                                        | Retained             |
| [F12](flows/f12-create-a-custom-package-then-install-from-that-source.md)           | Create a custom package and install from its real source.                                                                      | Retained             |
| [F13](flows/f13-handle-an-occupied-target-without-accidental-overwrite.md)          | Handle an occupied destination while preserving user edits.                                                                    | Retained             |
| [F14](flows/f14-approve-an-external-destination-once-or-persistently.md)            | Approve exact external destinations once or persistently.                                                                      | Retained, improved   |
| [F15](flows/f15-continue-past-unrelated-corruption-without-ignoring-safety.md)      | Continue useful work despite unrelated malformed content.                                                                      | Retained, improved   |
| [F16](flows/f16-attach-a-library-and-synchronize-changing-source-membership.md)     | Attach a Library and sync source additions, changes and removals.                                                              | Retained             |
| [F17](flows/f17-recover-a-missing-link-and-protect-a-changed-destination.md)        | Restore missing links and preserve replacement files while continuing independent work.                                        | Retained, improved   |
| [F18](flows/f18-detach-after-the-source-folder-disappears.md)                       | Detach after source disappearance, including already absent links.                                                             | Retained, improved   |
| [F19](flows/f19-inspect-a-partial-operation-and-choose-a-safe-continuation.md)      | Inspect a partial operation and choose an evidence-based continuation.                                                         | Retained             |
| [F20](flows/f20-run-concurrent-work-without-misleading-lock-advice.md)              | Handle actual concurrent writers and retry after lock release.                                                                 | Retained             |
| [F21](flows/f21-read-more-detail-without-changing-what-happened.md)                 | Keep facts consistent across text/detail/JSON views and expose useful default warnings.                                        | Retained, improved   |
| [F22](flows/f22-correct-an-incomplete-command-in-one-attempt.md)                    | Create without optional metadata, then enrich the same file.                                                                   | Retained, improved   |
| [F23](flows/f23-review-and-remove-recovery-leftovers.md)                            | Clean eligible recovery leftovers while retaining ambiguous candidates.                                                        | Retained, improved   |
| [F24](flows/f24-keep-authored-content-intact-across-reading-and-maintenance.md)     | Preserve authored bytes across reading and maintenance.                                                                        | Retained             |
| [F25](flows/f25-customize-through-an-overwrite.md)                                  | Load an overwrite after its base without indexing it separately.                                                               | Recommended addition |
| [F26](flows/f26-select-only-needed-extensions.md)                                   | Install only selected optional extensions and their declared dependencies.                                                     | Recommended addition |
| [F27](flows/f27-start-a-workspace-in-root-form-and-keep-working-in-it.md)           | Start in root form and keep creating, finding, reading, editing, and installing content.                                       | Maintainer addition  |
| [F28](flows/f28-switch-an-existing-workspace-metadata-form-without-losing-edits.md) | Switch forms through Configure while retaining edits, reconcile owned content through explicit Update, and switch back safely. | Maintainer addition  |

Task 79 supersedes warning-only metadata with absent-field completion and rooted chain completion. F03, F05 and F08 are changed targets. F29 to F31 add manual reorganization, deep notes and batch continuation. The [Task 79 flows](flows/_flows.md#task-79-flows) section names the evidence behind them.

| Flow                                                             | User outcome                                                                     | Selection        |
| ---------------------------------------------------------------- | -------------------------------------------------------------------------------- | ---------------- |
| [F29](flows/f29-catch-up-after-manual-file-renames-and-moves.md) | Catch up after manual file renames and moves, including outgoing relative links. | Task 79 addition |
| [F30](flows/f30-index-deep-plain-notes.md)                       | Complete a deeply nested plain note and its entire navigation chain.             | Task 79 addition |
| [F31](flows/f31-follow-doctor-after-a-batch-of-manual-edits.md)  | Follow printed actions after a mixed batch until Doctor is clean.                | Task 79 addition |

The main proposed changes include metadata completion, unambiguous nested creation, harmless repeated removal/detach, useful partial results, and actionable warnings without extra verbosity flags. Preserve user changes and stop only the effects that lack a trustworthy target or necessary input.
