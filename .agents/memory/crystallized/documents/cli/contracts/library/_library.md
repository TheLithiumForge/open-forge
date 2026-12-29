---
open-forge:
  description: Route the accepted current Workspace Library list, inspect, attach, sync, and detach contracts
  responsibility: Provide Library group help, define the shared source-root boundary, and route child contracts without defining operation behavior
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Library, Workspace, CurrentTruth]
---

# library Command Group

The `library` command group manages local files that a workspace uses through relative file links.

For example, Attach registers a source folder and links its eligible files below
the destination. The destination defaults to the workspace root (`.`). The source
folder and the workspace keep separate identities.

## Command order

The bare group shows help without running a Library operation. These are the
only commands, in help order. There are no aliases.

1. `open-forge library list [global flags]`
2. `open-forge library inspect <library-id> [global flags]`
3. `open-forge library attach <library-id> <source-root> [--to <workspace-relative-directory>] [--git-ignore <true|false>] [--allow-path <path>...] [--dry-run] [--automatic] [global flags]`
4. `open-forge library sync <library-id> [--allow-path <path>...] [--dry-run] [--automatic] [global flags]`
5. `open-forge library detach <library-id> [--allow-path <path>...] [--dry-run] [--automatic] [global flags]`

## Child Contract Sets

- [`list/`](list/_list.md) reports bounded consumer-record and registered-link
  observations without a complete source inventory.
- [`inspect/`](inspect/_inspect.md) inventories one source root completely and
  compares its eligible projection with the exact registered paths and links.
- [`attach/`](attach/_attach.md) registers one contained source root and creates
  its declared projections under its own mutation contract.
- [`sync/`](sync/_sync.md) reconciles one registered library with a complete
  current source inventory under its own mutation contract.
- [`detach/`](detach/_detach.md) removes one registered library projection
  under its own mutation contract without touching its source.

## Shared Rules

Apply the [shared CLI rules](../_contracts.md#shared-rules) for inputs, layout, output and recovery.
The [Workspace Libraries design](../../technical-designs/workspace-libraries.md)
defines how the CLI implements these rules.

### Command contracts

The merged native CLI implements all five commands. The active Task records
implementation and executable evidence. The [command contracts](../../command-contract-set.md)
define the role of each Interface and Behavior.

List and Inspect are stateless and read-only. They never invoke another
command, follow destination links to read bytes or create a lock, recovery
state, cache, index, receipt or other persistent state. With unchanged workspace
and record bytes, ordering, findings and results are deterministic. Both
renderers keep workspace identity and selection and use the same result.
Full detail includes raw targets and bounded explanations.

### Library IDs

A Library ID names one registration in the selected workspace. Supply the
whole ID, with 1 to 128 characters matching `[a-z0-9]+(-[a-z0-9]+)*`.
Use lowercase ASCII letters and digits with a single hyphen between nonempty
segments. Matching is exact and case-sensitive. A missing, repeated or
malformed required ID is `invalid-input`.

The ID doesn't come from the source root. It can't stand for a route, a
source reference or an Extension `--source` value. An eligible primary-content
file gets its [automatic source ID](../shared/source-references/interface.md) from its destination. Keep that ID separate
from the Library ID.

For Sync and Detach, validate the exact command, one required ID, the global flags and terminal mode and the flags listed in [command order](#command-order). Never rescan raw arguments or infer the ID from a path, basename or route. Neither accepts a source-root operand, extra positional arguments, `--force`, `--yes`, `--apply`, a collection selector, remapping, globs, copy mode, a saved plan, partial selection or a generic mutation dispatcher.

### Library claims

Read only the `libraries` claims in `.agents/open-forge.lock.json` for
registration. The shared reader uses the fields it understands regardless of
schema version, member order or extra fields. Each claim needs a valid `id`,
portable `sourceRoot` and `destinationRoot`, eligible source-relative `paths`
and unambiguous destinations. It can also record `gitIgnore` intent. Sort IDs
and paths in ordinal order. Matching files, matching links and old Library or
lifecycle records confer no ownership. The commands never read, convert,
write or delete those old records.

A missing lock provides no claims. A lock that can't be read, including a
nonordinary file, is unavailable. A lock the reader can't decode is invalid.
Even if it decodes, the Library registrations can still fail validation.
None of these cases selects any registered paths. An `ownership-observation`
finding explains a missing or unavailable record where indicated below.
It grants no ownership or permission.

| Lock or registration                             | List                     | Inspect                  | Attach, Sync and Detach      |
| ------------------------------------------------ | ------------------------ | ------------------------ | ---------------------------- |
| Missing                                          | `completed`, observation | `completed`, observation | No existing claims           |
| Unavailable                                      | `incomplete`             | `completed`, observation | `blocked` before effects     |
| Invalid lock                                     | `incomplete`             | `incomplete`             | `blocked` before effects     |
| Decoded lock with unusable Library registrations | `incomplete`             | `incomplete`             | `incomplete` without effects |

Check the lock before interpreting its Library registrations. For example,
Sync blocks an unreadable lock before checking for an ownership observation.
With a missing lock, Sync reports the observation and finishes without effects.
If the lock decodes but the Library registrations are malformed, Sync returns
`incomplete` without applying the plan.

List gives no counts for an unreadable or invalid record. With a missing
lock its counts are zero and the ownership observation explains why. Inspect
reports zero counts whenever it can't select a registration. A zero count
alone doesn't prove that the record is empty.
Neither command rebuilds the lock. For a valid record, an unknown ID is
`invalid-input` for Inspect and Sync. Attach requires a new ID. Detach records the removal even without a registration.

### Workspace layout

Keep Library registrations, roots and suffixes literal. They aren't package
coordinates. Use the observed [workspace layout](../../shared-operation-contract.md#workspace-layout)
for content identity and limits, existing navigation and implicit destination
permission. Paths and transcripts using `.agents` for content show the default
layout. Before grants or effects, Attach, Sync and Detach check that layout
again under the workspace lease.

### Source Root

These rules apply to List, Inspect, Attach and Sync. [Detach](detach/behavior.md)
does not require the source root to exist.

The source root is a non-empty canonical portable workspace-relative directory,
strictly contained by the selected workspace lexically and physically. It has
no absolute, empty, backslash, `.` or `..` segment and no portable alias. Every
ancestor and the selected root must be a real ordinary directory, without
symlink, junction or reparse ancestry. No specially named child is required.
The selected directory itself scopes the recursively discovered eligible files.

An absent or non-directory source root is `invalid-input` for Attach. For an existing
registration, unavailable or missing source facts make Inspect or Sync
`incomplete`. A readable non-directory root is `invalid-input` for List and Inspect
and `incomplete` for Sync. Unsafe containment,
linked ancestry or ambiguous identity is `blocked`. List reports only bounded
root availability and does not enumerate descendants. An incomplete source is
never an empty source inventory.

The consumer workspace and its existing ordinary `.agents` control directory
remain consumer-owned. These operations do not create or replace either root.
The destination root may be an ancestor of a contained source root, including
`.`. Actual destination leaves and every mutation target must remain outside
all selected and registered source trees. This per-leaf check preserves source
contents without forbidding workspace-root projection.

### Source inventory

Inspect, Attach and Sync recursively enumerate the real [source root](#source-root).
Record each eligible ordinary file by its portable path relative to that root.
The tree can lack both `.agents` and `content`. An empty inventory is complete
only after the command safely checks the entire eligible tree.

Apply the source classification and protected-control rules before remapping.
Exclude Git metadata at any depth, known manager controls, symlinks, junctions,
reparse points and special entries. Check excluded entries without following
them. Don't descend into excluded metadata or linked directories. Identify
Loader, entrypoint and overwrite controls at their original `.agents` paths.
Remapping can't make them eligible. External `_name.md`, `*.overwrite.md` and
README files are ordinary opaque content.

An inaccessible directory, failed enumeration, unavailable eligible file or
unsafe required path prevents a complete inventory. Keep safe partial facts as
evidence only. They never justify retiring links. Only eligible file membership
and physical path facts feed the mapping plan. Library commands never copy,
move, rewrite or delete source bytes.

### Destination mapping

For each source-relative path `p`, the source is `sourceRoot/p`. If
`destinationRoot` is `.`, the destination is `p`. Otherwise it's
`destinationRoot/p`. Derive the expected relative file-link target from the
actual destination parent to that source. A root-level file uses the workspace
root as its parent. This calculation needs no source access.

For Attach, Sync and Detach, check each destination separately from source
eligibility. Check both portable identity and physical containment. Protect Git
metadata, Framework and manager controls, the selected layout's Loader,
entrypoints and overwrite controls, settings, ownership files, recovery and
temporary storage and all selected or registered Library source trees.
A directory grant can't override those checks. Different paths and Libraries
can share real directories but never a destination leaf. Framework or Extension
ownership of the leaf blocks the mapping. Never adopt an unregistered link,
even one with the expected target.

Existing destination parents must be ordinary directories with no linked or
reparse ancestry. Attach and Sync plan each required missing parent separately,
including first-level directories. They create individual relative file
symlinks. They never claim directories, link whole directories, fall back to
copies or change local siblings.

### Generated navigation

Only mapped primary-content files can change an existing route's generated
`Entries` under the [Index contract](../index-candidate/behavior.md).
Attach, Sync and Detach need an existing route chain, entrypoint, heading and
bounded region. They can update that region even in a Framework or Extension
file without claiming the file. Keep authored bytes before and after it intact.
The lines give navigation only. They establish neither ownership nor inventory.

If no existing route exposes a changed path, skip navigation. Never project a
source entrypoint, create a route, route parent, entrypoint or missing region, or
rewrite the Loader. External Markdown stays opaque. Check the affected host and
region again under the lease.

### Removal settings

Attach and Sync check the [removal settings](../remove/interface.md#keep-removed-and-restore)
for the Library ID and each destination. An excluded ID blocks the command.
File, directory and category exclusions omit links, generated changes and new
claims. Keep excluded bytes and existing claims. If a required ancestor is
missing and excluded, stop instead of recreating it. To restore content, clear
every relevant exclusion first. Recheck the exact settings under the lease.

### Destination permission

Attach, Sync and Detach use [Workspace Permissions](../shared/workspace-permissions/interface.md)
for the destinations in each Interface. A recorded link still needs current
permission. Grants apply to destinations across Extensions and Libraries.
They don't bind a source or ID. Missing settings provide no exclusions or
external grants. Because these operations must check exclusions, invalid or
unavailable settings block planning even for implicitly allowed paths.

For Attach and Sync, propose each uncovered live file's immediate parent
directory, including future descendants. Use an exact file grant at the
workspace root and for retirement-only paths. Detach proposes only exact
files. A required ordinary `.gitignore` change also needs its exact file grant.
You can supply it with `--allow-path .gitignore`. Ignore intent grants nothing.

Finish structural preflight, including ownership, mappings and applicable
source checks, before asking for permission. After safe planning, include any explicit
`--allow-path` grants when checking permission. If that explicit edit is refused,
report it and stop before content changes. Save approved changes before
content effects under the lease. Apply the shared [approval and
receipt rules](../shared/workspace-permissions/behavior.md). JSON, redirected,
automatic and dry-run requests never prompt. Only repeatable `--allow-path`
can save grants without interaction. Keep the checked required and missing
files and the proposed and approved scopes fixed. In the typed result,
`permissions` follows `plan` and precedes `application`.

Use the command's `library-attach.`, `library-sync.` or `library-detach.` prefix
with `permission-required`, `permission-declined`, `permission-invalid`,
`permission-unavailable`, `permission-changed` or `permission-write-failed`.
Missing permission gives `blocked`. A declined prompt or an interruption gives
`cancelled`. Each stops the whole request before content effects. Changed
settings under the lease invalidate approval and block application without
merging grants. If a permission write fails, return
`failed` with the actual receipt. Never start content effects after an
unverified write. Later failure keeps the verified grant and receipt.

`--automatic` skips the final plan confirmation, but it never grants permission. Without it, keep permission approval and final plan confirmation separate. The [permission prompt](../shared/workspace-permissions/interface.md) starts on `Allow once` in key mode.

### Preview and application

Attach, Sync and Detach use the same immutable request, current facts,
ordered plan and effect-free preflight for preview and application.
For unchanged inputs and workspace bytes, the facts, plan, record bytes
and result are deterministic. Resolve every target's expected state and
verification condition. Check containment, parents, leaf identities, duplicate
logical targets, prospective physical aliases, generated regions, the intended
lock and cancellation. Only declared effects on checked paths can enter the plan.

`--dry-run` is the only preview spelling. It reports the entire plan, including planned paths, generated changes,
record changes, retained destinations and blockers. It stops before taking a
lease or probing recovery capability. It writes no workspace or application
data and grants no later approval. Planned changes alone cause no warning.

For an effectful application, finish preflight before taking one workspace
lease. Hold it through verification and publication. Under the lease compare
the workspace, settings bytes or absence, ownership, all volatile plan facts,
destinations, parents, expected targets, generated regions and cancellation.
For Attach and Sync, recheck the source roots and complete inventory too.
Immediately before each effect, check the final component without following
links and compare its expected state again.

### Lock publication

For Attach, Sync and Detach, the record effect and publication fields describe
the only generated state write, `.agents/open-forge.lock.json`. Keep unrelated
ownership sections and surviving claims, including ignore intent. The sorted
Library record stores no target text, source bytes, comparison hashes, absolute
paths, timestamps, Git revision, index or status, dependencies, collections,
per-file remapping, globs, exclusions or source permissions.

Verify each applicable step before starting the next one.

1. Create or replace settings for approved grants and any removal exclusion.
2. Create required ordinary directories, then apply the planned link effects.
   Check each new directory and each link's type and exact target without
   following it. Confirm absence after deletion.
3. Apply permitted navigation changes and verify the bounded bytes.
4. Apply any ordinary ignore-file change and verify it.
5. Publish the planned lock last. Verify its exact bytes, fields, sorted IDs
   and complete sorted paths. A lock write can't approve a link retroactively.

Check that source paths and bytes are unchanged. A successful application
requires verification of every planned effect, including lock publication.
A successful preview requires a complete checked plan. Each operation forms
one typed result for both renderers.

### Library recovery

Before the first effect, prepare and verify one bundle under the
[Mutation and Recovery design](../../technical-designs/mutation-and-recovery.md).
An effect-free plan has no bundle. Protect the exact prior lock, settings
and affected ignore-file bytes or their absence. Distinguish ordinary file
`Create` and `Replace` from relative file-link `Create` and `Delete`.
Keep exact raw relative targets. Never store, open, follow, restore or delete
source bytes in recovery.

Without following links, recovery can remove a created link only if it's still
that exact link. It can recreate a deleted link only at a safely missing
destination with the same recorded target, even if dangling. Library Repair
never applies the permission entry. Recovery checks current grants without
restoring or widening them.

If application, verification, cancellation or publication stops the operation,
start no further effects. Never roll back, compensate or run recovery
automatically. Keep verified effects and report exact residual paths and
recovery evidence. If publication didn't verify, keep the prior record as the
last verified state. Unknown post-effect state is `failed`. A bundle kept
because cleanup failed gives the shared `completed-with-warnings` result.
A new invocation plans from current facts.

### Conformance

Each Interface defines exactly three public EndToEnd journeys. Lower-tier
tests can cover additional branches without adding public journeys. Attach tests
can inject failures through the accepted test facilities and check exact
filesystem identities. For Attach, Sync and Detach, test the shared requirements at the lowest tier that
checks them directly.

- Check identical preview and application plans, complete preflight and no
  preview lease or recovery probe.
- Check one lease, revalidation, immediate no-follow checks, typed recovery,
  verified effects, final lock publication, residual state and no automatic
  rollback.
- Check generated regions, intact authored bytes and no route creation or
  Loader rewrite. For Sync and Detach, also check the link-aware guards for
  Route Update, Index, Route Move and Route Remove before dogfooding.

### Ignore results

For Attach, Sync and Detach, include `counts.gitIgnoreFilesUpdated` only
when the plan changes the ordinary ignore file. Preview counts the planned
update. Application counts verified updates, including zero if the write
didn't verify.

If application fails or is cancelled with retained or unknown ignore-file
progress, use the whole plan and verified receipts for both headline and
finding. Report the file outcome in its effect row, including unknown progress.
Zero link changes or zero verified effects don't establish that nothing changed.

### Reported targets

List and Inspect show `expectedTarget` with portable `/` separators. They keep the raw on-disk target in `observedTarget`, including platform separators.

For links that Attach, Sync or Detach create or remove, `target` uses the portable mapping with `/`. At full detail, keep the raw identity with its platform separators in `expectedStates[].target` for Attach and Sync and `expectedStates[].rawRelativeTarget` for Detach.

### Windows links

List, Inspect, Sync and Detach ignore separator differences when comparing supported relative targets. Deletion and recovery still use the exact raw target observed on disk.

For Inspect and Sync on Windows, a matching raw target containing `/` is unreadable. Keep the raw
target as evidence and explain the problem. Give the exact Detach and Attach
commands for the same workspace, ID, source, destination and Git-ignore choice.
Between those commands, tell the reader to clear the ID Detach saved in
`removedLibraries` in workspace settings.

### Lock contention

If another process holds the workspace lock when Attach, Sync or Detach has
changes to apply, the command returns `blocked` with exit 5 and its
`lock-unavailable` finding. It changes nothing. Dry runs and runs with nothing
to change don't take the lock.

## Axioms

- inherited - No local axioms; loaded ancestor entrypoints remain active.

## Entries

- [Route the public attach contract for registering one contained Workspace Library and projecting its complete eligible inventory](attach/_attach.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Attach #Mutation #Recovery #Safety #CurrentTruth
- [Route the public detach contract for removing one complete registered Workspace Library projection without touching its source](detach/_detach.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Detach #Mutation #Recovery #Safety #CurrentTruth
- [Route the accepted read-only Library inspect contracts for one exact library ID](inspect/_inspect.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Inspect #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the accepted read-only Library list contracts for bounded record and registered-link observations](list/_list.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #List #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the public sync contract for reconciling one registered Workspace Library with its complete current inventory](sync/_sync.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Library #Sync #Mutation #Recovery #Safety #CurrentTruth
