---
title: Routing
description: The loader, entrypoints, and Entries, and how an agent uses them to find context without reading everything.
---

# Routing

Routing is how an agent finds the right context. Instead of reading every file, it starts at the loader and follows short links whose descriptions tell it whether a branch is worth opening.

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

Every routed folder has one [**entrypoint**](../glossary.md#entrypoint). Open Forge names a new entrypoint after the folder. E.g. it creates `directives/_directives.md`, `memory/working/_working.md` and `directives/frontend/_frontend.md`.

Open Forge looks for `_{folder-name}.md` first, then `index.md`, `_index.md`, `references.md` or `_references.md`. If none exists, it uses `README.md` in any letter case. Any other file with one of these names is an ordinary page.

For a README catalogue, `index` keeps your frontmatter and uses the first heading if there's no description. It adds or updates only `## Entries`, and leaves a README alone while there's nothing to list. The guide at the top of the context folder and READMEs inside native Skills stay out of this search. A README alone can't start a new route under the context root. List it in the loader first.

A new entrypoint has a predictable shape:

```md title=".agents/patterns/_patterns.md (shortened, with an example entry)"
---
description: Reusable default shapes for code, files, APIs, documents, and other work
tags: [Core, Pattern]
---

# Patterns

## What reusable shape makes related work easy to create and inspect?

Each Pattern shows one reusable shape for code, files, naming, placement...

## Axioms

- Check these Entries when the work creates, changes or reviews something with a visible structure.
- ...

## Entries

- [Keep API responses in one envelope shape](api-envelope.md) - #Pattern #API
```

The example uses root [frontmatter](../glossary.md#frontmatter). [Loading and tags](loading-and-tags.md#frontmatter) shows the scoped form and explains the fields. Frontmatter alone does not create a route.

You can write a plain Markdown file inside a routed category and run `open-forge index`. It fills missing descriptions and category tags, creates missing entrypoints in nested folders, and updates Entries while keeping your content and supplied values. Preview with `--dry-run` first. [Manual edits](/guides/cli#after-you-edit-files-by-hand) covers renames and moves too.

| Part                      | What it does                                                    |
| ------------------------- | --------------------------------------------------------------- |
| Frontmatter `description` | Helps a reader decide whether to open the file.                 |
| Frontmatter `tags`        | Classify the file and, for a few defined tags, control loading. |
| Title and question        | Name the category and the one question it answers.              |
| `Axioms`                  | Required rules for this route. Loaded descendants inherit them. |
| `Entries`                 | One line per direct child. This is the navigation.              |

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

`open-forge index` rebuilds these lines from the files' frontmatter and keeps any other line you wrote under `Entries` after them. Without the CLI, update the list by hand whenever a file's path, description, or tags change.

## Documents outside the context folder

The loader can list any text file in the workspace, so agents use the documents a project already has, where they live. `open-forge route include CONTRIBUTING.md` lists one file as read-only input. `open-forge route include docs` registers a whole folder as an outside route that the CLI maintains. Loader rows still decide loading in both cases. [Your own docs](../getting-started/your-own-docs.md) covers both, with their rules and commands.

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
