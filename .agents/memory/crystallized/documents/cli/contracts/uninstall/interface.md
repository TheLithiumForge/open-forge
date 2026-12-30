---
open-forge:
  description: Take Open Forge back out of a workspace, keep the files the user wrote and optionally strip what remains
  responsibility: Define uninstall's syntax, removal boundary, kept files, state removal, strip options, results, errors and the decisions awaiting the maintainer
  tags: [Memory, Crystallized, CLI, Command, Contract, Uninstall, Interface, Lifecycle, CurrentTruth]
---

# uninstall Interface Contract

## Purpose

`uninstall` removes the Framework and Extension files Open Forge installed and still recognizes, its managed sections in `AGENTS.md` and `CLAUDE.md`, route scaffolds and its state. Files the user wrote stay. Managed files the user edited stay too, unless the user names them. It shares the [plain-docs plan](../shared/plain-docs/interface.md) and its selection flags with [`export`](../export/interface.md), so `--strip` and `--flatten` also turn the remaining documents into plain Markdown. `uninstall` applies the plan in place. `export` writes the same plan to a new folder and leaves the workspace unchanged.

The sibling [Behavior Contract](behavior.md) defines planning and application. [Issue 19](https://github.com/TheLithiumForge/open-forge/issues/19) records the request.

## Help

The purpose sentence is: Remove Open Forge from this workspace and keep the files you wrote.

```text
open-forge uninstall [--strip <parts>]... [--flatten <folder>] [--remove-edited <path>]... [--dry-run] [--automatic]
```

Follow the [shared help template](../shared/global-flags/interface.md#--help).

## Syntax

```text
open-forge uninstall
  [--strip <metadata|frontmatter|entrypoints|links>[,...]]...
  [--flatten <folder>]
  [--remove-edited <path>]...
  [--dry-run] [--automatic]
  [global flags]
```

`uninstall` takes no operands. `--strip`, `--flatten`, `--remove-edited` and `--dry-run` are the [shared selection flags](../shared/plain-docs/interface.md#selection-flags). `--automatic` applies the plan without a confirmation prompt.

## What Uninstall Removes

Uninstall compares each owned target with the running CLI's payload, using the same comparison as `status` and `update`. That comparison leaves the `Entries` list out, so uninstall also checks the [rows under Entries](#rows-under-entries).

- **Framework and Extension files** that still match their payload are deleted. A file shared by several packages goes once.
- **Managed sections** in `AGENTS.md` and `CLAUDE.md` that still match their payload are removed, together with the blank lines that separated them from the user's text. The user's own text in those files stays. When nothing else is left, the file is deleted.
- **Route scaffolds** are entrypoints that hold nothing but what Open Forge writes for a route, such as `docs/_docs.md` from `route include`. See [Route Scaffolds](#route-scaffolds).
- **Lists in the user's own files.** Open Forge names an entrypoint it creates after its folder. A README or an older name such as `index.md` was there before, so the file stays when it serves as its folder's entrypoint. Only its `Entries` section goes, with the empty line that `index` put above it, when every row in it is a [generated one](#rows-under-entries).
- **State** is `.agents/open-forge.lock.json`, `.agents/open-forge.json` and the runtime folder `.open-forge-state/`. The runtime folder is the plan's last entry and goes when it holds only its lock and ignore files. When it holds recovery data, is or holds a link, or cannot be read, it stays and the result reports `uninstall.runtime-retained` with the real reason. Retained recovery data adds the `cleanup` next action.
- **Folders** left empty by these deletions are removed, deepest first. So is the folder of a recorded file that was already gone. A folder that still holds any file stays.

Only ownership records make a file Open Forge's, with one exception: while they exist, an unowned entrypoint with the [route scaffold](#route-scaffolds) shape counts as installed, and so does a generated list in the user's own file. Without them uninstall removes nothing, even a file whose bytes match the payload or the scaffold shape. Missing targets need no effect. Neither does a root host whose managed section is already gone, because the user removed it or an earlier run stopped after rewriting the host.

## What Stays

One item uninstall can't judge never stops the run. It stays, the result names it with its reason, and the rest goes. Uninstall keeps:

- Every file Open Forge does not own, including notes the user added to Framework folders and overwrite companions. The result doesn't list these.
- Owned files and managed sections that differ from what this version installs. The user edited them, or another version installed them. Uninstall can't tell which. Each one is `uninstall.edited-kept`.
- Owned catalogues, the loader and route scaffolds with a row the user added [under Entries](#rows-under-entries). In the user's own file such a row keeps the list.
- Owned targets with nothing to compare them with, as `uninstall.target-unavailable`: a file this version no longer ships, an Extension file whose source is missing, a target that can't be read as a text file, such as a folder in its place, and a root host whose section has no clear start and end.
- Everything reached through a symbolic link or junction.
- Everything in another Git repository below these folders, such as a submodule, as `uninstall.nested-repository-skipped`. It has its own history, so uninstall neither edits nor moves its files.
- Entrypoints named after their folder that aren't route scaffolds, with their `Entries` sections. The [entrypoints part](../shared/plain-docs/interface.md#entrypoints) removes only generated entrypoints.
- Open Forge's block in `.gitignore`, as `uninstall.ignore-rules-kept`. It keeps private notes out of Git, so the user decides when it goes.
- The lines `tool install` added to a code search tool's file, such as `codegraph.json` or `.cbmignore`, as `uninstall.tool-lines-kept`. The message names the `tool remove` command to run before uninstall. Lines without Open Forge's marker are the user's own and get no message.

`--remove-edited` names an owned file or section, or a route scaffold with an added row, that should go anyway. When it names a README or `index.md` whose list has such a row, only the list goes. The result offers no other command for this. `update`, for example, would replace the edits the user may want to keep.

## What Stops Uninstall

Uninstall stops before any write only when going on could lose something:

- The settings or the ownership lock can't be read, or `.agents` is a link. Together they are the installation record, and without it nothing says what Open Forge installed. The message names the file.
- The lock names a loader other than the one the settings select.
- A Library is attached. Libraries project links into the workspace and record them in the lock, so detaching first keeps each projected link's record. The code is `uninstall.library-attached`, with the `library detach` next action.
- Flatten would place two files at one name.

## Route Scaffolds

An entrypoint that no package owns is a route scaffold when it holds nothing but what Open Forge writes for a new route. After its Open Forge metadata and generated `Entries` section are set aside, its non-blank lines must be exactly:

1. one level-1 heading;
2. optionally, its metadata description followed by a period;
3. the `## Axioms` heading;
4. the inherited marker `- inherited - No local axioms; loaded ancestor axioms remain active.`

Its frontmatter can hold only Open Forge keys. The file needs an `Entries` section. It can be empty or contain only the empty marker. If it lists entries, every row must be a [generated one](#rows-under-entries). Otherwise uninstall keeps the scaffold, reports `uninstall.entrypoint-kept` and continues. Any other extra line, key or section also keeps the file. Other strip parts still apply.

## Rows Under Entries

A row counts as generated only when it is exactly the line `index` would write into an empty list now, or one this version ships in that file. The shipped row matters when its target is already gone. In the loader, a row for a document or folder that `route include` registered counts too. Its words, tags and conditions can still be the user's, so the result shows each such row that goes with the loader, exactly as it is there, and `data.includedLines` has them too. A preview lists the first five at the default detail and all of them from `--detail standard` on. The result of a finished uninstall always lists all, because the loader is gone by then. A row that only has the folder's own description isn't shown. Every other line is the user's, and one is enough to keep the file, or the list in the user's own file:

- a plain bullet, or a link to a web address or another folder
- a handwritten row for a document in the same folder
- a generated row whose words the user changed

A row that is only out of date looks the same as a changed one, so it keeps the file too. A page with metadata that can't be read never keeps the other rows from being recognized. Its own row counts as the user's, because `index` keeps such a row without looking at who wrote it. When `index` couldn't write the list at all, no row counts as generated.

For a page without a description, `index` copies the words of the user's line into the page. From then on that line looks like any generated row, so it goes with the list. Its words stay in the page's metadata. When the run strips that too, `uninstall.last-descriptions` names each list of the user's own files with a description that neither the page's heading nor its file name gives. `index` writes nothing into a README or through a link, so a line for one of those that says something else than the file itself still counts as the user's.

## Strip And Flatten

`--strip` and `--flatten` apply the [shared parts and flatten](../shared/plain-docs/interface.md#parts) to the documents that stay. Deleted files are not stripped. Without ownership records uninstall strips and moves nothing either. `export` strips a copy of a project Open Forge never installed. Strip and flatten run after the removals are planned, so a flatten folder can empty once its scaffold goes.

## Preview And Consent

`--dry-run` shows the plan and writes nothing. By default the text counts the untouched files Open Forge installed, the folders left empty and the user's own files that stay, and gives every other change, kept item and skipped link its own line. `--detail standard` lists every entry and `--detail full` adds the SHA-256 hashes. JSON output holds the complete plan with its hashes at every detail level. The confirmation shows the default text. Each action changes the workspace: `delete` deletes the file, `rewrite` rewrites it in place, `move` moves it and `delete-directory` removes a folder left empty. Applying requires plan confirmation or `--automatic`. When the session cannot prompt and `--automatic` is absent, the result is `uninstall.confirmation-required`. JSON and redirected output never prompt. Without an installation record uninstall is a verified no-op that reports `Nothing to remove. No Open Forge installation is recorded here.` When Open Forge files are still there, `uninstall.record-missing` says so and names the lock to restore.

## Results

The command is `uninstall` in the shared schema-3 report, with the [plain-docs result fields](../shared/plain-docs/interface.md#results). Every plan entry is an effect. A move is two effects, the created destination and the deleted source. Plan entries add these `reason` values: `framework`, `extension`, `root-host`, `scaffold` and `state`. A list that goes from the user's own file is a `rewrite` with the reason `scaffold`, or `strip` when the strip parts change the same file. The runtime folder's entry is `delete-directory` with reason `state`. `kept` lists each item that stays although uninstall would normally remove it, with one [reason](../shared/plain-docs/interface.md#kept-reasons). Below the list the text says what the user can do: name an item with `--remove-edited` before applying, or delete it by hand after, because then nothing is recorded any more.

## Errors And Boundaries

Uninstall uses the [shared plain-docs codes](../shared/plain-docs/interface.md#shared-errors) with their shared meanings. It also uses every shared code with its own prefix: `uninstall.invalid-input`, `uninstall.workspace-unavailable`, `uninstall.ownership-unavailable`, `uninstall.library-attached`, `uninstall.target-unavailable`, `uninstall.edited-kept`, `uninstall.document-unsupported`, `uninstall.frontmatter-kept`, `uninstall.entrypoint-kept`, `uninstall.links-without-target`, `uninstall.tags-kept`, `uninstall.flatten-collision`, `uninstall.ignored-kept`, `uninstall.linked-file-skipped`, `uninstall.nested-repository-skipped`, `uninstall.interrupted`. Its own codes are:

| Code                                    | Meaning                                                                                                 |
| --------------------------------------- | ------------------------------------------------------------------------------------------------------- |
| `uninstall.target-changed`              | A planned file changed before the first effect. Nothing was changed.                                    |
| `uninstall.target-changed-during-apply` | A planned file changed after effects started. The run stopped part way.                                 |
| `uninstall.workspace-lock-unavailable`  | The workspace mutation lease is unavailable.                                                            |
| `uninstall.confirmation-required`       | Applying needs confirmation or `--automatic`.                                                           |
| `uninstall.permission-declined`         | The user declined the plan.                                                                             |
| `uninstall.recovery-unavailable`        | Recovery data could not be prepared. Nothing was changed.                                               |
| `uninstall.write-failed`                | A planned effect failed. The recovery bundle stays, and the next action is the same command.            |
| `uninstall.recovery-artifact-retained`  | The changes verified, but the recovery bundle could not be removed.                                     |
| `uninstall.record-missing`              | Information. Open Forge files are still there, but no lock says what was installed. Nothing changes.    |
| `uninstall.included-lines`              | Information. The loader goes with rows that have the user's words, tags or conditions.                  |
| `uninstall.last-descriptions`           | Information. A list goes together with the only other copy of its descriptions, the pages' metadata.    |
| `uninstall.folder-kept`                 | Information. An empty folder could not be deleted, for example because a terminal is open in it.        |
| `uninstall.runtime-retained`            | `.open-forge-state/` stays. The message names why: recovery data, a link, or a read or removal failure. |
| `uninstall.ignore-rules-kept`           | Information. Open Forge's block in `.gitignore` stays.                                                  |
| `uninstall.tool-lines-kept`             | Information. Lines that `tool install` added to a code search tool's file stay.                         |

Messages follow the shared families:

- A missing confirmation is `Uninstall needs confirmation, and this session cannot ask.`
- `target-changed` is `<path> changed after the plan was made. Nothing was changed.`
- `target-changed-during-apply` is `<path> changed while changes were being written. Stopped after <n> of <m> changes.` with the same command as the next action.
- A run that stopped part way heads its plan with `Planned changes, some of them done:` and gives no totals.
- An interruption after the first effect ends with `Stopped after <n> of <m> changes.`

## Examples

```sh
open-forge uninstall --dry-run
open-forge uninstall --automatic
open-forge uninstall --strip metadata,entrypoints --automatic
open-forge uninstall --strip metadata,entrypoints,links --flatten docs --automatic
open-forge uninstall --remove-edited .agents/loader.md --dry-run --format json
```

## Accepted Decisions

The maintainer accepted these answers to the issue's questions:

- **State removal is a plan step.** `.open-forge-state/` is the plan's last entry, shown by `--dry-run` and reported in the effects. When it must stay, that is a `kept` entry with its reason.
- **Files changed during apply** stop the run as `target-changed-during-apply`. A change found before effects start stays `target-changed`.
- **A second run is idempotent.** Once the ownership records are gone, uninstall changes nothing. Matching bytes never establish ownership, except for route scaffolds below.
- **Route scaffolds count as installed files.** While ownership records exist, uninstall removes an unowned entrypoint that matches the scaffold shape above, whoever wrote it.
- **Edited managed files stay by default.** Uninstall never asks about them one by one. `--remove-edited <path>` names each one to remove.
- **Managed sections go, user text stays.** Uninstall removes only Open Forge's own sections in `AGENTS.md` and `CLAUDE.md`, keeps the user's text and deletes a host only when nothing else is left.
- **Uninstall and export are one plan with two outputs,** with the same selection flags. The standalone `strip` command is gone.

## Decisions To Confirm

These defaults are recorded for the maintainer to confirm:

- **An unclear item stays and the run goes on.** The installation record, an attached Library and a flatten collision are the only reasons to stop. This follows the maintainer's rule that nothing blocks without a real reason.
- **A stopped run points at the same command** instead of `doctor`, because running it again finishes the rest.
- **The default text counts untouched files.** Uninstall and export say `13 unchanged files Open Forge installed and 5 folders left empty` instead of naming each one, as an exception to the [shared payload rule](../../shared-operation-contract.md#shared-presentation-rules). These files are Open Forge's own and unchanged, `--detail standard` lists each one, and the user's own files and everything kept are always named or counted. The alternative is to list every path by default.
- **Libraries block.** A later pass may detach them as part of uninstall.
- **Git-ignore sections and the lines for a code search tool stay** in this pass, and the result names them.
