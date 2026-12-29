---
open-forge:
  description: Plan uninstall from the current ownership and payload comparison, then apply it as one verified strip plan
  responsibility: Define how uninstall selects removals, combines them with strip and leaves the workspace without Open Forge state
  tags: [Memory, Crystallized, CLI, Command, Contract, Uninstall, Behavior, Lifecycle, CurrentTruth]
---

# uninstall Behavior Contract

The [Interface Contract](interface.md) defines what uninstall removes and keeps. The [plain-docs Behavior](../shared/plain-docs/behavior.md) defines planning and determinism for the combined plan, which [`export`](../export/behavior.md) shares.

## Select Removals

Read the layout, settings and ownership once. Absent ownership means nothing is owned, so uninstall plans nothing at all. It plans no removals, strip edits or moves, and it does not check the flatten folder. A second run after a complete one therefore changes nothing with the same options. The layout read can report a problem with one host, folder or link. The selection below decides about each of these on its own, so none of them stops the run. [What Stops Uninstall](interface.md#what-stops-uninstall) lists what does.

Skip and report targets reached through a symbolic link or junction, including managed files and state files. Compare the other Framework and Extension targets through the shared lifecycle target readers, rendered in the workspace's frontmatter form. A current file becomes a deletion. A current managed section becomes a rewrite of its host, or the host's deletion when nothing else remains. The [managed-host boundary](../../../framework/markdown/compatibility.md#generated-guard-migration-input) ends with the closing line, so a line right after it stays. A missing target adds nothing. A root host whose managed section is gone adds nothing too. Every other target becomes a kept entry with its reason, unless `--remove-edited` names it and it can be read. A root host without a clear section stays even when named. Matching bytes never establish ownership for a file the lock does not name, with one exception: route scaffolds.

While ownership records exist, classify unowned entrypoints below the inventory roots against the route scaffold shape, and remove those that match it. Use the shared metadata and generated entry parsers. Read the [rows](interface.md#rows-under-entries) `index` would write now through the shared navigation projection and the shipped rows from the rendered payload, and compare every row of a managed catalogue, the loader and a scaffold with them by exact text. Check any text around a scaffold's list too. If a list holds another line, keep the file and report it. Add the ownership and settings files when present, and end the plan with the runtime folder step. Once the records are gone, an entrypoint that still has the scaffold's shape stays, because matching bytes never establish ownership.

## Combine With Strip

Remove planned deletions from the plan's document set before the parts plan their edits. Plan flatten moves from the documents that stay. A folder becomes an empty-folder removal only when every file below it is deleted or moved, or when it is empty and held a recorded file that is already gone. The main root and outside routes can go only when they empty. The flatten folder always stays.

Flatten asks for the files that Git doesn't ignore before the first plan, through the same list export copies from, and the plan under the lease uses that list again. A document outside the list keeps its place.

## Apply

Applying acquires the workspace lease, revalidates the layout and forms the plan again. When the fresh plan differs from the reviewed plan in any path, action or hash, the run stops as `uninstall.target-changed` before any write. A file that changed after planning therefore stops the run.

Prepare one recovery bundle with every planned file's exact prior bytes, or its proven absence, before the first effect. Apply moves' new files first, then rewrites, then deletions, then empty folder removals. Delete content before the settings file, and the settings file before the ownership lock, so an interrupted run still records what was installed. Check each file's expected bytes right before its effect, and verify its result after. A mismatch before the first effect is `uninstall.target-changed` and nothing changes. A mismatch after effects started is `uninstall.target-changed-during-apply`. Stop at the first failure or interruption and report how many changes were made, `Stopped after <n> of <m> changes.`, like other writing commands. The recovery bundle stays, holding every planned file's prior bytes, and no automatic restoration runs. The next action is the same command, which plans what is left and also removes the folders the first run emptied.

A folder that can't be deleted, for example because a terminal is open in it or a new file landed in it, doesn't stop the run, because every planned file is gone by then. Its entry and the entries of the folders above it leave the plan, and it joins `kept` as `not-deleted` with `uninstall.folder-kept`. After every other effect verifies, delete the recovery bundle. A bundle that cannot be deleted gives `uninstall.recovery-artifact-retained` and the `cleanup` next action.

`.open-forge-state/` is the plan's last entry, `delete-directory` with reason `state`, so `--dry-run` shows it and the result's effects report its outcome. The folder holds the lease's own lock file, so this step runs after every other effect verifies, the recovery bundle is deleted and the lease is released. It removes the folder only when it holds nothing but the lock file, its ignore file and empty folders, and it verifies the folder is gone. When planning finds the folder must stay, because it holds recovery data, is or holds a link, or cannot be read, the plan lists it under `kept` with that reason and reports `uninstall.runtime-retained`. When it must stay at apply time, the entry moves from the plan to `kept` with that reason, the result needs attention and `uninstall.runtime-retained` names the real reason.

## Required Evidence

Cover recognized, edited, missing and shared targets, both root hosts with and without user text and with both line endings, a line right after the managed section, a section without a clear start and end, named edited files, a managed catalogue, the loader and a route scaffold with a plain bullet, a web link, a handwritten row and a changed row, a retired file, an Extension whose source is gone, a folder in place of a file, a linked host, a linked Skills folder, a route whose parent is a symbolic link or junction, a folder that can't be deleted, a flattened folder with a note that Git ignores, another Git repository with a `.git` folder and with a `.git` file, loader rows with the user's words, a rerun after a stopped run, absent, missing and malformed ownership, attached Libraries, combined strip and flatten plans, the runtime folder with and without earlier bundles, and a second run that writes nothing, even over an edited entrypoint with the scaffold's shape. The [expected outputs](../shared/plain-docs/interface.md#expected-bytes-from-the-eval-harness) from the eval harness are compared through `export`, which shares this plan. Cover a flatten folder whose managed files are all being removed, and one holding an edited managed file that uninstall keeps, strips and moves.
