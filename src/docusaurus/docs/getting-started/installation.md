---
title: Installation
description: Install Open Forge in your project, review its changes, and try it with your agent.
---

import Tabs from "@theme/Tabs"
import TabItem from "@theme/TabItem"

# Installation

Setup has three steps: install the CLI, use it to install the Framework into your project, then review and commit the result. The CLI is optional. If you'd rather not use it, skip to [installing the Framework manually](#manually-from-a-clone).

## Quick start

With Node.js 22.18 or later, run:

```sh
npm install -g @thelithiumforge/open-forge@beta
cd /path/to/your-project
open-forge install
```

For a first try, choose the recommended Minimal setup. Keep Root keys unless your workspace already declares another metadata form. Before asking for confirmation, the plan shows your setup: the folders it adds, the ones whose contents stay out of Git, the ones it leaves out, and the metadata form. Check the result with `git status` and `git diff`, including the new files, before committing it.

Already have `AGENTS.md` or `CLAUDE.md`? Install adds a marked Open Forge section and keeps your existing text. It also creates the selected context files under the chosen folder, `.agents` by default. To experiment without touching your checkout, [try it in a separate clone](#try-it-and-undo-a-trial).

Continue with the [ten-minute guide](ten-minute-guide.md) to try a task, add a rule, and save a useful fact. Installing is a setup step. Your agent doesn't repeat it at startup. The base works without Extensions or a chosen workflow.

## Try it and undo a trial

Save your current work before installation. Use a Git commit or a separate backup for tracked changes, and copy untracked or ignored files you need to preserve. Keep the install plan and compare the result with that baseline using `git status` and `git diff`.

For a trial, clone your local repository into a separate folder and install there. The clone contains committed files. Copy any additional local files needed to run the project, then use the quick-start commands in the clone. Your original checkout stays unchanged.

To undo an installation in the original checkout, compare the install plan with your saved baseline. Restore the tracked files changed by the trial and remove only the files it added. Keep any work you want before removing trial files. Do not delete an existing `.agents/` tree wholesale. Git cannot recover files or changes you never saved.

For individual managed-file removals or conflicts, read the [Install reference](/guides/cli#install) and [Remove reference](/guides/cli#remove).

## Choose the context folder

Before route choices, the wizard asks "Where should Open Forge keep its context files?" with `.agents` as the default. This folder is the main root. To answer without the question, use `install --main-root <folder>`. The folder can be new or already hold files, such as an existing `docs` folder:

```sh
open-forge install --main-root docs --preset minimal --dry-run
# Review the plan, then apply the same selection.
open-forge install --main-root docs --preset minimal --automatic
```

Right after this question, a fresh interactive install asks "Do you also want Open Forge to maintain a folder of your own docs?". Enter an existing folder, such as `docs`, to register it as an outside route after the Framework files, or press Enter to skip. [Your own docs](your-own-docs.md) explains what the registration does.

Files already in the folder stay as they are. If it already has a `README.md`, Install keeps it and leaves the Framework guide out, and `open-forge help concepts` prints the guide's file formats instead.

The loader, guide and ordinary categories use the chosen folder. Skills stay at `.agents/skills`, settings at `.agents/open-forge.json` and ownership at `.agents/open-forge.lock.json`. The host files `AGENTS.md` and `CLAUDE.md` stay at the workspace root and point to the selected loader. The runtime folder `.open-forge-state/` also stays at the workspace root.

Previews, JSON output and unattended runs never ask. Older CLIs do not support custom roots. Relocating an established installation is not available yet, including through `--configure`. Editing `mainRoot` moves no files. See the [CLI reference](/guides/cli#context-folder) for settings and mismatch behavior.

:::note[Path examples on this site]

Path examples on this site use the default `.agents` context folder. With a custom folder, use your folder's path where a page spells one out. Short route IDs, Memory states and loading rules stay the same.

:::

## Choose the installed routes

After choosing the context folder, the first interactive install offers four route choices:

| Choice     | What it supplies                                                                                                                   |
| ---------- | ---------------------------------------------------------------------------------------------------------------------------------- |
| Minimal    | Directives and Crystallized Memory, the loader, the guide for people and the managed sections in `AGENTS.md` and `CLAUDE.md`       |
| Essentials | Everything in Minimal, plus Patterns, Skills and Emerging Memory, and Working Memory with private contents and a shared entrypoint |
| Full Core  | Every built-in category and Memory state, with no Install-owned Git-ignore entries                                                 |
| Custom     | One list of every built-in category and Memory state, where you mark each one to add, add and Git-ignore, or leave out             |

Essentials omits Guidance, Maps, Templates, and Archived Memory. You can add them later. Full Core includes the base categories, not optional Extensions or an agent runtime. Each preset includes the one before it. Minimal suits an existing repository: your rules and accepted knowledge get a home, and you link the documents you already have from the loader. Add folders with `--route` when you need them, such as `open-forge install --configure --preset custom --route memory/working=git-ignore`.

Essentials keeps new Working records out of ordinary Git commits and leaves `_working.md` eligible for sharing. Already tracked files stay tracked. Generated `Entries` omit private contents. You can find and read local records with the CLI or your normal file tools. Commit the entrypoint and `.agents/open-forge*.json` files to share the route and its settings. The same sharing policy applies to any Custom route marked `~`. Git-ignore controls ordinary sharing, not local access.

Custom shows one list, starting from your current choices in an existing workspace, or Essentials in a fresh one. Press `+`, `~` or `-` to set the focused row, then press Enter. Cancelling before the plan is applied leaves files and settings unchanged. Two of the marks do more than add a category:

- **`-` leave out** omits supplied defaults and releases their Framework management. Existing files, notes, and overwrite companions stay in place and remain routable.
- **`~` add, keep contents out of Git** installs the route, records its sharing policy, then ignores its contents with an exception for its entrypoint. Other Git-ignore rules stay yours.

[Setup choices](/guides/cli#setup-choices) covers the other keys, terminals that can't read keys and the `--route` flags for scripts.

## Choose the frontmatter form

Open Forge writes a file's metadata as root fields or under an `open-forge:` mapping. Pick one form for your workspace. Both stay readable in every workspace:

<Tabs groupId="frontmatter-form">
<TabItem value="root" label="Root" default>

```yaml
---
description: C# rules
tags: [Directive, LoadNow]
applyTo: ["**/*.cs"]
---
```

</TabItem>
<TabItem value="scoped" label="Scoped">

```yaml
---
open-forge:
  description: C# rules
  tags: [Directive, LoadNow]
  applyTo: ["**/*.cs"]
---
```

</TabItem>
</Tabs>

Root keys are the recommended first choice unless settings already declare another preference. Choose the scoped form when other tools already use top-level frontmatter keys in your files. `--frontmatter root` or `--frontmatter scoped` supplies the choice without its question. The [CLI reference](/guides/cli#setup-choices) defines metadata precedence and unattended combinations, and [metadata and file conditions](/guides/cli#frontmatter-and-metadata) explains how fields are read.

## Configure an existing workspace

To change an installed setup, follow [Change your setup choices](grow-your-framework.md#change-your-setup-choices). The how-to covers the wizard, changing only the metadata form, and previewing a preset change.

<details>
<summary>Other installation methods and existing-workspace details</summary>

## 1. Install the CLI

The routes below go from least to most setup.

### From npm

Needs Node.js 22.18 or later.

```sh
npm install -g @thelithiumforge/open-forge@beta
```

The next release also adds `npm install -g open-forge@beta`. This alias depends on the scoped entry package at the same version. The entry package selects one native platform package, which holds the executable, its license and `THIRD-PARTY-NOTICES.txt`. Install one entry name or the other globally because both provide the `open-forge` command. Use the scoped command until the alias is published.

### From PyPI

PyPI wheels start with the next release, after trusted publishing is configured. They need Python 3.9 or later. After publication, install the beta with pipx:

```sh
pipx install --pip-args=--pre open-forge
open-forge --version
```

To run it with uv, use `uvx --prerelease allow open-forge --version`. Stable releases work with `pipx install open-forge` and `uvx open-forge`.

PyPI has one wheel per platform, and pip or uv picks the one that matches your system. Each wheel holds the same native executable as npm, its license and `THIRD-PARTY-NOTICES.txt`. It puts the executable straight on your PATH, so Python doesn't start when you run `open-forge`. Installation performs no source build or separate binary download. Wheels cover Windows, macOS and Linux on x64 and ARM64. Linux needs glibc 2.39 or later. macOS needs macOS 15 or later.

### From a GitHub release

No Node.js needed. Download `open-forge-<version>-<platform>.tar.gz` from the [releases page](https://github.com/TheLithiumForge/open-forge/releases). The platform is one of `linux-x64`, `linux-arm64`, `osx-x64`, `osx-arm64`, `win-x64`, or `win-arm64`.

Check the archive against the release's `SHA256SUMS`, then extract it. On Linux, for example:

```sh
sha256sum --check --ignore-missing SHA256SUMS
tar -xzf open-forge-<version>-linux-x64.tar.gz
```

The archive holds a single `open-forge` executable (`open-forge.exe` on Windows), its license and `THIRD-PARTY-NOTICES.txt` with the licenses of the code built into it. Put it on your `PATH`, or keep it in your repository (for example as `tools/open-forge`) and run it as `./tools/open-forge`.

### From source

Clone the repository and follow the [local setup guide](/guides/development#link-the-native-cli-locally) to build and link the CLI.

## 2. Install the Framework

Your [route choice](#choose-the-installed-routes) decides which files you get. [What you install](../intro.md#what-you-install) lists all of them.

The CLI records what it manages so it can update those files later.

New installations use visible managed boundaries in `AGENTS.md` and
`CLAUDE.md`. Keep your own instructions before or after the managed section.
For example, with the managed text shortened:

```md
# Project instructions

Keep project-specific instructions here.

# Open Forge

Open Forge provides the working rules and context for this workspace.

Before you start or resume a task, read `.agents/loader.md` and follow it until the task is done...

**End of Open Forge managed section.**

# More project instructions

Keep additional project-specific instructions here.
```

### With the CLI

From your project:

```sh
open-forge install --preset essentials --dry-run
open-forge install --preset essentials
```

Naming the preset previews that exact selection without setup questions. The second command asks about frontmatter unless a flag or declared preference supplies it, then shows the plan and asks before it writes. Use `full-core` instead when you want every built-in route. Add `--frontmatter root` or `--frontmatter scoped` to select the form explicitly. An explicit preset or form in an already installed workspace also needs `--configure`.

If your project already has `.agents/`, Install can safely adopt what you have in the
standard routes you chose, without `--force` or a migration flag. The plan shows the
migration paths:

- On a first installation, a file of yours can already sit where a chosen route needs its
  entrypoint, such as `.agents/guidance/_guidance.md`. Install moves its content to
  `_guidance.overwrite.md`, an [overwrite companion](../concepts/customizing.md#overwrite-companions),
  and installs the Framework file in its place. Existing overwrite content is kept after it.
- If you chose Skills, Install fills in missing metadata and navigation for your compatible
  native Skills outside excluded paths. Their bodies and support files stay as they are. If
  you add a downloaded Skill later, run `open-forge install` again while the managed
  Framework still matches your CLI.

[Adopt an existing workspace](/guides/cli#adopt-an-existing-workspace) has the details.

After upgrading the CLI in an already managed project, update the Framework files too.
Update replaces managed files you edited, and Git can't recover edits you never saved.
Commit or back up the edits you want to keep, then run `open-forge update --dry-run`,
review it and run plain `open-forge update`. It also adopts compatible native Skills.

Update does not establish management, so use the install commands above for a first
install into an unmanaged project, even when `.agents/` already exists.

### Manually, from a clone

No CLI needed. The Framework is complete in [`src/open-forge`](../../../open-forge/). Clone the repository and copy it into your project. This gives you Full Core, which you can adapt by hand:

```sh
git clone https://github.com/TheLithiumForge/open-forge.git
cp -R open-forge/src/open-forge/.agents /path/to/your-project/
cat open-forge/src/open-forge/AGENTS.md >> /path/to/your-project/AGENTS.md
```

If your harness reads `CLAUDE.md`, append `open-forge/src/open-forge/CLAUDE.md` to your project's `CLAUDE.md` as well. If the project already has a `.agents/` folder, merge the two by hand instead of copying over it. For the smallest setup, copy only `.agents/loader.md` and `.agents/README.md`, then replace the loader's `Entries` with `- none - No entries - #Empty` before you add your own links.

If an existing host still uses the legacy `<!-- open-forge:start -->` and
`<!-- open-forge:end -->` pair, you do not need to migrate it by hand.
[Update](/guides/cli#update) converts it under its normal rules and keeps the content outside the recognized managed section.

## 3. Review and commit

Whichever route you took, review the result with `git status` and `git diff`, then commit it. A fresh install adds new files, which `git status` lists and `git diff` alone doesn't show. That's the whole setup.

The first successful CLI install also explains the next agent step. If your agent tool does not read `AGENTS.md` on its own, ask it to read that file first, then give it a normal task.

Installing and updating are things you do when maintaining the workspace. Agents don't repeat them at startup.

:::tip[Read the files once]

The installed files are short, and they become the instructions your agents are asked to follow. Read them once now, and again after each update. They're also yours: add, adapt, replace, or remove the defaults as your needs change.

:::

</details>

## Add Extensions (optional)

Extensions are optional packages of more files, such as Planning for Decisions and Checkpoints, or Development for review and debugging workflows. At startup, an installed Extension adds at most its one-line entries to the entrypoints that already load, as [Startup visibility](../extensions/index.md#startup-visibility) explains. Once the Framework is in place, preview a package before you install it:

```sh
open-forge extension list --available
open-forge extension install development-toolkit --dry-run
```

The [Extensions](../extensions/index.md) section explains what each package installs and what every file is for.

**Next:** [Ten-minute guide](ten-minute-guide.md).
