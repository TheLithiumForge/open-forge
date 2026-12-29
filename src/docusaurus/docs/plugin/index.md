---
title: Harness plugin
description: An optional plugin for Claude Code, Codex and GitHub Copilot that hands your agent the right Open Forge rules at the right moment.
---

import Tabs from "@theme/Tabs"
import TabItem from "@theme/TabItem"

# Harness plugin

The plugin hands your agent the right rules at the moment they matter, so it doesn't have to remember to look them up.

E.g. your agent opens `src/export/csv.ts`, and the export rule arrives with the file. When a session starts, the startup rules are already there. After a long session is compacted, they come back.

Open Forge works without the plugin. Your agent then follows `AGENTS.md`, reads the startup files and decides by itself when to read a rule again. The plugin takes over that mechanical part through the hooks that Claude Code, Codex and GitHub Copilot offer. Everything it delivers comes from your files through the `open-forge` CLI, so you can turn it off at any time without changing your workspace.

## Requirements

You need these:

- The [`open-forge` CLI](../getting-started/installation.md) on the `PATH` that your agent tool sees, at least as new as the plugin. Check it with `open-forge --version`. With 0.9.0-beta.18 or older the plugin still works, but `applyTo` patterns mind upper and lower case, and the agent doesn't hear about matching on-demand sources.
- Node.js 22.18 or later on the same `PATH`. Check it with `node --version`.
- A project with Open Forge installed. Outside one the plugin does nothing, so you can leave it on everywhere.

## Install

Add the marketplace once, then install the plugin. Start a new session afterwards:

<Tabs groupId="harness">
<TabItem value="claude" label="Claude Code" default>

```sh
claude plugin marketplace add TheLithiumForge/open-forge
claude plugin install open-forge@open-forge
```

Inside a session, `/plugin marketplace add TheLithiumForge/open-forge` and `/plugin install open-forge@open-forge` do the same.

</TabItem>
<TabItem value="codex" label="Codex">

```sh
codex plugin marketplace add TheLithiumForge/open-forge
codex plugin add open-forge@open-forge
```

Codex skips plugin hooks until you trust them. Open `/hooks` in a session, review the Open Forge hooks and trust them. An update that changes the hooks asks again. Until then you get the plugin's skills and the normal `AGENTS.md` flow.

</TabItem>
<TabItem value="copilot" label="GitHub Copilot CLI">

```sh
copilot plugin marketplace add TheLithiumForge/open-forge
copilot plugin install open-forge@open-forge
```

Inside a session, `/plugin marketplace add` and `/plugin install` do the same.

</TabItem>
</Tabs>

## Check that it works

Start a new session in your project and ask:

> Which Open Forge files did you receive when this session started? Don't open any file.

With the plugin working, the agent names the startup files, because their text came with the first message. If it can't, see [Troubleshooting](troubleshooting.md).

## See a rule arrive

Take a rule with `applyTo`, such as the one in [Rules that follow your files](../getting-started/rules-for-files.md), and ask your agent about a file it covers. The rule comes with the file:

```text
These Open Forge sources apply to the working files named beside them through their applyTo conditions. Follow them when you change or review these files.
- .agents/directives/exports.md applies to src/export/csv.ts, src/export/json.ts

=== .agents/directives/exports.md ===
...
```

The agent opened two files at once here, and the rule came once, labeled with both. It won't come again in this session unless it changes.

Then open the same project in a second Git worktree. The rules are the same there, so the agent gets one line instead of all of them again:

```text
The work reached the Open Forge workspace at /work/shop-feature. Its startup context has the same text as the one this session already read, so it applies there too and isn't repeated.
```

If one rule is different in that worktree, only that rule arrives.

## Share it with your team

In Claude Code, you can turn the plugin on for everyone who works in a repository:

```sh
claude plugin marketplace add TheLithiumForge/open-forge --scope project
claude plugin install open-forge@open-forge --scope project
```

This writes to `.claude/settings.json`. Commit that file. Each teammate then runs the second command once, because the setting turns the plugin on but doesn't download it.

## What you get

The plugin does this for your agent:

- **Startup rules.** They arrive when a session starts, whole files first. In a large workspace, the ones that don't fit in one message follow as a list the agent reads next. Another short list names the rules that wait for a matching file.
- **Rules for the file at hand.** When the agent reads or edits a file, the rules with a matching `applyTo` arrive, once each. A source that matches but is on demand is only named, with its description.
- **Changes.** The agent hears when a rule it read has changed or was deleted, so it doesn't follow an old version.
- **Navigation.** After the agent edits your Open Forge files, it hears which `Entries` lists `open-forge index` would still update.
- **Compaction.** In Claude Code and Codex, the startup rules and the sources of your latest prompt come back after a compaction. Older sources are listed by path.
- **Subagents.** In Claude Code and Copilot, a subagent gets the startup rules and the paths of what its parent loaded. Claude Code starts its Explore and Plan agents without your `CLAUDE.md`, so the plugin gives them those files too.
- **Other workspaces.** In a second worktree, or a project inside your project, the agent gets the rules of the place where the file lies, and only what it hasn't read yet.
- **Skills.** `install` sets up Open Forge after you confirm the plan. `context` loads the rules for files you name. `remember` saves an outcome in the right Memory record. The agent uses them when a request fits, and you can ask for one by name, such as `open-forge:install`.

[What's supported where](support.md) compares the three tools.

## Keep context small

The plugin sends nothing twice. It leaves out what your tool loads by itself, such as the files your `CLAUDE.md` imports. It counts a rule as read only when the agent got all of it, so opening the first lines of a rule doesn't hide the rest.

To know what it sent, it keeps a small record for each session in the tool's plugin data folder. It never holds rules of its own, and you can delete it at any time. [Troubleshooting](troubleshooting.md#the-session-record) says where it is.

## Turn it off

Your workspace stays as it is. The change applies from the next session:

<Tabs groupId="harness">
<TabItem value="claude" label="Claude Code" default>

```sh
claude plugin disable open-forge@open-forge     # turn it off
claude plugin uninstall open-forge@open-forge   # remove it
claude plugin marketplace remove open-forge     # remove the marketplace too
```

</TabItem>
<TabItem value="codex" label="Codex">

Press Space on the plugin in `/plugins` to turn it off, or turn off only its hooks in `/hooks`. To remove it:

```sh
codex plugin remove open-forge@open-forge
codex plugin marketplace remove open-forge
```

</TabItem>
<TabItem value="copilot" label="GitHub Copilot CLI">

```sh
copilot plugin disable open-forge     # turn it off
copilot plugin uninstall open-forge   # remove it
```

</TabItem>
</Tabs>

## Limits

Know these before you rely on it:

- **Rules from an edit arrive after that edit.** No tool lets a hook add text before a tool runs. When the agent reads a file first, the rules are there before it changes anything. When it edits a file it never opened, they come with the edit's result and ask the agent to check its edit.
- **Hooks add text, they can't remove it.** An outdated rule stays in the conversation until compaction. The plugin can only say that it's outdated.
- **Your changes count from the next prompt.** If you change a rule while the agent works, it hears about it with your next prompt. If you change the `applyTo` pattern of a rule it hasn't read yet, that counts after the agent edits an Open Forge file, or in the next session.
- **It never blocks the agent.** It doesn't stop a tool call, a prompt or the end of a turn.
- **It doesn't search.** It delivers what your tags and patterns say. Finding material that might be relevant is a job for a search tool, which can run beside it.
- **It writes no rule files for your tool.** It never creates files such as `.claude/rules/*.md` or `.github/instructions/*.instructions.md`, so your workspace stays the same for every tool.
