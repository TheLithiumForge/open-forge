---
open-forge:
  description: Accepted technology-neutral behavior for Framework ownership update planning, ordinary replacement, explicit prune deletion, and recovery
  responsibility: Define update's deterministic fact flow, semantic comparison, complete plan, guarded effects, and typed result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Update, Framework, Behavior, Determinism, Lifecycle, Safety, Recovery, CurrentTruth]
---

# Update Behavior Contract

The Update Behavior Contract defines how `open-forge update` compares a managed Framework installation with the bundled files and applies one complete plan.

See the [shared rules](../_contracts.md#shared-rules).

For example, Update can replace an edited managed file while keeping a retired file. If a conflict blocks the plan, neither file changes.

For inputs and results, see the [Update Interface](interface.md). The [implementation evidence rules](../_contracts.md#implementation-evidence) list the implementation requirements for this technology-neutral contract.

## Workspace Layout

Map current package paths before comparison and exclusions. Recorded and retired ownership paths already name installed destinations and stay literal. Revalidate the layout under the lease.

When forming the planned workspace, keep `outsideRoutes`, independent file registrations and authored Loader policy. Preserve [outside rows](../../technical-designs/generated-navigation.md#layout-and-included-rows) and which included facts each row reaches first. Regenerate primary rows in their own order.

## Route Sharing

Update preserves recorded route-sharing facts. Its generated navigation follows
the [shared sharing boundary](../../shared-operation-contract.md#route-sharing),
so updating payload content does not restore private child rows. Private managed
files retain their ordinary Update comparison and effect rules.

## Complete Typed Flow

```text
validated command input
  -> exact workspace and embedded current Framework
  -> forgiving Framework ownership observation
  -> fresh current/intended facts
  -> authoritative generated projection
  -> one complete ordered plan
  -> preflight
  -> dry-run or application
  -> expected-state revalidation
  -> per-effect and whole-operation verification
  -> lifecycle publication and recovery-disposition reporting
  -> one typed result
```

If any chosen effect is blocked, incomplete, ambiguous or unsafe, Update can't apply a subset. A verified no-op writes nothing.

## Request And Workspace

Resolve the [Update syntax](interface.md#syntax) and [flags](interface.md#flags) before reading the workspace. Reject reinstall forms. Collapse repeated Boolean flags independently. Neither force nor prune implies the other. Automatic mode adds no flags and bypasses no safety checks.

Check the exact workspace's lexical and physical containment and identity.
A missing, unavailable, non-directory, escaping or aliased workspace is `blocked`.
Resolve the [embedded inventory](../../technical-designs/embedded-payload.md#boundary) with the same reader as Install and Framework-aware Route Init. The [source rules](interface.md#workspace-and-source) distinguish unavailable content from unsafe identity.

## Trusted Lifecycle Resolution

Read the [ownership lock](interface.md#ownership-and-current-state) as a best-effort record. Missing, stale, unreadable or unsupported metadata doesn't impose an integrity check. Unknown ownership gives no claims. A match in bytes or meaning never establishes ownership. Ignore legacy files without reading, converting, rewriting or deleting them.

Require an ordinary, contained main-root directory. Check reserved paths, portable aliases, allowed destinations, other owners, target identity and the limits of managed and generated regions. A whole-file receipt permits whole-file effects. A region receipt permits changes only to its named block. Skip a matching unowned file without creating a receipt. Different or uninterpretable unowned content blocks the plan. A competing owner blocks it even when content matches.

### Local Route Adoption

Only a complete, trustworthy ownership reading and an existing Framework registration allow Update to consider compatible documents under the chosen standard local routes. Apply all exact-file, directory and category exclusions to candidates. Keep the full source catalogue and all inputs for strict validation. Excluded, malformed, foreign, ambiguous or unsafe facts still produce the usual diagnostics. Never infer effects from them.

The [adoption design](../../technical-designs/lifecycle-provenance.md#update-user-adoption-targets) defines how the planners filter paths and keep these targets separate from Framework receipts.

## Semantic Comparison

Render the bundled payload in the workspace's frontmatter form. Compare fresh current content with the intended bundled or generated content. Never use a stored baseline. Update never asks for the form or writes the settings key. Invalid settings retain the existing invalid or unavailable boundary.

Use the [current source alignment](../../technical-designs/lifecycle-provenance.md#current-source-alignment-and-comparison) for this operation. It can be null for retired whole files and derived regions. For supported Markdown, compare parser-derived meaning conservatively, excluding generated `Entries` bodies from authored content. Compare unsupported content by exact bytes. Keep fresh exact bytes for expected-state checks, recovery and verification.

### Comparison States

- `same` - the current and planned content agree in meaning.
- `changed` - they differ in meaning.
- `missing` - the target is absent.
- `format-only` - the meaning matches but the exact bytes differ.

## Planned Workspace

Build a proposed workspace from current authored content and only the effects allowed by the request and local adoption rules. Keep user-added routes, overwrite companions, intentionally absent defaults, Extension paths, unknown files and bytes outside the changes.

Before generating navigation, form local route facts and planned document bytes for [eligible adoption](#local-route-adoption). Complete only the [required local content](interface.md#local-route-adoption). For an eligible local entrypoint with no `Entries` section, the planner can add one only at a safe top-level position. Combine metadata and generated changes to one path into one physical effect.

Use the current Index rules to derive affected `Entries` bodies from planned routes and metadata. Never use generated lines as route or metadata input or copy generated bodies from a package. At this stage, a missing, duplicate, reversed, nested, misplaced or ambiguous section blocks all effects. Change only the body of a valid section. Update never starts a hidden Index subprocess or changes the shared parser, Index rules or projector.

Root/provider planning admits only absent-host creation when supported, bounded
append to a valid host with no boundary candidate, or replacement inside
exactly one valid canonical heading and footer pair or exact legacy
comment pair. Markdig parsed root-level blocks and typed source spans provide
the boundary facts. Fenced code blocks, quoted blocks, nested lists, and inline
examples are content, not delimiters. A complete legacy pair is input-only.
Normal and `--automatic` Update convert an owned legacy host to the canonical
heading and footer form under the existing ownership, recovery, preview,
confirmation, and expected-state rules. Dry-run reports that conversion without
writing. No migration flag or additional force requirement is needed. Missing,
reversed, duplicate, mixed, or otherwise ambiguous boundaries
block the complete plan. A heading without its named footer never captures the
user suffix or the end of the file. Keep all outside bytes unchanged. Index still handles navigation only. Force can't repair a managed host.

## Normal Plan

Use the [comparison table](interface.md#current-and-intended-comparison) to plan each target. Count edited and missing owned content as replacements and restorations. Neither condition blocks Update or adds a separate finding.

`removedCategories`
excludes payloads beneath each named root category from reinstatement.
`removedFiles` excludes exact canonical workspace-relative file destinations
from whole-file and generated-region planning, including root managed hosts. The
list is not glob or recursive-directory syntax. `removedDirectories` excludes
each canonical directory and all its descendants, including future files.
An exact native `SKILL.md` omission also suppresses that host's dependent packaged
resources below its Skill directory. This payload selection adds no deletion
authority and does not broaden other exact-file exclusions.
Force, prune, and automatic mode
do not bypass it. Existing content and receipts outside selected effects remain.
Removing an entry explicitly allows a later Update to restore that destination.

For an installed Framework with a readable registration, plan each missing ordinary parent directory needed by a chosen current payload. Under the same lease, check again that each directory is absent and its ancestors are contained before creating it. Don't follow links. Never create excluded directories. If a selected effect still needs an excluded parent, block the plan with `TargetUnsafe`. Links, aliases, conflicting files and other unsafe ancestors block the plan. An empty main root without Framework registration doesn't permit restoration. Schema or release metadata alone doesn't invalidate an otherwise readable registration.

### Retired Files

Apply the [prune checks](interface.md#prune) before scheduling a deletion and releasing the retired whole-file receipt. Without `--prune`, keeping retired content still allows independent safe updates. An absent retired path needs no parent creation or deletion.

## Preview And Confirmation

Apply the [dry-run rules](../../shared-operation-contract.md#--dry-run) to the complete plan. Show replacements, restorations, requested prune deletions, preserved content, comparisons, generated navigation, planned lifecycle publication, recovery requirements and diagnostics. Preview creates no temporary or formatter output and can't confirm application-time checks, verification, publication or recovery.

For an application with effects, follow the [confirmation rules](interface.md#prompts) after preflight and before taking the lease or preparing recovery. Confirmation continues the existing plan without changing its scope.

## Preflight, Application, Verification, And Recovery

Preflight validates all selected target identities, source bytes, semantic
comparisons, route and generated boundaries, ownership, containment, cross-
section preservation, expected state, recovery-bundle readiness, and
verification conditions. One failed condition blocks the complete plan.

After any required confirmation, acquire the [workspace lock](../../technical-designs/mutation-and-recovery.md#persistent-workspace-lock) before workspace effects. An active handle blocks the plan. The lock coordinates writes and provides no lifecycle, history or recovery evidence.

Under the lease, revalidate the complete plan immediately before effects. Before the first target effect, prepare and verify one immutable [recovery bundle](../../technical-designs/mutation-and-recovery.md#recovery-bundle) for all `Replace`, `ReplaceGeneratedRegion` and `Delete` effects. `Create` and semantic or byte no-ops have no entry and require no bundle. Unavailable storage gives `incomplete`. Malformed, mismatched or colliding final bundle facts give `blocked`. Both stop Update before effects.

Recheck each volatile target immediately before its effect. The `FileChangeApplier` requires
the matching verified bundle preparation for every existing-target effect and
performs one final effect for each target. It applies complete planned bytes or
bounded deletion effects, verifies each effect and the complete resulting
Framework projection, then publishes effect-backed Framework ownership atomically, preserving
unrelated sections in one canonical UTF-8 lock. Unchanged canonical receipts
need no publication.

Adoption follows the same preflight, lease, exact-byte checks, recovery, application and verification steps.

If lock publication was skipped, final verification can keep an informational ownership finding. Verify that the resulting plan needs no effects, the raw ownership reading and expectation still match and every applied content effect checks out. If a lock write was planned, verify the exact planned bytes.

If Update prepared a bundle, reopen it after target and ownership verification. Verify its identity and keep it for [review](interface.md#recovery). On interruption or partial failure, keep recovery data and report the actual state left behind. Each new request starts from fresh facts without replaying a saved plan, receipt, journal, history or progress record.

## Formatter Advice

If Update detects a supported formatter configuration, it can advise you to exclude the primary content locations or format and review before committing. Update never chooses or runs a formatter, changes files for formatting or stores formatter state.

## Result Formation

Form one typed result. Each renderer reads it once. For every status, keep the exact workspace, mode, force, prune and automatic flags, nullable source, comparisons, nullable generated navigation, effects, migrations, lifecycle, recovery, verification and findings. Keep source and generated navigation as complete values when present. Use empty collections for absent rows. Include trust, coverage, preserved retired content, residual state, status and at most one next action. The [JSON data by level](interface.md#json-data-by-level) defines which fields appear in the report.

Keep ordered logical authored and generated changes within each physical effect. One path has one application outcome and, when covered, one recovery entry.

Sort migrations by ordinal path. Only a verified matching non-directory effect gives `applied`. Preview, cancellation, unstarted work and unverified effects give `planned`. Migration rows add no findings or warnings and don't change status.

For each finding, keep its `code`, nullable `target` and non-empty `cause`. Derive its status from the code without adding a separate wire field. Sort by code in declaration order, then by target with null first, then by cause. Compare targets and causes ordinally. See the [findings catalogue](interface.md#findings-catalogue) for the public codes.

Result formation uses `invalid-input` before operation work; then ordinary
precedence `blocked` > `incomplete` > `completed-with-warnings` > `completed`.
`failed` and `cancelled` retain event meaning. Completed includes a verified
no-op and a complete dry-run; completed-with-warnings reflects preserved retired content, not merely planned effects,
force/prune flags, or format-only observations.

Primary human completed/completed-with-warnings/incomplete results use stdout.
Primary human invalid-input/blocked/failed/cancelled results use stderr. JSON
emits one schema-3 result on stdout for every status, and bounded diagnostics use
stderr.

## Behavioral Conformance

Check [public conformance](interface.md#public-conformance), unowned content, portable paths and unchanged bytes outside the chosen effects. Check final ownership, fresh reruns and that Update runs neither Git nor a formatter. Compare snapshots of the single publication result in both views with native behavior.

### Managed Hosts

Check both hosts against the [planned workspace](#planned-workspace) rules. Cover heading and footer output, exact legacy comments, normal and automatic conversion, dry runs, agreement between source and dogfood copies, parsed root-level spans and unchanged prefix and suffix bytes. Check that incomplete, reversed, duplicate, mixed or ambiguous markers block all writes and that a missing footer never extends a block to the end of the file.

### Adoption Checks

Check the registration, ownership and exclusion rules with strict source and navigation inputs. Verify that optional and unknown content survives, each path has one combined effect and local files stay separate from Framework payload sources, counts and whole-file ownership.

Test preview, cancellation, application, partial failure and repeat Update. Include malformed, foreign and excluded files. Check the same lease, recovery, application and verification rules in each case. A blocker must prevent all effects.

Directory creation follows the installed-Framework and exclusion boundaries in
[Normal Plan](#normal-plan). A missing retired path requires neither parent
creation nor deletion.
