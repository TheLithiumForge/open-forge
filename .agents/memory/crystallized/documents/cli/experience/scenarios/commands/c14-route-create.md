---
open-forge:
  description: "route create: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# route create: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `route create` [Interface](../../../contracts/route/create/interface.md) and [Behavior](../../../contracts/route/create/behavior.md).

**Goal:** Create one documented source from my metadata or a Template without overwriting existing work.

## C14-01

**Situation:** Created

**Disposition:** Added.

### Starting point

guidance is a valid parent and new-note.md does not exist.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Create the new file with supplied metadata and update only its bounded navigation.

### Verification

Inspect the destination bytes, metadata and parent entry; no unrelated list churn.

## C14-02

**Situation:** Created from template

**Disposition:** Added.

### Starting point

TEMPLATE is an existing routed Template with distinctive frontmatter and body; destination is absent.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance --template templates/example
```

### Expected result

Copy the Template's body as independent starting content and use the destination's supplied metadata.

### Verification

Verify Template-specific identity/tags did not transfer; changing the Template afterward must not mutate the new file.

## C14-03

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use the created-from-template fixture without applying it.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance --template templates/example --dry-run
```

### Expected result

Show the proposed file and parent-list change without creating either.

### Verification

Verify exact no-write evidence and preserve the Template source.

## C14-04

**Situation:** Already matching

**Disposition:** Added.

### Starting point

The destination already contains exactly the requested supported result and navigation is current.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Say the file already matches and there is nothing to do.

### Verification

Compare bytes and parent entries; no duplicated file or entry.

## C14-05

**Situation:** Missing description

**Disposition:** Improved and added. Omitted optional description or tags should not block a deterministic safe creation.

### Starting point

The target and tag are valid, but description is omitted.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --tag=Guidance
```

### Expected result

**Reviewed target:** Create the explicitly selected absent file under its existing valid parent using only the supplied metadata. Leave omitted description or tags absent, give a concise optional-metadata warning, and update the bounded navigation using real source identity. Do not invent a description, tag or authority.

## C14-06

**Situation:** Missing tag

**Disposition:** Improved and added, for the reason in [C14-05](#c14-05).

### Starting point

The target and description are valid, but tags are omitted.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes"
```

### Expected result

**Reviewed target:** The target of [C14-05](#c14-05).

## C14-07

**Situation:** Missing both

**Disposition:** Improved and added, for the reason in [C14-05](#c14-05).

### Starting point

Supply only the new target.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note
```

### Expected result

**Reviewed target:** The target of [C14-05](#c14-05).

## C14-08

**Situation:** Invalid target

**Disposition:** Added.

### Starting point

The target attempts a parent traversal or reserved control-file destination.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/../outside --description "Notes" --tag=Guidance
```

### Expected result

Explain the invalid destination and do not reinterpret it as a valid source.

### Verification

Inspect the selected and escaped locations for zero effects.

## C14-09

**Situation:** Create an unambiguous descendant with absent intermediate scopes

**Disposition:** Improved and added. An exact descendant under a recognized root need not require a separate parent-init ritual when all missing intermediate scopes are deterministic.

### Starting point

The recognized guidance root exists. guidance/no-parent and its new-note leaf are absent; the requested ordinary path has no conflicting entrypoint, existing occupant, ambiguous identity or unsafe ancestry.

### Steps

```text
open-forge route create guidance/no-parent/new-note --description "Notes" --tag=Guidance
```

### Expected result

**Reviewed target:** Create the explicitly requested leaf and the smallest deterministic missing intermediate scopes under the recognized guidance root, using only supplied metadata and real path identities. Update bounded navigation and report created scopes. Do not invent descriptions or tags for intermediate scopes. Ambiguous roots, conflicting entrypoints or unsafe targets remain unresolved without writes. For the current executable, explicit route init followed by route create remains a documented workaround, not a required step in this pending target.

### Verification

**Execution constraint:** Distinguish the current explicit-init workaround from the proposed automatic creation target; an existing recognized root and unambiguous admitted path are required.

## C14-10

**Situation:** Exists with different content

**Disposition:** Added.

### Starting point

new-note.md already contains unrelated authored text and different metadata.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Refuse replacement and identify the existing file. There is no force option for this command.

### Verification

Verify all original bytes survive and no misleading Created headline appears.

## C14-11

**Situation:** Template unknown

**Disposition:** Added.

### Starting point

Destination is valid but the explicit Template reference does not resolve.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Notes" --tag=Guidance --template templates/does-not-exist
```

### Expected result

Explain the missing Template, not a successful empty-body creation.

### Verification

Verify no target or navigation change and distinguish unknown from unreadable Template.

## C14-12

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during an otherwise valid create.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Preserve every path.

### Verification

Verify no target file, parent edit or transient duplicate entry.

## C14-13

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Cause a failure after creating the leaf but before completing the second planned effect.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Say creation stopped and name the completed file and unfinished navigation.

### Verification

Compare the actual target and parent list; do not claim a fully usable route merely because a leaf exists.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C14-14

**Situation:** Cancelled

**Disposition:** Added.

### Starting point

Interrupt before the first write of an otherwise valid creation.

Fixture: `ROUTES`.

### Steps

```text
open-forge route create guidance/new-note --description "Team operating notes" --tag=Guidance
```

### Expected result

Report cancellation and no completed creation.

### Verification

Verify the signal boundary and that the target remains absent.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C14-S04

**Situation:** Outcome 04

**Disposition:** Deferred; not selected yet: no recovery fault.

## C14-S05

**Situation:** Outcome 05

**Disposition:** Added.

### Starting point

See the state, expected result and verification of an [unavailable required input](_commands.md#unavailable-required-input).

Fixture: `ROUTES`. controlled fixture required.

### Steps

```text
open-forge route create guidance/new-note --description "Notes" --tag=Guidance --template templates/example
```

## C14-15

**Situation:** Route Create in a root workspace writes root metadata

**Disposition:** Added. Create an independent routed file using the workspace's root preference.

### Starting point

ROUTES explicitly selects root and exposes guidance through one valid entrypoint. `.agents/guidance/review-checklist.md` is absent. Record the parent, settings, and ownership bytes.

Fixture: `ROUTES`, with an unoccupied ordinary destination.

### Steps

```text
open-forge route create .agents/guidance/review-checklist.md --description "Review checklist for pull requests" --tag Guidance --tag Review
```

### Expected result

Route Create writes description and tags at the frontmatter root and projects the affected parent `Entries` from the new source. The created file is independently user-owned, without whole-file Framework or Template ownership. Existing files keep their authored form, and settings remain unchanged.

### Verification

**State:** Read the destination bytes and verify the exact description and ordered tags at the root. Independently verify the new parent entry, preserve text outside the generated region, and check settings and unrelated ownership.

**Output:** Check the destination and generated effect identities against the actual changes. A root setting alone does not prove where creation wrote metadata.
