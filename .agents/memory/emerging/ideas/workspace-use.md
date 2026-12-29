---
open-forge:
  description: Ask at install what a workspace is for, so the answer picks the preset and recommends the Extensions and tools that fit that kind of work
  tags: [Memory, Idea, Emerging, Contextual, Candidate, CLI, Install, Extension, Tool, Plugin, Onboarding]
---

# Workspace use

Workspace use is a proposed install question that asks what you'll use Open Forge for, then picks the defaults that fit that kind of work.

Today every fresh install starts from the same place. The wizard offers Minimal, Essentials, Full Core and Custom, and recommends Minimal. An unattended install without a preset uses Full Core. Extensions and the `tool` commands from #42 are separate, so you have to know about them. The README says the same structure fits research, design, operations and a personal knowledge vault, but a team writing a handbook gets the same choices as a code repository and hears nothing about the Extensions that fit it. E.g. a code repository never hears about `open-forge tool install` for code search, and a product team never hears about Project Documents or Flows and Scenarios.

Status: idea, draft for discussion. Nothing is built. The [smaller first step](#smaller-first-step) comes before any of it.

## Smaller first step

Most of the benefit needs no new question, setting or flag:

- The documentation site has a guide, Choose your setup, that starts from what you want your agent to do and names the preset, the folder and the Extensions for it.
- When an interactive install finishes, one line could point to `open-forge extension install`, which already has a picker.
- The plugin's `install` Skill can ask in chat what the workspace is for and pass the normal `--preset` and Extension IDs. That also tests the four uses with real people.

If people still don't find the package that fits their work after that, it's the evidence for the question below.

## The question

A fresh interactive install asks one question before the preset question.

Illustrative:

```text
What will you use Open Forge for here? Choose one or more.
  [ ] Code           A software project: source, tests and releases
  [ ] Product        Specs, designs, research and plans for a product
  [ ] Organization   How a team or company works: processes, policies and onboarding
  [ ] Personal       Your notes, writing or knowledge vault
  [ ] Something else
```

The answer is a starting point. It suggests a preset and adds recommended rows to the plan. No use is ticked in advance, because pressing Enter shouldn't bring more than the recommended Minimal. You still see and confirm every change in the plan, as today. E.g. choosing Code and Product preselects Essentials and adds Development Toolkit and Collaboration to the plan, each one removable.

## Defaults per use

Each use maps to a preset, the Extensions it recommends and a next step. The folders matter as much as the preset. Extension files for a folder that's left out are skipped, and Essentials leaves out Templates, Guidance and Maps. Tested on 2026-12-29: with Essentials alone, Core Templates, Collaboration and Flows and Scenarios install no files, and Planning arrives without its starters. With Templates added, every Extension is complete except for one Guidance file of Collaboration. Presets can't express "Essentials plus Templates" today, so this needs an answer first:

| Use            | Preset                            | Recommended Extensions                                          | After install                                                              |
| -------------- | --------------------------------- | --------------------------------------------------------------- | -------------------------------------------------------------------------- |
| `code`         | Essentials + Templates            | Development Toolkit                                             | Suggests `open-forge tool list`, which shows CodeGraph and Codebase Memory |
| `product`      | Essentials + Templates + Guidance | Project Documents, Planning, Flows and Scenarios, Collaboration | Nothing more                                                               |
| `organization` | Full Core                         | Planning, Collaboration, Observations and Handoffs              | Nothing more                                                               |
| `personal`     | Essentials + Templates            | Planning, Core Templates                                        | Nothing more                                                               |
| Something else | Minimal                           | None                                                            | Nothing more                                                               |

The reason for each row:

- `code` - Development Toolkit already covers implementing, investigating and reviewing, and code search only helps in a codebase.
- `product` - specs, user journeys, plans and decisions are what these four Extensions are for. Code search adds nothing here.
- `organization` - Full Core adds Guidance, Maps, Templates and Archived Memory, which a shared handbook uses for advice, where things live, shared forms and past records. It also keeps Working Memory in Git, so the team sees active work.
- `personal` - Core Templates gives starting files for new notes, once the Templates folder is there.
- Something else - the recommended start of today's wizard.

Every use except Something else recommends Planning, because Planning ships Decisions. A Decision records what was chosen, why and where it applies, and every kind of work makes choices worth keeping: an architecture choice in code, a scope cut in a product, a policy in an organization, a move or a purchase in personal notes. `code` gets Planning through Development Toolkit. Planning also brings Ideas, Analysis, Checkpoints and the Task, Plan and Backlog Templates, and it pulls in Workflow Support.

Several uses combine, and their folders and Extensions add up. `extension install` already pulls in their dependencies. How Working Memory is shared never follows from a use. Essentials keeps new notes in it out of Git and Full Core doesn't, so a rule such as "the larger preset wins" would make private notes show up in `git status` when someone adds `organization` later. That change needs its own question.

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

Without `--use`, unattended install behaves as today. It uses Full Core, recommends nothing and writes no `uses`. A `--preset` given with `--use` wins over the use's preset, and the recommended Extensions still apply.

## Plugin

The plugin's `install` Skill asks the same question in chat before its preview, then passes the answer to the CLI:

1. Ask "What will you use Open Forge for here?" with the four uses.
2. Preview with `open-forge install --use <answers> --dry-run` and summarize the plan.
3. Apply with `--automatic` after the user confirms.

The hooks don't change. They deliver context and never read `uses`.

The plugin is in #51, which targets `main`, so this Skill change lands after #51.

## Changing the answer

These rules come before a build:

- Dropping a use removes no Extension. The plan can offer it.
- An Extension that someone removed isn't recommended again.
- An existing custom setup isn't replaced by a preset. Configure starts from Custom for that reason.
- An installed workspace needs `--configure` with `--use`, as it does with `--preset`.

## Not decided yet

- Does install add the recommended Extensions in the same plan, or end with the `extension install` command as a next step? One plan means one confirmation. A next step keeps install limited to Framework files.
- Does the use question replace the preset question or only preselect it? Replacing saves a question. Preselecting keeps Custom one key away.
- Are these the right four uses? Research and operations from the README could be uses of their own, or fold into `product` and `organization`.
- Should Decisions ship on their own? Every use wants them, but today they come only with Planning and its task records. They could become a small Extension of their own, or join Essentials.
- Is each row of the table right? The rows are a first guess from the Extension descriptions, not from real use.
- Should agents see `uses`, e.g. through `context`? It could help an agent pick a Template. It also turns the setting into something agents read as context.
- Is `--use` the right flag name? `--for` reads well but already means a file path on `context`.
