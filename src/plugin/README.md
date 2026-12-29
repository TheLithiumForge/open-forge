# Open Forge plugin

This plugin makes Claude Code, Codex, and GitHub Copilot handle the mechanical parts of Open Forge's loader for you. Without it, the agent reads `AGENTS.md`, then the loader, then every entrypoint marked for startup, and it decides by itself when to reload them. With it, the harness's hooks deliver that context at the moments an agent tends to miss: when a session starts, after compaction, when work reaches a file with `applyTo` rules, and when a loaded source changes on disk.

The plugin doesn't hold any Open Forge meaning. Everything it delivers comes from your workspace files through the `open-forge` CLI, so removing it changes nothing about the workspace. It's an accelerant, like the CLI. It never chooses material by relevance, either. That's a job for a separate search tool, which can run its own hook beside this one.

The [harness plugin guide](../docusaurus/docs/plugin/index.md) covers installing and using it, and [What's supported where](../docusaurus/docs/plugin/support.md) compares the three harnesses.

## What you get

- **Startup context.** When a session starts, the startup set arrives with it, whole sources first. What doesn't fit in one message follows as a list of paths to read. The plugin leaves out what the harness loads by itself: the files your `CLAUDE.md` imports in Claude Code, and `AGENTS.md` in Codex and Copilot. A short list follows with the required rules that wait for a matching file.
- **`applyTo` rules when work reaches a file.** When the agent reads or edits a file, the plugin asks the CLI which rules apply and delivers the new ones, once each, labeled with the files they apply to. On-demand sources that also match, such as an untagged scope, are named with their description, not sent. A read usually comes before an edit, so the rules are usually in context before the agent changes the file.
- **Compaction that keeps the right things.** After compaction, the startup set comes back with the sources loaded during the latest prompt. Sources from earlier prompts are released and listed by path, so the agent can reload one if the work returns to it.
- **Compaction summaries that keep the reasoning.** In Claude Code, the plugin tells the summarizer it can drop the text the plugin restores, and to keep which sources the task relied on and why.
- **Change notices.** On each prompt, the plugin tells the agent which loaded sources changed or disappeared since it read them.
- **Stale navigation.** After the agent edits sources, the next prompt reports any generated navigation that `open-forge index` would still change.
- **Subagents.** A subagent gets the startup set and the paths of what the parent loaded for its task.
- **Worktrees.** When a session reaches a second worktree or another project, only the sources that differ arrive. The rest is named in one line.
- **Skills.** `install` previews and applies the recommended Minimal install after you confirm the plan. `context` loads the rules for specific files. `remember` saves an outcome in the right Memory record.

The plugin keeps a small per-session record of what it delivered in the harness's plugin data folder, and prunes records after 14 days. The [session behavior](../../.agents/memory/crystallized/documents/plugin/session-behavior.md) document defines every event, and the [architecture](../../.agents/memory/crystallized/documents/plugin/architecture.md) covers harness support and limits.

## Requirements

- The `open-forge` CLI on your `PATH`, at least as new as the plugin. With 0.9.0-beta.18 or older, `applyTo` patterns mind upper and lower case, and on-demand sources aren't named. The [main README](../../README.md#get-started) covers installing it.
- Node.js 22.18 or later, which runs the hook's TypeScript directly. The npm CLI needs the same version.

## Install

The repository root holds the marketplace, so each harness can add it from GitHub:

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

Start a new session afterward, because the startup context arrives when a session starts. Codex skips plugin hooks until you review and trust them with `/hooks` in an interactive session, and asks again when an update changes them. Until then you get the skills and the ordinary `AGENTS.md` flow.

The [harness plugin guide](../docusaurus/docs/plugin/index.md#check-that-it-works) shows how to check that it works and how to turn it off, and [Troubleshooting](../docusaurus/docs/plugin/troubleshooting.md) covers silent sessions, a missing CLI, and where the session record lives.

## Limits

- Every harness delivers tool-hook context with the tool's result. Rules found through a read arrive before the agent's next step. Rules found through an edit to a file the agent never read arrive just after that edit, and the notice asks the agent to check the edit against them. In one live Codex session, a low-effort agent cited the rule and still didn't fix its edit.
- The workspace's `applyTo` conditions are read once per session, again after the agent edits a source, and again when your next prompt finds that a source the session read has changed. If someone else changes the condition of a rule the session hasn't read yet, it applies from the next of these moments.
- After the CLI fails, tool calls leave it alone for five minutes. Your next prompt tries it again.
- No hook can remove context. Compaction and a clear are the only points where the plugin decides what comes back.

## Layout

```text
.claude-plugin/plugin.json    Claude Code manifest
.codex-plugin/plugin.json     Codex manifest
.github/plugin/plugin.json    GitHub Copilot manifest
package.json                  marks the files as ES modules, whatever a package.json above them says
hooks/                        one registration file per harness, all running hook/hook.ts
harness.ts                    the harnesses and normalized event names
hook/                         entry point, harness input and output, delivery table
json/                         JSON reading shared by hook input, CLI results, and the ledger
context/                      workspace layout, CLI calls, applyTo conditions, source files, natively loaded sources
ledger/                       the per-session record of every workspace, and its storage
events/                       what each event does
notices/                      notice wording and packing within each harness's limit
skills/                       install, context, and remember
```

Run the tests with `npm run test:plugin`. Whole sessions run through the real hook with a stand-in CLI in `hook/__tests__/session-journeys.integration.test.ts`.

## Status

Checked on Windows:

- **Codex:** verified live on 2026-11-22. Sessions received the startup sources, listed the skills, and received an `applyTo` rule after an edit to a matching file. Rules on reads are simulated.
- **Claude Code:** scripted sessions with the real Claude Code 2.1.270 and 2.1.358 behaved as specified on 2026-12-29, including parallel reads, an Explore subagent and a second worktree. The plugin has been in daily use since 2026-12-25.
- **GitHub Copilot:** the hook commands run in PowerShell and Bash, and a simulated session behaves as specified. Copilot documents no plugin folder variable for hooks, so the commands accept `PLUGIN_ROOT`, `COPILOT_PLUGIN_ROOT`, or `CLAUDE_PLUGIN_ROOT`. A live session isn't verified yet.
