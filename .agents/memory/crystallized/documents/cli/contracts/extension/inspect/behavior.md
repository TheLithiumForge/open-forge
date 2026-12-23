---
open-forge:
  description: Accepted technology-neutral behavior for read-only Extension identity inspection and source-unavailable comparisons
  responsibility: Define inspect's deterministic ID/source resolution, ownership coverage, comparison facts, result formation, and non-mutation
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Inspect, Behavior, ReadOnly, Determinism, Lifecycle, CurrentTruth]
---

# extension inspect Behavior Contract

The `extension inspect` Behavior contract defines how the CLI compares receipts, current files and one package source.

See the [Extension rules](../_extension.md#shared-rules).

If a file is missing, Inspect keeps its recorded path without inventing a hash.
For package IDs and comparisons, see the [Interface](interface.md).

Inspect is a read operation. It never installs, updates, removes, creates,
repairs, adopts, indexes, locks, downloads, executes package content, writes an
ownership lock, or turns an observation or recommendation into authority.
The operation forms one typed result and stops before presentation; human and
JSON renderers consume that same result without rereading the workspace or
source.

## Behavioral Invariants

The following invariants apply at every stage:

- Use the supplied stable ID and the [selected source](../_extension.md#package-sources)
  throughout the request.
- Every fact is kept separate from the confidence or coverage of that fact.
  Safe facts established before a later boundary remain visible. Facts that
  were not reached are `not-started`; facts that were reached but unavailable
  have their defined unavailable, invalid-input, blocked, failed, or cancelled
  state.
- A known empty collection is represented by an empty array and a count of `0`.
  A collection whose coverage is not established is still an empty array, but
  its count is `null`. No array is ever `null`.
- Filesystem, source, dependency, owner, and finding ordering is derived from
  defined ordinal keys, never enumeration or exception order.
- A path, matching bytes, matching fingerprint, package ID, or force-like input
  never creates ownership, trust, or mutation authority.

## Typed Flow And Stage Stops

The operation follows one monotonic typed flow:

```text
parsed invocation
  -> request validation
  -> exact workspace selection
  -> exact source classification and disjointness
  -> subject resolution
  -> ownership read and coverage classification
  -> package and dependency facts
  -> declared/current path facts
  -> operation-time fingerprints and generated-region facts
  -> current/intended comparison
  -> findings, aggregate status, and zero-or-one next action
  -> one human or JSON presentation
```

Terminal help and version are resolved by the shared CLI pipeline before
domain work. Invalid request input stops domain stages after the typed invalid
subject/request facts are formed. A blocked workspace or source boundary stops
the affected and later stages. A failed or cancelled event stops the
operation at the observed point. In every stop case, the result retains safe
facts formed before the stop and emits every command-local member in the
Interface grammar, including empty arrays and `not-started` states.

The operation is invoked at most once. Rendering never reopens files, retries a
source, recalculates a hash, changes a finding, or changes the selected
status. Cancellation is observed at each read boundary and maps to the
`cancelled` event without writing anything.

## Request, Workspace, And Source Resolution

1. Apply shared terminal-mode and parser rules. Require exactly one positional
   stable ID for domain execution. Missing, extra, malformed, or conflicting
   input produces `invalid-input` or `invalid-stable-id` with no inferred
   subject.
2. Select exactly the current directory or the exact `--workspace` directory.
   Record the shared envelope workspace selection. Do not discover an ancestor,
   child, repository, or alternate root. A missing, non-directory, inaccessible,
   or unprovable workspace is `workspace-unavailable`; an unsafe physical or
   containment identity is `workspace-unsafe`.
3. If `--source` is omitted, select the embedded catalogue as the available
   source universe. If it is supplied, classify that one exact location as one
   package or one catalogue. A source is not classified by its folder name,
   source order, or likely intent.
4. Before reading an explicit source, prove lexical and physical disjointness
   from the selected workspace in both containment directions. Resolve aliases
   and links component by component under the shared filesystem boundary. Any
   lexical or physical overlap is `source-overlap` and blocked. An ambiguous
   package/catalogue shape is `source-ambiguous` and blocked; a missing or
   inaccessible location is `source-unavailable`; malformed source structure is
   `source-invalid`.
5. Resolve the supplied ID exactly in installed ownership facts and the one
   selected source universe. Retain every safe candidate in ID/path order when
   duplicate active identities or an unresolved collision exists. Never choose a
   candidate by package directory, version, source order, or proximity.

An explicit source is not replaced when it is missing or invalid. Installed
facts can still be projected independently. When those installed facts are
complete, source unavailability is the non-blocking `completed-with-warnings` observation
defined by the Interface. If a required package, lifecycle, dependency, path,
or semantic comparison fact is also unavailable, its `incomplete` finding
raises the aggregate result and selects the incomplete `next` action.

## Ownership Observation

Read only `.agents/open-forge.lock.json` through the forgiving ownership reader.
Select Extension receipts with unambiguous stable IDs, safe destination paths
and interpretable dependencies. A complete empty section means no recorded
packages; matching files never establish ownership. No persisted fingerprints,
workspace binding, source version gate or integrity policy participates.

Missing, malformed, unreadable, duplicate, cyclic, incomplete-dependency or
unsafe-path claims yield no installed selection and one informational
`ownership-observation` finding with severity `info`. Preserve the raw read
state where available and incomplete ownership coverage. Continue source and
available-only inspection; the ownership observation never raises aggregate
status or authorizes adoption. The lock records no absolute workspace binding.

Old state files are unrelated user content. Inspect never reads, converts,
normalizes, repairs, rewrites or deletes them. Current source failures retain
their independent statuses and never cause a fallback source selection.

## Package Facts And Dependency Closure

When the selected source is readable, inspect its exact package or catalogue
manifest and payload inventory. Package metadata retains the exact ID, name,
description, descriptive version, manifest path, declared dependency order, and
each payload's package-relative path, target path, read state, byte length, and
lowercase SHA-256 when bytes are available. Unsupported or unknown manifest
members, malformed UTF-8/JSON, invalid field types, duplicate dependencies,
unsafe target paths, or an unreadable required payload produce the specific
package or path finding; no value is guessed.

Resolve the requested package's dependency closure offline and only inside the
selected source universe. Traverse declared edges transitively, retain direct
declaration positions, reject unknown IDs and duplicate active identities, and
detect cycles before claiming a complete closure. A dependency declaration or
node that can be retained safely remains visible when a later node is
unavailable. `dependencies.order` is dependency-first; independent nodes and
equal-depth ties are ordered by ordinal stable ID. Include the requested package
once in `resolved` and `order` when its selected facts are available. A cycle,
conflicting source identity, duplicate declaration, or irreconcilable closure
is blocked. An unreadable but non-ambiguous closure is incomplete.

Installed dependency facts are read from the ownership receipts and remain
separate from available source dependencies. Equal IDs do not merge versions,
sources or owners. A source package never causes another source
universe to be searched for a missing dependency.

## Declared, Current, And Ownership Facts

Project each declared package path as a target-relative path with its exact
source-relative path when known. Reject traversal, absolute, reserved, malformed,
or out-of-bound targets with `path-invalid` before treating them as managed
paths. Read current workspace paths only after the shared physical containment
resolver proves each component. Record physical identity separately from the
lexical path, and capture byte length and the fresh exact-byte SHA-256 only when
the current bytes are readable.

Current facts are observations, not adoption. A present unowned file does not
become owned because its bytes match the selected payload. Owner sets are copied from
validated ownership and source facts for each comparison side, de-duplicated,
and ordinally ordered. Conflicting or ambiguous owner sets block comparison
with `ownership-conflict`; Inspect does not choose an owner or synthesize a
shared ownership relation.

Declared and current path arrays are ordered by canonical `/`-separated path
using ordinal comparison. A missing current path retains the declared or
recorded path identity and has `state: "missing"`; it is not represented by a
fabricated empty file or hash. A path read failure is `path-unavailable`, while
an unsafe path identity is `path-invalid` or `workspace-unsafe` as applicable.

## `open-forge-markdown-v1` Fingerprint Application

Apply the [Interface fingerprint policy](interface.md#fingerprint-policy-open-forge-markdown-v1)
to freshly read current bytes and the intended payload after rendering.
Only supported Markdown paths under `.agents/` can receive semantic
treatment. For external destinations, use exact SHA-256 directly, even for
Markdown or marker-like bytes. Don't emit fallback findings or generated
region observations for them.

Use the fixed CommonMark configuration from Architecture and the shared
Markdown section reader. Parser-native spans aren't fingerprint inputs.
For one valid section, report the omitted interval in UTF-8 bytes after
line-ending conversion. Its `startByteOffset` and `endByteOffset` give
`excludedInteriorByteLength` by subtraction. For an absent section, both
offsets are null and the length is `0`. For invalid, ambiguous, unavailable
and not-started sections, all three values are null.

Classify admitted Markdown as `semantic` and fallback as `exact-bytes`.
Unavailable content has no identity.

## Comparison Formation

Select the comparison mode from the established package identities:

- `none`: neither package identity is established;
- `installed-only`: retain receipt membership and current path observations;
  without an intended source, path relations are `unknown`;
- `available-only`: retain source facts without inventing installed ownership;
  path relations are `not-applicable`; and
- `installed-and-available`: compare the current workspace with the selected
  package. The name describes the two package sources and remains unchanged.

There are two computed sides: current bytes from this invocation's workspace
reads and intended bytes from the selected package. Never substitute ownership
receipts for bytes. Dependency comparison compares recorded installed identity
sets against the selected source's dependency closure. Current owner sets come
from receipts; intended owner sets come from package declarations.

For installed-and-available paths, `new` means declared without recorded
ownership; `retired` means owned but no longer declared by the selected payload.
An unreadable declared payload is not retired. An observed missing owned path
is `missing`; unavailable, invalid and blocked current reads retain those
relations. Required missing fingerprints yield `unknown`, without fabrication.
With comparable current and intended hashes, equality is `unchanged` and a
difference is `changed`. Compatible multiple owners may refine `unchanged` to
`shared`. There is no third side or `current-diverged` relation.

Keep canonical ordinal path order and duplicate-free owner and dependency sets.
External destinations retain exact-byte comparisons and the existing
semantic-only recommendation boundary. Internal Markdown fallback never
qualifies for an actionable semantic update recommendation. The accepted
Markdown policy and its golden vectors remain unchanged.

## Findings, Status, And `next`

Each observed issue is translated to exactly one Interface finding code. The
code's fixed status is not inferred from a neighboring fact and cannot be
downgraded or upgraded. Findings are emitted in the Interface's global code
order, then its within-code ordinal tie-breaks. Candidate arrays are sorted by
ID and canonical path; locations use byte offset, line, and column with a null
location last. An equal code and tie-break key is a duplicate finding and is a
result-formation error. An unknown code, unknown status, or code/status mismatch
also fails closed: discard the invalid finding representation, retain safe
facts, emit `extension-inspect.operation-failed`, and never serialize an
unknown finite value.

Finding formation does not erase safe facts. A source-unavailable finding can
coexist with a complete installed projection; a package-unavailable finding
can coexist with a safely read ownership lock; a path-unavailable finding
can coexist with other current paths; and a parser or generated-boundary
finding retains exact bytes and the fallback identity when readable. Unsafe
identity, overlap, ownership, dependency-cycle, or path boundaries stop the
affected classification rather than inventing an empty or trusted value.

Aggregate status uses the Interface total precedence:

```text
cancelled > failed > invalid-input > blocked > incomplete > completed-with-warnings > completed
```

Terminal validation prevents invalid input from being combined with domain
findings in ordinary execution. Otherwise the highest-precedence fixed finding
status wins. With no findings and complete applicable coverage, status is
`completed`. Event statuses retain their event meaning even when earlier facts
remain visible.

Form at most one top-level `next` action after aggregate status. Use the exact
Interface table. The only update recommendation is the executable action formed
from the template `open-forge extension update {subject.id}`, and it requires a
resolved ID, an available explicit or embedded source package, complete ownership observation, complete dependencies/paths/generated facts,
and an `installed-and-available` comparison with every side available, with semantic v1
fingerprints for every actionable path, and at least one trusted path or
dependency change. Any missing or retired path,
ownership/dependency conflict,
invalid or unavailable fact, exact-byte fallback, or any other mode removes
that recommendation. Non-actionable `completed-with-warnings` has `next: null`.

The action is text only. Inspect does not invoke `doctor`, `update`, or any
other command, does not reconstruct original arguments, and does not invent a
source to make an action available. Incomplete, blocked, invalid-input, failed, and
cancelled statuses use only their exact Interface action values; completed
uses `null`.

## Result Formation And Presentation

Construct the complete `InspectResult` object in the Interface order:

```text
subject -> source -> lifecycle -> installed -> available -> dependencies
  -> pathFacts -> comparison -> generated -> findings -> counts
```

Every object member is present. Arrays, including nested candidate, dependency,
path, fingerprint, owner, region, and finding arrays, are never null. A known
empty array has count `0`; unknown coverage leaves the array empty and the
corresponding count `null`. Null scalar facts mean only the nullability stated
by the Interface: not established, not applicable, or unavailable. Do not
replace a null with an empty string, zero, false, or a fabricated identity.

Keep `status`, `workspace`, `command` and `next` only in the [shared envelope](../../shared/result-coordinates/interface.md).

Human minimal, standard, full, and debug output are projections only. They preserve the
subject, source, ownership trust/coverage, package/dependency/path state,
comparison, generated-navigation ownership, findings, counts, aggregate status,
and at most one exact next line. Human output may group matching observations by
exact path identity while preserving distinct and unmatched facts. It does not
recompute a data member or change operation/JSON ordering. `--detail` and
`--detail-filter` do not alter JSON data.

## Scenario Behavior Matrix

| Scenario                                                                  | Processing and retained facts                                                                                         | Result and finding                                                                  | `next`                                              |
| ------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------- | --------------------------------------------------- |
| Ownership plus complete source, current and intended differ semantically  | Read the two computed sides; retain owners, path facts, and dependency closure                                        | `completed-with-warnings`; `path-changed` and/or `dependency-changed`               | Update only when the complete actionable gate holds |
| Trusted installed lifecycle plus missing explicit source                  | Preserve installed package, current bytes, and generated observation; mark source missing and intended not applicable | `completed-with-warnings`; `source-unavailable`                                     | `null`                                              |
| Available source plus missing ownership                                   | Preserve source package and payload; do not call installed state absent                                               | `completed`; `ownership-observation`                                                | `null` when ownership is the only observation       |
| Source contains no requested package                                      | Preserve source identity and installed facts if readable; do not choose a nearby package                              | `incomplete`; `package-unavailable`                                                 | Exact doctor action                                 |
| Malformed package or partial closure                                      | Preserve validated metadata/nodes; stop unsafe or unavailable portions                                                | `incomplete`; `package-invalid` or `dependency-incomplete`                          | Exact doctor action                                 |
| Duplicate identity, cycle, unsafe path, source overlap, or owner conflict | Preserve candidates and prior safe facts; do not select an unsafe node                                                | `blocked`; corresponding fixed finding                                              | Exact doctor action                                 |
| Valid Markdown with a malformed generated boundary                        | Preserve original bytes and exact-byte fallback; no generated exclusion                                               | `incomplete`; `generated-boundary-invalid` and `fingerprint-fallback` as applicable | Exact doctor action                                 |
| Unsupported, binary, invalid-UTF-8, or unparseable payload                | Preserve readable path and exact original bytes; semantic equivalence is unavailable                                  | `incomplete`; `fingerprint-fallback` or `fingerprint-unavailable`                   | Exact doctor action                                 |
| Invalid request                                                           | Keep supplied operand when safe; later domain states are `not-started` and arrays empty                               | `invalid-input`; `invalid-input` or `invalid-stable-id`                             | Exact inspect-help action                           |
| Unexpected failure                                                        | Keep facts formed before failure; do not convert failure to unavailable success                                       | `failed`; `operation-failed`                                                        | Exact retry action                                  |
| Cancellation                                                              | Keep facts formed before cancellation; stop all later work                                                            | `cancelled`; `cancelled`                                                            | Exact same-request retry action                     |

These scenarios are behavioral mappings; the Interface's exact field grammar,
status table, finding table, action strings, and structured examples are the
public wire authority.

## Effects, Safety, And Conformance

Inspect reads only the selected workspace ownership lock, selected package
or embedded source facts, bounded package payload bytes, and current target
paths needed for the requested result. It does not write payloads, generated
`Entries`, lifecycle state, locks, backups, recovery files, indexes, caches,
temporary artifacts, or diagnostics. It does not call another public command,
follow package code, access network/registry/cache, or inspect a legacy receipt.

Run all [Interface checks](interface.md#non-goals-and-public-conformance)
against the same typed result for human and JSON output. Also verify
deterministic ordering, conflict rejection in the dependency closure, target-path
safety, safe path and dependency interpretation of receipts, exact current and
intended relations, parity across detail levels and recursive snapshots of
unchanged state. Gate 5 needs real filesystem, process and package-journey
evidence, without treating this prose or its examples as proof.

The shared Architecture and Interface contracts remain the authority for their
respective boundaries. No implementation may widen this behavior by silently
adding a source, fallback, parser extension, lifecycle writer, ownership rule,
or mutation effect.
