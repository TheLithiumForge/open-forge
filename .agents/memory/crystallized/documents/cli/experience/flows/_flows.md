---
open-forge:
  description: Connected CLI user flows selected for validation before automated tests
  tags: [Memory, Document, CLI, UserFlow]
---

# User Flows

These flows define useful user outcomes selected under the maintainer's request. The [review boundary](../_experience.md) distinguishes intended behavior, existing contracts and actual run evidence, and says what must be validated before new tests.

## Running A Flow

Run the steps on the actual resulting state. Carry that state between steps and fork only at an explicit alternative. A linked scenario supplies a verification boundary, not permission to reset the workspace between steps.

Observe the resulting files and links independently of printed output. Record actions, stdout, stderr, exit, preserved bytes, and separate outcome, state and communication verdicts in a run record. F25, F26 and the [Task 79 flows](#task-79-flows) say themselves what to record. Inclusion of a flow records a reviewed user outcome, not a passing implementation.

The Review adjustments of F09, F10, F15, F17, F18, F21 and F22 are desired behavior, pending flow validation before test implementation. Record a current CLI disagreement as evidence instead of copying it into the expectation.

## Task 79 Flows

F03, F05, F08 and F29 to F31 describe journeys that the current CLI implements. The [Task record](../../../../../archived/cli-development/tasks/task79-forgiving-maintenance.md) retains the design decisions, including metadata form and folder renames, and historical outputs and reproduction evidence. The [maintenance design](../../technical-designs/forgiving-maintenance.md) and command contracts define completion, rename proof, protected sources and the next action.

[Running a flow](#running-a-flow) applies here too, except for what to record. Record stdout, stderr, exit, changed paths, body and existing-field bytes, then run the printed next action. A snapshot alone does not prove preservation or a clean Doctor.

Every one of these flows has the same final result. Files are discoverable and links resolve after all named choices or edits. Authored bodies and existing metadata survive. No guessed target is adopted.

## Entries

- [Install and confirm the workspace is ready](f01-install-and-confirm-the-workspace-is-ready.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Paste a native Skill and use it](f02-paste-a-native-skill-and-use-it.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Write a plain note and let indexing help](f03-write-a-plain-note-and-let-indexing-help.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Copy a Template and keep the new document independent](f04-copy-a-template-and-keep-the-new-document-independent.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Create and refine a nested scope](f05-create-and-refine-a-nested-scope.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Work in the intended workspace](f06-work-in-the-intended-workspace.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Find the relevant guidance without loading everything](f07-find-the-relevant-guidance-without-loading-everything.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Repair a link after a manual rename](f08-repair-a-link-after-a-manual-rename.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Move a route and preserve links in one operation](f09-move-a-route-and-preserve-links-in-one-operation.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Remove a route without deleting authored meaning](f10-remove-a-route-without-deleting-authored-meaning.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Install, update and remove a package with dependencies](f11-install-update-and-remove-a-package-with-dependencies.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Create a custom package, then install from that source](f12-create-a-custom-package-then-install-from-that-source.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Handle an occupied target without accidental overwrite](f13-handle-an-occupied-target-without-accidental-overwrite.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Approve an external destination once or persistently](f14-approve-an-external-destination-once-or-persistently.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Continue past unrelated corruption without ignoring safety](f15-continue-past-unrelated-corruption-without-ignoring-safety.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Attach a Library and synchronize changing source membership](f16-attach-a-library-and-synchronize-changing-source-membership.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Recover a missing link and protect a changed destination](f17-recover-a-missing-link-and-protect-a-changed-destination.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Detach after the source folder disappears](f18-detach-after-the-source-folder-disappears.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Inspect a partial operation and choose a safe continuation](f19-inspect-a-partial-operation-and-choose-a-safe-continuation.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Run concurrent work without misleading lock advice](f20-run-concurrent-work-without-misleading-lock-advice.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Read more detail without changing what happened](f21-read-more-detail-without-changing-what-happened.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Correct an incomplete command in one attempt](f22-correct-an-incomplete-command-in-one-attempt.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Review and remove recovery leftovers](f23-review-and-remove-recovery-leftovers.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Keep authored content intact across reading and maintenance](f24-keep-authored-content-intact-across-reading-and-maintenance.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Customize selected guidance through its adjacent overwrite without editing the base](f25-customize-through-an-overwrite.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Install optional collaboration and planning content without unrelated packages](f26-select-only-needed-extensions.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Start a workspace in root form and keep working in it](f27-start-a-workspace-in-root-form-and-keep-working-in-it.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Switch an existing workspace's metadata form without losing edits during conversion](f28-switch-an-existing-workspace-metadata-form-without-losing-edits.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Catch up after manual file renames and moves](f29-catch-up-after-manual-file-renames-and-moves.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Index deep plain notes](f30-index-deep-plain-notes.md) - #Memory #Document #CLI #UserFlow #Evergreen
- [Follow Doctor after a batch of manual edits](f31-follow-doctor-after-a-batch-of-manual-edits.md) - #Memory #Document #CLI #UserFlow #Evergreen
