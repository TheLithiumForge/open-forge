import assert from "node:assert/strict";
import { AssertionError } from "node:assert";
import { test } from "node:test";
import { applyRestorePlan, restoreArguments, restoreChannelPlan, restoreChannels } from "../restore-channel-plan.ts";
import { distTagArguments, DistTagCommand } from "../../npm/dist-tag.ts";
import { AliasPackageName, MainPackageName, PlatformPackages } from "../../package-model.ts";
import { AllTargets } from "../../targets.ts";
import { ReleaseChannel } from "../release-selection.ts";

const BadBeta = "0.9.0-beta.11";
const PreviousBeta = "0.9.0-beta.10";
const BadStable = "1.0.1";
const PreviousStable = "1.0.0";
const Channels = { beta: "beta", preview: "preview" } as const;
const Names = [...AllTargets.map((rid) => PlatformPackages[rid].packageName), MainPackageName, AliasPackageName];

for (const [version, previous, channels, expected] of [
  [BadBeta, PreviousBeta, undefined, [ReleaseChannel.latest, Channels.beta]],
  [BadStable, PreviousStable, undefined, [ReleaseChannel.latest]],
  [BadBeta, PreviousBeta, Channels.preview, [Channels.preview]],
  [BadStable, PreviousStable, `${ReleaseChannel.latest},${Channels.preview}`, [ReleaseChannel.latest, Channels.preview]],
] as const) {
  test(`restore commands for ${version} with ${channels ?? "default channels"}`, () => {
    assert.deepEqual(restoreChannels(version, channels), expected);
    const plan = restoreChannelPlan(version, previous, true, channels);
    assert.deepEqual(
      plan.map(restoreArguments),
      Names.flatMap((name) => expected.map((channel) => [DistTagCommand.command, DistTagCommand.add, `${name}@${previous}`, channel])),
    );
    for (const change of plan) assert.deepEqual(restoreArguments(change), distTagArguments(change.name, change.version, change.channel));
  });
}

test("restore validates exact versions and channel lists", () => {
  assert.throws(() => restoreChannelPlan("invalid", PreviousBeta, true));
  assert.throws(() => restoreChannelPlan(BadBeta, "invalid", true));
  assert.throws(() => restoreChannels(BadBeta, ""));
  assert.throws(() => restoreChannels(BadBeta, "latest,invalid tag"));
  assert.deepEqual(restoreChannels(BadBeta, " latest,latest "), [ReleaseChannel.latest]);
});

test("without the alias, recovery leaves its name alone", () => {
  assert.deepEqual(
    [...new Set(restoreChannelPlan(BadBeta, PreviousBeta, false).map((change) => change.name))],
    Names.filter((name) => name !== AliasPackageName),
  );
});

test("apply checks every package first and skips only an alias without the previous version", () => {
  const plan = restoreChannelPlan(BadBeta, PreviousBeta, true);
  const checked: string[] = [];
  const applied: typeof plan = [];
  const skipped = applyRestorePlan(
    plan,
    (name, version) => {
      assert.equal(applied.length, 0);
      assert.equal(version, PreviousBeta);
      checked.push(name);
      return name !== AliasPackageName;
    },
    (change) => applied.push(change),
  );
  assert.deepEqual(checked, Names);
  assert.deepEqual(skipped, [AliasPackageName]);
  assert.deepEqual(
    applied,
    plan.filter((change) => change.name !== AliasPackageName),
  );
});

test("apply changes nothing when the scoped or a platform package lacks the previous version", () => {
  const plan = restoreChannelPlan(BadBeta, PreviousBeta, true);
  const required = Names.filter((name) => name !== AliasPackageName);
  // A mistyped --to is missing for every package. One missing scoped or platform package is enough to stop.
  for (const missing of [Names, ...required.map((name) => [name])]) {
    const applied: typeof plan = [];
    assert.throws(
      () =>
        applyRestorePlan(
          plan,
          (name) => !missing.includes(name),
          (change) => applied.push(change),
        ),
      AssertionError,
    );
    assert.deepEqual(applied, []);
  }
});
