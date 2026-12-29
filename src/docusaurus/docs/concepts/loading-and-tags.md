---
title: Loading and tags
description: What the defined tags mean, which ones control loading, how applyTo narrows loading to matching files, and how to choose between on demand, LoadNow, and KeepInMind.
---

import LoadingDiagram from "@site/src/components/loading-diagram/LoadingDiagram";
import Tabs from "@theme/Tabs"
import TabItem from "@theme/TabItem"

# Loading and tags

Loading rules say when to read a file, and file conditions limit that reading to matching work. Tags help readers, human or agent, decide what to open and find related files. Open Forge defines eight tags: two control loading, and six classify content. None of them grants authority. Any other tag is yours to describe your own subjects.

<LoadingDiagram />

## Frontmatter

[Frontmatter](../glossary.md#frontmatter) is YAML metadata at the start of a Markdown file. A workspace writes it as root fields or under an `open-forge:` mapping. Both are readable in every workspace. New files follow the `frontmatter` setting in `.agents/open-forge.json`, and a missing setting means scoped.

<Tabs groupId="frontmatter-form">
<TabItem value="root" label="Root" default>

```yaml
---
description: C# rules
tags: [Directive, LoadNow]
applyTo: ["**/*.cs"]
---
```

</TabItem>
<TabItem value="scoped" label="Scoped">

```yaml
---
open-forge:
  description: C# rules
  tags: [Directive, LoadNow]
  applyTo: ["**/*.cs"]
---
```

</TabItem>
</Tabs>

When a file has an `open-forge` mapping, its root description and tags belong to another tool, and Open Forge does not merge them. Root metadata alone does not make a file a routed source. Native `SKILL.md` keeps its own metadata contract. [Frontmatter and metadata](/guides/cli#frontmatter-and-metadata) has the precedence rules for every field. To change the form and convert eligible owned files, follow [Change your setup choices](../getting-started/grow-your-framework.md#change-your-setup-choices).

- **description** helps a reader decide whether to open the file. It becomes the text of the file's entry.
- **responsibility** (optional) helps an editor decide what belongs in the file. It creates no authority or loading behavior.
- **tags** are bare values without `#`. In `Entries` and prose they're written with `#`, like `#LoadNow`.
- **applyTo** (optional) narrows the file to tasks that work on matching files. [File conditions](#file-conditions) explains how.

A plain user-owned routed note can omit description and tags initially. Index fills absent fields from its heading or file name and category, while keeping supplied values and body bytes. A partial header is completed in its existing form. Invalid values need an authoring edit. See [manual edits](/guides/cli#after-you-edit-files-by-hand).

## Loading tags

Entries stay **on demand** unless a loading tag says otherwise. There are exactly two loading tags:

| Tag           | Behavior                                                                                                                                                               |
| ------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `#LoadNow`    | Read the file when its already-loaded parent exposes it, in listed order. If it's an entrypoint, apply its own children's loading rules too.                           |
| `#KeepInMind` | Read it when its parent loads, then refresh it at task start or resume, after context restoration, and before handoff or closeout, for as long as its scope is active. |

Loading tags act only through a parent that's already loaded. They can't pull in a scope nobody selected.

### Choosing a loading behavior

- **On demand** (no tag) is the default. Use it for anything optional.
- **`#LoadNow`** is for content needed every time its parent loads, where missing it would cost more than reading it each time. Every Directive file in a Directives folder must carry it, because Directives are mandatory within their scope.
- **`#KeepInMind`** is for continuity that must be re-read at the refresh points. The Emerging Memory entrypoint uses it, so the agent is prompted to review unsettled findings before they're lost. It's not an importance label. Like `#LoadNow`, it acts only through a loaded parent: an active Checkpoint from the [Planning](../extensions/planning.md) Extension is tagged `#KeepInMind`, but it's refreshed only once its Checkpoints category has been opened.

## Registration and loading

Registering a folder as an outside route lets the CLI find and maintain its files. The Loader row still decides whether and when its branch loads, and scanning a registered folder never activates its content. [Your own docs](../getting-started/your-own-docs.md#include-a-folder) covers registration in full.

## File conditions

In the C# example above, `applyTo: ["**/*.cs"]` limits the rule to work on C# files. See [Frontmatter](#frontmatter) for metadata forms and precedence.

`applyTo` only filters what a loading tag or relevance would load. It never selects or loads a file by itself. When the task works on a matching file, the source behaves as it would without a condition. A C# rule that should load automatically therefore uses `#LoadNow` with `applyTo`. The entry shows the patterns after its tags, so the agent can check them without opening the file. An [overwrite companion](../glossary.md#overwrite-companion) follows its base.

- [**Working files**](../glossary.md#working-file) are the files the task investigates, creates, changes, deletes, renames, or reviews, including planned files that don't exist yet. A rename counts both paths. Reading a Directive or following a link doesn't make that Markdown file a working file.
- **Related files join as the work reaches them.** If a C# change also needs its TypeScript caller updated, add the caller and load its context. The C# rules still cover only the C# file. A condition never grants or restricts permission to edit.
- **Ancestors combine.** Patterns in one list are alternatives. Conditions on parent entrypoints also apply, and the same working file must match all of them.
- **Hidden scopes stay hidden.** A matching file never opens an ancestor nobody selected. If `directives/backend/` hasn't been selected, a `csharp.md` inside it stays closed even for `src/Order.cs`. `context --on-demand-matches workspace` can name such a source as a pointer, but it still doesn't load.
- **Unknown paths are pending.** Until the task's files are known, only conditioned entries that a loading tag would otherwise load are reported as pending, not as matches or mismatches. Conditioned entries without a loading tag remain on demand. Planning and research can still select files by relevance.
- **Inspection isn't application.** Asking to read a nonmatching file, or following a link to it, shows its content without making it apply.

Patterns use workspace-relative paths with `/` separators. A quoted string can contain comma-separated patterns, while each list entry is one pattern. Braces expand alternatives, as in `**/*.{ts,tsx}`, and character classes such as `[ab]` match one character from a set. A leading `!` is an ordinary character and does not exclude files. `[!...]` negates a character class. `*` and `?` match within one path segment, and a whole `**` segment matches zero or more segments. Matching ignores case on every platform, so `*.CS` also matches `Order.cs`, and a range such as `[a-c]` also matches `B`. `*.py` matches only files at the workspace root, `**/*.py` matches at any depth, and `docs/**` matches everything under `docs`. A trailing `/`, as in `docs/`, is rejected.

Check a pattern against specific paths with `route inspect <source> --for <path>`, or preview the files that match right now with `route inspect <source> --matching-files`. The [CLI reference](/guides/cli#current-matching-files) explains which files the preview scans.

## What loads at startup in a fresh install

An agent enters through `AGENTS.md` (or `CLAUDE.md` in Claude Code), which points it to the loader. Both are read in full. Everything below them is reached through entrypoints, and the table uses two terms for them. They describe the instructions, not a record of what an agent actually read:

- **Entrypoint at startup:** the entrypoint is read before the task begins. Linked items open when selected, tagged to load, or explicitly required by a loaded rule.
- **Entrypoint on demand:** the entrypoint isn't read until a task opens it.

The table shows Full Core. The other [setup choices](../getting-started/installation.md#choose-the-installed-routes) use the same loading rules for the routes present, and so do Git-ignored routes. Paths are relative to the main root, `.agents/` by default, except `skills/...`, which stays below `.agents/skills`. A [custom folder](../getting-started/installation.md#choose-the-context-folder) changes paths, not loading rules.

| File                                   | Tag           | When it's read                                    |
| -------------------------------------- | ------------- | ------------------------------------------------- |
| `loader.md`                            | none          | In full, at startup                               |
| `directives/_directives.md`            | `#LoadNow`    | Entrypoint at startup                             |
| `guidance/_guidance.md`                | none          | Entrypoint on demand                              |
| `maps/_maps.md`                        | none          | Entrypoint on demand                              |
| `memory/_memory.md`                    | `#LoadNow`    | Entrypoint at startup                             |
| `memory/working/_working.md`           | `#LoadNow`    | Entrypoint at startup                             |
| `memory/crystallized/_crystallized.md` | `#LoadNow`    | Entrypoint at startup                             |
| `memory/emerging/_emerging.md`         | `#KeepInMind` | Entrypoint at startup, and at every refresh point |
| `patterns/_patterns.md`                | none          | Entrypoint on demand                              |
| `skills/_skills.md`                    | none          | Entrypoint on demand                              |
| `skills/open-forge-cli/SKILL.md`       | none          | Before CLI commands other than `context`          |
| `templates/_templates.md`              | none          | Entrypoint on demand                              |
| `memory/archived/_archived.md`         | none          | Entrypoint on demand                              |

Loading an entrypoint doesn't load everything it lists. The agent reads its purpose, rules, and one line per item under `Entries`. The Skills entrypoint has a rule that requires a file: read `open-forge-cli/SKILL.md`, when present, before running `open-forge` commands other than `context`. If that Skill was left out on purpose, use the loader's CLI steps. Other Skills stay on demand.

The Memory rows show that exception. `memory/_memory.md` lists Working and Crystallized with `#LoadNow` and Emerging with `#KeepInMind`, so those three entrypoints load too. Archived has no loading tag, so it stays closed. Directives work the same way: each Directive file directly in `directives/` must carry `#LoadNow`, so it loads at startup once you add one. A fresh install has none.

Extension Memory categories, such as Decisions from [Planning](../extensions/planning.md) or Documents from [Project Documents](../extensions/project-documents.md), aren't part of a fresh install and [stay on demand](memory.md#categories-inside-the-states).

Run `open-forge context skills/open-forge-cli` to batch the tag-derived startup context and the required CLI guide. Plain `context` reports the loading-tag closure. It does not interpret explicit read instructions in prose. If any entries are pending because the task's files are unknown, the command returns `incomplete` with exit 3. Pass known or planned working paths with `--for` to check the matching entries.

With `--for`, Context also lists on-demand matches: entries of loaded catalogues without a loading tag whose conditions match a working path but which it didn't load. They're pointers, not content, so open one with `open-forge context <source> --for <path>` when it fits the task. Add `--on-demand-matches workspace` to list every matching source in the workspace, including those below scopes nobody selected. To make a scope load whenever a matching file is worked on, tag it `#LoadNow` and give it `applyTo`.

## Status tags

These classify whether content is accepted and whether it must stay current. They don't grant authority on their own.

| Tag             | Meaning                                                                                                 |
| --------------- | ------------------------------------------------------------------------------------------------------- |
| `#Contextual`   | Useful context that isn't accepted. Treat it as a candidate unless something with authority accepts it. |
| `#CurrentTruth` | Accepted current state within its stated scope.                                                         |
| `#Evergreen`    | Must be kept aligned with accepted current state. It creates an update duty, not authority or loading.  |

## Part tags

| Tag          | Meaning                                                                       |
| ------------ | ----------------------------------------------------------------------------- |
| `#Core`      | Base routing, loading, workspace orientation, and the reusable content roles. |
| `#Memory`    | Memory states and records.                                                    |
| `#Extension` | Content that arrived in an optional package.                                  |

These tags classify content. They don't decide which files the CLI manages.

## Your own tags

Any other tag, such as `#Testing`, `#Frontend`, or `#Decision`, is a search and selection signal. It adds no loading behavior. Use them to make descriptions easier to scan and to find related files:

```sh
open-forge find --tag=Decision
```

A tag starts with a letter and contains letters or digits, with single internal hyphens allowed.

## Tags and the CLI

Tags are plain text, so the files work without the CLI. The CLI reads them too:

- `open-forge context` lists startup and selected-route context by following loaded routes, loading tags, and matching `applyTo` conditions. Pass each known or planned working path with `--for`.
- `open-forge route inspect <source>` explains how one file loads, and why. Use `--for <path>` to check working paths, or `--matching-files` to preview current matches.
- `open-forge status` estimates the token cost of tag-selected startup and refresh context. Explicit read instructions, such as the CLI Skill rule, can add reads beyond that estimate.
- `open-forge route create --template` copies only from a file tagged `#Template`.
- `open-forge find --tag` searches by any tag, including your own.

The other defined tags, such as `#Contextual`, `#CurrentTruth`, and `#Evergreen`, have no CLI behavior beyond search. They tell the agent how to treat a file.

Next: [Core categories](core-categories.md).
