---
title: Planning
description: A planning workflow, the Work Records Pattern, four Memory categories, and seven Templates for tasks, plans, and decisions.
---

# Planning

Turn an outcome into work that can be understood, carried out, and resumed. Keep your existing boards and task systems, and create only the records that add useful context.

- **[Package ID](../glossary.md#package-id):** `planning`
- **Depends on:** [Workflow Support](workflows.md)
- **[Startup visibility](index.md#startup-visibility):** This package adds up to six entry lines: the Planning Directives, four Memory categories and the Work Records Pattern. Checkpoints appears in Working, Ideas and Analysis in Emerging, Decisions in Crystallized, and Work Records in Patterns. Workflow Support also adds the `use-workflow` entry in Skills. Recipes and Templates stay on demand.

## Install

Set up the [base Framework](../getting-started/installation.md) first.

If your setup leaves out Templates, as Minimal and Essentials do, [restore the category first](/guides/extensions#if-your-setup-leaves-out-templates) to get the starters. Minimal also leaves out `patterns`, `skills`, `memory/emerging` and `memory/working`. Restore the ones you want the same way to get the rest of the package. If Planning is already installed without some of its files, restore the category, then preview and apply `open-forge extension update planning`.

Preview the package in your workspace, review the plan, then apply it:

```sh
open-forge extension install planning --dry-run
open-forge extension install planning
```

[Install, update, remove](index.md#install-update-remove) covers required packages, scripts and local sources.

:::tip[Start with Decisions]

Decisions preserve why something was chosen, which matters most when a codebase outlives the people and conversations behind it. See [Highlights](../highlights.md#decisions-keep-the-why).

:::

## Why it exists

When work spans days, people, or agents, two things are easy to lose: where things stand, and why they are the way they are. Checkpoints keep the first and Decisions keep the second. Ideas and Analysis hold possibilities and reasoning without presenting them as commitments. A Decision records the change, and the sources it affects, such as Documents from [Project Documents](project-documents.md), are meant to be updated to say what's true now, as [the document flow](document-flow.md) explains.

The Work Records Pattern gives each fact one home, which helps keep a task, a plan, and a checkpoint from drifting into three competing versions of the truth. None of it replaces your issue tracker. When you already have a task source, Planning points the agent to it.

## What it installs

```text
.agents/
  directives/planning/
    _planning.md                             <- Directive scope entrypoint
    work-records.md                          <- Directive: where each planning fact belongs
  patterns/
    work-records.md                          <- Pattern: how task records relate
  memory/
    working/checkpoints/_checkpoints.md      <- Memory category: live resumption state
    emerging/ideas/_ideas.md                 <- Memory category: possibilities
    emerging/analysis/_analysis.md           <- Memory category: reasoning and evidence
    crystallized/decisions/_decisions.md     <- Memory category: accepted choices
  skills/use-workflow/references/planning/
    _planning.md                             <- recipe scope entrypoint
    planning.md                              <- workflow recipe
  templates/planning/
    _planning.md                             <- Template category entrypoint
    task.md  plan.md  backlog.md  checkpoint.md
    idea.md  analysis.md  decision.md        <- seven starters
```

## What each file is for

### The workflow: `planning.md`

**Kind:** workflow recipe. **Used when:** you ask the agent to plan a change.

**Goal:** an executable plan with a clear outcome, sequence, and current state, so another capable agent can proceed without guessing intent. The steps: identify the task source (yours, or the current request), establish the outcome, inspect the actual system before sequencing, expose dependencies and decisions, order coherent steps each with an observable result, and keep one answer per question instead of copying.

It completes when the plan covers the outcome, boundaries, dependencies, ordered steps, decision points, and completion condition, without creating an unauthorized task or a competing status source.

### The Directive: `directives/planning/work-records.md`

**Kind:** Directive. **Used when:** a task selects the Planning Directives. It's tagged `LoadNow`, so it loads with that scope.

It requires each changing planning fact to keep one defining source, starting with the task source your project already uses. The Pattern below is only the default when no suitable structure exists.

### The Pattern: `patterns/work-records.md`

**Kind:** Pattern. **Used when:** work needs durable records and the project has no suitable structure.

It defines the default shape. Start with **one [Task](../glossary.md#task)** that holds three answers together:

| Section       | Defines                                                                      |
| ------------- | ---------------------------------------------------------------------------- |
| Outcome       | The accepted result, scope, exclusions, constraints, and completion evidence |
| Plan          | The short sequence, dependencies, and verification                           |
| Current State | Progress, decisive evidence, blockers, and the next action                   |

Split into a separate **[Plan](../glossary.md#plan)**, **[Backlog](../glossary.md#backlog)**, or **[Checkpoint](../glossary.md#checkpoint)** only when that answer needs its own maintenance. Each changing fact keeps one defining source, and external task systems keep the facts assigned to them.

### The Memory categories

| Entrypoint                    | State        | Holds                                                         | Key rules                                                                                                                                                                                            |
| ----------------------------- | ------------ | ------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `checkpoints/_checkpoints.md` | Working      | Current state, step, and next steps for one active workstream | One per workstream, only when durable sources aren't enough to resume. Tag it `#Active` and `#KeepInMind` while it's active. When the need ends, remove those tags, then archive or prune it.        |
| `ideas/_ideas.md`             | Emerging     | Possibilities, experiments, open questions                    | Record requested ideas and explorations here. Keep the motivation clear enough to revisit.                                                                                                           |
| `analysis/_analysis.md`       | Emerging     | Structured reasoning, investigation, comparison               | State the question, evidence, assumptions, limits, and current conclusion. Check the assumptions still hold before relying on it.                                                                    |
| `decisions/_decisions.md`     | Crystallized | Accepted choices and why                                      | Record what was chosen, why, and who accepted it. Keep proposals elsewhere until accepted. Link to the source that defines the current result. One choice, or a tightly related group, per Decision. |

Each arrives empty. Records appear as you create them.

### The Templates

| Template        | Starts a...    | Main sections                                                                                                   |
| --------------- | -------------- | --------------------------------------------------------------------------------------------------------------- |
| `task.md`       | Task           | Outcome (with a "Done when" checklist), Plan, Current State, Result                                             |
| `plan.md`       | Separate plan  | Outcome Source, Steps And Dependencies (table), Verification And Completion                                     |
| `backlog.md`    | Selection view | Scope, Items (work, priority, why now)                                                                          |
| `checkpoint.md` | Checkpoint     | Goal And Sources, Current State, Accepted Direction And Evidence, Open Questions, Next Steps                    |
| `idea.md`       | Idea           | Opportunity, Proposed Direction, What We Know, Smallest Useful Experiment                                       |
| `analysis.md`   | Analysis       | Question, Current Conclusion, Evidence And Reasoning, Alternatives And Assumptions, Next Check                  |
| `decision.md`   | Decision       | Decision (with "Accepted by"), Context And Rationale, Alternatives And Tradeoffs, Consequences, Current Sources |

## How to use it

> Use the planning workflow for this change. Keep the plan and state in the existing task, and preserve separate reasoning only when it will help later.

> Record this as a Decision: we're keeping Postgres, and here's why.

## Good to know

- Ideas, Analysis, and Decisions are independent conventions, **not a pipeline**. A clear request can go straight to work, and a Decision isn't a mandatory approval meeting.
- The Memory categories keep their meaning wherever they're used. Shipping them in Planning doesn't narrow Decisions to planning.
- The Templates require no status system, ID scheme, estimate, hierarchy, or approval stage you haven't chosen.
- User Flow, Scenario, and Run Record starters live in the separate [Flows and Scenarios](scenarios.md) package.

Next: [Install this package](#install), or [update and remove Extensions](/guides/extensions#update-and-remove).
