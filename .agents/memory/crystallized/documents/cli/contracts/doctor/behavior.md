---
open-forge:
  description: Current technology-neutral six-domain diagnosis, findings, coverage, and conformance for `doctor`
  responsibility: Define how Doctor resolves facts, preserves unsafe boundaries, forms one read-only result, and reports conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Doctor, Behavior, Diagnosis, Determinism, Safety, CurrentTruth]
---

# Doctor Behavior Contract

Doctor is a read-only command that checks one workspace in six domains.
For example, if a linked file moves, Doctor checks the evidence for the move
before it offers a correction. It never applies the correction.

See the [shared rules](../_contracts.md#shared-rules).

## Workspace Layout

Share one layout observation across all domains, retaining unavailable domains and their causes. Apply the shared missing-loader and ownership rules. A missing loader alone is drift, and its restoration remains a command-specific action.

Consume registered outside facts from the shared retained operational
observation rather than rereading layout or rebuilding a catalogue. Directory
availability, actual recognized anchors, direct logical Loader listing and
loading are distinct. Preserve their original causes, row conditions, aliases
and declaration coordinates. Unknown listing is not false. Unlisted alone is
informational and never proves that no other edge can load the source.

Apply the [outside directory rules](interface.md#workspace-layout) to the
typed directory condition. Keep it separate from file includes. Keep every
safe confirmed fact. Never invent a source for an unavailable directory.
Use the exact canonical operand for Init advice only when all maintenance checks pass.
These facts alone never allow automatic maintenance, relisting, registration,
restoration or a permission change. They have no diagnostic side effects.

## Status And Boundary

This is the current Crystallized Behavior Contract for `open-forge doctor`.

The [Interface Contract](interface.md) defines public input, results and
verification. This contract adds no syntax, JSON names, exits, Library
commands or lifecycle changes. It chooses no parser or storage. The [Shared Result
Coordinates](../shared/result-coordinates/interface.md) define the exact shared
JSON result schema and exit mapping, while the accepted [CLI
Architecture](../../architecture.md) defines the implementation boundary. This behavior does not
duplicate those mechanics or claim their Gate 5 proof.

The Framework and Markdown sources define the facts Doctor uses. Linking to a source
adds no diagnosis rule.

## Operation flow

Doctor follows one complete read-only flow:

```text
validated command input
  -> exact workspace boundary
  -> fresh six-domain fact inspection, including the Workspace Library subcatalogue
  -> per-domain coverage, limitations, counts, findings, and actions
  -> aggregate semantic result
  -> one typed result
  -> human or structured rendering
```

Doctor stops after forming the typed result. It never enters a mutation
lifecycle, even to create an empty plan.

For unchanged CLI payload, workspace bytes, and explicit input, Doctor resolves
the same workspace, runs the same domain checks, preserves the same evidence,
orders the same findings, and forms the same semantic result. It stores no
session, report, graph, proposal authority, cache, or historical baseline.

Read one ownership snapshot for all three sets of claims and apply the shared
[ownership and target checks](../../shared-operation-contract.md#ownership-and-target-checks). Keep Library checks
in the workspace and entry domain. Treat old state files as normal workspace
content and ignore them for diagnosis. The lock contains no plan, runtime
journal, operation history, recovery evidence or session.

## Request Resolution

Use one resolver for the [Doctor syntax](interface.md#syntax).

1. Validate the request under the shared global flag rules. Reject unknown
   flags, malformed or conflicting values and all Doctor operands and local
   flags, even in terminal modes.
2. Resolve valid terminal requests before any workspace or domain work.
3. Otherwise apply [workspace selection](interface.md#workspace-selection)
   without searching for a marker, route or file.
4. Form one complete diagnostic request. No input grants permission to write.

## Workspace checks

Check the selected directory's lexical and physical limits before using any
workspace facts. If that fails, keep the blocked result and the fixed domain
identities, and report dependent domains as blocked. Never assume an empty workspace, an installation or a complete
set of routes.

For a valid directory, the stage records whether the main root, the Loader, and
other required entry evidence are present and readable. A safely absent
installation is a fact. The Framework lifecycle domain may report an absent
installation informationally, while missing evidence needed for another domain
remains incomplete or blocked.

Check only the declared workspace, supported Open Forge sources, recognized
lifecycle and recovery evidence and [contained local references](interface.md#local-reference-boundary).
Apply the same containment checks to explicit Repair relinks.

## Domain order

Run the six stages in the [public domain order](interface.md#purpose-and-boundary).

Every stage produces a domain report, even when a prerequisite is unavailable.
The scheduler passes safe established facts forward, but it does not use a
broader scan to hide a missing prerequisite. A dependent domain explicitly marks
its own coverage as `incomplete` or `blocked`, records the limitation, and
retains any safe findings it could establish.

The domain order is part of the typed result and human and structured rendering.
Within a domain, findings are ordered by stable kind, typed subject, and
canonical location using deterministic ordinal comparison. Discovery timing,
filesystem enumeration order, modification time, severity, recommendation, and
human message do not select the order or an effect.

## Coverage and status

Record each domain's limits before checking it. Apply the [coverage and
resolution rules](interface.md#coverage-severity-and-resolution). Count a
check as complete if it ran or established safe absence. If you can't confirm
a required identity, containment, authority or other safety condition, mark
the domain `blocked`. Never count an unavailable value as zero or treat an
unknown item as known.

Combine all six reports using the [status conditions](interface.md#statuses-and-headlines).
If a required workspace or domain check is unsafe, `blocked` takes precedence
over `incomplete`.
Invalid input stops before domain work. Handle caller cancellation and
interruption as `cancelled` under the shared interruption rules. With complete coverage,
only actionable warnings or errors produce `completed-with-warnings`.
Severity and resolution never change coverage. A complete domain can still
have guided candidates or safe-exact proposals.

## Findings and proposals

Build one [typed finding](interface.md#finding-contract) from current facts.
Use its resolution lane to describe a possible next step. A proposal can't
run or grant lasting permission. A guided candidate needs a choice in a wizard
or exact input.

For `safe-exact`, current facts must establish one effect that keeps the
same meaning. Store its expected state, intended state, affected area,
verification condition and recovery requirement in the proposal. If any
of these five facts is missing, don't offer it.

## Workspace and entry

Read included targets from Loader Entries and registrations from settings
`roots`. The Loader controls loading. Use the included file findings
without changing rows, registrations or files. With no included rows,
absent or empty `roots` leave diagnosis unchanged.

The first stage establishes the selected workspace, main-root boundary, Loader,
recognized entrypoints, source identity, parse coverage, root reachability, and
detached facts. It derives source IDs from current paths for evidence only. It
does not make an ID authoritative, routed, managed, or safe to mutate.

Apply the [workspace catalogue](interface.md#workspace-and-entry) to these facts.
Keep all paths for a source ID collision. Never break a tie by path order,
file kind, depth, generated order or likely intent. Don't prefer an entrypoint
by filename when compatibility forms compete. Distinguish safe absence of an
installation from a required source you can't read or parse. Absence alone
never justifies a route or entry repair.

### Workspace Library subcatalogue

If Library ownership is unavailable, report `library.ownership-observation`.
Coverage of that check is complete. Start no inventory and infer no mappings.
Registered sources and destinations still have independent coverage.

For each readable ownership catalogue, establish canonical lexical and physical
containment and an ordinary source root with safe real ancestry,
then attempt a complete eligible inventory for every named source root. Those
registered source roots are the complete declared Library coverage. If any
inventory or required source fact is unavailable, Doctor emits
`library.inventory-incomplete`, marks Library coverage incomplete, and never
silently narrows the inventory, treats a safe prefix as complete, or infers
source additions or retirements. Doctor never enumerates an unregistered source
root.

For each registered mapping, observe the destination entry with no-follow
logical parent/leaf/raw-target identity. Report current exact relative-file
links, missing destinations, dangling expected links, retargeted links, path or
ownership collisions, and unavailable or unsafe facts. Unsupported link
capability is reported only from an already proven typed fact; Doctor does not
probe or create a link. Destination-derived automatic source IDs remain
separate from the Library management ID. External destinations retain explicit
paths and null automatic source IDs under the existing source-reference grammar.

Library mapping identity ignores only separator differences in supported
relative link targets. Apply the [Library findings](interface.md#workspace-libraries)
to unreadable Windows links and verified residuals. Never infer identity
or intent from a filename or path. Keep Library and Extension collisions separate as blocked or manual
ownership findings.

Only complete inventories and mapping facts can establish safe projection
drift. With complete coverage, missing or changed registered projections
produce `completed-with-warnings`. Malformed, aliased, colliding or otherwise
unsafe identities block diagnosis.

## Recovery checks

The stage enumerates exact deterministic final and draft names directly under
the selected workspace bucket. It performs at most one semantic integrity check
per exact named final ZIP: source-generated current schema-v1 manifest decoding,
required immutable typed attribution validation, exact ordered entry names and
counts, declared lengths and hashes, and exact payload bytes. Keep every final
without valid attribution. Never migrate, rewrite, repair, delete, adopt or
infer one. Treat exact draft names as path-only evidence. Don't check draft
bytes or use them for attribution. A draft is never preparation. Payload
validation uses fixed bounded buffers and never extracts, discloses, renders,
logs, returns, retains, or materializes payload bytes.

The exact schema-v1 attribution vocabulary, valid producer/operation/subject
combinations, and required non-null workspace identity are defined by the
[Mutation And Recovery Technical Design](../../technical-designs/mutation-and-recovery.md#schema-v1-attribution-vocabulary).
Doctor accepts no unknown value or fallback attribution.

Keep recovery attribution as a typed producer fact beside the recovery models.
Never use an untyped collection, a Doctor enum or a presentation dependency. Only the [Framework comparison](#framework-recovery)
can use that attribution for Framework lifecycle diagnosis. The recovery
stage itself never acquires `WorkspaceLockLease`, checks live targets,
classifies target state, infers activity or binds another workspace bucket.

Use only the four [recovery findings](interface.md#recovery-and-residual-state).
Keep diagnosis, manual decisions and blocked repairs separate from typed
Cleanup actions. General Repair never deletes or restores
a recovery bundle.

## Routes and navigation

The route stage derives current authored topology and metadata, resolves base and
overwrite relationships as one logical source, and compares the expected
generated navigation with the current bounded generated region. Authored
filesystem and metadata facts are authoritative for the comparison. Current
generated lines do not define topology or provide metadata fallback.

Generated-navigation comparisons use the recorded route-sharing policy: private
child rows and private region targets are excluded, while shared entrypoints
remain checked. Full local metadata and reference diagnosis remains available.
Absent policy retains legacy comparisons; an unreadable or invalid existing
policy makes applicable generated comparisons unavailable, never empty or
current. Policy acquisition preserves the fixed domain schedule.

The stage validates optional `applyTo` metadata independently of required
ordinary metadata completeness. It reads declarations at both the frontmatter
root and scoped `open-forge` mapping when present, including a root declaration
beside a scoped mapping. Equivalent normalized declarations form one condition.
Conflicting or malformed declarations use the existing
`workspace.frontmatter-malformed` finding. This check includes recognized
native Skills and ordinary sources missing required `description` or `tags`.
Doctor validates pattern syntax and declaration consistency, not current
filesystem matches. A valid pattern with no current matching file is not a
finding.

Apply the [route catalogue](interface.md#routes-metadata-overwrites-and-generated-navigation).
Keep all conflicting compatibility forms. Don't infer a parent, root, route membership, rule,
description, title or tag. Never treat an overwrite as an independent source
or generated child.

For each generated entry, compare presence, membership, order, destination,
description, tags and `applyTo` separately. Only suggest Index for an entry
when the route and authored metadata are valid. A README catalogue can use its
heading and have no tags. Missing frontmatter alone needs no repair, and neither
does a README that starts with a logo or an HTML title instead of a level-1
heading. A private note needs no metadata at all: no list shows it, and Index
leaves it alone.

Compare generated regions only on the Loader and recognized entrypoints.
Keep findings for malformed or unavailable hosts. Ordinary Markdown leaves
provide child metadata and reference facts without requiring a generated region.

Take from the shared planner which lines are a person's own, and compare only the
others. Index keeps a person's line, so a finding that sends them back to Index
would never end. If the file such a line links to is missing, report a broken link.
A list that Index keeps although one line can't be read is malformed. Name that line.

Only Index handles generated drift. Route operations or manual decisions
handle route authoring, topology, metadata and overwrite intent. Repair never
takes on these findings, including missing or duplicate Entries headings.

## Local references

Apply the [shared link scope](../../shared-operation-contract.md#link-scope)
before candidate, cycle, repeated-link and finding formation. Retain ignored
counts separately. Missing listed paths produce the warning finding and
manual next action defined by the Interface, without changing link coverage.

The local-reference stage inspects authored local reference occurrences within
the accepted contained workspace boundary. It records source path and location,
raw destination, target path or identity when available, fragment, target kind,
physical containment, parsing status, and provenance. It does not fetch external
URLs, follow a target into another scan, or turn a link edge into route or
authority meaning.

For [comment links](../shared/source-references/interface.md#comment-links),
report the exact location of missing targets and failed fragments. Keep Git
evidence and confidence for moved targets separate from weak matches.

Apply the [local reference catalogue](interface.md#local-references).
Check for a missing target before checking the fragment. A trailing slash
marks an explicit folder destination. Don't collect candidates or rename
evidence for a missing folder. Keep the authored destination for failed
non-Markdown line and symbol checks. Don't drop a component to make it
eligible for automatic repair.

For `reference.same-target-encoding`, offer `safe-exact` only when the same
target and exact canonical authored bytes are certain. A fragment correction
also needs one exact fragment.
Use the [maintenance rules](interface.md#forgiving-maintenance) for editable
spans, protected files, images and generated Entries. Keep managed and native
package sources and targets protected. Use only the four [candidate bases](interface.md#candidate-evidence)
for guided matches. Never combine several weak reasons into a strong match.

## Framework lifecycle

Use the [Framework findings](interface.md#framework-lifecycle) for managed
targets, bridge and root regions, ownership conflicts and payload defects.
Check embedded payload availability independently of ownership. Never select
a replacement for an unsafe bridge or root region.

### Mixed lifecycle state

For `framework.partial-lifecycle` and `extension.partial-lifecycle`, use the
same target comparison within one exact trusted declared managed subject or set.
At least one expected member must be current and at least one other must be
non-current. Report only the mixed state, as a warning. It tells you nothing about
operation history, transition intent or recovery attribution. Your own edit to one
managed file causes it, and so does a newer CLI. Keep every applicable
`managed-missing` and `managed-changed` finding for the same domain.

### Framework recovery

`framework.partial-recovery` requires one semantically verified current-v1
final. Its immutable typed attribution must identify the Framework producer,
its exact operation and a typed subject `{kind, identity}`. Its kind must be
`workspace` and its identity must match the selected workspace key. Mixed lifecycle state alone isn't enough.

A neutral producer compares every ordered existing-target entry
(`Replace`, `ReplaceGeneratedRegion` or `Delete`) with its recorded prior
and intended states. For a file match, the workspace must contain a safely
observable ordinary file with the exact recorded length and lowercase SHA-256
for that state. If the intended state is absence, confirm absence safely.
An unavailable file doesn't count as absent.

Evaluate each verified Framework final independently in deterministic catalogue order.
Never rank or combine entries from different bundles or pick a winner.

| Comparison                                                                                                       | Result                                                                                      |
| ---------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| Every entry safely observable, at least one matches prior, another matches intended and none is third or unknown | `framework.partial-recovery`                                                                |
| All intended                                                                                                     | No finding. Consistent with a completed operation.                                          |
| All prior                                                                                                        | No partial finding. Consistent with an unapplied or fully restored operation.               |
| Unavailable, unsafe, non-ordinary, third, unknown or mismatched state                                            | Incomplete or blocked coverage or another applicable exact finding. Never partial recovery. |

The finding compares current state to recovery evidence. It doesn't establish
that recovery took place. Never infer state or attribution from a GUID, path,
filename, command text, ordered entry or untrusted bytes. The producer can
expose only the finite comparison states or bounded evidence. No payload
bytes enter Doctor output.

## Extension lifecycle

The Extension stage reads lock ownership, current manifests, dependencies,
source content, bridge, and registration evidence without any mutation. Current
source reads retain their exact declared source and safety checks. Unavailable
sources do not erase readable owner IDs or paths; they make intended comparison
unavailable. A readable empty Extension claim set needs no warning.

Apply the [Extension findings](interface.md#extension-lifecycle) without
choosing a package, record, version or dependency order. If a source or
catalogue is unavailable, keep the installed facts you can read. Mark the
source-dependent check incomplete. Never substitute another source. Use the same
[mixed lifecycle check](#mixed-lifecycle-state) as for Framework files.

### Bridge registration

For `extension.bridge-registration`, form one typed result per lifecycle-owned
routed Extension payload target whose reviewed source establishes exactly
one ordinary generated parent `Entries` registration. Check the content only
when you can read it.

1. Take target identity and owners from lifecycle facts.
2. Use the exact reviewed source bytes and metadata to determine the routed role.
3. Use neutral generated navigation to find the parent host and expected entry.
4. Compare the generated entry. Record whether it's current, missing,
   unreadable or inconsistent.

If the source is unavailable, mark source-dependent coverage `incomplete`.
If the mapping is ambiguous, mark it `blocked`. Never infer a missing role.
Task 16 reports this finding from the facts accepted by Task 17. Every
Extension finding requires its producer's current facts.

Neither legacy `open-forge.extensions.json`, package-source manifests, broad
primary-content recursion, payload/path/byte resemblance, nor Framework bridges may
substitute for producer facts. Static CLI composition is wiring only and cannot
manufacture observations; dependency injection and a runtime registry are not
observation substitutes.

The accepted bridge-registration observation changes no Extension manifest or
lifecycle field or schema. It adds no compatibility path, provider bridge,
symbolic link, registry, dependency injection, fuzzy path, or content inference.

Only the respective Framework and Extension lifecycle contracts define
their mutation syntax and effects. Doctor can report typed next actions,
but never runs or authorizes them.

## Result and presentation

After all six stages finish or record their boundaries, Doctor forms one typed
result containing the workspace and selection method, explicit read-only mode,
ordered domain reports, lifecycle section trust and source-availability states,
coverage and limitations, counts, findings, candidates and proposals, typed next
actions, and aggregate semantic status. Human and JSON
renderers consume that result without rerunning diagnosis.

Keep the typed Library record, registered roots, inventories, links, subjects
and any safe-exact residual evidence in `workspace-entry`.

The typed diagnosis is intrinsically read-only: `ReadOnly` is always `true` and
`ChangesMade` is always `false`; callers cannot supply alternative values. The
JSON projection emits those same required boolean values.

Aggregate and per-domain resolution and severity counts retain one typed
availability coordinate for every lane. The coordinate uses the shared
`OperationalValueState` values `available`, `unavailable`, and
`not-applicable`, with a nonnegative value only for `available`; unavailable or
not-applicable counts remain `null` rather than being converted to zero.

Render the [structured result](interface.md#structured-output) and
[text report](interface.md#human-output) from these facts. Keep command data
separate from the shared envelope. Keep every command-local object,
array and nullable member in the typed result. Use `null` only for unavailable or
inapplicable facts. Keep the order of domains and findings.

For JSON member presence, use the [detail levels](interface.md#json-data-by-level).
Omit categories and lanes below their required levels. Keep an empty candidate
array when there are no candidates. Use `null` for unavailable nullable values.

No renderer creates a health score, percentage, recommendation authority, or
new finding. Detail selection cannot change domain selection, coverage, finding
order, or status.

## Read-Only Safety

Doctor performs no persistent effect. It does not write authored files,
generated navigation, workspace settings, ownership locks, recovery bundles,
temporary files, reports, sessions, or caches. It does not remove or restore
recovery bundles or drafts, invoke a public command, or acquire mutation authority
through an interactive or structured renderer.

Use bounded payload streaming only to check lengths and hashes.
Never infer activity from the persistent workspace lock file.

Library checks are equally read-only and no-follow. They never invoke a Library
or Extension operation, create or remove a projection, read source-target bytes,
enumerate an unregistered source root, adopt an unregistered link, probe link
capability, or delete or restore a Library residual.

A repeated unchanged invocation never creates a synthetic no-op. Never hide
an incomplete or blocked fact with a broader scan, fallback target, severity
rule or recommendation.

## Behavioral Conformance

The [public verification cases](interface.md#public-verification) are mandatory.
A conforming implementation must also pass the following checks.

- Use a single request resolver and run fresh checks in the fixed order.
- Keep domain, kind, subject and location order independent of filesystem
  enumeration and messages.
- Keep route, metadata and overwrite checks separate from changes to routes
  or generated navigation. Test both equivalent and conflicting root and
  scoped `applyTo` declarations, and malformed patterns on Skills and sources
  missing required metadata.
- Test local references without network or fuzzy selection. Verify that
  coverage, severity, resolution, candidate, proposal, provenance and next action
  stay independent.
- Check every readable registered Library root without scanning unregistered
  sources, invoking Library commands, probing link capability or adopting links.
- Check all four text levels and JSON against one typed result. Include the
  minimal warning rows, severity filters, JSON detail levels and output streams.

Direct tests should check requests, limits, domains, findings, order and
status. Focused integration tests should use real temporary workspaces with
malformed, ambiguous, detached, recovery, link, lifecycle and ownership evidence.
The CLI Architecture defines the parser, filesystem abstraction, hashing
constraints and AOT process. Follow the [Gate 5 requirements](../_contracts.md#implementation-evidence) including package journeys.

## Forgiving Maintenance

Consume shared ordinary-file completion eligibility, root-chain eligibility and proven rename facts. Do not derive action from message text. A missing-field or gap finding is targeted Index only when that selected operation can complete it. Excluded or detached roots, managed sources, native packages, unsafe boundaries and unavailable required reads keep their actual limits and useful actions.

Before counting missing-target candidates, evaluate all strong identity
evidence. One unique strong candidate yields `reference.target-renamed`
and an exact proposal. Current or HEAD stale Entries can establish former metadata identity
but never current topology. Use the [rename and move evidence](../../technical-designs/forgiving-maintenance.md#rename-and-move-evidence)
and the Interface's maintenance rules to choose the finding.

Shared comment-link history adds suggestions. It doesn't replace a retained unique
rename proof or change that proof's safe-exact resolution.

Deduplicate malformed metadata by physical source. Keep the exact edit and
Index action. Choose one [Next action](interface.md#next-rules) and verify
the full sequence with a clean Doctor result. The Interface and
[wire inventory](../../technical-designs/forgiving-maintenance.md#safety-and-wire-inventory)
define the exact text, codes and added evidence values.

If Git times out, follow the Interface's retry rule without a manual edit
suggestion. Other unavailable optional Git evidence doesn't stop independent
checks or create persistent state.

## Related Current Sources

- [Doctor Command Contract Set](_doctor.md)
- [Repair Behavior Contract](../repair/behavior.md)
- [Repair Interface Contract](../repair/interface.md)
- [CLI Command Contract Set — Behavior Contract](../../command-contract-set.md#behavior-contract)
- [Global CLI Flags Behavior Contract](../shared/global-flags/behavior.md)
- [Global CLI Flags Interface Contract](../shared/global-flags/interface.md)
- [CLI Source References Behavior Contract](../shared/source-references/behavior.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Human Finding Groups

Human presentation may group findings by their complete typed subject within a
domain and show equal supporting facts once. Grouping does not alter diagnosis,
severities, resolution lanes, counts, proposals, actions, or the stored finding
order. Distinct locations and subject identities remain distinct even when their
human path text is identical. Candidate selection is never inferred by rendering.
The Interface defines the readable labels and detail-level boundary.

## Generated-navigation action identity

Use the known catalogue path from the generated region or entry. For an
independent overwrite entry, use the containing catalogue from the shape
check, never the related overwrite path. Follow the [Index advice](interface.md#targeted-generated-navigation-advice)
for missing entry identity, formatting and quoting. Building and rendering
this advice never reads the filesystem or widens Index selection.
