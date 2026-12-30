---
open-forge:
  description: Current Crystallized public interface for rebuilding bounded generated `Entries` from routed topology and authored metadata
  responsibility: Define the current public surface and observable result for the current `index` command
  tags: [Memory, Crystallized, CLI, Release, Command, Index, Interface, CurrentTruth]
---

# Index Interface Contract

Index is a command that completes missing metadata and rebuilds navigation in routed Markdown.

See the [shared rules](../_contracts.md#shared-rules).

For example, a routed leaf selects its exposing parent. Index rebuilds that parent's
`Entries` from all its direct children and completes any eligible missing chain.

## Workspace Layout

Index maintains the selected context folder and reachable native Skill catalogues. Deliberately omitted loader rows remain omitted.

Registered outside trees join discovery with exact `./path` source identities. Bare Index and explicit Loader selection maintain an outside tree only when its anchor is listed. Exact explicit selection can maintain an unlisted registered tree without relisting it, including completion of its required chain when the Loader is absent. The selected outside directory must be available and each effect must remain inside its physical boundary. File inclusion alone supplies no maintenance authority.

## Help

The purpose sentence is: Complete missing metadata and navigation after edits to routed Markdown.

### Usage

```text
open-forge index [<source-reference>...] [options]
```

## Status

This is the current Crystallized public contract for `index`. The
[Behavior Contract](behavior.md) defines how Index runs and verifies the plan.
The [Technical Design](technical-design.md) records the implementation.

The CLI is available as a public beta. Distribution records published versions,
and CLI Development records current implementation and release work.

## Forgiving Maintenance

In one checked plan, Index fills in missing descriptions and tags in eligible
user-owned routed Markdown, creates required entrypoints below recognized roots
and rebuilds `Entries`. For eligible sources, Task 79 D1 and D2 replace the
warning-only rule and the exclusion of missing intermediate entrypoints.

The [completion rules](../../technical-designs/forgiving-maintenance.md#metadata-completion-in-index)
define eligible sources, exclusions, heading and filename defaults, category
tags, form and partial fields. A managed entrypoint can still receive an
eligible `Entries` update even when Index can't complete its metadata.

| Result                              | Exact human text                                                                                                                                            |
| ----------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Completion applied                  | `Created <K> entrypoints and completed metadata in <N> files.`, naming only non-zero parts with singular forms, for example `Completed metadata in 1 file.` |
| Completion preview                  | `Would create <K> entrypoints and complete metadata in <N> files.`, with the same rules                                                                     |
| Navigation rename headline, applied | `Renamed <R> navigation files.`, using `1 navigation file` for one rename. Join this part with any non-zero creation and metadata-completion parts.         |
| Navigation rename headline, preview | `Would rename <R> navigation files.`, with the same singular and combination rules.                                                                         |
| Metadata applied                    | `<path>  metadata completed, your content was kept`                                                                                                         |
| Metadata preview                    | `<path>  metadata would be completed, your content would be kept`                                                                                           |
| Entrypoint applied                  | `<path>  entrypoint created`                                                                                                                                |
| Entrypoint preview                  | `<path>  entrypoint would be created`                                                                                                                       |
| Navigation file renamed, applied    | `<new-path>  renamed from <old-name>, your rules were kept`, one row instead of a created and a deleted file                                                |
| Navigation file renamed, preview    | `<new-path>  would be renamed from <old-name>, your rules would be kept`                                                                                    |
| Malformed source                    | `<path> has invalid frontmatter. It was left unchanged. Other files were indexed.`                                                                          |
| Malformed preview                   | `<path> has invalid frontmatter. It was left unchanged. Other files would be indexed.`                                                                      |
| Malformed next                      | `Fix the frontmatter in <path>, then run open-forge index.`                                                                                                 |
| Source is not UTF-8                 | `<path> is not UTF-8 text. It was left unchanged. Other files were indexed.`, with `would be indexed` in a preview                                          |
| Not UTF-8 next                      | `Save <path> as UTF-8, then run open-forge index.`                                                                                                          |

List every created path and every `Entries` change. Report zero completion counts
accurately. Navigation-only and verified no-op headlines keep their usual text.

Count proven navigation renames separately from new entrypoints. When all three
parts are present, use `Created <K> entrypoints and renamed <R> navigation files and completed metadata in <N> files.`
Preview uses `Would create`, `rename` and `complete`.

Completing eligible fields produces no warning. Each readable malformed ordinary
source gets one `index.metadata-skipped` error and makes the result `incomplete`
at exit 3, even when no other file needs a change. See
[planning](behavior.md#forgiving-maintenance) for skipped rows and independent work.

A readable file with an ambiguous `Entries` section gets one
`index.generated-region-unsafe` warning. Count it once in `filesSkipped`. If this
is the only issue, return `completed-with-warnings` and exit 2. Unreadable files
and unsafe paths still stop the plan.

The [wire inventory](../../technical-designs/forgiving-maintenance.md#safety-and-wire-inventory)
defines the additive schema-3 arrays and counts, including how renames affect
`entrypointsCreated`, `navigationFilesRenamed` and the Create and Delete effects.
Existing file, section and directory effect kinds still cover the writes.
After successful application, print one next action from fresh observations or
`Next: open-forge doctor` for verification. Preview never reports application or health.

## Private routes

Index keeps shared entrypoints in navigation and skips private contents even
when you select them directly. See [Route Sharing](behavior.md#route-sharing)
for the lock checks and the effect on local discovery.

Given the same workspace bytes and explicit input, the command selects the same
regions, produces the same generated lines and ordering, and returns the same
semantic result. Repeating a successful application against unchanged input
returns a verified no-op.

## Related contracts

- [Routed Markdown Representation](../../../framework/markdown/routes.md)
  defines generated `Entries` syntax and ownership.
- [Routing Model](../../../framework/routing/model.md)
  defines direct routed children.
- [Overwrite Contract](../../../framework/routing/overwrites.md)
  defines why overwrite companions are never indexed independently.
- [Shared CLI Operation Contract](../../shared-operation-contract.md) defines
  cross-command operation conventions.

## Shared Schema And Process Exits

The accepted [Shared Result Coordinates](../shared/result-coordinates/interface.md)
defines the shared exact structured-result schema, schema version and compatibility
rules, and numeric process-exit mapping. `index` uses those shared definitions;
it does not add a command-specific schema or exit mapping. The [Technical
Design](technical-design.md#json-and-presentation) describes their accepted
serialization realization without changing their authority.

## Syntax

The complete accepted command form is:

```text
open-forge index [source-reference...]
  [--dry-run]
  [global flags]
```

Source references are optional positional operands. The only local flag is the
optional Boolean `--dry-run`. Index takes no `--all`, `--yes`, `--force`,
automatic or enrichment flags. It has no saved-plan mode or aliases.

## Workspace

`index` uses the exact current working directory, or the exact
`--workspace <path>` value when supplied.

The command never searches parent directories, substitutes a Git root, or
infers another workspace from a source operand.

A missing, unavailable, or non-directory workspace is blocked. Workspace
selection alone does not establish a valid Loader or routed topology.

## Operands And Flags

### Source operands

Zero source operands are valid. Omitting all source operands selects the
complete Loader-rooted topology described in [Rooted selection](#rooted-selection).

Each operand resolves independently as a source ID or exact
`./<workspace-path>`. See [CLI Source References](../shared/source-references/interface.md)
for quoting, exact matches, collisions, disambiguation and overwrite identity.
A directory path is invalid. To select an entrypoint, use its ID or exact file
path. See [Several selections](#several-selections) for overlaps.

### `--dry-run`

Omit `--dry-run` to confirm application without another prompt.
`--dry-run` takes no value. It previews the complete application plan and
reports that no files changed. Repeating it has the same effect as using it
once. It grants no extra permission or bypass. Value-bearing flags keep their
own repetition rules.

A safe preview with changes returns `completed` unless a finding changes the
status. Excluded ordinary missing metadata keeps its `completed-with-warnings`
finding and exit 2. A skipped readable malformed source still gives
`incomplete` with the exact source and cause. Preview keeps the other error
and cancellation mappings. It creates no recovery artifact and never reports
unwritten bytes as verified on disk.

### Global flags

All six [global flags](../shared/global-flags/interface.md) apply without
exceptions, including their composition, repetition, terminal modes and errors.

## Selection

### Rooted selection

The smallest valid invocation is:

```text
open-forge index
```

With no source operand, the command starts from the selected layout’s loader in
the workspace.

For primary content when that Loader is present, each intended root is one structurally valid,
physically unique recognized entrypoint that directly represents one
primary category folder in the selected layout. A folder has
[one entrypoint](../../../framework/markdown/compatibility.md#accepted-new-cli-entrypoint-filenames). The operand-free form
selects the Loader's generated region and every entrypoint region reachable from
those intended roots through the current routed topology.

A missing Loader forms zero intended roots and blocks the operand-free form. It
does not make explicit sources invalid: an explicit selection whose detached
closure is complete may proceed. The command never adopts another Loader or
silently includes an unreachable detached tree.

Rooted selection includes eligible chains that Index will create.
Stale generated lines can't add, hide or order primary sources. For outside
trees, a conditioned Loader row counts as a listing. Its metadata and
conditions stay intact. Index can restore a missing anchor from its registration
without adding a Loader row or selecting ancestors above that registration.

For each reachable native Skill, Index also selects catalogues in the package's
immediate child directories. See [Skill catalogues](behavior.md#skill-catalogues)
for the search limits. This selection doesn't activate a Skill or add a runtime route.

### Entrypoint selection

Representative forms are:

```text
open-forge index memory
open-forge index .agents/memory/_memory.md
```

An entrypoint operand selects the selected entrypoint's generated region, every
entrypoint region reachable below it through direct routed children, and its
direct exposing parent region when that parent exists.

The direct exposing parent is included because its generated entry reflects the
selected entrypoint's authored description and tags. Higher ancestors are not
included merely because they are ancestors; their direct-child metadata does
not depend on the selected entrypoint.

The entrypoint descendant closure is complete. The caller does not need to list
every descendant.

The same catalogue selection applies when you select a Loader or entrypoint
that reaches a native Skill. Selecting `SKILL.md` directly selects only its
existing exposing parent. Selecting a detached catalogue directly follows
[Detached entrypoint selection](#detached-entrypoint-selection).

### Routed-leaf selection

Representative form:

```text
open-forge index skills/experience-design
```

A routed leaf selects only its direct exposing parent and its required
eligible chain. Regenerating that parent includes all its current direct children.

A source with no mechanically established exposing entrypoint has no valid
generated target. The command completes an eligible missing exposing chain or blocks with a useful next action when that chain cannot be established.

### Detached entrypoint selection

An explicitly selected entrypoint may be maintained as a detached source when
its local entrypoint and descendant topology is complete and unambiguous.

A detached selection includes its local subtree and any direct parent present in
that same topology. It does not invent a missing Loader or parent and does not
classify the source as an installed Framework.

Index completes eligible gaps below an established root. An unregistered
detached selection gets no inferred root, chain or metadata completion.

### Overwrite selection

A source reference naming a valid overwrite companion resolves to its base
logical source under the shared source-reference contract. Target selection uses
the base source's route relationship.

Overwrite content, frontmatter, descriptions, and tags never contribute to a
generated entry. `index` never modifies an overwrite companion. An orphan or
ambiguous overwrite cannot establish a valid logical source and blocks
selection.

### Several selections

Representative form:

```text
open-forge index memory skills/experience-design
```

Several source operands union every selected target closure and process each
generated region once. Duplicate operands and overlapping subtrees do not
duplicate work, diffs, or result entries.

Target regions are ordered by canonical workspace-relative containing-file path
using ordinal comparison. Filesystem enumeration order, locale, operand
overlap, and discovery timing do not change that order.

### Physical identity conformance

On the current host, compatible paths to one physical entrypoint give one
logical selection, one target region, one plan item and at most one effect.
A proven incompatible alias blocks selection. The
[alias rules](../../technical-designs/generated-navigation.md#loader-and-topology-rules)
require matching route and document forms. Cross-host case, Unicode and
device-name equivalence is undecided. Route and Context facts stay unchanged.

## Authoritative Projection

Filesystem topology and authored source metadata define expected generated
navigation. Current generated `Entries` are comparison input only; they never
become a second route inventory or a metadata fallback.

For each selected Loader or entrypoint, the observable expected projection
contains one canonical generated entry per current direct routed child, after
safe topology and metadata facts are evaluated, with entries sorted by
canonical containing-file-relative destination using ordinal comparison.

Proven incompatible aliases, or two children that cannot
retain distinct safe destinations, block the complete selected plan. A page and a
folder may share a name, because their paths differ.

Ordinary indexed Markdown and entrypoints contribute their authored
`description`, tags, and optional `applyTo` patterns. A recognized native
source such as `SKILL.md` contributes the metadata and classification defined by
its source contract.

Index checks both locations for [file conditions](../../../framework/markdown/syntax.md#file-conditions).
Equivalent `applyTo` declarations count once. Invalid or conflicting declarations
are malformed metadata. Index never chooses between them or combines them.

Index keeps supplied description and tag bytes. A page with [tags of another
tool](../../technical-designs/forgiving-maintenance.md#tags-of-another-tool) is
listed without the tags that can't be written, and Index names them. Only absent
eligible fields are derived before projection. Excluded ordinary sources with missing metadata keep
the fallback to observed values and its warning. Native Skill, Loader and
overwrite forms use their own validation and never use this fallback.

### Generated lines

Every non-empty generated body uses this exact canonical line shape:

```md
- [Description](relative/path.md) - #Type #Scope
```

If the source declares `applyTo`, append its patterns after the tags using
the [route entry syntax](../../../framework/markdown/routes.md#route-entries).
A conditioned entry can look like this.

```md
- [C# rules](csharp/_csharp.md) - #Directive #KeepInMind - applies to `**/*.cs`, `tests/*.cs`
```

The suffix shows only the source's declarations. A source without `applyTo`
keeps the first line shape.

A destination resolves relative to the Loader or entrypoint containing the
generated region. It identifies a direct routed source, remains contained in the
selected workspace, omits query strings and fragments, and uses canonical
encoding.

An entrypoint with no direct routed children uses this exact canonical empty
body:

```md
- none - No entries - #Empty
```

This line doesn't link to an overwrite or support resource.

Exact Markdown parsing and compatible-input behavior, destination encoding,
line endings, and serialization are realized by the accepted [Technical
Design](technical-design.md#markdown-yaml-and-byte-boundaries). The accepted
observable shapes and stable-byte requirement remain in force.

## Generated regions

Index maintains one top-level `## Entries` section in each file. The Framework's
[generated region rules](../../../framework/markdown/routes.md#generated-regions)
define where the body ends, which headings count and how to read old guards.

Each generated-region effect replaces only that body, including retired guard
comments found there. Separate maintenance effects insert absent metadata,
create missing entrypoints or rename a proven old navigation file. Missing or stale route rows inside an established body
are replaced with the expected entries. Lines a person wrote stay after them.

These lines are a person's own:

- text without a link
- a link to a web page, a heading, a file that isn't Markdown, or a place outside the folder
- a link with a title or a heading, such as `[Steps](guide.md#steps)`
- a link with other words after it, such as `[Release](release.md) - ask Ann first`
- a second line for a page that already has a row

A row doesn't have to look exactly like a generated one. A missing dash, commas
between tags or a condition without backticks are read as they are meant. Only a
condition that nobody can read, such as `../secret`, makes the list unreadable.
Index keeps such a line, and Doctor names it.

### What a line already says

When Index completes a page without a description or tags, it takes them from the
line that already lists the page: its label, its tags and its `applyTo`. The line
then stays as it was, and what it loads still loads. When several lines with tags
or conditions lead to the page, they become one: the words of the first, with the
tags and conditions of all. Index never writes metadata into a README or through a
link, so there the line itself keeps saying it.

A page with its own metadata wins over its line. When that changes whether or for
which files the page loads, one line per page says so:

| Mode    | Text                                                                                         |
| ------- | -------------------------------------------------------------------------------------------- |
| Preview | `<path>  its line has <what>, but the page's own metadata wins. To keep that, <what to do>.` |
| Applied | `<path>  its line had <what>, but the page's own metadata wins. To keep that, <what to do>.` |

| The line had                            | `<what>`              | `<what to do>`                                                                   |
| --------------------------------------- | --------------------- | -------------------------------------------------------------------------------- |
| A required tag the page doesn't have    | `#LoadNow`            | `add LoadNow to its tags`                                                        |
| A pattern the page doesn't have         | `"applies to src/**"` | `add applyTo: ["src/**"]`, or `add "src/**" to its applyTo` when it has patterns |
| No condition, but the page has patterns | `no condition`        | `remove its applyTo`                                                             |

### Repositories inside a registered folder

A folder below a registered folder with its own `.git` folder or `.git` file
belongs to another repository. Index lists, completes and creates nothing in it,
and names it once: `<path>  a Git repository of its own, so its files stay as they are`.
A person's line to a page in it stays. A registered folder that is itself a
repository is maintained as usual, and the context folder is read as before.

If the whole section is missing, append a blank separator, `## Entries` and
the expected list at EOF. Report `Would add ## Entries` in preview and
`Added ## Entries` after the write. If the parser can't identify one section
after the append or finds two in the original, skip the whole file, including
metadata edits. Continue with the other files.

Every generated-region replacement preserves its heading and all bytes outside that region, except for separately planned absent-field insertion under Forgiving Maintenance. Canonical generated
output uses a blank line after the heading, one entry per line, a final newline,
and a blank separator before a following section. It retains the selected LF or
CRLF line ending. Prettier and repeated Index runs produce stable bytes for
canonical Markdown. Whole-file formatting remains outside Index authority.

### Recovery

A plan that replaces or deletes existing files needs one verified bundle before
the first effect. Unavailable storage gives `incomplete` before any writes.
Create-only and no-op plans need no bundle. See
[application and recovery](behavior.md#application-and-recovery) for target
drift, verification, cleanup and the exact paths reported on failure.

## Final-Leaf Safety Boundary

Index checks each generated target's last component without following it.
A link, reparse point or special file gives `blocked` with the affected
destination and no effect. This includes a relative file link that projects
a Workspace Library, even if its record is missing, malformed, stale or
unreadable. The [shared file checks](../../shared-operation-contract.md#typed-operation-flow)
cover directory ancestry and the timing of each check.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                                                                       | Headline                                                                                                 | Exit | Stream |
| ----------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | nothing stale                                                                                                                              | `Entries sections are current in all <M> files. Nothing to do.`                                          |    0 | stdout |
| completed               | rewritten                                                                                                                                  | `Updated the Entries section in <N> of <M> files.`                                                       |    0 | stdout |
| completed (dry run)     | changes planned                                                                                                                            | `Would update the Entries section in <N> of <M> files.`                                                  |    0 | stdout |
| completed-with-warnings | skipped `Entries` section, excluded optional metadata warning or recovery bundle retained                                                  | headline + visible finding rows                                                                          |    2 | stdout |
| incomplete              | independent safe regions applied while a readable malformed source was skipped, or a routed file, its metadata, or recovery was unreadable | `The Entries sections could not be rebuilt completely.` + verified update rows and exact limitation rows |    3 | stdout |
| invalid-input           | bad flag, folder operand, unknown source                                                                                                   | `Cannot index <operand>: <reason>.` / family                                                             |    4 | stderr |
| blocked                 | unsafe target, native metadata boundary, lock, changed                                                                                     | `Cannot rebuild the Entries section of <leaf's parent>.` + the leaf row                                  |    5 | stderr |
| blocked                 | the workspace has no loader                                                                                                                | `The workspace loader is missing. Install Open Forge first.`                                             |    5 | stderr |
| failed                  | after effects                                                                                                                              | `Index stopped after <n> of <m> files.`                                                                  |    1 | stderr |
| cancelled               | Ctrl+C                                                                                                                                     | `Index was cancelled. Nothing was changed.` or `... Stopped after <n> of <m> files.`                     |  130 | stderr |

### Text by level

`minimal`, rewritten:

```text
Updated the Entries section in 2 of 21 files.
  .agents/memory/emerging/ideas/_ideas.md   0 -> 1 entries
  .agents/skills/_skills.md                 3 -> 4 entries
```

`minimal`, dry run:

```text
Would update the Entries section in 1 of 20 files.
  .agents/loader.md   8 -> 7 entries
No files were changed.
```

For two sections in one file, show one warning line. E.g.

```text
  Warning  docs/_docs.md  Skipped this file because it has more than one ## Entries section.
```

An optional-metadata finding remains visible at `minimal` for apply, dry-run,
and verified no-op results. It names the source and missing optional metadata;
it never describes that source as unreadable or recommends cleanup. An
`incomplete` partial result names the skipped source, exact reason and cause,
and the verified updates that were applied.

`minimal`, blocked (stderr):

```text
Cannot rebuild the Entries section of .agents/skills/_skills.md.
  Error  .agents/skills/pdf/SKILL.md:1:1  Frontmatter is invalid
         The frontmatter block is not closed.
  Nothing was written. The other 19 sections are current.
Next: open-forge doctor
```

`minimal`, folder operand (stderr):

```text
Cannot index .agents/memory/emerging/ideas/pricing: it is a folder, not a source.
Next: open-forge index memory/emerging/ideas/pricing
```

`standard` adds `Workspace:`, the unchanged files as one count line, and for
a dry run the diff of each changed section:

```text
--- .agents/loader.md  (Entries section)
- - [Reusable default shapes for code, files, APIs, documents, and other work](patterns/_patterns.md) - #LoadNow #Core #Pattern
```

For each changed section, show the old lines with `- ` before the new lines
with `+ `. Keep the exact authored bytes, including LF or CRLF and any
unterminated final line. Omit blank and whitespace-only lines. An empty body
contributes no lines. Never truncate the diff, add context or include authored
bytes outside the section. Text ends an unterminated diff line with a newline.

`full` adds the selection (`loader roots` or the explicit sources), every
unchanged file as a row, and recovery facts in words.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-completed).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-incomplete).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-invalid-input).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-blocked).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#index-candidate-cancelled).

## Structured Output

### JSON data by level

Selection origin is `automatic-loader` or `explicit-sources`. Scope is
`not-established`, `rooted`, `detached` or `mixed`.

At every level, `metadata` and `entrypoints` follow the fields below in that
order. See [Forgiving Maintenance](#forgiving-maintenance) for their contents.
`leftOutTags: [ { path, tags } ]` comes after them when a written row leaves out
a tag, and `formerLists: [ { folder, listed } ]` when the loader names an earlier
entrypoint of a registered folder. `lostFromLines: [ { path, tags, applyTo } ]` names
what the page's own metadata takes from its line. `everyFile: true` is added when the
line had no condition and the page has one. `leftOutRepositories: [ path ]` names the
repositories inside registered folders. Each of them is absent when empty.

| Level    | `data`                                                                                                          |
| -------- | --------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, changes: [ { path, before, after } ] }`                                                                |
| standard | + `diff` per change (lines with `+`/`-` prefixes), `unchanged: [ { path } ]`                                    |
| full     | + `selection { origin, scope, sources: [ { id, path } ] }`, `regions: [ every region with action and outcome ]` |

## Semantic Results

With the `index.` prefix, `discovery-incomplete`, `metadata-incomplete`,
`metadata-skipped`, `projection-incomplete` and `recovery-unavailable` give
`incomplete`. `generated-region-unsafe` gives `completed-with-warnings`. Other
unsafe or ambiguous findings, changes before application and unavailable
workspace or lock findings give `blocked`.
Use the [finding definitions](../../../../../../../src/cli/operations/OpenForge.Cli.Operations/Commands/Index/IndexDefinitions.cs)
for the full mapping.

### Effects wording

`<path>  <before> -> <after> entries` for a rewritten section; `unknown ->
<after>` when the section was missing or unreadable before. Dry run: same
row. Partial: `<path>  not started` / `<path>  final state unknown`.

When the loader names an earlier entrypoint of a registered folder, the text says
`<folder>  the loader lists it through <path>, which isn't its list any more` and
Next is `open-forge route include <folder>`.

### Counts and limitations

`filesChecked`, `filesUpdated`, `filesCurrent`. They satisfy
`checked = updated + current` in every result; a file whose outcome is
unknown counts as neither and is listed.

### Next rules

For an invalid source, use the correction in the findings catalogue. For a
lock failure, retry Index. Without a loader, use `open-forge install --dry-run`. If a retained bundle gives `completed-with-warnings`, use `open-forge cleanup`.
If skipped ordinary metadata makes the result `incomplete`, fix the frontmatter first.
For other blocked or incomplete results, use `open-forge doctor` unless a more specific action applies. Forgiving Maintenance
gives the malformed-source action and the next step after application.

## Errors And Boundaries

### Findings catalogue

| Code                              | Severity                                                                                                                      | Family                      | Message                                                                                                                                                                                                                                                                                                                          | Next                                                                                                                 |
| --------------------------------- | ----------------------------------------------------------------------------------------------------------------------------- | --------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------- |
| index.invalid-input               | error                                                                                                                         | invalid-input               |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.invalid-source              | error                                                                                                                         | local                       | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Index/Shared/Wording/IndexWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`index.invalid-source`).       | `open-forge index <id>` when derivable, else `open-forge route list --depth=all`                                     |
| index.workspace-unavailable       | error                                                                                                                         | workspace-unavailable       |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.workspace-unsafe            | error                                                                                                                         | workspace-unsafe            |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.source-ambiguous            | error                                                                                                                         | source-ambiguous            |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.source-unsafe               | error                                                                                                                         | source-unsafe               |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.topology-ambiguous          | error                                                                                                                         | local                       | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Index/Shared/Wording/IndexWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`index.topology-ambiguous`).   | `open-forge doctor`                                                                                                  |
| index.target-unexposed            | error                                                                                                                         | local                       | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Index/Shared/Wording/IndexWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`index.target-unexposed`).     | `open-forge doctor`, or `open-forge install --dry-run` without a loader                                              |
| index.target-unsafe               | error                                                                                                                         | target-unsafe               |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.metadata-unsafe             | error                                                                                                                         | metadata-unsafe             | the leaf row under the blocked headline                                                                                                                                                                                                                                                                                          | edit the file                                                                                                        |
| index.metadata-optional           | warning                                                                                                                       | metadata-optional           |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.generated-region-unsafe     | warning                                                                                                                       | generated-region-unsafe     |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.workspace-lock-unavailable  | error                                                                                                                         | workspace-lock-unavailable  |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.target-changed              | error                                                                                                                         | target-changed              |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.recovery-conflict           | error                                                                                                                         | recovery-conflict           |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.discovery-incomplete        | warning                                                                                                                       | local                       | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Index/Shared/Wording/IndexWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`index.discovery-incomplete`). | `open-forge doctor`                                                                                                  |
| index.metadata-incomplete         | warning                                                                                                                       | metadata-incomplete         |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.metadata-skipped            | error for user-owned sources, including `SKILL.md`; warning for a `SKILL.md` that Index can't complete, such as a managed one | metadata-skipped            | the skipped source row with its exact reason and cause                                                                                                                                                                                                                                                                           | Fix the frontmatter as in Forgiving Maintenance. For a `SKILL.md` that Index can't complete, use `open-forge doctor` |
| index.projection-incomplete       | warning                                                                                                                       | projection-unavailable      |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.recovery-unavailable        | warning                                                                                                                       | recovery-unavailable        |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.recovery-artifact-retained  | warning                                                                                                                       | recovery-artifact-retained  |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.target-changed-during-apply | error                                                                                                                         | target-changed-during-apply |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.write-failed                | error                                                                                                                         | write-failed                |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.verification-failed         | error                                                                                                                         | verification-failed         |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.recovery-failed             | error                                                                                                                         | recovery-failed             |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.operation-failed            | error                                                                                                                         | operation-failed            |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |
| index.interrupted                 | error                                                                                                                         | cancelled                   |                                                                                                                                                                                                                                                                                                                                  |                                                                                                                      |

## Scenarios

### Catalogue situations

`all-current`, `one-stale`, `dry-run-one-stale`, `explicit-source`,
`optional-metadata`, `folder-operand` (invalid-input), `unknown-source`
(invalid-input), `blocked-malformed-only`, `incomplete-independent-malformed`,
`incomplete-unreadable-child`, `lock-held`, `write-failed-partial`, `cancelled`.

### Open maintainer questions

The native all-current minimal report includes a `Workspace: <workspace>` echo, although the catalogue's no-op acceptance says one line. This contract records the native two-line transcript and leaves the precedence question unresolved. **Maintainer decision remains open.**

## Non-Goals

`index` does not:

- Validate every Framework, route, link, overwrite, or lifecycle contract.
- Repair semantic headings, or create any except a missing `## Entries`.
- Replace supplied metadata, prose, links, headings or whitespace.
- Format complete files.
- Add, move, remove or rename routed sources outside the navigation changes in Forgiving Maintenance.
- Infer descriptions, tags, loading, scope or permissions beyond the defined metadata defaults.
- Escape the workspace or perform unrelated repairs.
- Filter the indexed inventory by a task working-file set or rewrite source
  frontmatter while projecting `applyTo`.
- Index overwrite companions or non-routed support resources.
- Build a search, vector, graph, or persistent retrieval index.
- Persist a route graph, saved plan, transaction journal, or historical baseline.
- Discover another workspace or Loader.
- Follow a final filesystem link or reparse point, write through a Workspace
  Library projection, or adopt or manage a Library record.
- Create a Git commit.

## Public Verification

The caller-visible and process-boundary concerns allocated to this contract are
mandatory evidence concerns. Eventual implementation evidence must cover:

- Exact CWD and `--workspace` selection without discovery.
- Operand-free Loader-rooted selection.
- Entrypoint subtree plus direct-parent selection.
- Routed-leaf parent selection.
- Detached entrypoint selection without invented roots or parents.
- Several operands, duplicates, overlaps, source-ID collisions, and exact-path
  disambiguation.
- Base and overwrite references, orphan overwrites, and proof that overwrite
  content never enters generated navigation.
- Compatible current-host physical aliases processed once, proven incompatible
  aliases blocked, and no unproved portable case/Unicode/device equivalence.
- Final filesystem link and reparse-point leaves, including exact Workspace
  Library projections with and without a valid Library record, are reported as
  unsafe and block before effects; `index` never writes through them.
- Human `up to date` and `completed-with-warnings` wording on the assigned result
  stream without default preflight jargon.
- Human and structured output from the same typed result, with primary human
  result and error streams, one JSON document on stdout, and bounded diagnostics
  on stderr.
- Completed, completed-with-warnings, incomplete, invalid-input, blocked,
  failed, and cancelled results, including proof that dry run never produces
  a retained recovery artifact while optional-metadata warnings remain visible.
- Exact human examples, structured bounded-change evidence, accepted idempotent
  Boolean repetition, no-op output, and the no-files-changed dry-run promise.

## Executable Wording References

The Forgiving Maintenance section defines current maintenance wording. The linked typed factories identify the implemented wording. For everything unchanged, the [wording ownership rule](../../command-contract-set.md#executable-wording-references) applies.

CLI help syntax: [`IndexText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexText.cs#HelpSyntax).

## Approved Journey Wording References

- [IndexPhrases.cs](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexPhrases.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexPhrases.cs#FormatUpdatedTheEntriesSectionInOfOtherSourcesWereSkipped -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexPhrases.cs#FormatWouldUpdateTheEntriesSectionInOfOtherSourcesWereSkipped -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexPhrases.cs#FormatOptionalMetadataIsMissingForObservedValuesWereUsed -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexPhrases.cs#FormatSkippedBecauseAuthoredMetadataIsMalformed -->
- [IndexText.cs](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexText.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexText.cs#TitleOptionalMetadataIsMissing -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Index/IndexText.cs#TitleMetadataWasSkipped -->
