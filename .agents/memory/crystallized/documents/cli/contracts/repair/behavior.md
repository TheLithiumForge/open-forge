---
open-forge:
  description: Current technology-neutral exact and guided Repair lifecycle, safety, recovery, and conformance
  responsibility: Define how Repair resolves fresh diagnosis, plans one atomic mutation, verifies it, and preserves conflicts without selecting technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Repair, Behavior, Mutation, Safety, Recovery, CurrentTruth]
---

# Repair Behavior Contract

Repair is a command that checks current Doctor findings and builds one plan for the repairs you choose.

See the [shared rules](../_contracts.md#shared-rules).

For example, when two links need changes in the same file, Repair checks both destinations and writes the file once.

## Workspace Layout

Carry Doctor’s layout observation through target checks, metadata, classification, planning and result projection. Revalidate it under the lease before effects. Recovery targets and historical bundle paths stay literal.

Reference protection retains that same observation. An ownership or form result alone does not admit an outside write. Require the matching available registration and prove each selected physical target within its boundary, retaining ordinary-leaf and expected-state guards. Never derive registration from an included row or source alias.

## Contract scope

This is the current Crystallized Behavior Contract for `open-forge repair`.
The [Interface](interface.md) defines the public inputs and results. The [CLI
Architecture](../../architecture.md) defines source and runtime limits, BCL-first
filesystem access, locking and recovery identity. Repair follows those rules
without adding public syntax.

## Operation flow

Every general Repair invocation follows one typed mutation flow:

```text
validated request and selection authority
  -> fresh diagnosis and selected-edit relevant-domain gate
  -> selected safe-exact proposals and confirmed guided intent
  -> selected typed Library residual recovery effects when already authorized
  -> complete effect plan
  -> conflict check
  -> preflight, including recovery-bundle readiness
  -> exact dry-run or final interactive confirmation
  -> fresh revalidation
  -> apply
  -> per-effect and semantic verification
  -> recovery-disposition state when required
  -> fresh relevant-domain diagnosis
  -> one typed result
```

A change to the selection or stated intent discards the in-memory plan and
starts planning again. Repair never replays a saved plan or loops until all
findings disappear.

The operation is stateless. It creates no session, receipt, saved report,
persistent proposal registry, transaction journal, or hidden mutation state.
It does not invoke a public command. Shared fact readers and planners may be
used directly, but `doctor`, `index`, route operations, cleanup, and lifecycle
operations are not called as subprocesses or hidden child operations.

## Request resolution

1. Apply [Global Flags](../shared/global-flags/behavior.md). Handle terminal help and version before workspace or domain work.
2. Check the [Repair grammar](interface.md#exact-syntax) and combine [flags](interface.md#flag-grammar-and-composition) into one request. Collapse repeated Boolean flags and identical relink triples. Reject conflicting inputs before planning.
3. Resolve exactly the current directory or the supplied workspace.
4. Apply the [selection rules](interface.md#selection-and-interaction) to choose the wizard, automatic selection, explicit relinks or both direct inputs. Never infer selection from preview, output format or argument order.

### Interactive wizard

Rerun all six Doctor domains for display. Keep the wizard answers in the
same typed request as direct inputs. Select, skip and back change that request.
Cancel ends it without writing. A guided candidate enters the plan only after you choose it.

After the complete plan passes preflight, a `Yes` at final confirmation allows
application. A `No` returns the non-applied interruption result without an
application or verification failure. Preview stops before this question.

### Direct requests

Resolve an explicit relink against its current occurrence without choosing a
candidate for it. Combine these choices with the automatic selection when
requested. If a requested effect needs a guided choice and neither the wizard
nor an exact relink provides it, block that effect. Other unselected guided
findings count as remaining work.

## Diagnosis requirements

Before selecting proposals, Repair can run all Doctor domains for display.
For each selectable local-reference edit, collect its exact dependencies
separately. Use current facts only. A previous Doctor result, rendered output,
saved report or earlier dry run can't replace them.

Check workspace and path containment, required routes and headings, the
reference occurrence, candidates and every other fact the write needs.
An unsafe or unavailable required fact blocks that edit before application.
Never use partial required facts or borrow another command's permission.

Keep unrelated uncertainty in the result. It doesn't mean absence, safety
or complete coverage. Incomplete or blocked lifecycle, Extension, Framework,
Library or recovery observations outside these dependencies don't block an
independent safe link edit. Check recovery writer readiness for a real
`Replace` separately during preflight.

## Proposal Formation

Apply the [shared link scope](../../shared-operation-contract.md#link-scope)
before proposal and explicit relink selection, and again during revalidation.
Ignored links grant no edit authority. Ignoring a file's outward links does not
protect its incoming links from a proven rename correction.

Use current typed Doctor findings and the [Repair catalogue](interface.md#admitted-first-release-catalogue).
Exclude generated `Entries` before classifying authored references, even for
explicit relinks. Check other occurrences in the same file independently.

### Safe-exact proposals

Each safe-exact proposal contains the current expected authored literal, intended
after-state, affected path, exact verification condition, and recovery
requirement. It has no candidate choice and is eligible for `--automatic` only
when the current facts still prove all of those values.

### Library proposals

Only a neutral producer's semantic check of current-v1 attribution can turn
a `library.recovery-safe-exact` finding into a proposal. Require the selected
workspace's consumer Library record and one exact typed residual entry.
Apply [Library recovery selection](interface.md#library-recovery-selection).
Block a request that selects more than one entry.

Keep all other Library observations as diagnostics. They can't create a
Markdown broken-link occurrence, guided candidate or proposal. A selected
Library write needs complete current facts for that residual, independently
of other domains.

### Guided proposals

Exclude folder targets from missing-file and rename selection. Neither a
missing folder named with a trailing slash nor an existing folder with a
fragment permits a file relink. Classify that fragment as malformed.

For each eligible missing target or fragment, keep every candidate's evidence
and source. The resolver can recommend one candidate for review. Selection
still requires user intent. Recheck the source, target, containment, expected
and intended bytes, verification and recovery before admitting the effect.

Outside the catalogue, keep valid references, external URLs, images, repeated
or cyclic facts, generated drift, route intent, bundles and drafts, Framework
or Extension findings, authored decisions and ownership conflicts as information,
targeted actions, manual decisions or reasons to block.

## Exact Relink Resolution

Parse the three shell values under the [relink grammar](interface.md#--relink-value-contract).
Keep their bytes after the shell removes quotes. Don't interpret quotes or
escapes again.

Match the source location to exactly one current authored destination and
compare the entire old literal. Recheck the selected target against the
current finding and bounded candidates. Verify identity, containment and
[fragment resolution](../shared/source-references/interface.md#local-fragments).
For Markdown, compute the destination relative to the source directory.
For a comment, decode the chosen path once before encoding the repository-root
destination.

If the source occurrence shifts, the old literal differs, the target or candidate
changes or disappears, identity or containment is ambiguous, or current bytes
match neither expected nor intended state, the resolver forms a blocked result.
It never searches for another occurrence, ranks another candidate, or chooses a
fallback.

## Plans and conflicts

After diagnosis and selection authority are complete, the planner resolves every
selected proposal and explicit relink against one fresh current fact set. It
forms one complete ordered plan before any effect. A selected safe-exact proposal
whose intended after-state already holds becomes a verified no-op and receives no
write effect.

The planner coalesces two effects only when all of these are identical:

- Addressed source byte range.
- Expected current state.
- Intended result.
- Verification condition.
- Recovery requirement.

Coalescing retains every originating Doctor finding, automatic origin, and
explicit tuple. Different automatic and explicit origins do not prevent
coalescing when the effect facts above are identical.

Several distinct relinks in one source resolve against one common expected
complete-file identity. Their destination ranges must not overlap. The planner
combines the literal replacements into one deterministic intended complete-file
state, one file effect, one verification boundary, and one recovery boundary,
while retaining every occurrence. Overlapping ranges, inconsistent expected
file identities, or an inability to prove one combined resulting file block the
complete plan. Revalidation checks the common expected file and every selected
occurrence; verification checks every intended destination and the complete
resulting file.

Contradictory tuples for one occurrence are invalid during request resolution.
Stale state, missing authority, missing recovery-bundle preparation, ambiguous
identity or containment, and overlapping non-equivalent effects block the
complete plan. No effect-order winner is chosen and no unrelated safe effect is
applied as a partial batch.

The plan records selected and unselected findings, effects and no-ops, affected
paths, expected and intended bytes, exact bounded diffs or equivalent evidence,
verification, recovery, and next actions. A previous plan is never reused.

For a selected Library residual, the plan records the trusted record identity,
typed entry class, exact prior/intended state, logical parent and leaf identity,
and raw relative-link target when applicable. Limit the effect to the
[typed recovery cases](interface.md#library-recovery-effects).

## Preflight

Before allowing application, check every selected edit's diagnosis, permission,
effect limits, expected state, target and source identity, containment, overlap
and recovery readiness. Preview checks readiness without creating a bundle.

For forward effects, apply [Recovery and cleanup](../../shared-operation-contract.md#recovery-and-cleanup-boundaries).
Hold the workspace lock before mutation. For `Replace`, `ReplaceGeneratedRegion`
and `Delete`, finish and verify one immutable local ZIP before the first effect.
Each such effect needs exactly one matching entry. Forward creates and no-ops
have none. `FileChangeApplier` requires matching preparation and writes each
target once.

The [recovery bundle design](../../technical-designs/mutation-and-recovery.md#recovery-bundle)
defines the draft, final ZIP, manifest, ordered payloads and validation.
Apply the [schema-v1 attribution rules](../../technical-designs/mutation-and-recovery.md#schema-v1-attribution-vocabulary)
to Repair's writer. Use trusted Repair facts for the producer, operation and
subject. Never use a generic field bag. Never fall back to temporary, repository,
`HOME` or custom platform storage.

### Library recovery

Use the original verified entry only as evidence for its chosen recovery.
Never turn it into a forward plan or automatic rollback. Other forward effects
still need their normal preparation.

Revalidate the typed attribution, exact record and entry, workspace key,
logical parent, leaf and raw relative target without following links. Accept
only the exact recorded prior or intended state. A third, changed, unavailable,
aliased, ambiguous or unsafe state blocks the plan before effects. Never
probe link capability or open, follow, write or delete the source target.
The raw link target identifies the link. It isn't the file payload.

### Library destination permissions

Library recovery derives every destination from the recorded `sourceRoot`,
`destinationRoot` and source-relative suffix. It preserves source independence:
recorded source identity is enough and no source bytes are required. The
permission control-file entry is excluded from automatic Library residual
attribution. A permission receipt may remain in the existing recovery bundle as
evidence, but Repair does not restore, revoke or widen grants.

Preflight and application under the held workspace lease require current
consumer permission for every selected external Library link effect. Revocation,
an invalid or unavailable permission observation, or source-binding mismatch
blocks the selected recovery. Primary-content destinations keep implicit
permission. Check protected controls, all chosen and registered source trees,
exact no-follow link identity and collisions for each effect. Recovery never
prompts for permission or grants broader access.

## Dry-Run Parity

Dry-run and application use the same normalized request, fresh relevant-domain facts,
proposal set, selected intent, plan, conflict checks, and preflight. Dry-run
forms the complete result and includes every selected automatic and explicit
effect, exact affected paths, expected and intended evidence, bounded diffs or
fingerprints, findings, conflicts, and required next actions.

Dry-run stops before recovery-bundle creation, temporary-file creation,
replacement, formatting, receipt update, or any other persistent effect. It
does not claim on-disk verification of bytes that were not written. Human output
may say Preview, but `--dry-run` is the only preview spelling.

## Application and verification

When application authority is complete, the operation revalidates the complete
plan against current source occurrences, old literals, targets, expected and intended bytes,
identity, containment, and recovery-bundle facts immediately before effects. A
changed fact blocks before that effect can write.

For a local reference, write only the computed literal at the addressed
destination. Keep labels, comment markers, delimiters, explanations, existing
metadata, overwrite layers and unrelated bytes. [Forgiving Maintenance](#forgiving-maintenance)
can add only eligible missing fields and standard scaffolds and update affected navigation.

For a Library residual, apply only the no-follow effect that passed preflight.
The recorded prior state is the required result for both per-effect and
whole-operation verification.

After each effect, the operation verifies the intended bytes and semantic local
reference relationship. After all effects, it verifies the complete selected
operation and its semantic postconditions. The shared recovery rules apply
to interruption, failure and deletion after verification. On success, distinguish
the [forward and original bundles](interface.md#recovery-bundles). Outside the
chosen Library step, Repair never restores, rolls back or compensates for an
effect. Never infer current state from recovery history.

The stable workspace and cooperating-client model applies. Repair promises
no special platform permissions or encryption.

## Fresh post-diagnosis

After successful application, a verified no-op, a handled failure or
cancellation, check the same dependencies again against current workspace
facts. This check never starts another application. Keep cancelled and
interrupted output unchanged.

### Diagnosis results

- Effects selected, coalesced, applied, verified, retained, or unchanged.
- Findings selected and unselected.
- Findings repaired, remaining, new, manual, guided, and blocked.
- Affected paths, typed recovery state and disposition, and any residual path.
- Relevant-domain coverage and selected-scope status.

Replace resolved Library observations with current residual observations.
Deduplicate only identical code, path, identifier and cause facts.
Group by typed path and identifier before computing the [Library counts](interface.md#counts-and-limitations).
Use post-diagnosis observations after verified application.

## Result formation

After invalid or blocked input, preflight, preview, application verification,
recovery or post-diagnosis, form one typed result. Include selection origins,
workspace, diagnosis coverage and the facts required for public verification.
Generate text and JSON from that result
without rerunning diagnosis, planning, application, verification or reporting
of retained state.

### Status

- Invalid grammar, malformed values, or contradictory explicit tuples form
  `invalid-input`.
- Missing non-interactive selection authority, incomplete or blocked required
  relevant-domain diagnosis, stale or conflicting facts, malformed/colliding/mismatched
  recovery-bundle facts, ambiguous identity, or another unsafe complete-plan
  boundary forms `blocked`. Unavailable recovery storage or preparation coverage
  is `incomplete` before effects.
- Safe facts without complete required relevant-domain diagnosis or post-diagnosis coverage form
  `incomplete` when no stronger blocked boundary applies.
- Follow the shared post-verification deletion rules for retained and unknown
  dispositions. Keep typed recovery facts, including unknown state.
- Application, verification or postcondition failure produces `failed`.
- Cancellation before completion produces `cancelled` unless a stronger failure
  applies. If cancellation leaves bundle handling or residual facts incomplete, return `failed`.
- Completion with remaining non-information findings produces
  `completed-with-warnings`. Keep an incomplete or blocked post-diagnosis
  status. Select the [next action](interface.md#next-rules) from current work.
- A selected scope that completes, including a verified no-op or exact dry-run,
  with only informational remaining findings forms `completed`.

The selector does not treat a byte change as completed-with-warnings by itself, does not treat
an unchanged target as an effect, and does not treat a recommendation as a
selected repair. A typed Library residual is selected only through its existing
safe-exact authority. If a write is needed, `completed` requires verification
of its exact no-follow effect. `completed` does not mean every Doctor finding is gone.

## Forgiving Maintenance

Before offering guided choices, check [rename evidence](../../technical-designs/forgiving-maintenance.md#rename-and-move-evidence).
Confirm that the old target is missing, then check identity, strong evidence
and uniqueness across every eligible candidate. One strong candidate gives
an exact resolution. Several require a choice. Recheck the evidence and
candidate count under the lease, including HEAD identity when used. Missing
Git evidence can't stand in for history.

Use the [shared maintenance planner](../../technical-designs/forgiving-maintenance.md#repair-and-doctor)
to combine original relink spans and affected navigation into one effect per
physical file. Recheck stale-row deferral under the lease. Keep fragment,
no-follow and whole-plan checks, one confirmation when required, one verified
recovery bundle for covered effects and monotonic application.

For registered outside content, select only the roots and logical coordinates required by those affected closures. An unlisted tree may be maintained without a Loader-row edit. Unrelated registrations, file-only inclusions and readable leaving links supply no additional write authority. Preserve existing diagnosis refusals, ownership, private routes, Library projections and stale-row deferral. Readonly source facts and metadata-completion eligibility remain separate.

Apply the shared protection policy to both the containing link source and every candidate target during diagnosis, selection, planning and under-lease revalidation. Managed content, overwrites, exclusions, private contents and unsafe leaves are not authored-link repair targets. Preserve protected bytes and report the managing Update or precise authoring action.

Diagnosis, candidate selection and planning write nothing. Apply only selected
effects after complete diagnosis of their dependencies, preflight, any required
confirmation, verified recovery preparation where required and revalidation.
The [Repair limits](interface.md#limits) apply throughout.

## Behavioral Conformance

A conforming implementation must meet [Public Verification](interface.md#public-verification).
Test that automatic selection rejects guided choices, recommendations, divergent
replacements, changes to ownership and deletions outside the allowed effects.

### Additional checks

- One request resolver handles all input paths without hidden precedence.
- A shifted occurrence, changed target or missing candidate blocks the relink.
  Test both relative Markdown and encoded repository-root comment destinations.
- Coalescing keeps every selection origin. Test interruptions and reruns that
  converge on the intended result.
- Preview creates no recovery bundle, temporary file, write, lifecycle,
  receipt or public-command effect.

Gate 5 supplies executable evidence. It should test requests, selection,
candidates, plans, conflicts, preflight, no-ops, preview, bundle preparation,
verification, status and post-diagnosis. Focused integration tests should use
real isolated Markdown workspaces, contained targets, changed bytes, recovery
residuals, interruptions and concurrent edits. The architecture sets parser,
filesystem identity, hashing, concurrency and Native AOT requirements.
The [atomic file design](../../technical-designs/mutation-and-recovery.md#atomic-file-application)
defines how to apply each file change.

## Related Current Sources

- [Repair Command Contract Set](_repair.md)
- [Doctor Behavior Contract](../doctor/behavior.md)
- [Doctor Interface Contract](../doctor/interface.md)
- [CLI Command Contract Set — Behavior Contract](../../command-contract-set.md#behavior-contract)
- [Global CLI Flags Interface Contract](../shared/global-flags/interface.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [Historical CLI Decision Agenda](../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Historical CLI Release Plan](../../../../../archived/cli-release/release-plan-2026-08-21.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)
