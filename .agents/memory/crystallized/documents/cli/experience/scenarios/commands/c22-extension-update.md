---
open-forge:
  description: "extension update: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# extension update: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `extension update` [Interface](../../../contracts/extension/update/interface.md) and [Behavior](../../../contracts/extension/update/behavior.md).

**Goal:** Update selected installed packages while seeing replacements, additions and deliberately kept old files.

## C22-01

**Situation:** Up to date

**Disposition:** Added.

### Starting point

toolkit's current intended files and installed membership already agree.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Say the package is up to date and there is nothing to do.

### Verification

Verify no target or lock churn and no gratuitous recovery bundle.

## C22-02

**Situation:** Files replaced

**Disposition:** Added.

### Starting point

The current pinned source differs from one owned installed file.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Name the replacement and update to the selected source, without claiming all local edits are preserved.

### Verification

Compare current source, prior target bytes and actual replacement; inspect recovery before relying on it.

## C22-03

**Situation:** New version with new files

**Disposition:** Added.

### Starting point

Use VERSION-PAIR: toolkit has a changed descriptive version and one new source member.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Show the version change and new file without treating the version string alone as proof of correctness.

### Verification

Compare intended membership and each added/replaced file; no unrelated package should be refreshed.

## C22-04

**Situation:** Retired kept

**Disposition:** Added.

### Starting point

A previously installed toolkit file is absent from the current source and remains on disk.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Keep it by default and explain that it remains from the earlier package version.

### Verification

Verify exact retained bytes and separate kept paths from updated paths.

## C22-05

**Situation:** Retired pruned

**Disposition:** Added.

### Starting point

Use the same valid retired-file fixture with explicit pruning approval.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --prune --automatic
```

### Expected result

Remove only eligible retired owned content and list the deletion.

### Verification

Verify shared or unowned files survive and source content is untouched.

## C22-06

**Situation:** All packages

**Disposition:** Added.

### Starting point

Two installed packages have known updates in CAT; a third available package is not installed.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update --all --source "$CAT" --automatic
```

### Expected result

Update the intended installed selection, not every available package.

### Verification

Compare selected installed IDs and dependency effects; no installation of the unrelated available package.

## C22-07

**Situation:** Select prompt

**Disposition:** Added.

### Starting point

Several installed packages exist; use a real terminal and choose only toolkit.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update --source "$CAT"
```

### Expected result

Present installed choices clearly and honor the selected package and its required dependency scope.

### Verification

Record choices and verify unselected independent packages remain byte-identical.

**Execution constraint:** `TERMINAL`.

## C22-08

**Situation:** No selection non interactive

**Disposition:** Added.

### Starting point

Redirect execution with no IDs or --all.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update --source "$CAT"
```

### Expected result

Explain the missing selection and do not default to all installed packages.

### Verification

Verify no prompt hang and no effects.

## C22-09

**Situation:** Permission required

**Disposition:** Added.

### Starting point

An owned external destination is no longer covered by permission, although the ownership claim remains valid.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Explain the revoked or absent destination permission before updating content.

### Verification

Verify ownership is not treated as permanent permission and --automatic does not supply the grant.

## C22-10

**Situation:** Ownership unknown

**Disposition:** Added.

### Starting point

The selected package has no usable installed claim because ownership evidence is unavailable or uninterpretable.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Explain that ownership cannot be established and do not infer it from matching paths.

### Verification

Compare unknown versus known-not-installed behavior against the command’s specific ownership and output rules.

## C22-11

**Situation:** Dry run

**Disposition:** Added.

### Starting point

A valid update includes one replacement and one addition.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --dry-run
```

### Expected result

Show proposed effects in future tense with no writes or prompts.

### Verification

Compare targets, ownership lock, settings and local recovery inventory.

## C22-12

**Situation:** Source unreadable

**Disposition:** Added.

### Starting point

A source required for the selected package or dependency cannot be read.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Explain the missing comparison input and leave all selected package targets unchanged.

### Verification

Confirm the failure is a required source read, not an unrelated obsolete record.

**Execution constraint:** `READ-DENIED`.

## C22-13

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during an otherwise valid update.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Preserve content.

## C22-14

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after one actual update effect in a multi-effect plan.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT" --automatic
```

### Expected result

Report the completed portion, unfinished changes and actual recovery/permission facts.

### Verification

Compare receipts with disk, including kept retired files and ownership publication state.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C22-15

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Reject the final concrete update plan in a real terminal.

Fixture: `PACKAGES-INSTALLED`.

### Steps

```text
open-forge extension update toolkit --source "$CAT"
```

### Expected result

Report cancellation without replacing, adding or pruning anything.

### Verification

Verify exact preservation and record that cancellation preceded effects.

**Execution constraint:** `TERMINAL`.

## C22-16

**Situation:** Extension Update in a root workspace compares rendered identity and repeats as a no-op

**Disposition:** Added. Keep current root-form Extension files unchanged under repeated Update.

### Starting point

W1 explicitly selects root and has the bundled Planning Extension and its declared dependencies installed. Their current bytes independently match available source payload rendered to root, with projected navigation. Ownership is trusted, and no membership or source-version change is present.

Fixture: `W1`, with current root-form Planning content and independently available canonical sources.

### Steps

```text
open-forge extension update planning --automatic
open-forge extension update planning --automatic
```

### Expected result

Extension Update compares intended content rendered in the workspace form before applying the existing comparison policy. Root delivery is current even though repository sources remain scoped. Both requests are no-ops with no replacements, additions, pruning, or ownership rewrite. The saved root preference is unchanged.

### Verification

**State:** Compare the selected closure and every target with independently rendered source bytes. Compare the complete content, settings, ownership, and recovery inventory before and after each request, carrying real state forward.

**Output:** Check current identities and zero actual effects against independent state. Do not accept canonical scoped source bytes or a printed no-op as proof of root identity.
