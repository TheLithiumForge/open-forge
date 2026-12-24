---
open-forge:
  description: "route update: scenario collection"
  tags: [Memory, Document, CLI, Scenario, Evergreen]
---

# route update: scenario collection

**Read with:** the [rules for every case](../_scenarios.md#reading-the-cases) and the `route update` [Interface](../../../contracts/route/update/interface.md) and [Behavior](../../../contracts/route/update/behavior.md).

**Goal:** Change the metadata I selected, while keeping authored content and unrelated fields.

## C15-01

**Situation:** Description changed

**Disposition:** Added.

### Starting point

notes.md has an older nonempty description and distinctive body.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes"
```

### Expected result

Show the old and new description and the bounded navigation update.

### Verification

Compare body bytes and unrelated frontmatter; only authorized fields and generated navigation may change.

## C15-02

**Situation:** Tags replaced

**Disposition:** Added.

### Starting point

The source has an ordered old tag list different from Guidance,Team.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --tag=Guidance --tag=Team
```

### Expected result

Replace the complete tag list in the supplied order, rather than appending silently.

### Verification

Compare the exact final list and confirm old-only tags are absent.

## C15-03

**Situation:** Responsibility removed

**Disposition:** Improved and added. Removing responsibility should not impose unrelated mandatory metadata requirements.

### Starting point

The source has a responsibility key, authored metadata and distinctive body text. Removal of responsibility must not require absent optional metadata.

### Steps

```text
open-forge route update guidance/notes --responsibility ""
```

### Expected result

**Reviewed target:** Remove only the responsibility key requested by the empty value. Preserve the existing description, tags, other metadata and authored body exactly; absent optional fields remain absent.

## C15-04

**Situation:** Template applied

**Disposition:** Added.

### Starting point

The destination is eligible frontmatter-only content; templates/example has a distinctive body.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --template templates/example
```

### Expected result

Copy the Template body while retaining destination metadata and independent ownership.

### Verification

Compare the exact eligible body result and verify the Template source remains unchanged.

## C15-05

**Situation:** Template body protected

**Disposition:** Added.

### Starting point

The destination already has meaningful body text; supply a Template and a valid metadata change.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes" --template templates/example
```

### Expected result

Apply the allowed metadata change but explain that existing body content was kept and the Template body was not copied.

### Verification

Verify both halves: metadata changed, body byte-identical. Neither total success nor total no-op is truthful.

## C15-06

**Situation:** No change

**Disposition:** Added.

### Starting point

Requested metadata already equals the existing supported values.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes"
```

### Expected result

Say the source already has the requested values and nothing changed.

### Verification

Compare the exact file and parent entry; avoid formatting churn disguised as a no-op.

## C15-07

**Situation:** Dry run

**Disposition:** Added.

### Starting point

Use a real metadata difference and a current parent list.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes" --dry-run
```

### Expected result

Show old-to-new values in future tense and No files were changed.

### Verification

Compare source bytes, parent bytes and recovery inventory.

## C15-08

**Situation:** No patch

**Disposition:** Improved and added. An exact source with no requested patch has a clear harmless no-op meaning.

### Starting point

The source exists but no metadata or Template operation is supplied.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes
```

### Expected result

**Reviewed target:** Explain that no change was requested and change nothing. Do not claim an update occurred or require metadata merely to turn the request into a mutation.

## C15-09

**Situation:** Unknown source

**Disposition:** Added.

### Starting point

The source operand does not resolve.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/does-not-exist --description "Notes"
```

### Expected result

Name the missing source without creating it.

### Verification

Verify no create fallback or parent-list addition.

## C15-10

**Situation:** An ambiguous ID requires an exact path

**Disposition:** Added.

### Starting point

COLLISION contains two distinct safe files with the same automatic ID. Both have
valid metadata, and neither has been selected by an exact path. This command is
noninteractive, including in a real terminal.

### Steps

```text
open-forge route update "$AMBIGUOUS_ID" --description "Selected source only"
```

### Expected result

Stop without a write. Name the ambiguity and exact candidate paths so the person
can rerun against the intended file. Do not open a chooser, choose the first
candidate, or claim the patch was applied.

### Verification

Compare both candidate files and their parents byte-for-byte. Confirm no prompt
was attempted on a terminal or redirected input. A separately executed exact-path
rerun uses the ordinary fields-changed scenario, not the blocked result above.

**Execution constraint:** `TERMINAL`.

## C15-11

**Situation:** Lock held

**Disposition:** Added.

### Starting point

The [lock is held](_commands.md#lock-held) during a real metadata change.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes"
```

### Expected result

Do not modify metadata or navigation.

### Verification

Confirm byte-identical preservation.

## C15-12

**Situation:** Write failed partial

**Disposition:** Added.

### Starting point

Fail deterministically after one of the source/parent effects.

Fixture: `ROUTES`.

### Steps

```text
open-forge route update guidance/notes --description "Current team operating notes"
```

### Expected result

State the completed portion and the real recovery status.

### Verification

Verify the file and parent independently; a changed description does not prove navigation finished.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C15-13

**Situation:** Cancel before any persistent effect

**Disposition:** Added.

### Starting point

Use one exact valid target and a controlled execution fixture that can deliver
Ctrl+C after admission but before any write. No chooser or confirmation exists.
This cancellation timing is a required fixture capability, not a claimed run.

### Steps

```text
open-forge route update .agents/guidance/team.md --description "Team conventions"
```

Deliver Ctrl+C at the defined pre-effect boundary.

### Expected result

Report cancellation with no changed files. Do not treat the signal as an invalid
input or a declined nonexistent prompt. Cancellation after an effect belongs to
the separate shared interrupted-effect checks.

### Verification

Record signal delivery and the process status. Compare the full selected fixture
state and any settings/recovery locations. No signal or unproven delivery means
this case is not run, not passed.

**Execution constraint:** `OBSERVED-BOUNDARY`.

## C15-S05

**Situation:** Outcome 05

**Disposition:** Deferred; not selected yet: no recovery fault.

## C15-S06

**Situation:** Outcome 06

**Disposition:** Added.

### Starting point

See the state, expected result and verification of an [unavailable required input](_commands.md#unavailable-required-input).

Fixture: `ROUTES`. controlled fixture required.

### Steps

```text
open-forge route update guidance/notes --template templates/example
```

## C15-14

**Situation:** Route Update edits root metadata in place and preserves another tool's root keys

**Disposition:** Added. Refine root Open Forge metadata while retaining another tool's fields and authored content.

### Starting point

ROUTES exposes a user-owned `guidance/review-checklist` with root description and `tags: [Guidance, Review]`, a distinctive body, and the foreign root key `sidebar_position: 3`. There is no explicit `open-forge` key. Record target bytes and parent navigation. The workspace preference does not relocate existing metadata.

Fixture: `ROUTES`, with root metadata already authored before the patch.

### Steps

```text
open-forge route update guidance/review-checklist --responsibility "Define the pull request review checklist" --tag Checklist
```

### Expected result

Route Update sets responsibility at the authored root location and replaces the complete tag list with `[Checklist]`. The omitted description stays unchanged. The foreign root key and authored body retain their exact bytes, and affected generated navigation reflects the intended result. This field patch does not convert the file to the workspace's preferred form or create a scoped block.

### Verification

**State:** Compare the patched fields with the request, verify the single replacement tag, and compare the foreign key, description, body, and other untouched spans with saved bytes. Independently check the bounded parent projection.

**Output:** Check reported field changes and effect identities against actual changes. Do not mistake `--tag Checklist` for an appended tag.

## C15-15

**Situation:** Route Update creates metadata in the workspace form for a routed file without metadata

**Disposition:** Added. Enrich an admitted plain file with complete metadata in the selected form.

### Starting point

ROUTES explicitly selects root and admits `.agents/guidance/plain-note.md` through the existing topology. The file has no Open Forge metadata and contains a distinctive authored title and body. Record its bytes, settings observation, and parent list.

Fixture: `ROUTES`, with an existing ordinary routed file rather than an absent target.

### Steps

```text
open-forge route update guidance/plain-note --description "Team operating notes" --tag Guidance --tag Team
```

### Expected result

The complete supplied description and valid tags allow Route Update to create root Open Forge metadata. It preserves the authored body and projects affected navigation. Settings are read for this creation and revalidated before effects. Partial metadata creation is invalid, and root metadata never establishes source admission by itself.

### Verification

**State:** Inspect the created root fields and ordered tags, compare the original title and body bytes, and check the parent entry independently. Verify that settings bytes and unrelated files remain unchanged.

**Output:** Check reported field changes and actual generated effects separately from preservation. The new metadata must come from the explicit values, without inferred descriptions or tags.
