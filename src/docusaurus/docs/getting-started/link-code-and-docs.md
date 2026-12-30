---
title: Link code and docs
description: Point from code to the document that explains it and back, and let the CLI tell you when one of them moves or changes its name.
---

# Link code and docs

A comment in your code can name the document that explains it, and Open Forge keeps the link working when either side moves.

E.g. your CSV export uses semicolons because your customers open the files in Excel. That reason lives in a document. Without a link, the next person or agent to read the code sees an odd choice and "fixes" it.

## Link from code

Put `@open-forge` and the path at the start of a comment. What follows says why the link is there:

```ts title="src/export/csv.ts"
// @open-forge .agents/memory/crystallized/csv-format.md#separator why it's a semicolon
export function toCsv(rows: readonly string[][]): string {
  // ...
}
```

The path starts at the root of your repository. A path with `./` or `../` starts next to the file. The part after `#` is a heading in the document. It works in any language with comments, and in Markdown as an HTML comment.

If your code uses another naming style, you can also write `@OpenForge`, `@openForge` or `@open_forge`. They all do the same.

## Link from a document

Use a normal Markdown link, and name the function, class or member after `#`:

```md title=".agents/memory/crystallized/csv-format.md"
---
description: Why our CSV exports use semicolons
tags: [Memory, Crystallized]
---

# CSV format

## Separator

Exports use UTF-8 and semicolons, because our customers open them in Excel. The code is in [toCsv](../../../src/export/csv.ts#toCsv).
```

Then run `open-forge index`, so agents find the document too.

Prefer a name over line numbers. `csv.ts#toCsv` still works after someone adds ten lines above it. `csv.ts#L2-L4` would point at different code, and the check would still pass, because those lines exist. Use lines such as `#L10-L20` for files without names, such as JSON or YAML.

## See the links

`references` lists the links of one file in both directions:

```text
$ open-forge references .agents/memory/crystallized/csv-format.md
.agents/memory/crystallized/csv-format.md
  in   ./src/export/csv.ts:1:4
  out  :10:92   ../../../src/export/csv.ts#toCsv
```

## Catch broken links

`doctor` checks every link. Rename the function to `writeCsv`, and the document's link no longer finds it:

```text
$ open-forge doctor
No errors. 1 warning was recorded.
  Warning  .agents/memory/crystallized/csv-format.md:10:92  Linked symbol was not found
         A dotted symbol part in ../../../src/export/csv.ts#toCsv was not found as an identifier token in the file.
Next: Fix the link by hand.
```

`doctor` returns a nonzero exit code for warnings, so it can check your links in CI.

## Move a file

When you move a file, `repair` finds the links that pointed to it. It looks for the old version in Git, so commit your files before you move one. If you followed the example above, change the name back to `toCsv` first.

What comes next depends on the file:

- A document that Open Forge lists - move it, and run `repair` before you commit the move. It compares the document with its last committed version, so it recognizes the document even after small edits.
- A code file - move it and commit. Then `repair` offers the new place that Git recorded, and you choose it.

Here the document got a new name:

```text
$ open-forge repair --dry-run
Would repair 1 link.
  src/export/csv.ts:1:16
    .agents/memory/crystallized/csv-format.md#separator ->
    .agents/memory/crystallized/export-format.md#separator
    crystallized/csv-format.md was renamed to crystallized/export-format.md,
    same content
  .agents/memory/crystallized/_crystallized.md  Entries would be updated
```

Then run `open-forge repair --automatic` to apply it. It changes only the path and keeps your comment as you wrote it.

## Limits

Two things to know:

- The name check looks for the word. `#Type.Member` passes when both words appear anywhere in the file, also in a comment or a string.
- Files that Git ignores and generated files are skipped.

The [command reference](/guides/cli#comment-links) covers every comment style and the rules for repairs.

**Next:** [Keep the why](../highlights.md#decisions-keep-the-why) with Decisions, a good target for these links.
