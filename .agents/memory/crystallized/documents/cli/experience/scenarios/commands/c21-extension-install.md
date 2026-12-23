---
open-forge:
  description: "extension install: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# extension install: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `extension install` [Interface](../../../contracts/extension/install/interface.md) and [Behavior](../../../contracts/extension/install/behavior.md).

**Goal:** Add a chosen package and its dependencies, with clear consent and no surprise overwrites.

## C21-01

**Situation:** Single package

**Disposition:** Added.

### Starting point

toolkit is a valid package with no dependency and only unoccupied .agents destinations.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Install the selected package and name actual effects, without an unexplained success dump.

### Verification

Compare the manifest's intended paths and bytes with disk; unrelated files and source package remain unchanged.

## C21-02

**Situation:** With dependencies

**Disposition:** Added.

### Starting point

toolkit depends on base; both are valid, uniquely resolved and not installed.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Explain the selected package and required dependency and install each once.

### Verification

Verify dependency closure, topological application requirements, distinct installed IDs and every target file.

## C21-03

**Situation:** Select from source prompt

**Disposition:** Added.

### Starting point

CAT contains several packages; use a real terminal and choose toolkit from the displayed list.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install --source "$CAT"
```

### Expected result

Show meaningful choices, honor the selected package and confirm the concrete plan.

### Verification

Record selection and verify no unselected package was installed except explicit dependencies.

**Execution constraint:** `TERMINAL`.

## C21-04

**Situation:** No selection non interactive

**Disposition:** Added.

### Starting point

Redirect the session and supply neither IDs nor --all.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install --source "$CAT"
```

### Expected result

Explain that a selection is required; do not interpret omission as all packages.

### Verification

Verify bounded completion, no prompt hang and zero effects.

## C21-05

**Situation:** Permission required non interactive

**Disposition:** Added.

### Starting point

toolkit has an external docs/team.md destination with no saved grant; .agents content is otherwise valid.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Name the uncovered destination and required consent, then stop without content effects.

### Verification

Verify --automatic did not grant permission; settings and all target bytes remain unchanged.

## C21-06

**Situation:** Permission prompt always

**Disposition:** Added.

### Starting point

Use the uncovered docs destination in a real terminal; choose always for the displayed exact scope and approve the plan.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT"
```

### Expected result

Explain that the scope includes future descendants, save only the chosen grant, and install the package.

### Verification

Inspect .agents/open-forge.json and actual saved scope; re-run consent checks on a fresh later request to verify persistence.

**Execution constraint:** `TERMINAL`.

## C21-07

**Situation:** Permission prompt once

**Disposition:** Added.

### Starting point

Use the same uncovered destination but choose once in a real terminal.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT"
```

### Expected result

Apply this approved operation without persisting a grant.

### Verification

Compare settings byte-for-byte; a later uncovered operation must still require permission.

**Execution constraint:** `TERMINAL`.

## C21-08

**Situation:** Allow path flag

**Disposition:** Added.

### Starting point

toolkit needs docs/team.md and docs is an eligible ungranted scope.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --allow-path docs --automatic
```

### Expected result

Save the explicit permitted scope and install only eligible planned targets.

### Verification

Inspect the saved grant and effects separately; a later failure must not erase a verified saved-grant receipt from the report.

## C21-09

**Situation:** Existing file without force

**Disposition:** Added.

### Starting point

A selected ordinary target has unowned different content, with no other-owner or reserved-path issue.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Name the existing file and explain why it was not replaced.

### Verification

Verify automatic confirmation is not replacement authority and every target remains unchanged.

## C21-10

**Situation:** With force

**Disposition:** Added.

### Starting point

Review the eligible unowned conflict and deliberately authorize replacement.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --force --automatic
```

### Expected result

Replace only eligible conflicts and say which content was replaced.

### Verification

Compare bytes and prior-content recovery; force must not bypass other owners, source trees or protected controls.

## C21-11

**Situation:** Already installed

**Disposition:** Added.

### Starting point

toolkit's selected membership and current intended content match the installed state.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Say toolkit is already installed with nothing to do.

### Verification

Verify no repeated file writes, duplicate ownership claims or navigation churn.

## C21-12

**Situation:** Changed since install

**Disposition:** Added.

### Starting point

An installed selected file now differs from the currently intended source, with valid membership.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Explain the changed-content boundary and the appropriate update action instead of silently reinstalling over it.

### Verification

Compare current source and target, not only stored version metadata; preserve the changed file.

## C21-13

**Situation:** No content directory

**Disposition:** Added.

### Starting point

toolkit has a readable valid manifest but no installable content directory.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Explain that there was no content to install, without pretending files were created.

### Verification

Verify zero target effects and the documented warning status; do not fabricate an empty content directory.

## C21-14

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use a valid dependency plan, optionally with an explicit eligible --allow-path scope.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --allow-path docs --dry-run
```

### Expected result

Show the complete proposed package and permission effects without saving consent or creating content.

### Verification

Compare workspace, settings, source catalogue and recovery inventory; dry-run never prompts.

## C21-15

**Situation:** Source unreadable

**Disposition:** Added.

### Starting point

CAT exists but a required package source cannot be read completely.

Fixture: `PACKAGES`. controlled fixture required.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Name the unavailable source and do not install a partial dependency closure.

### Verification

Verify zero package-target effects.

**Execution constraint:** `READ-DENIED`.

## C21-16

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) while the plan is otherwise eligible and consent is already satisfied.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Make no content changes.

### Verification

Ensure a standing grant does not bypass the workspace lock.

## C21-17

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after one verified content effect in a multi-file package.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit --source "$CAT" --automatic
```

### Expected result

Report the installed portion and unfinished operation, with actual recovery and permission-save facts.

### Verification

Compare all effects and ownership publication separately; do not equate written files with a fully installed package.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C21-18

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

In a real terminal, cancel package or final-plan selection before any effect.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install --source "$CAT"
```

### Expected result

Report cancellation and preserve all target and settings bytes.

### Verification

Record the actual cancellation stage; a denied permission choice and cancellation may have different status semantics.

**Execution constraint:** `TERMINAL`.

## C21-S03

**Situation:** Outcome 03

**Disposition:** Added.

### Starting point

Two explicitly selected independent packages, toolkit and base, have valid unoccupied destinations and no uncovered permission.

Fixture: `PACKAGES`.

### Steps

```text
open-forge extension install toolkit base --source "$CAT" --automatic
```

### Expected result

Install both selected packages once and report each selected identity and actual effects.

### Verification

Compare selected IDs, dependency closure and distinct paths; do not double-count a package also reached as a dependency.

## C21-19

**Situation:** Extension Install in a root workspace delivers root-form files and repeats as a no-op

**Disposition:** Added. Install an Extension and its declared dependencies in root form, then repeat safely.

### Starting point

W1 explicitly selects root and has no installed Planning Extension. Independently read the bundled Planning manifest, dependency closure, source bytes, and target inventory. Selected destinations are safe and unoccupied.

Fixture: `W1`, with the real bundled Planning catalogue available.

### Steps

```text
open-forge extension install planning --automatic
open-forge extension install planning --automatic
```

### Expected result

Extension Install renders eligible selected Markdown to root, delivers the declared closure, projects required navigation, and records verified ownership. Native Skills and ineligible assets keep their canonical bytes. Comparison against the rendered intended content makes the identical repeat a no-op. The operation does not change the workspace form or rewrite user-owned files.

### Verification

**State:** Independently enumerate selected packages and distinct target paths from the manifests. Compare newly delivered bytes with [X31](../experience.md#x31), verify ownership, and compare settings and unrelated content. Carry the installed state into the repeat and verify byte-identical content and ownership with no new recovery artifacts.

**Output:** Compare package identities, dependency closure, and actual effects with the independent inventory. Check that the second result describes the already-current installation without reporting new delivery effects.
