import type { ConditionedSource } from "../context/applicability.ts";
import type { ContextSource } from "../context/context-result.ts";
import type { ContextRequest } from "../context/open-forge-cli.ts";
import type { Workspace } from "../events/workspace.ts";

/** Paths and contents shaped like a small Open Forge workspace. */
export const SourcePath = {
  agents: "AGENTS.md",
  loader: ".agents/loader.md",
  directives: ".agents/directives/_directives.md",
  memory: ".agents/memory/_memory.md",
  csharpScope: ".agents/directives/csharp/_csharp.md",
  csharpRules: ".agents/directives/csharp/style.md",
  decision: ".agents/memory/crystallized/decisions/choice.md",
  checkpoint: ".agents/memory/working/checkpoint.md",
} as const;

export const WorkingFile = {
  csharp: "src/Order.cs",
  otherCsharp: "src/Invoice.cs",
  readme: "README.md",
} as const;

export const csharpPattern = "**/*.cs";

/** The C# rules apply to every C# file, through the scope's condition. */
export const csharpConditions: readonly ConditionedSource[] = [SourcePath.csharpScope, SourcePath.csharpRules].map((path) => ({ path, conditions: [[csharpPattern]] }));

export const workspaceDirectory = "/workspace";
export const generousBudget = 100_000;
export const tinyBudget = 10;

export const startupPaths: readonly string[] = [SourcePath.agents, SourcePath.loader, SourcePath.directives, SourcePath.memory];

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
  readonly budget?: number;
  /** Sources the CLI adds for a request with working files, after the startup set. */
  readonly rules?: (request: ContextRequest) => readonly string[];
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
  const asSources = (paths: readonly string[]): ContextSource[] =>
    paths.flatMap((path) => {
      const text = files.get(path);
      return text === undefined ? [] : [{ path, text }];
    });
  return {
    directory: workspaceDirectory,
    budget: options.budget ?? generousBudget,
    natives: new Set(options.natives ?? [SourcePath.agents]),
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
      return asSources([...new Set([...startupPaths, ...extra])]);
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
