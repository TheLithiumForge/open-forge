---
open-forge:
  description: How Open Forge could ship as a plugin for Claude Code, Codex, GitHub Copilot, and OpenCode, what each plugin system allows, and which pieces would help without moving meaning out of workspace files
  responsibility: Preserve the November 2026 harness plugin research, the recommended shape, its risks, and the open decisions without accepting a distribution or Framework change
  tags: [Memory, Analysis, Contextual, Candidate, Distribution, Plugin, Claude, Codex, Copilot, OpenCode, Hook, Skill, CLI, Loading, Interoperability]
---

# Open Forge As A Harness Plugin

Status: research from 2026-11-22 on `main` at `a00095679`, kept as the reasoning behind the plugin. The plugin facts come from the harness documentation listed under [Sources](#sources), read the same day. The maintainer then accepted the [harness plugin boundary](../../crystallized/decisions/product/harness-plugin-boundary.md), and the [plugin documents](../../crystallized/documents/plugin/_plugin.md) define what was built. Where this record and those documents differ, the documents are current. In particular, live testing showed that no harness delivers tool-hook context before the tool runs.

## Question

Could Open Forge also ship as a plugin for Claude Code, Codex, GitHub Copilot, and OpenCode, and what would a plugin add that `AGENTS.md`, the `CLAUDE.md` bridge, `.agents/skills`, and the CLI don't already provide?

## Current Conclusion

Yes, as an optional accelerator beside the workspace files, never as a second place where Open Forge meaning lives. The workspace must keep working the same with the plugin removed. That keeps the plugin inside the [Vision](../../crystallized/documents/vision.md) non-goal against a provider-specific runtime and the [principle](../../crystallized/documents/principles.md) that meaning stays in readable files.

The real gain isn't distribution. It's hooks. Today every loading rule depends on the agent choosing to follow the loader. Hooks can do the mechanical parts at the right moment: inject startup context, refresh #KeepInMind sources after compaction, and load `applyTo` rules when work reaches a matching file. Those are exactly the places where adherence is weakest and the CLI already computes the answer.

All four harnesses can do some of this. They split into two families:

- **Claude Code, Codex, and Copilot** share one plugin layout. Codex and Copilot both read `.claude-plugin/plugin.json` and `.claude-plugin/marketplace.json`. One plugin folder in this repository can serve all three, with a small adapter per harness where hook input and output shapes differ.
- **OpenCode** plugins are TypeScript or JavaScript modules loaded from npm, Git, or a local folder. They have no marketplace. The existing npm package could export the OpenCode plugin.

Recommended shape: keep the CLI harness-neutral, put the per-harness adapters in the plugin, and build in three steps (see [Phases](#phases)). Claude Code and OpenCode can carry the full set. Copilot can carry nearly all of it. Codex gets skills first and hooks only where its trust model allows them.

## What Open Forge Reaches Today

- `AGENTS.md` and the `CLAUDE.md` bridge, which imports `AGENTS.md` and the loader. OpenCode reads `AGENTS.md` and falls back to `CLAUDE.md`.
- Native Skills under `.agents/skills/`, which Codex, Copilot, and OpenCode all read natively
- The optional CLI, installed through npm or a native release, which agents call through the shell
- Harness-specific agents and hooks stay outside Open Forge. The README points to APM for defining them once.

Nothing runs automatically. The agent reads, selects, and refreshes context by itself.

## What The Plugin Systems Allow

| Capability             | Claude Code                                                                            | Codex                                                                                    | GitHub Copilot                                                                                                        | OpenCode                                                                                            |
| ---------------------- | -------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| Surfaces               | CLI, desktop, IDE extensions                                                           | CLI, desktop app                                                                         | CLI, VS Code, Copilot app, cloud agent                                                                                | CLI and TUI                                                                                         |
| Plugin form            | Folder with `.claude-plugin/plugin.json`                                               | Folder with root `plugin.json` or `.codex-plugin/plugin.json`. Accepts Claude manifests. | Folder with root `plugin.json` (Agent Plugins 1.0), or `.plugin/`, `.github/plugin/`, or `.claude-plugin/plugin.json` | TS or JS module exporting `Plugin.define` with `setup(ctx)`                                         |
| Distribution           | `.claude-plugin/marketplace.json` with GitHub, Git, npm, archive, and path sources     | `.agents/plugins/marketplace.json`, also `.claude-plugin/marketplace.json`               | `marketplace.json` in several locations, including `.claude-plugin/`                                                  | `plugins` array in `opencode.json`, `.opencode/plugins/`, or `opencode plugin add`. No marketplace. |
| Skills                 | `skills/<name>/SKILL.md`, namespaced as `plugin:skill`                                 | `skills/<name>/SKILL.md`                                                                 | `skills/<name>/SKILL.md`, plus `.agents/skills` natively                                                              | `ctx.skill.transform`, plus `.agents/skills` natively                                               |
| Startup context        | `SessionStart` returns `additionalContext`                                             | Not confirmed                                                                            | `sessionStart` returns `additionalContext`                                                                            | `context` hook adds system text before each model call                                              |
| Before an edit         | `PreToolUse` returns `additionalContext`                                               | Not confirmed                                                                            | `preToolUse` can allow, deny, or change arguments, but adds no context                                                | `tool.execute.before` can change input, and `context` sees the pending turn                         |
| After a tool call      | `PostToolUse` returns `additionalContext`                                              | Not confirmed                                                                            | `postToolUse` returns `additionalContext`                                                                             | `tool.execute.after` can change the result                                                          |
| Subagent start         | `SubagentStart` returns `additionalContext`                                            | Not confirmed                                                                            | `subagentStart` prepends `additionalContext`                                                                          | No dedicated hook found                                                                             |
| Compaction             | `PreCompact`, `PostCompact`, and `SessionStart` with source `compact`                  | Not confirmed                                                                            | `preCompact`, notification only                                                                                       | `compaction` hook can supply the summary                                                            |
| Hook trust             | Runs when the plugin is enabled                                                        | Manual installs only, reviewed by the user, and blocks the public directory              | Runs when the plugin is enabled                                                                                       | Code runs in process with full access                                                               |
| Executables            | `bin/` on the Bash tool's `PATH`. claude.ai and Cowork refuse `bin/`.                  | None. Hooks call scripts by `PLUGIN_ROOT`.                                               | Not documented                                                                                                        | The module itself runs in Node                                                                      |
| Custom tools           | Through MCP                                                                            | Through MCP                                                                              | Through MCP                                                                                                           | `ctx.tool.transform` adds tools directly                                                            |
| Agents and commands    | `agents/*.md`, `commands/*.md`                                                         | Not mentioned                                                                            | `agents/*.agent.md`, commands through the manifest                                                                    | `.opencode/agents`, `.opencode/commands`, and `ctx.command.transform`                               |
| Per-project enablement | `enabledPlugins` and `extraKnownMarketplaces` settings keys, project use not confirmed | `.codex/config.toml`, trusted projects only                                              | `enabledPlugins` in `.github/copilot/settings.json`                                                                   | `plugins` in the project's `opencode.json`                                                          |

Three compatibility details matter for a shared design:

- Codex exports `CLAUDE_PLUGIN_ROOT` and `CLAUDE_PLUGIN_DATA` to hooks. Copilot documents these aliases for MCP and LSP configs, but no plugin root variable for hooks was confirmed.
- Copilot also loads hooks from `.claude/settings.json`, so Claude project hooks may run in Copilot CLI too.
- Copilot `.instructions.md` files already use an `applyTo` glob field, the same name and idea as Open Forge's `applyTo`. This wasn't confirmed in the pages read, but it's worth confirming, since it's a natural interoperability point.

## What A Plugin Could Add

The pieces are ordered by their value to a normal user journey.

### 1. Startup Context

A startup hook runs `open-forge context` in the project and injects the startup set. The agent starts with the loader, the root entrypoints, and every #LoadNow file already read, in one step instead of a dozen file reads it may skip. Claude Code and Copilot use their session start hooks. OpenCode uses its `context` hook, once per session.

- No-op when the project has no `.agents/loader.md`. A single short hint at most.
- The `CLAUDE.md` bridge already imports the loader, so the hook should inject only what the bridge doesn't, or the bridge should stay and the hook should skip the loader. Double loading is the main design risk.
- Cost is real. This repository's startup output was about 97,000 characters on 2026-11-22, roughly 24,000 tokens. An Essentials workspace is 7 sources, about 15,400 characters or 3,800 tokens. A budget or a summary mode may be needed for large workspaces. That matches the token-budget candidates in [Deferred Product Ideas](../ideas/deferred-product-ideas.md).
- Hook messages are capped. Claude Code keeps about 10,000 characters of hook context and saves the rest to a file the agent isn't asked to read. Codex keeps about 2,500 tokens by default, and a hook handler can raise that with `additionalContextLimit`. Copilot documents no limit.

### 2. KeepInMind Refresh At The Loader's Own Refresh Points

The loader asks for #KeepInMind sources to be refreshed at task start or resume, after context restoration, and before handoff or closeout. Hooks map onto those points:

- Context restoration: Claude Code's `SessionStart` with the `resume` and `compact` sources, or `PostCompact`. OpenCode's `compaction` hook can keep the sources in the summary. Copilot's `preCompact` only notifies, so Copilot would need the next `postToolUse` instead.
- Handoff to a delegated agent: `SubagentStart` in Claude Code and `subagentStart` in Copilot. This is also where the [scope capsules idea](../ideas/scope-capsules-and-critical-loader-loop.md) would deliver a selected scope.
- Closeout: `Stop` in Claude Code and `agentStop` in Copilot, as a short reminder to check Emerging Memory and #Evergreen sources, not a block.

### 3. applyTo Rules When Work Reaches A File

`applyTo` currently relies on the agent remembering to supply working files. A tool hook knows the exact path. It runs `open-forge context --for <path> --additions-only` and injects only the rules that path newly activates. This turns the most error-prone part of the loader into a mechanical step, and it needs no new Framework concept.

- Claude Code injects before the edit with `PreToolUse`.
- OpenCode can inject before the next model call through `context`.
- Copilot can't add context before a tool call, so it injects through `postToolUse` after the first read or edit of the file. A read usually comes before an edit, which covers most of the gap.

### 4. Skills For Ordinary Actions

Short, explicit commands that wrap existing CLI behavior:

- `/open-forge:install`, which previews and runs the guided install
- `/open-forge:remember`, which saves an outcome in the right Memory route and runs Index
- `/open-forge:context <files>`, which loads the context for named files
- `/open-forge:status`

The same `SKILL.md` files work in all four harnesses. The workspace `open-forge-cli` Skill should stay in the workspace. The Skills entrypoint requires it at startup, and moving it into a plugin would make the files incomplete without the plugin.

### 5. CLI Distribution

On Claude Code, a `bin/open-forge` launcher removes the separate npm install. The native binaries are large and per platform, so the launcher should resolve an installed CLI first and otherwise fetch the matching release, or the plugin entry should use the `npm` source for the existing package. On OpenCode, the npm package that holds the plugin already carries the CLI. Codex and Copilot have no confirmed `PATH` mechanism, so their hooks would call the launcher by plugin path. This is one more thin channel of the kind [CLI Distribution Channels](../ideas/cli-distribution-channels.md) already anticipates.

### 6. Extension Roles As Plugin Agents (Later)

Extensions such as Task Coordination define roles in Markdown. A plugin could carry harness-native agent definitions for them, which is the job the README currently gives to APM. This is the step closest to a provider-specific orchestrator, so it should wait for evidence that the Markdown roles alone fall short.

### 7. Tools Or An MCP Server (Only If Needed)

An `open-forge mcp` command exposing `context`, `find`, and `references` as tools would work in Claude Code, Codex, and Copilot, and on surfaces that refuse `bin/`. OpenCode can register the same tools directly. The CLI's JSON output already serves agents with a shell, so this earns its cost only for surfaces without one, such as Copilot's cloud agent.

## Shared Core And Adapters

The harnesses agree on what to inject and disagree on how to receive it. Keep the two apart:

- **The CLI computes what to inject.** It stays harness-neutral. Every hook asks it one of three questions: the startup set, the #KeepInMind set, or the additions for a path. It may need a plain or JSON output meant for injection, and a way to show exactly what a hook would inject.
- **An adapter per harness turns that into the harness's hook shape.** It maps event names, reads the hook's input, and writes the harness's output fields. Claude Code, Codex, and Copilot adapters can be small scripts in the shared plugin folder. The OpenCode adapter is the plugin module itself.

Putting adapters in the CLI would tie a harness-neutral tool to four changing hook formats. Keeping them in the plugin limits the cost of a hook format change to that plugin.

## Phases

1. **Thin plugin.** Marketplace files in this repository, one plugin folder with Claude Code, Codex, and Copilot manifests, the startup hook, the four skills, and the launcher. An OpenCode module published from the existing npm package. Measure startup adherence and token cost against the plain files with the eval harness before claiming any gain. The 2026-11-13 help pointer experiment showed that a pointer in the managed block does nothing, so the measurement must test injected content, not another pointer.
2. **Loader hooks.** `applyTo` injection, #KeepInMind refresh after compaction and at subagent start, and the closeout reminder. Measure `applyTo` adherence specifically, and compare Claude Code's before-edit injection with Copilot's after-read injection.
3. **Optional reach.** Agents for Extension roles and tools or an MCP server, each only with evidence.

## MVP

The maintainer asked for an MVP for Claude Code, Codex, and Copilot on 2026-11-22. It lives in [`src/plugin/`](../../../../src/plugin/README.md) on `feature/harness-plugin-mvp` and covers the startup part of Phase 1: three manifests, one hook file per harness calling one TypeScript script, and the `install`, `context`, and `remember` skills. It has no `bin/` launcher, so it needs the CLI on `PATH` and Node.js 22.18 or later.

It answers the startup ownership decision provisionally, and reversibly: the hook leaves out what each harness already loads. In Claude Code that's every file `CLAUDE.md` imports, so the bridge keeps the loader and the hook adds the rest. In Codex and Copilot it's `AGENTS.md`.

Evidence on 2026-11-22, on Windows:

- Claude Code's validator accepted the plugin and the marketplace.
- Codex 0.164.0 added the marketplace from `.claude-plugin/marketplace.json` and installed and enabled the plugin.
- A live `codex exec` session in a fresh Essentials workspace, with the plugin installed and `--dangerously-bypass-hook-trust`, ran the hook on Windows. The agent named the six injected sources, everything except `AGENTS.md`, quoted a heading from one of them, and listed the skills as `open-forge:install`, `open-forge:context`, and `open-forge:remember`. Codex substitutes `${PLUGIN_ROOT}` and runs `commandWindows` correctly. A `-c` override can't load a plugin that isn't installed.
- The script produced the expected output for each harness against that workspace: 6,788 characters for Claude Code and 15,244 for Codex and Copilot. It fell back to a path list for this repository and stayed silent outside a workspace.
- The Copilot hook commands ran correctly in Windows PowerShell 5, PowerShell 7, and Git Bash with any one of `PLUGIN_ROOT`, `COPILOT_PLUGIN_ROOT`, or `CLAUDE_PLUGIN_ROOT` set, since Copilot documents no plugin root variable for hooks.
- Typecheck, ESLint, Prettier, and the 11 unit tests passed.
- Not verified: a live Claude Code session, because the local Claude Code login had expired, and a live Copilot session, because the Copilot CLI isn't installed.

## After The MVP

The maintainer asked on 2026-11-22 whether the startup hook helps with compaction and later tasks, and whether a prompt-time injection like CodeGraph's would help.

What the startup hook covers:

- **Dropped startup reads.** The 2026-11-13 help pointer experiment found that weaker agents skip required startup files even after `open-forge context` returns them. Injected text can't be skipped that way, which makes this the gap the MVP most directly addresses.
- **Compaction.** The hook matches the `compact` source in Claude Code and Codex, so the startup set returns after compaction. Copilot's `preCompact` only notifies. Codex compaction wasn't exercised in the live run.

What it doesn't cover:

- **Scopes selected during the task.** A Directive scope, an `applyTo` rule, or a Working Memory checkpoint the agent loaded is gone after compaction unless the summary kept it.
- **Later tasks in one session.** The loader asks for a #KeepInMind refresh at each task start. The hook only runs at session events.
- **Rules for files the agent reaches.** `applyTo` still depends on the agent supplying working files.

Recommended next hooks, all deterministic and computed by the CLI from the files:

1. **Loaded-scope memory across compaction.** A tool hook records which `.agents/` sources the agent read in this session, in the plugin's data folder. After compaction, the startup hook adds that list as paths to reload when still relevant. It's cheap, and it needs no relevance judgment.
2. **`applyTo` on file access.** Inject `context --for <path> --additions-only` when a tool reads or edits a file. Claude Code supports this before the call. Copilot supports it after the call. Codex `PreToolUse` and `PostToolUse` context injection is unconfirmed.
3. **Paths named in the prompt.** A prompt hook takes file paths that appear literally in the user's prompt and injects their `applyTo` additions. This is the deterministic part of a prompt-time injection.

Not recommended for this plugin: injecting docs chosen by searching the prompt's meaning. Choosing relevant material is a search tool's job, not the routing contract the CLI keeps. The 2026-11-20 search baselines also showed that a search tool cut agent cost without changing accuracy for a strong model, and CodeGraph's always-on prompt hook was an open concern there, not a model to copy. A separate search tool can offer its own prompt hook, and the user can install both.

Measure before building: the help pointer harness can run the same Open Forge tasks with the hook on and off, with a weaker model, and count dropped startup reads and missed `applyTo` rules.

## Risks And Interactions

- **Codex marketplace path can collide with Open Forge's root.** Codex documents `.agents/plugins/marketplace.json` as the repository marketplace. In an Open Forge workspace that's an unrouted folder inside `.agents/`, and Index and Doctor would need to treat it as foreign content. The MVP avoids it: `codex plugin marketplace add` read `.claude-plugin/marketplace.json` on 2026-11-22. Users who keep a Codex marketplace in `.agents/plugins/` still meet the collision, so it's worth checking separately.
- **Double loading.** The bridge, the agent's own reads, and the hook can all load the same files. One of them must own startup.
- **Hidden behavior.** Hook-injected context is invisible in the files. The plugin must only inject what the CLI computes from the files, and the CLI must be able to show it.
- **Version skew.** A plugin-bundled CLI and a workspace installed by another CLI version can disagree. The launcher should prefer the workspace's installed CLI.
- **Hook format churn.** OpenCode is moving its plugin API from V1 to V2, and the other three have added events within the last year. Adapters should stay small so each change touches one place.
- **Hooks shared through Claude settings.** Copilot loads `.claude/settings.json` hooks. A Claude project hook that prints Claude-shaped output could misbehave in Copilot. Plugin hooks avoid this, project settings hooks don't.
- **Overreach.** Project settings that enable the plugin for teammates are a harness setting. Install may offer to add them, and must show them in the plan, but must not change other harness settings.
- **Codex limits.** Hooks need manual installation and user review, and they block the public directory listing. Codex users get the skills reliably and the hooks only by choice.
- **OpenCode trust.** An OpenCode plugin runs in process with full access, and its `tool.execute.before` hook doesn't see subagent tool calls. The plugin should only read files and run the CLI.

## Open Decisions

1. Accept the plugin as an optional channel at all, under the rule that removing it changes nothing about workspace meaning.
2. Choose who owns startup when both the `CLAUDE.md` bridge and a startup hook exist.
3. Decide whether Install should offer the per-project enablement settings.
4. Decide whether the OpenCode plugin ships inside the existing npm package or as a separate package.

## Sources

- [Claude Code plugin manifest reference](https://code.claude.com/docs/en/plugins-reference)
- [Claude Code hooks](https://code.claude.com/docs/en/hooks)
- [Claude Code plugin marketplace reference](https://code.claude.com/docs/en/plugins/marketplace-reference)
- [OpenAI: Package your plugin](https://developers.openai.com/plugins/build/plugins)
- [OpenAI: Plugin skills](https://developers.openai.com/plugins/build/skills)
- [OpenAI: Plugin submission](https://developers.openai.com/plugins/deploy/submission)
- [GitHub: About plugins](https://docs.github.com/en/copilot/concepts/agents/about-plugins)
- [GitHub: Copilot CLI plugin reference](https://docs.github.com/en/copilot/reference/copilot-cli-reference/cli-plugin-reference)
- [GitHub: Plugin and marketplace reference](https://docs.github.com/en/copilot/reference/plugin-and-marketplace-reference)
- [GitHub: Hooks configuration](https://docs.github.com/en/copilot/reference/hooks-configuration)
- [Agent Plugins 1.0 specification](https://github.com/agentplugins/agent-plugins-spec/blob/main/spec/1.0.0.md), not read directly
- [OpenCode plugins](https://opencode.ai/docs/plugins), [skills](https://opencode.ai/docs/skills), [rules](https://opencode.ai/docs/rules), [agents](https://opencode.ai/docs/agents), and [commands](https://opencode.ai/docs/commands)
