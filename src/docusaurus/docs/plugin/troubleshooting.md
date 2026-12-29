---
title: Troubleshooting the harness plugin
sidebar_label: Troubleshooting
description: What to check when the harness plugin delivers nothing, can't find the CLI, or seems slow, and where its session record lives.
---

# Troubleshooting

The [harness plugin](index.md) never stops a session. When something goes wrong, it delivers nothing and the agent carries on with the ordinary `AGENTS.md` flow. So the usual symptom is silence, and these checks find the cause.

## Nothing arrives when a session starts

Check these in order:

1. **A new session.** The startup context arrives when a session starts. A session that was already running when you installed the plugin may not run its hooks until you start another.
2. **An Open Forge workspace.** The plugin looks for the loader in the agent's current folder and the folders above it. It checks the context folder that `mainRoot` names in `.agents/open-forge.json`, then `.agents`. Outside a workspace, it does nothing. If the session starts above your project, e.g. in a folder that holds several repositories, the startup sources arrive when the agent first touches a file in the project.
3. **Codex hook trust.** Codex skips plugin hooks until you trust them in `/hooks`, and asks again after an update changes them. Codex prints a warning at startup when hooks wait for review.
4. **Node.js.** Run `node --version` in the environment your harness uses. The hooks need Node.js 22.18 or later.
5. **GitHub Copilot's plugin folder.** Copilot documents no variable that tells a hook where its plugin is installed. The plugin's commands accept `PLUGIN_ROOT`, `COPILOT_PLUGIN_ROOT`, or `CLAUDE_PLUGIN_ROOT`. When none is set, they do nothing.

To see what the plugin would deliver without a harness, run its hook by hand from the workspace folder. Use the plugin's installed folder, or `src/plugin` in a clone of the Open Forge repository:

```sh
echo '{"session_id":"check","cwd":"."}' | node <plugin folder>/hook/hook.ts claude session-start
```

It prints the hook output Claude Code would receive, with the startup sources in `additionalContext`. Empty output means the folder isn't a workspace or the hook failed before it could answer.

## The CLI is missing

When the plugin can't run `open-forge`, the session starts with one line instead of the startup sources. It says that the CLI is missing or failed, and that `open-forge --version` shows which. The agent can still follow `AGENTS.md` by hand. Other events deliver nothing until the CLI works.

Install the CLI as the [installation guide](../getting-started/installation.md) describes, and check it with `open-forge --version`. The harness needs to see it on its `PATH`. A harness started from a desktop app or an editor may keep the `PATH` it started with, so restart it after you install the CLI.

After a failed run, tool calls leave the CLI alone for five minutes, so a broken CLI doesn't slow every step down. Your next prompt tries it again at once. Once the CLI works, the next tool call in the same session delivers the startup set that the session start couldn't.

## A source is missing from what arrives

The plugin reads a source only when its real path stays inside the workspace, as the CLI does. A source that a symbolic link or junction resolves to a place outside the workspace counts as missing. The plugin never delivers it, and the next prompt reports it as gone if it was loaded. Move the file into the workspace, or point the link at a place inside it.

## No on-demand pointers arrive

Run `open-forge context --for <file>` with the path the agent read or edited. To check the same scope, include the source IDs of any additional catalogues the agent read or received as rules before `--for`. The CLI lists on-demand matches after the loaded sources.

If the source is missing, check that its catalogue is in scope and that the file matches the `applyTo` conditions on the source and its parents. If the CLI lists the source, check whether the session already loaded or listed it. The plugin also skips a pointer if it already named that source for the same file.

## The first rule check is slow

The first time a session checks a file for `applyTo` rules, the plugin runs `open-forge find` once to read the workspace's conditions. In the Open Forge repository that first check took about 2.6 seconds. Later reads that no unloaded rule could match need no CLI run and took about 170 milliseconds. The conditions are read again only after the agent edits a source.

Each CLI run stops after 20 seconds, and all runs in one hook share 25 seconds, within the harnesses' 30-second hook limit. When time runs out, that event delivers nothing. A read or edit after your next prompt, or after five minutes, asks again.

## The session record

The plugin keeps one small JSON record per session in the harness's plugin data folder, in a `sessions` subfolder. It lists what the plugin delivered, so the same source isn't sent twice:

| Harness        | Folder                                                                               |
| -------------- | ------------------------------------------------------------------------------------ |
| Claude Code    | `~/.claude/plugins/data/open-forge-open-forge/sessions/`, removed when you uninstall |
| Codex          | `sessions/` in the folder Codex gives the plugin as `PLUGIN_DATA`                    |
| GitHub Copilot | `sessions/` in the folder Copilot gives the plugin as `PLUGIN_DATA`                  |

Each file is named after the session ID and covers every workspace the session reached. A subagent's record adds its agent ID. The plugin removes records untouched for 14 days. After an update changes the record's format, a running session starts a new record, and the next tool call may deliver the startup set again.

The record holds no workspace meaning, so it's always safe to delete. The session it belongs to may then get a duplicate or missing notice. When the harness gives the plugin no data folder, the plugin delivers startup context and skips everything that depends on the record: rule checks, change notices, and the list of released sources after compaction.
