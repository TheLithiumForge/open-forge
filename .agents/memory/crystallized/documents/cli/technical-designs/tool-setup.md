---
open-forge:
  description: Define the lean tool catalogue, command execution, integration edits and settings list behind the Tool commands
  tags: [Memory, Document, CLI, Tool, TechnicalDesign, CurrentTruth]
---

# Tool setup design

Tool setup design is the implementation model behind `tool list`, `tool install` and `tool remove`.
For example, the CodeGraph catalogue entry holds its npm install command, its own setup command and one JSON union in `codegraph.json`.

Status: Lean design decided on 17 November 2026. It replaces the round-2 design, which is parked in draft PR #32.

## Placement

| Layer       | Owns                                                                                                   |
| ----------- | ------------------------------------------------------------------------------------------------------ |
| Framework   | `Framework/Tools/`: catalogue entries and definitions, the process host contract, integration editing |
| Framework   | `Framework/Settings/`: the `tools` list read and its add and remove edits                              |
| Operations  | `Commands/Tool/`: bindings, requests, planning, consent, application and results for the three leaves  |
| Rendering   | `Presentation/Tool/`: help, report selection, text rows and plan lines, JSON contexts                  |
| OutputText  | `Tool/`: authored wording                                                                              |
| Root        | `Composition/Shared/Tools/`: the real process host and the Tool composition                            |

Composition takes an optional process host from `CliCompositionInputs`. Integration tests pass a fake host. Production uses the real one.

## Catalogue

Each entry is one typed C# record. Commands are fixed strings with a shell kind: `System` runs through `cmd.exe /d /s /c` on Windows and `/bin/sh -c` elsewhere. `Bash` runs through `bash -o pipefail -c`, for a download piped into a shell. `/bin/sh` starts that `bash`, so it comes from PATH and never from the current folder. `PowerShell` runs through `powershell -NoProfile -NonInteractive -Command` with the text as one argument, because an encoded command makes PowerShell write its errors as CLIXML. An entry can give Windows and other platforms different command lists.

### CodeGraph

| Field        | Value                                                                                                              |
| ------------ | ------------------------------------------------------------------------------------------------------------------ |
| ID, category | `codegraph`, Code search                                                                                           |
| Upstream     | https://github.com/colbymchenry/codegraph, MIT                                                                    |
| Method       | `npm`, tested version 1.6.2                                                                                        |
| Install      | `npm i -g @colbymchenry/codegraph@1.6.2`                                                                           |
| Detection    | `codegraph --version`                                                                                              |
| Setup        | `codegraph install --yes --location local`                                                   |
| Uninstall    | `codegraph uninstall --yes --location local --keep-cli`, then `npm uninstall -g @colbymchenry/codegraph` |
| Integration  | JSON union of a marker and `<mainRoot>/memory/archived/**` into `codegraph.json` at `/exclude`                    |

Evidence, checked on 17 November 2026 at tag v1.6.2. The agents, permission, hook and telemetry were checked on 29 December 2026 at the same tag:

- The [README](https://github.com/colbymchenry/codegraph/blob/v1.6.2/README.md) documents `npm i -g @colbymchenry/codegraph`, `codegraph install` with `--yes`, `--location`, `--target` and `--init`, `codegraph uninstall` with `--keep-cli`, `--target` and `--yes`, `codegraph telemetry off` and `codegraph.json` with an `exclude` array.
- The [CLI source](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/bin/codegraph.ts) defines `install --yes` as "Non-interactive: defaults to --location=global --target=auto, auto-allow on" and `uninstall --yes` as "Non-interactive: defaults to --location=global --target=all". Both prompt for `--target` and `--location` only without `--yes`.
- So `--yes` alone runs without prompts but writes account-wide agent files. Open Forge adds only `--location local`, which keeps setup and uninstall in the project, and leaves the targets to CodeGraph's own defaults: the agents it detects on install and all of them on uninstall.
- CodeGraph hands the `exclude` entries [to the `ignore` library as they are](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/extraction/index.ts). That library follows `.gitignore`, so it skips an entry that starts with `#`. Open Forge puts such an entry before its pattern as a marker. It has no effect in CodeGraph.
- `install` wires up agents only. It doesn't index, place a binary or change PATH. npm puts `codegraph` in its own global bin.
- With `--yes` the installer sets up the agents that [its registry](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/installer/targets/registry.ts) detects. In a project it detects an agent by a folder or file of that agent, such as `.claude/` or `.mcp.json` for Claude Code and `.codex/` for Codex. `AGENTS.md` and `CLAUDE.md` don't count. When it detects none, it sets up Claude Code.
- For [Claude Code](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/installer/targets/claude.ts) it writes `.mcp.json`, `.claude/settings.json` and `.claude/CLAUDE.md`. For [Codex](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/installer/targets/codex.ts) it writes `.codex/config.toml` and the root `AGENTS.md`. Other agents have their own files. Teams normally commit these files, so the plan says that and names three of them.
- With `--yes` it also changes two things in `.claude/settings.json`. The permission `mcp__codegraph__*` lets every CodeGraph tool run without asking. The `UserPromptSubmit` hook runs `codegraph prompt-hook`, or `codegraph.cmd prompt-hook` on Windows. The hook reads the prompt and can add matching code from the index to it. Without an index it does nothing. No other agent gets a permission or a hook.
- Telemetry is [on by default](https://github.com/colbymchenry/codegraph/blob/v1.6.2/TELEMETRY.md). `--yes` skips the installer's question about it, and [the setup](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/installer/index.ts) sends an install event with the agent names before it ends. `codegraph telemetry off` can only stop what comes later. `CODEGRAPH_TELEMETRY=0` in the environment prevents that first event too, and the process host passes the environment on. So the plan says that statistics start with this setup and names both.
- When a JSON settings file of an agent can't be parsed, for example because of a comment, the setup [writes a new one](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/installer/targets/shared.ts) and keeps the old one as `<name>.backup`. It prints `Warning: Could not parse <name>` and `A backup will be created before overwriting.` The report passes both lines on.
- The installer ends with a note to run `codegraph init` in the project and to restart the agent. Until then CodeGraph has no index to answer from. [`codegraph init`](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/bin/codegraph.ts) on an initialized project only says so and exits 0, so the next step is safe to repeat.
- `uninstall --location local --keep-cli` takes the server entry, the permission, the hook and the instruction blocks out for every agent. An emptied JSON file can stay behind as `{}`. The index stays in `.codegraph/`, where CodeGraph's own `.gitignore` keeps it out of Git.
- [`codegraph upgrade`](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/upgrade/index.ts) is CodeGraph's own update. For an npm install it runs `npm install -g @colbymchenry/codegraph@latest`, then refreshes the agents it had set up.
- The README documents `npx @colbymchenry/codegraph` to download and run CodeGraph in one go. The npm package has one program, so `npx @colbymchenry/codegraph@1.6.2 uninstall --yes --location local --keep-cli` removes the setup on a machine without CodeGraph. Remove names that command there.

### Codebase Memory

| Field        | Value                                                                                                     |
| ------------ | --------------------------------------------------------------------------------------------------------- |
| ID, category | `codebase-memory`, Code search                                                                            |
| Upstream     | https://github.com/DeusData/codebase-memory-mcp, MIT                                                     |
| Method       | `script`, tested version 0.12.1                                                                           |
| Install      | Linux and macOS: `curl -fsSL https://raw.githubusercontent.com/DeusData/codebase-memory-mcp/main/install.sh \| bash` |
|              | Windows PowerShell: `irm https://raw.githubusercontent.com/DeusData/codebase-memory-mcp/main/install.ps1 \| iex` |
| Detection    | `codebase-memory-mcp --version`                                                                           |
| Setup        | None. The installer configures agents                                                                     |
| Uninstall    | Linux and macOS: `codebase-memory-mcp uninstall --yes`                                                    |
|              | Windows PowerShell: `codebase-memory-mcp uninstall --yes --dir "$env:LOCALAPPDATA\Programs\codebase-memory-mcp"` |
| Integration  | Marked block with `/<mainRoot>/memory/archived/` in `.cbmignore`                                          |

Evidence, checked on 17 November 2026 at tag v0.12.1. What the installer adds to each agent was checked on 29 December 2026 at the same tag:

- The [README](https://github.com/DeusData/codebase-memory-mcp/blob/v0.12.1/README.md) documents the `curl … install.sh | bash` one-line installer and `codebase-memory-mcp uninstall`, and says `install` configures every coding agent it detects.
- The README also lists what `install` writes for each agent in the person's account: the server entry, instructions, skills, sub-agents and hooks, where the agent supports them. In Claude Code the hooks run at session start, when a sub-agent starts, before searches and shell commands and after a file is read. The plan names all of these.
- [`install.sh`](https://github.com/DeusData/codebase-memory-mcp/blob/v0.12.1/install.sh) downloads the latest release into `~/.local/bin` and runs `codebase-memory-mcp install -y --force --dir=…`. It accepts no version option.
- [`install.ps1`](https://github.com/DeusData/codebase-memory-mcp/blob/v0.12.1/install.ps1) downloads the latest release into `%LOCALAPPDATA%\Programs\codebase-memory-mcp` and runs the same `install`. It reads no parameters through `iex` and doesn't prompt.
- The README's Windows one-liner uses `scripts/setup-windows.ps1`, which prompts before it edits PATH and Claude Code settings. Open Forge runs commands without input, so it uses `install.ps1`.
- `codebase-memory-mcp update` is the tool's own update command. It checks its flags and prints the command to run, because updates go through the install script beside the binary.
- Both scripts end by telling the person to restart the coding agent, and `install.ps1` the terminal too. The README then says to ask the agent to index the project. The next step names all three.
- The binary's `install` adds its folder to the user PATH on Windows and to a shell profile elsewhere, but only when it placed the binary itself. The plan says so.
- `uninstall` removes the binary, its PATH entry and every agent entry, and keeps indexes unless `--delete-indexes` is passed. Its default folder is `~/.local/bin`, so the Windows command passes the `install.ps1` folder.
- The installers always fetch the latest release. `CBM_DOWNLOAD_URL` could point them at a tag, but upstream documents it as a testing override, so V1 doesn't use it. The plan says that the newest release is installed and names the tested version.

## Requirements

`npm` is present when `npm --version` exits 0. `script` is present when `curl --version` and `bash --version` exit 0 on Linux and macOS, and when the PowerShell that runs the install starts on Windows.

## Process host

`IToolProcessHost.RunAsync` takes a command, the workspace root, a time limit and a cancellation token. It returns whether the process started, its exit code, whether it timed out and the last 8 KiB of combined output.
Standard input is closed. The environment is inherited.
In text output, the step runner names each install, setup and uninstall command on stderr before it asks the host to run it. Detection and requirement probes aren't named.
On Windows the host sets `NoDefaultCurrentDirectoryInExePath` and starts PowerShell by its full path, so a file in the workspace root never runs in place of a program on PATH.
Timeout or cancellation kills the whole process tree.
Detection and requirement probes have 15 seconds. Install, setup and uninstall commands have 15 minutes.
The report shows the last 20 lines of a failed command's output, and the warning and backup lines of a finished one.

## Integration edits

Integration edits are pure byte functions in the Framework:

- JSON union parses with `JsonNode`, adds the marker and the pattern when the pattern is missing and writes indented JSON. It keeps other members and their order, like the settings writer. It also keeps the file's line ending, indentation, last line and readable characters, so in a normally laid out file only two lines are new. Removal deletes a marker and the pattern right after it, and deletes a file left as `{"exclude": []}` with no other member.
- Marked block finds exactly one start marker line and one end marker line. Adding appends the block at the end of the file. Removal deletes the markers, the pattern and blank lines between them. It keeps other lines and deletes a file left empty.

The markers replace a record. The settings only say that a project uses a tool, not whether Install wrote the pattern or found it there. A record of that would need a new field in the settings or the lock, and it would go stale when a person edits the file. A marker travels with the line, survives a merge and tells a reader why the line is there.

Malformed JSON, a byte order mark, a non-array `exclude`, or duplicated, partial or reversed block markers are conflicts.
The JSON writer can't keep comments, so a file with comments is left alone. This is rare, because [CodeGraph itself](https://github.com/colbymchenry/codegraph/blob/v1.6.2/src/project-config.ts) ignores a `codegraph.json` with comments.

## Settings

Settings schema v6 adds `tools`, an array of unique tool IDs. Earlier schemas don't define it, and every older key keeps its meaning.
Two branches that each add a tool can conflict in this list. When a merge leaves the list in the file twice, every Tool command stops and names it, because neither list is complete. The rule for all settings is in [Authored settings](../contracts/shared/workspace-permissions/interface.md#authored-settings).
Adding and removing an ID use the settings codec's object-model edit, which keeps unknown keys and their order.

## Write path

Planning reads each target's bytes and expectation. After the commands run, Install reads the targets again and plans its changes from those bytes. It keeps the changes to files that the accepted plan named, and reports any other change as `plan-changed` without making it. The workspace lock isn't held while the tool's commands run.
The application acquires the workspace lock as other writing commands do, prepares one recovery bundle for its targets, revalidates each expectation and applies each change through `FileChangeApplier`.
A changed target is `target-changed-during-apply`. A verified run deletes its recovery bundle. A failed run keeps it and reports its path.

## Tests

- Unit tests in the Framework project cover the integration edits and the settings `tools` edits.
- Integration snapshot tests cover `tool list`, `tool install` and `tool remove` through the composed CLI with a fake process host.
- Integration tests run small harmless commands through the real process host on each platform's shells.
- EndToEnd covers Tool help only.

## Accepted decisions

The maintainer accepted these on 18 November 2026:

1. A detected tool, at any version, skips its install command, and the plan shows that version.
2. Codebase Memory isn't pinned. Its installers fetch the latest release, and 0.12.1 is the tested version. `CBM_DOWNLOAD_URL` stays unused because upstream calls it a testing override.
3. Codebase Memory's own installer adds its folder to PATH. Open Forge never edits PATH itself, and the plan says so.
4. On Windows, Codebase Memory installs through `install.ps1`, which takes no input, rather than the interactive `setup-windows.ps1`.
5. CodeGraph uses its own default targets with `--location local`, as the evidence above shows.
6. In the plan, a setup command's effect and notes sit on their own indented lines under the command.
7. Remove applies Open Forge's own changes without a plan question and asks only about the tool's uninstall. `--dry-run` previews both.
8. Install stops in a folder without `.agents`, because the tools list has nowhere to go.

## Parked ideas

Draft PR #32 keeps the fuller round-2 design and its records. These ideas moved out of V1:

- Verified downloads, SHA-256 pins, private Node runtimes, launchers and PATH setup.
- Tool settings, such as turning CodeGraph telemetry off, and their previous values.
- Agent client root tables and the native plan reader.
- The `inspect`, `status` and `update` commands, version profiles and the profile digest.
- The project tool lock and machine state.
- pnpm, Yarn and bun.
