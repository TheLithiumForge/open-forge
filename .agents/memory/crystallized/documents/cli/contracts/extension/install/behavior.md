---
open-forge:
  description: Accepted technology-neutral Extension install behavior for source-universe closure, ownership establishment, and initial force
  responsibility: Define install's deterministic package resolution, complete plan, lifecycle publication, verification, recovery, and conformance
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Install, Behavior, Dependency, Ownership, Safety, Recovery, CurrentTruth]
---

# extension install Behavior Contract

The `extension install` Behavior contract defines how the CLI checks each selected package and dependency before writing files.

See the [Extension rules](../_extension.md#shared-rules).

Install verifies file changes before it writes the selected package receipts.
For package selection and initial force, see the [Interface](interface.md).

## Persistent Exclusions

Read the [removal settings](../../remove/interface.md#keep-removed-and-restore)
before forming the complete installation plan. Invalid or unavailable settings block before permission approval; a missing settings file means no saved exclusions. An explicitly selected package or
required dependency in `removedExtensions` blocks the request, including when
that dependency is already installed. Check the complete dependency closure
before narrowing the set of packages needing changes.

Exclude canonical file, directory and category destinations from content,
generated-region and new-ownership planning. Preserve existing excluded bytes
and claims. If selected content needs a missing excluded ancestor, report the
structural blocker instead of restoring it. Force and automatic mode do not
clear exclusions. Revalidate the exact settings observation under the lease.

Keep each selected package and required dependency in the verified installation
receipt even when exclusions suppress every file it contributes. Such a package
has an empty path list and retains its actual dependency list. Its installed
identity appears in the install summary and Extension List, and remains readable
by Extension Update and Doctor. Do not claim or deliver excluded destinations.

## Ownership Source

Follow the [receipt rules](../_extension.md#ownership-receipts). Compare
selected targets with source content rendered in the workspace's frontmatter
form. Invalid settings keep their invalid or unavailable result.
Recheck the lock even when its contents won't change.

## Complete Typed Flow

```text
validated command and package selection
  -> exact workspace and one source universe
  -> Framework anchor, route-host facts, and bounded projection coverage
  -> manifests, stable IDs, dependency closure, and package paths
  -> current lifecycle, ownership, and semantic facts
  -> intended authored topology and generated projection
  -> one dependency-first complete plan
  -> preflight
  -> dry-run or application
  -> expected-state revalidation
  -> dependency-first target and generated effects with per-effect verification
  -> intended target-topology verification
  -> Extension lifecycle publication and verification as the last workspace file effect
  -> final target, Extension lifecycle, and unchanged Framework reread
  -> recovery-disposition reporting
  -> one typed result
```

No effect begins until all selected roots, dependencies, ownership sets, route
hosts, generated boundaries, recovery-bundle, verification, and preservation
facts pass. An unrelated readable malformed ordinary-metadata host outside
the selected package's affected ancestor closure may be recorded as an
unavailable projection host; it does not remove any other available topology
projection or effect and does not authorize a selected-only topology rewrite.
The operation never applies a safe subset around a blocked dependency or path,
and never skips an unreadable, unsafe, selected/affected, native Skill, or
required malformed boundary.

## Typed Callable Boundary

The command uses the existing closed shell operation delegate exactly as
`CliOperation<ExtensionInstallRequest, ExtensionInstallResult>`. Its directly
callable operation entry is equivalent to:

```text
ValueTask<ExtensionInstallResult> ExecuteAsync(
  ExtensionInstallRequest request,
  CancellationToken cancellationToken)
```

`ExtensionInstallRequest` is one immutable command-local value containing, in
order, these exact typed members:

```text
CliWorkspace Workspace
ExtensionInstallMode Mode
IReadOnlyList<string> RequestedIds
bool All
string? SourcePath
bool Force
bool Automatic
bool AllowInteraction
```

`ExtensionInstallMode` has only `Apply` and `DryRun`. `RequestedIds` is a
non-null immutable ordered snapshot. Empty requested IDs and `All = false`
preserve an unresolved selection for the operation to resolve through
single-package inference, the bounded prompt, or an `invalid-input` result. The
request carries no parser object, writer, stream, service collection, registry,
or context bag.

`ExtensionInstallResult` implements the shared non-wire `ICliCommandResult`
boundary and contains the exact command identity `extension install`, one shared
semantic status, genuine workspace presence, one shared next action or `null`,
and the fourteen ordered command-local facts defined by the Interface Contract.
Its exact typed members are:

```text
string Command
CliSemanticStatus Status
CliWorkspace? Workspace
CliNextAction? Next
ExtensionInstallMode Mode
bool Force
bool Automatic
ExtensionInstallSelection? Selection
ExtensionInstallSource? Source
IReadOnlyList<ExtensionInstallPackage> Packages
ExtensionInstallFramework? Framework
ExtensionInstallFootprint? Footprint
IReadOnlyList<ExtensionInstallEffect> Effects
ExtensionInstallGeneratedNavigation? GeneratedNavigation
ExtensionInstallLifecycle Lifecycle
ExtensionInstallRecovery Recovery
ExtensionInstallVerification Verification
IReadOnlyList<ExtensionInstallFinding> Findings
```

The command-local fact types are `ExtensionInstallSelection`,
`ExtensionInstallSource`, `ExtensionInstallPackage`,
`ExtensionInstallFramework`, `ExtensionInstallFootprint`,
`ExtensionInstallEffect`, `ExtensionInstallGeneratedNavigation`,
`ExtensionInstallLifecycle`, `ExtensionInstallRecovery`,
`ExtensionInstallVerification`, and `ExtensionInstallFinding`. Collections are
immutable and non-null. The nullable atomic facts remain nullable rather than
using plausible placeholder data.

Human, JSON, diagnostic, status, next-action, and process-completion projection
all consume that one result. The JSON document is a concrete source-generated
projection of the same fields and is never the operation or shell interface.
No dependency injection, service locator, reflection, runtime registry, generic
operation engine, or untyped command-local state participates in this boundary.

## Request, Workspace, And Source Resolution

Validate the [selection and flags](interface.md#selection-and-flags) before
resolving the [package source](../_extension.md#package-sources). Reject
unknown options, Framework-group forms and terminal-mode conflicts. Keep automatic mode,
force and dry-run independent.

If selection is unresolved, use the [wizard rules](interface.md#automatic-and-wizard-behavior).
Resolve the required dependencies
before presenting them. For a missing `content/` directory, emit
`extension-install.package-content-missing` and follow the
[package layout result](../_extension.md#package-layout).

## Framework Anchor And Route Hosts

Check the [Framework anchor and route hosts](../_extension.md#target-safety).
An unavailable required fact, including a safely absent main root, gives
`incomplete`. An unsafe or ambiguous one gives `blocked`. Neither permits writes.

Only skip an unrelated readable host with malformed ordinary metadata when
it lies outside the selected package's affected ancestor closure and the
other projections are independently safe. Keep its exact source, reason and
cause for the [Interface finding](interface.md#workspace-and-framework-anchor).

## Manifest And Dependency Closure

Under the future package rules, validate each selected manifest's ID, optional descriptive version, dependencies,
package path and source identity. Apply [dependency selection](../_extension.md#dependency-selection).
Keep selected roots, dependency edges and order in one result. Check every
target before effects. Only plan missing ordinary parents beneath the
workspace for permitted targets.

## Ownership And Publication

Publish the selected
Extension receipt only after dependency-first target and generated effects and
intended-topology verification. The planned lock is the final workspace file
effect; verify its exact intended bytes, including preserved Framework and
Library sections. Capture exact prior bytes for the same recovery bundle before
any replacement. An unchanged receipt writes nothing and its observed identity
is rechecked after application. A skipped unreadable lock write remains skipped.
Manual copying, idless packages, overlays, and external native Skills remain
unmanaged. Path, route, byte or semantic coincidence never adopts them.

Use the [shared comparison rules](../_extension.md#content-comparison)
for each selected target and all its owners.

## Intended State And Generated Projection

Form one hypothetical post-install workspace from current authored content plus
selected package/dependency payload effects, preserving user content, overwrite
companions, Framework regions and unrelated lifecycle facts. Compute
[generated navigation](../_extension.md#generated-navigation) from that state.

Include reviewed generated-region effects on already-installed dependency hosts.
Preserve their authored bytes when semantic identity matches the selected source,
and change only their Entries interiors. Each target has one final effect with
its original expected-state guard, including when package delivery also changes
that host. Managed source divergence retains its existing update boundary.

## Normal And Initial Force Planning

For each selected root and dependency:

- An absent safe footprint may be created dependency-first and becomes managed
  only after complete verification.
- An exact trusted managed installation is a verified no-op.
- A trusted managed changed, missing, retired, or source-divergent state is not
  updated by install. Return `blocked` with one update next action and no write.
- A recognized installed-only ID without embedded or selected source bytes is
  `incomplete`, not an exact no-op.
- A current exact destination occupied before management is eligible for force
  only with no trusted/competing owner, collision, marker ambiguity,
  containment, or recovery issue. Force replaces current source bytes and records
  the new verified state; it does not adopt old bytes.

Force never replaces managed divergence, deletes, adopts, changes ownership,
overrides a shared owner, repairs markers, or bypasses containment,
verification, or recovery. Automatic mode admits only safe absent/no-op effects
already selected by explicit IDs, `--all`, or the permitted single-package
manifest-ID inference; it never adds force or chooses among packages.

After checking the exact initial occupants, follow the Interface's prompt
order. Ask for final confirmation only after selection, any required permission
approval and any initial-force consent.

## Preflight, Dry-Run, Application, And Recovery

The complete plan contains package/dependency order, exact source and target
identity, current bytes and semantic facts, intended bytes, shared owners,
generated-region effects, any exact skipped projection observation,
Extension-section publication, expected-state guards, recovery-bundle
readiness, verification and preservation. Follow [lifecycle recovery](../_extension.md#lifecycle-recovery).
For ordinary content creation alone or a no-op, don't resolve recovery storage.
Missing, malformed, mismatched or colliding preparation for a required effect
blocks the plan.

Keep each skipped projection finding in the preview, application and verified
no-op result. Preview the complete closure, effects, preserved and conflicting
facts, generated projections and planned lifecycle publication.

Application revalidates every selected source, target, owner, route, marker,
containment, expected-state, recovery fact, and accepted skipped projection
observation under the lease before effects. The skipped source/host, reason and
raw cause must match exactly; a new skipped source, read failure, unsafe
boundary, or changed selected identity/body fails verification. All available
topology projections and selected package boundaries remain exact.
It then applies package target and generated-region effects in the exact
dependency-first plan order and verifies each effect. After those effects, it
verifies the complete intended target topology.

Only verified target topology permits Extension lifecycle publication. That
publication is the last workspace file effect and is verified before any final
success decision. The operation then freshly rereads every target, the complete
Extension lifecycle section, and the Framework lifecycle section. Success
requires exact target bytes and identity, exact Extension lifecycle meaning,
and unchanged Framework meaning. No recovery cleanup starts before all four
verification members are `verified`.

Only after the final reread can Install delete its verified bundle.
For a retained bundle warning, apply the [next-action rule](interface.md#recovery-boundary).
Keep concurrent changes intact.

## Result Formation And Conformance

Form one typed result containing selection origin, source universe, roots and
closure, Framework-anchor and route-host coverage, current/intended
facts, owners, effects, generated navigation, exact skipped projection findings,
lifecycle publication,
preservation, verification, recovery, status, and one next action. Human and
JSON renderers consume it once. Use the seven statuses and streams from the
Interface.

Completed-update rows describe verified effects only. A blocked result with no
effects applied never reports planned Entries changes as completed updates.

Test the [Interface cases](interface.md#non-goals-and-public-conformance).
Include unavailable ownership, dependency ordering, exact prompt outcomes, managed divergence,
Framework and Extension rereads, skipped projections, revalidation, partial
state without restoration, effect-free repeats, exact findings,
JSON/human parity and no package-source mutation.
