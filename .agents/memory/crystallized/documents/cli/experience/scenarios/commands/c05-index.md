---
open-forge:
  description: "index: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# index: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `index` [Interface](../../../contracts/index-candidate/interface.md) and [Behavior](../../../contracts/index-candidate/behavior.md).

**Goal:** Make newly added or changed material discoverable without rewriting its authored content.

## C05-01

**Situation:** All current

**Disposition:** Added.

### Starting point

Every eligible child and generated Entries list already agrees in ROUTES.

Fixture: `ROUTES`.

### Steps

```text
open-forge index
```

### Expected result

Say the checked Entries sections are current and nothing needs doing.

### Verification

Verify byte-identical repetition, including line endings, comments and authored paragraphs.

## C05-02

**Situation:** One stale

**Disposition:** Added.

### Starting point

Add one valid child only under guidance; every other list is already current.

Fixture: `ROUTES`.

### Steps

```text
open-forge index
```

### Expected result

Update the one affected list and show the actual changed/checked counts.

### Verification

Derive the changed-list set from a tree diff. The supplied capture named one-stale updates two lists and is not this fixture's oracle.

## C05-03

**Situation:** Dry run one stale

**Disposition:** Added.

### Starting point

Use an untouched copy of the one-stale fixture.

Fixture: `ROUTES`.

### Steps

```text
open-forge index --dry-run
```

### Expected result

Say which Entries section would change, with the correct before/after entry counts and no writes.

### Verification

Compare file bytes, directory entries and local recovery. Require a later apply/repeat branch in the flow.

## C05-04

**Situation:** Explicit source

**Disposition:** Added.

### Starting point

One selected guidance scope is stale; a separate patterns scope is also stale.

Fixture: `ROUTES`.

### Steps

```text
open-forge index guidance
```

### Expected result

Rebuild exactly the selected source's contract-defined scope and affected direct parent, not unrelated roots.

### Verification

Compare the selected closure and actual changed paths; patterns must remain untouched.

## C05-05

**Situation:** Folder operand

**Disposition:** Improved and added. An ordinary folder with one known entrypoint is a clear user selection.

### Starting point

Use the existing ordinary .agents/guidance/ folder with exactly one recognized entrypoint. Keep a separate ambiguous-folder counterpart.

### Steps

```text
open-forge index .agents/guidance/
```

### Expected result

**Reviewed target:** Resolve .agents/guidance/ to its unique known entrypoint and index that same scope as guidance. If no unique entrypoint exists, explain the ambiguity or absence without selecting a parent or inventing a route.

## C05-06

**Situation:** Unknown source

**Disposition:** Added.

### Starting point

No route or file has the requested reference.

Fixture: `ROUTES`.

### Steps

```text
open-forge index guidance/does-not-exist
```

### Expected result

Name the unknown reference and do not turn it into an empty successful index.

### Verification

Inspect the selected source inventory independently and verify no scaffold was created.

## C05-07

**Situation:** Blocked malformed leaf

**Disposition:** Improved and added. A malformed leaf should not stop independent lists whose inputs and generated boundaries are complete.

### Starting point

One guidance child has an unclosed YAML frontmatter delimiter. A separate patterns branch contains a newly added valid child and a stale generated list. All inputs and generated boundaries for that independent patterns list are known and readable.

### Steps

```text
open-forge index
```

### Expected result

**Reviewed target:** Name the malformed file and location, preserve its authored bytes and any list that cannot be safely formed, and update independently complete selected lists. Report completed and skipped work separately. Never rewrite malformed YAML or claim the whole request completed.

## C05-08

**Situation:** Incomplete unreadable child

**Disposition:** Improved and added. An unreadable child limits its dependent list, not all unrelated indexing.

### Starting point

Make one required child genuinely unreadable under the running account. Do not use absent metadata to simulate it.

Fixture: `ROUTES`.

### Steps

```text
open-forge index
```

### Expected result

**Reviewed target:** Report the unreadable child and preserve lists whose membership or values cannot be established. Continue independently complete selected lists, retain readable authored files unchanged, and report incomplete coverage without treating unknown children as absent.

### Verification

**Execution constraint:** `READ-DENIED`, with at least one independent stale branch.

## C05-09

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) by another live mutation.

Fixture: `ROUTES`.

### Steps

```text
open-forge index
```

### Expected result

Do not guess the identity of the other operation.

## C05-10

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Use FAULT-AFTER-EFFECT with two stale lists and a failure after one real list write.

Fixture: `ROUTES`. controlled fixture required.

### Steps

```text
open-forge index
```

### Expected result

Distinguish changed, unchanged, failed and unstarted work; report recovery truthfully.

### Verification

Compare per-list hashes and receipts; never print the successful updated count as though the whole request completed.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C05-11

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Interrupt a sufficiently large index before the first write, with the boundary independently observed.

Fixture: `ROUTES`.

### Steps

```text
open-forge index
```

### Expected result

Report cancellation and no content changes for this pre-effect case.

### Verification

Verify actual signal delivery and unchanged bytes; a process timeout without the signal is not equivalent evidence.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C05-S04

**Situation:** Outcome 04

**Disposition:** Deferred; not selected yet: no recovery fault.

## C05-12

**Situation:** Index projects Entries from root metadata, and from an `open-forge` block beside another tool's root keys

**Disposition:** Added. Build navigation from the correct metadata in a workspace that reads both forms.

### Starting point

ROUTES has a valid guidance entrypoint and two admitted user-owned sibling files. `review-checklist.md` has root `description: Review checklist for pull requests` and `tags: [Guidance, Review]`. `shared-note.md` has foreign root `description: Sidebar note` and `tags: [Review]`, plus an `open-forge` mapping with `description: Shared team guidance` and `tags: [Guidance, Team]`. Both have distinctive bodies and no conflicting `applyTo` declarations. Their parent list is stale.

Fixture: `ROUTES`, with both files independently admitted through the existing route topology.

### Steps

```text
open-forge index
```

### Expected result

Index projects the checklist's root Open Forge description and tags. For the shared file, the explicit `open-forge` mapping supplies all Open Forge description, responsibility, and tags, while the other tool's root keys are ignored. Only affected generated `Entries` bodies change. Both sibling files retain their original bytes. If the lists are already current, Index is a no-op.

### Verification

**State:** Compute the expected descriptions, tag sets, relative links, and ordering from the authored fixture independently. Compare the parent list with that projection and compare both sibling files and parent text outside `Entries` with saved bytes.

**Output:** Check listed generated effects and counts against the actual changed lists. A printed success or root setting does not prove which metadata was projected.

## Task 79 Cases

These cases run `open-forge index` with the selected workspace on the state of the linked scenario. Preview first, then apply. Record streams and exit, then run the printed continuation on the same state. The [Task 79 rules](../_scenarios.md#task-79-coverage) hold the full checks.

| Case   | Situation                                               | Scenario                    |
| ------ | ------------------------------------------------------- | --------------------------- |
| C05-13 | Complete a plain note and repeat                        | [X02](../experience.md#x02) |
| C05-14 | Complete the entire deep chain                          | [X34](../experience.md#x34) |
| C05-15 | Complete partial fields in either form                  | [X32](../experience.md#x32) |
| C05-16 | Derive headingless names and category tags              | [X33](../experience.md#x33) |
| C05-17 | Continue past malformed ordinary metadata               | [X44](../experience.md#x44) |
| C05-18 | Respect native, managed, removed and private boundaries | [X35](../experience.md#x35) |
| C05-19 | Reject unknown roots and ambiguous entrypoints          | [X36](../experience.md#x36) |
| C05-20 | Guard completion expected state and recovery            | [X48](../experience.md#x48) |
| C05-21 | Keep schema 3 additive                                  | [X49](../experience.md#x49) |
| C05-22 | Complete an explicitly selected leaf chain only         | [X50](../experience.md#x50) |
