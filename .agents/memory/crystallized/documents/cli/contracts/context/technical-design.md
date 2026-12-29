---
open-forge:
  description: Accepted context implementation design subordinate to the current CLI Architecture
  responsibility: Record the accepted context realization without changing its public or technology-neutral contracts
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Context, TechnicalDesign, Implementation, CurrentTruth]
---

# Context Technical Design

The Context Technical Design describes how the CLI builds the source graph
for one `context` request. For example, a registered file can also appear in a
catalogue. Both reads use the same logical source.

## Layout Transport

Carry the layout through graph construction, loading closure, linked reads and projection. Result constructors use established catalogue identities instead of deriving IDs from fixed-root paths. See [Workspace Layout](../../technical-designs/workspace-layout.md).

`ContextGraphBuilder` uses one included read session for the combined catalogue
and document reader. Closure and linked reads reuse each merged source under
the [catalogue rules](behavior.md#workspace-layout).

## Status And Authority

This is the accepted Technical Design for `context`. It is subordinate to the
[Shared Result Coordinates](../shared/result-coordinates/interface.md), which
define the shared JSON schema and process-status mapping, and to the [CLI
Architecture](../../architecture.md), which defines source structure, runtime
boundaries, BCL-first filesystem structure, and recovery identity relationships. The [Interface
Contract](interface.md) and [Behavior Contract](behavior.md) remain authoritative
for public and technology-neutral meaning.

The CLI is available as a public beta. [CLI Distribution](../../distribution.md)
records qualified platforms and published versions. This file defines the accepted
Context implementation. [CLI Development](../../../../../working/cli-development/_cli-development.md)
records current implementation, release work, and executable evidence.

## Accepted Design

### Invocation-local graph

Build only the [graph relationships](behavior.md#content-graph) needed for
closure, link expansion, overwrite layers, sections and ordering. Use this
same graph to [follow links](behavior.md#link-traversal) and represent each
[overwrite pair](behavior.md#overwrite-layering). A command that doesn't need
the complete graph doesn't build it.

### Command binding

The command surface uses `System.CommandLine` for syntax, help, terminal modes,
and parse errors. Binding is manual: the command handler converts the validated
parse result into the typed `context` request, applies the contract's repetition
rules, and passes that request to the operation. Binding does not infer routes,
authority, or workspace selection beyond the accepted contracts.

### Markdown and authored metadata

Markdown parsing uses a fixed Markdig configuration. The configuration recognizes
the accepted structural heading forms, visible heading text, source forms, and
source ranges used by exact section and heading projections. It does not add
unaccepted public syntax.

Authored frontmatter uses YamlDotNet source-generated semantics. The semantic
model preserves the distinction between authored values and CLI-generated
metadata; it does not replace authored bytes with a private normalized document.

Input decoding is strict UTF-8. Source ranges remain exact and stable for the
current decoded source, and range-bearing facts are retained through projection
and diagnostics. Invalid encoding or an unusable range remains the contract's
observable finding rather than being silently repaired.

### Path-scoped applicability

Framework `Documents` owns the shared `applyTo` metadata and pattern boundary.
`ApplyToMetadataReader` consumes the existing `YamlDocumentFacts` and returns
typed `ApplyToMetadataFacts`, retaining declarations from both the frontmatter
root and scoped `open-forge` mapping with their source spans. These facts carry
applicability independently of required description and tag completeness,
including for recognized native sources such as `SKILL.md`. Equivalent
normalized dual declarations represent one condition; invalid or conflicting
declarations do not become a preferred or combined value.

`ApplyToPatternExpressionParser` parses each string declaration into atomic
patterns by splitting top-level comma expressions. A list entry remains one
atomic pattern after trimming. `ApplyToPatternMatcher.Parse` parses each
atomic pattern into slash-separated path segments, and
`ApplyToPatternMatcher.IsMatch` performs ordinal, case-insensitive atomic
matching against normalized working paths. Literal characters and class
members compare through `char.ToUpperInvariant`, the per-character form of
`StringComparison.OrdinalIgnoreCase`, and a range also accepts a character's
invariant uppercase or lowercase form. An overload taking
`MatchCasing.CaseSensitive` keeps ordinal matching for the `route inspect`
`.gitignore` fallback. Case folding adds no allocation. Matching uses bounded
dynamic programming over pattern and path segments for a standalone `**` and
does not enumerate files. Framework `Sources` uses `SourceApplicabilityEvaluator` to evaluate the
ordered chain against working paths under the [working-path rules](behavior.md#working-path-applicability).
`SourceApplicabilityResult` keeps the state, the source of each condition
and the matching paths.

`SourceWorkingPathNormalizer` resolves each supplied value lexically with
`Path.GetFullPath(path, workspaceRoot)` and
`Path.GetRelativePath(workspaceRoot, fullPath)`, then returns a canonical
slash-separated relative path. It rejects paths outside the workspace and
workspace-root-only results. It does not require a planned path to exist.

Context reads each typed declaration once. It applies these facts before
loading, so a matching `LoadNow` entry still requires a first read and
`KeepInMind` still requires refresh. Status doesn't use this Context resolver.

`ContextOnDemandMatchCollector` forms on-demand matches after link expansion,
from the combined closure and the same normalized path set. It reads Entries
rows through `ContextVisibleEntryReader`, the reader that closure selection
also uses, so both agree on which child a row names and which loading tags take
effect. It evaluates each candidate's chain with `ContextApplicabilityProjector`
and walks rows depth-first from the Loader, expanding only loaded catalogues in
the `visible` scope and every catalogue in the `workspace` scope, which then
also visits routed sources no row reaches. The operation attaches the matches to
the typed result. Selection, status and findings do not consume them.

The Context operation projects shared Framework facts into Context-owned typed
result values. Presentation consumes that result, and the registered
source-generated JSON graph serializes its public projection. Framework metadata
and evaluator models do not cross directly into Rendering or become shared
command-result contracts.

### Results and filesystem boundary

The operation produces one concrete typed result through the CLI Architecture's
typed pipeline and source-generated serialization.

Filesystem access is BCL-first and uses real `System.IO` behavior. The design
does not introduce a virtual filesystem or a private filesystem authority.
Physical identity, containment, workspace selection, and recovery use the
accepted Architecture boundary.

## Verification Design

Gate 5 executable proof must mirror the source boundaries:

- Unit tests cover request binding, graph construction, closure selection,
  projection, ordering, range handling, repetition, and status formation.
- Integration tests cover real temporary workspaces, real `System.IO` behavior,
  route and overwrite relationships, links, containment, and strict UTF-8.
- Applicability tests cover root and scoped YAML declarations, equivalent and
  conflicting dual declarations, path-pattern matching, lexical normalization
  of existing and planned paths, inherited same-path conditions, pending
  conditions, and reuse of one working set for startup and selected closures.
- E2E tests exercise the built CLI process and its human and structured streams.
- PackageEndToEnd tests exercise the packaged executable and thin invocation
  boundary without reimplementing command behavior.
- Native AOT publish and run proof covers trimming, source-generated JSON,
  package execution, and the accepted CLI result and exit behavior.

These are required evidence shapes, not claims that the tests or artifacts
already exist. Gate 5 accepts the implementation only after the complete
retained command set and its executable proof are available.

## Related Current Sources

- [Context Command Contract Set](_context.md)
- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
