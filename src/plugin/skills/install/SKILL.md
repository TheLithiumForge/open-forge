---
name: install
description: Install Open Forge in the current project with the open-forge CLI, after showing the user what it will change. Use when the user asks to set up or add Open Forge, or asks what installing it would do.
---

# Install Open Forge

Open Forge is a small Markdown framework of rules and project knowledge that agents read from `AGENTS.md`. Installing it adds `AGENTS.md`, a `CLAUDE.md` bridge, and an `.agents/` folder, and keeps any text already in those files.

1. Run `open-forge --version`. If the command is missing, tell the user they can install the CLI with `npm install -g @thelithiumforge/open-forge@beta` (Node.js 22.18 or later) or from a native release on the [releases page](https://github.com/TheLithiumForge/open-forge/releases). Stop there. Install the CLI yourself only when the user asks.
2. If `.agents/loader.md` already exists, Open Forge is installed. Say so, and offer `open-forge status` instead of installing again.
3. Preview the recommended setup with `open-forge install --preset minimal --dry-run`. It adds the loader, Directives and Crystallized Memory. Summarize the plan for the user: the files it adds, the files it changes, and what stays out of Git.
4. Mention the other choices in one line each. `--preset essentials` adds Patterns, Skills, and Emerging and Working Memory. `--preset full-core` installs every built-in folder. Running `open-forge install` in their own terminal asks each question interactively.
5. Apply only after the user confirms the plan: `open-forge install --preset minimal --automatic`, or with the preset they chose.
6. Ask the user to review the result with `git status` and `git diff` and commit it. A new session loads the startup context automatically when this plugin is enabled. In Codex, that starts once the user trusts the plugin's hooks in `/hooks`.
