---
open-forge:
  description: Current architecture of the optional harness plugin that delivers Open Forge context to Claude Code, Codex, and GitHub Copilot through their hooks and skills
  responsibility: Define the plugin's role, boundary, components, harness support, session ledger, delivery model, budgets, and failure behavior
  tags: [Memory, Document, CurrentTruth, Evergreen, Architecture, Plugin, Hook, Skill, Claude, Codex, Copilot, Loading]
---

# Open Forge Harness Plugin Architecture

## Role

The harness plugin is an optional accelerator for agents that run in Claude Code, Codex, or GitHub Copilot. It uses each harness's hooks to do the mechanical parts of the [loader](../../../../loader.md) at the right moment: deliver startup context, return it after compaction, deliver `applyTo` rules when work reaches a file, and point out loaded sources that changed or stopped existing. It also ships skills for installing Open Forge, loading context for files, and saving outcomes to Memory.

The plugin holds no Open Forge meaning. Everything it delivers is computed by the `open-forge` CLI from the workspace files, or read from those files directly. A workspace means exactly the same with the plugin removed, and an agent without the plugin follows `AGENTS.md` as before.

## Boundary

The plugin keeps the routing contract, and only that:

- It delivers what loading tags, `applyTo` patterns, and the files themselves determine.
- It records which sources entered the session and delivers facts about them, such as a change on disk.
- It never ranks, searches, or chooses material by meaning.

Pointers to on-demand sources stay inside this boundary. The CLI reports a source whose `applyTo` chain matches a working file but that routing doesn't load, and the plugin passes that routing fact on by path, with no body and no ranking.

Choosing possibly relevant material for a prompt belongs to a separate search tool, such as rune, which can ship its own prompt hook beside this plugin. The [harness plugin boundary decision](../../decisions/product/harness-plugin-boundary.md) records why.

The plugin also never blocks a tool call, a prompt, or a stop, and never changes tool input or output. It only adds context. It also never writes harness-native rule files, such as `.github/instructions/*.instructions.md` or `.claude/rules/*.md`, so the Framework stays harness-agnostic and hooks are the only delivery path.

## Components

```text
.claude-plugin/marketplace.json     repository marketplace for all three harnesses
src/plugin/
  .claude-plugin/plugin.json        Claude Code manifest
  .codex-plugin/plugin.json         Codex manifest
  .github/plugin/plugin.json        GitHub Copilot manifest
  hooks/<harness>-hooks.json        each harness's hook registrations
  harness.ts                        the harnesses and normalized event names
  hook/                             entry point, harness input and output shapes, delivery table
  context/                          CLI calls, applyTo conditions and prefilter, source files, natively loaded sources
  ledger/                           per-session record of loaded sources, and its storage
  events/                           behavior for each normalized event
  notices/                          notice wording, source packing, and fitting notices within a budget
  json/                             JSON reading shared by hook input, CLI results, and the ledger
  skills/                           install, context, and remember
```

Every hook registration runs one entry point, `node hook/hook.ts <harness> <event>`. The entry point normalizes the harness's input into one event model, runs that event's behavior, and renders the result in the harness's output shape. Harness differences stay in the input and output modules and in one delivery table.

The plugin needs the CLI on `PATH` and Node.js 22.18 or later, which runs the TypeScript directly.

## CLI Calls

The plugin reuses CLI results for every Open Forge fact it delivers. It runs fixed command lines and reads their JSON:

| Command                                                                         | Used for                                                                              | When                                                                     |
| ------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------- | ------------------------------------------------------------------------ |
| `open-forge context --detail standard --format json --content frontmatter,body` | The startup set                                                                       | Session start, subagent start, and a tool event without startup sources  |
| The same, with loaded entrypoints and `--for <file>`                            | The `applyTo` rules that apply to a working file, and pointers from `onDemandMatches` | A read or edit that an unloaded conditioned source could match           |
| `open-forge find --detail standard --format json`                               | Every conditioned source with its condition chain                                     | The first rule check in a session, and the first one after a source edit |
| `open-forge index --dry-run --format json`                                      | Generated navigation that Index would change                                          | The first prompt after the agent edits a source                          |

Find reports a conditioned source as `pending` when no working file is supplied, with the patterns of every condition in its route chain. The plugin uses those patterns only to skip CLI runs that can't add a rule. A file could match a pattern when the pattern's literal text before its first glob character starts the path and its literal text after its last glob character ends it, comparing letters without case. Every real match comes from `context --for`, so the plugin never applies its own glob meaning. A skipped run can't hide a rule, because every file that matches a pattern also passes that test.

The startup run's `pendingConditions` can't replace Find for this test. Context reports them only for required sources in the startup closure, so conditioned sources under a scope the agent selects later are missing. It also lists each condition once by the source that declares it, without the chain of the source it gates. The plugin delivers `pendingConditions` to the agent at startup instead.

The rule check's Context run also returns `onDemandMatches`: sources whose `applyTo` matches a working file but that routing doesn't load. The plugin uses the default `visible` mode, so it passes no `--on-demand-matches` option, and reads each item's `path`, `id`, `description`, and `matchingPaths`. A CLI without the field yields no pointers, and a malformed item is skipped. PR #54 defines `onDemandMatches`, the `--on-demand-matches` option, and its `visible` mode in the CLI. The [session behavior](session-behavior.md#applyto-rules) defines the pointer notice.

`status` and `references` stay out of hooks. Status reports intentional local edits to managed files as needing attention, and an agent told to run `open-forge update` could overwrite them. References needs the source to exist, so it can't describe the links to a source the agent just deleted.

## Normalized Events

| Event           | Claude Code        | Codex              | GitHub Copilot        |
| --------------- | ------------------ | ------------------ | --------------------- |
| `session-start` | `SessionStart`     | `SessionStart`     | `sessionStart`        |
| `prompt`        | `UserPromptSubmit` | `UserPromptSubmit` | `userPromptSubmitted` |
| `before-tool`   | not registered     | `PreToolUse`       | never registered      |
| `after-tool`    | `PostToolUse`      | `PostToolUse`      | `postToolUse`         |
| `subagent`      | `SubagentStart`    | not registered     | `subagentStart`       |
| `pre-compact`   | `PreCompact`       | not registered     | not registered        |

Copilot runs a failing `preToolUse` command as a denial of the tool call, so the plugin never registers it there. Claude Code delivers `PreToolUse` context together with the tool result, so `after-tool` covers the same moment without a second registration. Claude Code reads `PreCompact` output as instructions for its compaction summary, so `pre-compact` output goes to the summarizer and never carries notices for the agent. Copilot's built-in `general-purpose` agent fires no `subagentStart`, so `subagent` never runs for it.

## Delivery

A harness accepts added context on some events and ignores it on others. The plugin records each harness's capabilities in one table:

| Event           | Claude Code | Codex    | GitHub Copilot |
| --------------- | ----------- | -------- | -------------- |
| `session-start` | delivers    | delivers | delivers       |
| `prompt`        | delivers    | delivers | ignores        |
| `before-tool`   | none        | delivers | none           |
| `after-tool`    | delivers    | ignores  | delivers       |
| `subagent`      | delivers    | none     | delivers       |
| `pre-compact`   | summary     | none     | none           |

Every event can produce notices. A notice produced on an event that delivers goes out at once. A notice produced on an event that ignores context waits in the session ledger and goes out at the next event that delivers. This keeps behavior the same across harnesses, and only the timing differs. For example, a Codex agent that reads a source through the shell learns about it at its next tool call or prompt.

The Codex `after-tool` and Copilot `prompt` entries come from observation and documentation on 2026-11-22. A live Codex 0.164.0 session received context from `UserPromptSubmit` and `PreToolUse` but not from `PostToolUse`. In Claude Code, Codex, and Copilot alike, tool-hook context reaches the model with the tool's result, never before the tool runs.

[Codex's current hooks documentation](https://developers.openai.com/codex/hooks) says more than that observation:

- `PostToolUse` `additionalContext` is added as extra developer context, for Bash, `apply_patch`, and MCP tool calls.
- `SubagentStart` `additionalContext`, and plain stdout, are added as developer context for the subagent.
- After a root session compacts, `SessionStart` runs with source `compact` before the next model request. The plugin's `SessionStart` registration has no matcher, so its compaction restore already answers it.
- `PreCompact` ignores plain stdout, so it can't steer a Codex summary the way Claude Code's does.

The delivery table keeps Codex `after-tool` as `ignores` and `subagent` as `none` until a live session on a current Codex version confirms the documented behavior. Until then, Codex rules arrive through `PreToolUse`, and Codex subagents get no startup set.

## Budgets

Each harness keeps only part of a long hook message:

| Harness        | Kept per hook message                                                         | Plugin budget     |
| -------------- | ----------------------------------------------------------------------------- | ----------------- |
| Claude Code    | 10,000 characters, with the rest saved to a file the agent isn't told to read | 9,500 characters  |
| Codex          | 8,000 tokens, set by `additionalContextLimit` on each registration            | 30,000 characters |
| GitHub Copilot | 10 KB for `postToolUse` context, undocumented for other events                | 9,500 characters  |

The plugin packs sources in loading order. Each source goes in whole while it fits. The sources that don't fit follow as an ordered list of paths for the agent to read.

The budget covers the whole hook message, not one notice. Notices go out whole and in order while they fit, and the rest wait in the session ledger for the next event that delivers. A list of paths that is too long for one message is cut and says so.

Only sources whose whole text went out are recorded as loaded. A source a notice named only by path is recorded as listed: the agent was pointed at it but hasn't read it. No later notice sends a listed source again, so startup sources never return as rules, and a listed rule goes out again only when it changes or after compaction. Reading a listed source makes it loaded. A path cut from an overflowing list also counts as listed, and the cut notice says the list is incomplete.

## Session Ledger

The ledger is the plugin's only state. It records which Open Forge sources entered the session's context and how, so later events can tell what's already loaded, what changed, and what compaction removed.

- **Location:** `<plugin data>/sessions/<session id>.json`, where the plugin data folder is the harness's `PLUGIN_DATA`, `CLAUDE_PLUGIN_DATA`, or `COPILOT_PLUGIN_DATA`. Events inside a subagent use a separate ledger, `<session id>--<agent id>.json`, keyed by the agent ID that Claude Code and Copilot report. Claude Code documents its data folder as `~/.claude/plugins/data/open-forge-open-forge/` and deletes it when the plugin is uninstalled. Codex and Copilot don't document a fixed path.
- **Content:** the prompt count, a generation number that grows whenever a source is added, and one entry per source with its origin, the prompt it arrived in, and a hash of its content at that time. Sources a notice listed only by path have their own entries, with the origin of the delivery that listed them and their hash. It also holds:
  - pending notices
  - the working files already checked for `applyTo` rules at a given generation
  - the on-demand sources a notice pointed at, each with the working files it named, cleared by compaction and a clear
  - the workspace's conditioned sources from Find, once read, cleared when the agent edits a source
  - whether the agent edited a source since generated navigation was last checked
  - how many reads returned a source that was already loaded and unchanged, kept to measure duplicate reads
- **Lifetime:** the plugin removes ledgers untouched for 14 days when a session starts. A ledger is disposable. Deleting it costs only duplicate or missing notices in that session.
- **Concurrency:** writes replace the file atomically. Two hooks finishing at once can lose one update, which can only cause a duplicate or missing notice, not wrong context. A save that fails is dropped, and the event still delivers its notices.
- **Without a data folder,** the plugin runs without a ledger. It still delivers startup context on every session start, and it skips tracking, `applyTo` rules, change notices, and compaction lists, which all depend on knowing what the session already holds.

The ledger is machine-optimized state under the [tool boundary](../architecture.md#tool-boundary). It is never a source of workspace meaning.

## Failure Behavior

A hook must never break the session. Every failure ends the same way: no added context, exit code 0.

- Outside an Open Forge workspace, every event does nothing. The workspace is the nearest folder at or above the agent's current folder that holds the loader, so an agent that moved into a subfolder is still inside it.
- When the CLI is missing or its output is unreadable, `session-start` delivers one short line telling the agent to follow `AGENTS.md`, and other events do nothing.
- Unreadable hook input falls back to the process directory and an empty session.
- The plugin reads or hashes a file only when its real path stays inside the workspace's real root, as the CLI requires. A source that now resolves through a symbolic link or junction to a place outside the workspace counts as missing, so compaction never restores it and the next prompt reports it gone.
- A CLI result counts only when its `status` says the request was answered: `completed`, `completed-with-warnings`, or `incomplete`, exit codes 0, 2, and 3. A `failed`, `invalid-input`, `blocked`, or `cancelled` result, exit codes 1, 4, 5, and 130, is a failed lookup even when its `data` looks like an empty answer. So is a run that can't start, times out, or prints more than 16 MiB. The plugin caches nothing from a failed lookup and asks again when it next needs the answer.

## Evidence

- On 2026-11-22, on Windows, a live Codex 0.164.0 session received the startup sources from `session-start`, listed the three skills, and received `UserPromptSubmit` and `PreToolUse` context. A probe captured the real hook input for every registered Codex event.
- In a later live Codex session, an `apply_patch` edit to a `.cs` file recorded the workspace's C# rule with the `rule` origin, and the agent cited the rule after the edit. That agent, at low reasoning effort, didn't correct its edit.
- A simulated session through the real hook entry and CLI covered every event for all three harnesses: startup delivery, rules delivered once per file, change notices, the Copilot queue, compaction releasing an earlier rule, and a Copilot subagent.
- In this repository, a simulated Claude Code `Read` of `package.json` delivered the build and delivery Map through its `applyTo` condition. The first check took 2.6 seconds, including the one Find run. Later reads that no unloaded condition could match took about 170 milliseconds without a CLI run. A Codex shell read and a Copilot `view` of the same file delivered the same rule.
- Unit tests against a simulated CLI cover on-demand pointers. One live run went through the real hook against a local build of the PR #54 CLI in a scratch workspace. The first read of a matching file got one pointer, and after the agent read the pointed scope, an edit delivered its #LoadNow rule.
- Claude Code's validator accepts the plugin and the marketplace. A live Claude Code session isn't verified.
- The Copilot hook commands run in Windows PowerShell 5, PowerShell 7, and Git Bash. A live Copilot session isn't verified.

The [session behavior](session-behavior.md) defines what each event does. The user guide's [support comparison](../../../../../src/docusaurus/docs/plugin/support.md) presents the same harness differences for readers, and its [troubleshooting page](../../../../../src/docusaurus/docs/plugin/troubleshooting.md) turns this failure behavior and the ledger location into checks for users.
