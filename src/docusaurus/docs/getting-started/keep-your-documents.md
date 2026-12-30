---
title: Export or uninstall
description: Take Open Forge out of a project and keep your files, or write a clean copy of your documents to another folder.
---

# Export or uninstall

You can take Open Forge out of a project at any time and keep your files.

E.g. you tried it for a month and wrote five rules and a few notes. After `open-forge uninstall`, those files are still where you put them, and what Open Forge installed is gone. `open-forge export` writes the same result to another folder and leaves the project as it is.

## Pick one

| You want                                                      | Use                                              |
| ------------------------------------------------------------- | ------------------------------------------------ |
| To end a trial, or to stop using Open Forge in this project   | [Uninstall](#uninstall)                          |
| A clean copy of the project, and keep working with Open Forge | [Export](#export)                                |
| Your documents as plain Markdown, for a wiki or another tool  | [Export](#export) with [`--strip`](#plain-files) |
| To take out one folder, file or Extension                     | [`open-forge remove`](/guides/cli#remove)        |

## Uninstall

Commit your work first, so you can compare the result and go back.

1. Preview it. This changes nothing:

   ```text
   $ open-forge uninstall --dry-run
   Would remove Open Forge with 10 changes.
     delete    5 unchanged files Open Forge installed  (--detail standard lists them)
     delete    .agents/open-forge.json  (Open Forge's settings)
     delete    .agents/open-forge.lock.json  (Open Forge's record of what it installed)
     rewrite   AGENTS.md  (only Open Forge's section goes, your text stays)
     delete    CLAUDE.md  (nothing else was in it)
     delete    .open-forge-state  (Open Forge's runtime data)
   Your own files stay: 2 under .agents  (--detail standard lists them)
   No files were changed.
   ```

2. Run it. It shows the same plan and asks before it starts:

   ```sh
   open-forge uninstall
   ```

3. Check the result with `git status` and `git diff`, then commit it.

### What stays

These stay in your project:

- Your own files, such as rules, notes and documents.
- Your text in `AGENTS.md` and `CLAUDE.md`. Only the marked Open Forge section goes.
- An installed file that you edited, or a list where you added a line of your own. The result names each one and says why it stayed.
- Open Forge's lines in `.gitignore`. They can hide private notes from Git, so delete them once you don't need them.
- Lines for a code-search tool, for example in `codegraph.json`. Run `open-forge tool remove codegraph` before you uninstall, or delete them by hand.

The loader goes, and so do its lines for the files and folders you included. If a line has your own words, tags or conditions, the plan and the result show it, so you can copy it.

If you want an edited file to go too, name it before you apply the plan. Afterwards nothing is recorded any more, and you delete it by hand:

```sh
open-forge uninstall --remove-edited .agents/directives/_directives.md --dry-run
```

### A connected docs folder

If a README or an `index.md` of yours became the folder's list, uninstall keeps the file and takes out only the `## Entries` section. If that section has a line Open Forge wouldn't write, such as a note of yours, the whole section stays, and the result says so.

A line you wrote for a page goes with the list once `open-forge index` has copied its words into that page. The words stay in the page.

When you connected your docs, `open-forge index` also added a short block with a `description` and `tags` to the pages that had none. `--strip metadata` takes it out again, with every description you wrote there. The plan warns you when a list has the only other copy, so copy that list first if you want to keep its words:

```sh
open-forge uninstall --strip metadata --dry-run
```

A page that started without such a block is then exactly as it was before. If your pages had one from the beginning, read [Plain files](#plain-files) first.

## Export

Name a new folder, outside your project if you can:

```text
$ open-forge export ../shop-copy
Wrote 6 files to /home/you/shop-copy.
  leave out 5 unchanged files Open Forge installed  (--detail standard lists them)
  leave out .agents/open-forge.json  (Open Forge's settings)
  leave out .agents/open-forge.lock.json  (Open Forge's record of what it installed)
  rewrite   AGENTS.md  (only Open Forge's section goes, your text stays)
  leave out CLAUDE.md  (nothing else was in it)
Your own files are in the copy: 2 under .agents  (--detail standard lists them)
```

The copy holds your project as it would look after uninstall. Take care, it's not a backup. Files that Git ignores, such as `.env`, aren't in it.

## Plain files

Open Forge keeps a few things in your documents that only it needs. `--strip` takes them out, and it works with both commands:

| Part          | What goes                                                                                 |
| ------------- | ----------------------------------------------------------------------------------------- |
| `metadata`    | Open Forge's keys at the top of a document, such as `description` and `applyTo`           |
| `frontmatter` | The whole block at the top, with the keys of other tools. A `SKILL.md` keeps its own keys |
| `entrypoints` | The lists that Open Forge wrote, such as `_docs.md` or the one in your README             |
| `links`       | Links between documents, which become plain text. Links to websites and code stay         |

`--flatten docs` also moves the documents from the subfolders of `docs` into `docs` itself.

Try it as an export first, because that never changes your project:

```sh
open-forge export ../plain-docs --strip metadata,entrypoints
```

A note that started with a block of `description` and `tags` is now only its text:

```md title="../plain-docs/.agents/memory/crystallized/csv-format.md"
# CSV format

Exports use UTF-8 and semicolons, because our customers open them in Excel.
```

If your documentation site uses `description` or `tags` itself, leave out `metadata`. Open Forge can't tell your keys from its own. Tags it can't have written, such as `getting started`, always stay.

If a part can't change something safely, it leaves it as it is, and the result says where.

## If it stops

Uninstall stops before it changes anything in these cases:

- A [Library](share-with-your-team.md#library) is attached. Detach it first with `open-forge library detach <id>`.
- `--flatten` would give two files the same name. The result names both.
- The settings in `.agents/open-forge.json` or the record in `.agents/open-forge.lock.json` can't be read. Fix or restore the file it names.

If it stops in the middle, for example because a file is open in another program, run the same command again.

The [command reference](/guides/cli#uninstall) covers every flag and rule.

**Next:** Want to come back? [Choose your setup](choose-your-setup.md) and install again. Your files are adopted where they are.
