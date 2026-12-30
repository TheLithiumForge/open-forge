---
open-forge:
  description: Routing-only group entrypoint for the `route` command family
  responsibility: Route group help and child command scopes without defining command contracts
  tags: [Memory, Crystallized, CLI, Release, Command, Route, Contract, CurrentTruth]
---

# route Command Group

The `route` command group lets you look up sources and maintain how the workspace loads them.

For example, `route inspect` explains where one source belongs. To change its
metadata, use `route update`. The [CLI Development records](../../../../../working/cli-development/_cli-development.md)
track implementation and test results for the merged native CLI. It implements Create, Init, Inspect, List, Move, Remove and Update.
The maintainer's Route Include decision sets the scope for Include and Exclude.

## Routing And Help

The group itself shows help and runs no operation. It lists `inspect`, `list`,
`init`, `create`, `update`, `include`, `exclude`, `move` and `remove`.
Include and Exclude reuse content in place. Move takes an eligible unmanaged
leaf or category. Remove also accepts Framework and Extension content and saves
exclusions.

Each child has its own Interface and Behavior. Generated `Entries` provide
navigation only. Only Update needs a [local design](update/technical-design.md)
for its attached empty value.

## Shared Rules

Apply the [shared CLI rules](../_contracts.md#shared-rules) for inputs, layout, output and recovery.
All six global flags apply. Use the current directory or the exact `--workspace <path>`. Never search parent directories, substitute a Git root or infer the workspace from an operand or a nearby `.agents` folder. Never use a workspace marker to select another directory. Help and version stop before workspace work.

### Recovery and retries

Create, Init, Update, Move and Remove follow the [shared recovery rules](../../shared-operation-contract.md#recovery-and-cleanup-boundaries). These commands check workspace files without checking or reporting repository changes. Move and Remove use Git only to choose which references to scan.

For these five commands, only `Replace`, `ReplaceGeneratedRegion` and `Delete` need recovery entries. Remove also covers its planned [settings and ownership changes](remove/behavior.md#ownership-inventory). A verified no-op has no affected path. If every effect creates a file or directory or makes no change, skip the bundle. Otherwise, prepare exactly one immutable ZIP for the whole operation only in `.open-forge-state/recovery/v1/<workspace key>/` before the first effect. If required storage is unavailable, return `incomplete` before writing. A missing, unknown, malformed, mismatched or colliding preparation for this operation blocks application.

The [mutation and recovery design](../../technical-designs/mutation-and-recovery.md) defines the workspace lock, ZIP manifest and payloads, draft and final checks and the matching `RecoveryBundlePreparation` that `FileChangeApplier` requires for each existing target. Apply one final effect per target. Keep unexpected concurrent edits and report them as residual state.

For every Route command that writes, including Include and Exclude, earlier recovery bundles and drafts follow [Recovery History In Writing Commands](../../shared-operation-contract.md#recovery-history-in-writing-commands).

For Create, Init, Move and Update, a `recovery-conflict` finding puts the exact recovery candidate path the command found in both the file subject's `path` and the message. The requested route stays the command subject. Both the finding and the report give `open-forge cleanup --dry-run` as the next action. The exact reason is `Review the recovery file and preview what cleanup would remove before deleting anything.` This preview doesn't change which bundles qualify for recovery.

Follow the [shared retry rules](../../shared-operation-contract.md#repetition-results-and-streams) for operands, flags, workspace, quoting and confirmation. For Create, Move, Remove and Update, if you cancel an ambiguous source choice, the retry keeps the original reference so it asks again. Quote parent route paths when needed.

For Create and Init, test workspace-local bundle storage, semantic verification of the final ZIP, collisions, the typed outcome of deletion after verification and Cleanup of the exact named artifact under the lease.

### Generated navigation

For Create, Init and Update, derive each affected `Entries` body from the intended workspace before writing. Apply the complete [Index rules](../index-candidate/interface.md) for projection, ordering, region limits, verification and recovery. Keep these effects in the same plan, preview, application and result. Never start a hidden `index` process.

Add a missing `Entries` section to an affected catalogue. A direct child whose metadata can't be read, or that isn't UTF-8 text, keeps the row it has and never stops the command.

### Metadata flags

Create, generic Init and Update accept `--tag Memory`, `--tag=Memory` and `--tag:Memory` with the same meaning. Keep repeated tags in argument order. Use the [tag syntax](../../../framework/markdown/syntax.md) without the `#` prefix. Reject an empty tag, an exact duplicate or an empty set supplied as tags.

If supplied, `--description` must contain a non-whitespace character. Reject a whitespace-only `--responsibility`. An exact empty value (`--responsibility ""`) omits that field on creation and removes it on Update.

For each `--apply-to` occurrence, parse the expression once during binding. Validate and normalize the atomic patterns. Pass them to planning without splitting them again. Create and Init sort and deduplicate by ordinal comparison. Update removes ordinal duplicates in first-seen order. No command-specific value overrides another.

### Applicability errors

For Create, Init and Update, a pattern with an empty path segment such as `docs/` or `src//file.cs` is invalid input. The cause reads `--apply-to <glob> must contain a non-empty pattern with no empty path segments. Use docs/** to match files under docs/.` Other invalid patterns keep their own causes. The finding code stays the same.

### Final file checks

For Update, Move and Remove, you can see the result of checking the last component of each affected file path without following it. In both preview and application, a link, reparse point or special file there returns `blocked` for target safety, names the affected path and prevents all effects. These files are managed separately. This includes a relative file link that matches a Workspace Library projection exactly. A missing, malformed, stale or unreadable Library record doesn't permit changes through the link. The [operation flow](../../shared-operation-contract.md#typed-operation-flow) defines when to repeat the check and how to handle directory links in the path.

### Move and Remove

Move and Remove each take one [source reference](../shared/source-references/interface.md). The prefixes `.agents/` and `./` request exact paths. All other values are automatic source IDs. Never guess from rank, basename or route proximity. In JSON and other non-interactive use, an ID collision returns `blocked` with every candidate path and no selection. The message names the paths at every detail level, and `candidates` lists them at `full`. An exact path can identify the physical source. It can't resolve ambiguity in the route, overwrite pair or category inventory.

Keep the requested form, resolved automatic ID and canonical workspace-relative path. If the reference names an overwrite, resolve it to its base only for a complete, unambiguous pair. Apply [route sharing](../../shared-operation-contract.md#route-sharing) without relaxing ownership, topology or safety checks. A trusted sharing policy can omit a source from generated Entries while keeping it locally available by its complete filesystem route identity. Refuse unexposed public leaves.

After resolving the identity, classify the subject exactly once. A leaf is one ordinary routed Markdown base source, including its valid adjacent overwrite companion, if present. A category is one recognized entrypoint and its complete physical folder tree. Select the entrypoint itself. A directory alone doesn't select it. A compatibility entrypoint requires an unambiguous route.

A native source, non-Markdown resource, Loader, main root, workspace root, unsupported source, orphan overwrite or ambiguous pair can't be a subject. Generated entries, tags, suggestive filenames, route proximity and recommendations don't establish identity or ownership. A Loader-exposed category can qualify. Include the affected Loader navigation in the same plan.

Only `--dry-run` selects preview. Repetition sets the same Boolean once and grants no extra consent or recovery or write permissions. It doesn't select a subject or change the operation. No command-specific input overrides another. Before resolving the source, apply the [global flag rules](../shared/global-flags/behavior.md) and stop on invalid input.

### Leaf checks

Before Move or Remove plans a change, check the requested and resolved source identity, base path and any valid overwrite. Confirm the ordinary routed Markdown kind, exposing parent, route identity and compatibility form. An entrypoint selects only a category.

Before physical resolution, check the last component of the source, its overwrite and every intended effect target without following it. Check lexical and physical containment and exact physical identity. Collect the complete ownership inventory, reference coverage, expected bytes, generated region limits, recovery readiness and every expected state that can change.

### Category inventory

For Move and Remove, use the root entrypoint as the category identity. Check the entire physical tree recursively, regardless of generated entries or file extensions. Include the root entrypoint and its overwrite, every descendant entrypoint, routed or unrouted Markdown file, overwrite companion, native or binary resource, support file and every other regular file and directory. Treat nested entrypoints as part of this one operation.

For each item, collect the leaf facts, its full path and path relative to the category root, its source or resource kind, logical identity and one stable physical identity without unsafe aliases. Check lexical and physical containment, ownership, lifecycle, collisions and recovery. Each planned effect needs expected-state and recovery evidence.

If any item is missing, malformed, conflicting, stale, unreadable, externally resolving, ambiguous, incomplete or unsafe, stop the whole category plan. Check the last component of each path without following it. A contained link, reparse point, special file or other item that isn't a regular file or directory blocks the plan. Never skip an item, flatten or reorder the tree or run a batch of independent leaf commands.

Combine compatible changes to one physical path. Each subject has one complete plan with one preflight, one application result, one verification and one recovery step for preparing and keeping the bundle for all covered effects. An invalid, blocked, incomplete, conflicting or unsafe required fact prevents every effect.

### Reference coverage

Move and Remove scan the supported Markdown catalogue once across the selected workspace, inside and outside both primary content locations. Read every applicable base and overwrite layer, including unrouted files and files outside the selected category. Git exclusions apply only to this scan. They never narrow the category inventory.

In a Git work tree, leave files ignored by Git's standard rules unchanged. Prune ignored directories before link checks or content reads. Still cover tracked files and both primary content locations, including recorded private routes that Git ignores. Outside a work tree, or if Git is missing, refuses the workspace, fails, times out or returns an unusable inventory, discard the exclusions and scan the full filesystem. Cancellation still cancels the operation.

The scan also covers [comment links](../shared/source-references/interface.md#comment-links), in these Markdown files and in every other file, such as code. Git names the tracked files that hold a marker, whatever their attributes or the ignore rules say. Every untracked file that Git doesn't ignore is searched too. Without an answer from Git, search every file that comment discovery reads. A comment link that leads somewhere else never stops the plan, whatever is wrong with it.

A file that comment discovery skips because it can't be read or is too large doesn't stop the plan either. The result names it once in a `file-skipped` finding. A file that can't be read gives a warning, because its links can still lead to the old place. After a change, the next step is then `open-forge doctor`. A file above the size limit gives information only. A file that another program is still writing can be read, so a result sent to a file inside the workspace is not a finding.

Before planning a rewrite or detachment, record complete coverage. For each supported authored local Markdown reference, record source path and layer, authored location, raw destination, fragment, target identity and path and the exact resolution state. If you can't enumerate the whole catalogue or read a required source, return `incomplete` without writing, and name the first file that stopped the scan. Unsafe containment or physical identity returns `blocked`.

A broken link to a definite place outside the moved or removed files doesn't stop either command. The link stays as it is. The place is definite when its path is contained and every existing folder on the way is an ordinary one.

Derive generated `Entries` separately through [Index](../index-candidate/behavior.md) from the intended topology and current authored metadata. Generated lines aren't authored references or separate category items. Keep their effects separate in the report. Keep the heading and every byte outside its generated body. Include these effects in the same result and recovery plan. Never start a hidden `index` process or schedule a second indexing pass. If a required generated region or sibling projection can't be established safely, stop the complete plan.

When paths are excluded, `--detail debug` adds `gitIgnoredPaths=<count>` to bounded stderr diagnostics in text and JSON. Count each skipped file and pruned directory root once. Don't enumerate or count descendants of a pruned directory. Full and debug keep the existing scan schema in primary output.

Tests must show that links in ignored dependency or build trees don't block the operation, ignored Markdown stays unchanged, private references in primary content stay covered and Git failures and non-Git workspaces keep the full scan.

### Structural previews

Move and Remove use the same request after validation, workspace and source resolution, full inventory, ownership checks, reference scan, intended bytes, generated navigation, ordered plan, expected states and preflight for preview and application. Combine compatible changes to one physical file into one complete-file effect. Repeat the final file checks at preflight. Both modes report the same blockers.

Preview shows every planned path and exact effect, including selected and category-relative paths, generated diffs and required recovery facts. Show every move, creation, removal, rewrite, detachment and generated change in the plan. Move shows destinations and old and new reference literals. Remove shows deleted paths and the content before and after each detachment. Stop before any write, including recovery preparation. End the text report with `No files were changed.` and give the equivalent typed evidence in JSON. Don't report planned bytes as verified on disk.

### Structural application

Immediately before applying either plan, recheck each source item, ownership inventory, reference occurrence, generated region, expected byte state, containment fact and recovery condition. For Move, also recheck every destination and category-relative collision. Under the lease, recheck each volatile target before its effect. Immediately before each move, creation, deletion or replacement, repeat the final file check. If a fact changed or the last component is a link, reparse point or special file, stop without following, writing or deleting through it.

### Structural results

A complete safe preview returns `completed` unless a stronger condition applies. Planned changes alone never cause a warning. Safe but unfinished catalogue or reference coverage returns `incomplete` without effects. After verified effects, recovery deletion `Deleted`/`Removed` gives `completed` and `Failed` with confirmed `Retained` gives `completed-with-warnings`. With `Failed`/`Unknown` or an unexpected application or verification failure, return `failed`. Otherwise cancellation returns `cancelled`.

Compare each path against current bytes. Skip unchanged references and generated regions. Record changes and any conflict or collision. Form one typed result with the subject, inventory, reference coverage, effects, expected states, preflight, verification, recovery and status. Include the destination for Move and the detachments for Remove.

Keep every safety and coverage limit in the report. A complete result needs no next action. Show the full category inventory or the safe facts and the reason for `incomplete` or `blocked`. Never report a partial category change as successful.

### Structural tests

Move and Remove must meet their Interface verification requirements. Test the exact request resolver with shared flags and source references. Rule out hidden category inference. Check base and overwrite pairs, root selection, complete physical inventory and rejection of the Loader, workspace root, native, unsupported, orphan and ambiguous subjects.

Test every required final file check, including refusal to follow, write or delete a primary-content Library projection without consulting its record. Check old parent and applicable Loader navigation, generated region limits, unchanged surrounding bytes and no hidden Index process. Test one complete category plan with one recovery bundle, preview and application parity, explicit subject choice, a preview without writes and every effect in the result.

Check all seven statuses, including `completed-with-warnings` when deletion fails with a confirmed `Retained` bundle and `failed` when it fails with `Unknown`. Check text and JSON agreement, stream assignment, facts kept at minimal detail, structured detachment and effect evidence and rendering one result without rerunning the operation.

Direct tests should check request and subject resolution, ownership, category inventory, reference changes, navigation, plan completeness, preview parity and status. Focused integration tests should use real temporary workspaces with leaf and category trees, overwrite pairs and orphans, native and ordinary resources, Markdown outside the primary content locations, generated parent effects, local recovery bundles, expected-state changes and concurrent edits.

Gate 5 requires executable tests of the chosen parser, filesystem, physical identity, lock, recovery, libraries, Native AOT, test and source layout rules. Reading the code or running a managed build alone isn't enough.

### Outside sources

Inspect and List allow you to select registered outside content without adding Loader rows or activating an unlisted tree. For a source or row already in the result, use an ordinal match against the registered directory to set `maintenanceRoot` at every JSON detail. Use the canonical workspace-relative directory without `./` or a trailing slash. When it doesn't apply, including for primary content or file-only inclusion, omit the field. Never emit null.

An existing missing-source or missing-row result can keep this field. Registration alone doesn't create a placeholder, show that content is available or grant selection, loading, ownership or permission. Keep Loader reachability and effective loading separate from registration. Standard, full and debug text can show `Maintenance root: <directory>`. Minimal text omits it.

### Include and Exclude

Include and Exclude take one workspace-relative file or outside folder. Either path separator and a leading `./` are allowed. Report the workspace path with forward slashes. Reject globs, URLs, fragments, lexical or linked workspace escapes, Git metadata, the loader, settings and lock files as invalid input.

An existing file must contain UTF-8 text. Outside the primary content locations, any such file qualifies. Follow a Markdown file with `## Entries` as a catalogue. Its frontmatter never sets loading. Within the main root, accept only a direct child folder's canonical catalogue. For a deeper file, name the category's catalogue in the error. Reject other files directly in the main root. The fixed `.agents/skills/_skills.md` catalogue is also a primary category.

Shared flags keep their usual meanings. Neither command prompts or accepts a confirmation flag. Omitting `--dry-run` authorizes application after preflight. Preview reports the same plan without creating a lock, recovery bundle or file. Both modes show loader rows and registration before and after, plus every planned loader or settings change.

### Registration results

Include and Exclude use the shared exit mapping. Valid previews, verified changes and verified no-ops return `completed`. A verified result with a known retained recovery artifact returns `completed-with-warnings`. A warning about recovery data from an earlier run doesn't change the status. A successful no-op has the `nothing-to-do` headline and empty effects.

| Condition                           | Status          |
| ----------------------------------- | --------------- |
| Rejected input                      | `invalid-input` |
| Unsafe or stale plan                | `blocked`       |
| Required recovery facts unavailable | `incomplete`    |
| Application or verification failure | `failed`        |
| Cancellation                        | `cancelled`     |

The schema-3 envelope names `route include` or `route exclude` and carries effects, recovery and the next action. Command data version 1 contains `mode`, `target`, `before`, `after`, `registeredBefore`, `registeredAfter` and `verified`. Missing rows are null. For files the registration flags refer to `roots`. Only folders add `targetKind` and the canonical workspace-relative `catalogue` path. For a folder, `target` names the directory and the flags refer to `outsideRoutes`.

### Registration checks

The [CLI Architecture](../../architecture.md) defines layering, parsing and serialization. The [mutation and recovery design](../../technical-designs/mutation-and-recovery.md) defines locking, expected-state checks and recovery.

Include and Exclude follow the [Route Create preflight and mutation rules](create/behavior.md). Resolve one explicit workspace and canonical operand. Before reading the target, check its full lexical and physical path. For an unsupported target, name the operand and supported alternative in the `invalid-input` cause. Read the loader and authored settings safely. A malformed control document blocks all effects.

Read rows with the shared Entries grammar. Match destinations by workspace path, including percent-encoded authored destinations. Use Index's generated navigation planner to build loader bytes and keep authored links and membership. Settings `roots` records registration only. It never restores a removed loader row. A verified no-op requires an empty plan. Even with identical Loader and settings bytes, Include can still have to create a missing folder catalogue.

Dry-run stops with the complete plan. For application, take the workspace mutation lock and rebuild and compare the plan. Recheck loader, settings, target and catalogue observations. Any change stops application before effects. Prepare recovery before replacing either control file. Apply only planned changes with expected-state checks and receipts that record what happened.

Verify every changed file and unchanged source observation. Replan the request and require a no-op before deleting the exact recovery bundle. Keep partial effects and recovery evidence on failure or interruption. After verification, a known retained artifact gives a warning. An unknown recovery outcome is a failure.

### Registration tests

For Include and Exclude, test every operand form and rejection, previews without effects, text and source-generated JSON, no-change output, main-root membership, unchanged target bytes and the mutation and recovery rules.

Unit tests cover binding, result rendering and source-generated JSON. Integration tests cover real files, row merging, invalid targets and what the planner keeps. Published file-inclusion journeys cover application and check that Index, Update, Configure and Extension installation don't reactivate a removed row. Outside-folder integration tests check that normal Install, configure, form conversion and Update keep registration and authored row policy. Final combined testing and hosted testing are separate gates. The overseer handles the complete managed and Native AOT integration gate.

Both commands reuse managed filesystem APIs, the shared Markdown parser, generated navigation, settings planners, mutation lock, recovery store and file applier. They add no custom parser, native bridge or dependency. The CLI accounts for malformed input, interruption, stale plans and cooperating workspace operations. Recovery bundles and source control support repair. A malicious process running as the same user is outside the CLI threat model.

## Axioms

- inherited - No local axioms; loaded ancestor axioms remain active.

## Entries

- [Routing-only entrypoint for the accepted `route create` command contracts](create/_create.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Create #Template #Mutation #CurrentTruth
- [Routing-only entrypoint for the accepted route exclude command contracts](exclude/_exclude.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Exclude #Mutation #CurrentTruth
- [Routing-only entrypoint for the accepted route include command contracts](include/_include.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Include #Mutation #CurrentTruth
- [Routing-only entrypoint for the accepted `route init` command contracts](init/_init.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Init #Entrypoint #CurrentTruth
- [Routing-only entrypoint for the accepted `route inspect` command contracts](inspect/_inspect.md) - #Memory #Crystallized #CLI #Release #Command #Route #Inspect #Contract #CurrentTruth
- [Routing-only entrypoint for the accepted current `route list` command contracts](list/_list.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #List #CurrentTruth
- [Routing-only entrypoint for the accepted current `route move` contract](move/_move.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Move #Mutation #Reference #CurrentTruth
- [Routing-only entrypoint for the accepted current `route remove` contract](remove/_remove.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Remove #Mutation #Reference #CurrentTruth
- [Routing-only entrypoint for the accepted `route update` command contracts](update/_update.md) - #Memory #Crystallized #CLI #Release #Command #Contract #Route #Update #Metadata #Template #Mutation #TechnicalDesign #CurrentTruth
