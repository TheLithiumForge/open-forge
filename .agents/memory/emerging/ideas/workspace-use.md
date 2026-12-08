---
open-forge:
  description: Ask at install what a workspace is for, so the answer picks the preset and recommends the Extensions and tools that fit that kind of work
  tags: [Idea, Emerging, Contextual, Candidate, CLI, Install, Extension, Tool, Plugin, Onboarding]
---

# Workspace use

Workspace use is a proposed install question that asks what you'll use Open Forge for, then picks the defaults that fit that kind of work.

Today every fresh install starts from the same place. Install offers Essentials, Full Core or Custom. Extensions and the `tool` catalogue are separate commands you have to know about. The README says the same structure fits research, design, operations and a personal knowledge vault, but a team writing a handbook gets the same Essentials as a code repository and hears nothing about the Extensions that fit it. E.g. a code repository never hears about `open-forge tool install` for code search, and a product team never hears about Project Documents or Flows and Scenarios.

Status: idea, draft for discussion. Nothing is built.

## The question

A fresh interactive install asks one question before the preset question.

Illustrative:

```text
What will you use Open Forge for here? Choose one or more.
  [x] Code           A software project: source, tests and releases
  [ ] Product        Specs, designs, research and plans for a product
  [ ] Organization   How a team or company works: processes, policies and onboarding
  [ ] Personal       Your notes, writing or knowledge vault
  [ ] Something else
```

The answer is a starting point. It preselects the preset question and adds recommended rows to the plan. You still see and confirm every change in the plan, as today. E.g. choosing Code and Product preselects Essentials and adds Development Toolkit and Collaboration to the plan, each one removable.

## Defaults per use

Each use maps to a preset, the Extensions it recommends and a next step:

| Use            | Preset     | Recommended Extensions                                          | After install                                                       |
| -------------- | ---------- | --------------------------------------------------------------- | ------------------------------------------------------------------- |
| `code`         | Essentials | Development Toolkit                                             | Suggests `open-forge tool install` for CodeGraph or Codebase Memory |
| `product`      | Essentials | Project Documents, Planning, Flows and Scenarios, Collaboration | Nothing more                                                        |
| `organization` | Full Core  | Planning, Collaboration, Observations and Handoffs              | Nothing more                                                        |
| `personal`     | Essentials | Planning, Core Templates                                        | Nothing more                                                        |
| Something else | Essentials | None                                                            | Nothing more                                                        |

The reason for each row:

- `code` - Development Toolkit already covers implementing, investigating and reviewing, and code search only helps in a codebase.
- `product` - specs, user journeys, plans and decisions are what these four Extensions are for. Code search adds nothing here.
- `organization` - Full Core adds Guidance, Maps, Templates and Archived Memory, which a shared handbook uses for advice, where things live, shared forms and past records. It also keeps Working Memory in Git, so the team sees active work.
- `personal` - Core Templates gives starting files for new notes. Essentials keeps the rest small.
- Something else - today's behavior.

Every use except Something else recommends Planning, because Planning ships Decisions. A Decision records what was chosen, why and where it applies, and every kind of work makes choices worth keeping: an architecture choice in code, a scope cut in a product, a policy in an organization, a move or a purchase in personal notes. `code` gets Planning through Development Toolkit. Planning also brings Ideas, Analysis, Checkpoints and the Task, Plan and Backlog Templates, and it pulls in Workflow Support.

Several uses combine. The larger preset wins, so Full Core beats Essentials, and the recommended Extensions add up. `extension install` already pulls in their dependencies.

## Saved answer

`.agents/open-forge.json` gains a `uses` list, so a teammate or a later run sees the same answer.

Proposed:

```json
{ "uses": ["code", "product"] }
```

This needs a new settings schema version, after v6 from #42.

Later commands read it:

- `install --configure` asks the question again with the saved answer preselected.
- `extension list` and `tool list` tag the rows recommended for the saved uses. They still list every row.
- `status` shows the uses on one line.

The setting changes recommendations only. It adds no routes, no rules and no loader text, so the Framework means the same with or without it. This keeps to [Product Direction](../../crystallized/decisions/product/product-direction.md), where the workspace grows its personality and the shared Framework stays unopinionated. It also stays clear of the fixed organizational taxonomy that [Scope And Slugs](../../crystallized/decisions/framework/scope-and-slugs.md) turned down.

## Install flag

`--use` answers the question without a prompt.

Proposed:

```sh
open-forge install --use code --use product --dry-run
# Preview: Essentials, plus Development Toolkit and Collaboration, and uses: [code, product]
```

The flag takes `code`, `product`, `organization` or `personal`, repeated or comma-separated. Unknown values are invalid input, as with `--preset`.

Without `--use`, unattended install behaves as today. It uses Essentials, recommends nothing and writes no `uses`. A `--preset` given with `--use` wins over the use's preset, and the recommended Extensions still apply.

## Plugin

The plugin's `install` Skill asks the same question in chat before its preview, then passes the answer to the CLI:

1. Ask "What will you use Open Forge for here?" with the four uses.
2. Preview with `open-forge install --use <answers> --dry-run` and summarize the plan.
3. Apply with `--automatic` after the user confirms.

The hooks don't change. They deliver context and never read `uses`.

The plugin is in #51, which targets `main`, so this Skill change lands after #51.

## Not decided yet

- Does install add the recommended Extensions in the same plan, or end with the `extension install` command as a next step? One plan means one confirmation. A next step keeps install limited to Framework files.
- Does the use question replace the preset question or only preselect it? Replacing saves a question. Preselecting keeps Custom one key away.
- Are these the right four uses? Research and operations from the README could be uses of their own, or fold into `product` and `organization`.
- Should Decisions ship on their own? Every use wants them, but today they come only with Planning and its task records. They could become a small Extension of their own, or join Essentials.
- Is each row of the table right? The rows are a first guess from the Extension descriptions, not from real use.
- Should agents see `uses`, e.g. through `context`? It could help an agent pick a Template. It also turns the setting into something agents read as context.
- Is `--use` the right flag name? `--for` reads well but already means a file path on `context`.
