---
open-forge:
  description: "extension inspect: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# extension inspect: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `extension inspect` [Interface](../../../contracts/extension/inspect/interface.md) and [Behavior](../../../contracts/extension/inspect/behavior.md).

**Goal:** Understand one package and the differences that matter before deciding to install, update or remove it.

## C19-01

**Situation:** Installed matches

**Disposition:** Added.

### Starting point

toolkit is installed and all selected files equal its pinned available source.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Explain that the installed package matches the available content, with useful file and dependency facts.

### Verification

Compare current source content and target membership independently; a matching version string alone proves nothing.

## C19-02

**Situation:** Installed changed and retired

**Disposition:** Added.

### Starting point

One installed file changed locally and another is retired from the selected available package.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Distinguish changed current content from retired content and preserve both during inspection.

### Verification

Compare the two distinct sets; do not merge them into an unexplained generic difference count.

## C19-03

**Situation:** Available not installed

**Disposition:** Added.

### Starting point

toolkit exists in CAT but has no installed claim in a readable lock.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Describe the available package and clearly say it is not installed.

### Verification

Verify no install effects and no ownership inferred from coincidentally matching files.

## C19-04

**Situation:** Installed source missing

**Disposition:** Added.

### Starting point

toolkit has valid installed claims but the required comparison source is missing.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Preserve known installed identity and explain that full comparison could not finish.

### Verification

Check missing source separately from missing installed files; do not claim the package is current.

## C19-05

**Situation:** Newer available

**Disposition:** Added.

### Starting point

Use a verified package version pair with distinct descriptive version values and known file differences.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Show installed and available versions and the actual content differences without assuming semantic-version ordering proves compatibility.

### Verification

Compare manifests and file sets; no package download or update occurs.

## C19-06

**Situation:** Dependency cycle

**Disposition:** Improved and added. A dependency cycle prevents a complete dependency closure but should not erase readable package facts.

### Starting point

CAT contains a deliberate readable dependency cycle involving toolkit.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

**Reviewed target:** Identify the cycle and involved packages, preserve readable identity and manifest facts, and mark dependency comparison incomplete. Do not traverse indefinitely, invent a valid closure or mutate anything.

## C19-07

**Situation:** Unknown id

**Disposition:** Added.

### Starting point

The explicit ID is absent from readable installed and selected available sets.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect does-not-exist --source "$CAT"
```

### Expected result

Explain that this ID is unknown in the selected source and installed set.

### Verification

Verify no fuzzy match or interpretation as a filesystem path.

## C19-08

**Situation:** No ownership record

**Disposition:** Improved and added. Available-package information remains useful even when installed ownership is unknown.

### Starting point

The ownership lock supplies no usable claims, but toolkit remains available in CAT.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

**Reviewed target:** Describe the independently readable available package and its files/dependencies while explaining that installed state cannot be established. Do not label it installed or not installed from absent ownership, reconstruct claims or suppress safe available facts.

## C19-09

**Situation:** Ambiguous source

**Disposition:** Added.

### Starting point

The selected catalogue contains conflicting definitions for the same stable package ID.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect toolkit --source "$CAT"
```

### Expected result

Explain the ambiguous identity instead of selecting the first manifest.

### Verification

Reverse discovery order and verify stable blocking meaning and exact conflicting subjects.

## C19-10

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

Supply an ID that violates the documented lowercase, hyphen-separated grammar.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension inspect Bad_ID --source "$CAT"
```

### Expected result

Explain the invalid ID without silently lowercasing or renaming it.

### Verification

Verify no source mutation and no guessed identity.

## C19-S08

**Situation:** Outcome 08

**Disposition:** Deferred; not selected yet: no failure mechanism.

**Required before reconsideration:** Also bind the [fixture packages](../../fixtures.md#fixture-packages).

## C19-S09

**Situation:** Outcome 09

**Disposition:** Deferred; not selected yet: no signal boundary.

**Required before reconsideration:** Also bind the [fixture packages](../../fixtures.md#fixture-packages).
