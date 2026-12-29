---
open-forge:
  description: Accepted behavior for route include planning, preservation and recovery
  responsibility: Define deterministic route include resolution, mutation and verification
  tags: [Memory, Crystallized, CLI, Release, Command, Behavior, Route, Include, Mutation, CurrentTruth]
---

# route include Behavior Contract

Route Include matches the target against Loader rows before planning registration or catalogue creation.

See the [Route rules](../_route.md#shared-rules). The [Interface](interface.md) defines inputs and results.

## Workspace Layout

Resolve categories through the layout rather than a fixed path segment. Distinguish native Skills from external includes, retain literal registered paths and revalidate the layout before effects.

## Request Resolution

Use the [registration checks](../_route.md#registration-checks) to validate paths, read the control files and match rows before planning.
Require an existing UTF-8 file or a safe existing outside directory and never infer loading metadata from its content. Resolve typed file/folder facts before planning. Keep the file operand properties and existing primary/native catalogue rules.

## Planning

Keep omitted metadata and replace only supplied fields. Preserve an identical
authored row exactly. Append a new external row after existing authored rows.
Turn a primary-category catalogue on through loader membership and use its own metadata.
Plan external file registration through the settings root-registration planner. Plan folder registration through the outside-route adapter and existing codec, preserving independent file registrations. Use the catalogue path from the checked directory. Only a new catalogue needs the scaffold composer. Keep an existing catalogue exact. For new rows only, use the [description order](interface.md#metadata-and-existing-rows). Read the target snapshot with the shared Markdown and metadata parsers. Ignore unusable values. Never copy tags or conditions from this description lookup. A missing protected catalogue blocks rather than granting restoration permission.

A folder has [one entrypoint](../../../../framework/markdown/compatibility.md#accepted-new-cli-entrypoint-filenames), and other catalogue names beside it are Markdown pages. Follow the [folder selection order](interface.md#metadata-and-existing-rows). Keep the actual filename in the loader, plan and verified layout. If the choice changes after preview, stop before writing. Keep the same path, ownership and snapshot checks under the lease.

A folder can get another entrypoint after it was included, for example when someone adds `_docs.md` beside a README or renames the README. Then move the loader row that names the earlier one to the current entrypoint, with its label, tags and conditions. Remove further rows to earlier entrypoints of the same folder. A file that is registered on its own keeps its row.

File inclusion keeps target bytes and all writes outside the two control files out of the plan. Folder inclusion adds only a necessary canonical catalogue create. Retain the before layout, intended layout and initial physical directory and leaf observations together. Registration alone does not replace those facts or insert other loading rows.

## Application And Recovery

For folders, prepare recovery for every planned control or catalogue change before effects. Compare the complete intended layout and target facts under the lease and after application, including outside registration order and independent file roots.
