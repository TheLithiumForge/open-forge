---
open-forge:
  description: Accepted current technology-neutral resolution and conformance for shared CLI source references
  responsibility: Define how a conforming implementation classifies, resolves, disambiguates, and reports source references without selecting technology
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Source, Reference, Behavior, CurrentTruth]
---

# CLI Source References Behavior Contract

The CLI classifies each [source reference](interface.md) before it resolves the source against the catalogue.

Follow the [runtime storage exclusions](../../../shared-operation-contract.md#runtime-storage) even for direct paths and links.

## Layout Evidence

Resolve identity from the catalogue’s selected layout, not from settings reads inside source resolution. Preserve layout, aliases, included `./path` identities and conditions during reconstruction. Literal paths never undergo package mapping. Membership does not grant mutation authority. See the [shared layout contract](../../../shared-operation-contract.md#workspace-layout).

## Reference Invariants

Authored Markdown destinations use the [shared local-destination rules](../../../shared-operation-contract.md#authored-local-destinations),
including contained folder targets. This does not widen source-reference operands
to accept directories where their command requires a source file.
Their [two accepted spellings](interface.md#authored-local-destination-spellings)
are distinct from literal source paths and IDs. Generated navigation writes
Index form, diagnosis accepts both forms, and admitted repairs use Index form.
Generated destinations reject raw URI delimiters before decoding. Encoded filename
punctuation, including `%23`, is part of the decoded path, not a fragment or query.

- A source-reference request is classified by the public prefix rule in
  [Accepted Forms](interface.md#accepted-forms). The resolver never guesses
  whether a value is an ID or an exact path.
- ID identity is derived for the current invocation from the selected workspace.
  It is not authority, routing, indexing, management, or a stored registry.
- Exact paths and IDs remain bounded by the public source kind, workspace, and
  route-meaning conditions in [Path Resolution](interface.md#path-resolution),
  [Entrypoints](interface.md#entrypoints), and [Errors](interface.md#errors).
- Resolution alone does not grant write, overwrite, delete, force, or ownership
  authority. The interactive collision boundary in
  [Interactive Use](interface.md#interactive-use) is part of this invariant.

## Local Fragment Checks

Comment extraction and path interpretation follow [Comment Links](interface.md#comment-links). Keep exact occurrence and target-word spans in the shared source-reference layer. Consume the Markdown parser's opaque and HTML facts to exclude Markdown code examples. Code comment recognition uses the file's comment delimiters and handles the declared marker grammar without treating the surrounding programming language as Markdown. Only Markdown sources contribute native Markdown images. Reuse content and parsed documents from the retained diagnosis during comment discovery. Read newly discovered file content only when retained text is unavailable. Keep read failures distinct from an empty result.

For historical heading suggestions, compare parsed old and current headings within
the changed line ranges of the Git target diff. Use a unique removed and added
heading pair of the same level before the old section-content hash fallback.
Keep heading-diff, section-content and weak unique-slug evidence distinct.
A history read covers the links whose target or heading is missing. It runs one
`git blame --porcelain` per source file, with one `-L` range per broken-link line,
and maps each line to its commit. It runs the name-status rename diff once per
commit, and `git show` of the old target and the target diff once per commit and
target path. Entries keep the order of the links. Each Git invocation in a
history read has its own five-second deadline under the
[rename evidence](../../../technical-designs/forgiving-maintenance.md#observation-model) timeout rules.
A timeout stops the read and marks it incomplete. There is no shared time budget
or commit cap.

Resolve the contained target and classify its kind before parsing. Use the
[local fragment rules](interface.md#local-fragments) for Markdown headings,
file line ranges and lexical symbols. Read file bytes only when a fragment needs
them. Keep unreadable bytes and invalid UTF-8 separate from failed fragment checks.
A failed file fragment keeps the target path and has no heading correction or
automatic repair proposal.

## Reference Classification

At request resolution, a value beginning with `.agents/` or `./` is an
exact workspace-path request. Every other value is an ID request, including a
value that looks like a relative filesystem path. The `./` prefix selects an exact contained workspace file, as stated in
[Accepted Forms](interface.md#accepted-forms) and [Command Use](interface.md#command-use).

## Input Normalization

Shell parsing removes supported surrounding quotes before the CLI receives the
operand. The resolver preserves the resulting ID or path value, including spaces
and Unicode, and does not implement another quote language after argument
parsing. Documented path input uses `/` on every operating system.

Backslash input, case compatibility, filesystem aliases, and exact physical
identity are realized within the CLI Architecture's BCL-first filesystem
boundary. The resolver does not add compatibility or alias semantics beyond the
public identity rules. See [Quoting Spaces And Special Characters](interface.md#quoting-spaces-and-special-characters)
and [Path Resolution](interface.md#path-resolution).

## ID Derivation

For each invocation, derivation enumerates supported files under the selected
workspace’s primary content locations and starts each identity from its canonical
layout-relative path, retaining `skills/` for native Skills. It uses `/` between segments, removes `.md` from
Markdown files, applies recognized-entrypoint and `SKILL.md` folder identity,
keeps meaningful non-Markdown extensions, preserves exact case, spaces, and
Unicode, and rejects `.` and `..` segments.

These are the mechanics behind the complete public examples and derivation rules
in [Automatic Source IDs](interface.md#automatic-source-ids). The resolver does
not persist the result in frontmatter or a registry.

## Entrypoint Identity

Entrypoint identity is computed from the containing folder rather than the
recognized entrypoint filename. Compatibility entrypoint names receive the same
folder-based treatment when the Framework recognizes them. If a folder contains
more than one recognized entrypoint, exact path inspection may still identify a
file, but a command requiring valid route meaning blocks on the ambiguous route
relationship. It does not silently choose an entrypoint.

The identity and route boundary follows [Entrypoints](interface.md#entrypoints).

## Exact Path Resolution

Use the same exact-reference spelling with filename and extension whenever an outside source is admitted. Registration grants no short ID, alias or search precedence. Registration or retained inclusion still determines discovery and whether a result has a source operand identity, so deregistration need not preserve command admission. Inventory and included-edge merge preserve each row's parent, metadata, conditions, span, order and aliases. Existing primary identities and base/overwrite ownership survive physical collapse. Effective included metadata keeps the first-reaching row. An alias can resolve a read without granting mutation authority.

Included aliases of the same contained physical file resolve to the first retained
source and its catalogue parent. They do not create another source ID or repeat
the file. A required alias row can select that retained source through its parent.

For a path-form request, the resolver starts at the selected workspace, accepts
the public path prefixes, reports a workspace-relative canonical path, and
uses documented `/` input. It proves that the path remains lexically and
physically inside the selected workspace and that it identifies a source kind
supported by the selected command. It does not reinterpret the path as another
workspace or external source.

The resolver keeps the backslash, case, alias, and exact-physical-identity
realization within the CLI Architecture's filesystem boundary. It does not
silently add compatibility behavior for them. The public boundary is in [Path
Resolution](interface.md#path-resolution).

For an eligible primary-content file link, derive the logical identity from the [destination path](interface.md#path-resolution). Never substitute a Library ID or its source root.

## ID Resolution

For an ID-form request, the resolver derives identities from the current selected
workspace and compares the complete input value exactly. It performs no case
correction, fuzzy or synonym matching, percent decoding, or semantic search.

It forms one of the public cardinality outcomes: one source continues, no source
forms invalid input with a useful next action, and several sources enter the
collision flow. Generated `Entries` may validate and order routed sources, but
they cannot become the only identity source or hide a supported file present in
the workspace graph. These mechanics conform to [ID Resolution](interface.md#id-resolution).

## Collision Handling

Collision handling retains every source candidate that derives the requested ID.
The resolver does not choose by file kind, generated order, modification time,
directory depth, or likely intent.

### Interactive Use

An interactive flow may present every candidate and collect one source-reference
choice. That choice completes only the reference-resolution step. It does not
acquire write, overwrite, delete, force, or ownership authority. The caller-visible
choice and example remain in [Interactive Use](interface.md#interactive-use).

### Non-Interactive And JSON Use

For non-interactive and JSON requests, an unresolved collision forms `blocked`
with every candidate path. The resolver neither prompts nor selects a default.
An exact path resolves the intended candidate through the normal path flow. No
new qualifier syntax is introduced while exact paths remain sufficient. See
[Non-Interactive And JSON Use](interface.md#non-interactive-and-json-use).

## Overwrite Resolution

When a base and adjacent overwrite companion form a valid pair, the resolver
uses one logical source identity and reads or inspects the base before the
overwrite. A selection by ID, base path, or overwrite path reaches that complete
logical source. The overwrite is not emitted as an independent source.

An orphan overwrite has no valid inherited route. The resolver may retain its
exact path as broken evidence, but it does not treat the orphan as a valid
standalone source. These invariants implement [Overwrite Companions](interface.md#overwrite-companions).

## Operand Resolution

Apply the [operand rules](interface.md#command-use) before resolving a source. For creation, check that the command defines one unambiguous target shape. If an ID could select several shapes, block and request an exact path. Resolving an identity grants no right to write or take ownership.

## Result Construction

Build one typed result with the [source ID and path](interface.md#result-display) in separate fields. Keep every candidate path when an ID is ambiguous. Use the [outside and included source rules](interface.md#accepted-forms) to distinguish exact references, catalogue identities and null IDs for linked reads. Always keep the workspace-relative path. Rendering never resolves a second identity or runs resolution again.

## Error Conformance

Use the [error conditions and fields](interface.md#errors) for invalid input, unsupported sources, containment escapes and ambiguous IDs or routes. Keep invalid and blocked results distinct. Never guess an unavailable identity, choose a default for an unresolved collision or add another recovery syntax.

## Verification Requirements

Gate 5 executable proof must cover:

- ID derivation for the Loader, entrypoints, ordinary Markdown, Skills, nested
  resources, spaces, Unicode, and non-Markdown resources.
- ID and path parsing without guessing.
- `.agents/...` and `./.agents/...` normalization.
- Exact-case ID matching.
- Missing, unsupported, unsafe, and escaped paths.
- ID collisions in interactive, non-interactive, and JSON use.
- Exact-path disambiguation.
- Base and overwrite selection from the ID, base path, and overwrite path.
- Orphan overwrite behavior.
- Results that show both ID and path.
- Filesystem symlink projections at eligible primary-content destinations retaining their
  canonical destination path and destination-derived automatic ID, while an
  authored local Markdown reference outside the primary content locations reports `ID: none`.
- Repeat invocations producing the same identity result for unchanged input.

## Related Sources

- [CLI Source References Interface Contract](interface.md)
- [Shared CLI Contract Set](../_shared.md)
- [CLI Architecture](../../../architecture.md)
- [Global CLI Flags Behavior Contract](../global-flags/behavior.md)
- [Context Behavior Contract](../../context/behavior.md)
- [Historical CLI Decision Agenda](../../../../../../archived/cli-release/decision-agenda-2026-08-21.md)
- [Framework path rules](../../../../framework/routing/paths.md)
- [Framework overwrite rules](../../../../framework/routing/overwrites.md)
- [Shared CLI Operation Contract](../../../shared-operation-contract.md)
