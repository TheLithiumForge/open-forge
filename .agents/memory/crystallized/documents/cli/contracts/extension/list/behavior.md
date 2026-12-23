---
open-forge:
  description: Accepted technology-neutral behavior for deterministic read-only Extension list facts and ownership observations
  responsibility: Define list's source resolution, section projection, coverage, result formation, and non-mutation conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, List, Behavior, ReadOnly, Determinism, Lifecycle, CurrentTruth]
---

# extension list Behavior Contract

The `extension list` Behavior contract defines how the CLI reads the workspace receipts and one package source.

See the [Extension rules](../_extension.md#shared-rules).

Before rendering, List sorts package IDs so directory order never affects the result.
For source and section filters, see the [Interface](interface.md).

## Typed Flow

```text
validated request
  -> exact workspace and optional exact source
  -> installed ownership facts and available package facts
  -> requested section projection
  -> coverage and trust classification
  -> one typed result
  -> human or JSON rendering
```

The operation stops after the read result. It never forms an empty mutation
plan. Human and JSON renderers consume the same typed result.

## Request And Source Resolution

1. Resolve shared help/version before workspace or source inspection.
2. Reject positional operands and mutation or wizard flags.
3. Collapse repeated `--installed` and `--available` presence idempotently; reject
   repeated singleton `--source` values.
4. Apply the [workspace and source rules](../_extension.md#package-sources)
   before reading an external source. Report malformed, ambiguous, unavailable,
   aliased and overlapping sources under the Interface's error rules.

A failed selected manifest read retains two identities: the requested package or
catalogue and the exact attempted manifest. Preserve its typed failure reason
through source wrapping and finding construction. Rendering consumes those facts
without parsing native exception messages or performing additional reads. This
internal detail is not a new public JSON field and does not change read-state,
source selection, dependency-conflict handling, early exits or cancellation.

## Ownership Facts

Read only Extension receipts from the [ownership lock](../_extension.md#ownership-receipts)
with the forgiving reader. Framework and Library claims never create
installed packages. Classify [ownership coverage](interface.md#ownership-observation)
before forming rows. For incomplete coverage, keep the informational finding's
`status: complete`. An empty Extension section means no recorded packages, not
proof that manually copied content is absent. No matching file, source ID or
payload inventory recreates ownership.

If the package source is unavailable, keep installed IDs, descriptive
versions and path counts. Report source availability independently.

## Section Projection And Ordering

Apply the [section filters](interface.md#section-filters).
Emit each ID once per section in ordinal ID order. Keep separate records for the same ID.

Installed rows expose stable ID, descriptive version when present, ownership
state, managed-path or dependency counts, source availability, and finite
current facts. Available rows expose manifest package facts, dependency facts,
source identity, and package availability. A list does not write lifecycle state
from an Available row and does not infer installed state from equal IDs.

Order rows deterministically by the command's stable package identity and retain
section order. Filesystem enumeration, catalogue folder names, modification
time, or display recommendation never changes order.

## Coverage And Results

The operation forms one typed result containing exact workspace and source,
requested filters, Installed and Available sections, lifecycle trust and
availability, findings, status, and one next action when needed.

Use the seven shared statuses. `completed` permits unavailable ownership with its informational finding;
`completed-with-warnings` records a complete safe observation such as
source-unavailable installed facts when the command can still answer its requested question;
`incomplete` records safe unavailable source coverage;
`invalid-input` stops on input; `blocked` records unsafe identity, containment,
ownership, or disjointness; `failed` and `cancelled` retain event meaning.
The operation never fabricates zero, empty, trusted, or available facts.

Primary human completed/completed-with-warnings/incomplete results go to stdout. Primary human
invalid-input/blocked/failed/cancelled results go to stderr. JSON emits one complete
result on stdout for every status; bounded diagnostics use stderr.

## Read-Only Safety And Conformance

List reads only the exact workspace lifecycle facts, embedded catalogue or one
explicit source, and bounded package metadata needed for the requested sections.
It does not write payload, generated navigation, lifecycle sections, backups,
temporary files, or diagnostics. It does not invoke install,
update, remove, create, status, or doctor as a public subprocess.

Check the [Interface cases](interface.md#non-goals-and-public-conformance)
against one typed result. Verify repeated-read
determinism, no prompts and no mutation.
