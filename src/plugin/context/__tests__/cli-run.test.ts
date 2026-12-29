import assert from "node:assert/strict";
import { test } from "node:test";
import { cliOutput, remainingTimeout } from "../open-forge-cli.ts";

/** Uptimes with a fractional millisecond part, as `process.uptime()` reports them. */
const earlyUptime = 1_234.567;
const lateUptime = 7_890.123;
const expiredUptime = 25_000.5;
const output = "{}";

test("the CLI timeout is a whole number of milliseconds while the hook has time left", () => {
  for (const uptime of [earlyUptime, lateUptime]) {
    const timeout = remainingTimeout(uptime);
    assert.ok(timeout !== undefined && Number.isInteger(timeout) && timeout > 0, String(timeout));
  }
  assert.equal(remainingTimeout(expiredUptime), undefined);
});

test("a run that errored is a failed lookup even when it printed something", () => {
  assert.equal(cliOutput({ error: new Error("spawnSync ETIMEDOUT"), stdout: output }), undefined);
  assert.equal(cliOutput({ stdout: output }), output);
});
