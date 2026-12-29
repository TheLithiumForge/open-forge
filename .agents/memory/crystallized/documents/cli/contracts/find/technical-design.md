---
open-forge:
  description: Accepted current implementation design for deterministic `find` discovery
  responsibility: Record accepted .NET implementation choices and evidence boundaries without redefining the `find` Interface or Behavior
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Find, TechnicalDesign, Implementation, Traceability, CurrentTruth]
---

# Find Technical Design

## Layout Transport

Carry the layout through source inventory and universe resolution. Use the combined included read session and retain its layout, aliases and authored rows when reconstructing catalogues. Registered unlisted Markdown remains discoverable, while membership and row applicability remain independent. Build results from retained exact identities. See [Workspace Layout](../../technical-designs/workspace-layout.md).

## Status And Authority

The accepted `find` design follows the [Interface](interface.md),
[Behavior](behavior.md) and [CLI Architecture](../../architecture.md).
The [design rules](../../command-contract-set.md#technical-design) apply.
Implementation files never decide what authored content means.

The accepted implementation direction is a C# CLI on .NET 10 or newer with
Native AOT. The CLI is available as a public beta. [CLI Distribution](../../distribution.md)
records qualified platforms and published versions. [CLI Development](../../../../../working/cli-development/_cli-development.md)
records current implementation, release work, and executable evidence, including
the current native-target limits.

## Runtime And Dependencies

`System.CommandLine` binds the typed request manually. Neither conventions nor
reflection define additional syntax.

All dependencies and runtime features must support Native AOT and trimming.
Find uses `System.IO` directly to check [workspace containment](interface.md#workspace-and-source-universe)
and enumerate eligible files. It has no virtual filesystem.
CLI Development records dependency and Native AOT evidence.

## Source Structure And Boundaries

The source tree mirrors the `find` contract boundary. Enumeration, comparison,
result formation, rendering, body-tag scanning, UTF-8 origin mapping, and
compatibility patches stay local to `find`. Neutral Markdown frontmatter and YAML
syntax foundations sit under `Framework/Documents` because Find, Route discovery,
and accepted later Route mutation require the same mechanical boundary. No remote
`utils` folder, universal engine, or speculative shared abstraction is introduced.

Combine implementation units only when they still meet the Interface and
the [operation requirements](behavior.md#deterministic-conformance-responsibilities).

The optional Find metadata projection consumes neutral shared route facts rather
than Route command results. Those facts distinguish routed, unrouted, ambiguous,
and unavailable states. Find exposes a route only for one unambiguous
Loader-rooted source identity, treats ambiguous or unavailable metadata as an
incomplete projection, and does not infer a Framework scope from path segments.
For reads outside the candidate set, follow the [coverage rules](interface.md#filtered-coverage-results-and-ordering).

## Path-Scoped Applicability

Find uses Framework `Documents` typed YAML facts, `ApplyToMetadataReader`, and
`ApplyToPatternMatcher` for `applyTo`, together with Framework `Sources`
`SourceApplicabilityEvaluator` and `SourceWorkingPathNormalizer`. The metadata
reader retains root and scoped declarations independently of required metadata
completeness. `ApplyToPatternMatcher` ignores case by default. It expands brace
alternatives, then matches each path segment with its own `*`, `?` and
character-class rules. A standalone `**` segment matches zero or more whole
segments through dynamic programming over pattern and path segments. Inside a
longer segment, `**` acts like `*`. Working paths are normalized
against the selected workspace without checking that they exist.

Map the [working-path evaluation](behavior.md#working-path-applicability)
to Find's result types, including the source of each condition and the matching
paths where [applicability results](interface.md#counts-and-limitations) require
them. Rendering reads only that result. Framework metadata and evaluator facts
never pass directly to Rendering.

## Parsing And Origin Mapping

Markdig uses one fixed CommonMark pipeline with plugin discovery disabled.
It provides ATX and Setext nodes, inline text, source forms, levels, locations
and section boundaries for [heading matching](interface.md#public-heading-matching).

The shared Markdown frontmatter boundary preserves exact delimiter, YAML, and
body spans. The shared neutral YamlDotNet syntax parser preserves the
decoded node shape and half-open UTF-16 scalar spans while reporting aliases,
duplicate keys, and non-scalar mapping keys without importing Find policy. The
one source-generated semantic path supplies accepted metadata values. Together
they retain authored list-value tags, source order, physical layer, canonical
path and locations needed for [tag matching](interface.md#public-tag-matching).

The Find-local frontmatter reader pairs source-generated semantic values with
shared neutral scalar facts for the selected Open Forge tag list, then maps their spans through
the strict UTF-8 origin map. A mismatch or unavailable span gives a typed
frontmatter finding. Find has no separate YAML event reader or handwritten
YAML grammar. The shared parser still needs trimming and Native AOT evidence.

Strict UTF-8 byte-origin mapping is the source-location boundary for parser and
scanner observations. Local scanners and compatibility patches preserve the
mapping when a library does not expose the needed byte origin, line, column, or
span directly. They do not normalize Unicode, repair malformed authored input,
or broaden the accepted public syntax. Each occurrence keeps the exact
spelling, layer, region, line, count and source span. If the origin is
incomplete, report a finding. Never guess a location.

## Comparison APIs

Case-insensitive tag and heading equality uses `StringComparison.OrdinalIgnoreCase`.
Tag sets and keys use `StringComparer.OrdinalIgnoreCase`. Both comparisons
ignore case independently of culture and keep the original spelling in results.

## Results And Process Status

All renderers use one typed result. The JSON context registers its concrete
type with `System.Text.Json` source generation. Serialization must work without
reflection-based discovery.

Use the [Find result fields](interface.md#structured-result-fields) for the
`find.result` schema, finding codes, finite values and `next` actions.
Use [Shared Result Coordinates](../shared/result-coordinates/interface.md)
for the envelope, location fields, compatibility rules and numeric exit code
for each [Find status](interface.md#semantic-results).

## Evidence Design

The test tree mirrors the `find` source tree and separates evidence by boundary.
These are evidence requirements and planned proof surfaces, not claims that tests
or artifacts already exist.

- **Unit** evidence should exercise manual binding, comparison APIs under
  invariant and Turkish cultures, ordinal-ignore-case behavior, tag and heading
  aggregation, region selection, ordering, result formation, and semantic
  statuses without claiming filesystem effects.
- **Integration** evidence should use real isolated temporary workspaces and
  filesystem state to exercise the selected parser and source boundary,
  overwrite layers, malformed and non-UTF-8 candidates, structural headings,
  body tags, regions, source locations, and containment failures.
- Applicability evidence should verify that matching ancestor metadata does not
  widen the candidate universe, and that the same normalized path set combines
  conjunctively with source filters and the existing predicates.
- **EndToEnd** evidence should exercise a built Native AOT process through the
  public boundary for minimal, standard, structured, culture, and exit behavior.
- **PackageEndToEnd** evidence should exercise packaged execution and the same
  public behavior from the delivered package boundary.

Every evidence tier remains independently selectable, owns the mutable temporary
state it can affect, and proves the corresponding Interface and Behavior facts.
CLI Development records Native AOT publication and execution, package evidence,
and the remaining release prerequisites.

## Related Current Sources

- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [Context Interface Contract](../context/interface.md)
- [Status Interface Contract](../status/interface.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
- [Microsoft .NET string comparison guidance](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
