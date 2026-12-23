---
open-forge:
  description: "library list: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# library list: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `library list` [Interface](../../../contracts/library/list/interface.md) and [Behavior](../../../contracts/library/list/behavior.md).

**Goal:** See registered shared sources and whether their destination links still look usable.

## C24-01

**Situation:** None registered

**Disposition:** Added.

### Starting point

The ownership lock is readable and its Library registration set is known empty.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library list
```

### Expected result

Say no Libraries are registered without confusing it with unavailable ownership.

### Verification

Verify the known empty registration set; a next instruction may request missing inputs but must not pretend placeholders are runnable.

## C24-02

**Situation:** One current

**Disposition:** Added.

### Starting point

LIB has one verified registration and all expected relative file links are current.

Fixture: `LIB`.

### Steps

```text
open-forge library list
```

### Expected result

Show the Library identity, source and destination in a concise row.

### Verification

Compare registered paths and actual link targets without treating symlink contents as copied files.

## C24-03

**Situation:** Link missing

**Disposition:** Added.

### Starting point

Remove one registered destination link without touching its source.

Fixture: `LIB`.

### Steps

```text
open-forge library list
```

### Expected result

Name the missing link and specific Library action.

### Verification

Compare directory entries and registration; do not call the source missing.

## C24-04

**Situation:** Link changed

**Disposition:** Added.

### Starting point

Replace one registered symlink with an ordinary file containing user edits.

Fixture: `LIB`.

### Steps

```text
open-forge library list
```

### Expected result

Explain the changed destination and preserve the user's file.

### Verification

Inspect entry kind and bytes without following an unsafe replacement; no automatic overwrite.

## C24-05

**Situation:** No ownership record

**Disposition:** Added.

### Starting point

The ownership lock is absent while files and links may still exist.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library list
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C24-06

**Situation:** Source folder missing

**Disposition:** Added.

### Starting point

Registration and destination links exist, but the recorded source root has been removed.

Fixture: `LIB`.

### Steps

```text
open-forge library list
```

### Expected result

Keep the registered identity and describe missing source availability.

### Verification

Check dangling links separately from absent destination links; do not claim a complete source inventory was scanned by list.

## C24-07

**Situation:** Record invalid

**Disposition:** Added.

### Starting point

The ownership lock is readable but malformed or uninterpretable, with otherwise safe workspace files.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library list
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

## C24-08

**Situation:** Record unreadable

**Disposition:** Added.

### Starting point

The ownership lock exists but cannot be read under the invoking account.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library list
```

### Expected result

See the result and verification for [Library ownership without claims](_commands.md#library-ownership-without-claims).

**Execution constraint:** `READ-DENIED`.

## C24-09

**Situation:** Link blocked

**Disposition:** Added.

### Starting point

A registered destination now crosses an unsafe identity or linked-ancestry boundary.

Fixture: `LIB`.

### Steps

```text
open-forge library list
```

### Expected result

Explain the exact unsafe link check and do not follow the boundary.

### Verification

Verify no outside read or mutation and no current-link claim from unobserved facts.

## C24-10

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

Pass an unsupported positional ID to this operand-free command.

Fixture: `LIB`.

### Steps

```text
open-forge library list team
```

### Expected result

Explain the invalid form instead of silently switching to inspect.

### Verification

Check parser-level exit and no workspace mutation.

## C24-S08

**Situation:** Outcome 08

**Disposition:** Deferred; not selected yet: no failure mechanism.

## C24-S09

**Situation:** Outcome 09

**Disposition:** Deferred; not selected yet: no signal boundary.
