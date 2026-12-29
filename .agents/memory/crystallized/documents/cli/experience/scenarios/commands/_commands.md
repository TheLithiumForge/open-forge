---
open-forge:
  description: "Reviewed command-local scenario collections"
  tags: [Memory, Document, CLI, Scenario]
---

# Command Scenarios

The [Scenarios page](../_scenarios.md#reading-the-cases) explains how to read these cases. Three situations are the same for several commands and stand here once. A case that links here adds only what is specific to its command.

## Lock Held

- **Starting point:** [`LOCK`](../../fixtures.md#capability-dependent-cases) holds the selected workspace.
- **Expected result:** Explain that another operation is using this workspace. As for [every lock failure](../../../shared-operation-contract.md#lock-failure-reporting), do not suggest deleting the lock. Make no change.
- **Verification:** Compare the bytes of every path that the blocked request could write, before and after it, and check that it created no file or directory. The paths that a case names are only the ones to look at first.

## Unavailable Required Input

C04-S07, C06-S08, C13-S05, C14-S05 and C15-S06 run their own command in this state:

- **Starting point:** Use `READ-DENIED` on an actually required ordinary source, Template, route input or recovery fact for this operation. An ownership-only observation is not a required-input failure where the command's explicit ownership contract says otherwise.
- **Expected result:** Name the unavailable required fact and its consequence. Do not infer a complete empty inventory or apply a partial mutation plan.
- **Verification:** Prove the read failure and why this input is required. Verify known safe facts remain distinct from unknown values and that no target effect started.

## Library Ownership Without Claims

C24-05, C24-07, C24-08, C25-08, C25-10 and C27-11 share this result. C27-13 uses only the verification:

- **Expected result:** Report the ownership observation, select no claim, and keep unavailable counts unknown. A missing record completes the observation. For an invalid record in C24-07 and C25-08, and for an unreadable record in C24-08, the result is incomplete. Distinguish a missing, unreadable or unusable record from a valid empty record. Do not invent an unknown-ID error. Preserve every file.
- **Verification:** Independently establish the record state and unchanged workspace. Verify no source inventory or selected Library was fabricated. A separate valid-record unknown-ID case must remain invalid-input.

These cases follow the explicit forgiving-ownership behavior in the supplied contract, not the obsolete capture status.

## Entries

- [status: scenario collection](c01-status.md) - #Memory #Document #CLI #Scenario #Evergreen
- [doctor: scenario collection](c02-doctor.md) - #Memory #Document #CLI #Scenario #Evergreen
- [install: scenario collection](c03-install.md) - #Memory #Document #CLI #Scenario #Evergreen
- [update: scenario collection](c04-update.md) - #Memory #Document #CLI #Scenario #Evergreen
- [index: scenario collection](c05-index.md) - #Memory #Document #CLI #Scenario #Evergreen
- [repair: scenario collection](c06-repair.md) - #Memory #Document #CLI #Scenario #Evergreen
- [cleanup: scenario collection](c07-cleanup.md) - #Memory #Document #CLI #Scenario #Evergreen
- [context: scenario collection](c08-context.md) - #Memory #Document #CLI #Scenario #Evergreen
- [find: scenario collection](c09-find.md) - #Memory #Document #CLI #Scenario #Evergreen
- [references: scenario collection](c10-references.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route list: scenario collection](c11-route-list.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route inspect: scenario collection](c12-route-inspect.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route init: scenario collection](c13-route-init.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route create: scenario collection](c14-route-create.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route update: scenario collection](c15-route-update.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route move: scenario collection](c16-route-move.md) - #Memory #Document #CLI #Scenario #Evergreen
- [route remove: scenario collection](c17-route-remove.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension list: scenario collection](c18-extension-list.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension inspect: scenario collection](c19-extension-inspect.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension create: scenario collection](c20-extension-create.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension install: scenario collection](c21-extension-install.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension update: scenario collection](c22-extension-update.md) - #Memory #Document #CLI #Scenario #Evergreen
- [extension remove: scenario collection](c23-extension-remove.md) - #Memory #Document #CLI #Scenario #Evergreen
- [library list: scenario collection](c24-library-list.md) - #Memory #Document #CLI #Scenario #Evergreen
- [library inspect: scenario collection](c25-library-inspect.md) - #Memory #Document #CLI #Scenario #Evergreen
- [library attach: scenario collection](c26-library-attach.md) - #Memory #Document #CLI #Scenario #Evergreen
- [library sync: scenario collection](c27-library-sync.md) - #Memory #Document #CLI #Scenario #Evergreen
- [library detach: scenario collection](c28-library-detach.md) - #Memory #Document #CLI #Scenario #Evergreen
