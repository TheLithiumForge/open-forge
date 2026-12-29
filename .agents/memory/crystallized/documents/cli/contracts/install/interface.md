---
open-forge:
  description: Accepted current Interface for installing, configuring and verifying built-in Framework routes
  responsibility: Define install's exact syntax, management-establishment boundary, initial force rule, results, and read/write surface
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Install, Framework, Interface, Lifecycle, Safety, Recovery, CurrentTruth]
---

# Install Interface Contract

Install is the root command that sets up the bundled Framework in one exact workspace.
When the exact state verifies and no effects or migrations are planned, Install writes nothing.
To change built-in routes, restore eligible missing defaults or change the frontmatter form, use `--configure`.

See the [shared rules](../_contracts.md#shared-rules).

## Ownership Receipt Boundary

The generated `.agents/open-forge.lock.json` is the only ownership file.
The authored `.agents/open-forge.json` holds settings.
The lock lists whole files separately from `open-forge` regions in root
`AGENTS.md` and `CLAUDE.md` and `entries` regions for generated `Entries`.
A region receipt never gives the Framework ownership of its host file.
See [Counts and limitations](#counts-and-limitations) for how the report counts these effects.

The existing state-file outcome refers to the lock. It adds no field.
If normal Install can't write the lock safely, target effects can still succeed
and the publication outcome is `not-requested`. Missing or unwritable locks
give no extra rights. See [Ownership checks](behavior.md#ownership-checks) for adoption and
[Configuration planning](behavior.md#configuration-planning) for the check before Gitignore.

## Status And Authority

This is the accepted current Crystallized Interface Contract for the root
`install` command.

The [Behavior Contract](behavior.md) defines planning, verification and recovery.
Framework routing and maintenance rules define what the files mean.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md) define
the JSON schema and numeric exit codes.

## Context Folder

`--main-root <folder>` chooses the context folder at first installation. Before route choices, the wizard asks "Where should Open Forge keep its context files?" with `.agents` as the default, explaining that settings and Skills stay in `.agents`. Explicit input answers the question. Preview, JSON, automatic and redirected runs never ask.

A custom destination can be absent or an existing ordinary directory. A file in its place is refused. Existing contents stay in place, and an occupant at a Framework destination follows the same initial-occupant rules as the default root. On a fresh Install without `--force`, an unmanaged file already at `<mainRoot>/README.md` is kept: the guide is left out, its path is recorded in `removedFiles` with the other setup settings, and the text report says so. Default-root adoption remains supported. An omitted or unchanged root preserves ordinary Install behavior. A different root in an established installation is refused before effects, including with `--configure`. Relocating an established installation is not available yet.

The loader and human guide follow the selected root. Skills, settings and ownership retain their fixed `.agents` locations, and workspace-root host sections point to the selected loader. For the settings version, defaults and older CLI support, see the [shared layout contract](../../shared-operation-contract.md#workspace-layout).

After the context-folder question, a fresh prompt-capable interactive Install asks "Do you also want Open Forge to maintain a folder of your own docs?". Pressing Enter skips it. An answer must be an existing canonical workspace-relative folder that satisfies the outside-route path rules for the selected main root. Any other answer stops setup with invalid input before any plan or effect. The setup recap in the plan names the folder, and the one Install confirmation covers it. Preview, JSON, automatic, redirected, installed and `--configure` runs never ask, and no flag supplies the answer. Scripts run `route include <folder>` after Install.

After a complete Install, the folder is registered through the [folder Include](../route/include/interface.md) operation. The text receipt reports that it was registered with its catalogue, that it was already registered, that registration failed with the `open-forge route include <folder>` retry command, or that Install did not finish. Install's status and exit report the Framework installation. A failed registration leaves the installed files in place and does not change them. JSON output has no docs-folder field, because JSON requests never ask.

For custom roots, `data.layout` reports `mainRoot` and `loaderPath`. Default results omit it and retain the existing schema-3 envelope. Paths, counts and transcripts using `.agents` below describe the default layout.

## Help

The purpose sentence is: Install the bundled Framework, or change your built-in setup.

### Usage

```text
open-forge install [options]
```

Behavior states the context-folder question and the fresh wizard's recommended Minimal choice, the unattended and preview Full Core default, and the root metadata default unless settings declare a preference. Details includes Existing files, the exact first-installation force boundary, all ten Custom route IDs, omission and Git sharing rules, metadata conversion, and the absence of a successful-install undo bundle.

## Purpose And Boundary

The [Link Scope](../../shared-operation-contract.md#link-scope) rule sets the archive default for `ignoreLinksFrom`.

Install sets up an absent Framework or completes [initial adoption](#initial-workspace-adoption).
If managed content has changed, use `open-forge update`.
All modes use the same [operation flow](behavior.md#operation-flow-and-invariants).
Only a complete, verified application can publish lifecycle state.
Previews and incomplete, blocked, failed or cancelled operations don't publish it.

## Syntax

```text
open-forge install [--configure] [--preset <minimal|essentials|full-core|custom>]
  [--main-root <folder>] [--frontmatter <root|scoped>]
  [--route <id>=<add|remove|git-ignore>...] [--force] [--automatic] [--dry-run] [global flags]
```

Use `install` directly. It has no `framework` group, root `init`, child operations,
update, reinstall, replace, restore or recover aliases, `--prune`, `--yes`,
or generic plan or apply mode.

The six [global flags](../shared/global-flags/interface.md#accepted-flags)
keep their shared grammar, defaults, repetition, composition and errors.
`--help` and `--version` stop before workspace selection and Install work.
You can't combine command-specific input with a terminal mode.

## Exact Workspace And Source

Use the current directory or the exact `--workspace` path. Resolve relative
paths from the current directory. Install reports the normalized path and never
substitutes a Git root, marker location, nested `.agents` or nearby directory.
An unavailable, missing, unsafe, aliased or non-directory workspace is `blocked`.

The source is only the current Framework payload embedded in the running CLI.
Install does not download, fetch, search for, or restore a payload from a
network, package source, or another workspace.

The [embedded payload](../../technical-designs/embedded-payload.md#resource-realization)
uses the neutral distribution reader. The deterministic inventory and hashes
identify the distributed Framework and first-party Extension assets.
They say nothing about the current installation or runtime implementation.
Install never reads the development checkout.

## Recognized Framework Footprint

The recognized footprint is closed. It contains only:

1. The embedded current Framework payload's named installed content
   destinations in the primary content locations, including authored files and affected
   generated `Entries` regions.
2. The generated ownership control file `.agents/open-forge.lock.json` as a
   separate state-file population.
3. The exact canonical `AGENTS.md` managed block.
4. The exact supported Claude `CLAUDE.md` managed bridge block.
5. The transparent Framework lifecycle facts needed to establish or compare
   management for those targets and regions.

Explicit setup selection also plans the authored `.agents/open-forge.json`
exclusions and the bounded Install-owned `.gitignore` section. These are
configuration effects, not embedded installed-content ownership.

Every fresh Install also plans the frontmatter setting. Configure's bounded
conversion additionally selects owned eligible Framework and Extension delivered
targets, including scoped copies, without expanding ordinary Install's footprint.

The [Index Interface](../index-candidate/interface.md) defines generated navigation.
Install derives `Entries` from the planned authored files and metadata.
See [Generated navigation](behavior.md#generated-navigation) for heading and edit limits.

Install never expands this footprint from filename resemblance, tags, route
names, byte equality, globs, arbitrary provider files, ownership-lock claims,
an Extension-owned path, an overwrite companion, a retired-only target, or an
operand. Bytes outside valid root/provider blocks remain workspace content.

This closed footprint is the base subset selected by root Install, not the
complete set of targets that may already exist in one trusted Framework lifecycle
section. Scoped managed targets and generated regions previously added by
Framework-aware Route Init remain outside Install's selected effects and must be
preserved exactly. Their presence alone is not divergence and does not prevent an
otherwise exact root no-op.

Outside registrations grant no Framework ownership and don't change package mapping.
Install, Configure and form conversion keep outside registrations, authored row policy
and exact unlisted state. Primary and file-only behavior stays the same.
See [Layout planning](behavior.md#layout-planning) for the row order.

## Initial Workspace Adoption

To make a selected standard route usable, normal Install fills in missing
compatible required metadata and adds missing entrypoints or `## Entries`
sections. You don't need an extra flag or `--force`.
These user files stay separate from the embedded payload and don't become
Framework-owned whole files.

Install reuses a unique recognized entrypoint. On first installation, if an
unowned entrypoint occupies the exact shipped category path, Install saves
its authored content in the adjacent `.overwrite.md` and installs the base.
That includes the `## Entries` section, unless every line in it is a row the
installed list has too.
An unowned native `SKILL.md` stays in place even at a bundled destination.
Other payload collisions follow the [initial occupant rules](#--force).

A personal `loader.md` can already exist in either root. On first Install, save
its full text in the adjacent `loader.overwrite.md` and put the bundled Loader at
the original path. Keep any existing companion text last. Preview lists both
changes. The new Loader starts with the chosen setup, so links in the personal
document do not turn on routes. Agents read the saved text at startup as the
loader's companion. Preview and result say so in one line.

If you choose `--main-root docs`, first Install leaves an unrelated
`.agents/loader.md` in place. Open Forge never reads or changes that file, and
other commands work normally beside it.

Existing valid fields stay byte-for-byte unchanged. Install leaves allowed
omissions alone and keeps unknown YAML, body bytes, encoding and newlines. For how Install chooses
descriptions, names and tags, handles companions and checks conflicts, see
[Initial workspace adoption](behavior.md#initial-workspace-adoption).

On a verified managed base, scoped adoption or the navigation it needs gives
schema-3 `data.classification` the value `managed-adoption`. Without effects
the exact result is `trusted-exact`. A change to the authored managed payload
still requires Update. See [Managed adoption](behavior.md#managed-adoption)
for the checks that distinguish these cases.

Install doesn't adopt Extension content. Any later Extension adoption needs
a separate decision about all affected navigation.

## Operands

No operands are accepted. A directory, source reference, provider name, glob,
route, or path supplied as an operand is invalid. Setup selection uses the
named flags below, not arbitrary destination paths.

## Flags

| Flag                   | Role                          | Value                                          | Omission                                                         | Repetition and composition                                                                                                                  |
| ---------------------- | ----------------------------- | ---------------------------------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------- |
| `--force`              | Initial replacement authority | Boolean                                        | Selects ordinary management establishment or exact managed no-op | Repeats idempotently. It does not imply update, prune, adoption, or ownership.                                                              |
| `--automatic`          | Guided-input policy           | Boolean                                        | Human input may use the minimal inspection and confirmation flow | Repeats idempotently. It suppresses interaction and selects only deterministic safe defaults.                                               |
| `--dry-run`            | Preview write policy          | Boolean                                        | Permits application after the same preflight                     | Repeats idempotently. It writes nothing and uses the same request, facts, plan, and status as apply.                                        |
| `--configure`          | Explicit setup change         | Boolean                                        | Ordinary Install verification                                    | Repeats idempotently. Selects additive route configuration and bounded frontmatter conversion without general Update or deletion authority. |
| `--preset`             | Built-in setup selection      | `minimal`, `essentials`, `full-core`, `custom` | Interactive first setup or deterministic unattended defaults     | Repeated identical values are idempotent. Conflicting values are invalid. Existing setup requires `--configure`.                            |
| `--main-root <folder>` | First-install context folder  | Canonical workspace-relative folder            | `.agents`, or the established selection                          | A custom destination can be absent or an existing directory. An established root cannot change.                                             |
| `--frontmatter`        | Metadata output form          | `root`, `scoped`                               | Workspace preference, with root as the fresh unattended default  | Repeated identical values are idempotent. Conflicting values are invalid. An installed workspace requires `--configure`.                    |
| `--route`              | Route override                | `<id>=<add\|remove\|git-ignore>`               | Keep the preset row                                              | Repeat for different rows. Requires Custom or Minimal. Conflicting actions for one row are invalid.                                         |
| Shared global flags    | Workspace and presentation    | Defined by the shared contract                 | Shared defaults                                                  | Shared repetition and terminal rules apply.                                                                                                 |

### Setup Selection

`--configure` changes built-in route choices or the frontmatter form and restores
eligible missing defaults. Route configuration remains additive. The narrow
conversion rule below is its only payload-replacement exception. It grants no
general Update or route deletion authority. An explicit `--preset` or
`--frontmatter` on an installed workspace requires `--configure`.

`install --configure --frontmatter <form>` is valid without a preset and keeps
route choices unchanged.

Minimal adds Directives and Crystallized Memory. It omits the other built-in
routes. Essentials adds Patterns, Skills and Emerging Memory to Minimal. It installs
the complete ordinary Working route and Git-ignores its contents while keeping
its entrypoint eligible for Git. Guidance,
Maps, Templates and Archived Memory are omitted. Full Core selects every
built-in category and Memory state, with no preset Git-ignore entries.
The presets don't install optional Extensions.

Custom exposes Directives, Guidance, Maps, Patterns, Skills, Templates, and
the four built-in Memory states. Each row is Add (`+`), Add + Git-ignore (`~`),
or Remove (`-`).
Remove omits supplied defaults and releases only their Framework management.
Existing files, authored notes and overwrite companions are retained and remain
routable. The wizard states this for a focused Remove row in an installed
workspace. Add + Git-ignore installs the
ordinary route, records its sharing policy in the lock, then adds a contents
pattern and entrypoint exception to its section of `.gitignore`. Index omits
private contents from generated Entries. Context, Find and References still
read local content. Files already tracked by Git stay tracked.

Custom starts from the current choices in an installed workspace and Essentials
in a fresh workspace. To override rows in Custom or Minimal, repeat `--route`.
Accepted IDs are `directives`, `guidance`, `maps`,
`patterns`, `skills`, `templates`, `memory/working`, `memory/emerging`,
`memory/crystallized`, and `memory/archived`. Accepted actions are `add`,
`remove`, and `git-ignore`. Unknown IDs/actions and conflicting duplicate
values are invalid input. Identical repeated values are idempotent.

A first interactive apply that can prompt offers four presets under
`Choose your Open Forge setup`. Minimal comes first and its summary reads
`Recommended. Rules, accepted knowledge, your documents`.
On an installed workspace, `--configure` offers the choices with Custom preselected.
Essentials' focused detail reads
`Everything in Minimal, plus reusable patterns, skills, notes for active work and findings not accepted yet. New notes for active work stay out of Git.`
Full Core's focused detail reads `Everything in Essentials, plus advice, pointers to sources, starter files and archived records. All contents, including notes for active work, are shared through Git.`
Custom then shows one marked list of the ten rows with their current
marks, under the question `Choose what Open Forge sets up` and the legend
`+ add   ~ add, keep contents out of Git   - leave out`. Each row shows its ID
and a short summary. Rows supplied by `--route` are locked. The shared marked
list primitive defines the keys and line mode. Selection completes before the
one immutable plan and final application confirmation. Cancellation writes
nothing.

```text
Choose what Open Forge sets up
+ add   ~ add, keep contents out of Git   - leave out

> [+] directives           Rules agents must follow
  [-] guidance             Advice for recurring choices
  [-] maps                 Pointers to important sources
  [+] patterns             Reusable shapes for code and documents
  [+] skills               Packaged agent capabilities
  [-] templates            Copy-ready starter files
  [~] memory/working       Notes for active work
  [+] memory/emerging      Findings not accepted yet
  [+] memory/crystallized  Accepted knowledge
  [-] memory/archived      Completed and historical records

up/down move   + ~ - set   space next   enter done   esc cancel
```

Ordinary repeated Install remains quiet when its exact state is already current.

In line mode, preset descriptions appear below their rows when they add
information. Custom prints these explanations once below the legend:

```text
~ keeps the entrypoint shared through Git. New contents are Git-ignored.
Files already tracked by Git stay tracked.
- leaves out supplied defaults. Existing files stay and remain routable.
```

An installed workspace also shows `Open Forge stops managing those defaults.`
The edit instructions end with `Type cancel to stop without changes.` The
accepted edit grammar and empty-line continuation stay the same. A focused
leave-out row in a fresh workspace names the omitted folder and the
`open-forge install --configure` command for adding it later. Installed
workspaces keep the existing retention detail.

After the preset choice, if no flag or existing setting supplies the form,
first interactive Install asks `How should Open Forge write file metadata?`
with root preselected. The choices are:

| Choice                     | Explanation                                |
| -------------------------- | ------------------------------------------ |
| `Root keys`                | `description: and tags: at the top level`  |
| `Scoped under open-forge:` | `open-forge: holds description: and tags:` |

The question identifies the metadata stage. Configure shows
`Current metadata form: root` or `Current metadata form: scoped`. Root keys have
the focused detail `Recommended. Metadata sits at the top of each file's frontmatter.`
Scoped has `Choose this if other tools already use top-level frontmatter keys in your files.`

An explicit `--frontmatter` skips the question. Every fresh Install writes the
resolved `frontmatter` key. A fresh unattended Install uses the flag, then an
explicit preference already in settings, otherwise root. Ordinary repeated
Install and Update never ask and never write the key.

Dry-run, automatic, JSON and redirected requests never ask setup questions.
Without explicit setup input, ordinary unattended first Install retains Full
Core and existing omissions. Noninteractive `--configure` requires an explicit
`--preset` or `--frontmatter`. Noninteractive Custom applies its deterministic
base plus supplied
row overrides. These requests use the same plan as an interactive equivalent.

Only exact selected root/state exclusions and required ancestor exclusions
may change. Preserve narrower exclusions, unknown settings members, unrelated
Git-ignore text, and unselected ownership. Do not persist a second preset
identity. A fresh checkout may restore ignored packaged scaffolding through
explicit configuration. It cannot recover unshared private records.

### Configure Conversion

If an owned eligible delivered file matches the other frontmatter form, Configure
replaces the whole file in the chosen form with updated `Entries`.
Files already in that form need no change. Configure keeps and reports files
that match neither form, including edits and Extension files with unavailable
sources. These files don't block the form change.

Excluded, user-authored, Library and overwrite files are never converted.
The same configuration plan covers the settings write and conversions, with
normal recovery and the existing safety and permission checks.

### `--force`

Before management starts, Install protects an occupied destination by default.
Only an [eligible initial occupant](behavior.md#eligible-initial-occupant) can
be replaced. A competing claim protects even a manually authored or untracked file.

`install --force` may replace only that exact recognized current occupant and
then establish management from the newly written current source after complete
verification. It records the verified result; it does not adopt the occupant's
old bytes as lifecycle history.

Force does not:

- reconcile an already managed changed, missing, retired, or source-divergent
  state;
- select or widen bounded initial adoption, or adopt a path claimed by another
  manager;
- bypass route, source, physical-identity, containment, ownership, marker,
  expected-state, bundle, verification, or recovery checks;
- repair malformed Entries headings or managed workspace markers;
- delete retired content; or
- replace bytes outside the exact current Framework footprint.

Outside Configure's bounded conversion, when an existing managed state diverges,
both `install` and `install --force`
return `blocked`, make no write, and provide one useful `Next:` action for
`open-forge update`. Force is not an update shortcut.

### `--automatic`

`--automatic` suppresses the human inspection and confirmation flow. It selects
only the documented deterministic safe effects for the explicit `install`
operation, including eligible bounded initial metadata and route completion. It
never supplies initial force authority, replaces divergence, restores missing
managed content without explicit configuration, deletes retired content, changes adoption eligibility or
widens its candidate set, takes ownership, or bypasses a safety boundary.

Automatic mode can set up an absent Framework or verify an exact no-op.
To replace an eligible initial occupant, you still need `--force`.

### `--dry-run`

Dry-run resolves the same exact workspace, source, lifecycle facts, intended
state, generated projection, complete plan, and preflight as application. It
shows every selected effect and bounded diff, but writes no payload file,
managed block, generated region, lifecycle fact, recovery bundle, temporary
artifact, or other persistent state. It cannot claim application, verification,
lifecycle publication, or bundle-handling success.

### Human Confirmation

After the complete plan and preflight succeed, a prompt-capable human apply that
would write asks exactly once for confirmation before acquiring the workspace
lease or beginning any effect. Confirmation continues with the already formed
plan. Refusal, end of input, or caller cancellation returns `cancelled` and
writes nothing. The exact decorative prompt sentence is not contract meaning.

Setup selection happens before planning as defined above. Final confirmation
still occurs exactly once for a writing plan. Dry-run, ordinary verified no-op,
`--automatic`, JSON, and any request without terminal-capable stdin and stderr
never prompt. A non-prompt-capable human apply that would
write is `invalid-input` unless `--automatic` is explicit; its single next action is to
rerun the same command with `--automatic`. Automatic adds no force or safety
authority.

### Recovery

Install prepares one recovery bundle before replacing existing files or
generated regions. A plan with only creates or no-ops needs none.
If recovery storage is unavailable, Install returns `incomplete` before writes.
A collision or failed final bundle verification returns `blocked` before writes.

Directory creation is a separate planned and reported effect.
In the default layout, if `.agents` is missing, Install creates it first.
If a later effect fails or stops, verified directories stay in place and
appear in the report as residual state.

For lock timing, residual paths and results after bundle deletion, see
[Application and recovery](behavior.md#application-and-recovery).

## Management States

Install distinguishes these finite states without inferring ownership from a
path, tag, route, matching bytes, or matching fingerprint:

| Current facts                                                                                                                                         | Normal `install`                                                  | `install --force`                                                      | Result                                                          |
| ----------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------- | ---------------------------------------------------------------------- | --------------------------------------------------------------- |
| Safe absence: no selected Framework ownership, no occupied exact current targets, no managed root/provider block, and no current recovery obstruction | Establish the current footprint and management after verification | Same plan; force adds no authority                                     | `completed` after verified apply or complete pre-effect dry-run |
| Trusted managed state is semantically exact                                                                                                           | Verified no-op; do not rewrite format-only bytes                  | Same no-op                                                             | `completed`                                                     |
| Selected owned state differs from the running payload or is missing                                                                                   | Do not reconcile; direct the caller to `update`                   | Same; force does not change the operation                              | `blocked`, no writes                                            |
| Exact current destination is an eligible initial occupant                                                                                             | Preserve it                                                       | Replace the exact occupant and establish management after verification | Normal `blocked`; eligible force `completed`                    |
| Non-adoptable user-owned, Extension-owned, unknown, colliding, or unsafe content intersects the embedded payload footprint                            | Preserve and stop                                                 | Preserve and stop                                                      | `blocked`, no writes                                            |
| Safe initial adoption targets require compatible metadata or route completion                                                                         | Complete the required fields and routes, then verify              | Same bounded plan                                                      | `completed` after verified apply or complete pre-effect dry-run |
| Required target or source coverage is safely unavailable                                                                                              | Do not guess                                                      | Do not broaden the footprint                                           | `incomplete`, no writes                                         |
| Required target identity, markers, or containment is malformed or ambiguous                                                                           | Do not write                                                      | Do not repair or bypass                                                | `blocked`, no writes                                            |

Safe non-Framework content, user routes, Memory, overwrite companions, and
content outside the recognized footprint are preserved and do not create a
status condition by themselves.

## Ownership And Currentness

Install checks ownership separately from file contents.
A missing lock means no claims or sharing policy. An invalid or unreadable lock
prevents Install from safely determining which files are private.
`--force` can't bypass that check. Existing occupants and conflicts involving
sources, markers, containment, the lease or recovery keep their normal protection.

Install compares the selected managed files with the running payload on each run.
Older release metadata doesn't affect the result. Matching content alone gives
no ownership. For formatting-only differences, exact bytes and generated
`Entries`, see [File comparison](behavior.md#file-comparison).

Install keeps unselected scoped files and receipts without checking them
against a stored baseline. A missing unselected scoped file doesn't block
Install or get recreated. Framework, Extension, user and external manager
claims stay separate. Install keeps unrelated Extension and Library entries
in the lock. It never changes Extension package sources or payload paths
claimed by another manager.

## Human Output

### Statuses and headlines

The separate Workspace line carries the full path in both the confirmation review and the result. Wrap the review headline, setup recap, summary and closing prose at spaces, accounting for indentation. Keep command and path tokens complete, and preserve counts, recap facts and confirmation.

An invalid frontmatter value says `Invalid --frontmatter value: other. Use root or scoped.` An invalid preset says `Invalid --preset value: other. Use minimal, essentials, full-core, or custom.` Substitute the escaped supplied value. Print the explanation once, followed by the existing `Next: open-forge install --help` action. JSON findings retain the same fields with the supplied value in the message.

| Status                  | When                                                             | Headline                                                                       | Exit | Stream |
| ----------------------- | ---------------------------------------------------------------- | ------------------------------------------------------------------------------ | ---: | ------ |
| completed               | fresh install                                                    | `Installed the Open Forge Framework.`                                          |    0 | stdout |
| completed               | force replaced existing files                                    | `Installed the Open Forge Framework, replacing <N> existing files.`            |    0 | stdout |
| completed               | `--configure` on an installed workspace                          | `Changed the Open Forge setup.`                                                |    0 | stdout |
| completed               | already installed and current                                    | `Open Forge is already installed and current. Nothing to do.`                  |    0 | stdout |
| completed (dry run)     | install plan                                                     | `Would install the Open Forge Framework.` (+ `, replacing <N> existing files`) |    0 | stdout |
| completed (dry run)     | `--configure` plan on an installed workspace                     | `Would change the Open Forge setup.`                                           |    0 | stdout |
| completed-with-warnings | recovery bundle retained after success                           | headline as completed + family `recovery-artifact-retained` row                |    2 | stdout |
| incomplete              | bundled Framework, setup ownership or recovery store unavailable | `Install could not start: <limitation>. Nothing was changed.`                  |    3 | stdout |
| invalid-input           | bad input; confirmation unavailable                              | family `invalid-input` / `confirmation-required`                               |    4 | stderr |
| blocked                 | occupied paths without force                                     | `Cannot install: <N> files already exist where the Framework would write.`     |    5 | stderr |
| blocked                 | changed Framework files (managed divergence)                     | `Cannot install: <N> Framework files have changed since they were installed.`  |    5 | stderr |
| blocked                 | other boundary                                                   | `Cannot install: <reason>.`                                                    |    5 | stderr |
| failed                  | write or verification failed after effects                       | `Install stopped after <n> of <m> changes.`                                    |    1 | stderr |
| cancelled               | no at the prompt, Ctrl+C, end of input                           | `Install was cancelled. Nothing was changed.`                                  |  130 | stderr |

### Text by level

`minimal`, fresh:

```text
Installed the Open Forge Framework.
Workspace: D:/work/myrepo
Setup: Full Core
Add: directives, guidance, maps, patterns, skills, templates, memory/working, memory/emerging, memory/crystallized, memory/archived
Git-ignored contents: none
Leave out: none
Frontmatter: root
  Created <N> files and <N> directories under .agents (listed in .agents/open-forge.lock.json).
  Created AGENTS.md and CLAUDE.md with an Open Forge section.
If your agent tool does not read AGENTS.md on its own, ask it to read AGENTS.md first.
Next: review the new files with git status and git diff, commit them, then give your agent a normal task.
```

`minimal`, existing `AGENTS.md`:

```text
Installed the Open Forge Framework.
Workspace: D:/work/myrepo
Setup: Full Core
Add: directives, guidance, maps, patterns, skills, templates, memory/working, memory/emerging, memory/crystallized, memory/archived
Git-ignored contents: none
Leave out: none
Frontmatter: root
  AGENTS.md  Open Forge section added, your content was kept
  CLAUDE.md  created with an Open Forge section
  Created <N> files and <N> directories under .agents (listed in .agents/open-forge.lock.json).
If your agent tool does not read AGENTS.md on its own, ask it to read AGENTS.md first.
Next: review the new files with git status and git diff, commit them, then give your agent a normal task.
```

`minimal`, dry run:

```text
Would install the Open Forge Framework.
Workspace: D:/work/myrepo
Setup: Full Core
Add: directives, guidance, maps, patterns, skills, templates, memory/working, memory/emerging, memory/crystallized, memory/archived
Git-ignored contents: none
Leave out: none
Frontmatter: root
  .agents/open-forge.lock.json  would be created
  Would create <N> files and <N> directories under .agents, plus AGENTS.md and CLAUDE.md.
  Nothing that already exists would be changed.
No files were changed.
```

`minimal`, Configure dry run that adds Guidance and Git-ignores Archived Memory:

```text
Would change the Open Forge setup.
Workspace: D:/work/myrepo
guidance: leave out -> add
memory/archived: leave out -> add with Git-ignored contents
  .agents/loader.md             Entries would be updated
  .agents/memory/_memory.md     Entries would be updated
  .agents/open-forge.json       settings would be updated
  .agents/open-forge.lock.json  ownership record would be updated
  .gitignore                    Open Forge Git-ignore rules would be updated
  Would create 2 files and 2 directories under .agents, and update 5 existing files.
No files were changed.
```

`minimal`, occupied, `--force`:

```text
Installed the Open Forge Framework, replacing 2 existing files.
Workspace: D:/work/myrepo
  .agents/loader.md      replaced
  .agents/maps/_maps.md  replaced
  Created <N> files and <N> directories under .agents (listed in .agents/open-forge.lock.json).
  Created AGENTS.md and CLAUDE.md with an Open Forge section.
```

`minimal`, occupied without `--force` (stderr):

```text
Cannot install: 2 files already exist where the Framework would write.
  .agents/loader.md
  .agents/maps/_maps.md
Next: open-forge install --force --dry-run  (preview replacing them)
```

`minimal`, confirmation unavailable (stderr):

```text
Install needs confirmation, and this session cannot ask.
Next: open-forge install --automatic  (or --dry-run to see the plan first)
```

Each row names the actual change. The preview form uses `would be` or `would`.

| Change                                                      | Row label                                                                                           |
| ----------------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| New file or directory                                       | `created`                                                                                           |
| New `AGENTS.md` or `CLAUDE.md`                              | `created with an Open Forge section`                                                                |
| Section added to an existing host file                      | `Open Forge section added, your content was kept`                                                   |
| Open Forge section in a host file refreshed                 | `Open Forge section updated`                                                                        |
| Generated `Entries` in an existing entrypoint or the loader | `Entries updated`                                                                                   |
| Install-owned Git-ignore section added or changed           | `Open Forge Git-ignore rules added` or `Open Forge Git-ignore rules updated`                        |
| Existing `.agents/open-forge.json`                          | `settings updated`                                                                                  |
| Existing ownership record                                   | `ownership record updated`                                                                          |
| Configure frontmatter conversion                            | `metadata moved to root keys` or `metadata moved under open-forge:`                                 |
| Missing metadata completed in an existing file              | `metadata completed, your content was kept`                                                         |
| Whole-file replacement                                      | `replaced`, plus `(your previous file is in the recovery bundle)` only when the bundle was retained |

`replacing <N> existing files` in a headline counts only whole-file
replacements. One summary line counts created files and directories under
`.agents` and updated existing files. `Nothing that already exists would be
changed.` appears only when no existing file would change.

For partial application, the headline is `Install stopped after <n> of <m> changes.`.
The report identifies failed or unstarted effects, actual creations, and retained
recovery data. These effect counts are separate from the installed content-file
population described above.

`Workspace:` is shown at minimal detail too. `standard` additionally lists each
created content file, host-file effect, and the lock row
`  .agents/open-forge.lock.json  created; records the files above`, with child
directories summarized as a count.

`full` adds the directories as rows, the source asset path per file, the
bundled Framework fingerprint, and the recovery and verification facts in
words.

### Prompts

Fresh plans and receipts show a compact resolved setup recap above the effect
rows: `Setup`, `Add`, `Git-ignored contents`, `Leave out`, and `Frontmatter`.
Empty route groups show `none`. Unattended previews name the resolved Full Core
default. The recap adds no JSON fields and persists no preset identity.

Configure shows only changed route rows, such as `guidance: add -> leave out`
or `guidance: add -> add with Git-ignored contents`. A leave-out change is
followed by `Existing files stay and remain routable.` A changed metadata form
shows its transition, such as `Frontmatter: scoped -> root`. Unchanged metadata
is omitted from Configure text while remaining in JSON.

The confirmation review starts with `Review changes`, before its
`Would install ...` or `Would change ...` headline, and omits
`No files were changed.` Dry-run results retain that line. Cancellation and
redirected results continue to state that nothing was changed.

A first successful installation ends with these two text-only lines. Verified
no-ops and Configure results omit them, and JSON is unchanged:

```text
If your agent tool does not read AGENTS.md on its own, ask it to read AGENTS.md first.
Next: review the new files with git status and git diff, commit them, then give your agent a normal task.
```

In a terminal without `--automatic`: plan review at `minimal` on stderr, then
`Apply these changes? [y/N]`. When the plan replaces whole existing files, the
question reads `Apply these changes, including replacing 2 existing files? [y/N]`
with the actual count. Entries, section, settings, ownership record, Git-ignore
and frontmatter conversion changes do not change the question.
Configuration retains its bounded authority without requiring `--force`;
initial payload replacement still requires it. See
[04](../../../../../archived/cli-development/tasks/task30-g4/04-interaction-system.md).

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-completed).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-completed-with-warnings). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Install/__snapshots__/InstallBeforeOutputSnapshotTests/ChangedFrameworkFile/changed-framework-file.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Install/__snapshots__/InstallBeforeOutputSnapshotTests/RecoveryStoreUnavailable/recovery-store-unavailable.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Install/__snapshots__/InstallBeforeOutputSnapshotTests/InvalidInput/invalid-input.standard.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Install/__snapshots__/InstallBeforeOutputSnapshotTests/OccupiedGeneratedRegion/occupied-without-force.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-failed). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PartialWriteFailure/write-failed-partial.minimal.txt).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#install-cancelled). [Matching reviewed capture](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/Extension/Install/__snapshots__/ExtensionInstallBeforeOutputSnapshotTests/PackageInstallation_cancelled/cancelled.minimal.txt).

## Structured Output

### JSON data by level

`data.frontmatter` contains `form` as `root` or `scoped` at every detail level
when the form is resolved. It also contains `previousForm` when the form changed,
and `kept` at every detail level when Configure kept files in their previous
form. It is separate from `data.configuration`.

| Level    | `data`                                                                                                                                                           |
| -------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| minimal  | `{ mode, force, automatic, classification, footprint { files, directories, sections }, lockPath, [migrations], [frontmatter { form, [previousForm], [kept] }], [skippedPages { path, cause }] }` |
| standard | same                                                                                                                                                             |
| full     | + `source { inventoryFingerprint }`, per-effect `sourceAssetPath` in `effects`, `lifecycle { action, outcome }`, `verification`                                  |

`effects` lists every planned effect at every level (receipts are complete in
JSON). Internally, the migration collection is empty on a no-op. Public
schema-3 `data.migrations` is optional and omitted when there are no migration
rows, preserving existing no-op JSON snapshots. When rows exist, the array is
present at every detail level.

When concrete setup selection is resolved, optional `data.configuration`
contains `configure`, `preset`, and ordered `routes` rows with `id` and `action`.
It is present at every detail level for those requests and omitted for ordinary
requests with no setup selection. This is a result of the current request, not
persisted workspace mode state. Configuration effects use the existing complete
effect receipts, verification and recovery coordinates.

Each migration row has exactly these fields: `path`, `actions`, `fields`,
`derivation`, and `outcome`. All keys are present, and the `actions`,
`fields`, and `derivation` arrays are non-null. `path` is a canonical
workspace-relative path.
`actions` contains the applicable values from `metadata-completed`,
`entrypoint-created`, `entries-section-added`, `navigation-updated`, and
`content-preserved`. The last action identifies the user-owned overwrite
companion that preserves an existing category entrypoint's authored content.
`fields` lists only the metadata fields actually affected, such as `name`,
`description`, or `open-forge.description`. `derivation` is an array of
`{ field, source }` rows. Its source values are `existing-description`,
`existing-title`, `heading`, `relative-path`, `directory-name`, and
`required-tag`. `outcome` is `planned` or `applied`. A row reports
`applied` only after every effect it represents has verified. Unapplied or
failed rows remain `planned`, while the underlying effect outcomes remain
authoritative.

Migration rows are informational. They do not form warning or error findings
and do not change status.

## Semantic Results

### Effects wording

| Effect                               | `minimal`                                                                    | `standard` row                                                   |
| ------------------------------------ | ---------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| create directory                     | counted                                                                      | counted (`<N> directories created`)                              |
| create a primary-content file        | counted named installed content file. the lock file is named separately      | `<path>  created`                                                |
| create `AGENTS.md` or `CLAUDE.md`    | `Created AGENTS.md and CLAUDE.md with an Open Forge section.`                | `<file>  created with an Open Forge section`                     |
| append section to existing host file | `<file>   Open Forge section added; your content was kept`                   | same                                                             |
| replace existing file (`--force`)    | `<path>  replaced (your previous file is in the recovery bundle)`            | same                                                             |
| create lock                          | named in the applied count sentence; explicit state-file row in preview      | `.agents/open-forge.lock.json  created; records the files above` |
| planned (dry run)                    | `Would ...` forms of the above                                               | same                                                             |
| not started, unknown (partial)       | listed under the partial headline with `not started` / `final state unknown` | same                                                             |

### Migration wording

When text detail includes a migration row, a dry run reports it as
`Planned migration: <path> (<summary>).` A verified apply reports it as
`Migrated <path>: <summary>.` The summary names the affected fields or route
change. These informational lines do not change status or become findings.

### Counts and limitations

`filesCreated`, `directoriesCreated`, `sectionsAdded`, `filesReplaced`.
`filesCreated` counts named installed content files and excludes the generated
ownership control file and host regions. In the default layout, `directoriesCreated` counts only
directories strictly below `.agents`. The `.agents` container is still an
ordered filesystem effect but is excluded from that count. The lock file and
host regions remain separate populations.

### Next rules

Blocked occupied directs to an Install force preview. Managed divergence directs
to `open-forge update`. Partial or retained recovery directs to
`open-forge doctor` or `open-forge cleanup`.

Install retry commands come from typed request facts. They retain the explicitly
selected workspace with shell quoting, `--configure`, `--preset`, every
`--route`, `--main-root`, `--frontmatter`, `--force`, and relevant format, detail and finding
filter options. Only a missing-confirmation reason adds `--automatic`.
After setup is resolved, retries use the resolved preset, all Custom route
choices and the resolved frontmatter form. An Essentials force preview therefore
includes `--preset essentials --frontmatter root --force --dry-run` when Root
keys were selected. Cancellation before setup is resolved resumes the original
request without adding automatic mode. A cancelled
Configure wizard therefore suggests `open-forge install --configure`, plus any
explicit choices and workspace. Choices made only inside the cancelled wizard
are not added to the retry. Text and JSON share the same command value.

Completed results have no structured next action. First-install text adds the
task guidance above, while verified no-op and Configure results remain quiet.

## Errors And Boundaries

### Findings catalogue

| Code                                 | Severity | Family                       | Message                                                                                                                                                                                                                                                                                                                              | Next                                   |
| ------------------------------------ | -------- | ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------ | -------------------------------------- |
| install.invalid-input                | error    | invalid-input                |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.confirmation-required        | error    | confirmation-required        |                                                                                                                                                                                                                                                                                                                                      | `open-forge install --automatic`       |
| install.workspace-unavailable        | error    | workspace-unavailable        |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.workspace-unsafe             | error    | workspace-unsafe             | also `workspace-lock-unavailable` when the lock could not be acquired                                                                                                                                                                                                                                                                |                                        |
| install.managed-divergence           | error    | managed-divergence           | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Install/Shared/Wording/InstallWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`install.managed-divergence`). | `open-forge update`                    |
| install.target-occupied              | error    | target-occupied              | row `<path>` under the blocked headline                                                                                                                                                                                                                                                                                              | `open-forge install --force --dry-run` |
| install.ownership-conflict           | error    | ownership-conflict           |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.target-unsafe                | error    | target-unsafe                |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.generated-region-unsafe      | error    | generated-region-unsafe      |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.lifecycle-blocked            | error    | lifecycle-blocked            |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.recovery-conflict            | error    | recovery-conflict            |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.payload-unavailable          | warning  | payload-unavailable          |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.payload-invalid              | error    | payload-invalid              |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.lifecycle-unavailable        | warning  | lifecycle-unavailable        |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.projection-unavailable       | warning  | projection-unavailable       |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.recovery-unavailable         | warning  | recovery-unavailable         |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.recovery-artifact-retained   | warning  | recovery-artifact-retained   |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.write-failed                 | error    | write-failed                 |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.verification-failed          | error    | verification-failed          |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.lifecycle-publication-failed | error    | lifecycle-publication-failed |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.recovery-failed              | error    | recovery-failed              |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.operation-failed             | error    | operation-failed             |                                                                                                                                                                                                                                                                                                                                      |                                        |
| install.interrupted                  | error    | cancelled                    | [selection](../../../../../../../src/cli/rendering/OpenForge.Cli.Rendering/Presentation/Install/Shared/Wording/InstallWording.cs); [independent forms](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractMessageTemplates.json) (`install.interrupted`).        |                                        |

## Scenarios

### Catalogue situations

`fresh-directory`, `fresh-directory-dry-run`, `already-installed`,
`existing-agents-md`, `occupied-without-force`, `occupied-with-force`,
`changed-framework-file` (blocked, points at update), `confirmation-unavailable`,
`recovery-store-unavailable`, `write-failed-partial`, `cancelled`,
`invalid-input`. Each at all levels, text and JSON.

## Non-Goals And Architecture Boundary

Install doesn't reinstall, uninstall, delete retired content, restore defaults without
setup selection or reconcile managed changes beyond Configure's conversion.
It doesn't discover arbitrary files or providers, repair markers or replace
overwrite companions. Outside the planned adoption and managed regions, it
leaves user content alone. Configure reads conversion sources only for
eligible delivered targets covered by ownership.
It leaves the `extensions` section, package source and repository `.temp/` alone.
It creates no saved plan, session or journal.

If Install detects a supported formatter configuration, it can offer advice.
It doesn't guess at formatting, choose or run a formatter, change files or
permissions based on that advice or save formatter state.

The [CLI Architecture](../../architecture.md) defines filesystem identity,
diagnostics and shared implementation rules. See the technical designs for
[ownership and source alignment](../../technical-designs/lifecycle-provenance.md)
and [recovery and temporary files](../../technical-designs/mutation-and-recovery.md).

## Public Conformance

Future evidence must cover the [behavioral checks](behavior.md#behavioral-conformance),
including the pinned Skill Creator cases and the exact fixture hashes and commands
in the Task70 acceptance record. Gate 5 must also verify the architecture rules
and deterministic embedded inventory and hashes. The checks include all three
post-verification deletion outcomes and the exact prior bytes and source facts
in one verified immutable recovery ZIP. This contract doesn't report
implementation, test or shipping results.

### Public checks

- Check all [management states](#management-states), including `--automatic` without force.
- Check that initial adoption keeps native Skill behavior, metadata, unknown YAML,
  bodies, encoding, newlines, routes and ownership. Check category entrypoint
  preservation in overwrite companions, unowned native Skills in place and the
  force requirement for other payload collisions.
- Check that [migration rows](#json-data-by-level) and informational text agree
  with the verified changes and don't change status.
- Check the seven statuses, their precedence, human streams, one JSON result,
  bounded diagnostics and next action.

## Executable Wording References

CLI help syntax: [`install.help.syntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Install/InstallText.cs).

<!-- @OpenForgeTextRef install.help.syntax -->
