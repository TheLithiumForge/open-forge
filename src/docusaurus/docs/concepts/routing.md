---
title: Routing
description: The loader, entrypoints, and Entries, and how an agent uses them to find context without reading everything.
---

import Tabs from "@theme/Tabs"
import TabItem from "@theme/TabItem"

# Routing

Routing is how an agent finds the right context. Instead of reading every file, it starts at the loader and follows short links whose descriptions tell it whether a branch is worth opening.

Examples below use the default `.agents` context folder. The installed host instructions and relative loader links follow the selected folder, while native Skills stay at `.agents/skills`. See [Choose the context folder](../getting-started/installation.md#choose-the-context-folder).

Here is an illustrative route from the [loader](../glossary.md#loader) to a file:

```text
.agents/loader.md
  -> directives/_directives.md    <- entrypoint: rules and Entries
       -> testing.md             <- Directive: required behavior
```

The Directives entrypoint links to the file with one line under `Entries`:

```md
- [Run tests before finishing a code change](testing.md) - #Directive #LoadNow
```

## The loader

An agent enters through `AGENTS.md`, which tells it to read the selected loader before starting a task. In Claude Code, `CLAUDE.md` imports both files. The loader defines:

- the terms used everywhere else, such as `entrypoint`, `route`, and `scope`
- the rules (called **Axioms**) that apply to the whole workspace
- what each defined tag means, including the two loading tags
- the [frontmatter](../glossary.md#frontmatter) fields: `description`, `responsibility`, `tags`, and `applyTo`
- the **root routes**: Directives, Guidance, Maps, Memory, Patterns, Skills, and Templates

A root route exists only because the loader lists it. A folder called `patterns/` somewhere deeper in the tree is an ordinary scope with that name. It doesn't gain the Patterns rules.

## Entrypoints

Every routed folder has exactly one [**entrypoint**](../glossary.md#entrypoint), named after the folder with a leading underscore: `directives/_directives.md`, `memory/working/_working.md`, `directives/frontend/_frontend.md`.

An entrypoint has a predictable shape:

<Tabs groupId="frontmatter-form">
<TabItem value="root" label="Root" default>

```md title=".agents/patterns/_patterns.md (shortened, with an example entry)"
---
description: Reusable default shapes for code, files, APIs, documents, and other work
tags: [LoadNow, Core, Pattern]
---

# Patterns

## What reusable shape makes related work easy to create and inspect?

Patterns define reusable default shapes that make related work consistent...

## Axioms

- Check `Entries` when the work creates, changes, or reviews something with a visible structure.
- ...

## Entries

- [Keep API responses in one envelope shape](api-envelope.md) - #Pattern #API
```

</TabItem>
<TabItem value="scoped" label="Scoped">

```md title=".agents/patterns/_patterns.md (shortened, with an example entry)"
---
open-forge:
  description: Reusable default shapes for code, files, APIs, documents, and other work
  tags: [LoadNow, Core, Pattern]
---

# Patterns

## What reusable shape makes related work easy to create and inspect?

Patterns define reusable default shapes that make related work consistent...

## Axioms

- Check `Entries` when the work creates, changes, or reviews something with a visible structure.
- ...

## Entries

- [Keep API responses in one envelope shape](api-envelope.md) - #Pattern #API
```

</TabItem>
</Tabs>

### Frontmatter forms

For [frontmatter](../glossary.md#frontmatter), choose root fields or an `open-forge:` mapping for your workspace. Both are readable in every workspace. New files follow `.agents/open-forge.json`. A missing `frontmatter` setting means scoped.

When an `open-forge` mapping exists, root descriptions and tags belong to another tool. Open Forge does not merge them. `applyTo` is read at both locations. Sets that list the same patterns count once, and conflicting sets are rejected. Patterns compare as written, so `**/*.cs` and `**/*.CS` conflict even though matching ignores case.

The same precedence applies to `responsibility`. Frontmatter alone does not create a route. Native `SKILL.md` files keep their own metadata contract. [Loading and tags](loading-and-tags.md#frontmatter) explains the fields and how the workspace chooses its output form.

You can write a plain Markdown file inside a routed category and run `open-forge index`. It fills missing descriptions and category tags, creates missing entrypoints in nested folders, and updates Entries while keeping your content and supplied values. Preview with `--dry-run` first. [Manual edits](/guides/cli#after-you-edit-files-by-hand) covers renames and moves too.

| Part                      | What it does                                                    |
| ------------------------- | --------------------------------------------------------------- |
| Frontmatter `description` | Helps a reader decide whether to open the file.                 |
| Frontmatter `tags`        | Classify the file and, for a few defined tags, control loading. |
| Title and question        | Name the category and the one question it answers.              |
| `Axioms`                  | Required rules for this route. Loaded descendants inherit them. |
| `Entries`                 | One line per direct child. This is the navigation.              |

`index.md`, `_index.md`, `references.md`, and `_references.md` are accepted as compatibility names for an entrypoint.

## Entries

Each line under `Entries` is one **entry**: a link, the child's description, and its tags. If the source declares `applyTo`, the entry also displays those patterns after its tags.

```md
- [Run the tests before calling a change done](testing.md) - #LoadNow #Directive #Testing
- [C# rules](csharp.md) - #LoadNow #Directive - applies to `**/*.cs`
```

Entries are navigation, not content. An agent reads the line, decides whether the child matters for the task, and opens it only if it does. Descriptions matter because they're what the agent uses to decide. The exception is an entry tagged `#LoadNow` or `#KeepInMind`: the agent reads its file as soon as the parent loads, if its own and inherited file conditions allow it. [Loading and tags](loading-and-tags.md) explains both, and how [`applyTo` patterns](loading-and-tags.md#file-conditions) filter entries by the files a task works on.

An entrypoint with no children has a placeholder line so the section is never ambiguous:

```md
- none - No entries - #Empty
```

`open-forge index` rebuilds `Entries` from the files' frontmatter. Without the CLI, update the list by hand whenever a file's path, description, or tags change.

After a folder rename, Index keeps a compatibility entrypoint or renames a proven old canonical navigation file while preserving its rules. Without proof, Doctor explains how to keep the rules in the current entrypoint. Index completes only folders below existing roots and preserves exclusions and protected content.

## Documents outside the context folder

The loader can list any text file in the workspace, including files outside the primary content locations. Agents then use the documents a project already has, where they live:

```sh
open-forge route include CONTRIBUTING.md --description "Contribution rules to follow" --tag LoadNow
```

That writes one line under the loader's `Entries`, which you can also write by hand:

```md
- [Contribution rules to follow](../CONTRIBUTING.md) - #LoadNow
```

- The line carries the description, tags and conditions, so the file needs no frontmatter. Another tool's frontmatter, such as a Cursor rule's `globs`, never decides when it loads.
- A Markdown file with its own `## Entries`, such as `docs/team/_team.md`, is followed as a catalogue.
- File inclusion alone never makes the target writable. Retained authored lines keep their policy and mutual order.
- `route include` records the files it adds under `roots` in `.agents/open-forge.json`, so `open-forge status` and `open-forge doctor` can report one whose line was removed or whose file went missing. The loader line still decides whether and how each file loads.
- `open-forge route exclude CONTRIBUTING.md` removes the line and leaves the file alone. Deleting the line by hand has the same effect on what agents read.
- Commands name these files by their path, such as `open-forge context ./CONTRIBUTING.md`.

To maintain a whole folder, use folder Include instead. `open-forge route include docs/team` registers a safe existing directory in settings v5 `outsideRoutes`, lists its canonical catalogue and creates only that missing catalogue. It preserves an existing one byte-for-byte. The separate `roots` list remains files only. Registration supplies discovery and bounded maintenance, not loading, package ownership or permission. An omitted Loader row stays omitted during explicit maintenance. See [outside routes](/guides/cli#outside-routes).

Existing recognized compatibility anchors can remain in a registered tree. Outside source references keep the filename, such as `./docs/team/index.md`, and acquire no short IDs. Outside `SKILL.md` files remain ordinary Markdown. Folder names such as `memory` or `skills` do not acquire primary category defaults.

Use `route list ./docs/team/_team.md --depth all` or `route inspect ./docs/team/_team.md` to select a registered catalogue even when it has no Loader row. Bare `route list` keeps its Loader-root selection and does not add unlisted directories as roots.

Applicable List rows and Inspect source data include optional `maintenanceRoot` at every JSON detail. It names the canonical workspace-relative registered directory, such as `docs/team`, without `./` or a trailing slash. Standard, full and debug text may show `Maintenance root`. The fact is omitted when inapplicable and does not imply loading, direct Loader listing, ownership or package permission. Exact source identities still keep `./` and the filename.

## How an agent navigates

1. Read the entrypoint and follow applicable Axioms and required-read instructions.
2. For automatically loaded children, check their own and inherited `applyTo` conditions against the task's [working files](../glossary.md#working-file). Report pending conditions when those files are unknown.
3. Read each applicable `#LoadNow` or `#KeepInMind` child in listed order.
4. Select other children whose descriptions, tags, paths, or links matter for the task. Check their conditions before applying them.
5. Repeat for each selected child entrypoint. Read an [overwrite companion](../glossary.md#overwrite-companion) immediately after its base.
6. Leave unrelated branches closed. A matching path does not select an unexposed scope.

When search or a direct link selects a file deep in the tree, the agent loads that file's ancestor entrypoints before using it, so inherited rules still apply.

## Axioms and inheritance

Axioms are required rules defined only in the loader and in entrypoints. A loaded child inherits every ancestor's Axioms and adds only what's specific to its narrower scope. An entrypoint with no local rules says so explicitly:

```md
## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.
```

A missing or empty `Axioms` section means the same thing. Adding a rule in a child never cancels a rule from its parent. When two loaded rules conflict, the loader asks the agent to report the conflict rather than silently pick one.

Next: [Scopes](scopes.md).
