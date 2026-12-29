import { mkdirSync, readdirSync, readFileSync, renameSync, rmSync, statSync, writeFileSync } from "node:fs";
import { join } from "node:path";
import { parseJson } from "../json/json-value.ts";
import { parseSession } from "./ledger-file.ts";
import type { SessionRecord } from "./session-record.ts";

/** Plugin data variables, in the order Codex, Claude Code, and Copilot set them. */
const dataVariables = ["PLUGIN_DATA", "CLAUDE_PLUGIN_DATA", "COPILOT_PLUGIN_DATA"] as const;
export const sessionsFolder = "sessions";
const ledgerExtension = ".json";
export const temporarySuffix = ".tmp";
const unsafeNameCharacters = /[^\w-]/gu;
const agentSeparator = "--";
export const millisecondsPerDay = 24 * 60 * 60 * 1000;
export const ledgerMaxAgeDays = 14;
/** Windows refuses a rename while another hook replaces the same ledger, so the rename is tried again. */
const busyErrorCodes: ReadonlySet<unknown> = new Set(["EPERM", "EBUSY", "EACCES"]);
const renameAttempts = 5;
const renameRetryMilliseconds = 20;

/** The folder where session files live, or undefined when the harness gives the plugin no data folder. */
export function ledgerFolder(environment: NodeJS.ProcessEnv): string | undefined {
  const dataFolder = dataVariables.map((name) => environment[name]).find((value) => value !== undefined && value !== "");
  return dataFolder === undefined ? undefined : join(dataFolder, sessionsFolder);
}

export function ledgerFile(folder: string, sessionId: string, agentId: string | undefined): string {
  const name = [sessionId, agentId].filter((part) => part !== undefined).join(agentSeparator);
  return join(folder, name.replace(unsafeNameCharacters, "_") + ledgerExtension);
}

export function loadSession(file: string): SessionRecord | undefined {
  try {
    return parseSession(parseJson(readFileSync(file, "utf8")));
  } catch {
    return undefined;
  }
}

function isBusy(error: unknown): boolean {
  return error instanceof Error && "code" in error && busyErrorCodes.has(error.code);
}

function pause(milliseconds: number): void {
  Atomics.wait(new Int32Array(new SharedArrayBuffer(Int32Array.BYTES_PER_ELEMENT)), 0, 0, milliseconds);
}

function replaceFile(temporary: string, file: string, attempt = 1): void {
  try {
    renameSync(temporary, file);
  } catch (error) {
    if (attempt === renameAttempts || !isBusy(error)) {
      throw error;
    }
    pause(renameRetryMilliseconds);
    replaceFile(temporary, file, attempt + 1);
  }
}

function removeQuietly(file: string): void {
  try {
    rmSync(file, { force: true });
  } catch {
    // A file that can't be removed now is pruned with the old ledgers.
  }
}

/**
 * Replace the session file atomically, so a reader never sees a partial one.
 * Hooks for parallel tool calls can save at once, so each writer uses its own
 * temporary file. The record is disposable: a save that fails is dropped and
 * reported as false, and the caller still delivers its notices.
 */
export function saveSession(file: string, session: SessionRecord): boolean {
  const temporary = `${file}.${String(process.pid)}${temporarySuffix}`;
  try {
    mkdirSync(join(file, ".."), { recursive: true });
    writeFileSync(temporary, JSON.stringify(session));
    replaceFile(temporary, file);
    return true;
  } catch {
    removeQuietly(temporary);
    return false;
  }
}

/** Remove session files, and temporary files of stopped saves, that no hook has touched for `ledgerMaxAgeDays`. */
export function pruneLedgers(folder: string, now: number): void {
  let names: string[];
  try {
    names = readdirSync(folder);
  } catch {
    return;
  }
  const oldest = now - ledgerMaxAgeDays * millisecondsPerDay;
  for (const name of names.filter((entry) => entry.endsWith(ledgerExtension) || entry.endsWith(temporarySuffix))) {
    const file = join(folder, name);
    try {
      if (statSync(file).mtimeMs < oldest) {
        rmSync(file, { force: true });
      }
    } catch {
      // Another session start removed the file first.
    }
  }
}
