---
open-forge:
  description: Accepted public contract for excluding files or deregistering outside folders without deleting content
  responsibility: Define what route exclude accepts, changes, reports and preserves
  tags: [Memory, Crystallized, CLI, Release, Command, Interface, Route, Exclude, Mutation, CurrentTruth]
---

# route exclude Interface Contract

`route exclude` removes a file or outside folder from the Loader list.

See the [Route rules](../_route.md#shared-rules).

## Workspace Layout

Exclude removes a row from the selected loader. The native Skills catalogue follows primary-category rules with a custom root.

## Purpose

Exclude removes every loader row for one destination and its matching registration. A file uses `roots`. A folder uses `outsideRoutes` and its catalogue row. Content stays where it is.

## Syntax

```text
open-forge route exclude <workspace-path>
  [--dry-run]
```

## Operand

See [Include and Exclude](../_route.md#include-and-exclude) for path rules, preview and application.

The file or registered folder can be missing. Resolve a missing registered folder from its exact declaration without traversing or deleting its tree. The shared layout observation and anchor expected-state checks still apply.
Keep outside registration separate from primary/native category membership and file inclusion.

## Removal And No Change

Remove every row for the destination, including hand-written rows and rows whose
target is missing. Remove its external `roots` registration too.
For a primary-category catalogue, remove its generated row through loader membership.
When neither a row nor a registration exists, report nothing changed and succeed.

Folder exclusion removes its directory registration and matching catalogue rows without changing catalogue or descendant files. An independent file registration remains. Excluding the catalogue as a file removes its file registration and row while leaving an independent folder registration maintained but unlisted. Neither form records content removal or recreates an omitted row.

## Preview And Effects

Only the selected layout's loader and fixed `.agents/open-forge.json` may change.
Target bytes remain unchanged. Dry-run creates no lock, recovery bundle or file.

The command is `route exclude`. See [registration results](../_route.md#registration-results) for statuses, no-ops and JSON.

## Findings catalogue

| Code                                          | Meaning                                                                                                        |
| --------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| `route-exclude.invalid-input`                 | Correct the named operand or option                                                                            |
| `route-exclude.workspace-unsafe`              | Repair the loader, settings or catalogue boundary                                                              |
| `route-exclude.workspace-lock-unavailable`    | Use the exact cause and path from the shared lock-failure wording                                              |
| `route-exclude.target-changed`                | Review a fresh preview                                                                                         |
| `route-exclude.recovery-unavailable`          | Restore access to recovery storage                                                                             |
| `route-exclude.recovery-history`              | Warning. A draft, damaged or invalid bundle is retained at the reported path. It does not block unrelated work |
| `route-exclude.recovery-coverage-unavailable` | Warning. History could not be checked for the reported store. Current workspace validation still applies       |
| `route-exclude.recovery-conflict`             | Current-operation recovery identity or preparation conflict                                                    |
| `route-exclude.write-failed`                  | Review retained recovery and partial effects                                                                   |
| `route-exclude.verification-failed`           | Review final bytes and retained recovery                                                                       |
| `route-exclude.recovery-failed`               | Review the recovery artifact                                                                                   |
| `route-exclude.recovery-artifact-retained`    | Verified changes retain a cleanup artifact                                                                     |
| `route-exclude.interrupted`                   | Review retained effects before retrying                                                                        |

## Conformance

Run the [registration tests](../_route.md#registration-tests).
Prove all matching rows are removed, missing targets work, and unrelated rows keep their order.
