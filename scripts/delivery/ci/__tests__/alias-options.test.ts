import assert from "node:assert/strict";
import { test } from "node:test";
import { readOptions } from "../../options.ts";
import { CiCommand } from "../command-names.ts";
import { SmokeArguments, SmokeOption } from "../smoke-checks.ts";

const Version = "0.9.0-beta.18";
const smoke = (...flags: readonly string[]) => readOptions(CiCommand.smoke, [...SmokeArguments.version, Version, ...flags.map((flag) => `--${flag}`)]);

test("public smoke checks each new channel only on request, because older versions don't have them", () => {
  const plain = smoke();
  assert.deepEqual([plain?.["npm-alias"], plain?.pypi], [undefined, undefined]);
  const aliasOnly = smoke(SmokeOption.npmAlias);
  assert.deepEqual([aliasOnly?.["npm-alias"], aliasOnly?.pypi], [true, undefined]);
  const pypiOnly = smoke(SmokeOption.pypi);
  assert.deepEqual([pypiOnly?.["npm-alias"], pypiOnly?.pypi], [undefined, true]);
});
