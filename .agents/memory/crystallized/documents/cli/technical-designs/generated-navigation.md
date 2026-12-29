---
open-forge:
  description: Exact shared formation and projection design for Generated Navigation
  responsibility: Define how observed catalogue evidence and intended logical membership form deterministic generated-navigation input
  tags: [Memory, Crystallized, Document, CurrentTruth, Evergreen, CLI, TechnicalDesign, GeneratedNavigation, Routing]
---

# Generated Navigation Technical Design

## Layout And Included Rows

Formation retains the catalogue’s layout, aliases and included rows, including sources without inventory candidates. Loader destinations resolve from the selected loader directory. Native Skills remain at `.agents/skills` and may appear through the custom loader. Preserve direct loader rows to nested catalogues, their metadata and deliberate omissions. Neither reconstruction nor maintenance reactivates an omitted root. See [Workspace Layout](workspace-layout.md#source-transport).

Registration adds outside anchors to structural topology and leaves loading membership to authored rows. An outside catalogue may retain its intrinsic form and row-owned loading policy together. Registration, inventory and prospective reconstruction preserve authored outside row bytes, metadata, conditions, aliases, mutual order and first-reaching policy, including stale targets and deliberate absence. A registered catalogue's rows for its own routed children are generated, as [Loader And Topology Rules](#loader-and-topology-rules) describes. Generated rows keep their established ordering and may precede those authored rows. Absolute mixed-row slots are not preserved. Existing primary identities remain intact when outside physical aliases merge, and an overwrite remains attached to its base.

## Boundary

`Framework/GeneratedNavigation/` owns pure deterministic formation, projection,
generated-region recognition, and bounded change facts. It reads no document
bodies while forming the source/topology input and performs no filesystem
effect. Commands retain selection, finding, status, write policy, application,
and result meaning.

Framework `removedFiles` selection happens before projection. An excluded
concrete destination is not passed as a payload host or current generated-region
host, so projection cannot rewrite bytes in that file. Other selected hosts may
still project their own navigation from the remaining intended source topology.

## Callable Surface

The projection request accepts optional neutral source-sharing facts from
`Framework/Sources/Sharing`. Its region planner filters private direct-child
rows before metadata projection. All navigation writers use this boundary,
including direct region-planner callers. Explicitly supplied region targets
remain present, so authorized private file or entrypoint creation still works.
Index separately excludes private write targets and metadata acquisition.

Commands obtain sharing facts from the ownership lock and handle invalid or
unavailable observations before effects. Synchronous projection reads no lock or
filesystem. Commands retain the observation through their existing replanning
and expected-state checks. [Lifecycle provenance](lifecycle-provenance.md#stored-ownership)
defines the persisted pairs without granting deletion authority.

The intended-membership formation overload is exactly:

```csharp
Build(SourceCatalogue observedCatalogue, IReadOnlyList<SourceLogicalSource> intendedSources)
```

It extends existing formation without creating a prospective catalogue or
source framework. Existing `Build(SourceCatalogue)` preserves exact current-state
behavior and member identity by delegating with the observed catalogue's current
sources. Formation continues to use `SourceRouteTopologyBuilder`.

The projection request consumes the resulting cohesive immutable formation fact
instead of independently assembling sources and topology.

## Formation

The formation retains the observed `SourceCatalogue` as catalogue evidence.
Intended sources separately define logical membership, lookup, topology, Loader
presence, Loader roots, and intended target collisions.

Root-entrypoint and route-parent ambiguities derive from intended sources.
Physical-alias ambiguities derive only from retained observed candidates. Target
collisions compare intended base and overwrite layers with one another and with
remaining observed occupants while excluding removed-layer evidence. An
unobserved intended source never fabricates a candidate, catalogue issue, or
physical alias.

Formation reads no document bodies, discovers no generated lines, and owns no
command selection, finding, status, write policy, or application meaning. It
uses real current catalogue evidence and creates no virtual filesystem,
temporary checkout, prospective source catalogue, or hidden Index.

## Loader And Topology Rules

When a Loader is present, intended structural roots are the valid, physically
unique recognized entrypoints that directly represent each primary category
folder, plus registered canonical outside anchors. Generated `Entries` remain
comparison input only. Outside anchors stop structural ancestry at their
registered directory.

Structural roots and Loader listing are separate facts. Projection retains
outside Loader rows as authored, with their metadata and conditions, and never
inserts one merely because its anchor is registered. This remains true when
membership preservation is disabled or an anchor is missing. Within an outside
catalogue, as in any entrypoint, every projection rebuilds the row of each
routed direct child from its current description, tags and `applyTo`. A row
whose destination stays inside the registered folder and reaches such a child,
directly or through a proven physical alias, is that child's generated row.
Links that leave the folder, links to deeper descendants and stale targets
stay authored and retain their bytes.

The region planner decides alone whether a line is a person's own, and returns
those lines with the region. Writing keeps them, and Doctor leaves them out of its
comparison, so both always agree. For a page without a description or tags, the
planner takes them from the row that already lists it. A completion in the same
plan writes the same values into the page.

Retained authored rows keep their mutual order, labels, tags, conditions, duplicates and provenance. Regenerated rows keep their established ordering, so preservation does not freeze absolute mixed-row slots. A command changing an outside destination supplies intended row meanings through retained catalogue evidence before projection. It must compose row, ordinary-reference and region changes once from the same original snapshot, folding Entries edits into the intended region rather than overlapping replacements.

A missing Loader produces zero roots. Operand-free Index selection blocks, while
an explicit complete detached selection may still proceed. A missing
intermediate entrypoint keeps the lower tree detached; no parent is invented.
The catalogue reader picks one entrypoint per folder by the
[filename order](../../framework/markdown/compatibility.md#accepted-new-cli-entrypoint-filenames)
and treats every other file as a page, so later steps see one entrypoint. An
intended topology that adds a second entrypoint to a folder is still ambiguous.
In a maintained route with no stronger name, use a README in any letter case. A README alone does not start a primary route. Use the loader row to recognize that root. If a README has no tags, keep the existing tagged loader row. Doctor compares against that same row. A README beside another catalogue is a sibling page. In the context folder, it also stays a page while another `_name.md` lies beside it, because that file is the folder's catalogue from before the folder was renamed and holds its Axioms. Inside a native Skill, keep README files as pages throughout the package. An `index.md`, `references.md` or README that is a link stays a page too, so nothing is ever written through it.

A README without an Entries section gets one only when there is a row to write. Until then every reader treats its list as empty. When an Extension brings a stronger entrypoint for its folder, the README is a page in the intended topology.

The name of a README doesn't say which role it has. Classification by path answers "page", and only the catalogue reader makes a README its folder's catalogue. A step that has no catalogue, such as Library eligibility, therefore treats every README as a page.

Only physical aliases proven on the current host may collapse, and only when
their route and document-form identities are compatible. Proven incompatible
aliases block. Broader portable case, Unicode, and device-name equivalence is
deferred rather than guessed. Formation does not change current-visible Route or
Context facts.

## Maintenance Input

Index and Repair supply intended membership after eligible metadata completion and missing-chain scaffolding. Formation itself creates no parent. A gap in observed membership remains detached until the command supplies its complete intended chain. Generated rows remain current navigation, not proof that a successor had a different old identity. Doctor and Repair use shared rename facts rather than deriving identity from the projected topology. [Forgiving Maintenance](forgiving-maintenance.md) defines completion and protection.

## Projection And Region Facts

Projection consumes accepted source topology and authored metadata facts. It
recognizes one already selected valid generated region, forms canonical direct-
child `Entries` bytes including the empty projection, deduplicates by physical
identity, preserves deterministic ordinal order, and returns immutable expected-
region and bounded-change facts.

Index, affected Repair routes and the route commands opt into `AddMissingEntries`. When the section
is absent, append the heading and an empty list to a copy. Parse the copy and
require the new list to end at EOF. Use the original Loader to decide which
roots to list. Apply the new section as a single insertion after the original
bytes. A duplicate heading or a heading hidden in a code fence gives the caller
a typed failure and no change for that file.

A child whose metadata can't be read, or a native Skill without metadata, keeps
the row it already has and never stops its siblings. Status, Doctor and Extension
planning set `RequireReadableMetadata` to get a typed failure instead, because
they report or own that child themselves. Lines that aren't route rows are carried over after the
generated rows, in their original order.

The region is the body of exactly one top-level `## Entries` section, ending
at the next same-or-higher-level heading or EOF. Reads are strict UTF-8. A malformed boundary produces
typed failure facts. Change facts preserve bytes outside the generated interior
and distinguish exact unchanged bodies from bounded updates. The capability
does not apply those changes.

Doctor and Status coordinators supply the same neutral sharing facts to route
observation. Their expected region targets exclude private paths, and their
projection and metadata counterfactual share the child-row policy. Global source,
context, metadata and reference observation remains intact. An unavailable policy
produces unavailable comparison facts; it never becomes an empty sharing view.
Sources consumes facts without acquiring ownership or parsing its lock.

## Related Current Sources

- [CLI Architecture](../architecture.md)
- [Index Interface Contract](../contracts/index-candidate/interface.md)
- [Index Behavior Contract](../contracts/index-candidate/behavior.md)
- [Shared CLI Operation Contract](../shared-operation-contract.md)
