---
open-forge:
  description: Accepted technology-neutral behavior for Extension catalogue scaffold planning, application, and verification
  responsibility: Define create's exact destination resolution, one scaffold plan, workspace no-op, safety, and typed result
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Extension, Create, Behavior, Catalogue, Mutation, Safety, CurrentTruth]
---

# extension create Behavior Contract

The `extension create` Behavior contract defines how the CLI checks the destination before creating a package.

See the [Extension rules](../_extension.md#shared-rules).

Create checks only the package destination. Other packages in the catalogue stay untouched.
For manifest options and defaults, see the [Interface](interface.md).

## Typed Flow

```text
validated ID, catalogue parent, and manifest options
  -> deterministic manifest
  -> exact catalogue and destination facts
  -> scaffold intended state
  -> one complete plan and preflight
  -> dry-run or application
  -> verification
  -> one typed result
```

The catalogue destination is the only subject. The CLI can parse and report
`--workspace` without using it in the plan.

## Request Resolution

1. Resolve terminal help/version before any catalogue work.
2. Validate [operands and manifest options](interface.md#syntax).
   Reject unknown options and collapse repeated `--automatic` and `--dry-run`.
3. Resolve missing inputs through the [wizard](interface.md#wizard-direct-and-automatic-behavior).
   Never fill gaps from a recommendation, the current directory, a workspace
   or a similar source.
4. Apply the manifest defaults and overrides before forming the plan.
   Sort dependencies by ordinal stable ID without checking their availability.

## Destination Facts And Plan

Resolve the exact catalogue parent from `--path` and prove its lexical and
physical identity. Any existing safely resolved ordinary directory is eligible,
including an empty directory. Do not require a marker or create the parent.
Ignore and preserve unrelated sibling files and package directories; inspect only
the exact `<catalogue>/<id>/` package destination and retain its exact physical
identity when it exists. Prove that it is contained by the catalogue parent and
that it is either absent or contains the exact intended scaffold. An exact
matching scaffold is a verified no-op. Any divergent, partial, additional,
unknown, or colliding occupant blocks the complete plan. Existing package bytes
are never adopted or overwritten.

Plan only the [scaffold](interface.md#catalogue-destination-and-scaffold)
with all five manifest fields in order. On a verified no-op, create no
timestamps or synthetic changes.

## Create-Only Safety And Verification

Preflight validates ID, destination, exact catalogue and destination physical
identity, parent containment, existing-state collision, expected state, and
verification. An unsafe, ambiguous or unavailable fact gives `blocked` or
`incomplete` for the whole plan.

Before an effectful apply, follow the [wizard's confirmation rules](interface.md#wizard-direct-and-automatic-behavior).
JSON and other non-interactive effectful applies require `--automatic`; without
it they do not apply and write nothing.

Dry-run and application share the same request, facts, plan, and preflight.
Dry-run writes no directory, scaffold file, recovery bundle, temporary artifact,
or lifecycle state and cannot claim application verification. It forms the same
pre-effect planning status as application but never produces an apply-time
`failed` or `cancelled` result because it performs no effects. A planning or
read failure and caller cancellation before effects retain their own event
meaning.

Application revalidates the exact parent and destination physical identities,
containment, expected state, and complete destination condition immediately
before effects. It creates the complete scaffold through the separate create-only
exact-destination path, performs no Replace or Delete, then verifies the complete
scaffold and destination.

On failure, stop new effects and preserve any concurrent or partial state; do not
restore, reverse, or compensate for an earlier create effect. A create or
verification failure is `failed`; caller cancellation without a stronger
failure is `cancelled`. A later invocation forms a fresh plan.

## Results And Conformance

Form one typed result containing exact catalogue/path, ID, resolved manifest,
mode, intended scaffold, effects or no-op, workspace-lifecycle unchanged fact,
verification, status, and at most one next action. Human and JSON renderers
consume it once.

The source-generated command-local JSON result emits `catalogue`, `destination`,
`id`, `manifest`, `mode`, `intendedEffects`, `appliedEffects`, `verification`,
and `workspaceLifecycleChanged` in that order. The manifest emits `name`,
`description`, `version`, and `dependencies` in that order. The final Boolean is
always `false`. Do not duplicate the shared envelope's command, status,
workspace, or next-action members.
Use the shared seven statuses and streams; `completed-with-warnings` is currently
unreachable for create.

Test the [Interface cases](interface.md#non-goals-and-public-conformance).
Also verify partial state without restoration, an unchanged repeat, result
parity, all statuses
and no implementation or shipping claim.

## Workspace Runtime Boundary

Extension Create keeps its separate create-only destination semantics. It takes no workspace mutation lock and creates no `.open-forge-state/` folder or recovery bundle.
