---
open-forge:
  description: Accepted public contract for including files and registering maintained outside folders
  responsibility: Define what route include accepts, changes, reports and preserves
  tags: [Memory, Crystallized, CLI, Release, Command, Interface, Route, Include, Mutation, CurrentTruth]
---

# route include Interface Contract

`route include` adds a file or registers a maintained outside folder.

See the [Route rules](../_route.md#shared-rules).

## Workspace Layout

Include changes the selected loader. The native Skills catalogue remains a primary category even when it is outside the main root.

Including a safe outside folder registers a maintained route in `outsideRoutes` and lists its chosen catalogue. Including a file, including a catalogue file, retains the existing file-only `roots` meaning. Registration, loading, ownership and package permissions remain separate.

## Purpose

Include lists an existing document where it lives or registers an existing outside folder. File inclusion never changes the target. Folder inclusion creates only its missing canonical catalogue and preserves an existing catalogue byte-for-byte.

## Syntax

```text
open-forge route include <workspace-path>
  [--description <text>]
  [--tag <tag>]...
  [--apply-to <glob>]...
  [--dry-run]
```

## Operand

See [Include and Exclude](../_route.md#include-and-exclude) for path rules, preview and application. Include requires an existing UTF-8 file or a safe existing ordinary directory.

A maintained folder stays inside the repository and cannot overlap the workspace root, main root, `.agents`, another outside route, Git metadata or runtime storage. Apply portable lexical validation and physical checks. Registration keeps the exact outside source identities and adds no alias or short-ID mapping.

Reuse `_{folder-name}.md` first, then the first of `index.md`, `_index.md`, `references.md` and `_references.md`. If none exists, use `README.md` in any letter case. With no catalogue, create `_{folder-name}.md`. E.g. `route include ./wiki` lists `wiki/index.md` if that file already exists.

## Metadata And Existing Rows

For a new row, use `--description` first. If it is absent, read the description from the Markdown file or the folder catalogue. For a README catalogue without a description, use its first heading. If a README has no usable heading, use `Readme`. For other targets, if the value is missing or unusable, use the generic Route Init description for a folder and require `--description` for a file. Repeat `--tag` in the order to keep,
with or without a leading `#`. Reject blank, invalid and duplicate tags.
Without tags the document loads on demand. Repeat `--apply-to` using the existing
applyTo expression grammar. Sort supplied atomic patterns by ordinal comparison and remove exact duplicates, as Create does.

Each omitted field keeps its current value. A supplied option replaces only its
own field. An identical request is a verified no-op only if no file needs creating or changing. Duplicate matching rows are invalid and
point to Exclude followed by Include to choose one policy. An existing hand-written row
is registered without rewriting it. To clear tags or conditions, edit the row or
exclude and include again. Metadata options on a primary-category catalogue are invalid
and name its frontmatter as the editing location.

New rows follow the existing loader shape, use Index's percent-encoding form
and append after the last Entries row. No tags or conditions means no suffix.
The loader row controls loading. External files are registered in `roots`. Folder directories are registered only in `outsideRoutes`, in declaration order. Omitted tags and conditions preserve an existing row or use the existing empty defaults for a new row. Row options never rewrite an existing catalogue or infer policy from its frontmatter.

## Preview And Effects

File inclusion changes only the selected loader and fixed settings file. Folder inclusion may also create its missing canonical catalogue, using the workspace metadata form and generic scaffold. Existing catalogue and descendant bytes remain unchanged. Preserve ownership, exclusions and Library protections before any catalogue create. Dry-run creates no lock, recovery bundle or file.

Include never edits the folder's documents, because listing them is Index's work and completes their metadata. While the folder's catalogue doesn't list all of them, the result says so in one line. Next is then `open-forge index`, or this Include without `--dry-run` after a preview. Leave both out when every document is listed.

The command is `route include`. See [registration results](../_route.md#registration-results) for statuses, no-ops and JSON.

## Findings catalogue

| Code                                          | Meaning                                                                                                        |
| --------------------------------------------- | -------------------------------------------------------------------------------------------------------------- |
| `route-include.invalid-input`                 | Correct the named operand or option                                                                            |
| `route-include.workspace-unsafe`              | Repair the loader, settings or catalogue boundary                                                              |
| `route-include.workspace-lock-unavailable`    | Use the exact cause and path from the shared lock-failure wording                                              |
| `route-include.target-changed`                | Review a fresh preview                                                                                         |
| `route-include.recovery-unavailable`          | Restore access to recovery storage                                                                             |
| `route-include.recovery-history`              | Warning. A draft, damaged or invalid bundle is retained at the reported path. It does not block unrelated work |
| `route-include.recovery-coverage-unavailable` | Warning. History could not be checked for the reported store. Current workspace validation still applies       |
| `route-include.recovery-conflict`             | Current-operation recovery identity or preparation conflict                                                    |
| `route-include.write-failed`                  | Review retained recovery and partial effects                                                                   |
| `route-include.verification-failed`           | Review final bytes and retained recovery                                                                       |
| `route-include.recovery-failed`               | Review the recovery artifact                                                                                   |
| `route-include.recovery-artifact-retained`    | Verified changes retain a cleanup artifact                                                                     |
| `route-include.interrupted`                   | Review retained effects before retrying                                                                        |

## Conformance

Run the [registration tests](../_route.md#registration-tests).
Prove field-wise merging, hand-written registration, and Include followed by Index with identical loader bytes.
