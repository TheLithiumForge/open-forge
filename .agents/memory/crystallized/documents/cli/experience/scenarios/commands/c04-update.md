---
open-forge:
  description: "update: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# update: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `update` [Interface](../../../contracts/update/interface.md) and [Behavior](../../../contracts/update/behavior.md).

**Goal:** Bring managed Framework content to the intended version while knowing what will be replaced or kept.

## C04-01

**Situation:** Up to date

**Disposition:** Added.

### Starting point

Owned files match the running bundle and no retired owned file exists.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Say the Framework is up to date and there is nothing to do.

### Verification

Compare all bytes and entries before/after; do not rewrite an unchanged lock.

## C04-02

**Situation:** Changed file replaced

**Disposition:** Added.

### Starting point

Edit one owned Framework file's meaning; make the running bundle's intended bytes independently available.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Replace the selected changed content and name the replacement. Do not promise all local edits are preserved by update.

### Verification

Verify intended result and the actual prior-content recovery boundary; preview first in the linked flow.

## C04-03

**Situation:** Missing file restored

**Disposition:** Added.

### Starting point

Remove one owned file, preserving its valid claim and intended source.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Restore and identify that missing file, without calling it a replacement of existing bytes.

### Verification

Compare restored bytes to the pinned intended file; ensure unrelated content is unchanged.

## C04-04

**Situation:** Retired kept

**Disposition:** Added.

### Starting point

Use VERSION-PAIR with one formerly managed path absent from the new bundle.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Keep the retired file by default and explain that it remains from an earlier version.

### Verification

Verify the kept path and its bytes, zero invented deletions and accurate kept count.

## C04-05

**Situation:** Retired pruned

**Disposition:** Added.

### Starting point

Use the same verified version pair; review which owned retired file is eligible for removal.

Fixture: `W1`.

### Steps

```text
open-forge update --prune --automatic
```

### Expected result

Remove only eligible retired owned content and name it explicitly.

### Verification

Verify unowned neighbors survive and pruning does not adopt them into the removal set.

## C04-06

**Situation:** Dry run changes

**Disposition:** Added.

### Starting point

Use a mix of one replacement and one restoration with no blocked target.

Fixture: `W1`.

### Steps

```text
open-forge update --dry-run
```

### Expected result

Show the concrete proposed effects using future tense and No files were changed.

### Verification

Compare the entire workspace and recovery inventory; match the later apply plan only while inputs remain unchanged.

## C04-07

**Situation:** No ownership record

**Disposition:** Added.

### Starting point

Remove the generated ownership lock, retaining matching and changed files.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Explain that update cannot establish its managed files and changes nothing. Do not infer claims from matching content.

### Verification

Verify no files are adopted, deleted or replaced; distinguish unavailable ownership from known empty ownership.

## C04-08

**Situation:** Confirmation unavailable

**Disposition:** Added.

### Starting point

Use a real change plan, redirected input/output and no automatic flag.

Fixture: `W1`.

### Steps

```text
open-forge update
```

### Expected result

Explain the missing confirmation instead of starting or hanging.

### Verification

Check invalid-input outcome in the output baseline and no effects; record the prompt-capability boundary.

## C04-09

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Use FAULT-AFTER-EFFECT during a two-effect update.

Fixture: `W1`. controlled fixture required.

### Steps

```text
open-forge update --automatic
```

### Expected result

Report the completed portion, stopped operation and actual recovery location or failure.

### Verification

Compare each reported effect against disk; do not state all files were updated or all prior content restored without proof.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C04-10

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Reject final update confirmation in a real terminal before writes.

Fixture: `W1`.

### Steps

```text
open-forge update
```

### Expected result

Report cancellation without implying an update happened.

### Verification

Verify exact pre/post equality; test post-effect cancellation separately.

**Execution constraint:** `TERMINAL`.

## C04-11

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

W1 is valid; provide an unsupported operation flag.

Fixture: `W1`.

### Steps

```text
open-forge update --not-an-option
```

### Expected result

Reject the argument without selecting an update.

### Verification

Verify parser failure does not publish a misleading domain JSON success.

## C04-S06

**Situation:** Outcome 06

**Disposition:** Deferred; not selected yet: no recovery fault.

## C04-S07

**Situation:** Outcome 07

**Disposition:** Added.

### Starting point

See the state, expected result and verification of an [unavailable required input](_commands.md#unavailable-required-input).

Fixture: `W1`. controlled fixture required.

### Steps

```text
open-forge update --automatic
```

## C04-S09

**Situation:** Outcome 09

**Disposition:** Added.

### Starting point

A planned owned target has changed into an unsafe linked-ancestry or other-owner conflict. Use the physical conflict, not just an invalid ownership lock.

Fixture: `W1`.

### Steps

```text
open-forge update --automatic
```

### Expected result

Name the target conflict and preserve the complete selected update.

### Verification

Verify no replacement, pruning or adoption across that boundary; apply the owning command’s ownership-observation rule separately.

## C04-12

**Situation:** Update delivers owned files in the workspace form, including a file left in the previous form

**Disposition:** Added. Reconcile owned Framework content with the selected metadata form.

### Starting point

W1 has trusted Framework ownership and independently available canonical sources. Its settings select root, but one eligible owned target remains scoped. Record a user-owned scoped note, overwrite bytes, Extension bytes, and settings bytes. In F28, the owned target is the edited scoped file that Configure kept.

Fixture: `W1`, with the root preference already saved before Update.

### Steps

```text
open-forge update --automatic
```

### Expected result

Update renders intended Framework content in root form and replaces eligible owned differences, including the file left in scoped form. Unlike Configure's bounded conversion, ordinary Update reconciles an edited owned Framework target with the intended payload. It preserves user-owned notes, overwrite companions, and Extension content outside root Update's scope. It never asks for the form or writes the settings key.

### Verification

**State:** Compare replaced bytes with independently rendered canonical payload and projected `Entries`. Check that settings and out-of-scope content remain byte-identical. In F28, record that the previously kept owned edit is replaced by the explicit Update, while the user note survives.

**Output:** Check replacement identities and counts against actual effects. Check that the selected form introduces neither a question nor a settings effect.
