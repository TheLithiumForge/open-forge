import assert from "node:assert/strict";
import { AssertionError } from "node:assert";
import { execFileSync } from "node:child_process";
import { existsSync, mkdirSync, mkdtempSync, readFileSync, readdirSync, rmSync, writeFileSync } from "node:fs";
import { tmpdir } from "node:os";
import { dirname, join } from "node:path";
import { test, type TestContext } from "node:test";
import { pack } from "../pack.ts";
import { createManifest } from "../manifest.ts";
import { sourceIdentity } from "../source.ts";
import { ArchiveSuffix, deliveryDirectory, DevelopmentPublish, hostRuntime, nativeDirectory, suites, ThirdPartyNotices } from "../layout.ts";
import { PlatformPackages } from "../package-model.ts";
import { inspectPackageContents } from "../package-contents.ts";
import { PythonPackage, wheelInfo } from "../pypi/wheel-model.ts";
import { pythonVersion } from "../pypi/version.ts";
import { readZipEntry } from "../pypi/zip-entry.ts";
import { HostArtifactCount } from "../package-model.ts";
import { readPublication } from "../npm/publication.ts";

const version = "0.0.0";
// A valid npm prerelease with no PEP 440 wheel version.
const unsupportedPrerelease = "0.0.0-preview.1";
const nativeBytes = "inert native fixture: packaging must never execute this";

const previousPack = "previous pack";

// A committed fixture repository holding an untested native build of `builtVersion`.
function untestedBuild(context: TestContext, builtVersion: string) {
  const root = mkdtempSync(join(tmpdir(), "open-forge-untested-pack-"));
  context.after(() => rmSync(root, { force: true, recursive: true }));
  const write = (path: string, content: string) => {
    mkdirSync(dirname(join(root, path)), { recursive: true });
    writeFileSync(join(root, path), content);
  };
  write("package.json", JSON.stringify({ version: builtVersion, private: true }));
  write("LICENSE", "owned fixture license\n");
  write("README.md", "# Fixture readme\n");
  write(ThirdPartyNotices, "owned fixture notices\n");
  const git = (args: string[]) => execFileSync("git", args, { cwd: root, stdio: "pipe" });
  git(["init", "--quiet"]);
  git(["add", "package.json", "LICENSE", "README.md", ThirdPartyNotices]);
  git(["-c", "user.name=Fixture", "-c", "user.email=fixture@example.invalid", "-c", "commit.gpgsign=false", "commit", "--quiet", "-m", "Fixture"]);
  const rid = hostRuntime();
  const delivery = deliveryDirectory(rid);
  const native = `${nativeDirectory(rid)}/open-forge/OpenForge.Cli${process.platform === "win32" ? ".exe" : ""}`;
  write(native, nativeBytes);
  write(`${delivery}/build/launcher/npm/open-forge.js`, 'throw new Error("An untested pack must not execute its launcher");');
  write(`${delivery}/build/launcher/package-model.js`, "export {};\n");
  write(`${DevelopmentPublish}/fixture`, "inert development closure");
  const source = sourceIdentity(root);
  const manifest = {
    ...createManifest(root, { ...source, rid, version: builtVersion }, [native], [`${delivery}/build`, DevelopmentPublish, nativeDirectory(rid)]),
    ...source,
    tested: false,
  };
  const manifestPath = `${delivery}/manifest.json`;
  write(manifestPath, JSON.stringify(manifest));
  return { root, rid, delivery, native, manifest, manifestPath, write };
}

test("skip-tests packs an unqualified build without execution, preserves integrity checks and cannot authorize native publication", (context) => {
  const { root, rid, delivery, native, manifest, manifestPath, write } = untestedBuild(context, version);
  assert.throws(() => pack(root, rid), /test:built/);
  pack(root, rid, true);
  const output = join(root, delivery, "packages");
  const metadata = JSON.parse(readFileSync(join(output, "package.json"), "utf8"));
  assert.equal(metadata.tested, false);
  assert.equal(JSON.parse(readFileSync(join(root, manifestPath), "utf8")).tested, false);
  assert.equal(existsSync(join(output, "journey")), false, "No npm installation test ran.");
  assert.equal(metadata.files.length, HostArtifactCount);
  for (const tarball of readdirSync(output).filter((name) => name.endsWith(".tgz"))) {
    const contents = inspectPackageContents(output, tarball);
    assert.ok(contents.files.some((file) => file.path === "LICENSE"));
    assert.equal(
      contents.files.some((file) => file.path === ThirdPartyNotices),
      contents.name === PlatformPackages[rid].packageName,
      "Only the platform package carries the native executable and its notices.",
    );
    assert.equal(contents.version, version);
  }
  const packed = metadata.files.map((file: { path: string }) => file.path);
  const wheel = readFileSync(
    join(
      output,
      packed.find((path: string) => path.endsWith(PythonPackage.suffix)),
    ),
  );
  const wheelNotices = `${wheelInfo(pythonVersion(version))}/${PythonPackage.notices}`;
  assert.deepEqual(readZipEntry(wheel, wheelNotices), readFileSync(join(root, ThirdPartyNotices)), "The wheel carries the executable and its notices.");
  const archive = packed.find((path: string) => path.endsWith(ArchiveSuffix));
  const archived = execFileSync("tar", ["-tzf", join(output, archive)], { encoding: "utf8" })
    .split(/\r?\n/u)
    .filter(Boolean)
    .sort();
  assert.deepEqual(archived, [PlatformPackages[rid].nativeFileName, "LICENSE", ThirdPartyNotices].sort());
  // Simulate later .NET qualification: skipped npm installation still blocks native publication.
  const reports = `${delivery}/reports`;
  const passedReport = {
    reportFormat: "CTRF",
    results: { summary: { tests: 1, passed: 1, failed: 0, skipped: 0, pending: 0, other: 0 }, tests: [{ status: "passed" }], extra: { suites: [{ errors: [] }] } },
  };
  for (const suite of suites(rid)) write(`${reports}/${suite.name}/results.json`, JSON.stringify(passedReport));
  write(manifestPath, JSON.stringify({ ...manifest, tested: true, reports }));
  assert.throws(() => readPublication(root, "native"), /Untested packages/);
  write(native, "changed native bytes");
  assert.throws(() => pack(root, rid, true), /Changed artifact/);
  write(native, nativeBytes);
  write("LICENSE", "changed source license");
  assert.throws(() => pack(root, rid, true), /Source changed/);
});

test("an unsupported prerelease shape fails before pack removes or writes any output", (context) => {
  const { root, rid, delivery, write } = untestedBuild(context, unsupportedPrerelease);
  const previousPackPath = `${delivery}/package-path.txt`;
  write(previousPackPath, previousPack);
  assert.throws(() => pack(root, rid, true), AssertionError);
  assert.equal(readFileSync(join(root, previousPackPath), "utf8"), previousPack);
  assert.equal(existsSync(join(root, delivery, "packages")), false);
});
