import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { resolve } from "node:path";
import { test } from "node:test";
import { ThirdPartyNotices } from "../layout.ts";

const repository = resolve(import.meta.dirname, "../../..");
/** Only tests use these, so their code isn't in the executable that ships. */
const testPackages = ["TheLithium.Imprint", "xunit.v3.aot.mtp-v2", "xunit.v3.mtp-v2"];

test("the third-party notices name every package in the executable with the version it's built with", () => {
  const props = readFileSync(resolve(repository, "Directory.Packages.props"), "utf8");
  const packages = [...props.matchAll(/<PackageVersion Include="([^"]+)" Version="\[([^\]]+)\]"/g)].map(([, name = "", version = ""]) => ({ name, version }));
  const shipped = packages.filter(({ name }) => !testPackages.includes(name));
  assert.notEqual(shipped.length, 0);
  const notices = readFileSync(resolve(repository, ThirdPartyNotices), "utf8");
  const missing = shipped.filter(({ name, version }) => !notices.includes(`${name} ${version}`));
  assert.deepEqual(missing, [], `Update ${ThirdPartyNotices}: check each license text against the new version, then change the version in its list.`);
});
