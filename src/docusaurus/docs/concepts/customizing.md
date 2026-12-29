---
title: Customizing
description: Edit shipped files, keep local changes through updates with overwrite companions, and remove defaults so they stay removed.
---

# Customizing

Every installed file is yours. Add, adapt, replace, or remove the defaults as your needs change. The only question is how your change interacts with later updates.

## Three ways to change a shipped file

| You want to...                               | Do this                                   | What `open-forge update` does                                              |
| -------------------------------------------- | ----------------------------------------- | -------------------------------------------------------------------------- |
| Change the file itself                       | Edit the file directly.                   | Replaces your edited copy with the current shipped version and reports it. |
| Add a local adjustment that survives updates | Create an adjacent `{name}.overwrite.md`. | Leaves the overwrite alone.                                                |
| Stop using the file entirely                 | Remove it with `open-forge remove`.       | Keeps it removed.                                                          |

In a CLI-managed install, a direct edit to a shipped file lasts until the next update. Put a change you want to keep in an [overwrite companion](../glossary.md#overwrite-companion) instead.

An update reports every path it replaces, restores, deletes, or retains, and keeps a [recovery bundle](../glossary.md#recovery-bundle) when existing bytes need protecting. Review `open-forge update --dry-run` before applying one, and commit your edits first so `git diff` shows what changed.

## Overwrite companions

An overwrite is a user-owned file next to its base, named `{name}.overwrite.md`:

```text
.agents/memory/
  _memory.md
  _memory.overwrite.md       <- your local adjustment
```

It loads immediately after its base file and shares the base file's route, scope, and loading behavior. It isn't listed in `Entries` or selected separately.

Read it as part of the base source. Where the two answer the same question differently, the overwrite wins, but only for that corresponding content. It doesn't override unrelated files, ancestor Directives, clear user direction, or runtime safety.

Use an overwrite when the base is still right except for a small local addition, exception, or replacement. When the base no longer fits at all, edit, replace, or remove it instead. An overwrite without its base file inherits no route or loading behavior. Restore its base, move its content to its own route, or remove it.

```md title=".agents/memory/_memory.overwrite.md"
## Axioms

- Record the date and source of every Crystallized record in its first line.
```

## Removing defaults

A removed default stays removed unless you ask to restore it. With the CLI, removal is recorded so later installs and updates respect it:

```sh
open-forge remove .agents/templates --dry-run
open-forge remove planning --kind extension --dry-run
```

Review the preview you chose, then run the command again without `--dry-run` and confirm. The CLI then records the removal as an [exclusion](../glossary.md#exclusion) in `.agents/open-forge.json`. Deleting a file by hand does not record one. The [Remove reference](/guides/cli#remove) lists the settings and how to restore what you removed.

## Choosing which links to check

`ignoreLinksFrom` and `ignoreLinksTo` in `.agents/open-forge.json` tell Doctor, Repair and other commands to skip links written inside a path, or links that point into one. When Install adds Archived Memory, it puts the archive on the first list unless you've set that key yourself, so links in archived records don't show up as problems. [Choosing which links to check](/guides/cli#choosing-which-links-to-check) has an example and the rules.

## Files the CLI keeps for itself

| File                           | Purpose                                                                                                                             | Agent context? |
| ------------------------------ | ----------------------------------------------------------------------------------------------------------------------------------- | -------------- |
| `.agents/open-forge.lock.json` | Records files and generated navigation regions managed by the Framework and each Extension.                                         | No             |
| `.agents/open-forge.json`      | Your settings, including `mainRoot`, file-only `roots`, directory `outsideRoutes`, frontmatter, removal exclusions and path grants. | No             |

Neither file gives content any authority. They exist for file maintenance only. If a merge conflict damages `open-forge.lock.json`, restore it from version control. `open-forge status` names it when that's needed.

The `frontmatter` setting decides the form of new route metadata and installed Templates. To switch it, follow [Change your setup choices](../getting-started/grow-your-framework.md#change-your-setup-choices), which also converts eligible, unedited managed Markdown. Files you edited and Extension files whose source is unavailable stay as they are and are reported.

Older CLIs ignore settings keys they don't know, so a workspace that uses a custom context folder or outside routes needs a CLI that supports them.

Install and Update can add missing metadata and navigation to compatible native Skills you wrote. [Adopt an existing workspace](/guides/cli#adopt-an-existing-workspace) explains how those files stay yours.

## Moving and renaming

To maintain existing context outside the main root, register it with [folder Include](../getting-started/your-own-docs.md#include-a-folder). Move stays inside one registration there.

You may move, rename, or restructure routes. Moving a managed route may end automatic updates for it, but it doesn't change what the content means once loaded. A familiar folder name in a new place doesn't gain root-route behavior.

After you create, rename or move your own notes by hand, Index and Repair bring the navigation back in step, as [manual edits](/guides/cli#after-you-edit-files-by-hand) describes.

## Managed versus meaningful

Management and meaning are separate:

- **Management** decides which files an installer or updater may change.
- **Meaning** comes from the route a file is in and the rules loaded above it.

An Extension's files mean exactly what their route says, whether they were installed by the CLI or copied by hand.

Next: [Extensions](../extensions/index.md), or look up a term in the [Glossary](../glossary.md).

## Runtime files

Keep `.open-forge-state/` for CLI locks and recovery. It ignores itself in Git and never counts as content. [The runtime folder](/guides/cli#worktrees-sandboxes-and-the-runtime-folder) explains what it holds and what `git clean` does to it. Use [Cleanup](/guides/cli#cleanup) to preview eligible bundle removal.
