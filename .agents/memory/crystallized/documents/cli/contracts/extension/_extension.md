---
open-forge:
  description: Route the accepted current Extension list, inspect, create, install, update, and remove contracts
  responsibility: Provide Extension group help and route child contract sets without defining lifecycle behavior
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Lifecycle, CurrentTruth]
---

# extension Command Group

The `extension` command group lets you compare available packages with installed ones and manage their files.

For example, `extension inspect` compares one package without changing it.
To reconcile the installed package with its source, use `extension update`.

The bare group shows help in the order below. It runs no wizard or package
operation. Each command has an Interface and a Behavior. The group has no
local Technical Design.

## Child Contract Sets

- [`list/`](list/_list.md) reports separate Installed and Available sections.
- [`inspect/`](inspect/_inspect.md) reports package-specific installed,
  available, and package facts.
- [`create/`](create/_create.md) creates a local catalogue scaffold.
- [`install/`](install/_install.md) establishes managed ownership for selected
  absent packages or verifies an exact managed no-op.
- [`update/`](update/_update.md) reconciles trusted managed package identities.
- [`remove/`](remove/_remove.md) releases selected ownership and performs only
  bounded safe cleanup.

## Shared Rules

Apply the [shared CLI rules](../_contracts.md#shared-rules) for inputs, layout, output and recovery.
The [implementation requirements](../_contracts.md#implementation-evidence)
cover Gate 5 and the embedded inventory.

### Shared Lifecycle Boundary

List and Inspect are read-only. Create only writes a catalogue scaffold and
needs neither a workspace lease nor a recovery bundle. Install and Update
each use one source, dependency closure, route projection and ownership plan.
Remove checks current ownership and routes without needing package source
bytes. Missing or unusable claims never justify deleting a file.

Installed files follow the rules of their destination routes. Package metadata
and ownership receipts don't give Framework rules any extra effect. Keep
authored settings separate from generated receipts.

### Package Layout

The replacement CLI reads, creates, inventories and embeds `content/` only.
Each file below it retains its workspace-relative destination. First-party folders, embedded asset keys, scaffolds, help and examples use
this same layout. Do not add old-folder detection,
diagnostics, aliases or migration. A package without `content/` and without dependencies is reported by
Extension Install as `completed-with-warnings`: `Nothing was installed from
<extension-source>: the package has no content directory.` The report also says
`Package files belong under <extension-source>/content/.agents/.` and does not
write package files.

Keep JSON members such as `payload` or `payloadTargets`,
internal payload concepts and stable effect tags unchanged. Those describe contributed
data. Path values in them use `content/` when they
identify source files. Manifest and lifecycle schemas stay unchanged. Installed
ownership identifies destinations and does not depend on the package folder.
The retired MVP implementation remains in Git history and is not
a second supported source format for the replacement CLI.

### Package Sources

List, Inspect, Install and Update use the current directory or the exact
`--workspace` directory. They never search for another workspace. Installed
facts come from the workspace. Available packages come from the embedded
catalogue unless you pass one `--source <path>`.

An explicit source is the only source, even if it's missing, malformed or
unreadable. Use its structure to identify one package or catalogue. Before
reading it, check that the source and workspace are separate both by path and
on disk. Overlap, aliases and containment in either direction stop the request.
List, Inspect and Update return `blocked`. Install returns `invalid-input`.
The source is read-only. Never search the network, a registry, a cache or nearby
folders, expand globs, guess by name or fall back to the embedded catalogue.

### Dependency Selection

Install and Update accept exact stable IDs or `--all`. The two choices conflict.
If you give neither and the source contains exactly one fully validated package,
use its valid manifest ID in human, automatic and other non-interactive runs.
Never infer an ID from a folder or treat `--automatic` as `--all`.
Each command defines which packages `--all` selects.

Resolve dependencies offline by exact stable ID within that source. For an
exact package, its containing directory can provide dependencies only if it's
a valid catalogue. Otherwise Install treats that dependency request as
invalid or blocked. Versions describe packages and never choose a source or
negotiate compatibility. Follow every dependency, count each package once
and plan dependencies before dependents. Before planning effects, reject missing dependencies, unknown or
duplicate active IDs, duplicate dependency declarations, invalid manifests,
cycles, unsafe paths, conflicting source identities, incompatible intended
content and incomplete dependencies.

### Package Destinations

Examples with `.agents` as the context folder use the default layout.
Package paths stay relative to the package. For installed files, use the
[workspace layout](../../shared-operation-contract.md#workspace-layout).
List and Inspect use the observed layout for installed dependencies, path
comparisons and fingerprints. They keep the installed `TargetPath` separate
from the package `Path`.

Install, Update and Remove map destinations before checking exclusions,
permissions, collisions, rendering or ownership. Keep native Skills and
controls in `.agents`. Apply permissions and ownership checks at the installed
destination. Record actual `TargetPath` values and keep recorded
retired paths literal. Recheck the layout under the workspace lease.

### Consumer Permissions

Install, Update and Remove need the saved exclusions before they can ask for
permission. Missing settings mean no saved exclusions or external grants.
Invalid or unavailable settings stop planning before approval, even if all
destinations are implicit. Use the [Workspace Permissions Interface](../shared/workspace-permissions/interface.md)
for implicit paths, the repeatable `--allow-path <path>` option and approval choices.

| Command | External paths that need permission                                                               |
| ------- | ------------------------------------------------------------------------------------------------- |
| Install | Every target of the selected packages and all their dependencies                                  |
| Update  | Every intended and previously owned target in the selected plan, including retired and kept paths |
| Remove  | Every selected owned path, including files kept for shared owners, from trusted receipts alone    |

Leave unrelated installed packages out. A revoked grant stops the whole
operation, including ownership release, until you approve the exact paths
again. Selection, force and prune questions are separate. None grants
permission.

After safe planning, apply any explicit grant before checking permissions.
If the edit fails, report it and stop before content changes. The edit remains
if later content work fails. After safe
preflight, ask an eligible human once for all missing grants. JSON, automatic,
redirected and dry-run requests never ask. An explicit grant persists even in
non-interactive runs. Dry runs write nothing. Follow [Workspace Permissions Behavior](../shared/workspace-permissions/behavior.md)
for settings checks, recovery and the order of writes. With `Allow once`,
Remove still saves its exclusion. Restoring settings is manual. Repair never restores a grant automatically.

### Permission Findings

For Install, Update and Remove, put the shared `permissions` members in order
immediately before `lifecycle`. Show the same facts before lifecycle publication
in human output. Use `extension-install.`, `extension-update.` or
`extension-remove.` respectively. Put these findings in order immediately
before the general target-safety findings.

| Suffix                    | Status       |
| ------------------------- | ------------ |
| `permission-required`     | `blocked`    |
| `permission-declined`     | `blocked`    |
| `permissions-invalid`     | `blocked`    |
| `permissions-unavailable` | `incomplete` |
| `permissions-changed`     | `blocked`    |
| `permission-write-failed` | `failed`     |

A failed or unknown permission effect gives `failed`. Caller cancellation
before an effect gives `cancelled`. For missing grants, suggest an interactive
retry or editing the exact entries shown. For invalid storage, direct the
caller to check and correct the settings file.

### Ownership Receipts

Only the generated `.agents/open-forge.lock.json` records ownership. Extension
receipts record stable package IDs, descriptive versions and sources,
dependencies, whole-file paths and regions. Read supported fields even when
the schema version is unknown. Never infer ownership from matching files or
source data. Receipts store no content baseline, fingerprint policy or
workspace binding. Membership alone says nothing about content integrity.
Never read, migrate, change or delete old state files.

For Install and Update, a missing lock means no claims and an empty sharing
policy. Malformed or unreadable ownership gives no claims. Duplicate IDs give a
`lifecycle-observation` finding without inferring partial ownership or file effects.
Its severity is `info` for Install and `warning` for Update. Install handles uninterpretable
Library mappings the same way. If the existing lock or its sharing policy is invalid or unreadable,
stop shared-navigation planning before effects, even for a dry run. Remove has stricter
[ownership requirements](remove/interface.md#required-workspace-facts-and-source-independence).

Publish ownership after verifying the effects. If the lock already holds the
intended bytes, write nothing and report action `preserve` and outcome
`already-current`. Otherwise rewrite the whole lock as deterministic
UTF-8. Keep unselected Extension receipts, Framework and Library sections. Install
and Update also keep existing region receipts. Report the one lock write
through the existing lifecycle outcome. For a planned write, report the
actual verified receipt. For a skipped write, report action `none` and outcome
`not-requested` without implying verification.

### Target Safety

Install and Update need an existing ordinary main-root directory inside the
workspace before planning. List and Create need no such anchor. Stored Framework versions,
inventories and hashes don't decide this check. Check all affected authored hosts, physical paths, routes, generated
sections, ownership and the sections that must stay unchanged.

For Install and Update, use portable workspace-relative file paths. Reject linked ancestors, collisions,
repository metadata, recovery and temporary files, workspace overwrite
companions, Framework root or provider blocks and other managers' paths.
Package targets can't be `.agents/open-forge.json`,
`.agents/open-forge.lock.json`, `.agents/open-forge.lock` or their descendants.

For Install, Update and Remove, map Library paths under their recorded
`destinationRoot` before comparing destinations. A Library claim or a real
relative projection link protects the destination in every mode. Never adopt,
change or delete it. Check the final component without following links.
A link or reparse point blocks ordinary `Create`, `Replace`, `Delete` and
`ReplaceGeneratedRegion` effects independently of the Library record or its
readability. Never reinterpret that record or run a Library operation.

### Content Comparison

Install and Update compare current content with the selected source during
this run. For supported, parseable files, use the syntax tree to compute
`open-forge-markdown-v1` fingerprints.
Keep Unicode, text, headings, tags, links and destinations, marker meaning,
inline and code-block content and significant whitespace. Ignore only line
endings, formatting that the parser identifies as insignificant and generated
`Entries` interiors. For unsupported, binary or unparseable files, use exact
bytes and infer no semantic match.

Two declared owners can share a physical path only with equal semantic
fingerprints and compatible path, route and metadata facts. Formatting alone
causes neither divergence nor a conflict. Different intended content conflicts.
Equality never adopts an unowned file. Compute both fingerprints during the
operation and save neither. Read exact current bytes afresh for planning,
diffs, expected-state checks, writes, deletions, verification and recovery.
The CLI can detect formatting differences and give advice. It never chooses
or runs a formatter, rewrites files for formatting or saves formatter state.

### Generated Navigation

Install, Update and Remove use [Index](../index-candidate/behavior.md) to
compute affected `Entries` from the planned authored files and metadata.
Generated interiors are derived navigation. Packages don't own them.
Keep valid headings and outside bytes. A missing, duplicate or malformed
required top-level `## Entries` section blocks the plan. Force and prune can't repair it.
Install and Update include generated changes in the same dependency-first
plan without running a separate Index command. Each defines when it can
skip an unrelated host with readable but invalid metadata.

### Lifecycle Recovery

Install, Update and Remove use the [recovery and cleanup rules](../../shared-operation-contract.md#recovery-and-cleanup-boundaries)
and the [lock and bundle design](../../technical-designs/mutation-and-recovery.md).
Hold the workspace lease before effects. If any required check fails,
apply none of the plan. Dry-run uses the same request, facts, intended state,
plan, preflight and
pre-effect status. It writes nothing, including no lock, recovery bundle or
temporary file, and can't claim application verification. It can't report an
apply-time failure or cancellation. Planning and read failures and earlier
cancellation keep their own results.

Before the first effect, finish all required preparation in the workspace
store. There is no fallback location. Unavailable storage gives `incomplete`
before any effect. Each `Replace`, `ReplaceGeneratedRegion` and `Delete` of an
existing target needs exactly one matching verified entry. A permission-file
creation needs one for prior absence, even without another covered change.
Ordinary content creation and no-ops have no entry, and an operation with only
those creates no bundle. Apply one final effect per target.
On a handled application, verification or publication failure or cancellation,
stop new effects and report the actual residual draft or final path. Never
restore, reverse or compensate for an earlier effect.

Bundles and drafts from earlier runs follow [Recovery History In Writing Commands](../../shared-operation-contract.md#recovery-history-in-writing-commands).
Verified bundles from earlier runs can stay next to the current operation's
bundle and don't invalidate it. They never supply current target state or
ownership.

After verification, Install follows the shared deletion rules. Update and
Remove instead verify and keep their prepared bundle for review. Report its
exact path. Keeping it is normal completion. Recovery assumes a stable
workspace and cooperating clients. It adds no special platform permissions,
encryption, custom archive parser, reflection, native dependency or package.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Route the accepted local Extension catalogue-scaffold creation contracts](create/_create.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Create #Catalogue #Mutation #CurrentTruth
- [Route the accepted read-only Extension inspect contracts for one stable package identity](inspect/_inspect.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Inspect #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the accepted Extension management-establishment and exact-no-op install contracts](install/_install.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Install #Lifecycle #Ownership #CurrentTruth
- [Route the accepted read-only Extension list contracts for Installed and Available package facts](list/_list.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #List #Interface #Behavior #ReadOnly #CurrentTruth
- [Route the accepted Extension ownership-release and bounded removal contracts](remove/_remove.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Remove #Ownership #CurrentTruth
- [Route the accepted Extension trusted-managed update contracts for force replacement, prune, and automatic safe reconciliation](update/_update.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Extension #Update #Lifecycle #Ownership #CurrentTruth
