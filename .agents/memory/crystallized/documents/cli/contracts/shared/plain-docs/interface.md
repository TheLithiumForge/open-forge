---
open-forge:
  description: Define the selection flags, strip parts, flatten rules and plan results that uninstall and export share
  responsibility: Define the shared plain-docs plan's flags, document set, parts, flatten, results, errors and the decisions awaiting the maintainer
  tags: [Memory, Crystallized, CLI, Command, Contract, Strip, Uninstall, Export, Interface, CurrentTruth]
---

# Plain-Docs Plan Interface Contract

## Purpose

[`uninstall`](../../uninstall/interface.md) and [`export`](../../export/interface.md) are one plan with two outputs. The plan takes uninstall's selection, then the strip parts, then flatten. `uninstall` applies it to the workspace. `export` writes it to a new folder and leaves the workspace unchanged. Both commands accept the same selection flags, so one workspace can produce every comparison setup the evals need.

The sibling [Behavior Contract](behavior.md) defines planning and determinism. [Issue 19](https://github.com/TheLithiumForge/open-forge/issues/19) records the request.

## Selection Flags

```text
  [--strip <metadata|frontmatter|entrypoints|links>[,...]]...
  [--flatten <folder>]
  [--remove-edited <path>]...
  [--dry-run]
```

- `--strip <parts>` selects [parts](#parts). Repeat it or list several parts separated by commas, such as `metadata,links`. Duplicates collapse, and the order never matters. An unknown part, an empty list member or a missing value is `<command>.invalid-input`.
- `--flatten <folder>` moves documents into one folder. See [`--flatten <folder>`](#--flatten-folder).
- `--remove-edited <path>` is an Authority modifier. Each occurrence names one workspace-relative file, with an optional leading `./`, that Open Forge manages: an owned Framework or Extension file, `AGENTS.md`, `CLAUDE.md` or a route scaffold with a row the user added. The plan then removes that file, or that host's managed section, even when the user edited it. This is the only way to remove an edited file. A path that names no managed file is `<command>.invalid-input`. Repeating a path changes nothing.
- `--dry-run` shows the plan and writes nothing. [Results](#results) defines what each detail level lists.

`<command>` is `uninstall` or `export`. The parts run in the fixed order `frontmatter` or `metadata`, then `entrypoints`, then `links`, then flatten. With both `frontmatter` and `metadata`, `frontmatter` wins and `metadata` adds nothing.

## Selection

The plan starts from uninstall's selection, which the [uninstall Interface](../../uninstall/interface.md#what-uninstall-removes) defines: Open Forge's own files, its managed sections in `AGENTS.md` and `CLAUDE.md`, route scaffolds and its state go, and what the user edited or uninstall can't judge stays unless `--remove-edited` names it. The parts and flatten then apply to the documents that stay. Deleted files are not stripped.

## Documents

The parts read every Markdown file below the main root, the native Skills folder and each registered outside route. These are the layout's inventory roots. A file counts when its name ends in `.md`, including overwrite companions. The plan never enters `.open-forge-state/`, Git metadata, another Git repository or a symbolic link. A folder below a root that has a `.git` folder or file is another repository. Each one is reported once as `<command>.nested-repository-skipped`. The plan also leaves out what `index` leaves out: `node_modules`, and below an outside route the paths that `.gitignore` files name. Starting below the workspace root, the plan checks each path component, including the parents of inventory roots and the flatten folder. It reports the first symbolic link or junction as `<command>.linked-file-skipped` and skips everything reached through it. Uninstall leaves the link in place. Export leaves it out of the copy. Files outside these roots, such as a root `README.md`, are not documents and keep their bytes.

Edited managed files that the selection keeps are documents like any other, because Open Forge no longer reads them. The parts edit only these documents. Source code and every other file keep their bytes. The plan reads the comment links in code only to [name the ones it leaves outdated](#--flatten-folder).

A document the request doesn't change can't stop or clutter it. Without a part that edits documents and without flatten, only entrypoints matter. When a document that matters isn't UTF-8 text, it stays as it is and the plan reports `<command>.document-unsupported`. The same holds for uninstall when another program holds the document open. `export` stops there as `export.workspace-unavailable`, because the copy would miss the file.

A document keeps its encoding, line endings and every byte outside the selected edits.

## Parts

### `metadata`

Removes Open Forge frontmatter keys and keeps every other key and the body bytes exactly.

- With an `open-forge:` key, the part removes that key's lines and a root `applyTo` key, because Open Forge reads `applyTo` in both forms.
- Without an `open-forge:` key, the part removes the root `description`, `tags`, `responsibility` and `applyTo` keys.
- A native `SKILL.md` keeps its Skill keys, such as `name` and `description`. Only `open-forge:`, `applyTo`, `tags` and `responsibility` go.
- Root `tags` stay when Open Forge can't have written them, because they are empty or one of them doesn't follow the [tag syntax](../../../technical-designs/forgiving-maintenance.md#tags-of-another-tool). `index` never changes a page with such tags, so they belong to another tool, for example the user's documentation site. One `<command>.tags-kept` line gives the number of these pages and names them.

Nothing else tells the user's own root `description` or `tags` from Open Forge's. Somebody whose documentation site uses these keys leaves `metadata` out.

Removal takes whole lines, from the key's line to the last line of its value. A comment between a removed list and the next key stays. When no keys remain, the part removes the whole frontmatter block: its delimiters, the line ending after the closing `---` and one empty line right below it. `index` puts that empty line there when it adds a block, so a page that had no frontmatter before `index` completed it gets its exact bytes back. Comments inside a frontmatter block without keys go with it. If the closing `---` is missing, the YAML is malformed, `open-forge` appears twice, a removable key shares a line with a kept one, a kept key repeats its value through a YAML alias or a page without `open-forge:` has a `description` or `tags` that Open Forge can't read, the part keeps this document's frontmatter, reports `<command>.frontmatter-kept` and continues.

### `frontmatter`

If the opening block contains a YAML mapping, the part removes all its keys, both delimiters, the line ending after the closing `---` and one empty line right below it. If the closing line is missing or the text doesn't parse as a YAML mapping, the part keeps the text, reports `<command>.frontmatter-kept` and continues. A native `SKILL.md` keeps its Skill keys and loses only Open Forge's, exactly as with `metadata`, because the Skill format needs its frontmatter.

### `entrypoints`

Deletes entrypoints that match the generated format. An unowned file needs the [route scaffold](../../uninstall/interface.md#route-scaffolds) format or the `_<folder>.md` name with only Open Forge metadata, a title and an `Entries` list of [generated rows](../../uninstall/interface.md#rows-under-entries). Older names such as `index.md` need the full scaffold format when the file isn't managed. The file name alone doesn't identify a generated entrypoint. For example, a handwritten `index.md` stays on its own or beside `_guide.md`. When it or a README serves as its folder's entrypoint, only the [generated list](../../uninstall/interface.md#what-uninstall-removes) in it goes. Managed entrypoints already go as part of uninstall's selection, and an edited one stays unless `--remove-edited` names it. If Open Forge can't confirm the format, it keeps the file, reports `<command>.entrypoint-kept` and continues. Other parts still apply to the documents that stay. The loader `.agents/loader.md` is not an entrypoint. It goes as part of uninstall's selection. A folder left empty is removed, deepest first.

### `links`

Removes every link between documents. Turns each Markdown link to a document into its text. A link counts as a link to a document when its destination is local and one of these holds:

- it is only a fragment, such as `#play`, which points into the same document;
- its path resolves inside the workspace to a file whose name ends in `.md`, whether or not that file exists;
- its path resolves to an existing folder, which [folder links](../../../shared-operation-contract.md#authored-local-destinations) read as that folder's entrypoint.

The link's text is the exact source between its brackets, so emphasis and code inside it stay. A document link whose text cannot be read stays and is reported as `<command>.document-unsupported`. In a document whose opening `---` line has no closing one, every link stays, with the same code. Inline, full, collapsed and shortcut reference links all count, and so do links in generated `Entries` lists. When every use of a reference definition is stripped, the whole lines of its definition go too. An image that stays is a use. A title on a following line goes with it only when the Markdown parser reads that line as the title, so a quoted line that is ordinary text stays. Unused definitions stay.

These stay unchanged:

- external links, meaning any destination with a URI scheme;
- links to other local files, such as images, source files or data files;
- images, autolinks, code spans, fenced and indented code blocks and HTML blocks;
- local destinations that cannot be decoded, which keep their bytes.

### Comment Links

`links` also removes [comment links](../source-references/interface.md#comment-links), with any of their markers, in the documents the plan reads. The marker and the path go. The explanation stays in the comment, because it can be written nowhere else, so `<!-- @open-forge ./rules.md explains this -->` becomes `<!-- explains this -->`. A comment that holds no words goes completely. When it is alone on its lines, those lines go too.

A comment stays as it is when it has no closing `-->` or when its explanation would become a comment link of its own. The plan reports `<command>.document-unsupported` once for it. Comment links in source code stay, because code files are outside the document set.

Without `links`, comment links stay. When `--flatten` moves a document, they are rebased like other kept links.

## `--flatten <folder>`

`--flatten <folder>` moves every document below `<folder>`'s subfolders into `<folder>` itself and keeps each file name. `<folder>` is a workspace-relative path, with an optional leading `./`, to an existing folder at or below one of the inventory roots. `--flatten docs` moves `docs/rules/rules.md` to `docs/rules.md`.

- Flatten is for categories, subcategories and custom routes. Nothing stays managed after uninstall's selection, so an edited managed file it keeps is stripped and moved like any other document.
- Native `SKILL.md` files stay where they are. So do entrypoints, unless `entrypoints` deletes them. Route scaffolds go with the selection first, so their folders can empty.
- Files that are not documents, such as images, stay where they are.
- A document that Git ignores stays in its folder, because Git could show it in another one. `<command>.ignored-kept` names these. If the project's files can't be listed, uninstall stops before any write.
- A folder left empty after the moves is removed, deepest first. `<folder>` itself always stays.
- Kept links in every document are rewritten when their source or target moved, so they still resolve. A link to a folder that flatten emptied then leads to `<folder>`, where its documents are now. The new destination is the plain relative path from the document's new folder, with the original fragment. A comment link keeps its form. A root-relative target stays root-relative, and a `./` or `../` target gets a new relative path.
- Links in files outside the document set, such as a root `README.md`, are not rewritten.

With or without flatten, a link in one of the user's documents can lead to a file or folder the plan removes. It keeps its text, and one `<command>.links-without-target` line gives the number of such links and the documents that hold them. A comment link in code can lead to a document the plan moves or removes. The code stays as it is, and one `<command>.comments-outdated` line gives the number of these comments and the files that hold them.

Two documents that would land on the same name, or a document that would land on a file already in the folder, is a collision. That includes a file the plan would remove, such as the installed loader, because one plan never creates and deletes the same path. Names match without regard to case, so the result works on every platform. The plan reports each collision as its own `<command>.flatten-collision` finding that names the destination and its sources, then stops before any write. It never overwrites a file.

## Results

Both commands use the shared schema-3 report with the command's own name. The JSON `data` holds the complete plan at every detail level:

| Field           | Meaning                                                                                                                             |
| --------------- | ----------------------------------------------------------------------------------------------------------------------------------- |
| `mode`          | `dry-run` or `apply`                                                                                                                |
| `strip`         | The selected parts in fixed order                                                                                                   |
| `flatten`       | The canonical flatten folder, or `null`                                                                                             |
| `destination`   | `export` only: the destination folder's full path                                                                                   |
| `plan`          | Ordered entries with `action`, `path`, optional `to`, `reason`, `parts`, `before` and `after` hashes and `outcome`                  |
| `kept`          | Paths left in place with their reason                                                                                               |
| `ownFiles`      | How many of the user's own files stay in the folders Open Forge works in                                                            |
| `includedLines` | The loader's lines with the user's words, tags or conditions, each with its `path` and the exact `line`. Absent when there are none |
| `collisions`    | Flatten destinations with their source paths                                                                                        |
| `verified`      | Whether every applied effect verified                                                                                               |

`action` is `delete`, `rewrite`, `move` or `delete-directory`. Each command's Interface says what the actions mean for its output. `reason` says why an entry exists. The shared values are `strip` for a document the parts rewrite or, with `entrypoints`, delete, `flatten` for a moved document and `empty-folder` for a folder the plan leaves empty. [`uninstall`](../../uninstall/interface.md#results) adds the selection's values.

`outcome` is the run's, the same for every entry: `planned` in a preview, `done` once every effect verified, `not-started` when the run stopped before its first effect and `unknown` when it stopped after effects started. `parts` names what changed in a rewrite or move: `metadata`, `frontmatter`, `links`, `relink` for flatten link updates, `managed-section` for root hosts and `entrypoints` for a list that goes from the user's own file. A deleted entrypoint's `parts` is `entrypoints` too.

Text output shows the plan at three levels:

- `minimal`, the default, counts the untouched files Open Forge installed and the folders left empty in one line. Every other change has its own line. One line then counts the user's own files that stay, by folder. A kept item follows with its reason, then what the user can do about it, then one line for each opening block, document, comment or link that was skipped.
- `standard` lists every entry and each of the user's own files that stay.
- `full` adds the SHA-256 hashes and lists the information findings. An explicit severity filter controls which findings appear.

The user's own files are the ones Open Forge didn't install, below the main root, the native Skills folder and each registered outside route. Items in `kept` don't count, except the user's own file whose list stays. A moved file counts at its new place. The line is absent when there are none.

Text says in plain words why each change is in the plan. The `reason` and `parts` names are for JSON. An export says `leave out` where uninstall says `delete`, and a folder's line says `delete` too. A file that goes only because `--remove-edited` names it says so. Counts use singular labels for one, such as `1 file moved`. A run that stopped gives no counts.

### Kept Reasons

`kept` lists each item the plan would normally remove or leave out and doesn't:

| `reason`          | The item stays because                                                     |
| ----------------- | -------------------------------------------------------------------------- |
| `differs`         | it differs from what this version installs                                 |
| `own-entries`     | it has a line under `Entries` that `index` wouldn't write                  |
| `not-compared`    | this version no longer ships it, or the source of its Extension is missing |
| `unclear-section` | its Open Forge section has no clear start and end                          |
| `unconfirmed`     | Open Forge can't confirm it wrote the entrypoint                           |
| `unreadable`      | it can't be read as a text file                                            |
| `not-deleted`     | the folder couldn't be deleted                                             |
| `recovery-data`   | the runtime folder holds recovery data                                     |
| `link`            | the runtime folder is a link or holds one                                  |

## Shared Errors

These codes carry the command's prefix, `uninstall.` or `export.`:

| Code                        | Meaning                                                                          |
| --------------------------- | -------------------------------------------------------------------------------- |
| `invalid-input`             | A part, flatten folder, named edited file or other input is invalid.             |
| `workspace-unavailable`     | The layout, or for an export a document the copy needs, cannot be read safely.   |
| `ownership-unavailable`     | The settings or the ownership lock cannot be read. The message names the file.   |
| `library-attached`          | A Library is attached. Detach it first.                                          |
| `target-unavailable`        | Information. An owned target can't be read or compared, so it stays.             |
| `edited-kept`               | Information. A managed file or section that differs from this version stays.     |
| `document-unsupported`      | Information. A document, link or comment can't be edited safely and stays.       |
| `flatten-collision`         | Two documents, or a document and an existing file, would share a flattened name. |
| `frontmatter-kept`          | Information. The opening text can't be read as YAML or edited safely and stays.  |
| `entrypoint-kept`           | Information. The entrypoint has handwritten entries or its source is uncertain.  |
| `links-without-target`      | Information. Links that stay lead to files or folders the plan removes.          |
| `comments-outdated`         | Information. Comments in code lead to documents the plan moves or removes.       |
| `tags-kept`                 | Information. Tags that Open Forge can't have written stay.                       |
| `ignored-kept`              | Information. Flatten left documents that Git ignores in their folders.           |
| `linked-file-skipped`       | Information. A symbolic link or junction was left unchanged.                     |
| `nested-repository-skipped` | Information. Another Git repository was left alone or left out of the copy.      |
| `interrupted`               | The run was cancelled.                                                           |

Messages follow the shared families:

- Invalid input is `Cannot <command>: <exact problem>.` and names the rejected value.
- `flatten-collision` is `Flattening would place <n> files at <path>: <sources>. Nothing was changed.`

## Eval Stages

The evals compare three setups of the same documents. Each starts from a workspace that has Open Forge installed and the documents routed:

| Stage                | Command                                                                          |
| -------------------- | -------------------------------------------------------------------------------- |
| Organized Open Forge | None. The normal install stays.                                                  |
| Organized docs       | `open-forge export ../stage-4 --strip metadata,entrypoints`                      |
| Unorganized docs     | `open-forge export ../stage-3 --strip metadata,entrypoints,links --flatten docs` |

## Expected Bytes From The Eval Harness

Two exports of a routed workspace with scoped documents and scoped metadata have exact expected outputs. The expected bytes came from the eval harness's own output, which the test fixtures record with their origin:

- `export <destination> --strip metadata --flatten docs` writes the original documents at the `docs` root, byte for byte with their original links, and no Open Forge metadata, entrypoints or state.
- `export <destination> --strip metadata,links --flatten docs` writes the same documents without the links between them.

Where the harness's own stripping code disagrees with Open Forge's rules, this contract follows Open Forge:

- `frontmatter.ts` serializes the remaining YAML again, which turns its line endings into LF and can change quoting. `metadata` keeps the remaining lines byte for byte.
- `frontmatter.ts` keeps an empty line below the block it removes. `metadata` takes one along, because `index` puts one there.
- `frontmatter.ts` reads only the `open-forge:` form. `metadata` also removes root-form keys and a root `applyTo`.
- `frontmatter.ts` rejects duplicate keys and a sequence root. `metadata` removes only Open Forge keys, so it leaves such foreign YAML byte for byte. The harness also rejects malformed YAML, a missing closing `---` line and bytes that are not UTF-8. `metadata` leaves these documents as they are and reports them.
- `plain-links.ts` matches links with a regular expression. It strips links inside code spans, turns an image `![alt](x.png)` into `!alt` and strips links to files that are not documents. It toggles fences on any line starting with three backticks or tildes, so a longer or mismatched fence ends a block early, and it treats indented code blocks and HTML blocks as text. It misses reference links, titles, angle-bracket destinations and labels that contain brackets. `links` reads links through the Markdown parser, so code stays code and only document links lose their targets.
- `scopes.ts` rewrites only links whose path uses word characters, dots, slashes and hyphens. Flatten rewrites every kept link whose source or target moved.

## Decisions

The maintainer accepted these:

- `uninstall` and `export` are one plan with two outputs and the same selection flags: `--strip`, `--flatten`, `--remove-edited` and `--dry-run`. The standalone `strip` command is gone.
- `metadata` removes only Open Forge's frontmatter keys and keeps foreign keys.
- `frontmatter` removes a complete YAML mapping. With `metadata` it wins.
- A native `SKILL.md` keeps its normal Skill frontmatter under both `metadata` and `frontmatter`. Only Open Forge's keys go.
- `entrypoints` replaces `entries` with no alias. It removes managed and generated entrypoints as described under [entrypoints](#entrypoints).
- `links` removes every link between documents, including `@open-forge` and `@rune` comment links in the Markdown documents the plan reads. Code files stay outside the document set.
- `--flatten` works in the same run as `entrypoints`.
- The fixed order is `frontmatter` or `metadata`, then `entrypoints`, then `links`, then flatten.
- The plan's own reasons are `strip` and `flatten`. The eval harness is only the source of the expected bytes, not contract vocabulary.

These defaults are recorded for the maintainer to confirm:

- `entrypoints` keeps an edited managed entrypoint unless `--remove-edited` names it. It deleted such a file before.
- A comment keeps every word that isn't a marker or its path, including the explanation of a comment link. `links` removed the explanation before, and at first the whole comment.
- A document a part can't edit safely stays, and the plan goes on. It stopped the whole run before.
- `metadata` removes a root `description` and usable `tags` even when the user wrote them for a documentation site, because nothing records who wrote a key. Only tags Open Forge can't have written stay.
- Strip is opt-in. The issue's proposed `uninstall --keep` is not added, because without `--strip` everything stays.
- Fragment-only links count as links to a document, because they point into the current document. This matches the harness.
- Flatten leaves native `SKILL.md` files and entrypoints that `entrypoints` does not delete in place, and never rewrites files outside the document set.
- Flatten collisions compare names without regard to case.
