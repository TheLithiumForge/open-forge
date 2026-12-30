---
open-forge:
  description: Current accepted interface for automatic, guided, explicit-relink, and dry-run Repair
  responsibility: Define the Repair public grammar, selection authority, finite catalogue, results, errors, and examples
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Repair, Interface, Mutation, Relink, Safety, CurrentTruth]
---

# Repair Interface Contract

Repair is a command that corrects local links and can restore one exact Workspace Library entry from recovery.

See the [shared rules](../_contracts.md#shared-rules).

For example, after you move a file, Repair can update links to its new path
and refresh navigation in the affected routes. If the evidence leaves a choice,
you can pick a target.

## Workspace Layout

Repair uses the selected layout for diagnosis and repairs. A missing loader can be restored when ordinary repair rules allow it. An intentional removal is respected, and a layout mismatch is not an instruction to relocate files.

Selected relinks can maintain their affected registered outside closure under the existing diagnosis and protection gates. The registration must be available and each outside effect must remain physically inside its boundary. Unlisted registration does not prevent explicit affected maintenance and never causes relisting. File inclusion alone grants no maintenance authority. Registration adds no bypass for a blocked required diagnosis domain.

## Contract scope

This is the current Crystallized Interface Contract for `open-forge repair`.
The [Behavior Contract](behavior.md) defines how Repair runs and checks one plan.
The [Doctor Interface](../doctor/interface.md) defines the six diagnosis domains,
findings, coverage and candidate evidence. Diagnostic source identities follow
[Source References](../shared/source-references/interface.md).
Repair has its own occurrence syntax for `--relink`.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md)
define the structured schema and process status. Repair uses the shared [CLI
Architecture](../../architecture.md) and has no command-local Technical Design.

## Help

The purpose sentence is: Apply verified corrections or explicitly chosen repairs to local links and Library state.

### Usage

```text
open-forge repair [options]
```

Details explains that a location can be copied from Doctor, References or Repair. For `[Rule](../working/order-rule.md)` at the start of line 7, columns 1 and 8 name the same link. The expected value must match the current authored destination, and the target must be an admitted reported candidate. The worked example remains one logical command line:

```text
open-forge repair --relink ".agents/memory/crystallized/repair-note.md@7:8" "../working/order-rule.md" ".agents/memory/crystallized/order-rule.md" --dry-run
```

## Forgiving Maintenance

Same-target path, case, encoding and heading corrections use Index form from the
[Source References contract](../shared/source-references/interface.md#authored-local-destination-spellings).
Both accepted forms need no encoding repair. A corrected heading keeps required path encoding.
Repair applies every admitted automatic correction Doctor offers. A path-only
correction with an unresolved heading is not admitted. Canonical Index-generated
destinations need no repair.
Angle-enclosed destinations retain their delimiters while Repair changes only
the URL inside them. Decoded Markdown entities or escapes do not admit an
automatic spelling edit without an exact literal destination span.

Existing contained folder links require no repair. A missing folder explicitly
named with a trailing slash has no replacement proposal or file candidate, even
when a file's title or name matches. Folder fragments also require a manual edit.
These manual findings use the exact messages:

- `The linked folder was not found: <destination>.`
- `The linked folder has no headings: <destination>.`

Each finding has exactly one instruction in its action line. A missing folder uses
`Update or remove this link in <source-path> at line <line>, column <column>.`
A folder fragment uses
`Remove the heading fragment from this link in <source-path> at line <line>, column <column>.`
When only these manual folder findings remain, Next names that same edit instead
of suggesting target selection or another Repair invocation. Protected containing
sources retain their managing Update or protected-content advice. A link to a file
that the settings record as removed is an ordinary broken link.

Task 79 adds uniquely identified manual renames and moves to the automatic catalogue.
The same flags and confirmation modes apply.
The [identity evidence model](../../technical-designs/forgiving-maintenance.md#rename-and-move-evidence)
defines strong evidence. Filename, title or independent literal-content guesses
still require a choice, even with one candidate. Nearby routes alone and the
broken occurrence itself can't nominate a successor. If Index already ran and
Git can't recover the old identity, the link still needs a choice or manual edit.
Repair never recreates a deleted note or substitutes a nearby guess.

For both automatic repairs and chosen relinks, the same plan completes eligible
metadata, missing chains and generated `Entries` in the affected old and new
routes. Unrelated maintenance stays with Index. If another broken authored link
still points to the old destination, Repair defers that destination's navigation
until the last link is resolved. The stale row can identify the remaining
choices. See [maintenance checks](behavior.md#forgiving-maintenance).

A missing `## Entries` section alone does not block diagnosis. Repair can add it
in an affected route. Run `open-forge index` to rebuild other missing sections.

Each listed candidate's complete relink command also appears at every detail in its structured finding's existing `actions` array, including the explicit workspace. JSON agents can execute these actions when Next says to choose a target. Human output keeps one command beneath each candidate label.

| Result                          | Exact human text                                                                                                                                                                                                                                         |
| ------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Unchanged rename proof          | `<old-path> was renamed to <new-path>, same content`                                                                                                                                                                                                     |
| Across-folder proof             | `<old-path> was moved to <new-path>, same content`                                                                                                                                                                                                       |
| Edited content proof            | `<old-path> was renamed to <new-path>, content is <S>% unchanged`                                                                                                                                                                                        |
| Metadata proof                  | `<old-path> was renamed to <new-path>, recorded description and tags match`                                                                                                                                                                              |
| Navigation applied              | `<path>  Entries updated`                                                                                                                                                                                                                                |
| Navigation preview              | `<path>  Entries would be updated`                                                                                                                                                                                                                       |
| Several strong candidates       | `<old-path> is missing. More than one file looks like its new location.`                                                                                                                                                                                 |
| Only weak candidates            | `<old-path> is missing. Its new location could not be proven.`                                                                                                                                                                                           |
| One candidate command           | `To use <link-relative-path> (<strongest-reason>):`, then an indented, unwrapped `open-forge repair --relink <source-path>@<line>:<column> <expected-destination> <target-path>` with the request's workspace. It repairs this one link and nothing else |
| Candidate reason                | `same content`, `content is <S>% unchanged` or `recorded description and tags match` when strong evidence exists, otherwise `same file name`, `same title` or the readable weak reason                                                                   |
| Non-interactive choice headline | `Repair cannot ask for a choice in this session. Nothing was changed.` The human report omits the duplicate selection-required row and trailing count and advice lines. JSON keeps `repair.selection-required`, and exit 5 is unchanged.                 |
| Other guided link               | `1 possible target.` or `<N> possible targets.`, beneath its `Broken link` finding at `<path>:<line>:<column>`                                                                                                                                           |
| Other remaining link            | `This link still needs repair.` A manual authored-link case has action `Update or remove this link in <source-path> at line <line>, column <column>.` A pending safe-exact repair keeps its retry advice.                                                |
| No successor                    | `<old-path> is missing and no replacement was found.`, action `Update or remove this link in <source-path> at line <line>, column <column>.`                                                                                                             |
| Headline remainder              | `<N> needs a choice`, `<M> needs an edit` and `<K> can be repaired with --automatic`, joined with `and`, naming only non-zero parts, for example `Repaired 1 link. 1 link can be repaired with --automatic.`                                             |
| Malformed affected source       | `<path> has invalid frontmatter. Fix its frontmatter, then run open-forge index --workspace <workspace>.` An incomplete preview with independent safe effects points to applying that safe plan first.                                                   |
| Git evidence timeout            | `Rename evidence did not finish in time, so renamed files could not be proven. Run the command again.` Next repeats the complete request, including the workspace. It does not advise removing a link.                                                   |
| Managed source                  | `<path> is managed. Its managing Update owns this file.` The action uses the managing Framework or Extension Update. Repair preserves the source.                                                                                                        |
| Excluded or private source      | `<path> is excluded or private. Restore its route or sharing intent before repairing this link.`                                                                                                                                                         |

An applied incomplete result names the verified link effects and remaining
choices or edits. It never reports that nothing changed after applying effects.
All continuation commands include the explicit workspace, even in prose.

The informational `repair.rename-proven` row gives the evidence under its link
in preview and after verified application. A preview reports the observed
rename without claiming the relink was applied. Keep the old and new destination
row for each occurrence. Use [Index wording](../index-candidate/interface.md#forgiving-maintenance)
for metadata, entrypoint creation and navigation renames. A created entrypoint
has only its creation row.

When the session can't ask or `--automatic` is set, list every guided candidate
with its reason and command. A dry run points to the matching apply command,
which has exactly the effects the preview showed. After a preview of explicit
relinks it repeats those relinks without `--automatic`. Once they are applied, no
next step names them again.
For the same state, preview and application choose the same single [next action](#next-rules).

Schema 3 adds `renames`, `navigation`, completion arrays and counts with the exact [wire inventory](../../technical-designs/forgiving-maintenance.md#safety-and-wire-inventory). Existing link, file, section and directory effect kinds suffice. Existing repair counts remain link-occurrence counts. The envelope, exits, streams, Library recovery, explicit tuples and interactive final confirmation remain unchanged.

## Scope

Repair applies only current, conflict-free corrections that keep the same
meaning, chosen contained relinks and the exact Library recovery described
below. It doesn't promise to resolve every Doctor finding. The same workspace
bytes and explicit inputs give the same result. Each repair starts from current
diagnosis. A displayed finding, message, code, previous report or saved plan
can't authorize an edit.

## Exact Syntax

```text
open-forge repair [--automatic] [--relink <source-location> <expected-destination> <target-path>]... [--dry-run] [global flags]
```

All six [global flags](../shared/global-flags/interface.md#accepted-flags)
apply. Only `--automatic`, `--relink` and `--dry-run` are Repair-specific.

Repair has no positional operands. It accepts no generic proposal reference,
choice token, finding text or code, domain or kind mode, generic batch input,
plugin fixer registry, `guided` child, `--yes`, `--preview`, `--suggestions`,
`--all`, `--force`, or `--apply` flag. It has no saved plan, report, session,
receipt, or second `fix` spelling.

## Flag Grammar And Composition

| Input                                                             | Role                                                          | Value and omission                                                               | Repetition and composition                                                                                                                                                       |
| ----------------------------------------------------------------- | ------------------------------------------------------------- | -------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `--automatic`                                                     | Automatic selection and non-wizard mode                       | Boolean; omission leaves selection to explicit relinks or the interactive wizard | Repeatable and idempotent. It selects every current safe-exact local-reference proposal and the first offered exact Library residual entry. It never selects a guided candidate. |
| `--relink <source-location> <expected-destination> <target-path>` | Explicit local-reference selection and user intent            | Exactly three shell values per occurrence                                        | Repeatable. Identical triples deduplicate. Contradictory tuples for the same occurrence are invalid.                                                                             |
| `--dry-run`                                                       | Sole preview policy                                           | Boolean; omission permits application when selection and authority are complete  | Repeatable and idempotent. It never creates persistent effects.                                                                                                                  |
| global flags                                                      | Workspace, presentation, diagnostics, or terminal information | The six shared values                                                            | Shared defaults, repetition, terminal, and composition rules apply.                                                                                                              |

Combine flags in any order. An explicit relink selects its occurrence and
suppresses candidate selection for it. With `--automatic`, Repair takes the
union of both selections. Equivalent effects can combine under the
[plan rules](behavior.md#plans-and-conflicts) and keep both origins.
Conflicting explicit inputs are invalid. Repeating a Boolean flag can't add
permission, previews or recovery. Repeating a triple leaves its origin unchanged.

With terminal help or version, domain input, Repair-specific flags and incomplete
relink triples are invalid. Neither mode runs diagnosis or planning.

## `--relink` Value Contract

Each `--relink` occurrence has exactly three shell values. Quote the complete
value when it contains spaces, `@`, `:`, `#`, shell punctuation, or a destination
that would otherwise be split:

```text
--relink <source-location> <expected-destination> <target-path>
```

### Source location

The first value names one link in one file, such as `src/Order.cs:12:4`. It is a
canonical workspace-relative path with `/` separators and an optional leading
`./`, followed by a one-based line and column. Doctor and References print
`<path>:<line>:<column>`, Repair's own commands write `<path>@<line>:<column>`,
and both forms are accepted. An `@` inside the path stays part of the path.

The position is the start of the link or the start of its authored destination,
and both name the same occurrence. For an angle-enclosed destination, that is the
first URL character inside `<...>`, and the expected destination omits those
delimiters. Two relinks that name one link with different targets block the plan.

This value is not a source ID, opaque token, or finding code. A source outside the
primary content locations is admitted only when Doctor's accepted contained
local-reference boundary includes it.

An exact location can name a Markdown link or a [comment link](../shared/source-references/interface.md#comment-links)
in code or Markdown. Repair excludes links inside generated `Entries` from
classification, proposals and explicit relinks. Other unambiguous authored
occurrences in that file stay eligible when safe.

### Expected destination

The second value is the exact expected current authored destination string. It is
one shell value and preserves the complete old literal, including relative path,
encoding, fragment, spaces, and other supported authored punctuation. It is not
normalized before comparison and is not a candidate selector.

### Selected target path

The third value is the exact selected contained workspace-relative target path,
with an optional target-kind fragment:

```text
<path>[#<heading-or-line-range-or-symbol>]
```

It is a canonical workspace-relative path, not a URL, source ID, glob, query,
fuzzy expression, or opaque choice token. The path and optional fragment must be
inside the [Doctor accepted contained local-reference boundary](../doctor/interface.md#local-reference-boundary).
A source or target outside the primary content locations is allowed only within that boundary. A target that is missing,
ambiguous, outside the workspace, physically aliased, or unsupported blocks the
request.

The first literal `#` separates the target path from its optional fragment. A
literal `#` in a path component must use the supported Markdown destination
encoding `%23`; an unencoded `#` is always the fragment delimiter. A query
component, a second unencoded fragment delimiter, or an empty fragment after `#`
is invalid. A supplied fragment must resolve under the shared local fragment rules
for the selected target kind.

Repair computes a relative destination for native Markdown links. For comment
links, it writes an encoded repository-root destination. E.g. selecting
`docs/new guide.md#rule` writes `docs/new%20guide.md#rule`. It changes only the
addressed destination literal. The link label, comment marker, delimiters,
explanation, source metadata and all unrelated bytes stay unchanged.

For a comment on line 1 that begins `// @open-forge docs/old.md#rule`, the target
starts at column 16. If `docs/new guide.md#rule` is a reported candidate, preview
its encoded replacement with this command.

Illustrative:

```text
open-forge repair --relink "src/Order.cs@1:16" "docs/old.md#rule" "docs/new guide.md#rule" --dry-run
```

The triple gives your choice. Repair [checks it against current facts](behavior.md#exact-relink-resolution)
before planning and again before application.

An explicit tuple is admitted only when current Doctor facts classify the
authored occurrence as either a same-target safe-exact catalogue member or a
missing-target guided choice whose current bounded candidate set contains the
selected target. The tuple is not an arbitrary link editor. A generated `Entries`
occurrence, a valid unrelated occurrence, a semantic target change without
current candidate evidence, or any other out-of-catalogue request is blocked.

## Selection And Interaction

Wizard answers and direct flags fill the same request. Finding text and
display order never choose a target.

### Human interactive `repair`

The simplest useful interactive invocation is:

```text
open-forge repair
```

It opens the Repair wizard. The wizard:

1. Reruns Doctor for display, then identifies the exact diagnosis domains and
   facts required by each selectable local-reference edit.
2. Shows every current safe-exact proposal.
3. Presents finite guided candidates with their evidence and a
   recommendation-for-review when one exists. No uncertain guided candidate is
   selected by default.
4. Initially makes the safe-exact set available as the proposed exact selection.
   The user may select or skip individual proposals.
5. Permits select, skip, back, and cancel without creating a saved session.
6. Builds one complete plan from the selected exact effects and explicit guided
   choices.
7. Shows the exact affected paths, bounded diffs, expected and intended state,
   verification, and recovery requirements before application.
8. Requests final confirmation with `No` as the default.

A choice gives intent. It never replaces fresh validation.
Interactive `--dry-run` uses the same wizard, selections, plan and exact effect
display. It stops before application confirmation without writing or saving the
plan. Human text can call this result Preview.

Any prompt-capable request with neither `--automatic` nor an explicit `--relink`
enters this same wizard, including requests that supply only `--workspace`,
`--detail`, `--detail debug`, or `--dry-run`. Those flags remain in the one request and
keep their normal meanings. `--format json`, `--help`, and
`--version` retain their non-prompting or terminal boundaries.

### Automatic selection

With `--automatic`, Repair skips the wizard and applies the selection in the
[flag table](#flag-grammar-and-composition) unless you request a preview.
It never chooses a recommendation, fuzzy match or guided candidate. It gives no general permission to force a write or delete a target.
Only the exact Library recovery cases below allow recovery deletions.

The direct preview form is:

```text
open-forge repair --automatic --dry-run
```

It previews every selected automatic effect through the same facts, planner, and
preflight used by application. If no safe-exact proposal exists, the selected
scope can be a verified no-op; guided and manual findings remain unselected and
visible.

An unselected guided finding is not an unresolved choice in the automatic
request. It remains visible and can produce `completed-with-warnings` after the selected scope
completes. If an explicit requested effect requires a guided choice and no user
choice or exact relink supplies it, that requested effect is blocked.

### Explicit relink mode

In every environment, explicit relinks give both selection and application
intent. They skip the wizard and further confirmation. Unless you use
`--dry-run`, Repair applies the chosen targets after validation. It never
substitutes a recommendation or another path.

### Non-interactive requests

JSON is always non-interactive and follows this table. A text run that cannot
prompt follows the same rows when you supply a selection. Without one, it never
writes. If safe repairs are available, it returns `invalid-input` and asks for
`--automatic`. If a link needs a choice, it returns `blocked`. If only manual
findings remain, it returns `completed-with-warnings`. With `--dry-run`, text
and JSON show the same preview:

| Request                                                             | Result and required next action                                                                                                  |
| ------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| No `--automatic`, no `--relink`, no `--dry-run` selection authority | `blocked`; use the interactive wizard, `--automatic`, or one or more explicit relinks.                                           |
| No `--automatic`, no `--relink`, with `--dry-run`                   | Preview the automatic selection and list the links that need a choice. It writes nothing, and applying still needs a selection.  |
| `--automatic` without `--dry-run`                                   | Apply the automatic selection without prompting.                                                                                 |
| `--automatic --dry-run`                                             | Preview the automatic selection without prompting.                                                                               |
| One or more `--relink` values without `--dry-run`                   | Resolve and apply only the explicit relinks without prompting.                                                                   |
| One or more `--relink` values with `--dry-run`                      | Resolve and preview only the explicit relinks without prompting.                                                                 |
| `--automatic` plus one or more `--relink` values                    | Apply or preview their union without prompting, subject to all conflicts and gates.                                              |

### Automatic JSON preview

```text
open-forge repair --automatic --dry-run --format json
```

## Admitted First-Release Catalogue

General Repair admits only these effects:

| Catalogue member                | Proposal and selection rule                                                                                                                                                                                                                                                                                                        |
| ------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Same-target canonical path      | The authored local destination resolves to the same target, but its path spelling is not canonical. It is `safe-exact` and may be selected by `--automatic`.                                                                                                                                                                       |
| Same-target canonical case      | The authored local destination differs only in case from the exact target spelling, and physical identity is unambiguous. It is `safe-exact` only when that identity is proven.                                                                                                                                                    |
| Same-target canonical encoding  | The authored destination uses a non-canonical encoding for the same target. It is `safe-exact` only when the expected and intended bytes are exact.                                                                                                                                                                                |
| Unique canonical fragment       | The target is the same and one canonical fragment correction is proven. It is `safe-exact` and may be selected by `--automatic`.                                                                                                                                                                                                   |
| Missing-target relink           | The authored target or fragment is missing. Doctor supplies bounded Git rename, heading-diff, old section-content, weak unique-slug, filename, title, literal-content or structural route-neighborhood candidates. Weak evidence is `guided-choice`. A uniquely proven rename or move is `safe-exact` under Forgiving Maintenance. |
| Typed Library residual recovery | A semantically verified current-v1 residual is attributed to the selected workspace's Library record and the existing automatic/guided selection shape authorizes one exact safe-exact ordinary-record, ordinary-file, or relative-file-link recovery effect. It uses no new syntax and never becomes generic rollback.            |

For authored links, results and choice labels distinguish all evidence kinds,
including Git and weak suggestions. Unique-slug choices are labelled weak.
Zero, one and several candidates are distinct results. Even a single
recommendation requires your choice. Severity, ranking, modification time,
path or generated order and semantic or fuzzy matching never decide it.

A Library observation outside the typed recovery case stays a diagnostic.
It can't become a Markdown broken link, guided candidate or Repair proposal.

### Library recovery selection

When several Library residual entries are offered, the wizard asks once:
`Choose one Library recovery step for this run`. Each option names its exact
target and retains its recovery description. The last option is
`Leave all recovery steps out`. Key and line mode each admit at most one entry.
The automatic choice in the flag table applies in preview too. Selection
never bypasses attribution, containment, expected-state or verification checks.
Plan review and final confirmation follow interactive selection.

## Diagnosis and safety

A selected edit needs [complete current facts](behavior.md#diagnosis-requirements)
for its dependencies. An independent safe link edit can proceed despite an
unrelated Library warning. The result keeps that warning's actual path,
identifier and cause. Completion with that warning gives
`completed-with-warnings` and exit 2.

If an occurrence, literal, target or candidate changes, Repair blocks the whole
plan. The same applies if identity or containment is ambiguous or the current
state matches neither expected nor intended. An effect already at its intended
state is a verified no-op.
Repair never applies part of a conflicting plan or picks an order winner.

### Library recovery effects

Recovery requires trusted immutable attribution to the selected workspace's
Library record. A filename, path or matching bytes alone can't identify a
record or authorize recovery. The [Library permission checks](behavior.md#library-destination-permissions)
apply without a new prompt. Repair never restores, revokes or expands grants.

### Supported entries

- Ordinary Library record `Create` - If the record was missing before creation,
  Repair can delete only the exact object in its intended created state.
- Ordinary file `Replace` or `Delete` - If the current state matches the intended
  state, Repair can restore the entry's exact prior bytes only at its exact
  logical path without following links.
- Relative file link `Create` - Repair can restore prior absence by deleting
  only the exact link or object created.
- Relative file link `Delete` - Only if the destination is missing, Repair can
  recreate the exact link from its stored raw target, even if it dangles.

Repair checks the logical parent, leaf and raw target without following links.
It never opens or changes the source target. See [Library preflight](behavior.md#library-recovery)
for unsafe or changed states.

### Recovery bundles

For forward changes, [preflight](behavior.md#preflight) checks recovery before
writing. Unavailable storage gives `incomplete` before effects.
After verification, Repair deletes only its new forward bundle.
The original Library ZIP stays byte-identical, including unselected entries.
Only explicit [Cleanup](../cleanup/interface.md) can delete that ZIP. Cleanup also
deletes other eligible bundles and drafts from earlier runs. [Shared recovery rules](../../shared-operation-contract.md#recovery-and-cleanup-boundaries)
define residual paths and deletion results.

## Human Output

### Statuses and headlines

| Status                  | When                                                                                      | Headline                                                                                  | Exit | Stream |
| ----------------------- | ----------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------- | ---: | ------ |
| completed               | nothing in scope needs repair                                                             | `Nothing to repair.`                                                                      |    0 | stdout |
| completed               | repairs applied, nothing left in scope                                                    | `Repaired <N> links.` (`Repaired 1 link.`)                                                |    0 | stdout |
| completed (dry run)     | repairs planned                                                                           | `Would repair <N> links.`                                                                 |    0 | stdout |
| completed-with-warnings | repairs applied, problems remain that need a choice or hand                               | `Repaired <N> links. <K> problems still need a choice.` / `... need a choice or a hand.`  |    2 | stdout |
| completed-with-warnings | nothing safe, problems remain                                                             | `Nothing could be repaired automatically. <K> problems need a choice.`                    |    2 | stdout |
| completed-with-warnings | recovery bundle retained                                                                  | + family row                                                                              |    2 | stdout |
| incomplete              | diagnosis or a required fact could not finish                                             | `Repair could not check the workspace completely. Nothing was changed.` + limitation rows |    3 | stdout |
| invalid-input           | bad flags, invalid or contradictory `--relink`                                            | `Cannot repair: <problem>.`                                                               |    4 | stderr |
| blocked                 | no selection outside a terminal, diagnosis blocked, stale target, missing authority, lock | `Cannot repair: <reason>. Nothing was changed.`                                           |    5 | stderr |
| failed                  | after effects                                                                             | `Repair stopped after <n> of <m> links were rewritten.`                                   |    1 | stderr |
| cancelled               | prompt cancelled, Ctrl+C                                                                  | `Repair was cancelled. Nothing was changed.`                                              |  130 | stderr |

### Text by level

For a guided broken link, include the expected authored destination in the
finding message before the candidate details. Show Library findings separately, without link candidates.
Fresh observations never change a cancelled or interrupted result's status,
headline, stream or output.

`minimal`, applied:

```text
Repaired 2 links.
  .agents/loader.md:105:3    ../patterns/_patterns.md -> patterns/_patterns.md
  .agents/maps/_maps.md:32:3   nowhere/_Nope.md -> nowhere/_nope.md
```

`minimal`, applied with remaining problems:

Report completed link effects and every remaining problem, including the
observed subject and cause for Library findings.

`minimal`, nothing safe outside a terminal:

Report that no automatic repair was available, retain each unresolved authored destination and its bounded choices, and direct the user to interactive Repair or an explicit relink. Concrete examples are retained in the reviewed Repair output snapshots.

`minimal`, no selection possible (stderr):

For a choice-only request, use the [non-interactive headline and candidate commands](#forgiving-maintenance).
If safe repairs await selection, the continuation can use `--automatic`.

`minimal`, partial (stderr):

```text
Repair stopped after 1 of 2 links were rewritten.
  .agents/loader.md:105:3    rewritten
  .agents/maps/_maps.md:32:3   not started
  Recovery data: <path>
Next: open-forge doctor
```

`standard` adds `Workspace:`, each remaining authored guided-link problem with
its possible targets as rows, the Library recovery steps selected or skipped,
concrete Library observations with their actual path, identifier, and cause,
and the reason for `Next`. Library observations do not gain candidate rows.

Keep post-diagnosis evidence, planned recovery and unselected residuals.
The [Library counts](#counts-and-limitations) apply at every level.

`full` adds why each possible target was suggested, the expected and new
SHA-256 of each rewritten file, the checks that ran (diagnosis coverage as a
sentence), and recovery facts in words.

### Prompts

Per [04](../../../../../archived/cli-development/tasks/task30-g4/04-interaction-system.md): summary line, `Apply the <N> repairs that
are safe? [y/N]`, then for each authored guided link a Select among possible targets
with `skip` as the last row, then plan review, then `Apply these changes?
[y/N]`. The old typed words (`select`, `skip`, `back`, `cancel`) and the
SHA-256 confirmation text are removed.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-completed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/AutomaticSelection/automatic-two-links.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-completed-with-warnings). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/AutomaticSelection/automatic-nothing-safe-two-guided.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/LibraryRecoveryStep/library-recovery-step.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/InvalidInput/invalid-input.standard.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/LockHeld/lock-held.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-failed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/PartialWriteFailure/write-failed-partial.minimal.txt).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#repair-cancelled). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Repair/__snapshots__/RepairBeforeOutputSnapshotTests/SelectionBoundary/cancelled.minimal.txt).

## Structured Output

### JSON data by level

| Level    | `data`                                                                                                                                                                                             |
| -------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, selection: "automatic" \| "relink" \| "prompt", repairs: [ { path, location, from, to } ], remaining: [ { path, location, kind: "guided" \| "automatic" \| "manual", candidates: n } ] }` |
| standard | + `remaining[].candidates: [ { path } ]`, `libraryRecovery: [ { id, path, selected } ]`                                                                                                            |
| full     | + `candidates[].reasons`, per repair `before`, `after`, `diagnosis { coverage per category }`, `verification`                                                                                      |

## Semantic Results

After application, show current Library findings in place of resolved ones.
This adds no public schema fields.

### Effects wording

`<path>:l:c  <old destination> -> <new destination>` for a rewritten link;
`<path>  restored from recovery` for a Library recovery step. Dry run: same
rows under `Would repair`. Partial: `rewritten`, `not started`, `final state
unknown`.

### Counts and limitations

`linksRepaired`, `problemsRemaining`, `problemsNeedingChoice`,
`problemsNeedingHand`, `librarySteps`.

Count each Library ID and target once across diagnosis and unselected recovery
entries. Keep distinct causes. For example, nineteen affected links still count as
nineteen problems when each has several causes. A planned safe link recovery doesn't count
toward preview's remaining, manual or warning totals. Text and JSON use the
same totals. Current diagnosis still determines status and exit.

### Next rules

- Partial or retained recovery keeps its `open-forge doctor` or `open-forge cleanup` action. A retained bundle's cleanup advice takes priority over remaining findings. Keep those findings in the report.
- After safety, recovery and safe automatic repairs, listed choices take priority over Index. Use `Choose a target above, then run its command.`
- For guided authored links without listed choices, use `open-forge repair`. Never repeat the automatic command when only guided choices remain.
- With no selection, use `open-forge repair --automatic`.
- When only links without a possible target remain, name the edit to make by hand. Never send the reader back to Doctor for it.
- After a relink, point to the next listed choice, guided Repair, the named manual edit, Index for unrelated completion or `open-forge doctor` for verification as applicable.
- For Library problems alone, use `open-forge doctor`. For mixed problems, keep the Repair action for authored links and explain Doctor for the Library diagnosis.
- After a completed run, including one with nothing to repair, use `open-forge index` if navigation or metadata still needs work. Otherwise use `open-forge doctor`. A completed preview with planned changes points to the command that applies exactly those changes.

Never use `verified` in the output.

## Errors And Boundaries

### Findings catalogue

| Code                              | Severity | Family                     | Message                                                                                                                                                                                                                                                                                                                                 | Next                                                                                                               |
| --------------------------------- | -------- | -------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| repair.invalid-input              | error    | invalid-input              |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.confirmation-required      | error    | confirmation-required      |                                                                                                                                                                                                                                                                                                                                         | `open-forge repair --automatic`                                                                                    |
| repair.relink-invalid             | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.relink-invalid`).           | `open-forge repair --help`                                                                                         |
| repair.contradictory-relink       | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.contradictory-relink`).     | none                                                                                                               |
| repair.selection-required         | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.selection-required`).       | Safe selections: `open-forge repair --automatic`. Target choices: a listed relink command.                         |
| repair.missing-authority          | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.missing-authority`).        | add the path to `allowInstallPaths` in `.agents/open-forge.json`                                                   |
| repair.diagnosis-blocked          | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.diagnosis-blocked`).        | `open-forge doctor`                                                                                                |
| repair.diagnosis-incomplete       | warning  | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.diagnosis-incomplete`).     | `open-forge doctor`                                                                                                |
| repair.proposal-unavailable       | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.proposal-unavailable`).     | `open-forge doctor --detail standard`                                                                              |
| repair.facts-conflicting          | error    | local                      | `The current Repair facts disagree about <path>:<line>:<column>.`                                                                                                                                                                                                                                                                       | `open-forge doctor --detail standard`                                                                              |
| repair.proposal-unsupported       | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.proposal-unsupported`).     | fix by hand                                                                                                        |
| repair.plan-conflict              | error    | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.plan-conflict`).            | none                                                                                                               |
| repair.guided-finding-remaining   | warning  | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.guided-finding-remaining`). | Interactive `open-forge repair` after automatic selection, or a listed relink command when the session cannot ask. |
| repair.manual-finding-remaining   | warning  | local                      | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Repair/Shared/Wording/RepairWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`repair.manual-finding-remaining`). | The named edit or managing Update action.                                                                          |
| repair.target-changed             | error    | target-changed             |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.target-unsafe              | error    | target-unsafe              |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.workspace-lock-unavailable | error    | workspace-lock-unavailable |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.recovery-conflict          | error    | recovery-conflict          |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.recovery-unavailable       | warning  | recovery-unavailable       |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.recovery-artifact-retained | warning  | recovery-artifact-retained |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.write-failed               | error    | write-failed               |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.verification-failed        | error    | verification-failed        |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.recovery-failed            | error    | recovery-failed            |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.operation-failed           | error    | operation-failed           |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |
| repair.interrupted                | error    | cancelled                  |                                                                                                                                                                                                                                                                                                                                         |                                                                                                                    |

## Scenarios

### Catalogue situations

`nothing-to-repair`, `automatic-two-links`, `automatic-nothing-safe-two-guided`,
`dry-run-automatic`, `relink-one`, `relink-invalid`, `contradictory-relinks`,
`non-interactive-no-selection`, `library-recovery-step`, `lock-held`,
`write-failed-partial`, `cancelled`, `invalid-input`.

### Catalogue notes

The current relink validation and plan-conflict findings remain distinct. Preview headlines describe planned work, applied headlines describe verified effects, and remainders use the current choice and edit counts defined above. Historical reviewed captures retain their original catalogue identities.

## Limits

Repair handles only the catalogue above. It can't edit external, absolute or
query destinations, authored prose or labels, overwrites, receipts or manifests.
Only affected maintenance can change route topology, metadata or generated
navigation. Repair can't make ownership decisions or overwrite divergent content.
It never bypasses containment, identity, conflict, preflight, verification or
recovery checks. A selected Library step doesn't authorize generic rollback.

Use Index for standalone navigation drift and route operations for known route
intent. Use Cleanup for recognized transient files, bundles and drafts. Framework
and Extension changes need their lifecycle commands or manual instructions.
Repair can reuse shared facts and planners but never invokes another public
command.

## Public Verification

Conformance evidence must cover:

- Exact syntax, rejection of positional operands and every rejected alias or
  generic selection form, all six global flags, and the fact that `--automatic`
  is operation-specific rather than global.
- Repetition and composition of `--automatic`, `--relink`, `--dry-run`, shared
  flags, duplicate tuples, and contradictory tuples, with unknown options
  rejected.
- Human wizard entry, six-domain rerun, safe-exact presentation, guided
  candidate evidence, no uncertain default, select/skip/back/cancel, one plan,
  exact effects, and final confirmation default No.
- Interactive dry-run parity and the absence of every persistent effect.
- Automatic selection of every current safe-exact proposal, rejection of guided
  automatic choices, explicit relink union, and idempotent repetition.
- Non-interactive and JSON omission states, including blocked `--format json --dry-run`
  without selection and the explicit `--automatic --dry-run --format json` preview.
- Exact source-location, expected-destination, and selected-target grammar,
  shell quoting, one-based locations, contained local boundary, relative
  destination computation, label and unrelated-byte preservation, and all stale
  or ambiguous-state blocks.
- Every admitted safe-exact and guided catalogue member, candidate evidence
  basis, zero/one/several candidate cardinality, generated `Entries` exclusion,
  and no external or semantic repair. Concrete Library observations remain
  observations with their actual path, identifier, and cause rather than
  Markdown broken-link occurrences or invented proposals.
- Complete coverage for the exact diagnosis domains required by selected edits,
  with unsafe or unavailable selected-write facts blocking strictly and
  unrelated read/coverage uncertainty visible without silent masking.
- One atomic selection union, equivalent-effect coalescing, contradictory and
  overlapping conflict blocking, missing authority, verified recovery-bundle
  preparation, and no partial application.
- Typed Workspace Library residual recovery for prior-missing ordinary-record
  Create, ordinary-file prior bytes, and relative-file-link Create/Delete
  entries, including exact no-follow parent/leaf/raw-target checks, safe delete
  or recreate boundaries, third/unavailable-state blocking, source-target
  non-mutation, no path/filename inference, and no automatic rollback or
  fixpoint.
- The complete mutation lifecycle: fresh diagnosis, selected intent, plan,
  conflict check, preflight, exact dry-run, confirmation, all-before-first-effect
  recovery-bundle preparation, revalidation, apply, per-effect and semantic
  verification, residual-path reporting, and fresh relevant-domain diagnosis,
  with no fixpoint loop.
- Human minimal, standard, full, debug, and JSON projections from one typed
  result, including exact bounded effects and the accepted stdout and stderr
  policy under the shared schema and process-status mapping.
- Selected, unselected, repaired, remaining, new, manual, guided, and blocked
  findings and effects, mode, affected paths, preflight, application,
  verification, recovery, residual, and post-diagnosis coverage.
- Completed, completed-with-warnings, incomplete, invalid-input, blocked,
  failed, and cancelled meanings, including selected-scope completion and
  remaining non-information warnings, Library-only Doctor next action, mixed
  authored-link/Library next-action explanation, and the unchanged
  cancelled/interrupted output boundary.
- Repeatability, verified no-op behavior, preservation of user content, and
  rejection of all unsupported mutation domains.

Choosing `Leave this link unchanged` without selected effects reports
`Left 1 broken link unchanged. No files were changed.` The unresolved warning,
`completed-with-warnings` status and exit 2 remain. An unattended run without a
safe repair keeps its distinct automatic-repair wording.

Candidate prompt and human result reasons describe typed evidence. A route parent reads
`The file that lists this source.`. A sibling in the same filesystem folder
reads `In the same folder as this link.`. Other route siblings read
`Listed alongside this source in the same route.`, and a child reads
`Listed by this source.`. Filename, title and content evidence retain their
reasons. These descriptions do not change ordering or recommendation authority.
JSON candidate evidence keeps its existing projection.

For Library link recovery, check text and JSON against the same totals.
A one-of-twenty preview reads
`Would restore 1 Library link. 19 Library links would still need recovery.`
The successful result reads
`Restored 1 Library link. 19 Library links still need recovery.`
Human count details and JSON `problemsRemaining`, `problemsNeedingHand` and
`warnings` use those same totals. The one-of-twenty preview reports 19 for all
three JSON counts. Field names, schemas, statuses and exits are unchanged.

## Related Current Sources

- [Repair Command Contract Set](_repair.md)
- [Doctor Behavior Contract](../doctor/behavior.md)
- [CLI Command Contract Set — Interface Contract](../../command-contract-set.md#interface-contract)
- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Executable Wording References

CLI help syntax: [`RepairText.HelpSyntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairText.cs#HelpSyntax).

## Approved Journey Wording References

- [RepairPhrases.cs](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairPhrases.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairPhrases.cs#RemainingLink -->
- [RepairWording.cs](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairWording.cs)
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairWording.cs#RemainingLibraryDiagnosis -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairWording.cs#InspectRemainingLibraryProblems -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairWording.cs#ReviewRemainingLinksAndInspectLibraryProblems -->
  <!-- @open-forge src/cli/output-text/OpenForge.Cli.OutputText/Repair/RepairWording.cs#BrokenDestination -->
