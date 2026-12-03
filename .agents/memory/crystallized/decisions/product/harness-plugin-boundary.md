---
open-forge:
  description: Open Forge ships an optional harness plugin that delivers only deterministic routing context, and leaves prompt-time relevance to a separate search tool such as rune
  tags: [Memory, Decision, CurrentTruth, Product, Plugin, Hook, Boundary, Search]
---

# Harness Plugin Boundary

## Context

Every Open Forge loading rule depends on the agent choosing to follow the loader. Weaker agents can skip required startup files even after `open-forge context` returns them. Claude Code, Codex, and GitHub Copilot all offer plugins with hooks that can add context at session start, around tool calls, and at subagent start.

Hooks could also inject material chosen by searching the prompt's meaning, the way CodeGraph adds a prompt hook. Choosing material by meaning is a search tool's job, not the CLI's routing contract.

## Decision

The maintainer accepted this boundary on 2026-11-22.

Open Forge ships an optional plugin for Claude Code, Codex, and GitHub Copilot. The plugin delivers only what the routing contract determines: the startup set, sources returned after compaction, `applyTo` rules for files the agent reads or edits, and facts about loaded sources, such as a change on disk. The CLI computes all of it from the workspace files.

Choosing possibly relevant files for a prompt is relevance judgment. It belongs to a separate search tool, such as rune, which can ship its own prompt hook.

## Rationale

- Injected context can't be skipped the way a required read can, which addresses the dropped-read gap directly.
- Deterministic delivery keeps Open Forge's promise that tools reduce cost without becoming privately authoritative, and it needs no index, model, or runtime beyond the CLI.
- Relevance ranking needs an index and judgment that the routing contract deliberately leaves out. Keeping it in a separate tool lets users install it only when it helps them.

## Consequences

- The workspace means the same without the plugin, and nothing in the Framework depends on it.
- The plugin adds context but never blocks a tool call, a prompt, or a stop.
- A search tool's prompt hook and this plugin can run side by side. The search tool should leave out what the plugin already delivers, which it can learn from `open-forge context`.
- Open Forge doesn't generate harness-native rule files, such as `.github/instructions/*.instructions.md` or `.claude/rules/*.md`. The Framework stays harness-agnostic, and the plugin delivers rules through hooks only. The maintainer decided this on 2026-11-30.
- The plugin also points at on-demand sources whose `applyTo` matches a working file but that routing doesn't load, by path and without their text. These pointers are deterministic routing facts from `open-forge context`, not relevance ranking, so they fit this boundary.
- `applyTo` matching is case-insensitive, like an IDE's glob search. The maintainer decided this on 2026-11-30. The CLI and the loader match case-insensitively once PR #53 lands. The plugin's pre-filter already ignores case, so it stays a superset of the CLI's matches either way.

## Related

- [Harness plugin architecture](../../documents/plugin/architecture.md)
- [Harness plugin session behavior](../../documents/plugin/session-behavior.md)
- [Product direction](product-direction.md)
