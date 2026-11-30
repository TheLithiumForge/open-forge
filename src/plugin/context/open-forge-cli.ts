import { spawnSync } from "node:child_process";
import { existsSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { parseConditionedSources, type ConditionedSource } from "./applicability.ts";
import { parseContextResult, type ContextSource } from "./context-result.ts";
import { parseIndexPlan } from "./index-plan.ts";

export const loaderPath = join(".agents", "loader.md");

const contextCommand = "open-forge context --format json --content frontmatter,body";
const indexPlanCommand = "open-forge index --dry-run --format json";
/** Standard detail adds each conditioned source's applyTo chain to Find's result. */
const conditionsCommand = "open-forge find --detail standard --format json";
const forOption = "--for";
const cliTimeoutMilliseconds = 20_000;
/** Harnesses stop a hook after 30 seconds, so the CLI runs of one hook process share a shorter limit. */
const hookTimeLimitMilliseconds = 25_000;
const millisecondsPerSecond = 1000;
const maxOutputBytes = 16 * 1024 * 1024;

/**
 * Arguments reach the CLI through the shell, so the npm shim (`open-forge.cmd`
 * on Windows) resolves the same way it does for the agent. Paths from tool
 * input are agent-controlled, so each argument is double-quoted and may hold
 * only letters, digits, and the path punctuation that both `cmd.exe` and `sh`
 * read literally inside double quotes. Anything else is skipped, never escaped.
 */
const safeArgument = /^[\p{L}\p{M}\p{N}_./@+ ()[\]{},#'=~-]+$/u;

export function isSafeCliArgument(value: string): boolean {
  return safeArgument.test(value);
}

/** The nearest folder at or above `directory` that holds the loader, or undefined outside a workspace. */
export function workspaceRoot(directory: string): string | undefined {
  const current = resolve(directory);
  if (existsSync(join(current, loaderPath))) {
    return current;
  }
  const parent = dirname(current);
  return parent === current ? undefined : workspaceRoot(parent);
}

/** Startup context and the context for selected sources and working files. */
export type ContextRequest = {
  readonly sources: readonly string[];
  readonly workingFiles: readonly string[];
};

const startupRequest: ContextRequest = { sources: [], workingFiles: [] };

/** cmd.exe accepts 8,191 characters on one command line. */
const maxCommandLength = 8_000;

function commandLine(request: ContextRequest): string | undefined {
  const values = [...request.sources, ...request.workingFiles];
  if (!values.every(isSafeCliArgument)) {
    return undefined;
  }
  const quote = (value: string): string => `"${value}"`;
  const sources = request.sources.map(quote);
  const workingFiles = request.workingFiles.flatMap((file) => [forOption, quote(file)]);
  const command = [contextCommand, ...sources, ...workingFiles].join(" ");
  return command.length > maxCommandLength ? undefined : command;
}

/**
 * Run `open-forge context` in the workspace. The CLI exits non-zero when some
 * context stays incomplete, such as pending applyTo conditions, and still
 * prints a full result, so stdout is read regardless of the exit code.
 */
export function readContext(directory: string, request: ContextRequest = startupRequest): readonly ContextSource[] | undefined {
  const command = commandLine(request);
  const stdout = command === undefined ? undefined : runCli(directory, command);
  return stdout === undefined ? undefined : parseContextResult(stdout);
}

/** Files `open-forge index` would change, from a dry run that changes nothing. */
export function readIndexPlan(directory: string): readonly string[] | undefined {
  const stdout = runCli(directory, indexPlanCommand);
  return stdout === undefined ? undefined : parseIndexPlan(stdout);
}

/** Every source whose loading depends on a working file, with its `applyTo` conditions. */
export function readConditionedSources(directory: string): readonly ConditionedSource[] | undefined {
  const stdout = runCli(directory, conditionsCommand);
  return stdout === undefined ? undefined : parseConditionedSources(stdout);
}

/** Run a fixed CLI command line in the workspace and return its stdout. */
function runCli(directory: string, command: string): string | undefined {
  const timeout = Math.min(cliTimeoutMilliseconds, hookTimeLimitMilliseconds - process.uptime() * millisecondsPerSecond);
  if (timeout <= 0) {
    return undefined;
  }
  const run = spawnSync(command, {
    cwd: directory,
    encoding: "utf8",
    maxBuffer: maxOutputBytes,
    shell: true,
    timeout,
    windowsHide: true,
  });
  return typeof run.stdout === "string" ? run.stdout : undefined;
}
