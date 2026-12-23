---
open-forge:
  description: "route remove: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# route remove: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `route remove` [Interface](../../../contracts/route/remove/interface.md) and [Behavior](../../../contracts/route/remove/behavior.md).

**Goal:** Remove a selected route without breaking authored meaning or deleting unrelated content.

## C17-01

**Situation:** Leaf removed

**Disposition:** Added.

### Starting point

notes.md is an unowned routed leaf with no authored incoming link and no protected boundary.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes --automatic
```

### Expected result

Remove the leaf and its navigation entry, naming the actual removed source.

### Verification

Verify target absence, bounded parent edit and preservation of all neighboring files.

## C17-02

**Situation:** Leaf with detached links

**Disposition:** Added.

### Starting point

A safe authored link refers to notes.md with visible label Team notes.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes --automatic
```

### Expected result

Remove the source and detach safe link markup while preserving Team notes as authored text.

### Verification

Compare the exact Markdown span and visible label; do not delete the entire sentence.

## C17-03

**Situation:** Category removed

**Disposition:** Added.

### Starting point

An unowned category contains several eligible descendants and a valid overwrite pair.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/team --automatic
```

### Expected result

Remove the selected category, list the actual effects and handle incoming references under the safe-detach rules.

### Verification

Enumerate every removed path and preserved neighbor; a category summary cannot replace the effect inventory when paths are required.

## C17-04

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use the category fixture without applying it.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/team --dry-run
```

### Expected result

Show the removal and link changes in future tense, ending with No files were changed.

### Verification

Verify source tree, authored links and parent navigation are byte-identical.

## C17-05

**Situation:** Source not found

**Disposition:** Improved and added. A verified already-absent removal target should be a clear no-op.

### Starting point

No route matches the supplied reference.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/does-not-exist --automatic
```

### Expected result

**Reviewed target:** Say the exact requested source is already absent and nothing was removed. Preserve unrelated and similarly named files. Keep an unresolved or ambiguous identity distinct from verified absence.

## C17-06

**Situation:** Managed source

**Disposition:** Added.

### Starting point

The selected route has a valid Framework or Extension owner.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove "$MANAGED_SOURCE" --automatic
```

### Expected result

Remove the explicitly selected managed route, record its persistent exclusion, and release its content claims.

### Verification

Verify the selected route is absent, matching claims are released, unrelated claims and package registrations remain, and Update respects the recorded exclusion.

## C17-07

**Situation:** Unsafe link detach

**Disposition:** Deferred; not selected yet. Protecting link meaning matters, but the case explicitly lacks the offending Markdown form; a capture does not establish the fixture.

**Required before reconsideration:** Supply a small real Markdown occurrence whose supported detachment cannot preserve authored meaning.

## C17-08

**Situation:** Ambiguous source prompt

**Disposition:** Added.

### Starting point

COLLISION is queried in a real terminal; select one exact source and approve removal.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove "$AMBIGUOUS_ID"
```

### Expected result

Remove only the explicitly selected source after the required confirmation.

### Verification

Record selection and confirmation separately; verify the other candidate survives.

**Execution constraint:** `TERMINAL`.

## C17-09

**Situation:** Reference scan incomplete

**Disposition:** Added.

### Starting point

A required reference-scan source is genuinely unreadable.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes --automatic
```

### Expected result

Explain why safe detachment cannot be checked and make no removal.

### Verification

Compare all source and reference paths; unknown links must not be represented as a complete zero-link scan.

**Execution constraint:** `READ-DENIED`.

## C17-10

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during an otherwise valid removal.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes --automatic
```

### Expected result

Preserve every source and link.

## C17-11

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after one actual removal or detachment effect in a multi-effect operation.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes --automatic
```

### Expected result

Say removal stopped after the completed effects and identify remaining work and real recovery.

### Verification

Compare every removed path and rewritten span; do not claim nothing changed.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C17-12

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

In a real terminal, reject final removal confirmation.

Fixture: `LINKS`.

### Steps

```text
open-forge route remove guidance/notes
```

### Expected result

Say removal was cancelled and preserve the source and links.

### Verification

Verify both the chosen source and unrelated candidates remain unchanged.

**Execution constraint:** `TERMINAL`.

## C17-S04

**Situation:** Outcome 04

**Disposition:** Deferred; not selected yet: no recovery fault.

## C17-13

**Situation:** Unusable ownership prevents safe route removal

**Disposition:** Improved and added. The removal case accidentally executes route move.

### Starting point

The subject is a readable ordinary route. Its required ownership record is unreadable or uninterpretable, while paths and reference files are otherwise safe and readable. A proven-absent record is a separate known-empty case.

### Steps

1. open-forge route remove guidance/notes --automatic

### Expected result

**Reviewed target:** When required ownership is unavailable, report that boundary, remove nothing, and preserve source, reference, navigation, settings and ownership bytes. Do not infer claims from matching files. A proven-absent lock permits ordinary route removal with persistent exclusions; known Framework and Extension claims are released after verified content removal.
