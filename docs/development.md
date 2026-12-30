# Developing Open Forge

Use this guide to build the CLI locally, contribute to the Framework, and check a change before review. For everyday use, start with the [README](../README.md) or [CLI guide](cli.md).

## Enter the workspace

Read `AGENTS.md` and `.agents/loader.md`, then select the scopes relevant to your change. The [Sources Of Truth map](../.agents/maps/sources-of-truth.md) helps locate the file that defines each affected question.

| Location                | What belongs there                                               |
| ----------------------- | ---------------------------------------------------------------- |
| `src/open-forge/`       | Installable Framework files                                      |
| `src/extensions/`       | First-party Extension packages                                   |
| `src/cli/`              | Native CLI implementation and tests                              |
| `src/docusaurus/`       | The documentation site                                           |
| `src/plugin/`           | The optional harness plugin for Claude Code, Codex, and Copilot  |
| `.claude-plugin/`       | The plugin marketplace that harnesses install the plugin from    |
| `demos/`                | Demo projects for trying Open Forge with an agent                |
| `scripts/`              | Repository build, delivery, package, and agent tooling           |
| `.agents/`              | This repository's own rules, current knowledge, and work context |
| `docs/` and `README.md` | Public introductions and practical guides                        |
| `artifacts/`            | Generated build, publication, and verification output            |

Keep changes in their defining sources. Generated output and a machine's installed CLI do not establish what a worktree contains.

## Build and test

`forge` is the shared entry point for local development and CI. The
[delivery guide](../scripts/delivery/README.md) is its reference, from setup and
stage selection to packaging and publication. Root npm scripts such as
`npm run build` are aliases for the same commands, and need `--` before flags.

Repository tooling and its tests use Node and npm.
Package scripts invoke workspace tools directly: `tsc`, `eslint`, and `prettier`.
`tsc` uses TypeScript 7. The `@typescript/native` npm alias supplies that compiler.
The `typescript` alias supplies Microsoft's TypeScript 6 API package for ESLint.
This follows the supported [side-by-side installation](https://devblogs.microsoft.com/typescript/announcing-typescript-7-0/).
`npm run build:launcher` compiles only the thin npm launcher. Delivery and local
linking use that same command when they need emitted JavaScript.

One root `tsconfig.json` checks the repository tooling TypeScript in `scripts/`
and `eslint.config.ts`, including tests. The documentation site and the
brownfield demo app have their own configurations. The
launcher's emitting configuration includes only its runtime sources. Tests
remain independently runnable through their package commands. Compiler
configuration does not determine which test tier executes.

The replacement C# implementation follows the current [CLI
Architecture](../.agents/memory/crystallized/documents/cli/architecture.md) and
[active Plan](../.agents/memory/working/cli-development/plan.md). Source and
projects live below `src/cli/`: the executable project in `root/`, the layer
projects in `framework/`, `shell/`, `operations/`, `rendering/`, and
`output-text/`, and the test projects in `tests/`.
The repository root owns `OpenForge.Cli.slnx`, `global.json`, `NuGet.Config`,
`Directory.Build.props`, and `Directory.Packages.props`. All .NET output goes to
the ignored root `artifacts/` directory.

Install Node.js 22.18 or later, as `package.json` requires. CI uses Node 24,
but contributors need nothing newer unless a change depends on a newer API.
Also install the stable .NET 10 SDK selected by `global.json`. Native
publishing also needs the platform's native toolchain: Clang and development
libraries on Linux, Xcode command-line tools on macOS, or Visual Studio Build
Tools with the C++ workload on Windows. See the [.NET Native AOT prerequisites](https://learn.microsoft.com/en-us/dotnet/core/deploying/native-aot/).

Set up dependencies once, then use the same commands from any supported host:

```sh
npm run setup
npm run build
npm test
npm run cli:dev -- --help
```

`setup` installs locked npm dependencies and restores .NET dependencies.
`npm run build` and `npm test` restore .NET dependencies first, then build in
Release configuration. [Start from a fresh checkout](../scripts/delivery/README.md#start-from-a-fresh-checkout)
covers reusing a restore and working offline. The test command
builds the managed solution and runs its unit, integration and public-command
tests. IDEs can continue using the root .NET solution directly.

Use `npm run check:delivery` for delivery TypeScript, lint and formatting,
`npm run check:dotnet` for C# formatting and warning-level diagnostics, and
`npm run test:delivery` for the delivery helpers. `npm run test:agent-tooling`
checks the separate repository agent tools.
Use `npm run test:plugin` for the harness plugin. It also reads the CLI's
snapshot files, so a change of the CLI's JSON output that the plugin can't read
fails there.

Use `npm run check:docs` for the offline documentation gate. It reuses the
pinned .NET Markdown parser to check local links and anchors in `README.md`,
current Markdown under `docs/` except `docs/cli-experience-fixtures/` and
`docs/extension-candidates/`, public Docusaurus docs under
`src/docusaurus/docs/` including demos, Extension READMEs under
`src/extensions/`, `.agents/maps/`, the current CLI contracts, layers and
technical designs, and the [Workspace State Files decision](../.agents/memory/crystallized/decisions/framework/workspace-state-files.md).
The gate does not fetch external HTTP links. The Docusaurus build checks site
routes, assets and rendered anchors. Destinations in excluded source trees are
still checked, unsupported local anchors fail instead of being silently
accepted, and Docusaurus `/docs/`, `/guides/` and `/img/` routes delegate to the
site build.

After a build, invoke that worktree's development artifact directly:

```sh
./artifacts/publish/open-forge-dev/Release/open-forge-dev --help
./artifacts/publish/open-forge-dev/Release/open-forge-dev context
./artifacts/publish/open-forge-dev/Release/open-forge-dev doctor
```

On Windows, use `open-forge-dev.exe`. Use `--help` on the artifact built in this
worktree when checking documentation examples.

Building the CLI project directly, through the solution, or through the EndToEnd
project publishes the local managed development executable as
`artifacts/publish/open-forge-dev/<Configuration>/open-forge-dev[.exe]` and writes
`open-forge-dev.version`. EndToEnd tests discover that artifact directly, so local
terminal, Visual Studio, and VS Code test runs require no environment variables.
Use `-p:OpenForgeSkipDevelopmentPublish=true` only for a build that deliberately
does not need this artifact. A `dotnet test --no-build` run requires the artifact
selected by an earlier build. CI and explicit Native AOT evidence compile the
EndToEnd project for one supported target RID and use the corresponding
`artifacts/publish/<RID>/open-forge/OpenForge.Cli[.exe]` publication.

### Build a copyable native package

Run the same preparation, checks and native journey used by CI on the host you
want to support:

```sh
npm run setup
npm run verify
npm run dist -- --no-restore
```

`verify` runs formatting, lint, type checking and the delivery, package-layout
and harness plugin tests.

`dist` prints its host, stages and commands, then builds the native CLI, runs the
suites and packs the archive and npm packages for this host. The
[delivery guide](../scripts/delivery/README.md#choose-a-stage) covers the stages one
by one, and these related jobs:

- [Pack without tests](../scripts/delivery/README.md#pack-without-tests)
- [Copy a package to another machine](../scripts/delivery/README.md#copy-a-package-to-another-machine)
- [Publish the wrapper or a native package on its own](../scripts/delivery/README.md#publish-a-wrapper-for-selected-targets)
- [Collect a release for selected targets](../scripts/delivery/README.md#collect-a-release-from-several-hosts)
- [Change the product version and clean generated outputs](../scripts/delivery/README.md#version-and-clean-up)

### CI and releases

`build.yml` checks, builds, tests and packs all five hosts. `release.yml` publishes
the packages of a passed Build, and runs one itself if none qualifies. `docs.yml` builds the documentation site. The
[Delivery System](../.agents/memory/crystallized/documents/cli/delivery-system.md) document
explains each job and the rules behind it. The delivery guide covers operating them:

- [Run workflow steps locally](../scripts/delivery/README.md#run-workflow-steps-locally)
- [Diagnose slow, stalled and failed suites](../scripts/delivery/README.md#diagnose-slow-stalled-and-failed-suites)
- [Reuse Builds, cancel a publication and restore npm channels](../scripts/delivery/README.md#reuse-builds-and-cancel-publication)

Run `release.yml` manually with a source ref or commit, a destination (`github`,
`npm`, or `all`), and optionally an existing successful Build run for that exact
commit.

Each host also packs the same-version npm alias and one platform-tagged
`open-forge` wheel. PyPI publishing stays off until the maintainer completes the
[trusted publisher setup](../scripts/delivery/README.md#pypi-setup), which also
describes the wheel and its checks. Run `npm run smoke:aliases` on the matching host
for an offline alias and wheel installation check. Add `--npm-alias` or `--pypi` to
`smoke:public` only after that channel publishes the selected version.

Pushing a version tag such as `v0.1.0-beta.1` selects automatic release. The tag
must match the source version. Automatic runs use the `RELEASE_TARGET`
repository variable, defaulting to `all`. Merely bumping the local version does
not release anything.

GitHub receives one release containing the portable archives and checksums.
Prereleases use a prerelease channel, and also become `latest` until the first
stable release. Stable releases use `latest`. Selecting
`all` requests both destinations, but there is no transaction across GitHub and
npm. A failed publication must be inspected before retrying its remaining work.

Put the workflow on the default branch to expose GitHub's **Run workflow**
button. The first beta used REST dispatch of the registered workflow at its
version tag while that button was unavailable. Its
[release record](../.agents/memory/archived/cli-development/tasks/task51-beta-release.md)
retains the setup and successful run. When retrying publication, keep the
qualified source ref and build run and select only the unfinished destination.

Configure `NPM_TOKEN` as a repository Actions secret. Its npm granular token
needs Bypass 2FA enabled and package publishing access to the
`@thelithiumforge` scope. The unscoped `open-forge` alias stays off until its
[switch](../scripts/delivery/README.md#npm-alias-setup) is turned on, and then
needs access to that name too.
Organization-management access alone does not grant package publishing access.
See [npm's token instructions](https://docs.npmjs.com/creating-and-viewing-access-tokens/).
Local build, test and package commands do not publish, create GitHub
releases, or require publication credentials.

### Link the native CLI locally

The npm tooling under `scripts/delivery/npm/` can prepare the native
package for the current host on Linux (glibc) or Windows, on x64 or ARM64, or
on macOS with an Apple chip. The accepted distribution contains all five target packages. Qualify
package layout, packing, native execution, and installed-launcher journeys on
all five matching hosts before each release.
See [CLI Distribution](../.agents/memory/crystallized/documents/cli/distribution.md).

The root link command publishes the current host in Release mode without
restoring, stages the product version with the full Git commit SHA, and links
the platform package through the main package globally. This is an
explicit maintainer workflow that creates global links, not a verification
prerequisite.

Restore the locked .NET workspace before the first link or after its
dependencies change. Then link and invoke the current native CLI:

```sh
npm run restore
npm run cli:link
open-forge --version
```

The command uses ordinary npm package links and therefore creates npm's normal
global package links and a link between the staged packages. It does not save a
dependency, update the lockfile, run package scripts, contact the registry, or
publish a package. Generated JavaScript, native publications, and staged package
files remain below the ignored `artifacts/` directory.

Ordinary projects use the machine-global `open-forge` command. Development,
review, and acceptance in an Open Forge worktree must instead invoke an
artifact built and published from that same worktree, such as
`artifacts/publish/open-forge-dev/<Configuration>/open-forge-dev[.exe]` or the
selected `artifacts/publish/<RID>/open-forge/OpenForge.Cli[.exe]`. Never use the
machine-global CLI as worktree evidence. A package-manager-specific user-local
PATH bridge may be needed when shell-facing shims differ from npm's active bin,
but that bridge does not establish artifact identity.

Remove the known global npm links when they are no longer needed:

```sh
npm run cli:unlink
```

That command removes the known npm links. Remove an explicitly owned user-local
PATH bridge only after resolving and revalidating its exact target.

The public command name is `open-forge`.

## Framework and Extension changes

Treat the shipped Markdown as the product a workspace will read. Keep it understandable without repository-only explanations or the CLI. When shared meaning changes, update the defining source and its current maintenance explanation, then align the repository's own copy while preserving intentional local specialization.

Check the affected questions, rules, frontmatter, links, generated `Entries`, and installed relationships. A wording edit must preserve conditions, authority, scope, and requirement strength. Extension checks should inspect the assembled result with its dependencies, as described in the [Extension guide](extensions.md#check-the-assembled-result).

Use proportionate verification. With a current artifact available, `index --dry-run` can expose navigation drift and `doctor` can check structure without applying changes. These commands support review. They do not decide whether a sentence preserves its meaning.

Review the final diff and check whitespace:

```sh
git diff --check
git diff
```

## Measure context size

Context measurements count the Markdown in `src/open-forge/`, including hidden files, frontmatter, and generated `Entries`. The current base has 20 Markdown files, with 7 read at startup through `AGENTS.md`.

The estimates use the CLI's method: divide each file's character count by four, round up, and sum. The current base gives about 4.0k estimated tokens for the 7 startup files and about 31.4k for all 20. The startup files are `AGENTS.md`, the loader, the Directives and Memory entrypoints, and the Crystallized, Emerging and Working entrypoints. The `open-forge-cli` Skill entry file, about 1.5k, is read before CLI commands other than `context`, and its reference files load only when the Skill points to them.

`open-forge status` reports the loading-tag closure: the same 7 files, about 4.0k tokens, with Emerging counted again as a file that may load later. It does not interpret required-read instructions in prose. `open-forge context` returns that closure in one batch. Account for any further reads required by your workspace's loaded rules. Installed Extensions and your own content can change these numbers.

Reference tokenizer counts use [tiktoken](https://github.com/openai/tiktoken) with two named encodings, `o200k_base` and `cl100k_base`. The counts below predate the optional-content extraction and are historical, not counts for the current payload. Fresh tiktoken totals have not been measured.

| Historical source set   | Files | `o200k_base` tokens | `cl100k_base` tokens |
| ----------------------- | ----: | ------------------: | -------------------: |
| Default startup context |    19 |               6,823 |                6,863 |
| Complete base Framework |    23 |               8,267 |                8,309 |

For startup, start with the canonical `AGENTS.md` handoff and loader, then follow exposed `LoadNow` and `KeepInMind` entries through loaded parents in listed order. Include adjacent overwrites where present. The current default set leaves the archived and Templates entrypoints unloaded. Adaptive Collaboration is now supplied on demand by the optional Collaboration Extension. The alternative `CLAUDE.md` bridge is included in the complete-file count.

Count each file's raw UTF-8 text independently with `len(encoding.encode(text))`, then sum the results. The measurements use tiktoken `0.14.0`. They exclude tool response wrappers, file separators, system and conversation context, project-specific files, and Extensions. Actual model and harness costs can differ.

Recalculate after changing the shipped files or their loading policy. Report the tokenizer, included source set, and final source revision with the verification record. Keep Core, Memory, and the complete Framework distinct when describing the result.

## Documentation voice

The [Writing Standard](../.agents/memory/crystallized/documents/maintenance/writing.md#choose-the-voice) says which voice fits which text. READMEs, the documentation site's pages and other public introductions follow the maintainer's personal voice guide. Ask the maintainer for it before you rewrite one.

The README should quickly explain what Open Forge is, why it helps, how to start, and where to learn more. Public guides explain use in more detail. Current repository documents preserve the complete accepted subjects, and maintenance files explain how their sources stay aligned. Link between them instead of maintaining competing detailed explanations.

Keep category questions synchronized between the README and their defining files.

Follow the [Writing Directive](../.agents/directives/public-facing-writing.md) and [Dictionary](../.agents/memory/crystallized/documents/maintenance/helpers/dictionary.md). The Framework itself must remain understandable without these repository documents.

## Documentation site

The public documentation site is a Docusaurus project in `src/docusaurus/`. Its own pages, covering getting started, concepts, the demos, and a file-by-file reference for every first-party Extension, live in `src/docusaurus/docs/`. The site also publishes this guide, the [CLI guide](cli.md), and the [Extension guide](extensions.md) directly from `docs/`, so each guide keeps one source. At build time, a relative link that leaves the published pages becomes a link to the file on GitHub.

The site has its own `package.json` and lockfile, separate from the repository tooling. From `src/docusaurus/`:

```sh
npm ci
npm start
```

The framework diagram has one data source, `src/components/framework-map/framework-map-data.ts`. The site renders it directly, and `npm run diagram` regenerates the light and dark SVGs that the README shows. Run it after changing the data.

`npm start` serves the site with live reload. `npm run build` writes the static site to `src/docusaurus/build/` and fails on broken links or anchors. `npm run typecheck` checks the site's TypeScript.

The [Documentation workflow](../.github/workflows/docs.yml) type-checks and builds the site for pull requests that touch it or the three published guides, and publishes it to GitHub Pages whenever those changes reach `main`. The repository's Pages settings must use GitHub Actions as the build source. GitHub serves a project repository's site below its name, so the default address is `https://thelithiumforge.github.io/open-forge/`. The workflow reads the actual address from the Pages settings, so adding a custom domain moves the site to `/` without a configuration change. Local builds use the default address.

The [demos](../demos/) live in the repository's `demos/` folder, and the site's Demos pages describe them. They are small projects with seed requests at four levels of detail and a checklist for the result. The brownfield app runs its own tests with `npm test` from its `app/` folder.

The site's pages explain shipped behavior, so they need the same care as the README. When a Framework or Extension change alters what a page or a demo describes, such as an installed file, a loading tag, a package name, or an install command, update it in the same change.
