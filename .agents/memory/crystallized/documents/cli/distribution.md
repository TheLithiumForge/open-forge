---
open-forge:
  description: Accepted public package graph, x64 and ARM64 platform horizon, staging, packing, checksum, proof, and publication boundary for the Open Forge CLI
  responsibility: Define durable CLI distribution meaning without presenting incomplete platform work or release evidence as complete
  tags: [Memory, Crystallized, Document, CurrentTruth, Evergreen, CLI, Distribution, Npm, NativeAOT, Release]
---

# CLI Distribution

CLI distribution is the package system that delivers the same native Open Forge executable through npm, PyPI and portable archives.

For example, an npm alias installation and a Python wheel installation run the executable from the same selected release artifacts.

## Status And Authority

This document defines the accepted public package graph, platform horizon,
package identities, staging and packing boundary, checksum ownership, proof
boundary, and complete-publication rule for the CLI. The [Delivery System](delivery-system.md)
defines how the workflows and `forge` commands carry out these stages. Release
qualification and publication are recorded in release Tasks, not here.

[Task 7](../../../archived/cli-development/tasks/delivery/01-npm-packages.md)
defines package-graph realization, npm release, and explicit local-linking work.
[Task 13](../../../archived/cli-development/tasks/delivery/02-native-ci.md)
defines native CI and artifact preparation for the accepted targets. Their records and Git retain
implementation state and evidence receipts.

## Accepted Package Graph

The default npm graph contains one main package, five platform packages and one
unscoped alias:

| Package                                    | Native payload                 | npm platform metadata                        |
| ------------------------------------------ | ------------------------------ | -------------------------------------------- |
| `@thelithiumforge/open-forge`              | Thin launcher only             | Platform-independent main package            |
| `open-forge`                               | Delegates to the main launcher | Exact dependency on the main package         |
| `@thelithiumforge/open-forge-linux-x64`    | `linux-x64` glibc executable   | `os: [linux]`, `cpu: [x64]`, `libc: glibc`   |
| `@thelithiumforge/open-forge-win-x64`      | `win-x64` executable           | `os: [win32]`, `cpu: [x64]`                  |
| `@thelithiumforge/open-forge-linux-arm64`  | `linux-arm64` glibc executable | `os: [linux]`, `cpu: [arm64]`, `libc: glibc` |
| `@thelithiumforge/open-forge-darwin-arm64` | `osx-arm64` executable         | `os: [darwin]`, `cpu: [arm64]`               |
| `@thelithiumforge/open-forge-win-arm64`    | `win-arm64` executable         | `os: [win32]`, `cpu: [arm64]`                |

The main package uses exact synchronized optional dependencies on the platforms
selected for that version, with all five as the default. They are not peer dependencies. Every staged public manifest
uses the same release or development version. The main package and alias expose the
`open-forge` executable mapping. Install one of them globally because their bin names overlap. Each platform package contains only its
manifest, license, third-party notices, and native executable.

The maintainer accepted ARM64 alongside x64 on Linux, macOS, and Windows on
2026-09-09. macOS on x64 left the graph on 2026-12-30, because its hosts were too
slow for the [Build](delivery-system.md#how-long-does-a-build-take) and support for
Intel Macs is ending. `0.9.0-beta.18` is the last version for them. Qualification of
the graph is recorded below. Additional operating
systems, architectures, RIDs, libc variants,
channels, or support-floor claims require a new maintainer decision.

## Alias And PyPI

Status: decided on 2026-11-12 by the maintainer through [issue #24](https://github.com/TheLithiumForge/open-forge/issues/24).

Staging generates the npm alias from the same selected version as the main
package. Its dependency pins that exact main-package version. Its bin imports
the main launcher and contains no launcher logic or native payload. The release
coordinator publishes it immediately after the main package, and only when the
repository switch `PUBLISH_NPM_ALIAS` is on. The switch defaults off, because npm
will probably refuse the name. The [delivery guide](../../../../../scripts/delivery/README.md#npm-alias-setup)
says why and what to settle first. The alias is never bumped or published
separately.

PyPI has one project, `open-forge`, decided by the maintainer on 2026-11-17
after an earlier three-kind layout. It publishes one platform-tagged wheel per
selected target, so pip and uv pick the matching wheel by its tag. Each wheel
holds that target's staged executable as
`open_forge-<version>.data/scripts/open-forge` (`open-forge.exe` on Windows)
plus the required metadata. Installers copy that file into the environment's
scripts directory, which is on PATH, so no Python code runs when the command
starts. The wheel has no dependencies, no console-script entry point and no
Python package. Its `.dist-info/licenses/` folder holds `LICENSE` and
`THIRD-PARTY-NOTICES.txt`.

All wheels use the same selected version and release run. Python 3.9 or later
is required. Installation performs no source build or executable download.
`pipx install open-forge` and `uvx open-forge` install it. For the beta, use
`pipx install --pip-args=--pre open-forge` or
`uvx --prerelease allow open-forge --version`.

The root npm version also gives the wheel version. Stable versions stay the
same. Alpha, beta and release candidates map to PEP 440 `a`, `b` and `rc`, so
`0.9.0-beta.18` becomes `0.9.0b18`. SHA-qualified development wheels use a local
version and cannot be uploaded to PyPI. Unsupported prerelease shapes fail
before packing instead of mapping two versions to one.

The Linux tags use glibc 2.39, matching the current Ubuntu 24.04 build hosts.
The macOS tags use macOS 15, matching the current build hosts. These tags make
no lower support-floor promise. Windows uses `win_amd64` and `win_arm64`. An
x64 Python on ARM64 Windows installs the x64 wheel, whose executable runs under
emulation. Every wheel uses the generic Python 3 tag and no Python ABI
dependency.

Wheel ZIP entries have fixed timestamps, order and Unix permissions, with mode
`0755` on the executable so pip marks the installed script executable. TypeScript
writes the metadata and SHA-256 `RECORD` from those entries. Collection checks
the wheel against the same native bytes used by npm before any upload, and
`release:pypi` rejects a wheel whose license files differ from the repository's.

The Release workflow can publish PyPI wheels through trusted publishing after
npm publication. Its repository switch defaults off until the maintainer
configures the trusted publisher. The [delivery guide](../../../../../scripts/delivery/README.md#pypi-setup)
gives the one-time setup and local smoke commands. Enabling the switch adds
PyPI to the `all` destination in that release run.

## Release State

This document defines what a release must contain, not which releases exist.
The [CLI project control](../../../working/cli-development/project-control.md)
records the current published release. Each release Task in
[Archived CLI Tasks](../../../archived/cli-development/tasks/_tasks.md) keeps
its build, publication and smoke-test receipt.

## Main Launcher Boundary

The launcher is thin. It recognizes only the accepted host/platform pairs,
resolves the matching optional package, and directly hands process arguments,
streams, environment, and process state to the native executable. It contains no
CLI domain behavior, download, postinstall compilation, fallback runtime,
telemetry, or hidden installation path.

Repository-local `open-forge-dev` publication and local development linking are
private developer tooling. They are not public package identities, release
channels, or fallback behavior.

## Versions And Local Artifacts

The root package.json owns the product version. Native npm version handling
calculates the next version or accepts an explicit version without creating a
commit or tag. A small npm lifecycle hook projects that exact value to
one .NET version property for direct .NET/IDE builds. Informational version derives
from that property. The eight npm manifests, exact dependencies and wheel metadata
are generated during staging from the selected version and platform table;
there are no tracked npm manifest copies to synchronize. The version:bump
script delegates directly to npm version --no-git-tag-version. Future shims
consume the same selected version; they do not bump independently.

Local build, test and pack commands are the same root package scripts used by
CI. Native build defaults to the matching host, and optional SHA qualification
produces a development prerelease without changing tracked versions. The
artifact manifest records source commit, effective version, RID, binary identity
and qualification. Dirty local builds remain distinguishable from release
candidates. Tests and packaging reject missing or mismatched artifacts and
preserve the native payload bytes.

Portable archives contain the native executable, license, and third-party notices for one supported
OS/architecture. They need no npm installation. Release collection compares the
license and third-party notices in every portable archive with the checkout
before any GitHub, npm or PyPI publication. npm tarballs contain the thin
launcher and appropriate native package. All local outputs remain under ignored
artifacts; explicit native and wrapper publication commands consume validated
tarballs independently, while the pipeline coordinates complete releases.

## Staging, Packing, And Checksums

Package-owned tooling stages the main package plus the selected host packages
from exact native artifacts into caller-owned ignored artifact roots. Staging
compiles the launcher closure, copies the supplied native artifact, license, and third-party notices,
emits the exact synchronized manifests, and does not publish or contact a
registry.

Release proof packs the staged main and applicable platform packages, installs
their tarballs together in an isolated prefix, resolves the installed main
launcher, and invokes the exact native payload on a matching native host. Each
journey asserts Open Forge package placement, launcher reachability, argument and
process handoff, and the candidate version. It does not test npm, Node, the
operating system, or unrelated CLI command behavior.

SHA-256 manifests bind the exact accepted native executable and packed packages
to the candidate source commit. GitHub provides source archives for the release
tag; the pipeline does not create another source archive. A checksum pass proves
traceable identity and integrity. Byte-for-byte reproducibility requires a
separate repeated-build comparison and is not implied by one manifest.

Task 7 owns the synchronized package graph, staging and packing,
and package-owned journeys. Task 13 owns native build and smoke, packed
installation and invocation, checksums, and bounded artifact collection on a
matching native host for each accepted target. It separately consumes the
Architecture's managed and Native AOT test evidence. Emulation or cross-build
success cannot substitute for native execution. Release qualification must
distinguish matching-host runtime evidence from static inspection.

Local packaging can explicitly bypass tests with pack --skip-tests, or build
and package through dist --skip-tests. Source and artifact identity checks stay
mandatory. Skipped outputs record tested: false, do not claim installation proof,
and cannot enter native publication or complete release collection. Normal pack
still requires successful .NET qualification and tests the installed npm package.

## Publication Boundary

The maintainer accepted independent local publication commands as a worktree
trial on 2026-09-12. `dist` qualifies the current host; `dist:wrapper` separately
compiles and packs the main wrapper without native files or .NET. The native
and wrapper publishers each select one validated existing tarball, require an
explicit tag, and require committed matching source for an actual upload.
Their dry runs print an offline publication plan without registry contact.
Wrapper manifests default to all five exact-version optional dependencies.
The maintainer also accepts an explicit target selection for one published
version. `dist:wrapper`, `pack` and `dist` accept `--targets` and generate exactly
that dependency graph. Collection requires the same selection from every
selected host and records it in release.json. Publication consumes that graph;
omitted platforms are not required or uploaded. A changed selection requires
repacking and, after publication, a new version. Successful
publication of one package is not a complete release, and an unavailable native
package leaves its platform unsupported at that version. The following
complete-release rules apply to the release coordinator.

The release coordinator supports manual source-ref/commit selection and
automatic version-tag invocation. Its destination selects GitHub, npm or all
implemented destinations. The default Actions release prepares and tests all five targets before any
publication begins. Release reuses the most recent successful build run from
the expected repository/workflow for the exact source commit with all five
package artifacts present and unexpired. A supplied run passes the same checks.
Without a qualified run, the reusable build workflow produces the candidate
once. Collection still checks the selected source commit and version.

The Actions release uses only build.yml and release.yml. Build's one
five-host matrix calls setup and the explicit build:native, test:built and pack
stages declared by the local dist pipeline;
verify runs once in a shared-check job. Each host builds, tests and packages
before uploading its finished package set. Release collection consumes those
packages directly, and npm publication shares archive validation and upload
code with the individual local publishers. The release publisher validates every
native package, wrapper and alias in the recorded selection before uploading any and places the wrapper immediately before the alias. Its input
is collected packages, independent of the publication host and native build
directories. Intermediate-only historical builds do not supply the new inputs.

GitHub receives one release with the complete portable target set and checksums.
npm publishes every platform package at the synchronized version before the
main package, then the alias when its switch is on. No command subset, platform subset presented as complete,
partial graph presented as a successful release, or warning-bearing artifact is
accepted. Publication across packages and services is not a transaction: a
failure or cancellation can leave earlier uploads present. A publication
checkpoint prints the complete plan and waits 60 seconds before either
destination. Cancelling during that wait uploads nothing. During npm
publication, SIGINT or SIGTERM stops further uploads and tag changes after the
current effect settles and reports partial results with a non-zero exit.
Channel restoration previews commands for the scoped packages, and for the alias
when it is on, and applies them only with `--apply`, after checking every previous version. Only the alias may
lack the previous version, when the bad release introduced it. It is skipped
and named, so its tags can be checked by hand. If any other package lacks that
version, nothing changes. Before any npm upload, the shared
publisher queries every selected exact version. An existing version emits a
warning and is skipped without retagging when its identity matches. Existing
wrappers must have exactly the selected dependencies; a mismatch rejects before
any upload and requires a new version. Only npm E404 means missing. Other
lookup failures stop publication before uploads. Rerunning the same candidate
therefore fills missing packages in native-first order. Availability checks do
not prove remote byte equality or make uploads atomic. Dry runs stay offline.
A skip warning is a publication status, not a warning-bearing build artifact.
Current CI authentication remains NPM_TOKEN.
A release is complete only after all selected destination results agree.
Prerelease versions use a prerelease channel; stable versions use latest.

Credentials, registry contact, remote publication, signatures, SBOM, provenance,
OIDC attestation, and support-floor matrices remain outside local preparation
unless their exact release Task authorizes them. The package graph, checksums,
documentation, native proof, and publication result must agree before the
maintainer accepts the release as complete.

## Related Current Sources

- [CLI Architecture](architecture.md)
- [Delivery System](delivery-system.md)
- [Task 7: npm Package Manager Release and Local Linking](../../../archived/cli-development/tasks/delivery/01-npm-packages.md)
- [Task 13: Native CI and Reproducible Artifacts](../../../archived/cli-development/tasks/delivery/02-native-ci.md)
- [CLI Delivery](../../../archived/cli-development/tasks/delivery/_delivery.md)
- [Repository-Root CLI Tooling Decision](../../decisions/repository-root-cli-tooling.md)
