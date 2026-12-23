---
open-forge:
  description: "cleanup: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# cleanup: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `cleanup` [Interface](../../../contracts/cleanup/interface.md) and [Behavior](../../../contracts/cleanup/behavior.md).

**Goal:** See and remove eligible recovery leftovers without deleting source content or hiding partial removal.

## C07-01

**Situation:** Nothing to remove

**Disposition:** Added.

### Starting point

The selected workspace's complete recovery catalogue is empty.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

Say there is nothing to remove.

### Verification

Verify complete enumeration and no unrelated workspace's bundle was touched.

## C07-02

**Situation:** Two bundles one draft

**Disposition:** Added.

### Starting point

RECOVERY contains exactly two eligible complete bundles and one eligible incomplete recovery draft.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

List what was removed and use correct bundle/draft counts.

### Verification

Compare the external catalogue's exact entries and hashes; source files in the workspace must be untouched.

## C07-03

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use a fresh copy of the same recovery inventory.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup --dry-run
```

### Expected result

List proposed removals in future tense and finish with No files were changed.

### Verification

Verify all bundles, drafts and workspace bytes remain, including permissions/settings.

## C07-04

**Situation:** Damaged bundle

**Disposition:** Improved and added. One damaged candidate need not veto deletion of independently verified cleanup items.

### Starting point

One candidate is readable but structurally damaged, alongside a valid candidate.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

**Reviewed target:** Retain the damaged or unidentified candidate and explain it. Remove independently identified eligible candidates belonging to this workspace after their ordinary checks pass. Report removed and retained items separately without guessing ownership or deleting the unclear item.

## C07-05

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) while eligible cleanup candidates exist.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

Preserve every recovery candidate.

## C07-06

**Situation:** Store unreadable

**Disposition:** Added.

### Starting point

Deny enumeration of the required recovery store under the invoking account.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

Say the store could not be read completely and nothing was removed, once.

### Verification

Verify no deletions; distinguish unknown catalogue size from zero candidates.

**Execution constraint:** `READ-DENIED`.

## C07-07

**Situation:** Deletion failed partial

**Disposition:** Added.

### Starting point

Permit one eligible deletion, then cause a deterministic failure on the next candidate.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

State how far cleanup got, what remains and what could not be removed.

### Verification

Compare the external inventory with every receipt; do not promise all candidates remain after one was deleted.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C07-08

**Situation:** Cancelled partial

**Disposition:** Added.

### Starting point

Interrupt only after observing one completed deletion from a multi-candidate cleanup.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup
```

### Expected result

Report cancellation with the actual removed and remaining items, not Nothing was changed.

### Verification

Require a signal trace.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C07-09

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

Recovery state is otherwise valid; pass an unsupported positional operand.

Fixture: `RECOVERY`.

### Steps

```text
open-forge cleanup extra
```

### Expected result

Reject the input without enumerating or removing recovery items.

### Verification

Verify invalid-input exit, parser-stream behavior and unchanged recovery inventory.

## C07-S08

**Situation:** Outcome 08

**Disposition:** Deferred; not selected yet. A catalogue race without a reproducible cooperating-process boundary is an artificial state permutation.

**Required before reconsideration:** Show a permitted filesystem change between selection and guarded revalidation without bypassing the workspace lock.

## Task 86 Runtime Expectations

Observe both workspace and legacy stores. Each has separate coverage and deletion authority. An unavailable legacy store does not prevent eligible local cleanup. Retain unsafe or invalid candidates and report actual partial effects. Status and Doctor continue to report verified bundles.
