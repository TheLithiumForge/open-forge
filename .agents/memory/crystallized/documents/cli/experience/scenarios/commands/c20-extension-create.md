---
open-forge:
  description: "extension create: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# extension create: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `extension create` [Interface](../../../contracts/extension/create/interface.md) and [Behavior](../../../contracts/extension/create/behavior.md).

**Goal:** Create a package scaffold in the location I chose, without installing it into my project.

## C20-01

**Situation:** Created

**Disposition:** Added.

### Starting point

CAT is a writable ordinary catalogue parent; CAT/toolkit does not exist.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --automatic
```

### Expected result

Create the manifest and content scaffold under CAT/toolkit and explain the actual location.

### Verification

Distinguish file effects from created directories; no package installation or workspace mutation.

## C20-02

**Situation:** Created with metadata

**Disposition:** Added.

### Starting point

The package destination is absent and all metadata inputs are valid.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --name "Team toolkit" --description "Shared team guidance" --package-version=preview --dependency=base --automatic
```

### Expected result

Preserve supplied descriptive metadata and dependency identity in the manifest.

### Verification

Compare exact manifest fields; do not impose unrequested semantic-version validation or copy metadata from another package.

## C20-03

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use the absent-package fixture.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --dry-run
```

### Expected result

Show the exact package directory and files that would be created, with no writes.

### Verification

Verify CAT/toolkit remains absent and no workspace lock or installation content was created.

## C20-04

**Situation:** Already present

**Disposition:** Added.

### Starting point

The exact requested supported scaffold already exists unchanged.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --automatic
```

### Expected result

Say the package scaffold is already present and nothing changed.

### Verification

Compare manifest and content tree bytes; no duplicate nested toolkit/toolkit folder.

## C20-05

**Situation:** Destination has other content

**Disposition:** Added.

### Starting point

CAT/toolkit contains unrelated user content instead of an identical scaffold.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --automatic
```

### Expected result

Name the occupied destination and preserve it.

### Verification

Verify no overwrite, cleanup or implicit adoption.

## C20-06

**Situation:** Missing id non interactive

**Disposition:** Added.

### Starting point

Run without an ID in a redirected session; CAT is otherwise valid.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create --path "$CAT"
```

### Expected result

Explain that the package ID is required without hanging on an unavailable prompt.

### Verification

Verify no guessed ID from folder names and no scaffold effects.

## C20-07

**Situation:** Prompted id and path

**Disposition:** Added.

### Starting point

Use a genuine terminal with no ID or path supplied; provide toolkit and the actual catalogue parent when asked.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create
```

### Expected result

Show prompts whose folder meaning matches the created location, then create only after confirmation.

### Verification

Compare prompt wording with CAT/toolkit placement; a prompt labeled package folder must not silently mean its parent without explanation.

**Execution constraint:** `TERMINAL`.

## C20-08

**Situation:** Invalid id

**Disposition:** Added.

### Starting point

Supply Bad_ID, with an otherwise valid catalogue parent.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create Bad_ID --path "$CAT" --automatic
```

### Expected result

Explain the ID grammar and preserve the destination.

### Verification

Verify no automatic lowercasing or filename sanitization.

## C20-09

**Situation:** Catalogue unreadable

**Disposition:** Added.

### Starting point

CAT exists but cannot be safely enumerated by the invoking account.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --automatic
```

### Expected result

Explain that the selected folder could not be read, not that it is empty.

### Verification

Confirm no partial scaffold.

**Execution constraint:** `READ-DENIED`.

## C20-10

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after manifest creation but before completing the content scaffold.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --automatic
```

### Expected result

Say what was created and what remains unfinished; do not call a directory a completed file.

### Verification

Compare actual path kinds and manifest bytes; a retry suggestion must retain toolkit and CAT instead of dropping required inputs.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C20-11

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

In the real terminal wizard, cancel before final approval.

Fixture: `PACKAGE-SCAFFOLD`.

### Steps

```text
open-forge extension create
```

### Expected result

Say package creation was cancelled without creating the destination.

### Verification

Verify no manifest, content directory or workspace effect.

**Execution constraint:** `TERMINAL`.

## C20-12

**Situation:** End of input before a required answer

**Disposition:** Added.

### Starting point

Use a real terminal session; the wizard requests an ID or catalogue parent, and input ends while that required fact is still missing. No operation was approved.

### Steps

```text
open-forge extension create
[end input before completing the required answers]
```

### Expected result

Return invalid-input with the missing fact, not a cancellation claim or a partially guessed request.

### Verification

Verify no package directory or manifest was created. This is not the Ctrl+C event in C20-11.

**Execution constraint:** `TERMINAL`.

## C20-13

**Situation:** Descriptive metadata does not trigger dependency lookup

**Disposition:** Added.

### Starting point

An ordinary empty catalogue parent exists. Use a descriptive version and a syntactically valid dependency ID that is unavailable in every installed catalogue.

### Steps

```text
open-forge extension create toolkit --path "$CAT" --package-version=preview --dependency=not-installed --automatic
```

### Expected result

Create the scaffold with the exact descriptive version and dependency declaration. Do not require package availability or SemVer.

### Verification

Verify exact manifest field values and that no dependency content or workspace ownership was written.
