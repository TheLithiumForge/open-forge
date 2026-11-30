---
open-forge:
  description: Why context --for lists unloaded sources whose applyTo matches as pointers, visible ones by default and the whole workspace by flag
  tags: [Memory, Decision, CurrentTruth, Framework, Routing, Loading, CLI]
---

# On-Demand Matches In Context

## Context

`applyTo` only filters. An entry with a matching condition but no loading tag stays on demand, so `context --for` loads nothing for it and, until now, never mentioned it. A reader who relied on the command saw only what loaded and could not tell that a matching rule scope, such as `directives/csharp/_csharp.md` with `applyTo: ["src/**/*.cs"]` and no loading tag, was one selection away. The resolver already evaluated every visible entry's condition chain and dropped the ones without a loading tag.

## Decision

On 2026-11-30, the maintainer accepted these choices:

- `context` reports unloaded sources whose complete `applyTo` chain matches a supplied working path in `data.onDemandMatches` and in a text section after the sources. They are pointers, never loaded bodies. Loading rules, narrowing, status, findings, limitations and exit codes stay as they are.
- The field name is `onDemandMatches`. It is present whenever `--for` is given, empty when nothing matches, at every detail level.
- `--on-demand-matches visible` is the default. It lists entries that a loaded catalogue exposes, that carry no loading tag that would select them, and that are not loaded.
- `--on-demand-matches workspace` lists every routed source in the workspace whose condition chain matches and that is not loaded, including descendants of scopes nobody selected. Sources with no condition anywhere in their chain never appear.
- `workspace` uses the same source universe as Find by default. Archived Memory stays in it, because routing gives Archived no special meaning and Find already returns archived sources. Its tags, such as `#Historical`, tell the reader how to treat a match.

## Rationale

A pointer costs one line and keeps the reader's choice explicit, while loading the body would silently widen required context and break the rule that conditions only filter. The visible default stays inside the routes the reader already selected, so it never reveals a hidden scope. The `workspace` flag answers the broader question without making it the default, and Find stays the tool for searching by tags or headings. Following Find's universe keeps the two commands consistent and avoids hard-coding one Memory state into routing.

## Consequences

Loader guidance says that a scope which must load for matching files needs `#LoadNow` and `applyTo`, and that an entry with `applyTo` but no loading tag stays on demand and appears under on-demand matches. Text output gains one section only when there are matches. Consumers of the JSON envelope see a new optional field.

## Authoritative Sources

- [Context Interface](../../documents/cli/contracts/context/interface.md#path-scoped-applicability)
- [Context Behavior](../../documents/cli/contracts/context/behavior.md#working-path-applicability)
- [Context Technical Design](../../documents/cli/contracts/context/technical-design.md#path-scoped-applicability)
