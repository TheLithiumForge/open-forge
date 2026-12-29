---
open-forge:
  description: What the harness plugin does at each session event, including startup, compaction, resume, loaded-source tracking, applyTo rules on reads and edits, on-demand pointers, change notices, subagents, and releasing sources
  responsibility: Define the observable behavior of every normalized plugin event and the rules for tracking, delivering, and releasing Open Forge sources in a session
  tags: [Memory, Document, CurrentTruth, Evergreen, Plugin, Hook, Loading, Compaction, Ledger, ApplyTo, KeepInMind]
---

# Harness Plugin Session Behavior

The [plugin architecture](architecture.md) defines the events, the delivery table, budgets, and the session ledger. This document defines what each event does.

## Terms

- **Source:** a file returned as context by the CLI, or a Markdown file that the agent reads or edits in a source folder. Source folders are `.agents/`, the context folder that `mainRoot` names in `.agents/open-forge.json`, and each folder in `outsideRoutes`. Other paths, including a root `AGENTS.md` or `CLAUDE.md`, can trigger a rule check for the file.
- **Startup set:** what `open-forge context` returns without arguments, in loading order.
- **Natively loaded:** what the harness puts in context on its own, in the workspace where the session started. In Claude Code that's every file `CLAUDE.md` imports with a standalone `@path` line. In Codex and Copilot it's `AGENTS.md`. The plugin never delivers these. Claude Code also loads them for a project below the folder where the session started, once a file tool opens something there. In every other workspace that a session reaches later, and in Claude Code's Explore and Plan agents, which start without `CLAUDE.md`, nobody loads them. There the plugin delivers them too, after the other sources, so a long loader never pushes out the rules.
- **Loaded source:** a source whose whole text the agent has, with one of three origins:
  - `startup`, delivered from the startup set or already loaded by the harness
  - `read`, first recorded when a tool showed the agent all of the source, or the agent wrote all of it
  - `rule`, delivered because a working file matched its `applyTo` condition

  The ledger keeps the version the agent has. When the file changes on disk, the agent still has the old version until it reads the new one.

  A source named only because its text didn't fit is recorded as listed. Reading that source in full records it as loaded. A listed rule can be offered again if its contents change or after compaction.

- **Working file:** a file the agent creates or edits. That includes sources: editing one is work on its Markdown file, so a `**/*.md` rule applies, and the edit also counts as a source change.
- **Read file:** a file outside `.agents/` that the agent reads, or that a shell command names. The plugin checks its rules early because a read usually comes before an edit. That doesn't make it a working file in the loader's sense, since reading a file for context doesn't make it one.
- **Conditioned source:** a source whose loading depends on a working file, because it or an ancestor in its route chain declares `applyTo`.
- **On-demand match:** a source whose `applyTo` chain matches a working file but that routing doesn't load, such as an untagged scope. The CLI reports it in `onDemandMatches`, and the plugin points at it by path without sending its text.
- **Notice:** a short piece of context the plugin delivers, such as source contents, a list of paths, or a fact about a loaded source.

## Session Start

What happens depends on why the session started:

| Source           | Ledger                                                                                           | Delivered                                                                             |
| ---------------- | ------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------- |
| `startup`, `new` | New ledger with the startup set                                                                  | The startup set                                                                       |
| `clear`          | A new record with the startup set                                                                | The startup set                                                                       |
| `compact`        | Rebuilds the ledger from the startup set and task sources first loaded during the latest prompt. | The startup set, then those task sources, then the paths of earlier task sources      |
| `resume`, `fork` | Kept when it exists                                                                              | With a ledger: the startup paths and any change notices. Without one: the startup set |

With a ledger on resume, the earlier context is still in the conversation, so the plugin lists the startup paths instead of repeating their contents. When a resumed conversation turns out to lack them, the agent reads them from the list.

Wherever the startup set is delivered in full, after a start, a compaction, or for a subagent, a short notice follows it with the required rules that wait for a working file. It names each one's path and patterns from the CLI's `pendingConditions` and asks the agent to read it before changing a matching file. That covers a question about a file answered without any tool call, where no rule check runs.

When the CLI fails, the start says so. A resumed conversation keeps its ledger. After any other start, the ledger is empty, so the next tool call with a working CLI delivers the startup set. After a compaction, the notice also names the task's sources by path, because the summary dropped their text.

Every start also removes records untouched for 14 days.

## Prompt

Each prompt starts a new prompt number for the whole session. Then the plugin checks every loaded source of the agent's current workspace against the file on disk:

- **Changed** since it was loaded: the notice names it and asks the agent to read it again. This is the loader's #KeepInMind recheck, done for every loaded source.
- **Gone:** the notice names it and says to disregard it. The ledger drops it. A source whose real path now leaves the workspace, through a symbolic link or junction, counts as gone, as the [architecture](architecture.md#failure-behavior) defines.

The ledger remembers which version it reported, so each change is reported once. Pending notices go out with these.

When the agent edited a source since the last check, the plugin also runs `open-forge index --dry-run`. If Index would change any file, the notice lists them and points to `open-forge index`, because generated `Entries` come from source frontmatter. The check runs once per prompt that follows such edits, so it costs nothing in sessions that don't change sources. When the dry run fails, the check stays pending for the next prompt.

Copilot ignores context on this event. There, the plugin still counts the prompt and queues the notices for the next tool call.

## Tool Use

### Tracking Reads

After a tool runs, the plugin records every source whose lines all appear in what the tool showed the agent. A failed read shows none of them and a partial one misses some, so neither counts. Line numbers in front of the lines don't matter:

- **File read tools:** Claude Code's `Read`, Copilot's `view`, and Copilot's `str_replace_editor` with its `view` command, when the path is a source.
- **Shell commands** (`Bash`, `PowerShell`, `bash`, `powershell`): every source the command names. A command that only names a source, such as `git status -- <path>`, doesn't show its lines.
- **`open-forge context` output:** the `.agents/` Markdown paths in source headers or the JSON `sources` array. An entry reported only in `onDemandMatches` stays a pointer.

A source the agent edits itself gets a new hash without a change notice when the agent had its current text before. Writing a whole source counts as reading it. Editing one the agent hasn't read in full doesn't.

A read of a source that's already loaded with the same content counts as a reread. The ledger keeps the count for measuring duplicate reads, and the plugin doesn't act on it.

### applyTo Rules

When the agent reads a file outside `.agents/`, or edits any file, the plugin asks the CLI which sources now apply. Claude Code reports all tool calls of one step together, so files read at the same time are checked at once and bring each rule once:

1. The first check in a session reads the conditioned sources with `open-forge find --detail standard`, and the ledger keeps them. An edit to a source clears them, and so does a prompt that finds a loaded source changed or gone. The next check reads them again, also for files it checked before.
2. For each file, the plugin looks for conditioned sources that aren't loaded yet and whose every condition could match the file. When there are none, the file is marked checked without a CLI run. The [architecture](architecture.md#cli-calls) defines this test.
3. For the remaining files, it runs `open-forge context` with one `--for` per file. It also passes existing `read` or `rule` sources that can be a folder's catalogue as selected catalogues: files whose name starts with `_`, and `README.md`, `index.md` or `references.md`. It skips paths that it can't pass safely to the CLI.
4. Sources in the result that aren't loaded yet are the additions. They're delivered in full, packed within the room that the message has left. A source goes out whole or as a path, never cut. The notice names the working files each one applies to, from the CLI's `applicability.matchingPaths`, so one batch never labels a rule with another file's match. An addition that matched no file itself, such as a required child of a selected scope, says why the CLI included it instead.
5. The ledger records each addition delivered in full with the `rule` origin. It records the rest as listed and marks the files checked. If a prompt finds a listed rule has changed, the ledger drops its listing so a later check can deliver it again.
6. The on-demand matches in the same result become pointers. After the rule notice, or alone when no rule was added, a separate notice says these on-demand sources also match the files through `applyTo`, that they aren't loaded, and that the agent can read one when the change needs it. Each line names a source's path, its description, and the files it matches. A source the session has, loaded or listed, gets no pointer, and a pointer names only files that no earlier pointer named for that source. The ledger records each pointed source with its files. A pointer is never loaded or listed. The rule notice leaves room for it within the budget, and when it still doesn't fit, it waits like any other notice.

Read tools are Claude Code's `Read`, Copilot's `view`, and Copilot's `str_replace_editor` with its `view` command. In every harness, a file named in a shell command counts as read when it exists in the workspace. Words that start with `-` or contain glob or variable characters are skipped, and only the first 32 named files are considered. Codex has no separate read tool, so shell commands are how its reads reach the check.

Edit tools are Claude Code's `Edit`, `Write`, `MultiEdit`, and `NotebookEdit`, Codex's `apply_patch` with the paths of every `Add`, `Update`, `Delete`, and `Move to` line, and Copilot's `edit`, `create`, `apply_patch`, and `str_replace_editor` with any other command. GitHub lists Copilot's `apply_patch` and `str_replace_editor` without documenting their arguments, so the plugin reads a patch from plain-text arguments or a `command`, `input`, or `patch` field, and the editor's `path` and `command` fields as the text editor tool defines them.

Every harness delivers tool-hook context with the tool's result. Rules found through a read therefore arrive before the agent's next step, and their notice asks the agent to follow them when it changes or reviews the file. Rules found through an edit arrive after that edit has run. Their notice says so and asks the agent to check the edit against them. Codex checks on `PreToolUse`, and Claude Code and Copilot after the tool, because those are the phases whose context reaches the model.

A file is checked once per ledger generation. Loading another source raises the generation, so a later read or edit of the same file is checked again against the larger set.

A pointer alone leaves the source unloaded. When the agent reads a pointed `.agents/` Markdown file, the plugin records it with the `read` origin and advances the generation. If it can be a catalogue, the next Context check includes it and can deliver its applicable required children. Reading an ordinary file loads that file alone.

When Find can't report the conditions, edits are still checked through the CLI, and reads are skipped and stay unchecked, so a later edit of the same file asks the CLI. A file counts as checked only when the lookup that applies to it answered: a Find inventory that rules it out, or a Context run that completed.

### Joining a Session Late

When a tool event finds no startup sources in the ledger, because the plugin was enabled mid-session, the work reached another workspace, or the CLI failed at the start, the plugin delivers the startup set with that event, as at a session start. The exception is a Copilot subagent's first tool event: its start already delivered the set, so the set is only recorded.

### Several Workspaces

A session can reach more than one workspace, such as two worktrees of a project. Each has a ledger of its own.

- **Which workspace counts.** An event belongs to the workspace around the agent's current folder. When a read, an edit or a patch names a file outside it, that file belongs to its own workspace, because its rules are the ones that apply. A file in a project installed inside the current workspace belongs to both, so the outer rules still cover it. Only a folder with the CLI's settings or lock file counts as such a project, because a loader alone can be a template or a test fixture. A shell command counts for the agent's folder only.
- **Moving to a workspace.** When the agent's folder moves there, or it works outside every workspace and touches a file there, the startup set arrives as at a session start. Sources with the same path and text that the session already read in another workspace count as read here too. When that covers the whole set, one line says so. Otherwise only the sources that differ arrive.
- **Touching a file from another workspace.** The agent keeps the startup set of the workspace it works in. A notice names the startup sources that differ in the file's workspace, without their text, and the file's `applyTo` rules arrive as usual. When the agent later starts to work there, the sources it hasn't read yet arrive.
- **Coming back.** When the work returns to a workspace, its loaded sources are checked for changes first, because a prompt checks only the current one.
- **Rules.** An `applyTo` rule whose text the session already read in another workspace is named with the files it applies to, without its text. Only a text that reached the agent counts, and only in the version it read.
- **Paths.** Paths in notices are relative, so a notice about another workspace than the agent's says where they start.
- **Compaction and clear.** They empty the conversation, so everything read in the other workspaces counts as unread afterward.

## Subagent Start

A subagent starts with an empty conversation:

- It receives the startup set, without natively loaded sources. When the CLI fails, it gets the same notice as a session start.
- It receives the paths of the parent's `read` and `rule` sources, so it can load the same scopes when its task needs them.
- In Claude Code it gets its own ledger, keyed by its agent ID, so its reads don't mix with the parent's.
- In Copilot, tool events inside a subagent carry its agent ID, so they use a separate ledger too. That ledger starts at the subagent's first tool call, because Copilot reports no ID when the subagent starts.
- Copilot's built-in `general-purpose` agent fires no `subagentStart`, so it gets neither the startup set nor the parent's paths.

Codex subagents get nothing at their start yet. Codex documents `SubagentStart` context delivery, but the plugin registers the event only after a live session confirms it. When Codex names the subagent in a tool event, the startup set arrives with its first tool call.

## Releasing Sources

No harness lets a hook remove context. Context leaves only through compaction or a clear, so those are the moments the plugin controls what comes back:

- Before **compaction** in Claude Code, the plugin gives the summarizer instructions. The summary can leave out the text of the startup set and the latest prompt's sources, because they come back anyway. It keeps which Open Forge sources the task relied on and why, which `applyTo` rules applied to which files, and decisions the user accepted. The instructions list the task's `read` and `rule` sources by path.
- After **compaction**, the plugin packs startup sources first, followed by task sources first loaded during the latest prompt. Sources that fit return in full. For the rest, it lists paths to read. Rereading an already loaded source keeps its original prompt number. The plugin releases earlier task sources and lists their paths once.
- After a **clear**, everything except the startup set is released, without a list.
- Compaction and a clear also forget which on-demand sources were pointed at, so a later check points at them again.
- A released source returns only when the agent reads it again or an edit brings it back through `applyTo`.
- A **changed** source is flagged so the agent replaces its old version, and a **gone** source is flagged so the agent stops relying on it.

The latest prompt is the plugin's only measure of what's still in use. It's deterministic and visible in the notice, and the agent decides whether a listed source still matters.

## Skills

- `install` previews the recommended Minimal install, shows the plan, and applies it only after the user confirms.
- `context` loads the context for named files, including `applyTo` rules.
- `remember` saves an outcome in the right Memory record and refreshes generated navigation, following the workspace's own Memory rules.

## Later Improvements

These would help, and each needs evidence or a decision first:

- **Rules before an edit to an unread file.** Rules found through a read now arrive before any edit. An edit to a file the agent never read still gets its rules with the edit's result. In a live Codex session on 2026-11-22, the agent received the C# rule that way, cited it, and still left the edit unchanged. Denying such a first edit, with the rules as the reason, would make the agent retry with them. This blocks a tool call, which the [boundary](architecture.md#boundary) currently excludes.
- **Skipping duplicate reads.** Denying a read of a loaded, unchanged source, with a short reason, would save the source's tokens. Where the plugin can't observe compaction, the content may already be gone, so only the first such read would be denied. This also blocks a tool call. The ledger's reread count can show whether duplicate reads cost enough to justify it.
- **Stale navigation before the agent stops.** The navigation check now runs on the next prompt. Reporting it before the agent ends its turn needs a blocking stop hook, which the [boundary](architecture.md#boundary) currently excludes.
- **A loaded-sources view.** A skill that shows the ledger would make injected context inspectable from the session.
- **Codex subagents,** once a live session confirms the `SubagentStart` delivery Codex documents. Codex compaction restore already runs through `SessionStart` with source `compact`, and Codex's `PreCompact` ignores plain stdout, so it has no summary instructions.
- **Measurement.** Comparing sessions with and without the plugin would show its effect on dropped startup reads, missed `applyTo` rules, and the ledger's reread counts.
