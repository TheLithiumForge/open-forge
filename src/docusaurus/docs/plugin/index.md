---
title: Harness plugin
description: An optional plugin that uses Claude Code, Codex, and GitHub Copilot hooks to deliver Open Forge context at the right moments.
---

# Harness plugin

Without the plugin, your agent reads `AGENTS.md`, follows it to the loader, reads every startup entrypoint, and decides by itself when to read a rule again. That works, and it's still the default. The plugin does the mechanical parts of that loop for you, through the hooks Claude Code, Codex, and GitHub Copilot already offer. Context arrives at the moments an agent tends to miss: when a session starts, after compaction, when work reaches a file with `applyTo` rules, and when a source it read changes on disk.

The plugin holds no Open Forge meaning. Everything it delivers comes from your workspace files through the `open-forge` CLI, so removing it changes nothing about the workspace. Like the CLI, it speeds the work up without being required.

## Install

You need the [`open-forge` CLI](../getting-started/installation.md) on your `PATH` and Node.js 22.18 or later. The Open Forge repository is also a plugin marketplace, so each harness can add it from GitHub:

```sh
# Claude Code
/plugin marketplace add TheLithiumForge/open-forge
/plugin install open-forge@open-forge

# Codex
codex plugin marketplace add TheLithiumForge/open-forge
codex plugin add open-forge@open-forge

# GitHub Copilot CLI
copilot plugin marketplace add TheLithiumForge/open-forge
copilot plugin install open-forge@open-forge
```

Codex skips plugin hooks until you review and trust them with `/hooks` in an interactive session. Until then you get the plugin's skills and the ordinary `AGENTS.md` flow.

The plugin does nothing outside a folder with `.agents/loader.md`, so it's safe to leave on for every project.

## What you get

- **Startup context.** The startup set arrives already read when a session starts. The plugin leaves out what the harness loads by itself.
- **`applyTo` rules when work reaches a file.** When the agent reads or edits a file, the plugin asks the CLI which rules apply and delivers the new ones once. A read usually comes before an edit, so the rules are usually in context before the agent changes anything.
- **Change notices.** The agent hears which sources it read have changed or been deleted since, so it doesn't keep following an old version.
- **Stale navigation.** After the agent edits sources, the plugin reports generated `Entries` that `open-forge index` would still change.
- **Compaction that keeps the right things.** After compaction, the startup set comes back with the sources from the latest prompt. Older sources are listed by path, so the agent can read one again if the work returns to it.
- **Subagents.** A subagent gets the startup set and the paths of what its parent loaded.
- **Skills.** `install` previews and applies an Essentials install after you confirm the plan. `context` loads the rules for specific files. `remember` saves an outcome in the right Memory record.

Each harness supports these to a different degree. [What's supported where](support.md) compares them.

## How it keeps context small

The plugin tries not to deliver anything twice:

- It never delivers files the harness already loaded, such as the files your `CLAUDE.md` imports.
- It delivers each `applyTo` rule once per session, however many matching files the agent touches.
- It reads the workspace's `applyTo` conditions once per session. A file that no unloaded rule could match costs no CLI run.
- Compaction is the one point where context is dropped, so that's where the plugin decides what comes back.

It keeps a small record of what it delivered for each session in the harness's plugin data folder. That record never holds workspace meaning, and the plugin removes records untouched for 14 days.

## Limits

- **Hooks add context, they can't remove it.** An outdated source stays in the conversation until compaction. The plugin can only tell the agent it's outdated.
- **Rules from an edit arrive after that edit.** Every harness delivers hook context with a tool's result. When the agent edits a file it never read, the rules come with the edit's result, and the agent has to check its edit against them. In one Codex session, a low-effort agent cited the rule and still didn't fix its edit.
- **It never blocks the agent.** It doesn't stop a tool call, a prompt, or the end of a turn.
- **It doesn't choose by relevance.** The plugin delivers what loading tags, `applyTo` conditions, and the files themselves determine. Finding material that might be relevant to a prompt is a separate search tool's job, and such a tool can run its own hook beside this one.
- **Edits outside the session aren't picked up at once.** If someone else changes an `applyTo` condition during a session, the plugin uses the new condition after the agent edits a source or when the next session starts.
