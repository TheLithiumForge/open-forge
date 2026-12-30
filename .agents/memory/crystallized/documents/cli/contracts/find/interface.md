---
open-forge:
  description: Complete accepted current public surface and observable result for deterministic `find` discovery
  responsibility: Define what a caller may enter and observe from `find` without selecting implementation technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Find, Interface, Discovery, Tag, Heading, Filter, Projection, CurrentTruth]
---

# Find Interface Contract

`find` finds Markdown sources by tags, headings or file conditions.

See the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

The default universe includes eligible primary content, registered outside inventory and active included files. Unlisted registered files remain discoverable. Outside sources keep exact `./path` identities. Row metadata and inherited conditions retain their meaning when a source is both inventoried and included. Source-universe filters and working-path applicability remain independent.

## Status And Authority

This file is the current Crystallized authority for the caller-visible `find`
Interface Contract. This contract does not claim
executable behavior.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md)
defines only the shared JSON envelope, source-location primitive, and
status/process coordinates. This Interface owns the exact command-local
`find` command-data object, its findings and finite values, and every `find`-specific
`next` value. The [Technical Design](technical-design.md) records accepted
implementation choices without changing this contract.

The current [Markdown syntax](../../../framework/markdown/syntax.md) defines
authored tags and canonical headings. The [Markdown compatibility
boundary](../../../framework/markdown/compatibility.md) distinguishes canonical
authored syntax from structural heading input accepted by deterministic readers.
The shared [CLI Source References](../shared/source-references/interface.md)
contract defines automatic source IDs, canonical paths, overwrite identity, and
result display.

## Help

The purpose sentence is: Find Markdown sources by their tags, headings, or file conditions.

### Usage

```text
open-forge find [options]
```

## Purpose

- Bare `find` lists every eligible Open Forge Markdown source in the chosen workspace
  as a flat inventory. Tags and headings filter that inventory in the same
  operation.
- You can search for one or more authored tags, one or more structural
  headings, a required heading in a tagged source or any one of several
  alternatives.
- Given the same workspace bytes, include and exclude selector
  occurrences, predicates, locations, and projections, `find` resolves the same
  effective source universe and returns the same candidates, matches, order,
  evidence, findings, and semantic result.

## Syntax And Inputs

### Exact Command Form

- The complete public command form is:

  ```text
  open-forge find
    [--include=<source-reference>]...
    [--exclude=<source-reference>]...
    [--for=<workspace-relative-path>]...
    [--tag=<tag>]...
    [--heading=<heading>]...
    [--require=all|any]
    [--within=<part>[,<part>...]]
    [--content=<part>[,<part>...]]
    [global flags]
  ```

- `find` has no positional operands. Every query value names
  the field or source-universe dimension it constrains, so source references,
  tag values, and heading values use named flags.
- All [global flags](../shared/global-flags/interface.md) apply. See
  [Human Output](#human-output) for the detail levels.

### Operation-Specific Flags

| Flag                              | Role          | Accepted value                            | Omission                                                           | Repetition, ordering, and composition                                                                |
| --------------------------------- | ------------- | ----------------------------------------- | ------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------- |
| `--include=<source-reference>`    | Selection     | One shared source reference               | Start with the [default inventory](#workspace-and-source-universe) | Repeatable. Occurrences form a union of source selections.                                           |
| `--exclude=<source-reference>`    | Selection     | One shared source reference               | Subtract nothing                                                   | Repeatable. Occurrences form a union of exclusions, and exclusions win overlap.                      |
| `--for=<workspace-relative-path>` | Applicability | One workspace-relative file path          | Keep the existing candidate universe when omitted                  | Repeatable. Paths form one normalized working set; duplicates have no additional effect.             |
| `--tag=<tag>`                     | Selection     | One tag query value                       | No tag predicate is added                                          | Repeatable. Each occurrence adds one scalar predicate in command-line order.                         |
| `--heading=<heading>`             | Selection     | One complete heading query value          | No heading predicate is added                                      | Repeatable. Each occurrence adds one scalar predicate in command-line order.                         |
| `--require=all\|any`              | Selection     | `all` or `any`                            | `all`                                                              | Repeating is invalid. Its position among predicate flags has no effect.                              |
| `--within=<part>[,<part>...]`     | Selection     | One escaped comma-separated region union  | Each predicate uses its natural authored region                    | Repeating the flag is invalid. Parts compose inside one value; duplicate parts have no extra effect. |
| `--content=<part>[,<part>...]`    | Projection    | One escaped comma-separated content union | No content projection                                              | Repeating the flag is invalid. Parts compose inside one value in canonical result order.             |

### Bare Inventory

- The smallest valid invocation is:

  ```text
  open-forge find
  ```

  Without predicates, `find` returns every logical source in the effective
  source universe.

- `--require` and `--within` are invalid without at least one
  `--tag` or `--heading` predicate because neither would modify an active query.
  Supplying `--for` does not satisfy this predicate requirement. `--include` and
  `--exclude` remain valid in that bare-inventory form because
  they establish the source universe.
- Bare inventory remains flat. It does not display route
  hierarchy, inherited rules, loading relationships, or relevance. `context`
  owns selected content and route-aware context, and structural checking and
  recommendations belong to `doctor`.

### Tag Query Values

- `--tag` is repeatable and each occurrence consumes exactly one
  tag value:

  ```text
  --tag=<tag>
  ```

  ```text
  open-forge find --tag=Architecture
  open-forge find --tag=Architecture --tag=CurrentTruth
  open-forge find --tag="#architecture"
  ```

- A comma-separated tag list is not supported. Repeat
  `--tag` instead:

  ```text
  # Invalid
  open-forge find --tag=Architecture,CurrentTruth

  # Valid
  open-forge find --tag=Architecture --tag=CurrentTruth
  ```

- Tags cannot contain commas under the authored tag grammar.
  Repetition keeps each predicate explicit and gives tag and heading flags the
  same scalar-value shape.
- A tag query accepts either the stored value or one optional
  leading ASCII `#`:

  ```text
  Architecture
  #Architecture
  #architecture
  ```

- You can test tag validation independently. Before validation, remove
  exactly one optional leading ASCII `#`.
  The first character must be a letter. Later characters can be letters,
  numbers or internal hyphens. A hyphen can't start or end the value or
  follow another hyphen.
- PascalCase and singular names remain canonical authoring
  guidance, but query casing does not need to follow that guidance.
- These tag values are invalid:

  ```text
  #
  ##Architecture
  Architecture#
  -Architecture
  Architecture-
  Architecture--Current
  1Architecture
  Architecture_Name
  Architecture Current
  ```

- The CLI does not trim surrounding whitespace or accept another
  hash character. Shell quotes are removed before the CLI receives the value.

### Heading Query Values

- `--heading` is repeatable and each occurrence consumes one
  complete heading value:

  ```text
  --heading=<heading>
  ```

  ```text
  open-forge find --heading=Axioms
  open-forge find --heading=Axioms --heading=Instructions
  open-forge find --heading="Current State"
  open-forge find --heading="Release, Notes"
  ```

- A comma in a heading is literal, not a list delimiter. Repeat
  `--heading` for several heading predicates. An empty heading value is invalid.

### Predicate Requirement

- `--require` accepts exactly `all` or `any`, and its omission
  defaults to the flat `all` requirement. Source-universe filters do not require
  an explicit `--require` mode:

  ```text
  --require=all
  --require=any
  ```

- Every `--tag` and `--heading` occurrence is one predicate.
  `all` requires every predicate to match the same logical source. `any` requires
  at least one predicate to match.

  | A   | B   | `all`    | `any`    |
  | --- | --- | -------- | -------- |
  | no  | no  | no match | no match |
  | no  | yes | no match | match    |
  | yes | no  | no match | match    |
  | yes | yes | match    | match    |

- `all` is the default because adding a predicate should
  normally narrow a result. It prevents `--tag=Directive --heading=Instructions`
  from silently returning every Directive plus every source with an Instructions
  heading.
- Predicate logic is flat and order-independent. The interface
  does not support parentheses, grouping, negation, precedence, or an expression
  language. It cannot express `(Tag A OR Tag B) AND Heading H` in one invocation.
  `--require=any` is the explicit flat alternative, not an implicit group. Use
  separate invocations unless repeated evidence later justifies an explicit
  grouping contract.

### Search Regions

- `--within` selects the authored regions where predicates are
  evaluated. It does not select emitted content:

  ```text
  --within=<part>[,<part>...]
  ```

- The supported `--within` parts are:

  | Part             | Meaning                                                                                     |
  | ---------------- | ------------------------------------------------------------------------------------------- |
  | `document`       | Complete authored document: `frontmatter` plus `body`                                       |
  | `frontmatter`    | Parsed authored YAML frontmatter                                                            |
  | `body`           | Parsed Markdown after frontmatter                                                           |
  | `section:<name>` | Parsed body section under a structural heading whose complete visible text matches `<name>` |

- `document` does not include the generated source identity
  block, files outside the logical source, receipts, recovery data, or ignored
  parser content. A generated `Entries` region remains part of its containing
  body, but its derived lines are excluded from body-tag matching.
- `metadata` is not a complete-document `--within` value. In the
  shared `--content` vocabulary, `metadata` means CLI-generated source metadata.
  Authored YAML remains `frontmatter`.
- When `--within` is omitted, each predicate uses its natural
  authored region. `--tag` defaults to `frontmatter`, and `--heading` defaults to
  `body`. A mixed query uses both defaults, so
  `open-forge find --tag=Directive --heading=Instructions` tests the tag in
  frontmatter and the heading in the body.
- An explicit `--within` applies to every predicate:

  ```text
  # Bare body tags only
  open-forge find --tag=Architecture --within=body

  # Frontmatter or body tags
  open-forge find --tag=Architecture --within=document

  # Tag inside one exact section
  open-forge find \
    --tag=Architecture \
    --within="section:Current State"

  # Headings anywhere in the authored body
  open-forge find --heading=Axioms --within=document

  # Nested heading inside one exact section
  open-forge find \
    --heading=Decision \
    --within=section:History

  # Frontmatter tag or tag in one body section
  open-forge find \
    --tag=Architecture \
    --within="frontmatter,section:Current State"
  ```

- Several `--within` parts form one union. Duplicate parts have
  no additional effect. `document` subsumes `frontmatter`, `body`, and every
  section part, so combining them is accepted but redundant.
- Parts use the same comma and backslash escaping grammar as
  `--content`:

  ```text
  --within="section:Rules\, Limits,frontmatter"
  ```

  This selects the exact `Rules, Limits` section and frontmatter.

- Unknown parts, empty values, an empty section name, a trailing
  escape, or an unsupported escape are invalid. A predicate that cannot occur in
  any selected region is also invalid rather than a successful empty search:

  ```text
  # Invalid: structural headings do not occur in frontmatter
  open-forge find --heading=Axioms --within=frontmatter
  ```

- When at least one selected region supports a predicate,
  inapplicable members of the region union contribute no candidates and do not
  invalidate the query.

## Human Output

### Statuses and text

| Status                  | When                                   | Text                                                                                                                               | Exit | Stream |
| ----------------------- | -------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | matches                                | rows                                                                                                                               |    0 | stdout |
| completed               | no matches                             | `No sources match <query>.` (`No sources match --tag Zzz.`; bare inventory empty: `No Markdown sources were found under .agents.`) |    0 | stdout |
| completed-with-warnings | requested section absent, ID collision | warning rows, blank line, match rows                                                                                               |    2 | stdout |
| incomplete              | a source could not be inspected        | warning rows, blank line, the safe rows; `standard` headline says `The search is incomplete.`                                      |    3 | stdout |
| invalid-input           | bad selector, part, require value      | `Cannot search: <problem>.`                                                                                                        |    4 | stderr |
| blocked                 | ambiguous or unsafe selector           | `Cannot search: <reason>.`                                                                                                         |    5 | stderr |
| failed                  | unexpected error                       | `Find stopped because of an unexpected error: <reason>.`                                                                           |    1 | stderr |
| cancelled               | Ctrl+C                                 | `Find was cancelled.`                                                                                                              |  130 | stderr |

### Text by level

`minimal`:

```text
memory                          .agents/memory/_memory.md
memory/archived                 .agents/memory/archived/_archived.md
memory/crystallized             .agents/memory/crystallized/_crystallized.md
```

Two columns, aligned with spaces when they fit, id then path. At narrower
widths the complete ID stays on one line and its complete path appears on an
indented line below. Descriptions wrap at spaces. Match evidence stays beneath
its own logical row after wrapping. Rows, order and counts are unchanged.
IDs may contain spaces, so
nothing promises that whitespace splits the row; JSON is the machine form.

`standard`:

```text
12 sources match --tag Memory.
memory                          .agents/memory/_memory.md                        Self-growing Markdown memory for active work, coordination, accepted knowledge, candidates, and history
memory/archived                 .agents/memory/archived/_archived.md             Useful history that no longer controls current work
```

`full` adds match evidence under each row (`  matched tag Memory in
frontmatter`). When there are matches, search details follow the rows.
They show filters, the requirement, regions searched, working paths when
supplied, source set and inspection counts such as `21 of 21 sources inspected`.

`--content` parts print after the rows through the shared
`ContentPartsTextRenderer` from [17](../../../../../archived/cli-development/tasks/task30-g4/17-context.md), with the same delimiter
form, at every level.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-completed).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-completed-with-warnings).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-incomplete).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-invalid-input).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-blocked).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#find-cancelled).

### Content Projection

`--content=<part>[,<part>...]` requests exact per-source content after the match rows. Supported parts are `metadata`, `frontmatter`, `headings`, `body`, and `section:<name>`. The value is a singleton input; compose several parts in its comma-separated value. The context-specific `paths` part is invalid for `find`.

If complete inspection shows a requested section is absent, keep the source
and report `find.projection-missing` with `completed-with-warnings`.
If the requested content is ambiguous, unavailable or only partly inspected, keep safe
matches and report `incomplete`. See [filtered coverage](#filtered-coverage-results-and-ordering)
for the limits on metadata reads.

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                                                                                                                                                             |
| -------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ |
| minimal  | `{ matches: [ { id, path, description, parts: [ ... ] when requested } ] }`                                                                                                                                                                                        |
| standard | + per match `evidence: [ { kind: "tag" \| "heading", value, region, layer } ]`, `query { tags, headings, require, within, workingPaths? }` and, when applicable, `applicability: { state, conditions: [ { source, patterns: [ ... ] } ], matchingPaths: [ ... ] }` |
| full     | + `sourceSet { mode, include: [...], exclude: [...], inspected, candidates }`                                                                                                                                                                                      |

## Semantic Results

A
completed search with zero matches is successful. Safe matches remain visible
for incomplete results, but the non-success status prevents automation from
treating them as a complete set.

### Counts and limitations

Find reports `matches`, `sourcesInspected` and `sourcesCandidates`.

With `--for`, the typed result keeps the complete set of normalized working
paths. From `standard` detail up, JSON includes `query.workingPaths`.
Each returned match at these levels gives its applicability state, the source
and patterns of each condition and the paths that satisfy the whole chain,
spelled as you gave them. A source with no conditions has state `unconditioned`
and `matchingPaths: []`. A compatible conditioned source has state `matched`.
If invalid condition metadata prevents evaluation, Find reports incomplete
coverage and doesn't count the source as a match.

Without `--for`, Find filters nothing by path. From `standard` detail up, each
conditioned match still has state `pending`, or `invalid` when its condition is
malformed, with its condition chain and an empty `matchingPaths`, so a caller can
read every `applyTo` condition in one run. Unconditioned matches then carry no
applicability.

### Next rules

Invalid selector -> `open-forge route list --depth=all`; incomplete ->
`open-forge doctor`; otherwise none.

## Errors And Boundaries

A missing, unavailable or unsafe workspace or source boundary remains invalid-input, incomplete or blocked according to the catalogue.

### Findings catalogue

| Code                         | Severity | Family                | Message                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          | Next                                |
| ---------------------------- | -------- | --------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------- |
| find.invalid-input           | error    | invalid-input         | examples: `Invalid --require value: <value>. Use all or any.`, `--within <value> is not a known region.`                                                                                                                                                                                                                                                                                                                                                                                                                                                         |                                     |
| find.invalid-selector        | error    | local                 | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.invalid-selector`).                                                                                                                                                                                                                                        | `open-forge route list --depth=all` |
| find.workspace-unavailable   | error    | workspace-unavailable |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.workspace-unsafe        | error    | workspace-unsafe      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.selector-ambiguous      | error    | selector-ambiguous    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.selector-unsafe         | error    | selector-unsafe       |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.identity-collision      | warning  | identity-collision    |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.candidate-unsafe        | warning  | local                 | [`FindPhrases.FormatCouldNotBeCheckedSafelyAndWasSkipped`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatCouldNotBeCheckedSafelyAndWasSkipped); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.candidate-unsafe`).                                          | `open-forge doctor`                 |
| find.layer-unresolved        | warning  | local                 | [`FindPhrases.FormatHasNoBaseFileAndWasSkipped`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatHasNoBaseFileAndWasSkipped); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.layer-unresolved`).                                                              | `open-forge doctor`                 |
| find.inspection-unavailable  | warning  | local                 | [`FindPhrases.FormatCouldNotBeReadAndWasSkipped`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatCouldNotBeReadAndWasSkipped); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.inspection-unavailable`).                                                      | `open-forge doctor`                 |
| find.invalid-encoding        | warning  | local                 | [`FindPhrases.FormatIsNotValidUtf8AndWasSkipped`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatIsNotValidUtf8AndWasSkipped); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.invalid-encoding`).                                                            | fix the file                        |
| find.frontmatter-unavailable | warning  | local                 | [`FindPhrases.FormatTheFrontmatterOfCouldNotBeReadSoItsTagsWereNotMatched`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatTheFrontmatterOfCouldNotBeReadSoItsTagsWereNotMatched); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.frontmatter-unavailable`). | `open-forge doctor`                 |
| find.section-ambiguous       | warning  | local                 | [`FindPhrases.FormatHasMoreThanOneSectionNamedNoneWasReturned`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindPhrases.cs#FormatHasMoreThanOneSectionNamedNoneWasReturned); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.section-ambiguous`).                               | fix by hand                         |
| find.projection-missing      | warning  | local                 | [`SharedPhrases.FormatHasNoSectionNamed`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatHasNoSectionNamed); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.projection-missing`).                                                                        | none                                |
| find.projection-unavailable  | warning  | local                 | [`SharedPhrases.FormatTheOfCouldNotBeProduced`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Shared/SharedPhrases.cs#FormatTheOfCouldNotBeProduced); [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Find/Shared/Wording/FindWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`find.projection-unavailable`).                                                        | `open-forge doctor`                 |
| find.operation-failed        | error    | operation-failed      |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |
| find.interrupted             | error    | cancelled             |                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                  |                                     |

## Scenarios

### Catalogue situations

`bare-inventory`, `one-tag`, `two-tags-all`, `heading`, `no-matches`,
`with-content-headings`, `include-selector`, `ambiguous-selector` (blocked),
`unreadable-source` (incomplete), `section-missing` (warnings), `invalid-selector`,
`invalid-require`.

## Non-Goals

- `find` does not search arbitrary words or phrases in
  frontmatter or bodies.
- `find` does not match partial tokens, prefixes, regular
  expressions, fuzzy terms, synonyms, semantic meaning, vectors, or relevance.
- `find` does not correct spelling, remove accents, or normalize
  Unicode representations.
- `find` does not infer inherited, effective, or authoritative
  tags.
- `find` does not infer applicability, scope, authority,
  loading, or current truth from a match.
- `find` does not follow ordinary outgoing links. Outside the primary content locations, it searches
  registered outside inventory, active included files and listed catalogue descendants.
- `find` does not build the complete context graph.
- `find` does not support grouped Boolean expressions,
  precedence, or negation.
- `find` does not use comma-separated predicate values.
- `find` does not diagnose, repair, mutate, install, or clean
  anything.
- A match proves only that one accepted predicate occurred in
  one declared source region. It does not prove that the source is relevant,
  active, authoritative, or healthy.

## Public Verification

The implementation must show these results through the public interface.
See the [Behavior Contract](behavior.md#implementation-checks)
for implementation checks and the [Technical Design](technical-design.md#evidence-design)
for tests of the built process.

### Public checks

- Verify exact current-directory and `--workspace` selection
  without workspace discovery.
- Verify the default minimal ID-and-path inventory and the standard view.
- Verify tag and heading flag parsing, no operands, omission
  defaults, repeatability, ordering, conflicts, and dependencies.
- Verify optional leading `#`, tag grammar, case variants,
  duplicate predicates, Unicode variants, whole-token boundaries, and invalid
  comma lists.
- Verify frontmatter tag values and body tag tokens in every
  included and excluded Markdown region.
- Verify parser-recognized headings, all levels, formatted and
  linked visible text, code-containing headings, duplicate headings, malformed
  headings, and heading query values.
- Verify shared heading and section boundaries between find
  evidence and `context` projection.
- Verify repeated tags, repeated headings, mixed predicates,
  `all`, `any`, duplicate inputs, and flat-logic limitations.
- Verify default regions, `document`, `frontmatter`, `body`,
  exact sections, unions, redundancy, escaping, and incompatible selections.
- Verify minimal, standard, full, content-projected, debug, and
  structured output from one typed result.
- Verify source ID collisions, canonical result ordering, layer
  ordering, evidence ordering, and stable repeat invocation.
- Verify completed matches, completed zero matches, completed-with-warnings,
  incomplete safe matches, invalid-input, blocked boundaries, failed execution,
  and cancellation.
- Verify that `find` does not use a persistent index, follow
  links, search arbitrary text, rank results, build the complete graph, or mutate
  anything.
- Direct public-facing tests should prove predicate parsing,
  region selection, projection, rendering, and semantic-result presentation.
- Focused integration tests should use real temporary workspaces
  and filesystem state to prove the public command boundary.

## Complete Public Selection And Result Details

### Structured Result Fields

JSON reports the workspace and how it was chosen in `workspace`.
The shared envelope reports the status. See [JSON data by level](#json-data-by-level)
for the fields shown at each detail level.

#### Typed result

- The default or filtered source universe, coverage and effective counts
- Predicate occurrences and authored query values in command-line order,
  plus the effective predicates after removing equivalent duplicates
- The requirement, default or chosen search regions, requested content projection and detail level
- Each source's automatic ID, canonical base path and description when available,
  in result order
- Evidence by predicate, region, physical layer and source location
- Requested content for each source and command findings

### Workspace And Source Universe

- Use the [workspace chosen by the CLI](../shared/global-flags/interface.md#--workspace-path).
- The candidate universe covers every ordinary file with a
  `.md` suffix physically contained below the selected workspace’s primary content locations
  directory. A candidate must contain valid UTF-8 before it can become an
  inspectable Markdown layer.
- Registered outside directories also contribute eligible routed and unrouted
  Markdown, including files absent from Entries. Their IDs retain exact `./path`
  identities. Registration creates no loading membership.
- The universe includes routed and unrouted Markdown files.
- The universe includes the Loader and `entrypoints`.
- The universe includes `SKILL.md` and Markdown Skill resources.
- The universe includes Templates and other Markdown sources.
- Valid overwrite companions are included as ordered layers of
  their base source.
- The root `AGENTS.md` entry and provider bridge files are
  excluded.
- Non-Markdown Skill resources and other non-Markdown support
  files are excluded.
- Extension receipts, recovery files, and operational metadata
  are excluded.
- Active included leaves and descendants reached through included Markdown
  catalogues are also candidates. Their row metadata supplies descriptions, tags
  and conditions even when those sources are also inventoried. Markdown headings
  and tags remain searchable. A file include does not discover unlisted siblings
  or ordinary outgoing link targets.
- Symlinks, junctions, aliases, and other identities that escape
  the selected workspace are not valid sources. An encountered unsafe candidate
  affects coverage.
- Generated `Entries` remain part of the bytes of their
  containing entrypoint, but their derived lines are excluded from body-tag
  matching. They do not define the candidate universe, add source identities, or
  establish search completeness.
- The CLI enumerates the source universe for every invocation. It
  does not require a persistent search index or the complete context graph.
- Routed navigation may accelerate or cross-check enumeration,
  but it cannot hide an eligible Markdown source.

### Logical Sources And Overwrite Framing

- A base file and a valid adjacent overwrite companion form one
  logical result. Both physical layers remain independently inspectable match
  locations in this order: base, then overwrite.
- The logical source uses the automatic ID and canonical
  workspace-relative path of its base file. Minimal output emits that base ID and
  path, and the logical source is emitted only once.
- This is authored-occurrence discovery. It does not calculate
  merged effective metadata or erase a base occurrence because the overwrite
  answers the same question differently.
- An `all` query may be satisfied by occurrences across the two
  ordered layers. Evidence keeps that composition visible. `context` remains
  responsible for presenting the ordered layers and their scoped precedence when
  a caller reads the source.
- Each typed occurrence records its layer role (`base` or
  `overwrite`), canonical physical path relative to the workspace, match region
  and source location. Each tag or heading keeps its authored spelling.
- Content projection preserves the `context` framing: the base
  layer is emitted first, followed by the overwrite layer and its own physical
  path. Content from the two layers is never presented as one unlabeled Markdown
  document.
- An orphan or ambiguous overwrite cannot form a complete logical
  source. Safe matches from unrelated sources remain available, but coverage is
  `incomplete`.

### Public Tag Matching

- A tag query matches a complete authored frontmatter tag value
  or complete visible body-tag token. Tag equality ignores case:

  ```text
  Architecture = architecture = ARCHITECTURE
  Architecture != ArchitectureNotes
  ```

- Tag matching performs no Unicode normalization, accent folding,
  whitespace folding, substring matching, prefix matching, spelling correction,
  synonym matching, fuzzy matching, semantic matching, or relevance ranking.
  Canonically equivalent Unicode sequences with different scalar
  representations may therefore remain different.
- Results preserve authored spelling. When one query matches
  several authored case variants, each occurrence retains its exact source
  spelling and location.
- The command does not create a global tag registry or choose
  one workspace-wide canonical spelling. `doctor` may report noncanonical or
  confusing authored variants under its own validation contract.
- In `frontmatter`, `--tag` tests complete values in the selected Open Forge tag
  list under the [shared metadata precedence rule](../../shared-operation-contract.md#frontmatter-form).
  It does not search serialized YAML text, descriptions, responsibilities,
  unknown fields, or generated `Entries` copies.
- In `body` or a chosen section, `--tag` matches complete bare-tag tokens
  in parsed paragraphs, lists, blockquotes, headings, link labels, emphasis
  and other visible inline text.
- Ignore frontmatter, generated `Entries` and their derived lines, inline
  code, fenced or indented code blocks, link and image destinations, titles
  and URL fragments. Also ignore raw HTML markup, attributes, comments,
  declarations, raw blocks and escaped forms such as `\#Architecture`.
- Body-tag matching excludes the structural marker characters
  that introduce a heading. Thus `#Architecture` is a visible tag token, while
  `# Architecture` contains a heading marker and no tag token.

  ```md
  #Architecture <!-- match -->
  Review #architecture. <!-- match -->

  ## Review #ARCHITECTURE <!-- match -->

  # Architecture <!-- no tag: heading marker -->

  `#Architecture` <!-- no match: code -->
  [link](page.md#Architecture) <!-- no match: destination -->
  \#Architecture <!-- no match: escaped -->
  #ArchitectureNotes <!-- no match: larger token -->
  ```

- Each body occurrence records authored spelling, source layer, 1-based
  line and occurrence count. Shared Result Coordinates defines columns
  and source spans.

### Public Heading Matching

- `--heading` matches the complete visible text of a parsed CommonMark ATX or
  Setext heading, ignoring case. Find uses the same [heading text and section
  boundaries](../context/interface.md#exact-sections) as `context`.
  Parser extensions can't add a heading form without a compatibility
  decision. Prefixes and alternate names don't match.

  For example:

  ```md
  ## **Current State**
  ```

  matches:

  ```text
  --heading="current state"
  ```

- All heading levels are eligible. A separate `--title`
  predicate is unnecessary because an H1 title is already a structural heading.
- Each heading occurrence records its level, ATX or Setext
  source form, physical layer, physical path, source location, and whether it is
  eligible for the canonical Framework semantic-section contracts.
- Duplicate headings produce several evidence occurrences under
  one logical source result. They do not duplicate the source.
- Open Forge authors canonical semantic sections with ATX
  headings. Broader structural discovery does not make Setext headings
  canonical, and it does not make a heading semantically active.
- Only the component contract can make `Axioms`, `Instructions`,
  or another named section carry Framework behavior.

### Section Findings And Public Ordering

- A missing named section contributes no candidates for that
  physical layer.
- A matching section in the base and a matching section in the
  overwrite are both valid, separately framed search regions. They do not make
  the logical source ambiguous.
- When several headings within the same physical layer match the
  same requested section name, that layer's region is ambiguous. Safe matches
  from unambiguous layers and unrelated sources remain available, but coverage
  is `incomplete` rather than choosing one section.
- Logical source results sort by automatic source ID using
  ordinal comparison.
- Canonical base workspace-relative path uses ordinal comparison
  as the tie-breaker for equal source IDs.
- ID collisions retain every distinct logical source. Result
  display shows each exact base path. Typed evidence and projected content layers
  keep their physical paths. JSON evidence gives the kind, value, region and layer.
- Predicate evidence follows command-line predicate order after
  deduplication.
- Regions use `frontmatter`, then `body` document order.
- Layers use base, then overwrite order.
- Heading and body occurrences use source order.
- Authored content follows the accepted `context` projection
  order.
- Filesystem enumeration order, generated `Entries`, route order,
  and discovery timing do not change output order.
- Repeating an equivalent predicate or region does not duplicate
  results or evidence.
- Query predicates that differ only by case or one optional
  leading `#` are duplicates. The command keeps the first occurrence and
  discards later duplicates without changing the result.

## Source-Universe Filters

Find uses `--include` and `--exclude` to narrow the inventory before
matching. The [shared filter rules](../shared/source-universe-filters/interface.md)
define selector syntax, expansion, set operations, identity, disambiguation,
safety, errors and the difference between supplied and resolved selectors.

### Working-Path Applicability

`--for` supplies the complete, repeatable, stateless set of files involved in
the task. Values are workspace-relative paths normalized lexically against the
selected workspace. Planned nonexistent paths are valid, while paths that
escape the selected workspace are rejected. Find doesn't infer paths from Git,
earlier calls or dependency graphs.

Combine `--for` with source filters and predicates using AND. Before testing
tags or headings, drop incompatible sources without changing the order.
Sources without conditions are compatible. For a conditioned source, at least
one path must match the entire chain. Patterns within one condition are
alternatives. The same path must satisfy every conditioned ancestor. Patterns
match paths regardless of case, but paths that differ only in case stay separate.

With `--for`, Find is broad discovery and Context is the filtered context pack.
Find returns every compatible candidate, including a matching source below an
unselected scope, because routed navigation never hides a source from Find.
Returning a source neither loads it nor activates its ancestors. An agent that
decides a discovered source is relevant selects it with
`context <source> --for <path>`, which loads it with its route context.
Without `--for`, Find skips this filter and leaves the inventory and coverage
unchanged.

If a parent condition is `src/**` and a child condition is `**/*.cs`,
`--for=src/Order.cs` satisfies both. `--for=src/readme.md` doesn't.

### Filter Composition And Expansion

Start with the default inventory when no `--include` occurs. Apply the
[shared set rules](../shared/source-universe-filters/interface.md#omission-and-set-composition)
and any working-path filter before inspecting candidates. Excluding the Loader
can leave a valid empty inventory.

A registered outside catalogue selects its bounded inventory. An ordinary
included catalogue expands only its listed parent-child tree. A leaf selects only itself.
A file include never scans a folder.

Source filters work for [bare inventory](#bare-inventory). They neither count
as predicates nor change [predicate logic](#predicate-requirement) or
[search regions](#search-regions).

### Filtered Coverage, Results, And Ordering

Match predicates, return content and count candidates, inspected sources and
matches only within the effective inventory. Excluded areas need no parsing
for predicates. Coverage is complete when every effective candidate is
accounted for, even with zero candidates or zero matches.

For metadata or inherited conditions, Find can read required ancestor or
Loader facts from the complete catalogue outside that inventory. Report any
unavailable facts. These reads never add candidates or matches.

Minimal results still carry the result, coverage, source identity and
required next action without full selector details.

Keep supplied selectors in command-line order, including duplicates.
The typed result keeps their resolved identities separate from predicate
evidence. In JSON, `sourceSet` gives the mode (`default` or `filtered`),
supplied values and counts at `full` and `debug` detail. The selector order
doesn't change [result order](#section-findings-and-public-ordering).

Find has no `--limit`, `--max-results`, truncation, pagination or other
result cap. Filters change which sources are eligible.

### Filter Scenarios

- The existing bare invocation remains unchanged:

  ```text
  open-forge find
  ```

  It uses the default complete eligible universe. A predicate-free filtered
  inventory is also valid:

  ```text
  open-forge find --include=memory/crystallized/documents
  ```

- An ordinary source selector narrows the universe to one
  logical source:

  ```text
  open-forge find \
    --include=memory/crystallized/documents/architecture
  ```

  If that source has a valid overwrite companion, both layers remain part of
  the one selected logical source.

- An entrypoint selector expands by physical folder rather than
  route traversal:

  ```text
  open-forge find --include=memory/crystallized/documents
  ```

  The same expansion rule applies to `loader` and a Skill source such as
  `skills/experience-design`. Each includes eligible Markdown below its folder,
  including sources with no generated route entry.

- Include and exclude unions compose independently, and the
  exclude union wins their overlap:

  ```text
  open-forge find \
    --include=memory/crystallized/documents \
    --include=memory/crystallized/documents/cli/contracts/find \
    --exclude=memory/crystallized/documents/architecture \
    --exclude=memory/crystallized/documents/architecture
  ```

  Repeating the same exclusion and moving it before the includes produces the
  same effective universe.

- A source filter composes with predicates without changing
  their roles:

  ```text
  open-forge find \
    --include=memory/crystallized/documents \
    --tag=CurrentTruth \
    --require=any \
    --within=frontmatter
  ```

  The filter establishes candidates first. `any` remains a flat predicate
  requirement, and `frontmatter` controls matching rather than source selection.

- Valid filters can produce no candidates or no matches without
  becoming incomplete:

  ```text
  open-forge find \
    --include=memory/crystallized/documents/architecture \
    --exclude=memory/crystallized/documents/architecture
  ```

  The effective universe is empty, so the completed result reports zero
  candidates and zero matches.

- Presentation exposes the filter state at the appropriate
  density:

  ```text
  open-forge find \
    --include=memory/crystallized/documents \
    --detail minimal

  open-forge find \
    --include=memory/crystallized/documents \
    --format json \
    --detail minimal
  ```

  Both commands use the filtered inventory. To see the supplied selectors
  in JSON, use `--detail full`.

### Filter-Specific Errors And Non-Goals

- These are invalid rather than alternate selector forms:

  ```text
  open-forge find --include=memory/crystallized/documents,skills/experience-design
  open-forge find --include=memory/**/architecture
  open-forge find .agents/memory/crystallized/documents/
  ```

  The first attempts a comma list, the second a glob, and the third an
  arbitrary directory operand. Use one shared source reference per occurrence;
  use an entrypoint source reference when folder-root expansion is intended.

- Filters don't infer tags or turn a folder into a Framework route.
  The [limits on discovery](#non-goals) apply to filtered searches.

### Filter-Specific Public Verification

- Verify the full default inventory when filters are omitted and a filtered
  inventory with no predicates.
- Verify all [shared selector checks](../shared/source-universe-filters/behavior.md#conformance-responsibilities),
  including expansion and exclusion for each source kind. Check that selectors
  can't infer tags or introduce qualifiers.
- Verify that effective-universe formation precedes inspection
  and matching, excluded areas need not be parsed, and effective zero-candidate
  and zero-match results are complete.
- Verify that `--for` normalizes the complete repeated working-path set,
  accepts planned nonexistent paths, rejects paths outside the workspace, and
  evaluates every ancestor condition against the same path. Confirm that it
  composes with source filters and predicates without widening the candidate
  universe during ancestor inspection.
- Verify supplied and resolved selectors in the typed result, output at
  every text and JSON detail level, default or filtered mode and effective
  candidate, inspected and matched counts. Check stable source order,
  the flat `all` default and explicit flat `any` alternative and the absence of result caps.

## Related Current Sources

- [CLI Command Contract Set — Interface Contract](../../command-contract-set.md#interface-contract)
- [Context Interface Contract](../context/interface.md)
- [Status Interface Contract](../status/interface.md)
- [CLI Source Reference Forms](../shared/source-references/interface.md#accepted-forms)
- [CLI Source Reference Collisions](../shared/source-references/interface.md#collisions-and-disambiguation)
- [Framework Path Identity And Containment](../../../framework/routing/paths.md)
- [Framework Overwrite Customization](../../../framework/routing/overwrites.md)
- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [CLI Implementation Reset](../../../../../archived/cli-release/implementation-reset-2026-08-21.md)
- [CLI Architecture](../../architecture.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Executable Wording References

Invalid requirement values say `Invalid --require value: other. Use all or any.` Substitute the escaped supplied value and retain `Next: open-forge find --help`. Validation, JSON shape, streams and exits stay unchanged.

CLI help syntax: [`FindText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Find/FindText.cs#HelpSyntax).
