---
title: Your own docs
description: Connect the docs your team already has, so your agent finds the right page by its description and reads it in place.
---

# Your own docs

Your agent can use the docs your team already has, right where they are.

E.g. your team keeps its testing rules in `docs/testing.md`. Connect `docs` once, and a testing task finds that page by its description and reads it in place. Nothing moves, and your team keeps writing in the same folder, by hand or with AI help.

## Include a folder

The first install asks for a docs folder, so you can connect it right there. To connect a folder later:

1. Include it. This adds one line to the loader and leaves your documents alone:

   ```text
   $ open-forge route include docs
   Included 'docs'.
     .agents/loader.md  replaced
     .agents/open-forge.json  replaced
     Catalogue: docs/README.md
     Before: (no row)
     After: - [Team handbook](../docs/README.md)
     The catalogue doesn't list all of the folder's documents yet. open-forge index lists them.
   Next: open-forge index
   ```

2. List its pages:

   ```text
   $ open-forge index
   Created 1 entrypoint and completed metadata in 3 files.
     docs/api/rest.md  metadata completed, your content was kept
     docs/setup.md  metadata completed, your content was kept
     docs/testing.md  metadata completed, your content was kept
     docs/api/_api.md  entrypoint created
     docs/README.md  Added ## Entries
   Next: open-forge doctor
   ```

3. Check the result with `git diff`, then commit it.

Both commands take `--dry-run`, which shows the changes and writes nothing.

The README of the folder now ends with the list that agents read:

```md title="docs/README.md"
# Team handbook

Welcome. Read this first.

## Entries

- [Notes in ./docs/api](api/_api.md) - #Workspace
- [Setup](setup.md) - #Workspace
- [Testing](testing.md) - #Workspace
```

An agent picks a page by its description, and Index can only take that from the title. So say when to open the page. Change the block that Index added at the top, then run `open-forge index` again:

```md title="docs/testing.md"
---
description: Read before you write or change a test
tags: [Testing]
---
```

The list then has the line `- [Read before you write or change a test](testing.md) - #Testing`.

If you change your mind, `open-forge route exclude docs` disconnects the folder. It deletes no content, so the list and the blocks stay in your pages. If you want those gone too, revert the commit from step 3.

## Changes to your files

If the folder itself has no list, Include creates one, such as `docs/_docs.md`. After that, Index keeps your text and changes only what the lists need:

| In your folder                                                                   | What Index does                                                                  |
| -------------------------------------------------------------------------------- | -------------------------------------------------------------------------------- |
| A README or an `index.md`                                                        | Uses it as the folder's list and adds only `## Entries` at the end               |
| A subfolder without a list                                                       | Creates one named after the folder, such as `docs/api/_api.md`                   |
| A page without a description                                                     | Adds a short block at the top, with a description from the title and a tag       |
| A line you wrote for a page, such as `[Test the release](release.md) - #LoadNow` | Keeps it. A page without a description takes your words and tags from it         |
| Your other lines under `## Entries`, such as notes or a link to a PDF            | Keeps them below the pages                                                       |
| A README that is alone in its folder                                             | Leaves it alone until there's a page to list                                     |
| A page it can't read, such as one with broken frontmatter                        | Leaves it alone, names it and lists the rest                                     |
| `node_modules` and whatever your `.gitignore` files name                         | Leaves them out                                                                  |
| Another Git repository in the folder, such as a submodule                        | Leaves it alone and names it                                                     |
| A page that is a link, such as `docs/tool.md`                                    | Lists it by its file name and never writes through the link                      |
| `tags: [Docs, getting started]` from your documentation site                     | Lists the page with `#Docs` and names the other tag, because a tag has no spaces |

Three things are up to you later:

- If a page has its own description and tags, those win over the line you wrote for it. When that takes `#LoadNow` or a condition away, Index says what to add to the page.
- When you delete a page, delete its line in the list too. Doctor names the page and the list.
- When the folder gets another list, e.g. you add `docs/_docs.md` beside the README, run `open-forge route include docs` again. The loader's line moves to it with its label, tags and conditions.

If a site generator builds your docs, it might show `description` and `tags` to your readers. Choose the [scoped form](installation.md#choose-the-frontmatter-form) first, and Index writes its keys into a separate `open-forge` block. A page that already has its own `description` gets a `tags` line beside it in either form.

## Include a file

If you want only one document, include that file. It stays read-only input, and the CLI reports it if it goes missing:

```sh
open-forge route include CONTRIBUTING.md --description "Contribution rules to follow" --tag LoadNow
```

That writes one line under the loader's `Entries`, which you can also write by hand:

```md
- [Contribution rules to follow](../CONTRIBUTING.md) - #LoadNow
```

These rules hold for an included file:

- It can be any text file in the workspace. The line has the description, tags and conditions, so the file needs no frontmatter. Another tool's frontmatter, such as a Cursor rule's `globs`, never decides when it loads.
- A Markdown file with its own `## Entries`, such as `docs/_docs.md`, is followed as a catalogue.
- Including a file never makes it writable. Lines you wrote yourself keep their conditions and their order.
- `route include` records the file under `roots` in `.agents/open-forge.json`, so `open-forge status` and `open-forge doctor` can report a file that is gone or lost its line. The loader's line still decides whether and how the file loads.
- `open-forge route exclude CONTRIBUTING.md` removes the line and leaves the file alone. Deleting the line by hand has the same effect on what agents read.
- Commands name the file by its path, such as `open-forge context ./CONTRIBUTING.md`.

## Mark accepted sources

An agent can read a document without relying on it. The loader asks agents to treat content as accepted only when you agree, or when a source you named for that question says so. Linking, tagging or reading a document doesn't count, and it doesn't give an agent permission to edit it. These are instructions the agent follows, so review its work as usual.

If you keep rules and facts in `docs/` instead of in `.agents`, say in `AGENTS.md`, outside the marked section, which documents are accepted sources.

You can also point agents at docs you don't want listed in the loader, such as a wiki, ADRs or API specs. A [Map](../concepts/core-categories.md#maps) says where each source lives and when to read it, and the sources stay the place to change those facts.

## Two kinds of content

A workspace keeps two kinds of content apart:

- Main root - the context folder, `.agents` by default. It holds the loader, the Framework's rules and the agents' Memory.
- Outside routes - the folders you include, such as `docs`. They hold your team's documents.

```text
AGENTS.md
.agents/           <- main root: loader, rules, Memory
docs/              <- outside route: your own documents
  README.md        <- its catalogue, the list of what's inside
  testing.md
```

Including a folder records it under `outsideRoutes` in the settings, while `roots` holds only files. The record lets the CLI find and maintain the files. It gives no package permission to write there, and it's separate from the [context folder you chose](installation.md#choose-the-context-folder).

The loader's line still decides whether and when the folder loads. If you delete that line, the folder stays recorded but unlisted, and maintaining it never adds the line back.

## Work inside the folder

Once a folder is included, the CLI works there the same way as in the main root. Name each file with its path and filename:

```sh
open-forge route create ./docs/testing.md --description "Team testing rules" --tag Testing --dry-run
open-forge index ./docs/README.md --dry-run
```

Route create, init, update, move and remove, Index and Repair all work inside an included folder, with these rules:

- Index writes each line from the description, tags and `applyTo` in the page, so change them there. For a README without them, change the line itself.
- A folder has one catalogue. Next to `docs/_docs.md`, an `index.md`, `references.md` or `README.md` is a normal page. [Routing](../concepts/routing.md#entrypoints) has the full order.
- Move stays inside one included folder. The folder itself and its catalogue can't be moved or removed.
- If a Move or Remove would need to change a file outside the folder, it stops before it writes anything.
- A catalogue with an older name, such as `./docs/index.md`, can stay. Its references keep the filename and get no short ID.
- Folder names such as `memory` or `skills` have no special meaning here. A `SKILL.md` in the folder is normal Markdown.
- The folder can hold scoped context, as [Scopes](../concepts/scopes.md) describes.

`open-forge status` shows whether each included folder is there and whether the loader lists it. `open-forge doctor` checks its structure and suggests only maintenance it can check.

Install, configure, frontmatter conversion and Update keep your included folders and the lines you wrote for them. They don't list a folder again or restore its catalogue. An older CLI that doesn't know included folders doesn't maintain them.

[Maintain a folder where it lives](../cli/flows.md#maintain-a-folder-where-it-lives) goes through these commands step by step, and [Outside routes](/guides/cli#outside-routes) in the CLI reference has the exact paths and safety limits.

**Next:** [Share with your team](share-with-your-team.md) shows how several repos can use one folder through a Library, and how teams share packages through Extensions.
