---
title: Developer tools
description: Install supported code-search tools with their own installers and set them up for a project in one step.
---

# Developer tools

Open Forge can install a few supported developer tools for you and set them up for your project. It uses each tool's own install command and its own setup, then adds one small change of its own: it keeps archived Open Forge memory out of the tool's index, so search results stay current.

The project lists the tools it uses in `.agents/open-forge.json`. A teammate who clones the project runs one command to install the ones they're missing.

## See what's available

```sh
open-forge tool list
```

Each row shows the tool's ID, how it installs (`npm` or `script`), whether this project uses it and the version on your machine. Today both tools are in the Code search category:

- **CodeGraph** (`codegraph`) installs with npm and works per project. It adds itself to the coding agents set up in your project, or to Claude Code if it finds none.
- **Codebase Memory** (`codebase-memory`) installs with its own script and works for your whole account. It adds itself to every coding agent it finds and adds its folder to your PATH.

## Install a tool

Preview first. Open Forge only checks which versions you have and changes nothing:

```sh
open-forge tool install codegraph --dry-run
```

Then run it without `--dry-run`. Open Forge shows the same plan and asks before it does anything:

```text
Open Forge will run these commands to install CodeGraph:
  npm i -g @colbymchenry/codegraph@1.6.2
      Installs the codegraph command on this machine, for every project
  codegraph install --yes --location local
      Adds CodeGraph to the coding agents set up in this project, or to Claude Code if it finds none
      It writes to project files your team may share, such as .mcp.json, .claude/settings.json and AGENTS.md
      In Claude Code, it lets CodeGraph's tools run without asking
      It also adds a Claude Code hook, a command that runs on each prompt you send and can add matching code to it
      CodeGraph sends anonymous usage statistics, starting with this setup
      To send none, set CODEGRAPH_TELEMETRY=0 before you install, and run codegraph telemetry off afterwards
Then Open Forge will make these changes:
  codegraph.json           Keep archived Open Forge memory out of the graph
  .agents/open-forge.json  Add codegraph to this project's tools
Continue? [y/N]
```

The lines under a command say what it changes. CodeGraph writes to files that teams usually commit. Once you commit them, what you accept here also reaches your teammates.

`codegraph telemetry off` only stops what CodeGraph sends later. To send nothing at all, set the variable in the same terminal first, with `export CODEGRAPH_TELEMETRY=0`, or `$env:CODEGRAPH_TELEMETRY = "0"` in PowerShell.

Codebase Memory's plan looks like this on Windows:

```text
Open Forge will run these commands to install Codebase Memory:
  irm https://raw.githubusercontent.com/DeusData/codebase-memory-mcp/main/install.ps1 | iex
      Sets up Codebase Memory in every coding agent it finds, for your whole account and not only this project
      In those agents it adds instructions, skills, sub-agents and hooks. A hook is a command that runs on its own while the agent works
      It adds its folder to your PATH
      It installs the newest release. Open Forge was tested with 0.12.1
Then Open Forge will make these changes:
  .cbmignore               Keep archived Open Forge memory out of the index
  .agents/open-forge.json  Add codebase-memory to this project's tools
Continue? [y/N]
```

After you say yes, Open Forge names each command when it starts, so you can see what a slow download is doing. The report follows when everything is done. It ends with a `Next:` line that says what's left for you:

- **CodeGraph** - run `codegraph init` in your project to build its index, then restart your coding agent.
- **Codebase Memory** - open a new terminal, restart your coding agent and ask it to index the project.

Until you do this, the tool finds nothing in your project. The index stays on your machine, so each teammate does it once too.

If npm isn't installed, Open Forge stops before running anything and tells you to install Node.js, which includes npm. For a script install it checks for curl and bash, or for Windows PowerShell on Windows.

If the tool is already installed, Open Forge keeps its version, shows its update command and still runs the tool's setup, which repairs it. If a command fails, Open Forge stops, shows the command's exit code and the end of its output, and leaves its own changes unmade.

Install works in a folder where Open Forge is installed, because it records the tool in `.agents/open-forge.json`. Run `open-forge install` first in a new project.

On Windows, CodeGraph's setup can't run in a network folder such as `\\server\share\project`. Map the folder to a drive letter and run the command from that drive. If the project is in WSL, run Open Forge inside WSL.

## Set up a teammate's machine

After cloning a project that already lists its tools, run:

```sh
open-forge tool install
```

This installs only the listed tools that are missing on your machine. The project is already set up, so it doesn't rerun any tool's setup.

If two branches each add a tool, the `tools` list in `.agents/open-forge.json` can end up in the file twice after a merge. Open Forge then stops and says so. Combine both lists into one.

## Update or remove a tool

Open Forge doesn't update a tool that's already installed. Use the tool's command instead:

- **CodeGraph** - `codegraph upgrade`.
- **Codebase Memory** - `codebase-memory-mcp update`, which prints the command to run.

To stop using a tool in a project:

```sh
open-forge tool remove codegraph
```

Open Forge removes its own changes first. It only takes out lines that carry its marker, so your own exclusions stay. Then it explains what the tool's own uninstall does and asks whether to run it too. The answer defaults to no, so the tool stays installed unless you say yes.

If the tool isn't on your machine, Open Forge can't run its uninstall. CodeGraph's setup can still be in your project's files then. The report ends with an `npx` command that takes it out without installing CodeGraph.

## What Open Forge doesn't do

Open Forge doesn't edit your PATH, install runtimes such as Node.js or change a tool's own settings. A tool's own installer may do some of these, and the plan says so before you agree. The [command reference](/guides/cli#developer-tools) has every option.
