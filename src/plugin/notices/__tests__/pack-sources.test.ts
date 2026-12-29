import assert from "node:assert/strict";
import { test } from "node:test";
import { packSources } from "../pack-sources.ts";

const introduction = "Introduction";
const sources = [
  { path: ".agents/a.md", text: "a".repeat(100) },
  { path: ".agents/b.md", text: "b".repeat(100) },
  { path: ".agents/c.md", text: "c".repeat(100) },
];
const roomForOneSource = 260;

test("every source goes in whole, in order, when the budget allows", () => {
  const packed = packSources(introduction, sources, Number.MAX_SAFE_INTEGER);
  assert.deepEqual(
    packed.included,
    sources.map((source) => source.path),
  );
  assert.deepEqual(packed.listed, []);
});

test("sources that don't fit follow as paths, and the notice stays within the budget", () => {
  const packed = packSources(introduction, sources, roomForOneSource);
  assert.deepEqual(packed.included, [sources[0]?.path]);
  assert.deepEqual(packed.listed, [sources[1]?.path, sources[2]?.path]);
  assert.ok(packed.text.length <= roomForOneSource);
});

test("no sources give an empty notice", () => {
  assert.deepEqual(packSources(introduction, [], Number.MAX_SAFE_INTEGER), { text: "", included: [], listed: [] });
});
