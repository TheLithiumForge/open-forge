---
open-forge:
  description: Define shared path admission, explicit approval and recovery-preserving settings publication
  tags: [Memory, Crystallized, CLI, Contract, Shared, Permission, Behavior, CurrentTruth]
---

# Workspace Permissions Behavior

The [Interface](interface.md) owns syntax and result coordinates. Authorization
uses the same authored settings reader as the rest of `.agents/open-forge.json`.
Apply the [runtime storage exclusions](interface.md#reserved-runtime-storage) before granting a destination.
There is no independent grant parser, persisted subject graph or legacy reader.

## Content Admission

Use the operation’s retained layout for implicit admission, with ordinal root-prefix checks. Keep explicit grants literal and preserve their existing portable comparison. Before grant publication, revalidate the layout under the same lease as target effects. See [Workspace Layout](../../../technical-designs/workspace-layout.md#ordinal-authority-checks).

Evaluate implicit admission through the primary/native content policy, never through `InventoryRoots` or maintenance-boundary lookup. Outside registration, Loader listing, readable inclusion and package ownership each remain insufficient to supply a grant.

## Admission

Determine actual destination paths from the consuming command's checked plan.
Implicit primary-content paths need no external grant. Apply existing portable path,
reserved-control, source, ownership and physical-containment checks independently.
An allow-list entry can never authorize overwriting the settings or ownership
controls, deleting a region's host file, or writing into a Library source.

Read settings once for the permission observation. Evaluate every distinct
external destination against the shared allow list. A grant from any previous
Extension or Library operation is reusable by every other owner. Missing,
malformed or unavailable settings withhold external admission. A command with only implicit destinations needs no grant. It still needs
readable settings to check removal exclusions. A missing file means no saved
exclusions. Invalid or unavailable settings block that check before approval.

The observed raw settings bytes and file expectation accompany the typed settings.
Before content effects, reread settings under the normal workspace lease and
compare that observation. A grant revoked or changed after planning prevents
application. Revalidation never substitutes a snapshot of the retired grant file.
Library recovery uses current settings and never restores or widens admission.

## Order Of Checks And Writes

This order applies to `--allow-path` and to an interactive `Allow always`.

1. Plan the grant and count its paths as admitted while checking destinations.
2. Ask for missing permission, then for the final confirmation.
3. Check settings and the plan again under the workspace lease.
4. Write and verify the grant before any content effect.
5. Keep a verified grant, even if later content work fails.

A request that is blocked, refused or cancelled before step 4 saves no grant. A
dry run writes nothing.

## Explicit Grants

`--allow-path` uses the existing explicit settings authoring path, also in
non-interactive runs. It is not an implicit lifecycle rewrite and is not granted
by `--automatic`.
Refuse malformed, unavailable or nonordinary settings and preserve their bytes.
Use the settings reader's ordinary-parent/no-follow boundary and existing JSON
object-model editing. Preserve unrelated keys and order. An atomic same-directory
replacement uses a newly created temporary file; it never overwrites or deletes
an unrelated fixed-name temporary file.

An explicit grant adds no second generated state record and no separate grant schema.

## Interactive Approval

Prompt only for a human apply request when the existing interactive session
permits it and some destinations lack admission. Show those destinations and
effects, plus Library file/directory scope where relevant. State that remembered
grants apply to all Extensions and Libraries. Offer always, once and cancel in
that numbered order. Start key-mode focus on once, so Enter approves only the
current operation. Always requires deliberate selection. In line mode, an empty
answer cancels and an invalid answer repeats the accepted words. Cancellation
from the caller remains the existing interrupted outcome.

Always plans an authored settings create/replace preserving unrelated keys.
Invalid or unsafe settings cannot be repaired implicitly by that approval.
Once admits only the already checked operation, with no settings change. Cancel
and an unattended missing grant produce the existing permission finding and no
content effects. A dry-run never prompts or writes. Approval never overrides a
separate ownership, source, reserved-path, ancestry or collision check.

## Interactive Publication And Recovery

Acquire the normal workspace lease, revalidate the settings observation and all
other concrete command preconditions, and prepare the existing recovery bundle
before publishing an interactive grant or changing content. Recovery contains
exact prior settings bytes or proven absence. Apply and verify the settings
create/replace, then apply and verify the content effects. Follow the command's publication
rule for the single ownership write. [Extension](../../extension/_extension.md#ownership-receipts)
and [Library](../../library/_library.md#lock-publication) commands handle an
unavailable write differently.

Only a verified file receipt establishes a saved interactive grant. Later
content failure does not erase that receipt or roll back settings. Preserve the
bundle and its exact prior content. Reuse ordinary reversible file recovery;
there is no permission-specific recovery schema or automatic restoration that
could widen current grants. Existing recovery source/ownership checks remain.

A known unavailable grant file is never replaced by an empty synthetic grant
record. The only persisted authority is the authored shared list.
