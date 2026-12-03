import assert from "node:assert/strict";
import { AssertionError } from "node:assert";
import { join } from "node:path";
import { test } from "node:test";
import { assertSeparateDirectories } from "../output.ts";
import { ReleaseDirectory } from "../release/release-plan.ts";

// The input folder that the Release workflow downloads Build packages into, beside the collected release.
const ReleaseInput = `${ReleaseDirectory}-input`;

test("release input and output folders that share only a name prefix are separate", () => {
  assertSeparateDirectories(ReleaseInput, ReleaseDirectory);
  assertSeparateDirectories(ReleaseDirectory, ReleaseInput);
});

test("a release output that is, holds or sits inside its input is refused", () => {
  for (const [input, output] of [
    [ReleaseDirectory, ReleaseDirectory],
    [ReleaseDirectory, join(ReleaseDirectory, "nested")],
    [join(ReleaseDirectory, "nested"), ReleaseDirectory],
  ] as const)
    assert.throws(() => assertSeparateDirectories(input, output), AssertionError);
});
