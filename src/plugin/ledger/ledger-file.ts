import type { ConditionedSource } from "../context/applicability.ts";
import { isRecord, isString, type JsonRecord } from "../json/json-value.ts";
import { SourceOrigin, type Ledger, type ListedSource, type LoadedSource } from "./ledger.ts";
import { sessionSchemaVersion, type SessionRecord } from "./session-record.ts";

const origins: readonly SourceOrigin[] = Object.values(SourceOrigin);

function isNumberRecord(value: unknown): value is Readonly<Record<string, number>> {
  return isRecord(value) && Object.values(value).every((entry) => typeof entry === "number");
}

const isStringOrNull = (value: unknown): value is string | null => value === null || isString(value);

function isStringList(value: unknown): value is readonly string[] {
  return Array.isArray(value) && value.every(isString);
}

function loadedSource(value: unknown): LoadedSource | undefined {
  if (!isRecord(value) || typeof value["prompt"] !== "number" || typeof value["hash"] !== "string" || !isStringOrNull(value["reported"])) {
    return undefined;
  }
  const origin = origins.find((candidate) => candidate === value["origin"]);
  return origin === undefined ? undefined : { origin, prompt: value["prompt"], hash: value["hash"], reported: value["reported"] };
}

function listedSource(value: unknown): ListedSource | undefined {
  const origin = isRecord(value) ? origins.find((candidate) => candidate === value["origin"]) : undefined;
  return origin === undefined || !isRecord(value) || typeof value["hash"] !== "string" ? undefined : { origin, hash: value["hash"] };
}

function listedSources(value: unknown): Readonly<Record<string, ListedSource>> | undefined {
  if (!isRecord(value)) {
    return undefined;
  }
  const entries = Object.entries(value).map(([path, entry]) => [path, listedSource(entry)] as const);
  const parsed = entries.flatMap(([path, entry]) => (entry === undefined ? [] : [[path, entry] as const]));
  return parsed.length === entries.length ? Object.fromEntries(parsed) : undefined;
}

function loadedSources(value: JsonRecord): Readonly<Record<string, LoadedSource>> | undefined {
  const entries = Object.entries(value).map(([path, entry]) => [path, loadedSource(entry)] as const);
  if (entries.some(([, entry]) => entry === undefined)) {
    return undefined;
  }
  return Object.fromEntries(entries.flatMap(([path, entry]) => (entry === undefined ? [] : [[path, entry]])));
}

function isPointed(value: unknown): value is Readonly<Record<string, readonly string[]>> {
  return isRecord(value) && Object.values(value).every(isStringList);
}

function isConditionedSource(value: unknown): value is ConditionedSource {
  return isRecord(value) && isString(value["path"]) && Array.isArray(value["conditions"]) && value["conditions"].every(isStringList);
}

function isConditions(value: unknown): value is readonly ConditionedSource[] | null {
  return value === null || (Array.isArray(value) && value.every(isConditionedSource));
}

function parseLedger(value: unknown): Ledger | undefined {
  if (!isRecord(value)) {
    return undefined;
  }
  const { prompt, generation, sources, listed, pointed, checked, conditions, rereads, pending, sourcesEdited, arrived, cliPausedUntil } = value;
  if (typeof prompt !== "number" || typeof generation !== "number" || typeof rereads !== "number" || !isRecord(sources) || !isNumberRecord(checked)) {
    return undefined;
  }
  if (!isConditions(conditions) || !isStringList(pending) || !isPointed(pointed)) {
    return undefined;
  }
  if (typeof sourcesEdited !== "boolean" || typeof arrived !== "boolean" || typeof cliPausedUntil !== "number") {
    return undefined;
  }
  const parsedSources = loadedSources(sources);
  const parsedListed = listedSources(listed);
  return parsedSources === undefined || parsedListed === undefined
    ? undefined
    : { prompt, generation, sources: parsedSources, listed: parsedListed, pointed, checked, conditions, rereads, pending, sourcesEdited, arrived, cliPausedUntil };
}

/** Read a session file's JSON. Anything unexpected yields undefined, and the session starts fresh. */
export function parseSession(value: unknown): SessionRecord | undefined {
  if (!isRecord(value) || value["schemaVersion"] !== sessionSchemaVersion || !isRecord(value["workspaces"])) {
    return undefined;
  }
  const { startedIn, prompt, latest } = value;
  if (!isStringOrNull(startedIn) || !isStringOrNull(latest) || typeof prompt !== "number") {
    return undefined;
  }
  const entries = Object.entries(value["workspaces"]).map(([directory, ledger]) => [directory, parseLedger(ledger)] as const);
  const workspaces = entries.flatMap(([directory, ledger]) => (ledger === undefined ? [] : [[directory, ledger] as const]));
  return workspaces.length === entries.length ? { schemaVersion: sessionSchemaVersion, startedIn, prompt, latest, workspaces: Object.fromEntries(workspaces) } : undefined;
}
