import { setTimeout } from "node:timers/promises";
import { parseArgs } from "node:util";
import { repositoryRoot } from "../repository.ts";
import { sourceIdentity } from "../source.ts";
import { committedVersion } from "../version.ts";
import { reportFailure } from "../process.ts";
import { releaseChannel } from "./release-selection.ts";
import { checkpointSeconds, MillisecondsPerSecond, publicationPlan, readReleaseTarget, ReleaseDirectory } from "./release-plan.ts";
import { readReleasePlan } from "./read-release-plan.ts";
import { releaseSwitches } from "./release-switches.ts";

try {
  const { values } = parseArgs({
    options: {
      from: { type: "string", default: ReleaseDirectory },
      target: { type: "string" },
      tag: { type: "string" },
      wait: { type: "string" },
      pypi: { type: "boolean" },
      "npm-alias": { type: "boolean" },
    },
  });
  const version = committedVersion(repositoryRoot);
  const target = readReleaseTarget(values.target ?? process.env["RELEASE_TARGET"]);
  const channel = values.tag ?? releaseChannel(version);
  const seconds = checkpointSeconds(values.wait);
  const switches = releaseSwitches(process.env);
  const plan = readReleasePlan(repositoryRoot, values.from, sourceIdentity(repositoryRoot), version, target, channel, {
    npmAlias: values["npm-alias"] ?? switches.npmAlias,
    pypi: values.pypi ?? switches.pypi,
  });
  process.stdout.write(`${publicationPlan(plan)}\nWaiting ${seconds} seconds before publication. Cancel now to publish nothing.\n`);
  await setTimeout(seconds * MillisecondsPerSecond);
} catch (error) {
  reportFailure(error);
}
