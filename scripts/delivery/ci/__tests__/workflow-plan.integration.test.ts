import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { test } from "node:test";
import { checksPlan, jobPlan, docsPlan } from "../step-plan.ts";
import { CiCommand, NpmCommand } from "../command-names.ts";

const BuildWorkflow = new URL("../../../../.github/workflows/build.yml", import.meta.url);
const DocsWorkflow = new URL("../../../../.github/workflows/docs.yml", import.meta.url);
const ReleaseWorkflow = new URL("../../../../.github/workflows/release.yml", import.meta.url);
const PreCheckoutCommand = "git config --global core.longpaths true";
const MatrixRid = "${{ matrix.rid }}";
const Rid = "win-x64";
// Release skips its build job when it reuses a Build. GitHub then skips every later job whose `if:` has no status function.
const ReleaseJob = { build: "build", pypi: "pypi" } as const;
const StatusFunction = "!cancelled()";
const IdTokenPermission = "id-token: write";
// An exact release tag, not a branch or major tag that moves under the job.
const ExactRelease = /@v\d+\.\d+\.\d+$/u;

function runLines(text: string): string[] {
  return [...text.matchAll(/^(?: {6}- | {8})run: (.+)$/gmu)].map((match) => match[1] ?? assert.fail());
}

function workflowJobs(text: string): { name: string; needs: string[]; condition: string; body: string }[] {
  const jobs = text.slice(text.indexOf("\njobs:\n"));
  return [...jobs.matchAll(/^ {2}([\w-]+):\n((?:(?: {4}.*)?\n)*)/gmu)].map((match) => {
    const body = match[2] ?? assert.fail();
    const needs = /^ {4}needs: \[?([^\]\n]+)\]?$/mu.exec(body)?.[1] ?? "";
    return { name: match[1] ?? assert.fail(), needs: needs.split(",").map((need) => need.trim()), condition: /^ {4}if: (.+)$/mu.exec(body)?.[1] ?? "", body };
  });
}

test("Build run steps match shared and matrix plans using single npm commands", () => {
  const text = readFileSync(BuildWorkflow, "utf8");
  const buildStart = text.indexOf("\n  build:");
  const checksStart = text.indexOf("\n  checks:");
  assert.ok(buildStart > 0);
  assert.deepEqual(runLines(text.slice(0, checksStart)), [`npm ${NpmCommand.run} ${CiCommand.reuse}`]);
  const shared = runLines(text.slice(checksStart, buildStart));
  const matrix = runLines(text.slice(buildStart)).map((line) => line.replaceAll(MatrixRid, Rid));
  assert.deepEqual(
    shared,
    checksPlan().map((step) => `npm ${step.args.join(" ")}`),
  );
  assert.deepEqual(matrix, [PreCheckoutCommand, `npm ${NpmCommand.run} ${CiCommand.prepare}`, ...jobPlan(Rid).map((step) => `npm ${step.args.join(" ")}`)]);
  assert.ok(!text.includes("shell: bash"));
  assert.ok(!text.includes("run: |"));
});

test("Release jobs after a reused Build still run, and only when the job they follow succeeds", () => {
  const afterBuild = new Set<string>([ReleaseJob.build]);
  // Jobs are listed after the jobs they need, so one pass collects every job downstream of the build.
  for (const job of workflowJobs(readFileSync(ReleaseWorkflow, "utf8"))) {
    if (!job.needs.some((need) => afterBuild.has(need))) continue;
    afterBuild.add(job.name);
    assert.ok(job.condition.includes(StatusFunction), `${job.name} inherits a skipped build.`);
    for (const need of job.needs.filter((name) => afterBuild.has(name))) assert.ok(job.condition.includes(`needs.${need}.result`), `${job.name} ignores ${need}.`);
  }
  assert.ok(afterBuild.has(ReleaseJob.pypi));
});

test("the Release job holding the PyPI OIDC token runs only actions pinned to an exact release", () => {
  const jobs = workflowJobs(readFileSync(ReleaseWorkflow, "utf8")).filter((job) => job.body.includes(IdTokenPermission));
  assert.deepEqual(
    jobs.map((job) => job.name),
    [ReleaseJob.pypi],
  );
  for (const job of jobs) {
    const actions = [...job.body.matchAll(/^(?: {6}- | {8})uses: (.+)$/gmu)].map((match) => match[1] ?? assert.fail());
    assert.ok(actions.length > 0);
    for (const action of actions) assert.match(action, ExactRelease);
  }
});

test("documentation plan mirrors the unchanged documentation workflow commands", () => {
  assert.deepEqual(
    runLines(readFileSync(DocsWorkflow, "utf8")),
    docsPlan().map((step) => `npm ${step.args.join(" ")}`),
  );
});
