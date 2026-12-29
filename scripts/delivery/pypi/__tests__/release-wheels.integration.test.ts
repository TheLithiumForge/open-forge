import assert from "node:assert/strict";
import { AssertionError } from "node:assert";
import { mkdirSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { basename, join } from "node:path";
import { test, type TestContext } from "node:test";
import { hashArtifact } from "../../manifest.ts";
import type { SupportedRuntime } from "../../package-model.ts";
import { ReleaseDirectory } from "../../release/release-plan.ts";
import { preparePyPI, PyPIOutput } from "../release-wheels.ts";
import { hostWheel } from "../wheel.ts";
import { PythonPackage } from "../wheel-model.ts";
import { WheelFixture } from "./wheel-fixtures.ts";

const Source = { sha: "a".repeat(40), dirty: false } as const;
const Target: SupportedRuntime = "win-x64";
const ReleaseManifest = "release.json";

// Writes the source's license files, then one wheel and its release.json under `directory`, as release:collect leaves them.
function collectedRelease(context: TestContext, directory: string): { root: string; manifest: string; wheel: string; bytes: Buffer } {
  const root = mkdtempSync(join(tmpdir(), "open-forge-wheel-input-"));
  context.after(() => rmSync(root, { recursive: true, force: true }));
  const input = join(root, directory);
  mkdirSync(input, { recursive: true });
  writeFileSync(join(root, PythonPackage.licenseFile), WheelFixture.licenses.license);
  writeFileSync(join(root, PythonPackage.noticesFile), WheelFixture.licenses.notices);
  const wheel = hostWheel(WheelFixture.version, Target, WheelFixture.native, WheelFixture.licenses);
  writeFileSync(join(input, wheel.name), wheel.bytes);
  const artifacts = [{ path: wheel.name, sha256: hashArtifact(input, wheel.name) }];
  const manifest = JSON.stringify({ version: WheelFixture.version, sha: Source.sha, targets: [Target], artifacts });
  writeFileSync(join(input, ReleaseManifest), manifest);
  return { root, manifest, wheel: join(input, wheel.name), bytes: wheel.bytes };
}

test("preparing wheels from a separate release folder copies them into the PyPI output", (context) => {
  const release = collectedRelease(context, ReleaseDirectory);
  preparePyPI(release.root, ReleaseDirectory, Source, WheelFixture.version);
  assert.ok(readFileSync(join(release.root, PyPIOutput, basename(release.wheel))).equals(release.bytes));
});

for (const directory of [PyPIOutput, `${PyPIOutput}/collected`])
  test(`preparing wheels from ${directory} refuses before deleting the collected release`, (context) => {
    const release = collectedRelease(context, directory);
    assert.throws(() => preparePyPI(release.root, directory, Source, WheelFixture.version), AssertionError);
    assert.equal(readFileSync(join(release.root, directory, ReleaseManifest), "utf8"), release.manifest);
    assert.ok(readFileSync(release.wheel).equals(release.bytes));
  });
