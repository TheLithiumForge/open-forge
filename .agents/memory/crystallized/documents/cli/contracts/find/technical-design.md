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

This is the current Crystallized Technical Design for the `find`
command. The [Interface](interface.md) and [Behavior](behavior.md) files are
the current authorities for public and technology-neutral meaning. This design
is subordinate to those contracts and the [CLI Architecture](../../architecture.md).
It cannot add public syntax, weaken a safety guarantee, change a semantic result,
or make an implementation artifact authoritative for user-authored meaning.

The accepted implementation direction is a C# CLI on .NET 10 or newer with
Native AOT. The CLI is available as a public beta. [CLI Distribution](../../distribution.md)
records qualified platforms and published versions. [CLI Development](../../../../../working/cli-development/_cli-development.md)
records current implementation, release work, and executable evidence, including
the current native-target limits.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md) define
the shared schema-3 JSON envelope, source-location primitive, and status/process
coordinates. The Find Interface
defines the exact command-local result schema, finding codes, finite values, and
`next` contents. This design uses those definitions and does not redefine either
authority.

## Contract Traceability

| Contract boundary                                                                                                                                                                    | Accepted design response                                                                                                                                                                                                                                                                                               | Evidence state                                           |
| ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------- |
| [Structured Result Fields](interface.md#structured-result-fields) and [Deterministic Conformance Responsibilities](behavior.md#deterministic-conformance-responsibilities)           | Produce one typed result rich enough for the public workspace, universe, query, projection, counts, coverage, ordered sources, evidence, content, findings, and semantic status. Follow the exact Find Interface command-local schema inside the shared result-coordinate envelope and use its status-to-exit mapping. | Design accepted; evidence is tracked in CLI Development. |
| [Semantic Results](interface.md#semantic-results) and [Deterministic Conformance Responsibilities](behavior.md#deterministic-conformance-responsibilities)                           | Map semantic results to process completion behavior without changing the named semantic conditions.                                                                                                                                                                                                                    | Design accepted; evidence is tracked in CLI Development. |
| [Public Heading Matching](interface.md#public-heading-matching) and [Deterministic Conformance Responsibilities](behavior.md#deterministic-conformance-responsibilities)             | Use the fixed accepted Markdig CommonMark pipeline to expose the required structural heading nodes, visible inline text, source forms, levels, locations, and section boundaries.                                                                                                                                      | Design accepted; evidence is tracked in CLI Development. |
| [Workspace And Source Universe](interface.md#workspace-and-source-universe) and [Deterministic Conformance Responsibilities](behavior.md#deterministic-conformance-responsibilities) | Use real `System.IO` boundaries and command-local source units that establish the declared workspace and source-universe containment without hiding eligible files.                                                                                                                                                    | Design accepted; evidence is tracked in CLI Development. |
| [Public Tag Matching](interface.md#public-tag-matching) and [Public Heading Matching](interface.md#public-heading-matching)                                                          | Use strict UTF-8 byte-origin mapping for source locations and keep body-tag scanners and compatibility patches local to `find`. Preserve exact authored spelling, line, occurrence, layer, and source-span facts without guessing unavailable origins.                                                                 | Design accepted; evidence is tracked in CLI Development. |

## Runtime And Dependencies

The command uses System.CommandLine with manual binding. Binding is explicit and
produces the typed request described by the Interface Contract; it does not create
an alternate convention- or reflection-defined public grammar.

Markdown parsing uses Markdig with one fixed CommonMark pipeline. Plugin
discovery is disabled. The fixed pipeline does not discover extensions or add a
public heading form beyond the accepted CommonMark ATX and Setext boundary.

YAML frontmatter uses the shared neutral YamlDotNet syntax boundary plus
the one source-generated semantic metadata path. The operation matches parsed
authored values, not serialized YAML text, and does not make unknown metadata or
generated `Entries` copies part of tag semantics.

Structured JSON uses System.Text.Json source generation. The serializer realizes
the [Shared Result Coordinates](../shared/result-coordinates/interface.md)
envelope and the exact Find Interface command-local
result graph without reflection-based discovery becoming a private compatibility
contract.

All selected dependencies and runtime features must remain compatible with
Native AOT and trimming. The implementation uses real `System.IO` filesystem
boundaries and no virtual filesystem abstraction. CLI Development records
dependency and Native AOT evidence.

## Source Structure And Boundaries

The source tree mirrors the `find` contract boundary. Enumeration, comparison,
result formation, rendering, body-tag scanning, UTF-8 origin mapping, and
compatibility patches stay local to `find`. Neutral Markdown frontmatter and YAML
syntax foundations sit under `Framework/Documents` because Find, Route discovery,
and accepted later Route mutation require the same mechanical boundary. No remote
`utils` folder, universal engine, or speculative shared abstraction is introduced.

Request binding, source enumeration, layer resolution, inspection, parsing,
region evaluation, evidence aggregation, coverage, ordering, projection, result
construction, and rendering preserve the conceptual responsibilities in the
[Behavior Contract](behavior.md). An implementation may combine units only when
it preserves those boundaries and the Interface Contract. It does not persist an
index, graph, receipt, session, repair artifact, or mutation authority.

The filesystem boundary uses the exact selected workspace and real temporary
filesystem state in evidence. Source identity and containment are established
before a candidate is admitted as an inspectable layer, and an unsafe identity,
unreadable byte sequence, orphan, ambiguity, or incomplete origin remains a
finding rather than a guessed fact.

The optional Find metadata projection consumes neutral shared route facts rather
than Route command results. Those facts distinguish routed, unrouted, ambiguous,
and unavailable states. Find exposes a route only for one unambiguous
Loader-rooted source identity, treats ambiguous or unavailable metadata as an
incomplete projection, and does not infer a Framework scope from path segments.
Metadata and applicability may read required ancestor or Loader facts from the
complete catalogue. Those supporting reads add no candidates or matches and do
not search excluded sources for predicates. Candidate inspection, projection and
counts remain confined to the effective Find universe.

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

When `--for` is supplied, Find evaluates each eligible candidate against the
complete condition chain from its route ancestors. One path must satisfy every
condition in the chain. Find reads ancestor metadata only to form that chain;
this does not add ancestors or other sources to the candidate universe. Path
compatibility narrows candidates before tag or heading matching and combines
with source-universe filters and predicates using AND. When `--for` is omitted,
Find applies no compatibility filter and preserves its existing candidate and
coverage behavior. A source with no effective condition remains compatible.

The operation maps the shared evaluation into Find-owned result types, including
condition provenance and matching working paths where the Interface requires
them. Find presentation consumes only that typed result. Its JSON context
registers the concrete command result through source generation; Framework
metadata and evaluator facts do not enter Rendering directly.

## Parsing And Origin Mapping

The fixed accepted Markdig CommonMark pipeline supplies ATX and Setext heading nodes,
visible inline text, source forms, levels, and section boundaries. It preserves
the technology-neutral rules for formatted, linked, code-containing, duplicate,
and malformed headings. No plugin discovery changes that boundary.

The shared Markdown frontmatter boundary preserves exact delimiter, YAML, and
body spans. The shared neutral YamlDotNet syntax parser preserves the
decoded node shape and half-open UTF-16 scalar spans while reporting aliases,
duplicate keys, and non-scalar mapping keys without importing Find policy. The
one source-generated semantic path supplies accepted metadata values. Together
they retain authored list-value tags, source order, physical layer, canonical
path, and the locations needed by the typed result. They do not turn serialized
YAML, unknown fields, descriptions, responsibilities, or generated `Entries`
into tag matches.

The Find-local frontmatter reader pairs source-generated semantic values with
shared neutral scalar facts for the selected Open Forge tag list, then maps their spans through
the strict UTF-8 origin map. A mismatch or unavailable span remains a typed
frontmatter finding rather than a guessed location. Find owns no YAML event
reader or handwritten YAML grammar; the shared parser remains subject to
trimming and Native AOT evidence.

Strict UTF-8 byte-origin mapping is the source-location boundary for parser and
scanner observations. Local scanners and compatibility patches preserve the
mapping when a library does not expose the needed byte origin, line, column, or
span directly. They do not normalize Unicode, repair malformed authored input,
or broaden the accepted public syntax. Exact column and source-span fields follow
the [Shared Result Coordinates](../shared/result-coordinates/interface.md)
location primitive and retain the Interface Contract's
authored spelling, layer, region, line, occurrence, and source-location
requirements.

## Comparison APIs

Case-insensitive tag and heading equality uses `StringComparison.OrdinalIgnoreCase`.
Tag sets and keys use `StringComparer.OrdinalIgnoreCase`. These ordinal-ignore-
case choices are culture-independent and avoid current-culture behavior while
preserving the Interface Contract's lack of Unicode normalization, accent
folding, whitespace folding, approximation, or relevance ranking. Evidence
includes invariant and Turkish-culture coverage, and results retain exact
authored spelling.

## Results And Process Status

Result construction produces the one typed result consumed by minimal, standard,
full, debug, content-projected, and structured renderers. Human and structured
renderers do not rerun enumeration, parsing, matching, projection, or verification.
The shared envelope fields, location primitive, compatibility rules, and numeric
process-status mapping come from the [Shared Result Coordinates](../shared/result-coordinates/interface.md).
The exact `find.result` schema, finding codes, finite values, and `next` contents
come from the [Find Interface](interface.md). This design does not replace either
authority.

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

- [Find Interface Contract](interface.md)
- [Find Behavior Contract](behavior.md)
- [CLI Command Contract Set — Technical Design](../../command-contract-set.md#technical-design)
- [CLI Architecture](../../architecture.md)
- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [Context Interface Contract](../context/interface.md)
- [Status Interface Contract](../status/interface.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
- [Microsoft .NET string comparison guidance](https://learn.microsoft.com/dotnet/standard/base-types/best-practices-strings)
