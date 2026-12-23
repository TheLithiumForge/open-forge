---
open-forge:
  description: "library inspect: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# library inspect: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `library inspect` [Interface](../../../contracts/library/inspect/interface.md) and [Behavior](../../../contracts/library/inspect/behavior.md).

**Goal:** Compare one registered Library with its current source before deciding to synchronize it.

## C25-01

**Situation:** Current

**Disposition:** Added.

### Starting point

Registration, complete source inventory and destination links agree.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Say team is current and identify the source, destination and actual linked-file count.

### Verification

Compare source-relative membership and exact relative link targets independently.

## C25-02

**Situation:** Added source files

**Disposition:** Added.

### Starting point

Add one eligible ordinary file under the registered source, without syncing.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Show the new source member that needs a link, without creating it.

### Verification

Verify destination absence and preserve the source file.

## C25-03

**Situation:** Retired source files

**Disposition:** Added.

### Starting point

Remove one source member, leaving its registered destination link in place.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Show the retired member and the corresponding sync difference.

### Verification

Distinguish a dangling existing link from a missing destination; no removal during inspection.

## C25-04

**Situation:** Missing links

**Disposition:** Added.

### Starting point

Remove one registered destination link while keeping a complete readable source.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Explain that the registered link needs restoration.

### Verification

Verify source membership and actual absent destination independently.

## C25-05

**Situation:** Changed links

**Disposition:** Added.

### Starting point

Replace a registered link with an ordinary user file.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Identify the changed destination without implying sync may overwrite it automatically.

### Verification

Compare entry kind and user bytes; link drift and safe automatic repair are separate questions.

## C25-06

**Situation:** Empty source

**Disposition:** Added.

### Starting point

The registered source has a complete empty eligible inventory and no links are registered.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Say the Library is current and has no eligible files, not that its source could not be read.

### Verification

Prove complete empty enumeration rather than missing/denied source.

## C25-07

**Situation:** Source unreadable

**Disposition:** Added.

### Starting point

A required source directory or eligible file is unreadable.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Say inspection could not finish and do not infer additions or retirements from a partial inventory.

### Verification

Compare known partial facts and unknown membership; no zero-file current claim.

**Execution constraint:** `READ-DENIED`.

## C25-08

**Situation:** Record invalid

**Disposition:** Added.

### Starting point

The generated ownership lock is malformed or uninterpretable.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library inspect team
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C25-09

**Situation:** Unknown id

**Disposition:** Added.

### Starting point

Ownership is readable and valid but contains no team registration.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Say the requested Library ID is unknown.

### Verification

Verify that this is genuinely known absence, unlike the unusable-record case.

## C25-10

**Situation:** No ownership record

**Disposition:** Added.

### Starting point

The lock is absent while similarly named source and destination files may exist.

Fixture: `LIB`. Review the current ownership observation.

### Steps

```text
open-forge library inspect team
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C25-11

**Situation:** Invalid id

**Disposition:** Added.

### Starting point

Supply an ID outside the stable lowercase grammar.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect Bad_ID
```

### Expected result

Explain the invalid ID without normalizing it into another registration.

### Verification

Verify no source selection and no mutation.

## C25-12

**Situation:** Blocked mapping

**Disposition:** Added.

### Starting point

A readable registration points through an unsafe or conflicting destination mapping.

Fixture: `LIB`.

### Steps

```text
open-forge library inspect team
```

### Expected result

Name the blocked mapping without following an unsafe source or destination.

### Verification

Verify no arbitrary mapping correction or guessed link target.

## C25-S08

**Situation:** Outcome 08

**Disposition:** Deferred; not selected yet: no failure mechanism.

## C25-S09

**Situation:** Outcome 09

**Disposition:** Deferred; not selected yet: no signal boundary.
