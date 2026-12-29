import type { ConditionedSource } from "../context/applicability.ts";
import type { PendingCondition, ResolvedSource } from "../context/context-result.ts";
import type { OnDemandMatch } from "../context/on-demand-matches.ts";
import type { ContextRequest } from "../context/open-forge-cli.ts";
import { candidateSources } from "../context/pattern-prefilter.ts";
import { hashText } from "../context/source-files.ts";
import type { EventResult, Workspace } from "../events/workspace.ts";
import { agentsFolder } from "../workspace-path.ts";

/** Paths and contents shaped like a small Open Forge workspace. */
export const SourcePath = {
  agents: "AGENTS.md",
  loader: ".agents/loader.md",
  directives: ".agents/directives/_directives.md",
  memory: ".agents/memory/_memory.md",
  csharpScope: ".agents/directives/csharp/_csharp.md",
  csharpRules: ".agents/directives/csharp/style.md",
  pythonRules: ".agents/directives/python/style.md",
  decision: ".agents/memory/crystallized/decisions/choice.md",
  checkpoint: ".agents/memory/working/checkpoint.md",
} as const;

export const WorkingFile = {
  csharp: "src/Order.cs",
  otherCsharp: "src/Invoice.cs",
  readme: "README.md",
  python: "scripts/build.py",
} as const;

export const csharpPattern = "**/*.cs";

/** The C# rules apply to every C# file, through the scope's condition. */
export const csharpConditions: readonly ConditionedSource[] = [SourcePath.csharpScope, SourcePath.csharpRules].map((path) => ({ path, conditions: [[csharpPattern]] }));

/** An untagged C# scope as the CLI points at it: on demand, matching C# files, with its body never sent. */
export function csharpScopeMatch(files: readonly string[]): OnDemandMatch {
  return { path: SourcePath.csharpScope, id: "directives/csharp", description: "Binding C# rules for source and tests", matchingPaths: files };
}

/** The CLI for an untagged C# scope: it points at the scope until the agent selects it, then the scope's required rules load. */
export const untaggedCsharpScope = {
  onDemand: (request: ContextRequest): readonly OnDemandMatch[] => {
    const files = request.workingFiles.filter((file) => candidateSources(csharpConditions, file).length > 0);
    return request.sources.includes(SourcePath.csharpScope) || files.length === 0 ? [] : [csharpScopeMatch(files)];
  },
  rules: (request: ContextRequest): readonly string[] => (request.sources.includes(SourcePath.csharpScope) ? [SourcePath.csharpRules] : []),
  conditions: csharpConditions,
};

export const pythonPattern = "**/*.py";
export const pythonConditions: readonly ConditionedSource[] = [{ path: SourcePath.pythonRules, conditions: [[pythonPattern]] }];

export const workspaceDirectory = "/workspace";
export const generousBudget = 100_000;
export const tinyBudget = 10;

export const startupPaths: readonly string[] = [SourcePath.agents, SourcePath.loader, SourcePath.directives, SourcePath.memory];

/** Everything an event adds to its message, in order. */
export function messageOf(result: EventResult): readonly string[] {
  return [...result.sources, ...result.notices];
}

export type MemoryWorkspace = Workspace & {
  /** Mutable file contents, so a test can change or delete a source between events. */
  readonly files: Map<string, string>;
  /** Every request the CLI received. */
  readonly requests: ContextRequest[];
  /** How many times the conditioned sources were read. */
  readonly conditionReads: { count: number };
};

type Options = {
  readonly natives?: readonly string[];
  /** Sources the harness loads elsewhere but not for this agent. */
  readonly last?: readonly string[];
  readonly visited?: boolean;
  readonly prompt?: number;
  /** What the session read in its other workspaces, by path. */
  readonly readElsewhere?: ReadonlyMap<string, string>;
  readonly budget?: number;
  /** Sources the CLI adds for a request with working files, after the startup set. */
  readonly rules?: (request: ContextRequest) => readonly string[];
  /** On-demand sources the CLI reports as matching a request's working files. */
  readonly onDemand?: (request: ContextRequest) => readonly OnDemandMatch[];
  /** Conditions the startup set reports as waiting for a working file. */
  readonly pendingConditions?: readonly PendingCondition[];
  /** The workspace's conditioned sources. Without them, the CLI can't report conditions. */
  readonly conditions?: readonly ConditionedSource[];
  readonly cliUnavailable?: boolean;
  /** Files a dry run of Index reports, empty when navigation is current. */
  readonly indexPlan?: readonly string[];
  /** The Index dry run fails while other CLI calls work. */
  readonly indexPlanUnavailable?: boolean;
};

export function memoryWorkspace(options: Options = {}): MemoryWorkspace {
  const paths = [...Object.values(SourcePath), ...Object.values(WorkingFile)];
  const files = new Map<string, string>(paths.map((path) => [path, `${path} contents`]));
  const requests: ContextRequest[] = [];
  const conditionReads = { count: 0 };
  // The fake CLI matches a source's applyTo chain with the prefilter, which is exact for the fixture patterns.
  const matchingPaths = (path: string, workingFiles: readonly string[]): readonly string[] => {
    const conditioned = (options.conditions ?? []).filter((source) => source.path === path);
    return conditioned.length === 0 ? [] : workingFiles.filter((file) => candidateSources(conditioned, file).length > 0);
  };
  const asSources = (paths: readonly string[], workingFiles: readonly string[]): ResolvedSource[] =>
    paths.flatMap((path) => {
      const text = files.get(path);
      return text === undefined ? [] : [{ path, text, matchingPaths: matchingPaths(path, workingFiles), includedBecause: [] }];
    });
  return {
    directory: workspaceDirectory,
    sourceFolders: [agentsFolder],
    budget: options.budget ?? generousBudget,
    prompt: options.prompt ?? 0,
    natives: new Set(options.natives ?? [SourcePath.agents]),
    last: new Set(options.last),
    visited: options.visited ?? false,
    isReadElsewhere: ({ path, hash }) => {
      const text = options.readElsewhere?.get(path);
      return text !== undefined && hashText(text) === hash;
    },
    files,
    requests,
    conditionReads,
    readContext: (request) => {
      if (options.cliUnavailable === true) {
        return undefined;
      }
      if (request !== undefined) {
        requests.push(request);
      }
      const extra = request === undefined ? [] : [...request.sources, ...(options.rules?.(request) ?? [])];
      const sources = asSources([...new Set([...startupPaths, ...extra])], request?.workingFiles ?? []);
      const onDemandMatches = request === undefined ? [] : (options.onDemand?.(request) ?? []);
      return { sources, pendingConditions: request === undefined ? (options.pendingConditions ?? []) : [], onDemandMatches };
    },
    readFile: (path) => files.get(path),
    readIndexPlan: () => (options.cliUnavailable === true || options.indexPlanUnavailable === true ? undefined : (options.indexPlan ?? [])),
    readConditions: () => {
      conditionReads.count += 1;
      return options.cliUnavailable === true ? undefined : options.conditions;
    },
    isFile: (path) => files.has(path),
  };
}
