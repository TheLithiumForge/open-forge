---
title: Rules that follow your files
sidebar_label: Rules for matching files
description: Write a rule once, say which files it's for, and it reaches your agent when the work gets to one of them.
---

# Rules that follow your files

Say which files a rule is for, and your agent reads it when the work reaches one of them. A task that only touches your docs never loads your export rules.

E.g. your agent keeps calling export work done without running the export tests. You write the rule once and limit it to `src/export/**`. From then on it arrives with the first export file the agent opens.

## Write the rule

To add the rule:

1. Create a Directive with `applyTo` for its files. `LoadNow` makes it a required read when one of them matches:

   ```md title=".agents/directives/exports.md"
   ---
   description: Run the export tests before reporting export work done
   tags: [LoadNow, Directive]
   applyTo: ["src/export/**"]
   ---

   # Export rules

   ## Instructions

   - Run `npm test -- export` before you report export work as done, and give the result.
   ```

2. List it, so agents can find it:

   ```sh
   open-forge index
   ```

   This adds one line to `.agents/directives/_directives.md`:

   ```md
   - [Run the export tests before reporting export work done](exports.md) - #LoadNow #Directive - applies to `src/export/**`
   ```

## Check it

Ask the CLI what an agent reads for one of your files:

```text
$ open-forge context --for src/export/csv.ts --content paths
AGENTS.md
.agents/loader.md
.agents/directives/_directives.md
.agents/directives/exports.md
.agents/memory/_memory.md
.agents/memory/crystallized/_crystallized.md
```

Run it again with `src/App.ts`, and `exports.md` is gone from the list. Leave out `--content paths` to see the full text the agent gets.

To see it from the other side, ask which files the rule covers right now:

```sh
open-forge route inspect directives/exports --matching-files --for src/export/csv.ts
```

The file after `--for` is one you want to work on. The result also says whether the rule loads for it.

## How it arrives

The rule reaches your agent in one of two ways:

- Through the loader - the agent lists the files it will work on and runs `open-forge context --for <file>` for them, or compares the patterns itself. This works in every tool that reads `AGENTS.md`.
- Through the plugin - in Claude Code, Codex and GitHub Copilot, the optional [harness plugin](../plugin/index.md) does it for the agent. It sees which file a tool opened and adds the rule to the result. If the agent changes a file it never opened, the rule comes right after that change.

With the plugin, this follows the text of `src/export/csv.ts` when the agent opens it:

```text
These Open Forge sources apply to the working files named beside them through their applyTo conditions. Follow them when you change or review these files.
- .agents/directives/exports.md applies to src/export/csv.ts

=== .agents/directives/exports.md ===
...
```

## Choose a pattern

Patterns start at the root of your project and ignore upper and lower case:

| Pattern                   | Matches                            |
| ------------------------- | ---------------------------------- |
| `src/export/**`           | Every file below `src/export`      |
| `**/*.cs`                 | C# files at any depth              |
| `*.json`                  | JSON files in the root folder only |
| `["**/*.ts", "**/*.tsx"]` | Files that match either pattern    |

[File conditions](../concepts/loading-and-tags.md#file-conditions) has the full syntax.

## Offer instead of require

Some context helps only now and then, such as the history of a format. Leave out `LoadNow`, and a matching file only makes the CLI name the source:

```text
On-demand sources matching --for (not loaded):
  .agents/directives/export-history.md - Why CSV exports use semicolons, for changes to the format (src/export/csv.ts)
```

The agent sees the description and opens the source when its task needs it. So write a description that says when it matters.

## Cover a folder of rules

When several rules share the same files, put the pattern on their folder. The CLI creates it for you:

```sh
open-forge route init directives/react --description "Rules for React components" --tag Directive --tag LoadNow --apply-to "**/*.tsx"
```

Then add your rules to `.agents/directives/react/` with `LoadNow` and run `open-forge index`. They load when a file matches the folder's pattern, and they need no pattern of their own. If a rule has one too, a file has to match both.

[Scopes](../concepts/scopes.md) explains how to split rules by subject instead of by file.

**Next:** [Set up the harness plugin](../plugin/index.md), so rules arrive without the agent asking.
