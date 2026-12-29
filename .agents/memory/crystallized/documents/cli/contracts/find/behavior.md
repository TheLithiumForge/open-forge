---
open-forge:
  description: Accepted current technology-neutral operation flow, coverage mechanics, and conformance for `find`
  responsibility: Define how a conforming implementation resolves, inspects, aggregates, and forms the typed result consumed by `find` renderers
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Find, Behavior, Discovery, Determinism, Coverage, CurrentTruth]
---

# Find Behavior Contract

`find` finds Markdown sources by tags, headings or file conditions.

See the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

Carry the observed layout through inventory, selection and result projection. Default selection spans both primary content locations, eligible registered outside inventory and active included files. Registered unlisted files remain discoverable. Preserve exact outside identities, included aliases and authored row applicability independently from inventory membership.

## Status And Authority

This file is the current Crystallized authority for the technology-neutral
`find` Behavior Contract. This contract does not claim
executable behavior.

A conforming implementation can use different libraries or organize its code
differently. It must give you the same [public results](interface.md).
See the [Technical Design](technical-design.md) for the chosen implementation.

## Operation Invariants

Bare inventory and filtered searches use the same resolved request and
source universe in one flat operation. With the same
inputs, it must produce the [same results](interface.md#purpose), including
the same ordered evidence on repeat calls.

The operation is read-only. Collecting or rendering results never grants
permission to change the workspace. Even with source filters, `find` saves no
index, graph, receipt, session, selector cache or repair files. See the
[limits on discovery](interface.md#non-goals).

## Implementation Checks

Implementation evidence must cover all [public checks](interface.md#public-verification)
and [filter checks](interface.md#filter-specific-public-verification).
This includes deterministic enumeration of every eligible source class, tag
comparison independent of culture (including Turkish), exact authored spelling
and ATX and Setext heading recognition at every level.

Direct tests should check predicate parsing, comparison, aggregation, region
selection, structural heading extraction, body-tag scanning, ordering and
semantic results. Integration tests should use real temporary workspaces and
filesystem state to check source limits and inspection.

## Deterministic Conformance Responsibilities

These responsibilities describe what the implementation must do. You can
combine them or change their order without creating separate modules or
runtime stages. Follow the Interface and check each fact's prerequisites
before reporting it.

### Operation flow

- Validate the command, operands, flags, defaults, repetitions and conflicts
  against the [input rules](interface.md#syntax-and-inputs). Invalid requests
  produce `invalid-input`.
- Resolve the workspace and record how it was chosen. Check both the path
  and the physical location before determining the [source universe](interface.md#workspace-and-source-universe).
- Enumerate fresh candidates on every call. Record each candidate's exact identity
  and inspection outcome so navigation, timing or a missing index can't
  hide an eligible source.
- Group each valid overwrite with its base. Keep both physical layers in
  [source order](interface.md#logical-sources-and-overwrite-framing).
- Check each candidate's bytes and containment before inspecting its layers.
  Record unreadable files, invalid UTF-8, malformed input, ambiguous identities,
  orphaned overwrites and unsafe candidates as findings. Never invent a
  standalone source or guess an unavailable fact.
- Parse frontmatter and body for each readable layer. Keep source order,
  physical layer, exact path, source locations, visible inline content and
  structural heading boundaries for [tag](interface.md#public-tag-matching)
  and [heading](interface.md#public-heading-matching) matching.
- Resolve `--within` to ordered [search regions](interface.md#search-regions).
  Record missing sections and identify unsupported or ambiguous evaluations.
- Evaluate only the requested tag or heading predicates in each selected
  region of each readable physical layer. For each match, record an occurrence
  with its authored spelling and source evidence. Don't search serialized or
  hidden content a second time.
- Group occurrences by logical source and predicate. Keep each occurrence's
  physical layer, region, path, location and spelling. Apply the
  [predicate requirement](interface.md#predicate-requirement) across layers.
- Combine each candidate's inspection result with workspace, layer and section
  findings. Account for every effective candidate before reporting completion.
  If an unresolved fact could add a match, you can't report completion.
  You can keep independently verified safe matches under the
  [status rules](interface.md#semantic-results).
- After grouping the sources and before rendering, remove duplicates and
  apply the [public order](interface.md#section-findings-and-public-ordering).
- Select the requested view and [content](interface.md#content-projection) from
  the grouped result. Record missing content without rerunning matching.
- Build one typed result from the resolved request and the facts you checked.
  Include the [required fields](interface.md#structured-result-fields).
  Both renderers read that result without repeating selection, enumeration,
  parsing, matching, projection or verification.
- If the caller interrupts the operation or an unexpected error stops it,
  report the corresponding status. Never report a partial or failed inspection
  as complete or invent missing evidence.

## Included Sources

Use the shared reader's first parent and deduplicate physical files when
adding [included sources](interface.md#workspace-and-source-universe).
For a tag from an `Entries` row, identify the catalogue containing the row
in the match evidence.

## Working-Path Applicability

For `--for`, build one set of working paths using the
[working-path rules](interface.md#working-path-applicability). Read only the
ancestor metadata needed to evaluate inherited conditions. A valid overwrite
uses its base source's condition and stays next to its base.

Keep `unconditioned` and `matched` sources. If no working path satisfies a
conditioned source's full chain, mark it `unmatched` and remove it.
If malformed metadata prevents evaluation, record `invalid` and keep the
incomplete-coverage finding. Never treat that state as `matched` or `unmatched`.
See [applicability results](interface.md#counts-and-limitations).

Without `--for`, apply no path filter. A conditioned source stays in the result
with state `pending`, or `invalid` when its condition is malformed.

## Source-Universe Filter Responsibilities

<!-- @open-forge src/cli/operations/OpenForge.Cli.Operations/Commands/Find/Shared/Selection/FindUniverseResolver.cs#FindUniverseResolver applies these selection rules -->

Apply the [shared filter behavior](../shared/source-universe-filters/behavior.md)
to `--include` and `--exclude` in the chosen workspace. Use Find's
[selection rules](interface.md#filter-composition-and-expansion) for the
default inventory and `--for`. Before inspecting candidates, report `invalid-input` for
invalid selectors and `blocked` for unresolved ambiguity or unsafe paths.

Only the resulting logical sources enter layer checks, parsing, region
selection and matching. Excluded areas need no predicate inspection.
Supporting metadata reads follow the [coverage rules](interface.md#filtered-coverage-results-and-ordering).

Carry each supplied occurrence and its resolved selector record into the
typed result with the universe mode and effective counts. Selector spelling,
repetition, overlap and order never change source, layer or evidence order.

## Related Current Sources

- [CLI Command Contract Set — Behavior Contract](../../command-contract-set.md#behavior-contract)
- [Context Behavior Contract](../context/behavior.md)
- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [Shared Source-Universe Filters Interface Contract](../shared/source-universe-filters/interface.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [CLI Source References Interface Contract](../shared/source-references/interface.md)
- [Framework Path Identity And Containment](../../../framework/routing/paths.md)
- [Framework Overwrite Customization](../../../framework/routing/overwrites.md)
- [Canonical Markdown Syntax](../../../framework/markdown/syntax.md)
- [Markdown Compatibility Boundary](../../../framework/markdown/compatibility.md)
