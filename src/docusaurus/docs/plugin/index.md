---
title: Harness plugin
description: An optional plugin that uses Claude Code, Codex, and GitHub Copilot hooks to deliver Open Forge context at the right moments.
---

# Harness plugin

Without the plugin, your agent reads `AGENTS.md`, follows it to the loader, reads every startup entrypoint, and decides by itself when to read a rule again. That works, and it's still the default. The plugin does the mechanical parts of that loop for you, through the hooks Claude Code, Codex, and GitHub Copilot already offer. Context arrives at the moments an agent tends to miss: when a session starts, after compaction, when work reaches a file with `applyTo` rules, and when a source it read changes on disk.

The plugin holds no Open Forge meaning. Everything it delivers comes from your workspace files through the `open-forge` CLI, so removing it changes nothing about the workspace. Like the CLI, it speeds the work up without being required.

## Requirements

- The [`open-forge` CLI](../getting-started/installation.md) on the `PATH` that your harness sees, at least as new as the plugin. Check it with `open-forge --version`. With 0.9.0-beta.18 or older the plugin still works, but `applyTo` patterns mind upper and lower case, and the agent doesn't hear about matching on-demand sources.
- Node.js 22.18 or later on the same `PATH`. The hooks use `node` to run TypeScript directly. Check it with `node --version`.
- An Open Forge workspace. The plugin looks for the loader at or above the agent's current folder, in `.agents` or in the [context folder](../getting-started/installation.md#choose-the-context-folder) you chose. Outside a workspace it does nothing, so it's safe to leave on for every project.

## Install

The Open Forge repository is also a plugin marketplace. Each harness adds the marketplace once and then installs the `open-forge` plugin from it. Start a new session afterward, because the startup context arrives when a session starts.

### Claude Code

Run these in a Claude Code session:

```text
/plugin marketplace add TheLithiumForge/open-forge
/plugin install open-forge@open-forge
```

The same commands work from your shell as `claude plugin marketplace add TheLithiumForge/open-forge` and `claude plugin install open-forge@open-forge`.

### Codex

```sh
codex plugin marketplace add TheLithiumForge/open-forge
codex plugin add open-forge@open-forge
```

You can also install it from the `/plugins` browser in a Codex session. Codex skips plugin hooks until you trust them. Open `/hooks` in an interactive session, review the Open Forge hooks, and trust them. Codex records that trust against the hook's content, so a plugin update that changes the hooks asks for a new review. Until you trust them, you get the plugin's skills and the ordinary `AGENTS.md` flow.

### GitHub Copilot CLI

```sh
copilot plugin marketplace add TheLithiumForge/open-forge
copilot plugin install open-forge@open-forge
```

Inside a Copilot session, `/plugin marketplace add` and `/plugin install` do the same.

## Check that it works

Start a new session in an Open Forge workspace and ask the agent which Open Forge sources it received when the session started. With the plugin working, it names the startup sources without opening them, because their text came with the first message. In Claude Code and Codex, `/hooks` also lists the plugin's hooks.

Then ask the agent to read a file that an `applyTo` rule covers. The rule arrives with the read's result, once.

If nothing arrives, see [Troubleshooting](troubleshooting.md).

## Turn it off or uninstall

Turning the plugin off leaves your workspace as it is. The agent goes back to following `AGENTS.md` by itself.

| Harness            | Turn off                                                                        | Uninstall                                       |
| ------------------ | ------------------------------------------------------------------------------- | ----------------------------------------------- |
| Claude Code        | `claude plugin disable open-forge@open-forge`                                   | `claude plugin uninstall open-forge@open-forge` |
| Codex              | Press Space on the plugin in `/plugins`, or turn off only its hooks in `/hooks` | `codex plugin remove open-forge@open-forge`     |
| GitHub Copilot CLI | `copilot plugin disable open-forge`                                             | `copilot plugin uninstall open-forge`           |

The change applies from the next session. To remove the marketplace too, run `claude plugin marketplace remove open-forge` or `codex plugin marketplace remove open-forge`.

## What you get

- **Startup context.** The startup set arrives when a session starts, whole files first. In a large workspace, the ones that don't fit in one message follow as a list the agent reads next. The plugin leaves out what the harness loads by itself. A short list follows it with the required rules that wait for a matching file, so the agent knows to read one before it changes such a file, even without a tool call.
- **`applyTo` rules when work reaches a file.** When the agent reads or edits a file, the plugin asks the CLI which rules apply and delivers the new ones once, each labeled with the files it applies to. Editing a source counts too, so a rule for `**/*.md` reaches an agent that edits workspace Markdown. When an on-demand source, such as an untagged scope, also matches the file, the plugin names it with its description instead of sending it, and the agent reads it when the change needs it. A read usually comes before an edit, so the rules are usually in context before the agent changes anything.
- **Change notices.** The agent hears which sources it read have changed or been deleted since, so it doesn't keep following an old version.
- **Stale navigation.** After the agent edits sources, the plugin reports generated `Entries` that `open-forge index` would still change.
- **Compaction that keeps the right things.** In Claude Code and Codex, after compaction, the startup set comes back with the sources from the latest prompt. Older sources are listed by path, so the agent can read one again if the work returns to it.
- **Subagents.** In Claude Code and Copilot, a subagent gets the startup set and the paths of what its parent loaded. Claude Code starts its Explore and Plan agents without your `CLAUDE.md`, so the plugin gives them those files too.
- **Worktrees and other projects.** When the work moves to a second worktree, the plugin compares its rules with what the session has already read. If they're the same, you get one line. If one rule is different there, only that rule arrives.
- **Skills.** `install` previews and applies the recommended Minimal install after you confirm the plan. `context` loads the rules for specific files. `remember` saves an outcome in the right Memory record. The agent uses a skill when a request fits it, and you can also ask for one by its full name, such as `open-forge:install`.

Each harness supports these to a different degree. [What's supported where](support.md) compares them.

## How it keeps context small

The plugin tries not to deliver anything twice:

- It never delivers files the harness already loaded, such as the files your `CLAUDE.md` imports.
- It delivers each `applyTo` rule once per session, however many matching files the agent touches. Files read at the same time count together.
- It compares text across worktrees, so a rule the session read in one worktree isn't sent again in the next.
- It reads the workspace's `applyTo` conditions once per session. A file that no unloaded rule could match costs no CLI run.
- It names each on-demand source by path, with its description, once per source and file until compaction or a clear. It never sends the source's text.
- When sources don't all fit in one hook message, the rest are named by path for the agent to read. A named source isn't sent again unless it changes or compaction removes it.
- Compaction is the one point where context is dropped, so that's where the plugin decides what comes back.

It keeps a small record of what it delivered for each session in the harness's plugin data folder. That record never holds workspace meaning, and the plugin removes records untouched for 14 days. [Troubleshooting](troubleshooting.md#the-session-record) says where it lives and when to delete it.

## Limits

- **Hooks add context, they can't remove it.** An outdated source stays in the conversation until compaction. The plugin can only tell the agent it's outdated.
- **Rules from an edit arrive after that edit.** Every harness delivers hook context with a tool's result. When the agent edits a file it never read, the rules come with the edit's result, and the agent has to check its edit against them. In one Codex session, a low-effort agent cited the rule and still didn't fix its edit.
- **It never blocks the agent.** It doesn't stop a tool call, a prompt, or the end of a turn.
- **It doesn't choose by relevance.** The plugin delivers what loading tags, `applyTo` conditions, and the files themselves determine. Finding material that might be relevant to a prompt is a separate search tool's job, and such a tool can run its own hook beside this one. On-demand pointers are `applyTo` matches the CLI reports, not ranked suggestions.
- **It doesn't write harness rule files.** The plugin never generates files such as `.github/instructions/*.instructions.md` or `.claude/rules/*.md`. Your workspace stays the same for every harness, and the hooks are the only way the plugin delivers rules.
- **Edits outside the session aren't picked up at once.** If you change a rule the session has read, the plugin uses the new version from your next prompt. If you change the `applyTo` condition of a rule the session hasn't read yet, it counts after the agent edits a source, or in the next session.
