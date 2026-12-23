---
title: Reading installed files
description: The conventions inside Extension files, so you can tell a Template from a Memory category from a workflow recipe at a glance.
---

# Reading installed files

Extension files follow a few conventions. Once you know them, you can open any installed file and tell what it's for, even if the CLI output didn't make it obvious.

## Start with the path

The category a file lands in tells you its role. This tree uses the default `.agents` context folder. With a custom root, ordinary categories follow it and Skills stay at `.agents/skills`. See [installed path mapping](/guides/extensions#installed-paths).

```text
.agents/
  directives/planning/work-records.md                       <- Directive: required behavior
  guidance/adaptive-collaboration.md                        <- Guidance: advice
  patterns/work-records.md                                  <- Pattern: a reusable shape
  templates/planning/task.md                                <- Template: copy this, don't follow it
  memory/crystallized/decisions/_decisions.md               <- Memory category: where Decisions go
  skills/use-workflow/SKILL.md                              <- native Skill
  skills/use-workflow/references/development/review.md      <- workflow recipe
```

## Then check the tags

Every Extension file except a native `SKILL.md` carries the `Extension` tag in its [frontmatter](../glossary.md#frontmatter), plus tags for its role:

```yaml
---
description: Start a task record
tags: [Extension, Template, Planning, Task, Memory]
---
```

That's the root form. In a workspace that uses the scoped form, the CLI writes the same fields under an `open-forge:` mapping. [Frontmatter](../concepts/loading-and-tags.md#frontmatter) shows both forms and explains the fields.

Look for the role tag: `Template`, `Directive`, `Guidance`, `Pattern`, `Workflow`, `Memory`, `Decision`, and so on. A `SKILL.md` keeps its harness's own frontmatter instead, with no Open Forge tags.

A `LoadNow` or `KeepInMind` tag makes a file load as soon as its parent [entrypoint](../glossary.md#entrypoint) (the `_{folder}.md` file that lists it under `Entries`) is read. Planning's Directive is the only first-party Extension file that carries one. [Startup visibility](index.md#startup-visibility) explains what an agent sees of a package before a task needs it.

## Templates: `{prompts}` and source guidance

A Template is a starter you copy, never an instruction to follow. You'll recognize one by its placeholders. Here's the start of the Planning `task.md` Template:

```md
# {Task Outcome}

{
Use when the task needs a durable record and no existing task source already serves it. A plan does not grant permission.
Replace {prompts}. Remove this source guidance and optional sections that add no value.
}

## Outcome

{State the result to deliver, not merely the activity to perform.}
```

- **`{Something}`** is a prompt. Replace it with your content.
- **A `{ ... }` block right after the title** is source guidance: when to use the Template and how to adapt it. Delete it from your copy.
- **The frontmatter describes the Template**, not your record. Give the copy its own description and tags in the workspace's chosen form. Drop `Extension`, and drop `Template` unless the copy is itself a new Template.
- **Relative links** point from the Template's location. Fix them for the copy's location.

Your copy is yours. Updating the Template never updates copies made from it, and removing a Template never removes them.

## Memory categories: empty on purpose

A Memory category is an entrypoint that defines a kind of record. It arrives empty:

```md
## Entries

- none - No entries - #Empty
```

That's not a broken install. The category defines what a Decision, a Handoff, or an Observation is and the rules for writing one. Records appear as you and your agents create them, usually by copying the matching Template.

## Workflow recipes: Goal, Steps, Completion

Every recipe has these three sections, in this order, and may add others:

- **Goal** says when the recipe fits and the outcome it serves.
- **Steps** is the method, including conditional work.
- **Completion** says what establishes the result, or an honest blocked boundary.

Recipes are reached through the `use-workflow` Skill, not the loader. Ask your agent to "use the review workflow", and the Skill finds the recipe in its catalogue. Finishing a recipe never grants permission to commit, merge, or publish.

## Entrypoints: the `inherited` line

Many Extension entrypoints add no rules of their own, and say so with an `inherited` line under `Axioms`. They can still explain their folder and list its children. Every rule from the entrypoints above them still applies, as [Axioms and inheritance](../concepts/routing.md#axioms-and-inheritance) describes.

## Package READMEs

Each package in the source catalogue has a `README.md` and an `extension.json` manifest. Those stay in the catalogue and aren't installed into your workspace. The installed files carry everything an agent needs to understand them.

Next: [Choose an Extension](index.md#choose-by-need).
