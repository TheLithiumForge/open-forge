---
title: What's supported where
sidebar_label: Support by harness
description: Which harness plugin features work in Claude Code, Codex, and GitHub Copilot, and when each one's context reaches the agent.
---

# What's supported where

The [harness plugin](index.md) runs the same behavior in Claude Code, Codex, and GitHub Copilot. The difference is which hooks each harness offers and which of them pass added context to the model. When a hook's context would be ignored, the plugin keeps the notice and delivers it at the next hook that passes context, so a feature can still work with a delay.

## Features

| Feature                                  | Claude Code                          | Codex                           | GitHub Copilot                                                                    |
| ---------------------------------------- | ------------------------------------ | ------------------------------- | --------------------------------------------------------------------------------- |
| Startup context when a session starts    | Yes                                  | Yes                             | Yes                                                                               |
| Required rules listed at startup         | Yes                                  | Yes                             | Yes                                                                               |
| Leaves out what the harness loads itself | Files `CLAUDE.md` imports            | `AGENTS.md`                     | `AGENTS.md`                                                                       |
| `applyTo` rules when a file is read      | With the read's result               | With the shell command's result | With the read's result                                                            |
| `applyTo` rules when a file is edited    | With the edit's result               | With the patch's result         | With the edit's result                                                            |
| On-demand pointers                       | With the `applyTo` rules             | With the `applyTo` rules        | With the `applyTo` rules                                                          |
| Notices about changed or deleted sources | On each prompt                       | On each prompt                  | At the next tool call                                                             |
| Stale navigation after source edits      | On the next prompt                   | On the next prompt              | At the first tool call after the next prompt                                      |
| Context restored after compaction        | Yes                                  | Yes, not checked live           | Not yet                                                                           |
| Instructions for the compaction summary  | Yes                                  | Not yet                         | Not yet                                                                           |
| Subagents                                | Startup set and the parent's sources | Not yet                         | Startup set and the parent's sources, except the built-in `general-purpose` agent |
| Skills                                   | Yes                                  | Yes                             | Yes                                                                               |
| Checked in the real harness              | Yes                                  | Yes                             | Not yet                                                                           |

"Not yet" means the plugin doesn't register that hook for the harness, because nobody has verified how the harness handles its output. Codex restores context after compaction through the same session-start hook as a new session, which its documentation runs with source `compact`. The live Codex session covered startup context, skills, and rules on edits. In Claude Code, scripted sessions covered startup context, rules for files read together, an Explore subagent, and a second worktree. The other rows come from documentation and from simulated sessions through the real hook and CLI.

## How each harness reads and edits files

The plugin learns which files the agent touched from the tool call:

- **Claude Code:** `Read` for reads. `Edit`, `Write`, `MultiEdit`, and `NotebookEdit` for edits. Files named in `Bash` and `PowerShell` commands count as reads.
- **Codex:** no separate read tool, so files named in shell commands count as reads. `apply_patch` edits every file its patch adds, updates, deletes, or moves.
- **GitHub Copilot:** `view`, and `str_replace_editor` with its `view` command, for reads. `edit`, `create`, `apply_patch`, and the other `str_replace_editor` commands for edits. Files named in `bash` and `powershell` commands count as reads.

Claude Code reports all tool calls of one step together. If the agent reads five TypeScript files at once, the TypeScript rule arrives once, labeled with all five.

A file named in a shell command counts only when it exists in the workspace. Words with glob or variable characters, such as `src/*.cs`, are skipped. An Open Forge source counts as read only when the agent saw all of it. If a read fails, or covers only the first lines, the plugin still delivers the source when a file needs it.

## When context reaches the agent

No harness shows a hook's context to the model before the tool runs. It always arrives with the tool's result. That's why rules found through a read land before the agent's next step, while rules found through an edit land just after it.

Each harness also keeps only part of a long hook message:

| Harness        | Kept per hook message                                  |
| -------------- | ------------------------------------------------------ |
| Claude Code    | 10,000 characters                                      |
| Codex          | 8,000 tokens, set by the plugin's hook registration    |
| GitHub Copilot | 10 KB for tool results, not documented for other hooks |

The plugin packs whole sources in loading order until the limit. The sources that don't fit follow as a list of paths for the agent to read.

## Harness setup notes

- **Codex** runs plugin hooks only after you trust them with `/hooks`. It passes context from prompt and pre-tool hooks. A live Codex 0.164.0 session on 2026-11-22 ignored context from post-tool hooks, so the plugin checks rules before a tool runs and the result carries them. [Codex's current documentation](https://developers.openai.com/codex/hooks) says post-tool context and subagent-start context both reach the model. The plugin keeps the pre-tool check, and leaves Codex subagents out, until a live session on a current version confirms that.
- **GitHub Copilot** treats a failing pre-tool hook as a denial of the tool call, so the plugin never registers one there. It ignores context from prompt hooks, so prompt notices wait for the next tool call.
- **Claude Code** passes context from every hook the plugin registers. Its pre-compaction hook steers the summary, so the summary keeps which sources the task relied on rather than their text.
