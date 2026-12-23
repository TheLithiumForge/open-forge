---
open-forge:
  description: "library detach: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# library detach: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `library detach` [Interface](../../../contracts/library/detach/interface.md) and [Behavior](../../../contracts/library/detach/behavior.md).

**Goal:** Stop using a registered Library while keeping its source files and unrelated destination content.

## C28-01

**Situation:** Detached

**Disposition:** Added.

### Starting point

team has current registered links and required destination permission.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Remove the registered links and team registration, explicitly keeping source content.

### Verification

Verify raw link removal, untouched source bytes, unrelated sibling preservation and bounded navigation changes.

## C28-02

**Situation:** Detached no links

**Disposition:** Added.

### Starting point

team is a valid registration with an empty registered link set.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Remove the registration and say it had no links.

### Verification

Verify zero physical link deletions and preservation of the empty or populated source tree.

## C28-03

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use a valid current registration and links.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --dry-run
```

### Expected result

Show the proposed link removals without touching links, source or registration.

### Verification

Compare exact entry kinds, raw targets, settings and recovery inventory.

## C28-04

**Situation:** Unknown id

**Disposition:** Improved and added. A known absent registration has a harmless repeat-detach no-op meaning.

### Starting point

Ownership is valid and readable but team is absent.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

**Reviewed target:** Say that no team Library is registered and nothing needs detaching. Preserve matching unregistered files and links, and distinguish verified absence from unavailable ownership or malformed ID.

## C28-05

**Situation:** Registered link gone

**Disposition:** Improved and added. An already missing link should not force recreation before detach.

### Starting point

One registered destination link is already absent; the record remains readable.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

**Reviewed target:** Report the already absent registered destination, remove other verified unchanged registered links after normal permission/path checks, and release the selected registration. Preserve source content and count absent links separately from physical removals.

## C28-06

**Situation:** Changed occupant

**Disposition:** Improved and added. Detach can retain the replacement user file while releasing known registration and removing other exact links.

### Starting point

One registered destination has been replaced by an ordinary user file.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

**Reviewed target:** Preserve the ordinary replacement file byte-for-byte and report it as retained user content. Remove independently verified unchanged registered links and release the selected registration when the registered destinations are safely identified. Do not delete by remembered path, follow unsafe replacements or require backing up the user file as a repair ritual.

## C28-07

**Situation:** Destination protected

**Disposition:** Added.

### Starting point

A recorded destination now violates a protected-control or unsafe-ancestry boundary.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Explain the protected destination and make no removal.

### Verification

Inspect the path without following unsafe links and verify no force or consent bypass.

## C28-08

**Situation:** Permission required

**Disposition:** Added.

### Starting point

An external registered destination's permission was revoked.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Explain that detaching still requires destination permission.

### Verification

Verify source independence does not bypass permission and --automatic does not grant it.

## C28-09

**Situation:** No ownership record

**Disposition:** Updated for persistent removal. Record the selected ID without inferring link ownership.

### Starting point

The ownership lock is absent but source and exact-looking links remain.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Record `team` in `removedLibraries` and complete the settings-only removal. The
absent lock supplies no link ownership: preserve every source and destination,
including exact-looking links. Do not create a registration or ownership lock.

### Verification

Independently establish lock absence, the new ID exclusion and unchanged source
and link identities. Repeat and verify a no-op. A separate valid empty lock also
permits this exclusion; neither case authorizes link deletion.

Revision note: Updated for the accepted Task 50 persistent-removal contract.

## C28-10

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during an otherwise valid detach.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Preserve all registered links and source content.

## C28-11

**Situation:** Record invalid

**Disposition:** Added. Preserve all state when ownership cannot be interpreted.

### Starting point

The lock is malformed or uninterpretable, with no safely selected team claim.

Fixture: `LIB`, with independently verified ownership state.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

Report the unusable ownership boundary, select no claim and perform no effects.
Preserve content, links, settings and the malformed lock. Do not treat unknown
ownership as the known-empty state of a proven-absent lock.

### Verification

Independently establish the malformed record and unchanged workspace. Verify no
registration, link deletion or removal exclusion was fabricated. A separate
valid-record unregistered-ID case permits only its settings exclusion.

Revision note: Updated for the accepted Task 50 persistent-removal contract.

## C28-12

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after removing one registered link in a multi-link detach.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team --automatic
```

### Expected result

State which links were removed and which remain, and whether registration publication finished.

### Verification

Compare actual links, source preservation and recovery; do not claim fully detached if registration or links remain.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C28-13

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Reject final detach confirmation in a real terminal before effects.

Fixture: `LIB`.

### Steps

```text
open-forge library detach team
```

### Expected result

Say detach was cancelled and keep both links and source files.

### Verification

Record the real prompt interaction and compare all relevant bytes and link identities.

**Execution constraint:** `TERMINAL`.

## C28-S05

**Situation:** Outcome 05

**Disposition:** Deferred; not selected yet: no recovery fault.
