---
open-forge:
  description: Define the tool catalogue, detection, command execution and Open Forge's own changes
  tags: [Memory, Document, CLI, Tool, CurrentTruth]
---

# Tool behavior

Tool behavior is the common flow that detects a tool, runs its own install and setup commands and adds Open Forge's small integration changes.
For example, Install runs `npm i -g @colbymchenry/codegraph@1.6.2`, then CodeGraph's own project setup, then adds archived Open Forge memory to `codegraph.json`'s `exclude` array.

Status: Lean design decided on 17 November 2026.

## Goals

The tool commands aim for usefulness, automatic configuration and safety.
Open Forge uses each tool's documented install method and its own setup.
It doesn't manage the tool's settings, runtimes, PATH or downloads.
When something doesn't work, it explains in plain words what the person needs to do.

## Catalogue

The catalogue is typed C# data owned by the Framework. Each entry holds:

- an ID, a name and a one-line purpose
- a category, such as Code search. A new category needs only a new definition.
- the upstream URL and licence
- the install method, which is either a package-manager command or the tool's own install script, with plain sentences about what it changes
- the tested version, pinned where the installer allows it and named in the plan where it doesn't
- the required package manager or runner behind the install method: `npm`, or `script`
- the tool's own project setup command, if it has one, with plain sentences about what it changes
- a `--version` detection command
- Open Forge's integration changes
- the tool's own update command, which Open Forge only names
- one plain sentence about what a person still does after a finished install, such as building the tool's index
- one plain sentence about what the tool's own uninstall does, and its uninstall commands
- for a tool with a project setup, one plain sentence that names a command to take that setup out on a machine without the tool

Commands can differ by platform. Windows and other platforms each have their own command text where the upstream documentation does.
Every command and argument is a fixed catalogue constant and never comes from user input.

V1 has two entries, both in the Code search category:

| Tool            | Install method | Project setup                                                 | Integration change                                  |
| --------------- | -------------- | ------------------------------------------------------------- | --------------------------------------------------- |
| CodeGraph       | `npm`          | `codegraph install --yes --location local` | Union archived memory into `codegraph.json` `exclude` |
| Codebase Memory | `script`       | None. Its installer configures the agents it finds            | Marked block in `.cbmignore`                        |

The [Tool setup design](../../technical-designs/tool-setup.md) records the exact commands and their upstream evidence.

## Detection

Detection runs the entry's `--version` command through the bounded process host and reads the first version number in its output.
A command that can't start or exits with an error means "not installed".
Detection runs nothing else and writes nothing.

A tool's configured state comes from the `tools` list in the project settings, `.agents/open-forge.json`.
Open Forge's integration state comes from the files themselves. Each change is self-identifying, so no record or lock is needed.

## Requirements

Before it runs any command, Install checks the package manager or runner each selected tool needs.
`npm` needs `npm`. `script` needs `curl` and `bash` on Linux and macOS, and Windows PowerShell on Windows.
If one is missing, Install runs nothing and says in plain words what to install. For example: CodeGraph needs npm, which isn't installed. Install Node.js from https://nodejs.org (npm comes with it), then run `open-forge tool install` again.

## Commands

Open Forge runs each command the way a person would type it.
Ordinary commands run through the platform shell, `cmd.exe` on Windows and `/bin/sh` elsewhere, so package-manager shims such as `npm.cmd` resolve normally.
PowerShell commands run through `powershell -NoProfile -NonInteractive`.
A download piped into `bash` runs through `bash` with `pipefail`, so a failed download fails the command.
Commands run in the workspace root with the person's own environment and no input.
On Windows the workspace root is left out of the program lookup, so a file in the project never runs in place of a tool or a package manager.
`cmd.exe` can't use a network path such as `\\server\share` as its current folder. It falls back to the Windows folder and carries on. So when the workspace root is a network path on Windows, a tool's project setup and its removal don't run. Install stops before it runs anything, and Remove leaves the uninstall commands to the person.
In text output, each install, setup and uninstall command is named on stderr right before it starts.
Each command has a time limit, and cancellation stops its whole process tree.
Open Forge keeps the tail of each command's output. A failed command reports its exit code, that tail and a plain next step. A finished command reports the lines of that tail that start with `Warning:` or name a backup. For example, CodeGraph's setup replaces an agent settings file it can't read, keeps the old one as `<name>.backup` and says so only in its output.

## Setup

Run the tool's own project setup unchanged. Before asking, say in plain sentences what the install and the setup change on the machine, in the person's account and in files a team may share. Name permissions, hooks, telemetry and PATH changes when the tool makes them.
CodeGraph's setup adds CodeGraph to the coding agents set up in the project, or to Claude Code when it finds none. Open Forge passes `--location local` and leaves the target list to CodeGraph's own default. The setup writes to project files such as `.mcp.json`, `.claude/settings.json` and `AGENTS.md`. In Claude Code it also lets CodeGraph's tools run without asking and adds a `UserPromptSubmit` hook. CodeGraph sends usage statistics from this setup on, so the plan says how to send none: `CODEGRAPH_TELEMETRY=0` before the setup and `codegraph telemetry off` after it.
Codebase Memory has no separate setup. Its installer sets it up in every coding agent it finds, for the person's whole account, with instructions, skills, sub-agents and hooks. It adds its folder to PATH and installs the newest release, so the plan names the version Open Forge was tested with.
Open Forge writes no MCP entries, hooks, permissions, instruction blocks or Skills of its own.

## Integration changes

V1 has one kind of integration: keeping archived Open Forge memory out of each tool's index.
The archived path comes from the project's main root, such as `.agents/memory/archived`.

- **JSON union.** Add two entries to a JSON array, creating the file or member when missing: a marker that says Open Forge added the next entry, and the archive pattern. The tool must ignore the marker. CodeGraph reads `exclude` like `.gitignore` lines, so an entry that starts with `#` is a comment. Removal deletes only a marker and the pattern right after it. A file left with nothing but an empty array is deleted.
- **Marked block.** Add the archive pattern between two fixed marker lines. Removal deletes the markers and the pattern. A file left empty is deleted.

Open Forge never takes out a line that it can't recognize as its own. An archive pattern without the marker is a person's own entry. It counts as integrated, Install adds nothing, and Remove keeps it. Another line inside the marked block stays too when the block goes. Remove says in one line what it kept.

The rest of a file keeps its content, characters, line ending and indentation. An array written on one line can come back over several lines. A JSON file with comments is never rewritten, because that would lose them. Open Forge leaves it alone, goes on with the rest and says which entry to add or take out by hand.

A malformed file, a malformed block or a value of the wrong type is a conflict. Open Forge leaves the file unchanged and says what to fix.
Changes go through the shared write path, with expected-state checks and the `target-changed-during-apply` failure, and with the shared recovery bundle for the operation.
Adding the tool ID to the settings `tools` list uses the same path.

## Safety

- Nothing runs without consent. In text output, each exact command is shown before it runs, also with `--yes`.
- Open Forge never edits PATH, never changes a tool's own settings and never installs runtimes. A tool's own installer may do these things, and the plan says so.
- Open Forge's file edits are additive, and Remove takes out only the lines that carry Open Forge's marker. A member that Install created can stay behind as an empty array, and a file that then holds nothing else is deleted, also when it existed before.
- Open Forge keeps no records beyond the settings `tools` list.
