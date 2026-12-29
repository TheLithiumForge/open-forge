import assert from "node:assert/strict";
import { copyFileSync } from "node:fs";
import { basename, join } from "node:path";
import { hashArtifact } from "../manifest.ts";
import { readPackage } from "../package-json.ts";
import { readTargets } from "../targets.ts";
import { assertSeparateDirectories, validateOutput, resetOutput } from "../output.ts";
import { pythonVersion } from "./version.ts";
import { PythonPackage, wheelName } from "./wheel-model.ts";
import { assertSourceLicenses } from "./validate-wheel.ts";

export const PyPIOutput = "artifacts/pypi";

export function releaseWheels(root: string, directory: string, source: { sha: string; dirty: boolean }, version: string): string[] {
  assert.equal(source.dirty, false, "PyPI release requires committed source.");
  assert.ok(!pythonVersion(version).includes("+"), "PyPI rejects local development versions.");
  const manifest = readPackage(validateOutput(root, `${directory}/release.json`));
  assert.equal(manifest["sha"], source.sha);
  assert.equal(manifest["version"], version);
  const targets = readTargets(manifest["targets"]);
  const artifacts = manifest["artifacts"];
  assert.ok(Array.isArray(artifacts));
  const wheels = artifacts.filter(
    (entry: unknown) => typeof entry === "object" && entry !== null && "path" in entry && typeof entry.path === "string" && entry.path.endsWith(PythonPackage.suffix),
  );
  assert.equal(wheels.length, targets.length, "PyPI release must include one wheel for each selected target.");
  return targets.map((target) => {
    const path = wheelName(pythonVersion(version), target);
    const matches = wheels.filter((entry: unknown) => typeof entry === "object" && entry !== null && "path" in entry && entry.path === path);
    assert.equal(matches.length, 1, "Missing or repeated release wheel.");
    const entry: unknown = matches[0];
    assert.ok(typeof entry === "object" && entry !== null && "sha256" in entry && typeof entry.sha256 === "string");
    assert.equal(hashArtifact(root, `${directory}/${path}`), entry.sha256, "Wheel bytes changed after collection.");
    const wheel = validateOutput(root, `${directory}/${path}`);
    assertSourceLicenses(root, wheel, version);
    return wheel;
  });
}

export function preparePyPI(root: string, directory: string, source: { sha: string; dirty: boolean }, version: string): void {
  assertSeparateDirectories(validateOutput(root, directory), validateOutput(root, PyPIOutput));
  const wheels = releaseWheels(root, directory, source, version);
  const output = resetOutput(root, PyPIOutput);
  for (const wheel of wheels) copyFileSync(wheel, join(output, basename(wheel)));
}
