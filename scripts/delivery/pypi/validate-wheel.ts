import assert from "node:assert/strict";
import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import { readFileSync } from "node:fs";
import { join } from "node:path";
import { PlatformPackages, type SupportedRuntime } from "../package-model.ts";
import { hostWheel, sourceLicenses, type WheelLicenses } from "./wheel.ts";
import { PythonPackage, wheelInfo } from "./wheel-model.ts";
import { pythonVersion } from "./version.ts";
import { readZipEntry } from "./zip-entry.ts";

// Both checks compare bytes with Buffer.equals or a hash. A failing deepEqual on a wheel or the notices builds a
// byte-by-byte diff that takes tens of seconds and many gigabytes, which has starved the CI runner.

/** Rejects a wheel whose license or third-party notices differ from the repository's, like the npm platform-package check. */
export function assertSourceLicenses(root: string, wheel: string, npmVersion: string): void {
  const archive = readFileSync(wheel);
  const info = wheelInfo(pythonVersion(npmVersion));
  const source = sourceLicenses(root);
  const matches = (path: string, expected: Buffer) => readZipEntry(archive, `${info}/${path}`)?.equals(expected) === true;
  assert.ok(matches(PythonPackage.license, source.license), "Wheel license does not match the source.");
  assert.ok(matches(PythonPackage.notices, source.notices), "Wheel third-party notices do not match the source.");
}

/** Rejects a portable archive whose license files differ from the source, then gives the SHA-256 of the wheel its host should have packed. */
export function expectedHostWheel(directory: string, version: string, runtime: SupportedRuntime, licenses: WheelLicenses): { name: string; sha256: string } {
  const archive = join(directory, `open-forge-${version}-${runtime}.tar.gz`);
  const extract = (path: string) => execFileSync("tar", ["-xOf", archive, path], { maxBuffer: 256 * 1024 * 1024 });
  assert.ok(extract(PythonPackage.licenseFile).equals(licenses.license), "Portable license does not match the source.");
  assert.ok(extract(PythonPackage.noticesFile).equals(licenses.notices), "Portable third-party notices do not match the source.");
  const wheel = hostWheel(version, runtime, extract(PlatformPackages[runtime].nativeFileName), licenses);
  return { name: wheel.name, sha256: createHash("sha256").update(wheel.bytes).digest("hex") };
}
