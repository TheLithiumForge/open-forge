---
title: Export or uninstall
description: Take Open Forge out of a project, or write a clean copy of your documents to another folder, and keep everything you wrote.
---

# Export or uninstall

You can take Open Forge out of a project at any time, and everything you wrote stays.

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
- An installed file that you edited, or a list where you added your own line under `Entries`. The result names each one and says why it stayed.
- Lines in `.gitignore`.

To remove an edited file too, name it before you apply the plan:

```sh
open-forge uninstall --remove-edited .agents/patterns/_patterns.md --dry-run
```

## Export

Name a new folder, outside your project if you can:

```text
$ open-forge export ../shop-copy
```

The copy holds your project as it would look after uninstall. Take care, it's not a backup. Files that Git ignores, such as `.env`, aren't in it.

## Plain files

Open Forge keeps a few things in your documents that only it needs. `--strip` takes them out, and it works with both commands:

| Part          | What goes                                                                           |
| ------------- | ----------------------------------------------------------------------------------- |
| `metadata`    | Open Forge's keys at the top of a document, such as `description` and `applyTo`     |
| `frontmatter` | The whole block at the top, with the keys of other tools                            |
| `entrypoints` | The lists that Open Forge wrote for each folder, such as `_docs.md`                 |
| `links`       | Links between documents, which become plain text. Links to websites and images stay |

`--flatten docs` also moves the documents from the subfolders of `docs` into `docs` itself.

Try it as an export first, because that never changes your project:

```sh
open-forge export ../plain-docs --strip metadata,entrypoints --flatten docs --dry-run
```

If a part can't change something safely, it leaves it as it is, and the result says where.

## If it stops

Uninstall stops before it changes anything in these cases:

- A [Library](share-with-your-team.md#library) is attached. Detach it first with `open-forge library detach`.
- `--flatten` would give two files the same name. The result names both.
- The settings in `.agents/open-forge.json` can't be read. Fix the file it names.

If it stops in the middle, for example because a file is open in another program, run the same command again.

The [command reference](/guides/cli#uninstall) covers every flag and rule.

**Next:** Want to come back? [Choose your setup](choose-your-setup.md) and install again. Your files are adopted where they are.
