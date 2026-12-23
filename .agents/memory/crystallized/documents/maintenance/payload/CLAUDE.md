---
open-forge:
  description: Current maintenance contract for the Claude Code bridge to the canonical AGENTS.md entry and Open Forge loader
  tags: [Memory, Document, CurrentTruth, Evergreen, Maintenance, Governance, Payload, Bridge, ClaudeCode]
---

# Claude Code Bridge Maintenance Contract

## Source

[`src/open-forge/CLAUDE.md`](../../../../../../src/open-forge/CLAUDE.md) is the canonical installed bridge for Claude Code. The repository [`CLAUDE.md`](../../../../../../CLAUDE.md) dogfoods the same managed block.

The [source and packaging decision](../../../decisions/framework/source-and-packaging.md) is authoritative for keeping [`AGENTS.md`](AGENTS.md) canonical while provider-native imports make required baseline loading cheaper and more reliable.

## Contract

- The [AGENTS entry contract](AGENTS.md#contract) remains the canonical root instruction contract. Its rules for the managed block's heading and footer, legacy input and dogfood copy apply to the bridge too.
- Between the heading and the footer, the bridge contains only the exact `@AGENTS.md` import and the exact `@.agents/loader.md` import as ordinary Markdown.
- The [loader maintenance contract](agents/loader.md) governs the detailed Open Forge contract imported directly by the bridge.
- Direct loader import removes an agent-decided read step without copying either canonical source into `CLAUDE.md`.

### Installation

- The bridge follows the [managed root entry pattern](../../../../../patterns/open-forge/managed-root-entry.md), implemented by the [native Install command](../../../../../../src/cli/operations/OpenForge.Cli.Operations/Commands/Install/InstallOperation.cs).

### External Contract

- [Claude Code](https://code.claude.com/docs/en/memory#import-additional-files) loads `CLAUDE.md`, expands both imports, and resolves their relative paths from the bridge file.

## Verification

- The [AGENTS entry contract](AGENTS.md#verification) lists the tests and the dogfood comparison for both hosts.
- Recheck the linked Claude Code documentation when bridge syntax or loading behavior changes.
