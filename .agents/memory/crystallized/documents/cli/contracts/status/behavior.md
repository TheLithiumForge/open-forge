---
open-forge:
  description: Current technology-neutral Status operation, closed inspection accounting, result formation, and conformance
  responsibility: Define how a conforming implementation resolves, measures, compares, and reports Status without selecting implementation technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Status, Behavior, Determinism, Measurement, Safety, CurrentTruth]
---

# Status Behavior Contract

Status is a read-only operation that compares one workspace with the Framework shipped in the CLI.

See the [shared rules](../_contracts.md#shared-rules).

For example, it measures startup context from both sources so you can see how
the workspace changes the amount loaded at startup.

## Workspace Layout

Distribute one layout observation to source, route and lifecycle contributors. Retain the layout when valid settings supply it. If settings cannot supply it, keep every domain and report layout-dependent domains unavailable with the settings cause.

Observe outside registrations through that same retained layout and shared
source session. Preserve declaration order, raw row policy and all logical
aliases. Project the Interface's separate outside-route facts without deriving
loading, ownership or permission from registration. Known directory state and
unknown direct listing can coexist. Preserve unknown registration coverage
instead of treating an unavailable inventory as empty. A known-empty set keeps
the previous primary and file-only observation and measurement path.

## Status And Boundary

This current Crystallized Behavior Contract defines how `status` resolves requests,
checks the workspace, forms results and meets safety and test requirements
independently of implementation technology.

For inputs, results and public verification, see the [Status Interface](interface.md).
The [Shared Result Coordinates](../shared/result-coordinates/interface.md) define
the JSON schema and exits. The [CLI Architecture](../../architecture.md) defines
implementation choices. This contract adds no syntax, results, output formats
or technology requirements. It doesn't record Gate 5 test results.

For Framework behavior, see the [loading contract](../../../framework/routing/loading.md),
[routing model](../../../framework/routing/model.md), [scope rules](../../../framework/routing/scope.md)
and [overwrite rules](../../../framework/routing/overwrites.md). Context and
the shared CLI contracts define their respective operations.

## Operation

Resolve one workspace, check only the facts needed for the [Status summary](interface.md#purpose),
then form one typed result and stop. Flags can't change the operation or
give it permission to write. See the [limits](interface.md#non-goals).

For unchanged CLI payload, workspace bytes and inputs, Status resolves the
same request and checks the same facts. Measurements, comparisons, order,
observations and status are deterministic.

Status creates no session, persistent graph, historical baseline or mutation
plan. The CLI distribution embeds Framework and first-party Extension
assets with deterministic inventory and hash proof. That proof identifies
distributed source assets; it is not evidence of a selected workspace's current
installation or of a proven runtime implementation.

## Request Resolution

Check the command path, operands and flags against the [Status syntax](interface.md#syntax)
and [global flag rules](../shared/global-flags/behavior.md). Handle `--help` and
`--version` before choosing or checking a workspace. A well-formed flag with
no applicable behavior has no effect.

Reject unexpected operands, command-specific flags and a missing `--workspace`
value as `invalid-input`. Never interpret a path as another operation.

## Workspace Resolution

Use the exact directory chosen under [Workspace](interface.md#workspace).
Keep how it was chosen and use the shared path format in the report. Before reporting
any facts, confirm that the directory is available. Check both lexical and
physical containment before reading workspace files.

If the Framework is absent, record the uninstalled state and still check
applicable facts. The workspace rules distinguish measurements that don't
apply from ones that can't be made safely.

## Inspection

Start a fresh record for each invocation. Limit reads to the
[inspection boundary](interface.md#inspection-boundary) and [context inventory](interface.md#context-inventory).
For each canonical workspace-relative path, record what was readable and the outcome
of the check. Where applicable, keep the physical layer and its relationship
to the logical source. Stale generated navigation can't exclude eligible files.

When comparing generated navigation, apply the recorded route-sharing policy.
Look at the same files as Doctor: the Loader and each folder's catalogue. A page
with an `Entries` heading of its own is an ordinary page.
Exclude private child rows and private region targets. Still check shared
entrypoints and measure all local context. If there's no policy, use the
legacy comparisons. If an existing policy is unreadable or invalid, mark
affected comparisons unavailable.

If a route needed for loading can't be resolved, keep the gap. Never expand
the scan or build the complete graph to fill it. If containment or physical
identity is unsafe, block the affected check.

### Metadata checks

For a generated region with malformed metadata, check the direct dependencies.
All must be readable and contained. Only ordinary Markdown or recognized
entrypoint metadata can pass this check. The region must have no other obstacle
to generating its entries.

Try generating the region again in memory. Treat only the malformed metadata
as `Missing` and use the automatic ID fallback where eligible. Record `MetadataInvalid` only if the typed evidence shows
that this check succeeds without another blocker. Keep the actual source path and cause for each error.
Never publish the trial metadata or entries. See [Generated Navigation](interface.md#generated-navigation)
for the structural state, warning and handling of other failures.

Keep safe facts when possible. Don't report complete coverage if an
unresolved applicable fact could change a measurement, comparison, order,
status or required summary field.

## Context Inventory Accounting

### Included files

Read settings `roots` and Loader `Entries` independently. The Loader decides
what loads. Apply the [included file counts](interface.md#included-files) to
each registration. Count repeated unregistered Loader rows separately.

Follow included catalogue entries without scanning their folders. Keep the
startup contribution from outside the primary content locations separate
in the report and include it in the current startup total. Unlisted file
registrations contribute no content.

### Context File Enumeration

Apply the [context file rules](interface.md#context-file) to physical files.
Keep each contributor's logical path and loading role, with base and overwrite
layers in order. Use shared loading and measurement rules to resolve overlaps.
Don't subtract aggregate counts. Keep the included-file row counts separate.

If inputs are incomplete or physical identity can't be confirmed, mark the
affected measurement unavailable. Check startup and continuity independently
so a gap in total inventory doesn't erase either measurement.

An unlisted registration alone doesn't reduce coverage. If a registered directory
is missing, unsafe or unavailable, report
`status.context-inventory-incomplete` with its declared path and cause.
Distinguish a missing anchor from a compatibility entrypoint or an
ambiguous anchor. Don't invent a
source or switch to another default layout.

### Startup and continuity

Resolve the [startup-required closure](../context/behavior.md#startup-required-closure)
for the chosen workspace. Use the current target-sensitive loading rules.
Status measures the files without rendering them or applying Context's
operand, display or link expansion options.

Apply the [startup rules for included files](interface.md#startup-context),
then measure [continuity context](interface.md#continuity-context) separately.
Group each logical source under its [automatic source ID](../shared/source-references/behavior.md).
Keep every ordered layer and contribution in the typed result. Apply the
[ranking and display limit](interface.md#largest-continuity-sources) to the
report.

## Measurements

Measure shipped and current content the same way using the
[metric definitions](interface.md#measurements). First mark each value
`available`, `unavailable` or `not-applicable`. Only an available value carries
a number. If completeness cannot be established, the summary count is unavailable.
This also applies when the partial list is empty.

Calculate [Difference](interface.md#initial-and-current) separately for each
metric. Use current startup bytes and total available bytes to calculate
the [startup percentage](interface.md#total-available-context). A numeric
percentage must be a finite decimal. Never use partial or guessed values.

The Architecture governs how the estimate is calculated, including rounding
beyond the public display rule and any provider, library or .NET choices.

## Workspace Structure Accounting

### Root Category Comparison

Match the two Loaders by exact root route ID. Use each side's order for the
[category comparison](interface.md#root-categories). Changes alone imply
nothing about health, repair or lifecycle action.

### Managed files

Apply the [lifecycle table](interface.md#extensions-and-managed-files) before
counting. For trusted records, count distinct Extension IDs. Use fresh
evidence for each managed path and keep its complete ordered set of owners.
For supported, parseable Markdown, compare the current and intended
fingerprints under `open-forge-markdown-v1`.
If source bytes are unavailable, keep the installed facts and any null
package fields. Mark dependent comparisons unavailable or incomplete.

### Workspace Library Accounting

Use the same lock snapshot for all three sets of claims. Validate typed
Library IDs, roots, paths and unambiguous mappings. Keep the raw record
state separate from the ownership observation. Use only the defined Library
record, source-root and link states.

For each readable record, check the source root's workspace-relative spelling,
lexical and physical containment, directory type and real ancestry. Check
each recorded destination entry without following it. Apply the
[Library link states](interface.md#workspace-libraries), then count registered
links by state. A collision with an Extension blocks the affected ownership
check. Never invoke a Library or Extension operation.

### Recovery-Bundle Accounting

Check exact-name candidates directly under the selected workspace bucket.
Apply the [recovery bundle checks](interface.md#recovery-bundles) before
counting. Stream payload bytes through fixed, bounded buffers only to
validate lengths and hashes. Never extract, disclose, render, log, return,
keep or materialize those bytes. Don't read live targets, classify their
current state or infer activity.

## Result formation

### Typed Result

After resolving the request and checking the workspace, form one typed
result. Keep the workspace and how it was chosen, installation state,
measurements, comparisons, ordered sources and root categories. Include
lifecycle trust and coverage, source availability, every target, Library and
recovery observation, counts by state, findings and overall status. Build all collections, even empty
ones, before forming the result. The [structured output](interface.md#structured-output)
defines the public fields and their order.

Once per invocation, read one Status view from each of the workspace and entry, recovery and
residuals, routes and generated navigation, Framework lifecycle, Extension
lifecycle and Library contributors. The catalogue also includes local
references for Doctor. Status never calls it. Doctor uses separate views without
depending on Status output or private implementation.

Keep the direct root leaf order `find`, `index`, `status`, `context`,
`references`, `install`.

Each view contains immutable facts from this invocation and workspace.
It carries no command status, recommendations, rendering or permission to
write. Status combines the facts, calculates and sorts the results, maps
findings, chooses the overall status and renders the report. Neither Status
nor Doctor discovers contributors at runtime or receives an enumerable
registry, service collection, ambient registration, broad context bag or
another command's result.

Keep each target's state even when the report also gives a total. Generated
navigation uses `current`, `changed`, `missing`, `unavailable`, `blocked` or
`not-applicable`. Attach `MetadataInvalid` evidence only after the
[metadata checks](#metadata-checks). It doesn't add a structural state.
Library observations don't propose changes.

Only expose a recovery candidate's path, kind and integrity. Exclude the
bundle's command, operation identity, entry manifest, payload facts, target
state, activity, lock, fallback and preparation.

### Semantic Result Formation

Map each typed observation to its [finding code](interface.md#findings-catalogue).
Never infer the status from the message. If several findings apply, use the
first matching result in this order:

1. Use `cancelled` for interruption or cancellation before completion.
2. Use `failed` for an unexpected internal failure.
3. Use `invalid-input` for an invalid request.
4. Use `blocked` if Status can't establish the workspace or check a required
   location safely. This includes unsafe or ambiguous recovery checks,
   malformed Library identities, aliases and collisions.
5. Use `incomplete` for unavailable or incomplete applicable facts. This
   includes unavailable counts, untrusted lifecycle data, unreadable
   Extension sources, incomplete drafts and safely identified malformed or
   unsupported finals. The readable metadata exception below doesn't count
   as missing coverage.
6. Use `completed-with-warnings` for changed or missing trusted managed
   files, stale or missing generated entries, readable `MetadataInvalid`
   evidence, verified finals or safely observed Library link drift.
7. Otherwise use `completed`, including when Status safely confirms that
   the Framework isn't installed.

### Human Rendering

Render the sections, labels, counts, empty lists and warnings at the levels
in [Human Output](interface.md#human-output). Choose at most one operation-level
action using the [Next rules](interface.md#next-rules). Don't reinterpret the
ranking or run any checks again.

### Structured Rendering

Use the same typed result for text and JSON. JSON retains every continuity-source
contribution in the [Interface order](interface.md#largest-continuity-sources). Neither renderer reruns
workspace resolution, loading, enumeration, measurement, comparison, ranking
or status selection. Detail controls which report fields appear. It doesn't
change measurements, order, status or exit code. At `debug`, any extra
bounded diagnostics go to stderr.

### Error Formation

Identify the Status operation, affected workspace or fact, direct cause and
a useful next action when one exists. If a malformed startup route or
unreadable required file leaves some safe facts, keep them and report
incomplete coverage. For malformed or unavailable lifecycle data, report
an incomplete or blocked summary as safety requires. Never guess a missing count or downgrade a failure
based on a message or heuristic.

## Read-only safety

No stage can acquire write permission. Leave workspace files, lifecycle
sections, generated navigation, Library links, recovery bundles and drafts
untouched. Don't write snapshots or persistent diagnostics, create even an
empty mutation plan, adopt links or follow source targets. Never switch
workspaces or widen a scan to bypass an unsafe location.

## Behavioral Conformance

A conforming implementation must meet the full [public verification requirements](interface.md#public-verification).
Tests must also show that Status doesn't parse named sections, silently
discard unsafe or incomplete facts or check for or infer recovery activity.

Direct tests should prove measurement, comparison, ordering, classifications, and
semantic results. Focused integration tests should use real temporary workspaces,
embedded or supplied assets, the exact ownership lock, and filesystem state.
A small built Native AOT process suite should prove parsing, output, exit
behavior and packaged payload comparison. The Architecture defines .NET
limits. Exact diagnostic fields and redaction are local implementation
details that Gate 5 must test along with the shared
[implementation evidence](../_contracts.md#implementation-evidence).

Status observes current source metadata and generated navigation without invoking the maintenance planner or creating Git evidence state. Missing metadata and missing chains remain observations for Doctor to explain. Completion changes the observed inventory and context sizes only after files are written.

## Related Current Sources

- [CLI Command Contract Set — Behavior Contract](../../command-contract-set.md#behavior-contract)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
