---
open-forge:
  description: Accepted current public grammar and observable one-source route profile for `route inspect`
  responsibility: Define what a caller may enter and observe for `route inspect`
  tags: [Memory, Crystallized, CLI, Release, Command, Route, Inspect, Interface, CurrentTruth]
---

# route inspect Interface Contract

## Workspace Layout

Inspection reports the actual selected loader and source path for custom-root content and native Skills.

An already represented source within an ordinal outside registration carries
optional `maintenanceRoot` in data at every JSON detail. The value is the
canonical workspace-relative registered directory without `./` or a trailing
slash. Omit it when inapplicable, rather than emitting null. This declaration
fact is separate from physical availability, Loader reachability, effective
loading, ownership and permission. Existing missing-source representations may
retain the coordinate, without inventing a source to carry it. Human standard,
full and debug views may show `Maintenance root: <directory>`. Minimal text omits
that new line. A newly supported detached outside root labels its absent parent
as detached rather than Loader-rooted. Existing primary, native and file-only
output retains its behavior.

See the [shared layout contract](../../../shared-operation-contract.md#workspace-layout). Path and transcript examples using `.agents` show the default layout.

## Status And Authority

This is the accepted current Crystallized authority for the caller-visible
Interface Contract for `route inspect`. The command is implemented in the merged CLI;
implementation and executable evidence are tracked in
[CLI Development](../../../../../../working/cli-development/_cli-development.md).

The [Behavior Contract](behavior.md) defines the deterministic,
technology-neutral operation behind this public surface. The shared
[Global CLI Flags](../../shared/global-flags/interface.md) and [CLI Source References](../../shared/source-references/interface.md)
contracts retain their shared meanings rather than being redefined here.

The current [Routing Model](../../../../framework/routing/model.md),
[Loading And Refreshing Context](../../../../framework/routing/loading.md),
[Route Scope And Inheritance](../../../../framework/routing/scope.md),
and [Overwrite Customization](../../../../framework/routing/overwrites.md)
documents define the Framework meaning inspected by this command. The
accepted [Context Interface Contract](../../context/interface.md) defines selected closures,
and the [Status Interface Contract](../../status/interface.md) defines the shared physical
measurements and token estimate.

The [Shared Result Coordinates](../../shared/result-coordinates/interface.md)
define the accepted shared JSON envelope and process-status mapping. The [CLI
Architecture](../../../architecture.md) defines source and runtime boundaries,
the BCL-first filesystem boundary, and diagnostic structure. Primary
human `completed`, `completed-with-warnings`, and `incomplete` results use
stdout. Primary human `invalid-input`, `blocked`, `failed`, and `cancelled` results
use stderr. `--format json` writes one complete structured result to stdout for every
status; bounded diagnostics use stderr, and human text is never mixed into JSON
stdout. Command-specific repetition beyond the shared global flags is not
invented here.

The [Shared Result Coordinates](../../shared/result-coordinates/interface.md)
define the shared envelope, schema compatibility, and process-status mapping.
The [CLI Architecture](../../../architecture.md) defines concrete serialization,
parser and filesystem structure, physical identity, containment, diagnostics,
source and runtime boundaries, and test boundaries. This Interface defines the exact
command-local structured fields below without choosing their implementation.

## Help

The purpose sentence is: Explain where one source belongs and when its rules or content are read.

The public Usage line is:

```text
open-forge route inspect <source-reference> [options]
```

Follow the [shared help template](../../shared/global-flags/interface.md#--help): common Examples, Behavior, generated Arguments when needed, full local Options once, one compact global-options block, additional Details when needed, shared Automation, and two-column Related commands. Details never repeats Behavior. Keep runnable examples on one logical line. Help does not change operand parsing or validation.

## Purpose

`route inspect` explains one known source's route behavior without returning its
authored content. It answers:

- Is this source read at task start or resume?
- What other event can cause it to be read automatically?
- May it be read again after context restoration, before handoff or closeout, or
  after a change that may affect its follow-up work?
- How much context does selecting it add beyond task-start context?
- How much descendant context below its entrypoint is read automatically through
  `#LoadNow`?
- Which route chain, parent, children, and descendants establish its position?
- Which ancestor sources contribute inherited `Axioms`?
- Does it have an overwrite companion?

The command is a route profile, not a workspace summary, content reader,
discovery operation, validator, or mutation.

Given the same CLI payload, workspace bytes, explicit source reference, and
observed file inventory, the command returns the same route facts, measurements,
ordering, and semantic result. Determinism also depends on the tracked-file
inventory or ignore configuration used by the selected scan strategy.

## Syntax

The complete domain command form is:

```text
open-forge route inspect <source-reference>
  [--for=<workspace-relative-path>]...
  [--matching-files]
  [global flags]
```

The operation-specific options may be combined with the global flags.

Exactly one source reference is required in domain mode. The operand uses the
shared source-reference forms:

```text
<source-id>
.agents/<path>
./.agents/<path>
```

The shared [CLI Source References](../../shared/source-references/interface.md) contract defines
automatic IDs, exact paths, prefix interpretation, quoting, collisions,
disambiguation, overwrite identity, and reported paths. A source reference is
not a list of subjects.

The shared [Global CLI Flags](../../shared/global-flags/interface.md) contract defines
`--workspace <path>`, `--format <text|json>`, `--detail <minimal|standard|full|debug>`, repeatable `--detail-filter <error|warning|info|all>`, `--help`, and `--version`. All
six apply to `route inspect` under that contract.

The `route` group itself continues to show help and performs no domain
operation. `route inspect` accepts repeatable `--for=<workspace-relative-path>`
values to report applicability for a complete working-path set. It has no `--all`,
content projection, link expansion, search, mutation, write-policy flag,
route-list mode, or generic `inspect` alias. `--matching-files` independently
lists current files matching the source's effective conditions.

## Workspace And Subject

The command uses the exact current working directory or exact
`--workspace <path>` value. It never searches parent directories, substitutes a
Git root, or infers another workspace from the source reference.

The source reference may identify:

- A routed entrypoint.
- An ordinary routed Markdown source.
- A routed native source such as `SKILL.md` when its source contract establishes
  route metadata.
- A valid overwrite path, which resolves to its base logical source.
- An explicitly selected detached entrypoint whose local topology is
  unambiguous.
- An existing supported source that is not routed, so the command can report
  that exact state without inventing a route.

The Loader is the workspace routing root rather than one route subject. It is
invalid for this command. Use `status` for root-category orientation and `index`
for Loader-rooted generated navigation.

An unsupported source kind is invalid. An unresolved ambiguous source ID is
blocked. An exact path or interactive choice may resolve only the physical source
identity. If the selected source has a safe, complete route and its automatic ID
is still non-unique, the result is `completed-with-warnings`. Exact path input cannot turn an
ambiguous route relationship into a valid one. A structurally ambiguous route
remains blocked even when an exact path selects one recognized file.

Selecting a valid overwrite reference inspects the base and overwrite as one
logical source. The overwrite inherits the base route, reading behavior, and
scope. It is never reported as an independent route.

### Interactive collision selection

When a human request supplies a non-unique automatic ID and the host reports
that both standard input and the stderr prompt stream are terminal-capable,
Inspect lists every candidate in canonical-path order on stderr and asks one
question. The one answer must be either the one-based displayed candidate number
or one exact displayed path. There is no implicit default, fuzzy choice, retry,
or selection by kind, depth, enumeration order, or likely intent. A valid
response selects that exact physical source and records `interactive` as the
selection method.

JSON and redirected requests never prompt. They retain every candidate and the
existing blocked exact-path guidance. An invalid answer or end of input retains
that same blocked collision; caller cancellation forms `cancelled`. The prompt
never writes to stdout. Interactive selection does not repair an ambiguous route,
grant mutation authority, or change the accepted `completed-with-warnings` observation and
exact-path next action.

## Source-State Classification

Readable generated `Entries` in an ordinary entrypoint remain measurable when optional description or tags are absent. This includes intermediate entrypoints created by nested Route Create. Missing optional metadata alone does not make those Entries unavailable. Malformed metadata, unreadable bodies, unavailable Entries and required native metadata retain their existing strict boundaries. Independently unavailable selected-source reading facts remain unavailable.

The command uses this finite source-state classification after input resolution.
The table assumes that no higher incomplete, blocked, failed, or interrupted
condition applies. A state describes what the command can safely establish; it
does not diagnose the workspace or recommend a change.

| Established source state                                                                                     | Semantic result           | Route-profile treatment                                                                                                                                                     |
| ------------------------------------------------------------------------------------------------------------ | ------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Routed entrypoint, routed leaf, or routed native source                                                      | `completed`               | Applicable route, reading, topology, and measurements are reported.                                                                                                         |
| Accepted compatibility entrypoint filename                                                                   | `completed`               | The filename is reported as compatibility input; its route facts remain ordinary complete facts.                                                                            |
| Valid base and overwrite pair                                                                                | `completed`               | The pair is one logical source with base-first physical layers. Customization is neutral.                                                                                   |
| Detached entrypoint with safe local identity and topology                                                    | `completed`               | Local route facts are reported. Loader-root reading facts are not-applicable.                                                                                               |
| Known supported source with no established route                                                             | `completed`               | The source identity and applicable physical measurements are reported; route-dependent facts are not-applicable.                                                            |
| Safe source and route with a non-unique automatic ID, resolved by exact path or interactive source selection | `completed-with-warnings` | The non-unique ID remains an observation. Interactive selection requires an exact path for later non-interactive use; exact-path selection has no invented required action. |
| Safe identity with an unreadable required source, incomplete route chain, or unmeasurable applicable fact    | `incomplete`              | Safe observations remain visible and the affected availability is `unavailable`.                                                                                            |
| Orphan or ambiguous overwrite, ambiguous route, unsafe identity, or containment failure                      | `blocked`                 | The command does not choose a pair, route, alias, or out-of-bound source.                                                                                                   |
| Zero or several operands, Loader, unknown, missing, or unsupported source                                    | `invalid-input`           | Input is rejected before route inspection.                                                                                                                                  |
| Unexpected failure or caller interruption before completion                                                  | `failed` or `cancelled`   | The event status retains its own meaning.                                                                                                                                   |

When several ordinary conditions occur, `blocked` takes precedence over
`incomplete`, `incomplete` over `completed-with-warnings`, and `completed-with-warnings` over `completed`.
Invalid input stops before operation resolution, while failure and interruption
retain their event meanings.

## Operands

| Operand              | State                         | Accepted value                                                                | Omission                                                                                                        | Repetition and order                                                                                     |
| -------------------- | ----------------------------- | ----------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- |
| `<source-reference>` | Required for domain execution | One shared automatic source ID or exact `./<workspace-path>` path | Invalid in domain mode. terminal `--help` and `--version` behavior follows the shared Global CLI Flags contract | Exactly one subject. missing or several source references are invalid. There is no source-list ordering. |

The source-reference contract remains the complete authority for exact matching,
quoting, path containment, collisions, interactive identity disambiguation,
and base/overwrite selection. This command does not add a qualifier syntax or
another source identity system.

## Flags

All six [Global CLI Flags](../../shared/global-flags/interface.md) apply to this command. Their
spelling, values, defaults, repetition, composition, terminal behavior, errors,
and presentation meaning remain defined only by that shared contract.

`--for=<workspace-relative-path>` is repeatable and supplies the complete
stateless working-path set. Normalize paths lexically against the selected
workspace; nonexistent planned paths are allowed and paths that escape the
workspace are rejected. Duplicate normalized paths have no additional effect.

`--matching-files` enumerates current files. It never supplies working paths,
changes applicability from `--for`, or changes loading calculations. The scan
may succeed while the overall report remains `incomplete` because loading facts
still require explicit `--for` paths. Without this option, the command performs
no candidate enumeration and launches no Git process. Help and version also
perform no enumeration.

| Property    | `--matching-files`                                   |
| ----------- | ---------------------------------------------------- |
| Type        | Boolean                                              |
| Default     | `false`                                              |
| Value       | No required value                                    |
| Repetition  | Idempotent, following native Boolean option behavior |
| Alias       | None                                                 |
| Composition | May be combined with repeated `--for`                |

The exact option help description is:

```text
List current workspace files matching this source's own and inherited applyTo conditions.
```

The additional help text is:

```text
Matching files do not select or load a source. --for supplies working paths independently of this scan. At most 100 matching paths are listed.
```

The exact scope help is:

```text
In a Git work tree, the scan lists existing tracked and untracked files and excludes ignored untracked files. Without a usable Git inventory, it walks the workspace and applies its .gitignore files using Open Forge rules. The scan stays inside the workspace and does not follow symbolic links or enter submodules.
```

### Matching files

The scan chooses its strategy once per request. A Git probe checks whether the
selected workspace lies inside a work tree. A confirmed work tree uses existing
tracked and untracked files reported by Git, excluding ignored untracked files.
Tracked files remain eligible even when an ignore pattern matches them. The
scope is `git-tracked-and-untracked`.

If Git cannot start, the workspace is not a work tree, there is a repository
refusal, or inventory fails after a confirmed probe, including warnings or
malformed output, discard any Git output and use the ignore-aware walk with
scope `workspace-files`. The walk reads regular `.gitignore` files when entering
eligible directories and applies the ten documented Open Forge translation
rules. It reads nothing above the workspace, uses no global excludes or
`.git/info/exclude`, and gives tracked files no exemption. `.gitignore` matching
stays case-sensitive, although `applyTo` conditions match scanned files
case-insensitively. It prunes excluded directories and counts unsupported lines.
An unreadable or undecodable required `.gitignore` discards partial results and
returns `files-unavailable`.

Scope `workspace-files` means `workspace files filtered by .gitignore using Open
Forge rules`. Timeout or cancellation keeps the existing unavailable or
cancelled result and does not start the fallback. Unexpected implementation
failures remain `scan-failed`.

The no-scan result uses scope `all-files`.

Both strategies stay inside the exact selected workspace, including a workspace
inside a larger repository. They return files only and exclude symbolic links,
directory links, other reparse points, Git administrative paths, and submodule
contents. They skip every entry named `.git`. Deleted tracked paths are not
current files. The scan has one
30-second deadline covering its selected strategy and any fallback. It never
restarts that deadline. It reads candidate metadata and required `.gitignore`
contents, not other candidate file contents.

Each eligible path must satisfy every effective ancestor and local `applyTo`
condition. Alternatives within one condition are OR. Different files cannot
jointly satisfy different ancestors. Overwrite references use the base source's
established chain, and detached sources use their established local chain.
An established chain with no effective applyTo restriction returns the complete
all-files answer without scanning. This includes a chain with no conditions and
a chain whose every condition is recognized as match-all. Only a remaining
restrictive condition requests candidate enumeration. Invalid or unresolved
ancestry remains unavailable rather than becoming an empty set.
A successfully enumerated empty inventory means zero current matches, even
though the separate working-path applicability may remain pending.

Paths are workspace-relative with `/` separators, deduplicated and ordered by
ordinal comparison. Count all eligible matches before listing the first 100 at
every detail level. There is no additional limit option. `truncated` means that
matching paths were omitted from the list, not that the scan is incomplete.
Completeness describes the observed scan, not an atomic filesystem snapshot.

## Identity

The result identifies:

- Requested source reference.
- Automatic source ID and canonical workspace-relative path.
- Routed source type.
- Source state and route state.
- Routed, detached, not-routed, ambiguous, or unresolved state.
- Canonical or accepted compatibility entrypoint filename when applicable.
- Base and overwrite physical paths when a valid pair exists.
- A non-unique automatic-ID observation when exact-path or interactive source
  selection resolved only the physical source identity.

An existing supported source with no mechanically established route returns a
complete `not routed` identity when that absence is known exactly. Reading,
route structure, and inherited `Axioms` fields are not applicable rather than
zero.

A detached entrypoint reports its local identity and route structure. It does
not claim Loader-rooted task-start, parent-triggered, or later-continuity
reading facts because no Loader-rooted chain establishes them. Local topology
and local `#LoadNow` descendants remain applicable when they can be measured.

A known supported source without a route reports route-dependent reading,
selection, topology, and inherited-`Axioms` facts as not-applicable. Its own
physical source measurement and other facts that do not require a route remain
applicable.

## Reading Behavior

Reading behavior is prospective Framework behavior derived from the current
workspace. It is not a claim that an agent runtime observed a read.

### Task Start Or Resume

The command resolves the same task-start context as `context` without explicit
source operands and uses the same normalized `--for` path set when one is
supplied. It then reports whether the inspected logical source belongs to that
filtered set. The inspection operand does not add the inspected source.

Human output uses:

```text
Read at task start or resume: yes
```

or:

```text
Read at task start or resume: no
```

When an effective `applyTo` condition is pending because no working paths were
supplied, or invalid metadata prevents evaluation, `read.atStart` is unavailable
and null. Use the existing unavailable fact with an explicit reason, such as:

```text
Read at task start or resume could not be measured: No working paths were supplied to evaluate the source's applyTo conditions.
```

When the supplied paths do not match the full condition chain, report `no`.
When a path matches, report actual membership in the filtered startup context;
a condition match alone does not establish that the route is selected.

An explicitly inspected source remains inspectable when its conditions do not
match. That inspection does not activate nonmatching automatic or
`#KeepInMind` children. Keep a valid overwrite immediately after its base in
the inspected source layers. Authored tags remain metadata, but an unmatched
source has no effective automatic or `#KeepInMind` reread trigger. While
applicability is pending, report effective reading facts as unavailable when
their values depend on whether the source applies.

Inspecting a source does not add that source to the task-start calculation.

For a detached entrypoint, Loader-rooted task-start membership is
`not-applicable`. A known supported unrouted source has no established task-start
membership because no route establishes one. These are not negative readings and
are not rendered as `no`.

### Automatic Reading Trigger

The command explains the concrete trigger in ordinary language:

- A source with `#LoadNow` is read when its exposing parent is read.
- A source without an automatic trigger is read when its route is explicitly
  selected.
- A `#KeepInMind` entrypoint or ordinary file is read when its exposing parent
  is read, then refreshed at applicable review points while its scope remains
  active. Neither loading tag activates an otherwise unselected ancestor or scope.
- An overwrite is read immediately after its base.

These bullets describe effective reading behavior only when the source is
applicable. For an unmatched source, retain authored tags in metadata but do
not claim automatic or `#KeepInMind` rereading. When applicability is pending,
leave affected effective behavior facts unavailable with reasons.

The human renderer names the actual exposing parent or event. It does not use
`policy`, `target-sensitive`, `continuity boundary`, or another internal label
instead of explaining what happens.

For example:

```text
Read automatically when: memory/working is read
```

An untagged on-demand source says:

```text
Read automatically after another route: no
Read when this route is selected: yes
```

Structured output keeps typed reason codes for automation, including on-demand,
parent-triggered `#LoadNow`, entrypoint `#KeepInMind`, routed-file
`#KeepInMind`, and overwrite inheritance. Human output always explains the
corresponding event in ordinary words. For both `KeepInMind` kinds,
`relatedSourceId` identifies the exposing parent and `events` contains
`exposing-parent-read` followed by `later-review`. Later review applies only
while that scope remains active. A matching `applyTo` condition adds no
reading reason, because a condition only filters. The applicability facts
report whether supplied paths match.

Detached entrypoints have no Loader-rooted automatic trigger. Their local
`#LoadNow` descendants may still be measured as a local topology fact. Known
unrouted sources have no route-triggered automatic reading; the corresponding
route-dependent value is `not-applicable`.

### Later Reads

The command reports whether the source may be read again after task start and
states the actual occasions:

```text
May be read again: yes
When: after context restoration, before handoff or closeout, or after a change that may affect its follow-up work
```

or:

```text
May be read again: no
```

This means the current Framework says to revisit the source at those occasions.
It does not mean the source is read on every message, prompt, model request, or
tool call.

For a detached entrypoint or known supported unrouted source, Loader-rooted
later-read membership is `not-applicable`, not `no`.

## Context Cost

The command uses the accepted status measurements:

| Metric           | Meaning                                           |
| ---------------- | ------------------------------------------------- |
| Physical files   | Exact unique physical source-layer count          |
| Characters       | Exact Unicode scalar-value count                  |
| Size             | Exact UTF-8 byte length, displayed with IEC units |
| Estimated tokens | `ceiling(characters / 4)`, marked as an estimate  |

Human output omits character counts because bytes and estimated tokens provide
the useful route-inspection summary. Structured output retains exact characters
so all measurement-bearing commands use one typed measurement record.

The estimate is not a model tokenizer, context-window guarantee, billing value,
latency estimate, parsing cost, or runtime memory measurement.

### Own Source

`Own source` measures the inspected base and valid overwrite companion. It
includes complete physical file bytes, including frontmatter and generated
regions inside an entrypoint.

### Added By Selection

The command resolves the inspected source's selected route closure under the
same rules as `context`, without following ordinary links. It then subtracts
the current task-start context set.

`Selecting this route adds` measures that exact difference. It includes missing
ancestor entrypoints needed to establish the selected route, the target and
overwrite, visible `#LoadNow` descendants, and applicable scope-local loading
that is not already present at task start.

This is an incremental context measurement, not a claim that the route caused
existing task-start context. When every selected source is already present, the
human result says:

```text
Selecting this route adds: none; its required context is already read at task start
```

An empty selection difference is a measured zero and is complete. Human output
may say `none`; structured output retains numeric zero. It is not an unavailable
measurement.

### Automatically Read Below Through `#LoadNow`

For an entrypoint, `Automatically read below it` measures the unique descendant
sources reached through visible `#LoadNow` traversal after that entrypoint is
read. It excludes the inspected source and ancestor chain. It includes valid
overwrite layers immediately after their bases.

This measure is not applicable to an ordinary routed leaf. It remains distinct
from all structural descendants because on-demand descendants are not read only
because an ancestor entrypoint was read.

An entrypoint with no automatically read descendants has a measured zero
(`none` in human output), not an unavailable value. For a detached entrypoint,
local `#LoadNow` descendants remain applicable when its local topology is safe;
Loader-rooted reading comparisons remain `not-applicable`. For a known supported
unrouted source, route-based selection and descendant measures are
`not-applicable`.

Every applicable measurement distinguishes a numeric value, including zero,
from `unavailable` and `not-applicable`. An applicable value that cannot be
measured remains visibly `unavailable` and selects `incomplete`. Structured output
keeps all three states; human output never renders either unavailable or
not-applicable as zero.

### No Heaviness Score

The command reports exact measurements. It never assigns a `light`, `heavy`,
`too large`, grade, risk score, budget, or recommendation. Changes in size do
not produce `completed-with-warnings` by themselves. Users and automation may compare the
neutral facts with their own needs.

## Route Structure

For a routed source or a detached entrypoint with safe local topology, the
result reports:

- Root route.
- Ordered route chain.
- Direct exposing parent.
- Route depth.
- Direct routed file and child entrypoint counts when the subject is an
  entrypoint.
- Descendant routed file and entrypoint counts when the subject is an
  entrypoint.

Route depth is the number of source-ID route segments from the root route
through the inspected subject. A root entrypoint has depth `1`. A detached tree
uses the same local route-segment measure without claiming a Loader-rooted root
route.

Direct children and descendant counts come from current filesystem topology and
recognized source contracts, not from trusting current generated lines as an
independent inventory. `route inspect` does not compare that topology with the
current generated `Entries`; `index` regenerates `Entries`, and `doctor` owns
structural diagnosis.

For an ordinary routed leaf, child and descendant counts are not applicable. A
detached entrypoint reports applicable local topology, while a known supported
unrouted source reports route-dependent topology as not-applicable. An entrypoint
with no children reports numeric zero rather than omitting a measured empty
structure. minimal-detail output keeps these zero and not-applicable distinctions
visible.

### Why There Is No Scope Count

A scope is a narrowing role performed by a routed slug and entrypoint. It is not
a separately declared file type. Some slugs establish subject scopes while
others carry a defined route, component, or Memory-state role.

The command therefore does not count folders, route segments, entrypoints, or
tags and call them scopes. It shows the exact route chain, depth, parent,
children, and descendants. A mechanically established named scope role may be
retained in structured provenance, but unknown roles remain unknown.

## Rules And Customization

The result reports:

- Ordered Loader and ancestor entrypoint sources that contribute inherited
  `Axioms`.
- Whether the inspected entrypoint contributes local substantive `Axioms`.
- Applicability state, the declared and inherited conditions that form the
  route chain, and the supplied paths that match the complete chain. With no
  `--for`, a conditioned source has pending applicability and no matching paths.
  With paths supplied and no effective conditions, the state is `unconditioned`
  and every path is compatible, while `matchingPaths` remains empty because no
  condition matched. With a condition, a path belongs to `matchingPaths` only
  when it satisfies every condition. Paths omitted from
  `matchingPaths` do not match the chain. Patterns match supplied and scanned
  paths case-insensitively. Paths that differ only in case stay separate, and
  `matchingPaths` keeps each supplied spelling. Invalid metadata has state `invalid`
  and remains subject to the existing metadata finding. A pending condition
  does not claim unconditional `atStart` reading. A matched condition does not
  itself establish task-start membership. For parent `src/**` and child
  `**/*.cs`, `--for=src/Order.cs` reports both conditions in the chain and
  includes that path in `matchingPaths`.
- The base and overwrite relationship.

Human output lists source IDs, not rule bodies. Use `context` with exact section
projection to read inherited rules.

An inherited sentinel, empty section, or missing optional local `Axioms`
section contributes no new local rule. The command does not interpret an
ordinary `Axioms` heading in a routed leaf as active Framework rules because
only the Loader and recognized entrypoints can define them.

The command does not report Extension ownership or managed-file state. Those
are lifecycle facts rather than the reading and route behavior inspected here.

## Human Output

Every semantic result is rendered by the shared native report. --format text
is the default. The applicable global flags are --workspace <path>, --format
<text|json>, --detail <minimal|standard|full|debug>, repeatable
--detail-filter <error|warning|info|all>, --help, and --version. The default
detail is minimal; standard adds workspace and command-specific context, full
adds all bounded facts, and debug adds bounded diagnostics on stderr. Detail
does not change semantics, counts, or status. Filters select finding severities;
all is the default filter.

The catalogue text by detail level is:

`minimal`:

```text
memory  .agents/memory/_memory.md

Where this source belongs
  Route chain: memory
  Parent: none (Loader root)
  Direct children: 4 entrypoints
  Descendants: 11 entrypoints

When it is read
  At task start or resume: yes
  Read automatically when the Loader is read
  May be read again later: no

Context size
  This file: 3.36 KiB, about 861 tokens
  Selecting this route adds: nothing (already in startup context)
  Read automatically below it through #LoadNow: 6 files, 7.03 KiB, about 1801 tokens
```

Lines that do not apply are omitted: `Direct children` when a file has none,
`Read automatically below it` when nothing is tagged. Unusual facts appear as
extra lines in the first block: `Entrypoint name: index.md (compatibility
name; the canonical name is _memory.md)`, `Overwrite file: .agents/memory/_memory.overwrite.md`.

`standard` adds `Workspace:`, the Axioms block (`Inherited rules from:
loader`, `Local rules: yes`), and the tags line.

`full` adds the reason for the status, the selected-closure measurements
(`Selected context: 11 files, 14.41 KiB, about 3689 tokens`, `Already in
startup context: ...`), how the source was selected, and the physical layer
paths.

Results with completed, completed-with-warnings, or incomplete status use
stdout. Invalid-input, blocked, failed, and cancelled results use stderr.
A parser failure is text on stderr without a result envelope.

When requested, the matching-files block remains visible at minimal detail,
including paths, count, scope, completeness, truncation, and any limitation.
Standard adds the existing applicability explanations. Full adds existing
provenance and evidence. Debug has the same primary result as full and bounded
diagnostics on stderr. `--detail-filter` never hides the block or changes its
count. The [matching-files transcripts](#matching-files-transcripts) define its
text, including the exact scope labels and zero-match sentence.

## Structured Output

--format json emits one schema-3 envelope on stdout for each semantic result.
The envelope has exactly these fields:

```text
{
  schemaVersion: 3,
  command,
  status,
  detail,
  filter,
  workspace,
  summary,
  findings,
  effects,
  counts,
  limitations,
  data,
  recovery,
  next
}
```

The command is exactly route inspect; data follows the catalogue. When
`--for` is supplied, the result also echoes normalized `workingPaths` at every
detail level. At standard and full detail, applicable sources include
`applicability { state, conditions: [ { source, patterns } ], matchingPaths }`.
The state is `unconditioned` when a supplied path set reaches a source with no
effective condition, `pending` when an effective condition exists and no paths
were supplied, `matched` when at least one supplied path satisfies the full
chain, `unmatched` when none does, and `invalid` when metadata prevents
evaluation. A pending record retains its conditions and has
`matchingPaths: []`. An unconditioned record with `--for` also has
`matchingPaths: []`; its state conveys compatibility. Omit applicability for an
unconditioned source when no paths were supplied. Pending and unmatched
conditions do not claim unconditional task-start reading.

`applicability.matchingPaths` describes supplied `--for` paths.
`matchingFiles.paths` independently lists current files from the requested scan.
Neither result substitutes for the other.

| Level    | `data`                                                                                                                                                                                                                                                                                                                                                        |
| -------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ id, path, kind, entrypointForm, overwritePath, belongs { routeChain, parent, directChildren { files, entrypoints }, descendants { files, entrypoints } }, read { atStart, automaticallyWhen, mayReadAgain }, size { own, adds, loadNow }, workingPaths?: [ ... ], matchingFiles?: { scope, complete, count, paths, pathLimit, truncated, reason, note } }` |
| standard | + `axioms { inheritedFrom: [...], local }`, `tags`, and `applicability { state, conditions: [ { source, patterns } ], matchingPaths: [ ... ] }` when conditions or `--for` apply                                                                                                                                                                              |
| full     | + `selected { closure, startupOverlap }`, `selection { kind, method, requested }`, `layers: [ { path, kind } ]`, `statusReason`, and the same applicability facts                                                                                                                                                                                             |
| debug    | Same primary data as full, with bounded diagnostics on stderr                                                                                                                                                                                                                                                                                                 |

Human and JSON output are projections of one typed result. data is null only at
the parser boundary before command binding. There is no alternate JSON
projection.

### Matching-files data

Add `data.matchingFiles` only when `--matching-files` is requested. All eight
fields are present at every detail level, including debug. Invalid source
cardinality, invalid working paths, and workspace binding failures retain the
requested block with `source-unavailable` and `scope: null`. No scan runs on
these binding paths, and the result stays `invalid-input` with exit 4. Without
the flag, the block remains absent. For example:

```json
{
  "matchingFiles": {
    "scope": "git-tracked-and-untracked",
    "complete": true,
    "count": 2,
    "paths": ["docs/guide.md", "docs/reference.md"],
    "pathLimit": 100,
    "truncated": false,
    "reason": null,
    "note": null
  }
}
```

| Field       | Shape                                                                                                                                                                                                                                                                                 |
| ----------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `scope`     | `"git-tracked-and-untracked"`, `"workspace-files"` for the ignore-aware Open Forge walk, `"all-files"`, or `null` when no scope could be established                                                                                                                                  |
| `complete`  | Boolean                                                                                                                                                                                                                                                                               |
| `count`     | Nonnegative integer when a scan is complete, otherwise null. The all-files answer is complete with a null count because it runs no scan.                                                                                                                                              |
| `paths`     | Ordered string array with at most 100 entries                                                                                                                                                                                                                                         |
| `pathLimit` | Integer `100`                                                                                                                                                                                                                                                                         |
| `truncated` | `true` exactly when a complete count exceeds 100                                                                                                                                                                                                                                      |
| `reason`    | `null` on success, otherwise one finite reason below                                                                                                                                                                                                                                  |
| `note`      | `No current files match this condition. Planned files may still match.` when a complete count is zero, `Skipped unsupported .gitignore lines: N.` when lines were skipped, `No effective applyTo restriction. Every file applies. No scan was run.` for `all-files`, otherwise `null` |

When unsupported lines are skipped, use `Skipped unsupported .gitignore lines: N.`
as the note. When the complete count is zero, append that sentence to the
existing zero-match note with one space. A nonzero count with matches uses only
the skipped-lines sentence. The count includes only unsupported lines
encountered during the walk. No paths or raw patterns are included.

For `scope: "all-files"`, `complete` is true, `count` is null, `paths` is
empty, `truncated` is false, and `reason` is null. Completeness describes the
applicability answer. No inventory was measured.
Here `count: null` means unmeasured, never zero. The `Complete => Reason is
null` rule holds. The all-files answer adds no finding, warning, or failure. An
otherwise complete inspection stays `completed`, exit 0.

On failure, discard partial candidates and return `complete: false`,
`count: null`, `paths: []`, and `truncated: false`. Retain an established scope,
using `workspace-files` once the ignore-aware fallback starts. There are no
lower-bound counts.

The finite reasons and exact limitation sentences are:

| Reason                  | Text                                                                            |
| ----------------------- | ------------------------------------------------------------------------------- |
| `source-unavailable`    | `The source could not be resolved for matching-file inspection.`                |
| `condition-unavailable` | `The source's effective applyTo conditions could not be established.`           |
| `scan-timeout`          | `The matching-file scan did not finish within 30 seconds.`                      |
| `scan-failed`           | `The matching-file scan could not be completed.`                                |
| `files-unavailable`     | `Required file information or .gitignore content could not be read or decoded.` |
| `unsafe-path`           | `The matching-file scan encountered a path outside the workspace boundary.`     |
| `cancelled`             | `The matching-file scan was cancelled.`                                         |

The four ordinary Git failures select the ignore-aware walk. A timeout or
cancellation keeps its existing result and does not start the fallback. A
candidate-metadata failure or an unreadable or undecodable required `.gitignore`
uses `files-unavailable` and discards partial results.

## Semantic Results

| Status                  | When                                                    | Headline                                                                                  | Exit | Stream |
| ----------------------- | ------------------------------------------------------- | ----------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | resolved                                                | `<id>  <path>`                                                                            |    0 | stdout |
| completed-with-warnings | resolved by exact path or choice while the ID is shared | headline + warning row `The ID <id> also matches <other>. Use the exact path to be sure.` |    2 | stdout |
| incomplete              | a fact could not be measured or a layer read            | headline, blocks with the missing fact stated, warning rows                               |    3 | stdout |
| invalid-input           | unknown source, the Loader, several operands            | `Cannot inspect <ref>: <problem>.`                                                        |    4 | stderr |
| blocked                 | ambiguous route or overwrite, unsafe path               | `Cannot inspect <ref>: <reason>.`                                                         |    5 | stderr |
| failed                  | unexpected error                                        | `Route inspect stopped because of an unexpected error: <reason>.`                         |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                | `Route inspect was cancelled.`                                                            |  130 | stderr |

### Current merged behavior and open questions

Unknown-source results select `open-forge route list --depth all` in both text
and JSON, retaining an explicit `--workspace`. Exact-path and pending-working-path
retries retain the inspection options and presentation options, with paths
quoted by the shared supported-shell helper. Other catalogue differences remain
open: some rows select `open-forge doctor` where the catalogue says fix by hand,
or select a next action where it says none.

The catalogue and current native report also differ in the detail of some
finding and next-action wording. This contract records the current report and
does not choose which wording to retain.

## Errors And Boundaries

The finding catalogue is:

| Code                                   | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                           | Next                                                                                                                                                                                              |
| -------------------------------------- | -------- | --------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| route-inspect.invalid-source-reference | error    | invalid-input         | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.invalid-source-reference`). | `open-forge route list --depth=all`                                                                                                                                                               |
| route-inspect.unknown-source           | error    | unknown-source        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.missing-source           | error    | unknown-source        |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.missing-source-file      | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.missing-source-file`).      | `open-forge route list --depth=all`                                                                                                                                                               |
| route-inspect.multiple-sources         | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.multiple-sources`).         | none                                                                                                                                                                                              |
| route-inspect.loader-subject           | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.loader-subject`).           | `open-forge route list`                                                                                                                                                                           |
| route-inspect.invalid-workspace        | error    | workspace-unavailable |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.workspace-unavailable    | error    | workspace-unavailable |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.invalid-working-path     | error    | invalid-input         | `Each --for path must resolve inside the selected workspace.`                                                                                                                                                                                                                                                                                                     | `open-forge route inspect --help`                                                                                                                                                                 |
| route-inspect.unsafe-workspace         | error    | workspace-unsafe      |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.ambiguous-source         | error    | source-ambiguous      | (the prompt resolves it in a terminal)                                                                                                                                                                                                                                                                                                                            |                                                                                                                                                                                                   |
| route-inspect.ambiguous-route          | error    | route-ambiguous       |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.ambiguous-overwrite      | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.ambiguous-overwrite`).      | fix by hand                                                                                                                                                                                       |
| route-inspect.unsafe-source            | error    | source-unsafe         |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.unsupported-source       | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.unsupported-source`).       | none                                                                                                                                                                                              |
| route-inspect.orphan-overwrite         | error    | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.orphan-overwrite`).         | fix by hand                                                                                                                                                                                       |
| route-inspect.unreadable-source        | warning  | inspection-incomplete |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.incomplete-route         | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.incomplete-route`).         | `open-forge doctor`                                                                                                                                                                               |
| route-inspect.unavailable-fact         | warning  | local                 | `Route facts could not be measured: No working paths were supplied, so effective loading is pending.` when pending loading needs working paths, otherwise `<fact> could not be measured: <reason>.`                                                                                                                                                               | Pending-working-path retries follow the retained request and quoting rule above. Scan-only failures select `open-forge route inspect --help`; other unavailable facts select `open-forge doctor`. |
| route-inspect.automatic-id-not-unique  | warning  | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.automatic-id-not-unique`).  | none                                                                                                                                                                                              |
| route-inspect.not-routed               | info     | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.not-routed`).               | `open-forge index` when its parent is routed                                                                                                                                                      |
| route-inspect.detached-source          | info     | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.detached-source`).          | none                                                                                                                                                                                              |
| route-inspect.compatibility-entrypoint | info     | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.compatibility-entrypoint`). | none                                                                                                                                                                                              |
| route-inspect.valid-overwrite          | info     | local                 | [selection](../../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Route/Inspect/Shared/Wording/RouteInspectWording.cs); [independent forms](../../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`route-inspect.valid-overwrite`).          | none                                                                                                                                                                                              |
| route-inspect.operation-failed         | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |
| route-inspect.interrupted              | error    | interrupted           |                                                                                                                                                                                                                                                                                                                                                                   |                                                                                                                                                                                                   |

Findings retain code, severity, family, message, subject, cause, and next
action when available. Counts are:

`ownBytes`, `ownTokens`, `addedFiles`, `addedBytes`, `addedTokens`,
`loadNowFiles`, `loadNowBytes`, `loadNowTokens`, `directChildren`, `descendants`.

### Matching-file failures

| Situation                                                                                 | Result                                                                    |
| ----------------------------------------------------------------------------------------- | ------------------------------------------------------------------------- |
| Complete scan, including zero matches                                                     | Does not itself raise status                                              |
| Git cannot start or the workspace is not a work tree                                      | Select the ignore-aware walk, which can complete                          |
| Repository refusal                                                                        | Select the ignore-aware walk, which can complete                          |
| Inventory fails after a confirmed work-tree probe, including warnings or malformed output | Discard Git output, then select the ignore-aware walk, which can complete |
| Scan timeout or caller cancellation                                                       | Keep the existing unavailable or cancelled result. Do not fall back.      |
| Unexpected implementation failure                                                         | `scan-failed`, exit 1                                                     |
| Candidate metadata unavailable or required `.gitignore` unreadable or undecodable         | `files-unavailable`, exit 3                                               |
| Invalid condition chain                                                                   | `incomplete`, exit 3                                                      |
| Containment violation                                                                     | `blocked`, exit 5                                                         |
| Existing invalid or blocked source selection                                              | Preserve that result and do not scan                                      |

Use the existing `route-inspect.unavailable-fact` condition for scan
unavailability. Its finding wording stays intact. The matching-files block
supplies the precise limitation. When scanning is the only unavailable fact,
the next action is `open-forge route inspect --help`, with the exact reason
`Use --for <path> to inspect supplied working paths without scanning.` Preserve
higher-priority source-resolution actions.

## Scenarios

`entrypoint`, `routed-file`, `load-now-child`, `keep-in-mind`, `overwrite-pair`,
`compatibility-entrypoint`, `not-routed-file`, `id-not-unique-exact-path`
(warnings), `ambiguous-id-prompt`, `unknown-source` (invalid),
`loader-subject` (invalid),
`unreadable-source` (incomplete), `orphan-overwrite` (blocked).

Applicability is reported as `unconditioned`, `matched`, `unmatched`, `pending`,
or `invalid` in the applicability data. These states do not add finding codes or
status values. Existing completeness rules determine whether an unavailable
requested fact makes the profile incomplete.

Prompt rules from the catalogue:

When an ID matches several files in a terminal: Select among the paths (see
[04 interaction system](../../../../../../archived/cli-development/tasks/task30-g4/04-interaction-system.md)). The result then carries the warning row above.

## Representative Transcripts

### completed

```text
docs  .agents/docs/_docs.md

Where this source belongs
  Route chain: docs
  Parent: none (Loader root)
  Direct children: 2 files
  Descendants: 2 files

When it is read
  At task start or resume: yes
  Read automatically when the Loader is read
  May be read again: no

Context size
  This file: 156 B, about 39 tokens
  Selecting this route adds: nothing (already in startup context)
```

### completed-with-warnings

```text
docs/guide  .agents/docs/guide.md
  Warning  docs/guide  ID is not unique
         The ID docs/guide also matches .agents/docs/guide/_guide.md. Use the exact path to be sure.
```

### incomplete

```text
docs/guide  .agents/docs/guide.md
  Warning  .agents/docs/guide.md  Source could not be read
         .agents/docs/guide.md could not be read completely.

Where this source belongs
  Route chain: docs -> guide
  Parent: docs

When it is read
  At task start or resume could not be measured: The loading facts needed for reading classification are unavailable.
  Read automatically could not be measured: The loading facts needed for reading classification are unavailable.
  May be read again could not be measured: The loading facts needed for reading classification are unavailable.

Context size
  This file could not be measured: The selected source body is unavailable.
  Selecting this route adds could not be measured: The selection addition cannot be established completely.
Next: open-forge doctor
```

### invalid-input

```text
Cannot inspect missing/source: No source has the ID missing/source.
Next: open-forge route list --depth all
```

### blocked

```text
Cannot inspect .agents/orphan.overwrite.md: orphan.overwrite.md has no orphan.md beside it.
Workspace: <workspace>
Next: open-forge doctor
```

### failed

```text
Route inspect stopped because of an unexpected error: <reason>.
```

### cancelled

```text
Route inspect was cancelled.
```

### Matching-files transcripts

These blocks accompany the ordinary inspection report at every detail level.
At every detail level, an all-files answer renders:

```text
Matching files: all files
No effective applyTo restriction. Every file applies. No scan was run.
```

This answer has no `Scan scope:` or `Scan completeness:` line.

The corresponding `matchingFiles` value is:

```json
{
  "scope": "all-files",
  "complete": true,
  "count": null,
  "paths": [],
  "pathLimit": 100,
  "truncated": false,
  "reason": null,
  "note": "No effective applyTo restriction. Every file applies. No scan was run."
}
```

A complete Git scan renders:

```text
Matching files: 2
Scan scope: existing Git tracked and untracked files, excluding ignored untracked files
Scan completeness: complete
  docs/guide.md
  docs/reference.md
```

A capped list renders this block followed by the first 100 paths:

```text
Matching files: 143
Scan scope: existing Git tracked and untracked files, excluding ignored untracked files
Scan completeness: complete
Listed paths: 100 of 143
```

A complete zero renders:

```text
Matching files: 0
Scan scope: existing Git tracked and untracked files, excluding ignored untracked files
Scan completeness: complete
No current files match this condition. Planned files may still match.
```

An ignore-aware walk uses this exact scope line in the same block:

```text
Scan scope: workspace files filtered by .gitignore using Open Forge rules
```

For example, a complete fallback scan renders:

```text
Matching files: 2
Scan scope: workspace files filtered by .gitignore using Open Forge rules
Scan completeness: complete
  docs/guide.md
  docs/reference.md
```

When the walk skips unsupported lines, it reuses `note`:

```text
Matching files: 0
Scan scope: workspace files filtered by .gitignore using Open Forge rules
Scan completeness: complete
No current files match this condition. Planned files may still match. Skipped unsupported .gitignore lines: 2.
```

A candidate-metadata failure or an unreadable or undecodable required
`.gitignore` renders:

```text
Matching files: unavailable
Scan scope: workspace files filtered by .gitignore using Open Forge rules
Scan completeness: incomplete
Required file information or .gitignore content could not be read or decoded.
```

An unavailable scan without an established scope renders `Scan scope:
unavailable`. For example, unresolved effective conditions render:

```text
Matching files: unavailable
Scan scope: unavailable
Scan completeness: incomplete
The source's effective applyTo conditions could not be established.
```

A failed Git inventory falls back to the ignore-aware walk. If that walk cannot
read a required `.gitignore`, it retains its workspace scope:

```text
Matching files: unavailable
Scan scope: workspace files filtered by .gitignore using Open Forge rules
Scan completeness: incomplete
Required file information or .gitignore content could not be read or decoded.
```

### Pending working paths at minimal detail

When loading facts depend on working paths that were not supplied, minimal
detail states the cause. This also applies when the inspected source is
unconditioned and a conditioned automatic entry elsewhere makes its startup
context measurements unavailable. The finding code remains
`route-inspect.unavailable-fact`, the status remains `incomplete`, and the exit
code remains 3.

For `open-forge route inspect maps`, the warning and next action are:

```text
  Warning  .agents/maps/_maps.md  Route fact is unavailable
         Route facts could not be measured: No working paths were supplied, so effective loading is pending.

Next: open-forge route inspect .agents/maps/_maps.md --for <path>
```

The next-action reason is `Supply working paths with --for to evaluate pending
loading conditions.` Other unavailable facts retain their generic wording.
Source-resolution findings retain their existing actions. A scan-only failure
retains the matching-files action defined above.

## Related Current Sources

- [route inspect Command Contract Set](_inspect.md)
- [Route Inspect Behavior Contract](behavior.md)
- [CLI Command Contract Set — Interface Contract](../../../command-contract-set.md#interface-contract)
- [Global CLI Flags](../../shared/global-flags/interface.md)
- [CLI Source References](../../shared/source-references/interface.md)
- [Context Interface Contract](../../context/interface.md)
- [Status Interface Contract](../../status/interface.md)
- [Doctor Interface Contract](../../doctor/interface.md)
- [Route Init Interface Contract](../init/interface.md)
- [Route Create Interface Contract](../create/interface.md)
- [Route Update Interface Contract](../update/interface.md)
- [Find Interface Contract](../../find/interface.md)
- [Index Interface Contract](../../index-candidate/interface.md)
- [CLI Architecture](../../../architecture.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
- [Routing Model](../../../../framework/routing/model.md)
- [Loading And Refreshing Context](../../../../framework/routing/loading.md)
- [Route Scope And Inheritance](../../../../framework/routing/scope.md)
- [Routing Paths And Identity](../../../../framework/routing/paths.md)
- [Overwrite Customization](../../../../framework/routing/overwrites.md)
- [Routed Markdown Representation](../../../../framework/markdown/routes.md)
- [Markdown Compatibility Boundary](../../../../framework/markdown/compatibility.md)
- [Canonical Markdown Syntax](../../../../framework/markdown/syntax.md)
- [Core Primitive Model](../../../../framework/primitives/model.md)
- [Open Forge Framework Architecture](../../../../framework/architecture.md)
- [Accepted State And Synchronization](../../../../framework/truth.md)
- [Open Forge Principles](../../../../principles.md)

## Executable Wording References

Exact wording is owned by the linked typed factories. Selection, output coordinates and behavioral requirements remain in this contract and its existing semantic owners. The independent fixture preserves the original reviewed message forms.

CLI help syntax: [`route.inspect.help.syntax`](../../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Route/Inspect/RouteInspectText.cs).

<!-- @OpenForgeTextRef route.inspect.help.syntax -->
