---
open-forge:
  description: "doctor: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# doctor: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `doctor` [Interface](../../../contracts/doctor/interface.md) and [Behavior](../../../contracts/doctor/behavior.md).

**Goal:** Understand real problems and their consequences, with an honest account of what was checked.

## C02-01

**Situation:** Healthy

**Disposition:** Added.

### Starting point

W1 is independently checked and has no diagnostic issue.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Say no problems were found. Do not append a no-files-changed mutation footer.

### Verification

Confirm all applicable diagnostic domains were inspected rather than skipped.

## C02-02

**Situation:** Info only

**Disposition:** Added.

### Starting point

Remove only usable ownership claims; keep all ordinary content readable and valid.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Distinguish an informational observation from an error. Never reconstruct ownership or rewrite the lock.

### Verification

Check informational severity, successful operation and complete observation coverage; retain unknown ownership distinctly.

## C02-03

**Situation:** Warnings only

**Disposition:** Improved and added. A default warning count without affected sources or a useful action leaves the person unable to act.

### Starting point

Seed the output fixture: two broken authored links, one with possible candidates, with no malformed source or unreadable domain.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

**Reviewed target:** Show a concise actionable warning summary in the default view, including the affected source and the useful next action. Richer views may expand occurrences and evidence without changing counts or diagnosis.

## C02-04

**Situation:** Error and warnings

**Disposition:** Added.

### Starting point

Seed the output fixture: one genuinely malformed frontmatter block plus independent broken authored links; all files remain readable.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Show the error's subject and action, with correct error and warning counts. Diagnostic errors do not themselves mean the doctor process failed.

### Verification

Enumerate known defects independently and check the domain status remains completed-with-warnings when diagnosis finished.

## C02-05

**Situation:** Incomplete

**Disposition:** Added.

### Starting point

A source needed to inspect an installed Extension is genuinely unreadable; unrelated diagnostic domains remain testable.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Identify checks that did not finish and retain findings from checks that did. Never say no problems found without qualification.

### Verification

Compare per-domain attempted, finished and unavailable coverage; do not add skipped routes to routes-checked totals.

**Execution constraint:** `READ-DENIED`.

## C02-06

**Situation:** Blocked workspace

**Disposition:** Added.

### Starting point

Select an unsafe or nonexistent workspace explicitly.

Fixture: `W1`.

### Steps

```text
open-forge doctor --workspace "$MISSING_WS"
```

### Expected result

Explain why this workspace cannot be checked, without producing findings for another one.

### Verification

Verify no parent fallback, installation or repair occurred.

## C02-07

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

W1 is valid; pass an unsupported flag.

Fixture: `W1`.

### Steps

```text
open-forge doctor --not-an-option
```

### Expected result

Explain the flag error and the valid help path. A parser failure need not use a domain report.

### Verification

Check no diagnosis or workspace effect occurred and no fake JSON envelope was printed.

## C02-08

**Situation:** Changed extension file

**Disposition:** Added.

### Starting point

Change exactly one owned toolkit file; retain a readable pinned source for comparison.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Attribute the difference to the correct Extension and point to its inspection or update operation.

### Verification

Verify the modified bytes remain; do not blame the Framework or invent missing source history.

## C02-09

**Situation:** Stale entries

**Disposition:** Added.

### Starting point

Add one valid route and leave only the parent's generated list stale.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Diagnose stale navigation, not a fabricated incomplete installation or update.

### Verification

Inspect the actual list difference and verify doctor does not index automatically.

## C02-10

**Situation:** Library drift

**Disposition:** Added.

### Starting point

In LIB, remove one registered destination link while all source inventories remain readable.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Explain the missing Library link and its targeted action without silently recreating it.

### Verification

Verify the complete source inventory prerequisite before calling drift safe; a missing inventory must become a different scenario.

## C02-11

**Situation:** Recovery bundle

**Disposition:** Added.

### Starting point

RECOVERY contains one verifiable retained item for this workspace.

Fixture: `W1`.

### Steps

```text
open-forge doctor
```

### Expected result

Describe the item and its consequence, with cleanup preview rather than automatic deletion.

### Verification

Confirm the item persists byte-for-byte and the diagnostic names the real recovery subject.

## C02-S08

**Situation:** Outcome 08

**Disposition:** Deferred; not selected yet: no failure mechanism.

## C02-S09

**Situation:** Outcome 09

**Disposition:** Deferred; not selected yet: no signal boundary.

## C02-12

**Situation:** Doctor on a root workspace finds no managed changes

**Disposition:** Added. Confirm that root delivery is healthy under the workspace's selected form.

### Starting point

W1 explicitly selects root and has independently verified Framework and installed Extension bytes. All applicable route, metadata, reference, ownership, and recovery inputs are readable and valid. User-owned root files may carry another tool's harmless root keys.

Fixture: `W1`, with current root-form content and no unrelated warning fixture.

### Steps

```text
open-forge doctor
```

### Expected result

Doctor compares the intended payload rendered to root and finds no managed-content changes. Root metadata uses the same validation as scoped metadata, and unrelated root keys are ignored. Applicable checks complete without a form warning, and Doctor performs no writes.

### Verification

**State:** Compare owned files with independently rendered canonical sources and retain the full pre-request tree. Verify that Doctor preserves content, settings, ownership, and recovery state.

**Output:** Check that applicable checks completed and no changed-target finding arose solely from root form. Keep informational reference observations separate from managed changes.

## Task 79 Cases

These cases run `open-forge doctor` with the selected workspace on the state of the linked scenario. Record streams and exit, then run the printed continuation on the same state. The [Task 79 rules](../_scenarios.md#task-79-coverage) hold the full checks.

| Case   | Situation                                                | Scenario                                                                                                  |
| ------ | -------------------------------------------------------- | --------------------------------------------------------------------------------------------------------- |
| C02-13 | Missing metadata has an Index next step                  | [X02](../experience.md#x02)                                                                               |
| C02-14 | Deep missing chain has a working Index action            | [X34](../experience.md#x34)                                                                               |
| C02-15 | Proven rename or move has an automatic Repair action     | [X38](../experience.md#x38)                                                                               |
| C02-16 | Ambiguous or weak identity needs a choice                | [X39](../experience.md#x39) for strong ambiguity, [X40](../experience.md#x40) for singleton weak evidence |
| C02-17 | No Git and already-indexed evidence limits stay truthful | [X41](../experience.md#x41) and [X42](../experience.md#x42), with and without stale identity              |
| C02-18 | A mixed batch reaches clean Doctor by printed steps      | [X47](../experience.md#x47)                                                                               |
| C02-19 | Malformed frontmatter and deletion need precise edits    | [X44](../experience.md#x44) for malformed metadata, [X45](../experience.md#x45) for deleted targets       |
| C02-20 | Unsafe or excluded routes never get futile Index advice  | [X36](../experience.md#x36)                                                                               |
