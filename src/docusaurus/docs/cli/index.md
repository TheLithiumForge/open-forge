---
title: Working with the CLI
description: Choose a command for your task, then follow the full reference or a worked flow.
---

# Working with the CLI

The `open-forge` command helps you inspect your project's context and maintain
its Markdown files. Choose a task below. The [command reference](/guides/cli)
defines every operation and option, and [Everyday flows](flows.md) gives complete
procedures. For a first walkthrough, use the
[ten-minute guide](../getting-started/ten-minute-guide.md).

Commands follow the [context folder chosen at installation](../getting-started/installation.md#choose-the-context-folder). To maintain an existing folder elsewhere in the workspace, register it as an outside route with folder Include, as [Your own docs](../getting-started/your-own-docs.md) describes.

## Start with these commands

| When you want to                               | Run                                                   |
| ---------------------------------------------- | ----------------------------------------------------- |
| Read startup context                           | [`open-forge context`](/guides/cli#context)           |
| Find a rule                                    | [`open-forge find --tag Directive`](/guides/cli#find) |
| Check links and navigation                     | [`open-forge doctor`](/guides/cli#doctor)             |
| Preview navigation updates after editing files | [`open-forge index --dry-run`](/guides/cli#index)     |

The first three only read files. Review the Index preview, then run
`open-forge index` to fill missing metadata and update generated `Entries`, the
lists that help agents find files. These are maintenance tools, not required
steps before every task.

Doctor, References and Context check heading, line and symbol fragments as well as
paths. The [link check rules](/guides/cli#link-checks) say which links are valid, how
to write unusual file names and which finding code each problem gets.

After renaming or moving files by hand, run Repair before Index when Git doesn't
hold the old file's committed content. [Manual edits](/guides/cli#after-you-edit-files-by-hand)
gives the steps for new, renamed, moved and deleted files.

Use `open-forge --help` for the installed command inventory and
`open-forge <command> --help` for immediate syntax and common examples. The
[command shape](/guides/cli#the-command-shape) explains what each help page contains.

## Which command for which job

| Task                                                       | Command reference                                                                                                                                                                                                                                                                                          |
| ---------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Catch up after creating, renaming, or moving files by hand | [After you edit files by hand](/guides/cli#after-you-edit-files-by-hand)                                                                                                                                                                                                                                   |
| Inspect the workspace                                      | [status](/guides/cli#status), [route list](/guides/cli#route-list), [route inspect](/guides/cli#route-inspect)                                                                                                                                                                                             |
| Read and discover context                                  | [context](/guides/cli#context), [find](/guides/cli#find), [references](/guides/cli#references)                                                                                                                                                                                                             |
| Add and organize knowledge                                 | [route init](/guides/cli#route-init), [route create](/guides/cli#route-create), [route update](/guides/cli#route-update), [route move](/guides/cli#route-move), [route remove](/guides/cli#route-remove)                                                                                                   |
| Use documents you already have                             | [route include](/guides/cli#route-include), [route exclude](/guides/cli#route-exclude)                                                                                                                                                                                                                     |
| Learn how the framework works                              | [help concepts](/guides/cli#help)                                                                                                                                                                                                                                                                          |
| Check and repair                                           | [index](/guides/cli#index), [doctor](/guides/cli#doctor), [repair](/guides/cli#repair), [cleanup](/guides/cli#cleanup)                                                                                                                                                                                     |
| Install, update, or remove Framework content               | [install](/guides/cli#install), [update](/guides/cli#update), [uninstall](/guides/cli#uninstall), [export](/guides/cli#export), [remove](/guides/cli#remove)                                                                                                                                               |
| Manage optional Extension packages                         | [extension list](/guides/cli#extension-list), [extension inspect](/guides/cli#extension-inspect), [extension create](/guides/cli#extension-create), [extension install](/guides/cli#extension-install), [extension update](/guides/cli#extension-update), [extension remove](/guides/cli#extension-remove) |
| Share files through a Library                              | [library list](/guides/cli#library-list), [library inspect](/guides/cli#library-inspect), [library attach](/guides/cli#library-attach), [library sync](/guides/cli#library-sync), [library detach](/guides/cli#library-detach)                                                                             |
| Set up developer tools                                     | [tool list](/guides/cli#tool-list), [tool install](/guides/cli#tool-install), [tool remove](/guides/cli#tool-remove)                                                                                                                                                                                       |

A source can be named by an ID such as `guidance`, an exact `./<workspace-path>` path, or the literal `.agents/` path form. Custom-root files keep the same short IDs.
See [source references](/guides/cli#source-references) when selecting a target.
To change which built-in categories you use, see [Change the installed routes](flows.md#change-the-installed-routes).

Index and Repair preserve protected sources, including managed files. Doctor names the managing Update or required edit. If Git times out, follow the retry command before deciding that a missing file was deleted.

## Comment links

Code and docs can connect through `@open-forge <path> <text>` at the start of a comment. The `@rune` marker is also recognised. Markdown uses an HTML comment. Plain paths start at the repository root, while `./` and `../` start next to the file holding the comment.

References lists these links, Context checks them during requested link expansion and Doctor reports broken targets. Repair suggests moved targets. The [comment-link reference](/guides/cli#comment-links) gives the grammar, examples and repair rules.

## Take Open Forge back out

`uninstall` removes the files Open Forge installed and still recognizes, its sections in `AGENTS.md` and `CLAUDE.md`, route scaffolds and its state, ending with `.open-forge-state/`. Your files stay, and so do managed files you edited. Running it again once Open Forge is gone changes nothing. `export <destination>` plans the same thing but writes the result to a new or empty folder and leaves the project unchanged, so you can keep using Open Forge. Both take `--strip` with `metadata`, `frontmatter`, `entrypoints` or `links` to end with plain Markdown, and `--flatten docs` to put the documents in one folder. See [uninstall](/guides/cli#uninstall), [export](/guides/cli#export) and the [selection flags](/guides/cli#selection-flags).

The evals use three stages of the same routed documents:

| Stage                | Command                                                                          |
| -------------------- | -------------------------------------------------------------------------------- |
| Organized Open Forge | None. Keep the normal install.                                                   |
| Organized docs       | `open-forge export ../stage-4 --strip metadata,entrypoints`                      |
| Unorganized docs     | `open-forge export ../stage-3 --strip metadata,entrypoints,links --flatten docs` |

## Everyday habits

Preview each mutation with `--dry-run`, review its complete plan, then apply the
same request. Check what changed and follow the result's next step. A dry run
changes no files. Commands that need confirmation accept `--automatic` for
unattended application. Route Init, Create, Include, Exclude, Update, Move, Index
and Cleanup apply directly. See [prompts and unattended runs](/guides/cli#prompts-and-noninteractive-runs).

Use `--workspace <path>` to select another exact directory and `--detail standard`
for reasons. The [global options](/guides/cli#global-options) define shared flags.

## For agents and scripts

For an initial context batch that includes the shipped CLI Skill, run
`open-forge context skills/open-forge-cli`. Supply every known working file,
including planned files, with repeated `--for <path>`. Follow explicit read
instructions in the returned files. The Skill holds offline command-selection
and result-handling guidance. The [Context reference](/guides/cli#context)
defines file conditions, pending context, and later batches.

Use `--format json` and check the exit code in scripts. `0` means completed and
`2` means completed with warnings. The [status and exit reference](/guides/cli#status-and-exit-codes)
defines every result. Doctor returns a nonzero code for warnings or errors, so
it can check workspace health in CI.

Each directory is its own workspace, including each Git worktree. Writing commands
use its `.open-forge-state/` folder, so a sandbox needs only workspace write
access. See [worktrees, sandboxes and the runtime folder](/guides/cli#worktrees-sandboxes-and-the-runtime-folder)
for lock failures, recovery stores and the bridge to older CLIs.

When an operation asks to change paths outside the primary content locations, key mode
starts on `Allow once`, so Enter approves only this run. Without key input, an empty
line cancels. [Permission prompts](/guides/cli#permission-prompts) explains
the other choices and how to save a grant.

Next: [Everyday flows](flows.md).
