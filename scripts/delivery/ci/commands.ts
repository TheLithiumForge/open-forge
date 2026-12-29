import { CiCommand } from "./command-names.ts";
import { SmokeOption } from "./smoke-checks.ts";
import { DeliveryOption } from "../option-names.ts";

export const ciCommands = {
  [CiCommand.reuse]: {
    script: "ci/reuse.ts",
    options: [],
    description: "CI only: reuse another branch's Build for a direct push.",
    details: [
      "Reads the GitHub workflow environment and BUILD_REF (the workflow ref input). Writes run to GITHUB_OUTPUT.",
      "Requires GITHUB_TOKEN with actions: read. Pull requests, manual runs and calls from Release always build.",
    ],
    examples: ["ci:reuse --help"],
  },
  [CiCommand.prepare]: {
    script: "ci/prepare.ts",
    options: [],
    description: "Prepare isolated .NET and macOS runner paths.",
    details: ["Writes DOTNET_INSTALL_DIR, DOTNET_ROOT and macOS TMPDIR to GITHUB_ENV. Without GITHUB_ENV, prints assignments only."],
    examples: ["ci:prepare"],
  },
  [CiCommand.bundle]: {
    script: "ci/bundle.ts",
    options: ["rid"],
    description: "Bundle the published CLI binary and its checksum.",
    details: ["Requires --rid and existing native publish output. Writes artifacts/downloads/<RID>. Requires tar on PATH."],
    examples: ["ci:bundle --rid win-x64"],
  },
  [CiCommand.watch]: {
    script: "ci/watch.ts",
    options: ["sha", "run"],
    description: "Watch GitHub jobs for a commit or workflow run.",
    details: ["Supply --sha <commit> or --run <id>. Uses public GitHub REST requests and GITHUB_TOKEN only when set."],
    examples: ["ci:watch --sha <commit>", "ci:watch --run 38043270935"],
  },
  [CiCommand.timings]: {
    script: "ci/timings.ts",
    options: ["limit"],
    description: "Compare step timings across recent Build runs.",
    details: [
      "Reads the latest completed build.yml runs through public GitHub REST requests, about one per run plus one, and GITHUB_TOKEN only when set.",
      "Prints the median and slowest successful time of each step that takes 30 seconds or more, then failed, cancelled and unusually slow steps.",
    ],
    examples: ["ci:timings", "ci:timings --limit 20"],
  },
  [CiCommand.smoke]: {
    script: "ci/smoke-public.ts",
    options: [DeliveryOption.version, SmokeOption.npmAlias, SmokeOption.pypi],
    description: "Check an exact published npm version in a fresh workspace.",
    details: [
      "Requires --version <x.y.z-pre>. Contacts npm and installs into a new temporary directory.",
      "--npm-alias also checks the npm alias, and --pypi the PyPI wheel, which needs Python. Use each only after its channel publishes that version.",
    ],
    examples: ["smoke:public --version 0.9.0-beta.11"],
  },
  [CiCommand.wsl]: {
    script: "ci/gate-wsl.ts",
    options: ["commit"],
    description: "Run the managed test tiers for a commit inside WSL.",
    details: ["Windows only. Requires WSL with Node >=22.18, Git and .NET on PATH. Uses a reusable home clone and writes host logs under artifacts/delivery/logs/wsl/<commit>."],
    examples: ["gate:wsl --commit <sha>"],
  },
} as const;
