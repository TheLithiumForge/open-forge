---
open-forge:
  description: "extension remove: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# extension remove: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `extension remove` [Interface](../../../contracts/extension/remove/interface.md) and [Behavior](../../../contracts/extension/remove/behavior.md).

**Goal:** Remove selected package ownership and eligible content while preserving shared files and unrelated dependencies.

## C23-01

**Situation:** Single package

**Disposition:** Added.

### Starting point

toolkit is installed, has no installed dependents and owns ordinary eligible content exclusively.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Remove the selected package's eligible effects and explain what was removed.

### Verification

Verify target absence and selected claim removal; source package and unrelated content remain.

## C23-02

**Situation:** Shared file kept

**Disposition:** Added.

### Starting point

toolkit and another installed package validly share one equal-content path.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Remove toolkit while explicitly keeping the shared file for its remaining owner.

### Verification

Verify shared bytes and surviving claims; do not call the file deleted merely because one claim was removed.

## C23-03

**Situation:** Missing file released

**Disposition:** Added.

### Starting point

One exclusively owned toolkit file is already absent but its claim is readable.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Release the claim and distinguish already missing from physically deleted.

### Verification

Compare pre/post directory entries and ownership; deletion counts must exclude nonexistent files.

## C23-04

**Situation:** Orphaned dependency

**Disposition:** Added.

### Starting point

Removing toolkit leaves base installed with no remaining dependent.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Remove toolkit, keep base and explain that the dependency is now unused.

### Verification

Verify base survives; do not silently cascade removal or call an orphan a blocker.

## C23-05

**Situation:** Dependent blocks

**Disposition:** Added.

### Starting point

another installed package still requires toolkit.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Name the dependent package and stop removal.

### Verification

Verify all files and claims remain and the next action does not bypass dependency safety.

## C23-06

**Situation:** Select prompt

**Disposition:** Added.

### Starting point

Use a real terminal with several installed packages; choose toolkit and approve its plan.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove
```

### Expected result

Show installed choices and honor the selected removal set.

### Verification

Record selection and confirmation; preserve unselected packages except explicitly documented shared-claim changes.

**Execution constraint:** `TERMINAL`.

## C23-07

**Situation:** No selection non interactive

**Disposition:** Added.

### Starting point

Redirect execution without package IDs.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove
```

### Expected result

Explain that a package selection is needed and do not default to all.

### Verification

Verify no hang or effects.

## C23-08

**Situation:** Not installed

**Disposition:** Added.

### Starting point

The readable ownership lock contains no toolkit claims.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Say there is no installed toolkit content to remove, without deleting similarly named unowned files.

### Verification

Compare known absent claims with untouched matching user paths; this is distinct from unavailable ownership.

## C23-09

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use a valid removal containing one deleted path and one shared kept path.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --dry-run
```

### Expected result

Show the removal and kept content in future tense with no writes.

### Verification

Compare targets, claims, settings and recovery inventory.

## C23-10

**Situation:** Permission required

**Disposition:** Added.

### Starting point

A selected owned external path no longer has an applicable saved destination grant.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Explain that removal still needs destination permission.

### Verification

Verify ownership does not bypass revocation and source-independent removal does not mean permission-independent removal.

## C23-11

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during an otherwise eligible removal.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Preserve content and ownership.

## C23-12

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Cause a deterministic failure after one real removal effect.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

Say removal stopped, identify removed and remaining items, and describe actual recovery.

### Verification

Compare file kinds, remaining claims and recovery; no false total removal or no-change statement.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C23-13

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Reject final removal confirmation in a real terminal.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension remove toolkit
```

### Expected result

Report cancellation and leave every package effect unapplied.

### Verification

Record the prompt and verify all claims and files are unchanged.

**Execution constraint:** `TERMINAL`.

## C23-S05

**Situation:** Outcome 05

**Disposition:** Improved and added. Removal must not require the original package source; the generic required-input recipe leaves that distinction unclear.

### Starting point

Use a valid selected toolkit ownership claim and an owned existing file whose prior bytes are genuinely unreadable for required recovery. Remove the original package source as a separate source-independence counterpart.

### Steps

```text
open-forge extension remove toolkit --automatic
```

### Expected result

**Reviewed target:** If a safely selected owned file or required reference/recovery input cannot be read sufficiently for this removal, name the fact and withhold dependent deletion. Keep unrelated independent facts visible. The missing original package catalogue alone does not prevent ownership-based removal.

### Verification

**Execution constraint:** `READ-DENIED`. Prove that the read is required for the selected effect, not for package source lookup.
