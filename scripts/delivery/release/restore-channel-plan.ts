import assert from "node:assert/strict";
import { valid } from "semver";
import { AliasPackageName, MainPackageName, PlatformPackages } from "../package-model.ts";
import { AllTargets } from "../targets.ts";
import { releaseChannel, ReleaseChannel } from "./release-selection.ts";
import { distTagArguments } from "../npm/dist-tag.ts";

export interface ChannelRestore {
  name: string;
  version: string;
  channel: string;
}

export function restoreChannels(version: string, channels?: string): string[] {
  assert.ok(valid(version), "--version must be an exact SemVer.");
  const selected = channels === undefined ? [ReleaseChannel.latest, releaseChannel(version)] : channels.split(",").map((channel) => channel.trim());
  assert.ok(selected.length > 0 && selected.every((channel) => /^[a-z][a-z0-9-]*$/u.test(channel)), "--channels must list npm tags such as latest,beta.");
  return [...new Set(selected)];
}

export function restoreChannelPlan(version: string, previous: string, includeAlias: boolean, channels?: string): ChannelRestore[] {
  assert.ok(valid(previous), "--to must be an exact SemVer.");
  const tags = restoreChannels(version, channels);
  const names = [...AllTargets.map((rid) => PlatformPackages[rid].packageName), MainPackageName, ...(includeAlias ? [AliasPackageName] : [])];
  return names.flatMap((name) => tags.map((channel) => ({ name, version: previous, channel })));
}

export function restoreArguments(change: ChannelRestore): string[] {
  return distTagArguments(change.name, change.version, change.channel);
}

export function restoreCommands(plan: readonly ChannelRestore[]): string[] {
  return plan.map((change) => `npm ${restoreArguments(change).join(" ")}`);
}

// Checks every package before any change. Only the alias may lack the previous version, because the bad
// release may have introduced it. It is skipped and returned so its tags can be handled by hand. Any other
// missing package means --to is wrong, so nothing changes.
export function applyRestorePlan(plan: readonly ChannelRestore[], exists: (name: string, version: string) => boolean, apply: (change: ChannelRestore) => void): string[] {
  const skipped = [...new Set(plan.map((change) => change.name))].filter((name) => !exists(name, plan.find((change) => change.name === name)?.version ?? assert.fail()));
  const missing = skipped.filter((name) => name !== AliasPackageName);
  assert.ok(missing.length === 0, `The --to version does not exist for ${missing.join(", ")}. Only the alias may lack it, so check --to.`);
  for (const change of plan) if (!skipped.includes(change.name)) apply(change);
  return skipped;
}
