---
open-forge:
  description: "library sync: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# library sync: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `library sync` [Interface](../../../contracts/library/sync/interface.md) and [Behavior](../../../contracts/library/sync/behavior.md).

**Goal:** Make an existing Library match its complete current source without overwriting changed destination files.

## C27-01

**Situation:** Up to date

**Disposition:** Added.

### Starting point

Complete source inventory, registration and link targets already agree.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Say team is up to date and nothing needs doing.

### Verification

Compare links, source bytes, registration and directory inventory for zero churn.

## C27-02

**Situation:** Links added

**Disposition:** Added.

### Starting point

Add one eligible source file; all existing registered links remain current.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Add its corresponding relative file link and describe the new link.

### Verification

Verify exact source-relative mapping and preservation of existing links and source bytes.

## C27-03

**Situation:** Links removed

**Disposition:** Added.

### Starting point

Remove one eligible source file while leaving its registered destination link intact.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Remove the retired destination link only and report that source-driven change.

### Verification

Verify no source deletion and no removal of unregistered neighboring files.

## C27-04

**Situation:** Both

**Disposition:** Added.

### Starting point

Add one source file and retire a different source file in the same complete inventory.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Add and remove the respective links in one coherent sync, with accurate unchanged count.

### Verification

Compute added, retired and unchanged membership sets independently before comparing receipts.

## C27-05

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use the both fixture on a fresh copy.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --dry-run
```

### Expected result

Show the two proposed changes and no writes.

### Verification

Compare raw link targets, directory entries, registration, settings and local recovery.

## C27-06

**Situation:** Unknown id

**Disposition:** Added.

### Starting point

A readable valid ownership lock contains no team Library.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Explain that team is unknown rather than creating it from a matching folder.

### Verification

Verify no implicit attach or registration reconstruction.

## C27-07

**Situation:** Changed occupant

**Disposition:** Improved and added. A changed destination must be preserved while independent safe sync effects can remain useful.

### Starting point

Replace one registered destination link with an ordinary user file containing distinctive bytes. Add a different eligible source file whose unoccupied destination can be safely linked. Keep the complete source inventory, claims and all unaffected mappings readable.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

**Reviewed target:** Preserve the replaced ordinary file and name its exact path. Continue independently verified additions, restorations or retirements that do not depend on replacing that file. Retain the unresolved mapping and report partial completion without claiming the whole Library is current.

## C27-08

**Situation:** Registered link gone

**Disposition:** Added.

### Starting point

Remove one registered link while keeping its source file and complete inventory.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Restore the missing link and explain that restoration, with the declared warning outcome.

### Verification

Verify the restored raw relative target and distinguish this from an added source member.

## C27-09

**Situation:** Source unreadable

**Disposition:** Added.

### Starting point

A required source directory cannot be fully read.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Say sync could not establish the complete source inventory and leave all links unchanged.

### Verification

Verify no retirement inference or link deletion from a partial scan.

**Execution constraint:** `READ-DENIED`.

## C27-10

**Situation:** Permission required

**Disposition:** Added.

### Starting point

Revoke the saved grant for an owned destination outside .agents.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Explain that destination permission is required before synchronization.

### Verification

Verify ownership does not bypass revocation and no settings are saved implicitly.

## C27-11

**Situation:** No ownership record

**Disposition:** Added.

### Starting point

Remove the generated ownership lock while leaving source and links present.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C27-12

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during a genuine sync plan.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Make no link or registration changes.

### Verification

Verify all link entry kinds/targets.

## C27-13

**Situation:** Record invalid

**Disposition:** Added.

### Starting point

The ownership lock is malformed or uninterpretable.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Report the invalid ownership record and stop before any effect. Select no claim, keep unavailable counts unknown and do not invent an unknown-ID error. Preserve the malformed lock, every link and the source.

### Verification

Verify the unchanged workspace as for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C27-14

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail deterministically after one real addition or removal in a multi-change sync.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

Describe the completed portion, unfinished changes and actual recovery/publication state.

### Verification

Compare each link and registration against receipts; do not claim global synchronization or automatic rollback.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C27-15

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Reject final confirmation in a real terminal before any link effect.

Fixture: `LIB`.

### Steps

```text
open-forge library sync team
```

### Expected result

Report cancellation without changing links or source content.

### Verification

Record the prompt boundary and verify exact preservation; later cancellation has a separate truthfulness requirement.

**Execution constraint:** `TERMINAL`.

## C27-S06

**Situation:** Outcome 06

**Disposition:** Deferred; not selected yet: no recovery fault.

## C27-16

**Situation:** A retired registration has no deletable link

**Disposition:** Improved and added. Positive absence requires no deletion and should not block releasing an obsolete claim.

### Starting point

Start from a verified registration. Remove a source member and also remove its destination link. Complete source inventory proves retirement, but the registered link to delete is no longer present.

### Steps

```text
open-forge library sync team --automatic
```

### Expected result

**Reviewed target:** With complete source inventory and safely observed destination absence, release the retired mapping without a physical deletion. Continue other independently safe sync effects and distinguish claim release from deleted links. Unknown or unsafe destination state remains unresolved.
