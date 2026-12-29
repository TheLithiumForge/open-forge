---
title: Your own docs
description: Keep the documents your team writes in your own folders, let agents read them through the loader, and choose which ones are accepted sources.
---

# Your own docs

Open Forge reads the documents your team writes where they already live, so you don't have to move them into the context folder.

Agent context lives in the main root, `.agents` by default. Your documents can stay in folders such as `docs`, written by hand or with AI help. E.g. your team keeps its testing rules in `docs/testing.md`. You register `docs` as a route, the loader lists its catalogue, and a testing task reads the rules in place.

The loader asks agents to treat content as accepted only when you agree, or when a source you named for that question says so. Linking, tagging or reading a document doesn't count, and it doesn't give an agent permission to edit it. These are instructions the agent follows, so review its work as usual. [Mark accepted sources](#mark-accepted-sources) shows how to name them.

## Two kinds of content

A workspace keeps two kinds of content apart:

- The main root - the context folder. It holds the loader, the Framework's rules and the agents' Memory.
- Outside routes - folders you register, such as `docs`. They hold your team's own documents.

```text
AGENTS.md
.agents/           <- main root: loader, rules, Memory
docs/              <- outside route: your own documents
  _docs.md         <- its catalogue
  testing.md
```

You get documents into agent context in one of two ways:

| You want                                                     | Use            | What the CLI does afterwards                       |
| ------------------------------------------------------------ | -------------- | -------------------------------------------------- |
| One document to stay read-only input                         | File Include   | Lists it in the loader and reports it if it breaks |
| Open Forge to maintain a safe existing folder where it lives | Folder Include | Maintains the folder's catalogue and files         |

Folder registration is separate from the [main-root choice](installation.md#choose-the-context-folder), and it doesn't move files.

## Include a file

The loader can list any text file in the workspace, including files outside the primary content locations. Run `route include` with the file:

```sh
open-forge route include CONTRIBUTING.md --description "Contribution rules to follow" --tag LoadNow
```

That writes one line under the loader's `Entries`, which you can also write by hand:

```md
- [Contribution rules to follow](../CONTRIBUTING.md) - #LoadNow
```

The included file follows these rules:

- The line carries the description, tags and conditions, so the file needs no frontmatter. Another tool's frontmatter, such as a Cursor rule's `globs`, never decides when it loads.
- A Markdown file with its own `## Entries`, such as `docs/_docs.md`, is followed as a catalogue.
- File inclusion alone never makes the target writable. Retained authored lines keep their policy and mutual order.
- `route include` records the files it adds under `roots` in `.agents/open-forge.json`, so `open-forge status` and `open-forge doctor` can report one whose line was removed or whose file went missing. The loader line still decides whether and how each file loads.
- `open-forge route exclude CONTRIBUTING.md` removes the line and leaves the file alone. Deleting the line by hand has the same effect on what agents read.
- Commands name these files by their path, such as `open-forge context ./CONTRIBUTING.md`.

## Include a folder

To maintain a whole folder, include the folder instead. At first installation, the install wizard can do this for one folder: it asks for a docs folder right after the context folder. For an existing installation, or another folder, preview the plan, then apply it:

```sh
open-forge route include docs --dry-run
open-forge route include docs
```

This registers a safe existing directory in settings v5 `outsideRoutes`. Include lists the folder's [catalogue](../concepts/routing.md#entrypoints) and keeps its bytes. If the folder has only `docs/README.md`, the loader points there. Run `open-forge index --dry-run` to preview its `## Entries`. If you start without a catalogue, Include creates `docs/_docs.md`. The separate `roots` list stays files only.

Include never edits your documents, so the catalogue doesn't list them yet. Run `open-forge index` next:

```sh
open-forge index --dry-run
open-forge index
```

Index adds a missing description and tags to each document, keeps your text and lists the documents. It leaves out `node_modules` and whatever your `.gitignore` files name below the folder. A page it can't read stays unchanged, and Index names it and lists the rest.

A page can also be a link, such as `docs/tool/README.md` pointing to `packages/tool/README.md`. Index lists it by its file name and never writes through the link.

Tags from your documentation site can stay as they are. A page with `tags: [Docs, getting started]` is listed with `#Docs`. Index names the tag it left out, because a tag has no spaces, and doesn't change the page.

Registration lets the CLI find and maintain the folder's files. It grants no package ownership or permission. The Loader row still decides whether and when the branch loads. If you delete that row, the folder stays registered but unlisted, and maintaining it never adds the row back. `open-forge route exclude docs` removes the registration and its matching rows without deleting content.

[Maintain a folder where it lives](../cli/flows.md#maintain-a-folder-where-it-lives) walks through registration, explicit Index and unlisted maintenance step by step.

### Work inside the folder

After registration, the CLI works inside the folder the same way it works in the main root. Use the actual filename in each source path. If the folder uses `README.md`, replace `./docs/_docs.md` below with `./docs/README.md`.

```sh
open-forge route create ./docs/testing.md --description "Team testing rules" --tag Testing --dry-run
open-forge index ./docs/_docs.md --dry-run
```

Route create, init, update, move and remove, Index and Repair all work within the registration. A few rules keep that work bounded:

- Index rebuilds each catalogue's line for a file or folder in the registration from that source's description, tags and `applyTo`, so keep them in its frontmatter. Your other lines under `## Entries`, such as a plain list or links that leave the folder, stay after those lines as you wrote them.
- A folder has one catalogue. Next to `docs/_docs.md`, an `index.md`, `references.md` or `README.md` is an ordinary page.
- If you add another catalogue later, Index tells you that the loader still names the old one. Run `open-forge route include docs` again to move the line. Its label, tags and conditions stay.
- When you delete a page, its line stays in the folder's catalogue until you delete it. Doctor names the page and the catalogue.
- Move stays inside one registration. The registered directory and its catalogue stay protected.
- A required rewrite of foreign content blocks the complete Move or Remove plan.
- Existing recognized compatibility anchors can stay in a registered tree. Source references keep the filename, such as `./docs/index.md`, and get no short IDs.
- Folder names such as `memory` or `skills` don't get the standard category defaults. An outside `SKILL.md` stays ordinary Markdown.
- The folder can hold scoped context, as [Scopes](../concepts/scopes.md) describes.

### Status, Doctor and updates

`status` reports each registered directory's availability and whether the loader lists it directly. `doctor` diagnoses the folder's structure and suggests only maintenance it can check.

Install, configure, frontmatter conversion and Update keep your registrations and the rows you wrote for them, and they don't relist or restore an outside catalogue. Directory registrations need settings v5 support, so an older CLI doesn't maintain outside routes.

[Outside routes](/guides/cli#outside-routes) in the CLI reference covers exact paths, unlisted folders and the safety limits.

## Mark accepted sources

If you keep rules and facts in your own `docs/` folder instead of in `.agents`, include them like any other document. Then say in `AGENTS.md`, outside the marked section, which of them are accepted sources.

You can also point agents at docs you don't want listed in the loader, such as a wiki, ADRs or API specs. A [Map](../concepts/core-categories.md#maps) says where each source lives and when to read it, and the sources keep their own authority.

## Next

[Share with your team](share-with-your-team.md) covers sharing a folder across repos through a Library, and sharing packages across teams through Extensions.
