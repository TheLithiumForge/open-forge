---
open-forge:
  description: "repair: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# repair: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `repair` [Interface](../../../contracts/repair/interface.md) and [Behavior](../../../contracts/repair/behavior.md).

**Goal:** Fix only clear, selected problems without guessing the intended content or hiding the problems left over.

## C06-01

**Situation:** Nothing to repair

**Disposition:** Added.

### Starting point

LINKS is valid and all relevant diagnostic inputs are readable.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Say nothing needs repair; do not claim a nonzero number of verified fixes.

### Verification

Verify zero effects, exact bytes and that a real diagnosis ran.

## C06-02

**Situation:** Automatic two links

**Disposition:** Added.

### Starting point

Seed two source-proven safe-exact link corrections with independent expected destinations.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Apply exactly those two corrections and show source locations and old-to-new destinations.

### Verification

Compare each changed Markdown span and preserve labels, formatting and unrelated bytes.

## C06-03

**Situation:** Automatic nothing safe two guided

**Disposition:** Added.

### Starting point

Two broken links each have more than one plausible destination; neither has a safe-exact correction.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Apply nothing and explain the two choices still needed. Do not pick a likely target to make the run green.

### Verification

Verify both link spans unchanged and the remaining-problem count derived from actual unresolved occurrences.

## C06-04

**Situation:** Dry run automatic

**Disposition:** Added.

### Starting point

Reuse the safe two-link fixture on a fresh copy.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic --dry-run
```

### Expected result

Show both proposed relinks without writing them.

### Verification

Compare full source bytes; preview counts and actual later effects must agree for unchanged inputs.

## C06-05

**Situation:** Relink one

**Disposition:** Added.

### Starting point

Bind LOCATION to one measured source occurrence, EXPECTED to its exact current destination, and TARGET to the intended contained file.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --relink "$LOCATION" "$EXPECTED" "$TARGET"
```

### Expected result

Repair that exact occurrence and no similarly spelled occurrence elsewhere.

### Verification

Measure line and Unicode-scalar column independently; verify the old-destination guard and preservation of visible link text.

## C06-06

**Situation:** Relink invalid

**Disposition:** Added.

### Starting point

The selected occurrence exists, but EXPECTED deliberately differs from its current destination.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --relink "$LOCATION" "$WRONG_EXPECTED" "$TARGET"
```

### Expected result

Reject the mismatch without changing the link.

### Verification

Compare the exact source slice before/after; do not accept a correction at a nearby occurrence.

## C06-07

**Situation:** Contradictory relinks

**Disposition:** Added.

### Starting point

Supply the same occurrence twice with incompatible destination choices.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --relink "$LOCATION" "$EXPECTED" "$TARGET" --relink "$LOCATION" "$EXPECTED" "$OTHER_TARGET"
```

### Expected result

Explain the contradictory requests before any repair effect.

### Verification

Verify no first-wins or last-wins behavior and no partial application.

## C06-08

**Situation:** Non interactive no selection

**Disposition:** Added.

### Starting point

Redirect the session, with a repairable problem but neither automatic nor an explicit relink request.

Fixture: `LINKS`.

### Steps

```text
open-forge repair
```

### Expected result

Explain the missing selection and do not start an invisible wizard.

### Verification

Verify blocked exit, no effects and bounded completion without waiting on unavailable input.

## C06-09

**Situation:** Library recovery step

**Disposition:** Deferred; not selected yet. The rare Library recovery step has no concrete supported fixture or selected state; a real user recovery journey must identify it.

**Required before reconsideration:** Supply a current diagnosis-backed recovery recipe with exact registered links and checked effects.

## C06-10

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) while a real repair plan exists.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Preserve all selected sources.

## C06-11

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail after the first of two real repair effects using FAULT-AFTER-EFFECT.

Fixture: `LINKS`. controlled fixture required.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Say repair stopped after the completed effects and retain precise remaining work.

### Verification

Verify edited spans, unedited spans and recovery; do not repeat a stale pre-repair finding as though it is still current without rechecking.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C06-12

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Open the guided repair in a real terminal, inspect the choices, then cancel before accepting effects.

Fixture: `LINKS`.

### Steps

```text
open-forge repair
```

### Expected result

Report cancellation and preserve the source.

### Verification

Record the interaction and compare exact bytes; a redirected pipe does not prove this prompt branch.

**Execution constraint:** `TERMINAL`.

## C06-13

**Situation:** Invalid input

**Disposition:** Added.

### Starting point

Provide an incomplete --relink tuple.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --relink "$LOCATION" "$EXPECTED"
```

### Expected result

Explain the missing operand before diagnosis or mutation.

### Verification

Check parser/semantic classification explicitly; no fabricated schema-3 domain report is required for parser rejection.

## C06-S04

**Situation:** Outcome 04

**Disposition:** Added.

### Starting point

One diagnosis-backed safe-exact link correction coexists with a separate ambiguous link that requires a choice.

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic
```

### Expected result

Distinguish the selected safe correction from the unresolved choice. Apply only the safe correction and preserve the ambiguous link.

### Verification

Compare each occurrence, remaining problem count and next action. A successful selected repair does not promise all unrelated Doctor problems are gone.

## C06-S05

**Situation:** Outcome 05

**Disposition:** Added.

### Starting point

The state of [C06-S04](#c06-s04).

Fixture: `LINKS`.

### Steps

```text
open-forge repair --automatic --dry-run
```

### Expected result

Make the same distinction as [C06-S04](#c06-s04). Preview only; change nothing.

### Verification

Make the comparisons of [C06-S04](#c06-s04).

## C06-S07

**Situation:** Outcome 07

**Disposition:** Deferred; not selected yet: no recovery fault.

## C06-S08

**Situation:** Outcome 08

**Disposition:** Added.

### Starting point

See the state, expected result and verification of an [unavailable required input](_commands.md#unavailable-required-input).

Fixture: `LINKS`. controlled fixture required.

### Steps

```text
open-forge repair --automatic
```

## Task 79 Cases

These cases run `open-forge repair --automatic` with the selected workspace on the state of the linked scenario. Preview first, then apply. Record streams and exit, then run the printed continuation on the same state. The [Task 79 rules](../_scenarios.md#task-79-coverage) hold the full checks.

| Case   | Situation                                                    | Scenario                                                                                            |
| ------ | ------------------------------------------------------------ | --------------------------------------------------------------------------------------------------- |
| C06-14 | Repair an unchanged proven rename without a choice           | [X37](../experience.md#x37)                                                                         |
| C06-15 | Repair across-folder and source moves with navigation        | [X38](../experience.md#x38)                                                                         |
| C06-16 | Two strong successors remain guided                          | [X39](../experience.md#x39)                                                                         |
| C06-17 | Singleton title guesses remain guided                        | [X40](../experience.md#x40)                                                                         |
| C06-18 | No-Git metadata identity and its limits                      | [X41](../experience.md#x41)                                                                         |
| C06-19 | Use committed evidence after Index removes a stale row       | [X42](../experience.md#x42)                                                                         |
| C06-20 | Repair edited notes only with strong evidence                | [X43](../experience.md#x43)                                                                         |
| C06-21 | Repair a whole folder and mixed batch                        | [X46](../experience.md#x46) for the folder branch, [X47](../experience.md#x47) for the batch branch |
| C06-22 | Deleted targets require an authored edit                     | [X45](../experience.md#x45)                                                                         |
| C06-23 | Guard combined source, target, navigation and recovery state | [X48](../experience.md#x48)                                                                         |
| C06-24 | Publish additive proof and navigation JSON                   | [X49](../experience.md#x49)                                                                         |
