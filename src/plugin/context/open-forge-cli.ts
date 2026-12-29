import { spawnSync, type SpawnSyncReturns } from "node:child_process";
import { windowsPlatform } from "../workspace-path.ts";
import { parseConditionedSources, type ConditionedSource } from "./applicability.ts";
import { hasFailed } from "./cli-result.ts";
import { parseContextResult, parseRefusedPaths, type ContextResult } from "./context-result.ts";
import { parseIndexPlan } from "./index-plan.ts";

const cliName = "open-forge";
/** Standard detail adds each source's applyTo matches and the reason the CLI included it. */
const contextArguments = ["context", "--detail", "standard", "--format", "json", "--content", "frontmatter,body"] as const;
const indexPlanArguments = ["index", "--dry-run", "--format", "json"] as const;
/** Standard detail adds each conditioned source's applyTo chain to Find's result. */
const conditionsArguments = ["find", "--detail", "standard", "--format", "json"] as const;
const forOption = "--for";
const cliTimeoutMilliseconds = 20_000;
/** Harnesses stop a hook after 30 seconds, so the CLI runs of one hook process share a shorter limit. */
const hookTimeLimitMilliseconds = 25_000;
const millisecondsPerSecond = 1000;
const maxOutputBytes = 16 * 1024 * 1024;

/**
 * On Windows, npm installs the CLI as `open-forge.cmd`, which only a shell can
 * start. Paths from tool input are agent-controlled, so there each argument is
 * double-quoted and may hold only letters, digits, and the punctuation that
 * `cmd.exe` reads literally inside double quotes. Anything else is skipped,
 * never escaped. Other systems start the CLI without a shell, so every name works.
 */
const windowsArgument = /^[\p{L}\p{M}\p{N}_./@+ ()[\]{},#'=~$-]+$/u;
const controlCharacter = /\p{Cc}/u;

export function isSafeCliArgument(value: string, platform: string = process.platform): boolean {
  return platform === windowsPlatform ? windowsArgument.test(value) : !controlCharacter.test(value);
}

/** Startup context and the context for selected sources and working files, both as workspace-relative paths. */
export type ContextRequest = {
  readonly sources: readonly string[];
  readonly workingFiles: readonly string[];
};

const startupRequest: ContextRequest = { sources: [], workingFiles: [] };

/** cmd.exe accepts 8,191 characters on one command line. */
const maxCommandLength = 8_000;

function commandLine(cliArguments: readonly string[]): string {
  return [cliName, ...cliArguments.map((argument) => `"${argument}"`)].join(" ");
}

/** An exact reference. Without `./`, the CLI reads the path of a page outside the context folder as an ID that it doesn't know. */
const exactReference = (path: string): string => `./${path}`;

function requestArguments(request: ContextRequest): readonly string[] | undefined {
  const values = [...request.sources, ...request.workingFiles];
  const requested = [...contextArguments, ...request.sources.map(exactReference), ...request.workingFiles.flatMap((file) => [forOption, file])];
  return values.every((value) => isSafeCliArgument(value)) && commandLine(requested).length <= maxCommandLength ? requested : undefined;
}

/**
 * Milliseconds the next CLI run may take, or undefined when the hook's time is
 * up. Node accepts only a whole number of milliseconds as a timeout, and
 * process uptime is fractional, so the remainder is rounded down.
 */
export function remainingTimeout(uptimeMilliseconds: number): number | undefined {
  const timeout = Math.floor(Math.min(cliTimeoutMilliseconds, hookTimeLimitMilliseconds - uptimeMilliseconds));
  return timeout > 0 ? timeout : undefined;
}

/**
 * The stdout of a run in which the CLI worked, or undefined when it couldn't
 * start, timed out, printed no JSON, or reports that it failed. The CLI exits
 * non-zero when some context stays incomplete and still prints a full result,
 * so the exit code doesn't matter. A refused request is an answer too.
 */
export function cliOutput(run: Pick<SpawnSyncReturns<string>, "error" | "stdout">): string | undefined {
  return run.error === undefined && typeof run.stdout === "string" && !hasFailed(run.stdout) ? run.stdout : undefined;
}

/**
 * Windows looks for a program in the current folder before PATH, so a cloned
 * project could supply its own `open-forge.cmd` and have the hook run it. This
 * variable turns that lookup off for the shell and everything it starts.
 */
const noCurrentFolderLookup = { NoDefaultCurrentDirectoryInExePath: "1" };

function runCli(directory: string, cliArguments: readonly string[], timeout: number): string | undefined {
  const options = {
    cwd: directory,
    encoding: "utf8",
    env: { ...process.env, ...noCurrentFolderLookup },
    maxBuffer: maxOutputBytes,
    timeout,
    windowsHide: true,
  } as const;
  return cliOutput(process.platform === windowsPlatform ? spawnSync(commandLine(cliArguments), { ...options, shell: true }) : spawnSync(cliName, cliArguments, options));
}

/** What the hook asks the CLI. Each answer is undefined when the CLI can't give one. */
export type OpenForgeCli = {
  /** `open-forge context` for the startup set, or for selected sources and working files. */
  readonly readContext: (request?: ContextRequest) => ContextResult | undefined;
  /** Files `open-forge index` would change, from a dry run that changes nothing. */
  readonly readIndexPlan: () => readonly string[] | undefined;
  /** Every source whose loading depends on a working file, with its `applyTo` conditions. */
  readonly readConditions: () => readonly ConditionedSource[] | undefined;
  /** Whether a run failed, so that later hooks can leave a broken CLI alone for a while. */
  readonly failed: () => boolean;
};

/** The CLI for one workspace. After a failed run, or while `paused`, it isn't started again. */
export function openForgeCli(directory: string, paused: boolean): OpenForgeCli {
  let failed = false;
  const answer = (cliArguments: readonly string[]): string | undefined => {
    const timeout = remainingTimeout(process.uptime() * millisecondsPerSecond);
    if (paused || failed || timeout === undefined) {
      return undefined;
    }
    const stdout = runCli(directory, cliArguments, timeout);
    failed = stdout === undefined;
    return stdout;
  };
  const read = <T>(cliArguments: readonly string[] | undefined, parse: (stdout: string) => T | undefined): T | undefined => {
    const stdout = cliArguments === undefined ? undefined : answer(cliArguments);
    return stdout === undefined ? undefined : parse(stdout);
  };
  // One page that isn't a source must not cost the agent its rules, so it's left out and the CLI is asked again.
  const readSelected = (request: ContextRequest): ContextResult | undefined => {
    const cliArguments = requestArguments(request);
    const stdout = cliArguments === undefined ? undefined : answer(cliArguments);
    const result = stdout === undefined ? undefined : parseContextResult(stdout);
    if (result !== undefined || stdout === undefined || request.sources.length === 0) {
      return result;
    }
    const refused = parseRefusedPaths(stdout);
    const known = request.sources.filter((source) => !refused.includes(source));
    return readSelected({ ...request, sources: known.length < request.sources.length ? known : [] });
  };
  return {
    readContext: (request = startupRequest) => {
      const result = readSelected(request);
      // One file or source can spoil its own request. The startup set has no such excuse.
      failed ||= result === undefined && request === startupRequest;
      return result;
    },
    readIndexPlan: () => read(indexPlanArguments, parseIndexPlan),
    readConditions: () => read(conditionsArguments, parseConditionedSources),
    failed: () => failed,
  };
}
