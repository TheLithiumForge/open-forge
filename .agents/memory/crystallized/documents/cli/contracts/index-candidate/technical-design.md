---
open-forge:
  description: Current accepted technical design for the current `index` command
  responsibility: Define the accepted command-local realization subordinate to the `index` contracts and CLI Architecture
  tags: [Memory, Crystallized, CLI, Release, Command, Index, TechnicalDesign, CurrentTruth]
---

# Index Technical Design

Index is a C# command that builds one plan for metadata and navigation changes.

For example, when the plan adds an entrypoint, Index supplies its intended
membership to Generated Navigation before any files change.

## Layout Transport

Carry the layout observation through discovery, selection and planning, then revalidate it under the lease. Derive primary category destinations from the layout while keeping native Skill traversal fixed. See [Workspace Layout](../../technical-designs/workspace-layout.md).

## Status And Authority

This is the current accepted design under [CLI Architecture](../../architecture.md)
and the [Index contracts](_index-candidate.md). It can't add flags, weaken
safety, change results or let private implementation data define authored
meaning.

The accepted feature candidate was
`4e89d945b38a2d1e24600dd22789b55e4395a534`. Local squash integration at
`09aa03eddb97831ff544afe1eac54ad9af501f5c` has tree
`2dcfca18020980a9cafbc429a72930af3368df5f`, identical to final Index closeout
tip `2b353c48978ee88e53345be8037776181612222c`. CLI Distribution records
published versions.

The candidate evidence predates [Forgiving Maintenance](../../technical-designs/forgiving-maintenance.md).
For eligible sources, its intended membership, original-span edits and
one effect per target replace warning-only handling and gap exclusion.
The parsers, region limits, native Skill lookup, physical identity checks
and recovery mechanics still apply.

## Registered Route Maintenance

Read registered inventory and included rows from the operation's retained layout. Preserve that layout, aliases, candidates, issues and every row through prospective formation. Structural roots remain separate from selected outside roots. Derive outside automatic membership from authored Loader rows, including conditioned and unresolved anchor rows, and retain their exact bytes.

Pass the chosen anchors, exact paths and the same layout observation to shared
maintenance. Apply that selection to metadata reads, gaps and region projection
together. Track protected read-only inputs separately from fields that can be
completed. Keep each outside effect's availability, ordinary leaf, physical
limits and expected state through lease validation and verification.

## Accepted Runtime Boundary

The Framework ownership codec supplies neutral directory/entrypoint sharing
facts. Index projects its command-local catalogue through those facts before
formation, selection and metadata acquisition. Its projection retains the exact
ownership-file expectation for lease-bound revalidation. Global source discovery
and source-reference behavior remain unchanged.

Use C# on .NET 10 or newer with the `.slnx` solution. Every runtime feature,
dependency and serialization path must support Native AOT and trimming.

The command uses real BCL-first `System.IO` filesystem boundaries and real
isolated temporary directories for filesystem tests. It does not introduce a
virtual filesystem, fake hierarchy, or filesystem abstraction only to make
tests convenient. Physical identity, containment, expected-state revalidation,
safe replacement, verification, concurrency, and recovery remain real
filesystem concerns.

GN1 is complete. I1 adds the shared
[Generated Navigation formation](../../technical-designs/generated-navigation.md#callable-surface)
before Index selects targets. `GeneratedNavigationProjectionRequest` uses that
single immutable result from `SourceRouteTopologyBuilder`, so the source list
and topology can't come from different inputs.

Mutating application coordinates through the persistent local
workspace operation lock below `.open-forge-state/workspace.lock`. The
lock is held through the mutation planning, application, verification, and
recovery boundary. It does not become route
content or a source of workspace meaning, and it does not replace
expected-state checks. Dry-run and read-only inspection do not acquire mutation
authority merely to inspect. Lock lifecycle and platform mechanics follow the
[Mutation And Recovery Technical
Design](../../technical-designs/mutation-and-recovery.md).

## Command and result

`System.CommandLine` handles syntax, operands, local and shared flags, help,
version, validation and terminal input. CLI Architecture defines its role
and those of the Markdown and YAML dependencies. The repository's
[`Directory.Packages.props`](../../../../../../../Directory.Packages.props)
sets their versions. The candidate exercised them under managed and Native
AOT execution.

Keep each stage of the [operation flow](behavior.md#operation-flow) directly
testable.

```text
parsed input
  -> complete request
  -> complete SourceCatalogue
  -> neutral generated-navigation formation
  -> normalized logical selection
  -> complete expected projection
  -> complete ordered plan
  -> preflight
  -> dry-run or application
  -> verification and retained partial-state reporting
  -> one typed result
  -> human or structured rendering
  -> process completion
```

Index handles binding, source-reference resolution, target selection,
planning, orchestration, typed results and presentation. Formation and Generated
Navigation return immutable facts. Use M1 for locking, expected-state checks
under the lease, recovery preparation, atomic file changes, receipts and
verification.

For [Skill catalogues](behavior.md#skill-catalogues),
`IndexSelectionResolver` uses `IndexSkillCatalogueTraversal` to build
one command-local lookup from
`GeneratedNavigationFormation` and reuses its entrypoint traversal.
The lookup doesn't change formation, `SourceRouteTopologyBuilder` or the
runtime route graph. This design fixes no new symbol or signature.

## Markdown, YAML, And Byte Boundaries

Use one fixed Markdig CommonMark pipeline wherever Markdown structure is
needed. Never choose a pipeline by file or authored content. The shared
section reader uses Markdig headings and returns the body byte range after
strict UTF-8 validation. If it
can't identify the [generated region](interface.md#generated-regions),
it rejects the replacement. A missing section is added as described under
[JSON And Presentation](#json-and-presentation).

YamlDotNet supplies typed metadata through the generated models allowed by
each source contract. It doesn't infer descriptions, tags, routing, scope or
permissions. Use exact local byte ranges for changes. Never render a whole
Markdown or YAML file back from the parsed facts. Keep supplied frontmatter,
headings, prose, links and line endings exact outside planned edits.

### File conditions

Use `ApplyToMetadataFacts` for each source's declarations. The shared
`MarkdownEntryRowParser` and `MarkdownEntryRowFormatter` read and write the
[generated line syntax](interface.md#generated-lines). Index uses neither a
second suffix parser nor the working-file evaluator to select entries.
Doctor also validates its usual inventory independently of working paths.

## JSON And Presentation

Map Framework metadata and row facts into the Index operation and result
models. Use only the source-generated `System.Text.Json` graph for
[Shared Result Coordinates](../shared/result-coordinates/interface.md).
`IndexReportSelector` maps the typed result to the
[report fields](interface.md#json-data-by-level) in `IndexData`.
Rendering never prompts, reruns planning, applies effects or exposes staging files
or recovery payloads.

Index opts into `AddMissingEntries` on the shared projection request. For an absent
section the planner parses the appended copy, then plans a zero-length insertion
at the original EOF. The empty before body and null count distinguish an append
from a rewrite. If the new section is still absent or ambiguous, drop every edit
for the file. Fresh verification compares the skipped source and cause as well
as the physical path and reason.

Use only `SourceGeneratedEntriesParser` for the before count of each region.
Don't classify by cause text. The [typed result](behavior.md#typed-result-and-ordering)
defines counts, finding order, status and outcomes. Reject undefined values.
Keep exact before and expected bodies in the result. Build the
[displayed diff](interface.md#text-by-level) from these bodies and the typed
source path.

## Replacement and recovery

Use the shared [bundle writer](../../technical-designs/mutation-and-recovery.md#recovery-bundle)
for ZIP storage, the manifest and draft and final verification. The workspace store
has no temporary, repository, `HOME` or custom platform fallback.
`FileChangeApplier` requires the matching `RecoveryBundlePreparation` for
[covered effects](../../technical-designs/mutation-and-recovery.md#atomic-file-application).
The result adapter maps M1 evidence under the
[Index recovery rules](behavior.md#application-and-recovery).

Index consumes `WorkspaceLockResult` without inference: `Acquired` continues;
`Failed` with `InvalidPath` maps to `index.workspace-unsafe`; `Failed` with
`AccessDenied`, `InputOutput`, or `Unsupported` maps to
`index.workspace-lock-unavailable`; and `Cancelled` maps to
`index.interrupted`. No lock result is reclassified as contention, and no cause,
exception, or HResult text is parsed.

## Test evidence

Managed unit and integration tests mirror their production command or capability
paths. Keep process tests at the system level. The
[public verification cases](interface.md#public-verification) and
[behavioral checks](behavior.md#behavioral-conformance) define required coverage.
Include byte ranges, unchanged Route and Context facts, recovery ambiguity and
diff round trips. Candidate evidence covered the 25 finding mappings at that
time.

At the exact feature candidate above, verification used the existing cached
and offline prepared dependency state. The Release
solution build is warning-free. Managed Unit `1206/1206`, Integration `480/480`,
and EndToEnd `125/125` pass. Portable `linux-x64` Native AOT Integration
`480/480`, EndToEnd `125/125`, and root publish/version smoke pass. Every stated
test run has zero failures and zero skips.

Controlled public scenarios prove safe dry run, JSON output, application, and
second-run idempotence. Application changes one exact bounded generated interior,
preserves unrelated tracked content, and returns the tracked aggregate hash to
its baseline after the apply and idempotence sequence. This evidence claims no
fresh remote NuGet vulnerability audit, remote CI, push, deployment, release,
publication, or packed delivery.

## Related Current Sources

- [Global CLI Flags](../shared/global-flags/interface.md)
- [CLI Source References](../shared/source-references/interface.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
