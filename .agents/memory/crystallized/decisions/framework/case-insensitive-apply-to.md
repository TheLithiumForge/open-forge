---
open-forge:
  description: Why applyTo patterns match working paths case-insensitively while pattern identity, route identities and loading tags keep their case
  tags: [Memory, Decision, CurrentTruth, Framework, Routing, Loading]
---

# Case-Insensitive applyTo Matching

## Context

`applyTo` patterns decide which conditioned sources apply to a working file. The first glob analysis chose case-sensitive matching on every host as safe common ground. In practice, users expect `**/*.cs` to match `Order.CS`, as glob search does in VS Code and other IDEs, and a missed match silently drops required rules.

## Decision

On 2026-11-30, the maintainer accepted case-insensitive `applyTo` matching. Literal characters, `?`, `*`, `**`, class members, negated classes and ranges match working paths regardless of case, on every host. Comparison is ordinal and culture-invariant. A range also matches a character whose invariant uppercase or lowercase form falls inside it, so `[a-c]` matches `B`.

Only matching changes. Pattern sets still compare their authored text with ordinal, case-sensitive equality, so `**/*.cs` and `**/*.CS` in the two frontmatter locations remain different sets, as brace shorthand and its expansion already are. Route identities, source references, tag identity and loading-tag recognition (Find's tag queries already ignore case), flag values, working-path identity and the `route inspect` `.gitignore` fallback stay case-sensitive.

## Rationale

Matching what users expect avoids silently skipped context on mixed-case paths and removes a difference from the tools users already know. Keeping set comparison textual keeps metadata identity simple and avoids guessing which spelling to keep. The `.gitignore` fallback follows Git's default rather than applicability.

## Consequences

A pattern may now match more working paths than before, so some conditioned sources start applying to differently cased files. Shipped loader, Skill, help and documentation wording describes the new behavior. The matcher keeps an explicit case-sensitive mode for the `.gitignore` fallback.

## Authoritative Sources

- [Markdown Syntax](../../documents/framework/markdown/syntax.md#file-conditions)
- [Context Technical Design](../../documents/cli/contracts/context/technical-design.md)
- [Route Inspect Behavior](../../documents/cli/contracts/route/inspect/behavior.md)

## Provenance

- Supersedes the case-sensitive recommendation in the archived [glob-scoped loading Analysis](../../../archived/cli-development/analysis/glob-scoped-loading.md).
