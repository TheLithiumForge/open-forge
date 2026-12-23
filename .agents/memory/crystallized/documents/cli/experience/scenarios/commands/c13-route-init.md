---
open-forge:
  description: "route init: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# route init: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `route init` [Interface](../../../contracts/route/init/interface.md) and [Behavior](../../../contracts/route/init/behavior.md).

**Goal:** Create a usable routed scope without learning every entrypoint convention first.

## C13-01

**Situation:** New chain

**Disposition:** Added.

### Starting point

guidance exists; team and new-topic do not.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic
```

### Expected result

Create the missing entrypoints and navigation in the requested chain, clearly marking any authoring still needed.

### Verification

Inspect every new entrypoint, bounded parent-list edit and placeholder; do not claim invented descriptions are finished content.

## C13-02

**Situation:** Already initialized

**Disposition:** Added.

### Starting point

The complete requested chain already exists and its navigation is current.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic
```

### Expected result

Say the route is already initialized and nothing needs changing.

### Verification

Compare exact bytes and verify no duplicate entries or needless metadata normalization.

## C13-03

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use the new-chain starting state on a fresh copy.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic --dry-run
```

### Expected result

Show the entrypoints and parent navigation that would be created or updated, with no writes.

### Verification

Compare the entire route tree and recovery inventory; future-tense scaffolding must not appear on disk.

## C13-04

**Situation:** Framework scaffold

**Disposition:** Added.

### Starting point

W1 has the required current Framework; select a non-root Framework scope supported by --framework.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init memory/release-notes/working --framework
```

### Expected result

Create only the requested scoped Framework scaffold and explain what still needs authoring.

### Verification

Compare the bounded scaffold with its intended source; no installation of unrelated categories.

## C13-05

**Situation:** Explicit metadata

**Disposition:** Added.

### Starting point

The final target is absent and intermediate scopes also need scaffolding.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic --description "Team topic guidance" --tag=Guidance
```

### Expected result

Apply supplied metadata to the final target, not as misleading copied descriptions of every ancestor.

### Verification

Inspect intermediate and final metadata separately and verify ordered parent entries.

## C13-06

**Situation:** Invalid target

**Disposition:** Added.

### Starting point

Use a target containing a forbidden parent-traversal segment.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/../outside
```

### Expected result

Reject the target without normalizing it into a different authorized location.

### Verification

Inspect all possible affected paths for zero effects and no scope escape.

## C13-07

**Situation:** Invalid metadata

**Disposition:** Added.

### Starting point

The target is valid but its explicitly supplied description is empty.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team --description ""
```

### Expected result

Explain the invalid metadata without creating a partial route chain.

### Verification

Verify every missing entrypoint remains absent; a supplied invalid value is not equivalent to omission.

## C13-08

**Situation:** Framework not installed

**Disposition:** Added.

### Starting point

W0 has no installed Framework, but the request explicitly selects Framework scaffolding.

Fixture: `W0`.

### Steps

```text
open-forge route init memory/release-notes/working --framework
```

### Expected result

Explain that Framework installation is required; do not silently install it.

### Verification

Verify no .agents controls or partial scope were created and the proposed next action names installation.

## C13-09

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) while the requested new chain would otherwise be valid.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic
```

### Expected result

Preserve the chain.

### Verification

Verify no newly created directories or entrypoints.

## C13-10

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Cause a reproducible failure after one created entrypoint in a multi-effect chain.

Fixture: `ROUTES`.

### Steps

```text
open-forge route init guidance/team/new-topic
```

### Expected result

Report completed and unfinished parts accurately, with recovery where it exists.

### Verification

Compare every entrypoint and parent list; never label the full chain initialized when it is not.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C13-11

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Interrupt before the first actual entrypoint effect.

Fixture: `ROUTES`. controlled fixture required.

### Steps

```text
open-forge route init guidance/team/new-topic
```

### Expected result

Report cancellation without claiming the chain was created.

### Verification

Verify signal timing and exact filesystem preservation; test mid-effect interruption separately.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C13-S04

**Situation:** Outcome 04

**Disposition:** Deferred; not selected yet: no recovery fault.

## C13-S05

**Situation:** Outcome 05

**Disposition:** Added.

### Starting point

See the state, expected result and verification of an [unavailable required input](_commands.md#unavailable-required-input).

Fixture: `ROUTES`. controlled fixture required.

### Steps

```text
open-forge route init guidance/team/new-topic
```

## C13-12

**Situation:** Route Init in a root workspace scaffolds root metadata

**Disposition:** Added. Initialize a missing route chain in the workspace's selected form.

### Starting point

ROUTES explicitly selects root. Guidance is exposed, but `guidance/team/new-topic` and its intermediate scope do not exist. Record existing parent bytes and settings.

Fixture: `ROUTES`, with a valid existing root and no target collision.

### Steps

```text
open-forge route init guidance/team/new-topic --description "Team topic guidance" --tag Guidance --tag Team
```

### Expected result

Route Init creates the missing entrypoints with root Open Forge metadata and projects bounded navigation for the resulting chain. Supplied description and tags apply only to the final target. Intermediate draft scaffolds retain their ordinary `NeedsAuthoring` meaning and informational result. Existing entrypoints keep their metadata form and authored content outside generated changes. The saved root preference is unchanged.

### Verification

**State:** Inspect each created entrypoint's root fields, required headings, and generated region. Compare final metadata with the explicit values and intermediate metadata with the ordinary draft scaffold. Check settings and all preserved parent bytes outside `Entries`.

**Output:** Check created paths, generated effects, and any authoring information against the actual chain. Do not treat supplied final metadata as completing the intermediate drafts.
