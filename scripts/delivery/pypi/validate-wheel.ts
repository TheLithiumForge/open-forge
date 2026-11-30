import { execFileSync } from "node:child_process";
import { createHash } from "node:crypto";
import { join } from "node:path";
import { PlatformPackages, type SupportedRuntime } from "../package-model.ts";
import { hostWheel } from "./wheel.ts";

// Returns the expected wheel's SHA-256 rather than its bytes. A failing deepEqual on whole wheels builds a
// byte-by-byte diff that takes tens of seconds and many gigabytes, which has starved the CI runner.
export function expectedHostWheel(directory: string, version: string, runtime: SupportedRuntime): { name: string; sha256: string } {
  const archive = join(directory, `open-forge-${version}-${runtime}.tar.gz`);
  const extract = (path: string) => execFileSync("tar", ["-xOf", archive, path], { maxBuffer: 256 * 1024 * 1024 });
  const wheel = hostWheel(version, runtime, extract(PlatformPackages[runtime].nativeFileName), extract("LICENSE"));
  return { name: wheel.name, sha256: createHash("sha256").update(wheel.bytes).digest("hex") };
}
