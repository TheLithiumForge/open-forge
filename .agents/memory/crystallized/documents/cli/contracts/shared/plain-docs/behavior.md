---
open-forge:
  description: Form one deterministic plain-docs plan from uninstall's selection, the strip parts and flatten before either command writes
  responsibility: Define how uninstall and export form and check their shared plan before each command applies or writes it
  tags: [Memory, Crystallized, CLI, Command, Contract, Strip, Uninstall, Export, Behavior, CurrentTruth]
---

# Plain-Docs Plan Behavior Contract

The [Interface Contract](interface.md) defines the flags, parts, document set and flatten. [`uninstall`](../../uninstall/behavior.md) applies the plan in place. [`export`](../../export/behavior.md) writes it to a destination.

## Plan Before Effects

Read the workspace layout, settings and ownership once. Settings or a lock that can't be read stop the run as `<command>.ownership-unavailable`. For an export, take the [files the copy holds](../../export/interface.md#what-the-copy-holds) first. Documents, removals and flatten collisions outside them don't count. Select removals as the [uninstall Behavior](../../uninstall/behavior.md#select-removals) defines. Check each component below the workspace root before entering an inventory root or flatten folder. Skip a path at its first symbolic link or junction and report that link once. Enumerate the remaining documents without following links and read each one as strict UTF-8. The Interface defines what happens to [a document that can't be read](interface.md#documents). Parse each document through the shared Markdown and YAML readers. The plan adds no second parser. It uses the parser's frontmatter and link spans and edits only those spans, or the comment that holds a comment link.

Form every edit for every document before the first effect. Edits never overlap, and an edit inside a removed span is dropped. A stripped link loses only the source around its text, so an edit inside that text still applies, such as the flatten relink of an image. When a part can't edit something without losing meaning, skip the smallest piece that is unclear: the frontmatter of one document, one entrypoint, one comment or one link. Report it once and continue with the other edits. Plan the folder removals before the links, so a kept link can follow a folder that flatten emptied and a link without a target can be counted. Resolve link destinations through the shared local-destination rules, against each document's current location, then compute flattened spellings from the new locations.

## Determinism

The same workspace bytes and options give the same plan and the same bytes. Documents are visited in ordinal path order. Parts apply in the fixed order `frontmatter` or `metadata`, then `entrypoints`, then `links`, then flatten relinks. Plan entries are ordered by path, with folder removals last and deepest first. No time, randomness, environment or file-system enumeration order reaches the plan or the written bytes.

A preview, a refusal and a verified no-op take no lock and create no runtime state.

## Required Evidence

Cover each part alone and combined, root and `open-forge:` frontmatter, foreign keys, CRLF bodies, a frontmatter block without other keys, whole frontmatter removal with and without `metadata`, prose between rules, malformed and incomplete opening blocks, a YAML sequence, a native `SKILL.md` under both, a comment between a removed list and the next key, entrypoints with and without user text, an edited managed entrypoint with and without its name, a handwritten `index.md` alone and beside a generated entrypoint, a linked parent of a route, inline and reference links, links in `Entries` lists, fragment-only, folder, image, external and code-span links, comment links alone on their line and inline, comment links next to other text, a definition an image shares with a link, a document that isn't UTF-8 or is held open, flatten moves, relinks and collisions, a link to an emptied folder and a link to a removed file. Include the eval harness's cases as Integration fixtures that compare exact bytes, copied into the test project with a note that records their origin. Verify dry-run parity, no writes on preview or refusal and repeated runs.
