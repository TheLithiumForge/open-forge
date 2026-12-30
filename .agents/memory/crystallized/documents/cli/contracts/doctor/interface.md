---
open-forge:
  description: Current accepted read-only interface for complete workspace diagnosis and repair next actions
  responsibility: Define the Doctor public grammar, finite finding catalogue, coverage, results, errors, and examples
  tags: [Memory, Crystallized, CLI, Release, Command, Contract, Doctor, Interface, Diagnosis, Findings, Safety, CurrentTruth]
---

# Doctor Interface Contract

Doctor is a read-only command that checks all known structural and
lifecycle conditions in one exact workspace. It reports what it checked, what it
couldn't check safely, what it found and which action to take next.

See the [shared rules](../_contracts.md#shared-rules).

For example, if a linked file moved, Doctor can show the evidence for the
move and suggest a Repair command. It never runs that command.

## Workspace Layout

Doctor diagnoses the selected context folder and native Skills together. It reports layout disagreements without assuming the default root.

Registered outside directories are diagnosed independently from file includes,
Loader listing, loading, ownership and permission. Reuse the existing finding,
evidence, provenance and action graph without another JSON collection. These
outside-specific wording variants supplement the catalogue's primary wording:

- A missing declared directory uses `workspace.root-missing`, warning and
  manual-decision, naming its settings registration. It does not claim a Loader
  row or an absent installation and offers no automatic directory restoration.
- An available directory with no recognized anchor uses
  `workspace.entry-missing`. Exact `route init ./path/_name.md` advice requires
  the existing complete maintenance, ownership and physical prerequisites.
  A valid compatibility anchor is not missing.
- Competing anchors use `workspace.entry-ambiguous` or
  `workspace.entry-compatibility-collision` with actual candidates and manual
  choice. Do not recommend another competing anchor.
- Unsafe boundaries use `workspace.path-containment` or
  `workspace.physical-alias` according to typed evidence, with blocked/manual
  handling. Wording names the unsafe outside boundary and actual cause. A
  forbidden contained link is not described as workspace escape.
- Unavailable observation uses `workspace.parse-incomplete` with the retained
  cause and incomplete coverage. It is not missing or proven unlisted.
- A proven absence of a direct root Loader row uses `workspace.detached`,
  information and informational. State only that direct listing is absent,
  without claiming that other entries or explicit selection cannot load it.
  Unknown listing produces no unlisted claim.

No case automatically registers, relists, restores or grants a package
destination. Existing file-include wording and severity remain independent,
including simultaneous file and directory registration. Outside condition is a
typed fact, never inferred from message text or the included-file marker.

## Status And Authority

This is the current Crystallized Interface Contract for `doctor`.

The [Behavior Contract](behavior.md) defines how Doctor runs its checks.
Use [Source References](../shared/source-references/interface.md) for source
identity in findings.

The [Shared Result Coordinates](../shared/result-coordinates/interface.md) define
the exact shared JSON result schema and numeric exit mapping. The accepted [CLI
Architecture](../../architecture.md) defines parser roles, filesystem aliases
and physical identity, hashing and concurrency constraints, resource limits,
lifecycle changes and C# and .NET Native
AOT structure. Doctor has no local Technical Design. See
[Public Verification](#public-verification) for the required checks.

## Help

The purpose sentence is: Diagnose workspace, route, link, and managed-file problems without changing files.

### Usage

```text
open-forge doctor [options]
```

## Forgiving Maintenance

Local destinations accept both spellings defined by the
[Source References contract](../shared/source-references/interface.md#authored-local-destination-spellings).
Index-generated local destinations use its encoded form.
They produce no spelling finding after Index, including in managed entrypoints.
An automatic same-target correction is offered only when the full corrected
destination resolves, including its fragment, and Repair admits the same edit.
A missing heading never admits a path-only automatic correction.
An automatic offer also requires an exact editable destination. Angle delimiters
are preserved around the corrected URL. Decoded Markdown entities or escapes
remain valid on target existence, without a spelling offer when their exact
replacement bytes cannot be established.
An invalid heading still produces a manual finding when that editable span is
unavailable.
Generated Entries spelling belongs to Index and is reported through generated
navigation checks. Images retain their bounded observations without same-target
Repair offers, as they are outside Repair's authored-link catalogue.
An image with a noncanonical heading still has a manual `reference.fragment-missing`
finding. Suppress a fragment finding only when an actual same-target replacement
finding takes its place. For `![Guide](old%20guide.md#HEADING)` with `## Heading`,
the message is `old%20guide.md has no heading #HEADING.` when a heading candidate
exists, otherwise `old%20guide.md has no heading #HEADING. No possible target was found.`
Its ordinary manual action is `Fix the link by hand.` Protected sources retain
the ownership action below.

A protected local-reference finding keeps its original severity, kind, code,
title and link-fact or canonical-spelling message. It uses manual-decision
resolution, no exact proposal, and one action:
`Correct this link in <source-path> at line <line>, column <column> through the owner of <protected-path>.`
A missing target that the settings record as removed isn't protected. No owner is
left to ask, so the link gets the wording and action of any other broken link.
Ownership alone does not turn a valid target into a missing one or prove that
Update would correct the link. Framework and Extension lifecycle checks retain
their own evidence-backed restoration guidance.

Existing contained folder links, with or without a trailing slash, count as
valid links. The following folder cases override the generic local-reference
wording for ordinary editable sources. Both retain manual-decision resolution
and propose no replacement. Protected containing sources retain the ownership
guidance above.

| Finding code and condition                                         | Exact message                                       |
| ------------------------------------------------------------------ | --------------------------------------------------- |
| `reference.target-missing`, explicit folder destination            | `The linked folder was not found: <destination>.`   |
| `reference.destination-malformed`, existing folder with a fragment | `The linked folder has no headings: <destination>.` |

Each finding has exactly one instruction in its action line. A missing folder uses
`Update or remove this link in <source-path> at line <line>, column <column>.`
A folder fragment uses
`Remove the heading fragment from this link in <source-path> at line <line>, column <column>.`
A missing target is diagnosed
before fragment validation, as for missing files. Existing local files retain
their current existence and fragment rules. Web URLs remain unchecked.

Doctor uses the shared completion eligibility and rename observations defined by [Forgiving Maintenance](../../technical-designs/forgiving-maintenance.md). It remains read-only with six diagnostic domains and no new syntax. These Task 79 rules replace contradictory manual advice for eligible missing metadata and Index advice for a gap that cannot be completed.

| Finding code and condition                                 | Exact text                                                                                                                                                                         | Lane and next                                |
| ---------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------- |
| `route.metadata-required-missing`, eligible missing fields | `<path> needs a description or tags. Index can fill the missing fields and keep your content.`                                                                                     | targeted-operation, `open-forge index`       |
| `route.metadata-tag-unusable`                              | `<path> is listed without "<tag>", because a tag starts with a letter and has only letters, digits and single hyphens.`                                                            | info, edit by hand if it matters             |
| `route.unreachable`, eligible chain gap                    | `<path> is inside folders without navigation files. Index can create the missing chain.`                                                                                           | targeted-operation, `open-forge index`       |
| New `reference.target-renamed`, proven unchanged rename    | `<old-path> was renamed to <new-path>, same content`, then `Repair can update the links and affected Entries.`                                                                     | safe-exact, `open-forge repair --automatic`  |
| Proven move or edited rename                               | Replace `was renamed to` with `was moved to` across folders. Replace `same content` with `content is <S>% unchanged` or `recorded description and tags match` for the actual proof | safe-exact, `open-forge repair --automatic`  |
| `reference.target-missing`, two strong candidates          | `<old-path> is missing. More than one file looks like its new location.`                                                                                                           | guided-choice, `open-forge repair`           |
| `reference.target-missing`, weak-only candidates           | `<old-path> is missing. Its new location could not be proven.`                                                                                                                     | guided-choice, `open-forge repair`           |
| `reference.target-missing`, no candidate                   | `<old-path> is missing and no replacement was found.`, action `Update or remove this link in <source-path> at line <line>, column <column>.`                                       | manual-decision, exact file and location     |
| `workspace.frontmatter-malformed`, ordinary source         | `<path> has invalid frontmatter. <cause>`, action `Fix the frontmatter in <path>, then run open-forge index.`                                                                      | manual-decision, exact edit-and-index action |
| `route.metadata-required-missing`, user-owned `SKILL.md`   | `<path> needs its Skill name or description. Index can fill them from the folder name and heading and keep your content.`, action `open-forge index`                               | targeted-operation, Index                    |

A partial header in the other form is completed in its existing form, keeping supplied bytes exact, so it uses the eligible missing-fields row and `open-forge index`.

Keep one finding per occurrence or malformed physical source. Never report
both target-missing and target-renamed for one link. Report a missing target
inside generated Entries once, as the stale entry Index removes. Missing
metadata stays a warning until completed. A proven rename is a warning with
an exact proposal. Native Skill and managed metadata keep their existing
authoring or managing Update actions.

Explain the problem once, then give the action on its own line. Use fresh
facts after each operation and keep the selected workspace. After all
printed operations, choices and edits, Doctor must have complete coverage
with no warnings or errors. With no Git or after indexing, still diagnose
links. Don't infer a rename when no old identity survives.
The [wire inventory](../../technical-designs/forgiving-maintenance.md#safety-and-wire-inventory)
is exhaustive and additive within schema 3.

Doctor and Repair use the same current Entries identity records and admitted candidates. One newly generated successor row does not contradict Git-backed proof, while metadata-only proof retains its stricter identity rule. Weak reasons stay with their own link. Protected sources and targets never become safe relinks.

When Git times out, say `Rename evidence did not finish in time, so renamed files could not be proven. Run the command again.`
Suppress missing-target findings until Git can establish the evidence. Report
incomplete reference coverage and offer the full Doctor request again,
including its workspace. This changes neither exit codes nor JSON shape.

## Purpose And Boundary

Doctor is stateless. With the same CLI payload, workspace bytes and input,
it gives the same result. It never prompts or makes changes. See
[read-only safety](behavior.md#read-only-safety) for the limits on checks
and proposals.

The operation always uses these six diagnostic domains, in this order:

| Order | Domain                                                   | Boundary                                                                                                                                                                                                                         |
| ----- | -------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| 1     | `workspace and entry`                                    | Establish the selected workspace, main-root boundary, Loader, entrypoints, source identity, parsing, reachable roots, and the Workspace Library record, every registered source-root inventory, and registered-projection facts. |
| 2     | `recovery and residual state`                            | Report exact named workspace and legacy final bundles and incomplete drafts, with one semantic final-ZIP integrity check and Cleanup guidance.                                                                                   |
| 3     | `routes, metadata, overwrites, and generated navigation` | Compare authored topology and metadata with derived route relationships and generated `Entries`.                                                                                                                                 |
| 4     | `local references`                                       | Inspect supported authored local references, target and fragment resolution, containment, and bounded repair evidence.                                                                                                           |
| 5     | `Framework lifecycle`                                    | Diagnose the installed or absent Framework payload, Framework ownership claims, managed files and regions, trust, ownership boundaries, and recovery evidence.                                                                   |
| 6     | `Extension lifecycle`                                    | Diagnose the `extensions` claims of the ownership lock, manifests, managed files, dependencies, source availability, catalogues, ownership, and registration evidence.                                                           |

The two lifecycle domains and the Library checks follow the shared
[ownership and target checks](../../shared-operation-contract.md#ownership-and-target-checks).

All six domain groups remain in the result. A dependent domain reports
`incomplete` or `blocked` coverage when an earlier boundary prevents trustworthy
work; it does not disappear.

## Syntax

```text
open-forge doctor [global flags]
```

Doctor accepts only the [six global flags](../shared/global-flags/interface.md#accepted-flags).
Their shared syntax, defaults, repetition, composition, terminal modes and
errors apply.
Doctor accepts no operands, aliases, domain filters, caps, include or
exclude selectors, repair, fix, wizard or prompt flags. This rules out
`--automatic`, `--dry-run` and `--relink`.

Even with `--help` or `--version`, a domain operand or Doctor-specific flag
is invalid. Valid terminal requests stop before workspace selection.

## Workspace Selection

Doctor uses the exact process current working directory when `--workspace` is
omitted, or the exact `--workspace <path>` value when supplied. A relative value
is resolved from the process current working directory. Doctor does not search
upward, choose a Git root, infer a package root, or select a nearby `.agents`
directory.

A missing, unavailable, or non-directory selected workspace is a blocked
inspection boundary. When the workspace boundary can be reported safely, the
result retains the six domain identities and marks dependent domain coverage as
blocked rather than fabricating facts. A valid directory without an installed
Framework remains a diagnosis subject. Safe absence is reported as evidence; it
is not silently converted to a healthy installation.

## Coverage, Severity, And Resolution

Included targets are checked without changing loader rows, registrations or files.
A missing target uses `workspace.root-missing` with Error severity. A registered
path with no loader row uses `workspace.detached` with Information severity.
A registered path that Include would now reject uses `workspace.path-invalid`
with Warning severity. This includes directories, files resolving inside
the primary content locations, unsafe paths and files that are no longer UTF-8 text. Missing and
rejected targets need a manual decision. Unlisted registrations remain informational.
Restore or exclude missing targets and update or remove rejected registrations.
If only the catalogue of a registered folder lists the missing target, name that
catalogue and tell the user to delete the line, because Exclude doesn't reach it.
Doctor never repairs these conditions.

Each domain report exposes its identity, inspected boundary, coverage,
limitations, counts, findings, and next actions. Domain coverage has three
values:

| Coverage     | Meaning                                                                                                             |
| ------------ | ------------------------------------------------------------------------------------------------------------------- |
| `complete`   | The domain ran every check in its declared boundary. Complete does not mean healthy and does not suppress findings. |
| `incomplete` | Safe facts were obtained, but a trustworthy part of the declared boundary could not be inspected or resolved.       |
| `blocked`    | An unsafe or ambiguous required boundary prevented the domain from proceeding safely.                               |

Finding severity and resolution are independent dimensions. Severity is one of
`information`, `warning`, or `error`. Severity never selects a repair.

Every finding uses one of these resolution lanes:

| Resolution           | Meaning                                                                                                                                                                         |
| -------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `safe-exact`         | Doctor has enough current facts to describe one exact, meaning-preserving effect. Repair may admit it to its automatic catalogue.                                               |
| `guided-choice`      | A user must choose among finite bounded candidates or supply equivalent exact intent. No candidate is selected automatically.                                                   |
| `targeted-operation` | A distinct accepted operation owns the known intent, such as generated-navigation indexing or an accepted route operation. Doctor reports the typed action and does not run it. |
| `manual-decision`    | The result depends on authored meaning, ownership, lifecycle intent, or another decision outside general repair authority.                                                      |
| `blocked-repair`     | The boundary is unsafe, ambiguous, stale, unsupported, or lacks authority or recovery. No repair effect is proposed.                                                            |
| `informational`      | The fact is useful context and has no repair action.                                                                                                                            |

Every finite-catalogue row below uses exactly one of these six lanes. Domain
coverage remains a separate `complete`, `incomplete`, or `blocked` fact and is
stated in the condition or explanation when a finding limits coverage.

Recommendations can be emphasized in human output, but recommendation text,
severity, finding order, and messages never dispatch behavior. A finding can be
informational even when its domain has warning or error findings, and a complete
domain can contain any severity.

## Finding Contract

Each finding reports all of the following concepts:

- A domain-qualified stable kind from the finite catalogue below.
- Severity independent of coverage, semantic status, and resolution.
- A typed subject, such as the workspace, a path, route, generated region,
  source occurrence, target, recovery bundle or draft, managed file, Extension ID, or
  dependency.
- Typed observed evidence, including the relevant authored value, current
  identity, location, expected relationship, or unavailable fact.
- Provenance identifying the domain boundary and source of the observation.
- Its resolution lane.
- Candidates or an exact proposal when that lane applies. Candidate evidence is
  explicit and bounded; a recommendation is never authority.
- Typed next actions. Actions may point to an accepted operation, a future
  operation without inventing its command name, a general Repair mode, or a
  manual decision.

Messages and display codes are explanatory only. They are not selectors and
cannot dispatch an effect. Finding order is deterministic domain order followed
by stable kind, typed subject, and location order. A human view may change
framing, but not finding identity, order, evidence, or resolution.

## Local-Reference Boundary

The [shared link scope](../../shared-operation-contract.md#link-scope) excludes
ignored links from findings, candidates and checked counts. When any are
ignored, the link count line includes `<N> link ignored` or `<N> links ignored`.
Structured counts include `linksIgnored` only when it is positive, labelled `links ignored`.
The finding title is `Ignored link path is missing`. Its action reason repeats
the exact next action below.

The additional finding `workspace.link-ignore-path-missing` is a warning,
with manual next action. Its exact explanation is
`<key> entry <path> no longer exists.` Its exact next action is
`Remove or update <key> entry <path> in .agents/open-forge.json.`

An unrecognized settings version produces one informational
`workspace.settings-version-unknown` finding. Its title is
`Workspace settings version is not recognized`. Its exact explanation is
`.agents/open-forge.json declares schemaVersion <version>, which this CLI does not recognize. This CLI uses the settings keys it knows.`
It has no action and doesn't reduce coverage or raise the status. Doctor
still uses the keys it understands, including link exclusions.

A setting that is in the file more than once produces one
`workspace.setting-repeated` warning for each name. Its title is
`Workspace setting is in the file more than once`. Its exact explanation is
`open-forge.json contains "<name>" more than once. Combine them into one.`
It doesn't reduce coverage. Doctor uses the last value, as [every reading command
does](../shared/workspace-permissions/interface.md#authored-settings).

Doctor checks [comment links](../shared/source-references/interface.md#comment-links)
in eligible workspace files. Missing paths and fragments keep their existing
finding kinds. Git file moves, heading changes, section content matches and
unique slugs each have separate evidence for review.

The local-reference domain admits supported Markdown sources, eligible comment-bearing files and local
target paths that are both lexically and physically contained by the selected
workspace. The normal Open Forge source universe spans both primary content locations. A source or
target outside the primary content locations is admitted only when it is a supported Markdown or
contained local target within this same declared boundary. The boundary does not
expand through a link, a Git root, a package root, or an external URL.

An admitted target may carry one Markdown fragment for fragment diagnosis and
Repair relink intent. Absolute destinations, external URLs, query-only changes,
workspace escapes, physical aliases, unreadable targets, and unsupported target
kinds remain findings or coverage boundaries rather than entering the Repair
relink boundary. If lexical and physical containment cannot both be established,
the occurrence is blocked.

## Finite Diagnostic Catalogue

The following catalogue is the complete first-release set of detectable finding
kinds. A domain may also report a limitation or coverage boundary when the
declared check cannot be trusted. A fact that is valid and needs no action is
represented as an informational finding where that distinction helps the user.
Ownership findings replace checks for missing or malformed legacy Framework
and Extension lifecycle documents or sections and Library records. Internal
identifiers for those retired checks can stay during migration. They never
trigger findings or gate diagnosis.

### Workspace And Entry

| Kind                                      | Detectable condition                                                                                                                                                            | Resolution or next action                                                                                   |
| ----------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------- |
| `workspace.unavailable`                   | The selected workspace cannot be accessed.                                                                                                                                      | `blocked-repair`; correct the exact workspace or its access.                                                |
| `workspace.not-directory`                 | The selected workspace value resolves to a non-directory.                                                                                                                       | `blocked-repair`; select an exact directory.                                                                |
| `workspace.agents-missing`                | The main-root boundary is missing. Safe absence may be reported, while dependent domain coverage is `incomplete` or `blocked` when its checks require the boundary.             | `informational`. report the boundary and do not create it.                                                  |
| `workspace.agents-inaccessible`           | `.agents` exists but cannot be inspected safely.                                                                                                                                | `blocked-repair`; restore access or use a valid workspace.                                                  |
| `workspace.loader-missing`                | The required Loader is absent.                                                                                                                                                  | `blocked-repair`; restore the required Loader; do not adopt another Loader.                                 |
| `workspace.loader-unreadable`             | The Loader exists but cannot be read.                                                                                                                                           | `blocked-repair`; restore readable evidence.                                                                |
| `workspace.loader-malformed`              | Loader structure cannot establish its required meaning.                                                                                                                         | `blocked-repair`; correct the Loader manually.                                                              |
| `workspace.entry-missing`                 | A required recognized workspace or route entrypoint is absent.                                                                                                                  | `manual-decision`; decide whether to author it through an accepted route action; Doctor does not author it. |
| `workspace.entry-ambiguous`               | More than one recognized entrypoint claims one folder.                                                                                                                          | `blocked-repair`; resolve the compatibility or physical ambiguity.                                          |
| `workspace.entry-compatibility-collision` | Canonical and compatibility entrypoint forms collide or cannot be assigned one identity.                                                                                        | `blocked-repair`; preserve one unambiguous route identity.                                                  |
| `workspace.source-id-collision`           | Several current sources derive the same automatic source ID.                                                                                                                    | `informational`; a page and a folder may share a name. Use exact paths. Links by path stay valid.             |
| `workspace.path-invalid`                  | A discovered or referenced path is malformed for its declared source kind.                                                                                                      | `blocked-repair`; correct the path or retain the finding as manual evidence.                                |
| `workspace.link-ignore-path-missing`      | An authored link-scope entry names a path that no longer exists.                                                                                                                | `manual-decision`; remove or update the entry in `.agents/open-forge.json`.                                 |
| `workspace.settings-version-unknown`      | Authored settings declare an unrecognized schema version.                                                                                                                       | `informational`; continue with understood settings keys, without an action or elevated status.              |
| `workspace.setting-repeated`              | A setting is in the settings file more than once, as a merge can leave it.                                                                                                      | `manual-decision`; combine its values in `.agents/open-forge.json`.                                         |
| `workspace.path-containment`              | A path leaves the selected workspace or cannot prove containment.                                                                                                               | `blocked-repair`; no outside path is selected.                                                              |
| `workspace.physical-alias`                | Distinct path spellings or physical identities alias one another in a way that makes source identity unsafe.                                                                    | `blocked-repair`; resolve the physical identity ambiguity.                                                  |
| `workspace.frontmatter-malformed`         | Frontmatter cannot be parsed for the required source; affected source coverage is `incomplete` when safe facts remain and `blocked` when a safe boundary cannot be established. | `manual-decision`; correct authored metadata without inventing a value.                                     |
| `workspace.frontmatter-duplicate`         | A frontmatter key or required metadata occurrence is duplicated ambiguously.                                                                                                    | `manual-decision`; authored metadata must be corrected.                                                     |
| `workspace.parse-incomplete`              | Supported Markdown or another declared source cannot be parsed completely; affected coverage is `incomplete`.                                                                   | `informational`; retain safe facts and report the unreadable boundary.                                      |
| `workspace.unsupported-source`            | A discovered source kind is outside the supported diagnostic boundary; affected coverage is `incomplete` or `blocked` when the source cannot be excluded safely.                | `informational`; exclude it without reinterpretation.                                                       |
| `workspace.root-missing`                  | A Loader-declared root cannot be found; dependent route coverage is `incomplete` or `blocked` when the root is required.                                                        | `manual-decision`; decide whether to restore or revise the declared root; do not invent one.                |
| `workspace.root-unreachable`              | A declared root or descendant cannot be reached through established routing facts; dependent route coverage is `incomplete` or `blocked` when reachability is required.         | `manual-decision`; report the detached evidence and do not invent reachability.                             |
| `workspace.detached`                      | A source or route tree exists outside the established reachable topology; coverage is `blocked` when the detached boundary cannot be inspected safely.                          | `informational`; report the detached evidence and do not adopt it.                                          |

### Workspace Libraries

Library findings belong to `workspace and entry`. Their typed subjects and sources
identify the Library ID, source root, mapping, projection or residual.
See [Library checks](behavior.md#workspace-library-subcatalogue) for coverage
and the conditions for reporting safe drift.

| Kind                                  | Detectable condition                                                                                                                                                                                                                          | Resolution or next action                                                                              |
| ------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| `library.ownership-observation`       | The ownership record is absent, or a readable record has no usable claims for this domain. No ownership is inferred.                                                                                                                          | `informational`; do not gate diagnosis or write state.                                                 |
| `library.source-root-invalid`         | A typed `sourceRoot` is malformed, not contained, or not an ordinary directory.                                                                                                                                                               | `blocked-repair`; correct the exact source-root boundary without creating or adopting it.              |
| `library.source-root-aliased`         | A source root or its ancestry physically aliases another identity or cannot be assigned one safe physical identity.                                                                                                                           | `blocked-repair`; resolve the physical identity ambiguity.                                             |
| `library.inventory-incomplete`        | Complete eligible inventory cannot be established for one or more Library source roots named by a readable ownership catalogue; Library coverage is `incomplete` and no source addition or retirement is inferred.                            | `informational`; report incomplete coverage and do not narrow the inventory silently.                  |
| `library.projection-missing`          | A typed registered destination has no current directory entry.                                                                                                                                                                                | `manual-decision`; report projection drift and leave link creation to the accepted Library operation.  |
| `library.projection-dangling`         | The expected relative link is present, but its source target is unavailable; Doctor does not follow it to read source bytes.                                                                                                                  | `blocked-repair`; preserve the link and resolve the source boundary explicitly.                        |
| `library.projection-retargeted`       | A registered destination is a relative link whose raw target differs from the exact recorded target.                                                                                                                                          | `blocked-repair`; preserve the occupant and do not retarget it automatically.                          |
| `library.path-collision`              | A Library mapping collides with another mapping, consumer control, lifecycle/Framework/Extension path, or another manager's physical identity.                                                                                                | `manual-decision`; ownership and authored intent must be resolved explicitly.                          |
| `library.link-capability-unsupported` | A typed or otherwise proven capability fact says the required relative file-link projection is unsupported; Doctor does not probe link capability.                                                                                            | `blocked-repair`; use an environment that proves the accepted capability or make an authored decision. |
| `library.extension-collision`         | An exact Library projection claim or real link occupant conflicts with an Extension target or ownership claim.                                                                                                                                | `manual-decision`; keep Library and Extension authorities separate and choose no winner automatically. |
| `library.recovery-safe-exact`         | A semantically verified current-v1 residual is Library-attributed to the selected workspace and proves one exact typed ordinary-record, ordinary-file, or relative-file-link recovery effect with safe no-follow identity and no third state. | `safe-exact`; Repair may admit the exact effect through its existing automatic or guided selection.    |

On Windows, a matching recorded link with `/` in its raw target is unreadable.
Report `library.projection-retargeted`, explain why and show the actual raw
target. Give exact Detach and Attach commands that keep the recorded workspace,
ID, roots and Git-ignore choice. Between the two commands, tell the reader to
clear the ID saved by Detach in `removedLibraries` from workspace settings.
Don't offer automatic Repair.

### Recovery And Residual State

Doctor reports only the exact path, kind, integrity condition and separate
Cleanup action. The [recovery checks](behavior.md#recovery-checks)
determine integrity and attribution. A schema-1 final with missing or invalid
attribution is `Malformed` and unattributed. An unknown schema version is
`Unsupported`. An unreadable final is `Unavailable`.

Doctor never creates, renames, deletes, extracts, restores, rolls back or
rebinds a recovery item. Cleanup can delete one only after acquiring the
same-workspace lease, listing the bucket again and repeating the final
ordinary path, kind and semantic checks.

| Kind                              | Detectable condition                                                                                                                                                                    | Resolution or next action                                                                                                        |
| --------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------- |
| `recovery.bundle-recognized`      | An exact named current-v1 final ZIP has valid immutable typed attribution and is semantically verified under the selected workspace bucket.                                             | `informational`; report its path and `Verified` integrity, then offer the separate [cleanup operation](../cleanup/interface.md). |
| `recovery.draft-recognized`       | An exact named draft is present under the selected workspace bucket.                                                                                                                    | `informational`; report its path as `Incomplete`; it is never a recovery preparation.                                            |
| `recovery.bundle-collision`       | An exact deterministic final name contains malformed, unsupported, or unreadable content.                                                                                               | `blocked-repair`; preserve it and report the exact integrity condition.                                                          |
| `recovery.provenance-unavailable` | A final ZIP cannot provide complete current-v1 semantic schema, valid immutable typed attribution, exact ordered entries, prior payload, intended fingerprint, or operation provenance. | `blocked-repair`; preserve it; Cleanup cannot delete it without semantic validation and final under-lease revalidation.          |

### Routes, Metadata, Overwrites, And Generated Navigation

Applicability for `route.axioms-invalid`: Loader requires its `Axioms` section.
Compatible local entrypoints may omit `Axioms` or have empty local sections,
which add no local rules. A missing local inherited sentinel is not itself
invalid. Malformed or duplicate `Axioms` headings are still diagnosed.

| Kind                                | Detectable condition                                                                                                                                               | Resolution or next action                                                                                                                      |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------ | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| `route.entrypoint-missing`          | A routed folder lacks its one recognized entrypoint.                                                                                                               | `manual-decision`; route authoring is not general repair.                                                                                      |
| `route.entrypoint-duplicate`        | A folder has duplicate recognized entrypoints.                                                                                                                     | `blocked-repair`; resolve the route identity manually.                                                                                         |
| `route.escape`                      | A route destination leaves the containing workspace or route boundary.                                                                                             | `blocked-repair`; no route escape is repaired automatically.                                                                                   |
| `route.unreachable`                 | A route is not reachable from its established root or exposing parent.                                                                                             | `manual-decision`; do not invent a parent.                                                                                                     |
| `route.detached`                    | A complete-looking route tree is detached from the Loader or selected root.                                                                                        | `manual-decision`; detached content is not adopted.                                                                                            |
| `route.metadata-required-missing`   | Required route metadata is absent.                                                                                                                                 | `manual-decision`; authored meaning is not invented.                                                                                           |
| `route.metadata-tag-unusable`       | A page is listed without the tags that a route entry can't hold.                                                                                                   | `manual-decision`; the page works as it is, and only its author knows the tag's meaning.                                                       |
| `route.title-invalid`               | A required route title is missing or structurally invalid.                                                                                                         | `manual-decision`; do not derive authored meaning from a filename.                                                                             |
| `route.axioms-invalid`              | Required Loader `Axioms` are missing or empty, or the `Axioms` structure is malformed; route coverage is `blocked` when active rules cannot be established safely. | `manual-decision`; do not rewrite active rules automatically.                                                                                  |
| `route.generated-region-stale`      | A valid generated region does not match current route facts.                                                                                                       | `targeted-operation`; use accepted `index` behavior, not general Repair.                                                                       |
| `route.generated-region-missing`    | A required generated region is absent; route coverage is `blocked` when its boundary cannot be established safely.                                                 | `targeted-operation`; use accepted `index` behavior only after the route boundary is valid; generated-region authoring remains outside Repair. |
| `route.generated-region-malformed`  | A generated region cannot be parsed as one valid bounded region, or one of its lines can't be read.                                                                | `blocked-repair`; do not repair Entries headings through general Repair.                                                                       |
| `route.generated-region-misplaced`  | A generated region is not in its accepted location.                                                                                                                | `manual-decision`; no authored-file rewrite is inferred.                                                                                       |
| `route.generated-region-duplicate`  | More than one generated region claims one entrypoint.                                                                                                              | `blocked-repair`; resolve the boundary manually.                                                                                               |
| `route.generated-entry-missing`     | A required generated entry is absent.                                                                                                                              | `targeted-operation`; use `index` after the route boundary is valid.                                                                           |
| `route.generated-entry-extra`       | A generated entry has no current routed source.                                                                                                                    | `targeted-operation`; use `index` after the route boundary is valid.                                                                           |
| `route.generated-entry-order`       | Generated entries are present but not in canonical order.                                                                                                          | `targeted-operation`; use `index`.                                                                                                             |
| `route.generated-entry-path`        | A generated destination is not the canonical direct-child path.                                                                                                    | `targeted-operation`; use `index`, not a relink.                                                                                               |
| `route.generated-entry-description` | A generated description does not match current authored metadata.                                                                                                  | `targeted-operation`; use `index` after metadata is valid.                                                                                     |
| `route.generated-entry-tags`        | Generated tags do not match current authored metadata.                                                                                                             | `targeted-operation`; use `index` after metadata is valid.                                                                                     |
| `route.overwrite-orphan`            | An overwrite companion has no valid base source; route coverage is `blocked` when the relationship is unsafe to inspect.                                           | `manual-decision`; never index or adopt the orphan.                                                                                            |
| `route.overwrite-independent-index` | An overwrite appears as an independent generated or route entry.                                                                                                   | `targeted-operation`; use accepted `index` behavior; overwrite content is not independently indexed.                                           |
| `route.compatibility-conflict`      | Compatibility route forms cannot be reconciled to one accepted route identity.                                                                                     | `blocked-repair`; no compatibility winner is selected.                                                                                         |
| `route.generated-entry-apply-to`    | Generated `applyTo` patterns do not match the source's current declaration.                                                                                        | `targeted-operation` lane, using `index` after metadata is valid.                                                                              |

### Local References

| Kind                                     | Detectable condition                                                                                                                                                        | Resolution or next action                                                                                          |
| ---------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------ |
| `reference.target-valid`                 | A local target resolves within the accepted contained boundary.                                                                                                             | `informational`; no repair is needed.                                                                              |
| `reference.target-missing`               | A local destination has no current target. Bounded candidate evidence, when available, is reported separately.                                                              | `guided-choice`; review bounded candidates or supply equivalent exact intent; never select a target automatically. |
| `reference.fragment-missing`             | A target exists but the authored fragment has no matching heading or anchor. Bounded fragment candidates, when available, are reported separately.                          | `guided-choice`; review the bounded evidence or supply equivalent exact intent.                                    |
| `reference.fragment-unverified`          | A fragment cannot be verified because target parsing or coverage is incomplete; the affected reference coverage is `incomplete` or `blocked`.                               | `blocked-repair`; retain the occurrence and never claim a safe correction.                                         |
| `reference.destination-malformed`        | The authored destination cannot be parsed as a supported local reference.                                                                                                   | `manual-decision`; authored text is not rewritten.                                                                 |
| `reference.destination-absolute`         | The destination is an absolute local or filesystem form outside the accepted local grammar.                                                                                 | `manual-decision`; no external or absolute repair.                                                                 |
| `reference.destination-query`            | The destination contains a query component outside the accepted local repair grammar.                                                                                       | `manual-decision`; no query is discarded automatically.                                                            |
| `reference.destination-encoding`         | Unsupported encoding prevents safe target identification. The affected reference remains unresolved until exact identity and resulting bytes are proven.                    | `blocked-repair`; preserve the occurrence until its exact identity is established.                                 |
| `reference.target-outside-workspace`     | The resolved target leaves the selected workspace.                                                                                                                          | `blocked-repair`; no outside target is selected.                                                                   |
| `reference.target-physical-escape`       | Lexical containment does not match physical containment.                                                                                                                    | `blocked-repair`; preserve the occurrence and target evidence.                                                     |
| `reference.target-alias`                 | Several path forms or physical aliases identify the target ambiguously.                                                                                                     | `blocked-repair`; do not choose a path spelling.                                                                   |
| `reference.target-unreadable`            | The target cannot be read for the required resolution check; affected reference coverage is `incomplete` when safely unavailable and `blocked` when the boundary is unsafe. | `blocked-repair`; retain the occurrence.                                                                           |
| `reference.target-unsupported`           | The target kind is outside the supported local-reference boundary; affected reference coverage is `incomplete` when it cannot be excluded safely.                           | `informational`; exclude it without reinterpretation and do not repair it.                                         |
| `reference.file-skipped`                 | A workspace file could not be searched for [comment links](../shared/source-references/interface.md#comment-links) because it can't be read or is too large.                | `informational`; reference coverage stays `complete`.                                                              |
| `reference.image`                        | The occurrence is an image or other supported non-navigation local resource reference.                                                                                      | `informational` when its bounded facts are available; no general semantic repair.                                  |
| `reference.external-unchecked`           | The occurrence names an external URL that was not fetched.                                                                                                                  | `informational`; no-fetch does not change the declared local coverage.                                             |
| `reference.cycle`                        | Local references repeat a source or form a cycle during bounded evidence collection.                                                                                        | `informational`; cycles do not select a repair.                                                                    |
| `reference.repeat`                       | The same authored target or occurrence is repeated.                                                                                                                         | `informational`; repetition is evidence, not a repair instruction.                                                 |
| `reference.same-target-path`             | The authored path spelling differs from the canonical path but resolves to the same target.                                                                                 | `safe-exact`; Repair may canonicalize the destination.                                                             |
| `reference.same-target-case`             | Case differs from the canonical target spelling while target identity is exact.                                                                                             | `safe-exact`; Repair may canonicalize the exact target spelling.                                                   |
| `reference.same-target-encoding`         | Encoding matches neither accepted same-target spelling, and exact identity and resulting bytes are established.                                                             | `safe-exact`; Repair may canonicalize the exact encoding.                                                          |
| `reference.same-target-fragment`         | A unique canonical fragment correction identifies the same target and intended fragment.                                                                                    | `safe-exact`; Repair may apply the unique correction.                                                              |
| `reference.candidate-filename`           | A missing target has a filename-based candidate.                                                                                                                            | `guided-choice`; display evidence, never choose automatically.                                                     |
| `reference.candidate-title`              | A missing target has a title-based candidate.                                                                                                                               | `guided-choice`; display the authored title evidence.                                                              |
| `reference.candidate-literal-content`    | A missing target has a literal-content candidate.                                                                                                                           | `guided-choice`; literal evidence supplies intent for review, not proof.                                           |
| `reference.candidate-route-neighborhood` | A missing target has a bounded route-neighborhood candidate.                                                                                                                | `guided-choice`; structural proximity is recommendation evidence only.                                             |
| `reference.candidates-none`              | No bounded filename, title, literal-content, or route-neighborhood candidate exists.                                                                                        | `manual-decision`; no target is invented.                                                                          |
| `reference.candidates-one`               | Exactly one bounded candidate is available.                                                                                                                                 | `guided-choice`; one candidate is still not auto-selected.                                                         |
| `reference.candidates-several`           | Several bounded candidates are available.                                                                                                                                   | `guided-choice`; show all applicable candidates and their evidence.                                                |

Use only these four exact sources of evidence from the producer within the
contained source set. Keep every basis that current typed facts establish.
Omit any basis they can't establish. Doctor never ranks candidates or bases,
picks a winner or falls back to another basis. A recommendation can draw
attention to a candidate but never selects it. Doctor uses no semantic,
fuzzy, relevance, synonym, vector, network or broad text search.

### Candidate evidence

- `filename` is an exact canonical leaf filename.
- `title` is an exact authored link label or title matched to the parsed primary
  title.
- `literal-content` is an exact bounded link-label or title occurrence supplied
  by retained parsed facts; it is not a broad body search.
- `route-neighborhood` is an exact established route parent, child, or sibling
  relation.

### Framework Lifecycle

| Kind                                       | Detectable condition                                                                                                                                                                                                                                                                                                | Resolution or next action                                                                               |
| ------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------- |
| `framework.install-absent`                 | No Framework installation is present, and absence is safely established.                                                                                                                                                                                                                                            | `informational` with `open-forge install` as a typed next action; Doctor and Repair do not mutate it.   |
| `framework.ownership-observation`          | The ownership record is absent, or a readable record has no usable claims for this domain. No ownership is inferred.                                                                                                                                                                                                | `informational`; do not gate diagnosis or write state.                                                  |
| `framework.managed-missing`                | A trusted Framework lifecycle section names a managed file or region that is missing.                                                                                                                                                                                                                               | `targeted-operation`; use `open-forge update`; do not restore it through Doctor.                        |
| `framework.managed-changed`                | A trusted Framework managed file or region differs from its current intended payload.                                                                                                                                                                                                                               | `targeted-operation`; use `open-forge update`; do not replace it automatically.                         |
| `framework.lifecycle-evidence-unavailable` | The ownership record exists but can't be read, or required embedded source facts are unavailable. Doctor reports an unreadable record once, here, instead of one observation for each domain. Affected coverage is `incomplete`.                                                                                    | `blocked-repair`; do not infer installation, ownership, or an update source.                            |
| `framework.bridge-boundary`                | A provider bridge or root-region boundary is missing, changed, or ambiguous.                                                                                                                                                                                                                                        | `blocked-repair`; future lifecycle contracts own exact mutation.                                        |
| `framework.root-region-boundary`           | A managed root region cannot be delimited safely.                                                                                                                                                                                                                                                                   | `blocked-repair`; do not replace or adopt the region.                                                   |
| `framework.ownership-conflict`             | Managed, user, and Extension claims overlap incompatibly.                                                                                                                                                                                                                                                           | `manual-decision`; ownership is not inferred from severity.                                             |
| `framework.partial-lifecycle`              | Within one exact trusted declared managed subject or set, at least one expected member is current and at least one other expected member is non-current.                                                                                                                                                            | `blocked-repair`; preserve the partial state until a typed recovery action is available.                |
| `framework.partial-recovery`               | For one semantically verified same-workspace Framework-attributed final, a neutral producer compares every ordered existing-target entry with its exact prior and intended states; every entry is safely observable, at least one matches prior, at least one other matches intended, and none is third or unknown. | `blocked-repair`; preserve recovery evidence.                                                           |
| `framework.distributed-payload-defect`     | The distributed Framework payload is missing or internally inconsistent.                                                                                                                                                                                                                                            | `manual-decision`; report the defect or a typed distribution action; Repair does not alter the payload. |

A partial lifecycle finding describes [mixed current state](behavior.md#mixed-lifecycle-state).
A partial recovery finding compares files with [one verified bundle](behavior.md#framework-recovery).
Neither finding establishes that an operation took place.

All Framework lifecycle findings remain diagnosis, targeted, manual, or future
lifecycle actions. General Repair does not mutate Framework files.

### Extension Lifecycle

| Kind                                | Detectable condition                                                                                                                                              | Resolution or next action                                                                                        |
| ----------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| `extension.ownership-observation`   | The ownership record is absent, or a readable record has no usable claims for this domain. No ownership is inferred.                                              | `informational`; do not gate diagnosis or write state.                                                           |
| `extension.manifest-missing`        | An expected Extension manifest is absent.                                                                                                                         | `manual-decision`; decide whether to author or restore it through an accepted lifecycle action.                  |
| `extension.manifest-malformed`      | An Extension manifest cannot be trusted.                                                                                                                          | `blocked-repair`; do not infer dependencies or ownership.                                                        |
| `extension.duplicate-id`            | The inspected Extension source has an ambiguous or duplicate package identity.                                                                                    | `blocked-repair`; no identity winner is chosen.                                                                  |
| `extension.unknown-id`              | Lifecycle evidence names an unknown Extension ID.                                                                                                                 | `manual-decision`; catalogue or lifecycle authority is unresolved.                                               |
| `extension.version-invalid`         | An Extension version is missing, malformed, or incompatible with its evidence.                                                                                    | `manual-decision`; do not choose a version.                                                                      |
| `extension.managed-missing`         | Trusted lifecycle facts name a managed Extension file that is missing.                                                                                            | `targeted-operation`; use `open-forge extension update`; no restoration through Doctor.                          |
| `extension.managed-changed`         | A trusted managed Extension file differs from recorded evidence.                                                                                                  | `targeted-operation`; use `open-forge extension update`; no automatic replacement.                               |
| `extension.dependency-missing`      | A declared Extension dependency is unavailable.                                                                                                                   | `manual-decision`; decide the dependency action or use a future lifecycle action.                                |
| `extension.dependency-cycle`        | Extension dependencies contain a cycle.                                                                                                                           | `blocked-repair`; dependency order is not guessed.                                                               |
| `extension.dependency-incompatible` | Dependency versions or capabilities cannot satisfy the declared relation.                                                                                         | `manual-decision`; no version is selected automatically.                                                         |
| `extension.source-unavailable`      | The Extension source or catalogue needed for source-dependent diagnosis is unavailable; source-dependent coverage is `incomplete`.                                | `informational`; retain independently readable installed IDs and ownership facts and do not substitute a source. |
| `extension.catalogue-unavailable`   | The declared catalogue cannot be inspected; Extension coverage is `incomplete` or `blocked` according to the boundary.                                            | `blocked-repair`; no catalogue fallback is inferred.                                                             |
| `extension.partial-lifecycle`       | Within one exact trusted declared managed subject or set, at least one expected member is current and at least one other expected member is non-current.          | `blocked-repair`; preserve the partial state until a typed recovery action is available.                         |
| `extension.ownership-collision`     | User, Framework, or Extension ownership claims conflict.                                                                                                          | `manual-decision`; ownership is not inferred.                                                                    |
| `extension.bridge-registration`     | One exact lifecycle-owned routed Extension payload target has a missing, unreadable, or inconsistent ordinary generated-navigation parent `Entries` registration. | `manual-decision`; report the evidence or use a typed future lifecycle action.                                   |

Extension checks use the same mixed lifecycle rule as Framework checks.
For `extension.bridge-registration`, the singular wording applies to each
target, even when several qualify. An unavailable source makes the check
`incomplete`. An ambiguous mapping makes it `blocked`.
See [bridge registration](behavior.md#bridge-registration) for the source
and parent entry checks.

All Extension lifecycle findings remain diagnosis, typed next actions, manual
decisions, or blocked boundaries. Doctor does not run `extension install`,
`extension update`, `extension remove`, or `extension create`, and general Repair
does not mutate Extension files, lifecycle sections, manifests,
dependencies, catalogues, or registrations.

## Human Output

Doctor text has an opt-in minimal-warning presentation. Without an explicit
severity filter, minimal text renders known error and warning findings with
their exact source/path/location, cause or message, and first action; info
findings remain a Full-only text detail. An explicit `--detail-filter` is
authoritative and selects only its requested severity rows. This presentation
rule does not change the typed result, status, streams, structured schema, or
the JSON detail ladder.

### Statuses and headlines

| Status                  | When                                                | Headline                                                                                                                                   | Exit | Stream |
| ----------------------- | --------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ | ---: | ------ |
| completed               | no error, no warning, complete coverage             | `No problems found.`                                                                                                                       |    0 | stdout |
| completed               | Info findings only                                  | `No problems found. <N> info findings were recorded.`                                                                                      |    0 | stdout |
| completed-with-warnings | warnings, no errors                                 | `No errors. <W> warnings and <I> info findings were recorded.` (omit the info clause when zero)                                            |    2 | stdout |
| completed-with-warnings | errors present                                      | `<E> errors, <W> warnings and <I> info findings.` (singular forms when 1; omit zero parts)                                                 |    2 | stdout |
| incomplete              | a category could not finish                         | `Doctor could not finish <K> checks.` (singular for 1), then known finding counts. If the count is unavailable, `Doctor could not finish.` |    3 | stdout |
| invalid-input           | operand or unknown flag                             | family `invalid-input`: `Cannot run doctor: <problem>.`                                                                                    |    4 | stderr |
| blocked                 | workspace missing, not a directory, unsafe boundary | `Cannot check this workspace: <reason>.`                                                                                                   |    5 | stderr |
| failed                  | unexpected error                                    | `Doctor stopped because of an unexpected error: <reason>.`                                                                                 |    1 | stderr |
| cancelled               | Ctrl+C                                              | `Doctor was cancelled.`                                                                                                                    |  130 | stderr |

With complete coverage, errors and warnings both produce
`completed-with-warnings`. Diagnostic errors don't mean Doctor failed.
An incomplete headline uses `1 check` for a single unfinished check.
It never says `No problems found.`

### Text by level

`minimal`, healthy:

```text
No problems found.
  6 checks complete. 21 links and 20 routes checked.
```

For warnings, errors or incomplete coverage, minimal text uses the same
finding rows. Info findings count even when hidden. If checks couldn't
finish, keep the coverage sentence.

### Finding hints

When minimal or standard detail hides Info findings, show
`To list the info findings: open-forge doctor --detail full`.
If the request used `--workspace`, include that workspace with the shared
quoting rules. Omit the option for an implicit workspace. An explicit
severity filter suppresses the hint and any automatic warning inclusion.

### Standard and full

Standard text shows only categories with listed findings. It counts Info
findings. The preview line in this saved example is historical. With no safe exact repair,
the [Next rules](#next-rules) give `open-forge repair` for this guided choice.

```text
1 error, 2 warnings and 3 info findings.
Workspace: D:/work/myrepo

Routes and Entries
  Error    .agents/skills/pdf/SKILL.md:1:1   Frontmatter is invalid
           The frontmatter block is not closed. Edit the file by hand.

Links
  Warning  .agents/loader.md:105:3           Broken link
           The linked file was not found: patterns/_patterns.md
           Possible target (not chosen): .agents/patterns/_patterns.md
           Choose it: open-forge repair
  Warning  .agents/maps/_maps.md:32:3        Broken link
           The linked file was not found: nowhere/_nope.md
           No possible target was found. Fix the link by hand.

  21 links valid, 3 external links not checked, 20 routes checked.
Next: open-forge repair --dry-run  (preview the 1 repair that is safe to apply)
```

`full` adds Info rows, the code after each title, `why this was suggested`
under each possible target, `Read from: <source>` per finding, the lane
sentence (`can be fixed automatically`, `needs a choice`) after the message,
and the lane counts sentence: `1 can be fixed automatically, 2 need a choice,
1 must be fixed by hand.`

`debug` adds each category's boundary and coverage on stderr.

### Transcript — completed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-completed). [Matching reviewed capture](../../../../../../../src/cli/tests/unit/OpenForge.Cli.Core.UnitTests/Commands/Doctor/Shared/Rendering/__snapshots__/Diagnosis/healthy.minimal/healthy.minimal.txt).

### Transcript — completed-with-warnings

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-completed-with-warnings). [Matching reviewed capture](../../../../../../../src/cli/tests/unit/OpenForge.Cli.Core.UnitTests/Commands/Doctor/Shared/Rendering/__snapshots__/Diagnosis/warnings-only.minimal/warnings-only.minimal.txt).

### Transcript — incomplete

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-incomplete). [Matching reviewed capture](../../../../../../../src/cli/tests/unit/OpenForge.Cli.Core.UnitTests/Commands/Doctor/Shared/Rendering/__snapshots__/Diagnosis/incomplete.minimal/incomplete.minimal.txt).

### Transcript — invalid-input

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-invalid-input). [Matching reviewed capture](../../../../../../../src/cli/tests/unit/OpenForge.Cli.Core.UnitTests/Commands/Doctor/Shared/Rendering/__snapshots__/Diagnosis/invalid-input.full/invalid-input.full.txt).

### Transcript — blocked

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-blocked). [Matching reviewed capture](../../../../../../../src/cli/tests/unit/OpenForge.Cli.Core.UnitTests/Commands/Doctor/Shared/Rendering/__snapshots__/Diagnosis/blocked-workspace.minimal/blocked-workspace.minimal.txt).

### Transcript — failed

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-failed).

### Transcript — cancelled

[Preserved interface example](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Presentation/Invariants/Fixtures/ContractTranscripts.md#doctor-cancelled).

## Structured Output

### JSON data by level

| Level    | Findings                                  | `data`                                                                                            |
| -------- | ----------------------------------------- | ------------------------------------------------------------------------------------------------- |
| minimal  | errors                                    | `{}`                                                                                              |
| standard | + warnings; `category`, `resolution`      | `{ categories: [ { name, coverage, counts: { errors, warnings, infos }, limitations: [...] } ] }` |
| full     | + infos; candidates, evidence, provenance | + `lanes: { safeExact, guidedChoice, targetedOperation, manualDecision, blockedRepair }`          |

The minimal warning rule applies only to text.

Counts at every level: `checks`, `checksComplete`, `errors`, `warnings`,
`infos`, `linksChecked`, `linksValid`, `externalLinksNotChecked`,
`imageLinks`, `routesChecked`, `frameworkFiles`, `extensionsInstalled`,
`librariesRegistered`.

## Semantic Results

### Next rules

If an incomplete result includes a Git timeout, use the
[retry instruction](#forgiving-maintenance). For invalid input, blocked,
failed or cancelled results, omit Next. Also omit it when there are no
warnings or errors.

Otherwise choose one action. Within each step, use domain, kind, path and
line order. Compare paths in ordinal order.

1. Handle blocked repairs, restoration limits or recovery findings with
   actions first. Use the first action or a manual review instruction.
2. For a guided choice that needs to keep rename identity, use its first action.
3. For a safe-exact finding, use `open-forge repair --automatic`.
4. For targeted Index findings, prefer the first copyable command.
   Otherwise use the first finding's instruction.
5. For another targeted operation, use its first action when available.
6. For a guided choice with a possible target, use `open-forge repair`.
7. For a manual decision or a broken link without a possible target, use its
   first action or a manual review instruction.

For manual review, name the path, then fall back to the identifier or
`the reported file`.

If no step applies, omit Next.

## Errors And Boundaries

### Findings catalogue

Severities are the contract's. Lanes decide the per-finding action phrase.
Family rows use the shared sentence with the subject filled in. Titles are the
current catalogue titles.

### Workspace

| Kind                                    | Severity | Lane            | Title                                 | Message                                                                                  | Action                                                                          |
| --------------------------------------- | -------- | --------------- | ------------------------------------- | ---------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------- |
| workspace.unavailable                   | error    | blocked-repair  | Workspace cannot be read              | `<path> does not exist or cannot be read.`                                               | none                                                                            |
| workspace.not-directory                 | error    | blocked-repair  | Workspace is not a directory          | `<path> is a file, not a directory.`                                                     | none                                                                            |
| workspace.agents-missing                | info     | informational   | The .agents folder is missing         | `<path> has no .agents folder. Open Forge is not installed here.`                        | `open-forge install --dry-run`                                                  |
| workspace.agents-inaccessible           | error    | blocked-repair  | The .agents folder cannot be read     | `.agents exists but cannot be read: <reason>.`                                           | none                                                                            |
| workspace.loader-missing                | error    | blocked-repair  | Loader is missing                     | `.agents/loader.md is missing.`                                                          | `open-forge update` when the record exists, else `open-forge install --dry-run` |
| workspace.loader-unreadable             | error    | blocked-repair  | Loader cannot be read                 | `.agents/loader.md cannot be read: <reason>.`                                            | none                                                                            |
| workspace.loader-malformed              | error    | blocked-repair  | Loader has invalid content            | `.agents/loader.md could not be understood: <reason>.`                                   | `open-forge update` (restore the shipped Loader)                                |
| workspace.entry-missing                 | warning  | manual-decision | Entrypoint is missing                 | `<folder> is routed but has no entrypoint file.`                                         | `open-forge route init <id>`                                                    |
| workspace.entry-ambiguous               | error    | blocked-repair  | Several entrypoints match             | `<folder> has more than one entrypoint file: <names>. Keep one.`                         | edit by hand                                                                    |
| workspace.entry-compatibility-collision | error    | blocked-repair  | Entrypoint names conflict             | `<folder> has both <_name.md> and <index.md>. Keep one.`                                 | edit by hand                                                                    |
| workspace.source-id-collision           | info     | informational   | Source IDs conflict                   | `The ID <id> is derived by more than one file: <paths>. Use exact paths, or rename one.` | none, because every path is clear                                               |
| workspace.path-invalid                  | error    | blocked-repair  | Path is invalid                       | `<path> is not a valid path for a <kind>.`                                               | edit by hand                                                                    |
| workspace.path-containment              | error    | blocked-repair  | Path is outside the workspace         | `<path> points outside the workspace.`                                                   | edit by hand                                                                    |
| workspace.physical-alias                | error    | blocked-repair  | Path identity is ambiguous            | `<path> and <other> resolve to the same file, so its identity is ambiguous.`             | edit by hand                                                                    |
| workspace.frontmatter-malformed         | warning  | manual-decision | Frontmatter is invalid                | `<what is wrong, from the parser, in plain words>` at `<path>:line:col`                  | edit by hand                                                                    |
| workspace.frontmatter-duplicate         | warning  | manual-decision | Frontmatter contains duplicate fields | `The key <key> appears more than once.`                                                  | edit by hand                                                                    |
| workspace.parse-incomplete              | info     | informational   | Source could not be read completely   | `<path> could not be parsed completely: <reason>. Its checks are incomplete.`            | none                                                                            |
| workspace.unsupported-source            | info     | informational   | Source type is unsupported            | `<path> is not a kind of file Open Forge checks.`                                        | none                                                                            |
| workspace.root-missing                  | warning  | manual-decision | Root route is missing                 | `The Loader lists <route> but <path> does not exist.`                                    | `open-forge route init <id>` or remove the entry                                |
| workspace.root-unreachable              | warning  | manual-decision | Root route cannot be reached          | `<route> is listed but cannot be reached from the Loader: <reason>.`                     | edit by hand                                                                    |
| workspace.detached                      | info     | informational   | Source is outside the loaded routes   | `<path> is not reachable from any route, so agents never load it.`                       | `open-forge index` when its parent is routed                                    |

Invalid or conflicting `applyTo` declarations use
`workspace.frontmatter-malformed`. See [metadata checks](behavior.md#routes-and-navigation)
for root and scoped declarations, native Skills and incomplete metadata.

### Recovery data

| Kind                            | Severity | Lane           | Title                                 | Message                                                                            | Action                         |
| ------------------------------- | -------- | -------------- | ------------------------------------- | ---------------------------------------------------------------------------------- | ------------------------------ |
| recovery.bundle-recognized      | info     | informational  | Recovery bundle is kept               | `A recovery bundle from an earlier command is kept at <path>.`                     | `open-forge cleanup`           |
| recovery.draft-recognized       | warning  | informational  | Incomplete recovery draft found       | `An unfinished recovery draft is at <path>. A command did not finish.`             | `open-forge cleanup --dry-run` |
| recovery.bundle-collision       | error    | blocked-repair | Recovery bundle is damaged            | `The recovery bundle at <path> is damaged: <reason>. It was left in place.`        | `open-forge cleanup --dry-run` |
| recovery.provenance-unavailable | error    | blocked-repair | Recovery origin could not be verified | `The recovery bundle at <path> cannot be verified, so cleanup will not delete it.` | none                           |

### Routes and Entries

| Kind                              | Severity | Lane               | Title                               | Message                                                                                                                                                                                                   | Action                                             |
| --------------------------------- | -------- | ------------------ | ----------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------- |
| route.entrypoint-missing          | warning  | manual-decision    | Route entrypoint is missing         | `<folder> is routed but has no entrypoint file.`                                                                                                                                                          | `open-forge route init <id>`                       |
| route.entrypoint-duplicate        | error    | blocked-repair     | Route has several entrypoints       | `<folder> has more than one entrypoint: <names>.`                                                                                                                                                         | edit by hand                                       |
| route.escape                      | error    | blocked-repair     | Route leaves its allowed boundary   | `The entry <text> in <path>:l:c points outside <folder>.`                                                                                                                                                 | edit by hand                                       |
| route.unreachable                 | warning  | manual-decision    | Route cannot be reached             | `<path> is routed but no parent lists it.`                                                                                                                                                                | `open-forge index`                                 |
| route.detached                    | warning  | manual-decision    | Source is outside the loaded routes | `<folder> looks like a route but no Loader entry or parent reaches it.`                                                                                                                                   | edit by hand                                       |
| route.metadata-required-missing   | warning  | manual-decision    | Required route metadata is missing  | `<path> has no <description \| tags> in its frontmatter.`                                                                                                                                                 | `open-forge route update <id> --description "..."` |
| route.metadata-tag-unusable       | info     | manual-decision    | Tag is left out                     | `<path> is listed without "<tag>", because <what a tag looks like>.`                                                                                                                                      | edit by hand                                       |
| route.title-invalid               | warning  | manual-decision    | Route title is invalid              | `<path> has no level-1 heading.`                                                                                                                                                                          | edit by hand                                       |
| route.axioms-invalid              | info     | manual-decision    | Route Axioms are invalid            | `<path> has no Axioms section, or its Axioms section is malformed.`                                                                                                                                       | edit by hand                                       |
| route.generated-region-stale      | warning  | targeted-operation | Entries section is stale            | `The Entries section of <path> does not match its routed files.`                                                                                                                                          | targeted Index advice below                        |
| route.generated-region-missing    | warning  | targeted-operation | Entries section is missing          | `<path> has no Entries section.`                                                                                                                                                                          | targeted Index advice below                        |
| route.generated-region-malformed  | error    | blocked-repair     | Entries section is malformed        | `The Entries section of <path> could not be read as a list.`, or for one line `<path> has a line under Entries that can't be read, so nothing in that list loads by itself. <reason> The line is: <line>` | edit by hand                                       |
| route.generated-region-misplaced  | warning  | manual-decision    | Entries section is not last         | `The Entries section of <path> is followed by another section.`                                                                                                                                           | edit by hand                                       |
| route.generated-region-duplicate  | error    | blocked-repair     | More than one Entries section       | `<path> has more than one Entries section.`                                                                                                                                                               | edit by hand                                       |
| route.generated-entry-missing     | warning  | targeted-operation | Entry is missing                    | `<path> does not list <child>.`                                                                                                                                                                           | targeted Index advice below                        |
| route.generated-entry-extra       | warning  | targeted-operation | Entry has no file                   | `<path> lists <child>, which does not exist.`                                                                                                                                                             | targeted Index advice below                        |
| route.generated-entry-order       | warning  | targeted-operation | Entries are out of order            | `The entries in <path> are not in the expected order.`                                                                                                                                                    | targeted Index advice below                        |
| route.generated-entry-path        | warning  | targeted-operation | Entry path is wrong                 | `The entry for <child> in <path> points to <wrong path>.`                                                                                                                                                 | targeted Index advice below                        |
| route.generated-entry-description | warning  | targeted-operation | Entry description is stale          | `The entry for <child> in <path> has an old description.`                                                                                                                                                 | targeted Index advice below                        |
| route.generated-entry-tags        | warning  | targeted-operation | Entry tags are stale                | `The entry for <child> in <path> has old tags.`                                                                                                                                                           | targeted Index advice below                        |
| route.overwrite-orphan            | warning  | manual-decision    | Overwrite has no base file          | `<name>.overwrite.md has no <name>.md beside it.`                                                                                                                                                         | edit by hand                                       |
| route.overwrite-independent-index | warning  | targeted-operation | Overwrite is listed independently   | `<path> lists <name>.overwrite.md as its own entry. Overwrite files are read with their base file.`                                                                                                       | targeted Index advice below                        |
| route.compatibility-conflict      | error    | blocked-repair     | Route names conflict                | `<folder> can be reached by two route names: <names>.`                                                                                                                                                    | edit by hand                                       |
| route.generated-entry-apply-to    | warning  | targeted-operation | Entry applies-to patterns are stale | `The entry for <child> in <path> has stale applies-to patterns.`                                                                                                                                          | targeted Index advice below                        |

### Links

| Kind                               | Severity | Lane            | Title                                    | Message                                                                                                                                                                                                                                                                                              | Action                                                      |
| ---------------------------------- | -------- | --------------- | ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- |
| reference.target-missing           | warning  | guided-choice   | Broken link                              | `The linked file was not found: <destination>.` then candidates or `No possible target was found.`                                                                                                                                                                                                   | `open-forge repair` when candidates exist; else fix by hand |
| reference.line-out-of-range        | warning  | manual-decision | Linked line range is out of range        | [wording](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Doctor/DoctorText.cs); [snapshot](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/References/__snapshots__/CodeLinkFragmentSnapshotTests/CodeFragments_True/doctor.json.full.txt) | fix by hand                                                 |
| reference.symbol-missing           | warning  | manual-decision | Linked symbol was not found              | [wording](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Doctor/DoctorText.cs); [snapshot](../../../../../../../src/cli/tests/integration/OpenForge.Cli.IntegrationTests/Commands/References/__snapshots__/CodeLinkFragmentSnapshotTests/CodeFragments_True/doctor.json.full.txt) | fix by hand                                                 |
| reference.fragment-missing         | warning  | guided-choice   | Linked heading was not found             | `<file> has no heading <#fragment>.` then candidates                                                                                                                                                                                                                                                 | `open-forge repair` or fix by hand                          |
| reference.fragment-unverified      | warning  | blocked-repair  | Linked heading could not be checked      | `<file> could not be parsed, so <#fragment> was not checked.`                                                                                                                                                                                                                                        | `open-forge doctor` after fixing the file                   |
| reference.destination-malformed    | warning  | manual-decision | Link destination is invalid              | `<destination> is not a link Open Forge can check.`                                                                                                                                                                                                                                                  | fix by hand                                                 |
| reference.destination-absolute     | warning  | manual-decision | Absolute local link is unsupported       | `<destination> is an absolute path. Use a relative path.`                                                                                                                                                                                                                                            | fix by hand                                                 |
| reference.destination-query        | warning  | manual-decision | Local link query is unsupported          | `<destination> has a query string, which local links do not support.`                                                                                                                                                                                                                                | fix by hand                                                 |
| reference.destination-encoding     | error    | blocked-repair  | Link encoding is unsupported             | `<destination> uses an encoding that cannot be resolved safely.`                                                                                                                                                                                                                                     | fix by hand                                                 |
| reference.target-outside-workspace | error    | blocked-repair  | Link leaves the workspace                | `<destination> points outside the workspace.`                                                                                                                                                                                                                                                        | fix by hand                                                 |
| reference.target-physical-escape   | error    | blocked-repair  | Link resolves outside the workspace      | `<destination> resolves outside the workspace through a link.`                                                                                                                                                                                                                                       | fix by hand                                                 |
| reference.target-alias             | error    | blocked-repair  | Link target identity is ambiguous        | `<destination> resolves to more than one file.`                                                                                                                                                                                                                                                      | fix by hand                                                 |
| reference.target-unreadable        | warning  | blocked-repair  | Link target cannot be read               | `<file> exists but cannot be read: <reason>.`                                                                                                                                                                                                                                                        | none                                                        |
| reference.target-unsupported       | info     | informational   | Link target type is unsupported          | `<destination> is a kind of file Open Forge does not check.`                                                                                                                                                                                                                                         | none                                                        |
| reference.file-skipped             | info     | informational   | File was skipped                         | `<file> could not be read, so its comment links were not checked.` or `<file> is larger than 5 MB, so its comment links were not checked.`                                                                                                                                                           | none                                                        |
| reference.same-target-path         | info     | safe-exact      | Equivalent link path is available        | `<destination> works but is not the canonical spelling: <canonical>.`                                                                                                                                                                                                                                | `open-forge repair --automatic`                             |
| reference.same-target-case         | info     | safe-exact      | Equivalent link letter case is available | `<destination> differs from the file's name only by letter case: <canonical>.`                                                                                                                                                                                                                       | `open-forge repair --automatic`                             |
| reference.same-target-encoding     | info     | safe-exact      | Equivalent link encoding is available    | `<destination> uses a different encoding than the canonical: <canonical>.`                                                                                                                                                                                                                           | `open-forge repair --automatic`                             |
| reference.same-target-fragment     | info     | safe-exact      | Equivalent heading link is available     | `<#fragment> matches the heading <#canonical> apart from spelling.`                                                                                                                                                                                                                                  | `open-forge repair --automatic`                             |

Counts on this category: `linksChecked`, `linksValid`,
`externalLinksNotChecked`, `imageLinks`.

### Framework files

| Kind                                     | Severity | Lane                                                     | Title                                        | Message                                                                                                | Action                             |
| ---------------------------------------- | -------- | -------------------------------------------------------- | -------------------------------------------- | ------------------------------------------------------------------------------------------------------ | ---------------------------------- |
| framework.install-absent                 | info     | informational                                            | Framework is not installed                   | `Open Forge is not installed in this workspace.`                                                       | `open-forge install --dry-run`     |
| framework.ownership-observation          | info     | informational                                            | No ownership record                          | family `ownership-observation` (`Framework files`)                                                     | none                               |
| framework.managed-missing                | warning  | targeted-operation                                       | Framework file is missing                    | `<path> is missing. It was installed by the Framework.`                                                | `open-forge update`                |
| framework.managed-changed                | warning  | targeted-operation                                       | Framework file changed                       | `<path> changed since it was installed.`                                                               | `open-forge update`                |
| framework.lifecycle-evidence-unavailable | warning  | manual-decision for the record, otherwise blocked-repair | Ownership record cannot be read              | `.agents/open-forge.lock.json could not be read: <reason>.`                                            | Restore the record, or none        |
| framework.bridge-boundary                | error    | blocked-repair                                           | Open Forge section in AGENTS.md needs review | `The Open Forge section in <AGENTS.md \                                                                | CLAUDE.md> is missing or changed.` |
| framework.root-region-boundary           | error    | blocked-repair                                           | Open Forge section boundary is unclear       | `The Open Forge section in <file> has no clear start or end.`                                          | edit by hand                       |
| framework.ownership-conflict             | warning  | manual-decision                                          | Framework file ownership conflicts           | `<path> is claimed by the Framework and by <other>.`                                                   | fix by hand                        |
| framework.partial-lifecycle              | warning  | blocked-repair                                           | Framework files do not all match this CLI    | `Some Framework files match the version in this CLI and others do not.`                                | `open-forge update`                |
| framework.partial-recovery               | error    | blocked-repair                                           | Framework recovery is incomplete             | `The recovery bundle at <path> was partly applied: some files match the old content and some the new.` | `open-forge doctor --detail full`  |
| framework.distributed-payload-defect     | error    | manual-decision                                          | Bundled Framework is invalid                 | family `payload-invalid`                                                                               | reinstall the CLI                  |

### Extensions

| Kind                              | Severity | Lane               | Title                                           | Message                                                                                                           | Action                                      |
| --------------------------------- | -------- | ------------------ | ----------------------------------------------- | ----------------------------------------------------------------------------------------------------------------- | ------------------------------------------- |
| extension.ownership-observation   | info     | informational      | No ownership record                             | family `ownership-observation` (`installed Extensions`)                                                           | none                                        |
| extension.manifest-missing        | warning  | manual-decision    | Extension manifest is missing                   | `The package at <path> has no extension.json.`                                                                    | fix by hand                                 |
| extension.manifest-malformed      | error    | blocked-repair     | Extension manifest is invalid                   | `<path>/extension.json could not be read: <reason>. Expected keys: id, name, description, version, dependencies.` | fix by hand                                 |
| extension.duplicate-id            | error    | blocked-repair     | Extension ID is duplicated                      | `Two packages in <source> have the ID <id>.`                                                                      | fix by hand                                 |
| extension.unknown-id              | warning  | manual-decision    | Extension ID is unknown                         | `The ownership record names <id>, which is not in the bundled Extensions or the recorded source.`                 | `open-forge extension list`                 |
| extension.version-invalid         | warning  | manual-decision    | Extension version is invalid                    | `<id> has an invalid version: <value>.`                                                                           | fix by hand                                 |
| extension.managed-missing         | warning  | targeted-operation | Extension file is missing                       | `<path> is missing. It was installed by <id>.`                                                                    | `open-forge extension update <id>`          |
| extension.managed-changed         | warning  | targeted-operation | Extension file changed                          | `<path> changed since it was installed by <id>.`                                                                  | `open-forge extension update <id>`          |
| extension.dependency-missing      | warning  | manual-decision    | Required Extension dependency is missing        | `<id> requires <dependency>, which is not installed.`                                                             | `open-forge extension install <dependency>` |
| extension.dependency-cycle        | error    | blocked-repair     | Extension dependencies form a cycle             | `<a> requires <b>, which requires <a>.`                                                                           | fix by hand                                 |
| extension.dependency-incompatible | warning  | manual-decision    | Extension dependency version is incompatible    | `<id> requires <dependency> <range>, but <version> is installed.`                                                 | fix by hand                                 |
| extension.source-unavailable      | info     | informational      | Extension source cannot be read                 | `The source of <id>, <path>, cannot be read, so its files were not compared.`                                     | none                                        |
| extension.catalogue-unavailable   | error    | blocked-repair     | Package folder cannot be read                   | `The package folder <path> cannot be read.`                                                                       | none                                        |
| extension.partial-lifecycle       | warning  | blocked-repair     | Extension files do not all match their packages | `Some installed Extension files match their packages and others do not.`                                          | `open-forge extension update --all`         |
| extension.ownership-collision     | warning  | manual-decision    | Extension file ownership conflicts              | `<path> is claimed by <id> and by <other>.`                                                                       | fix by hand                                 |
| extension.bridge-registration     | warning  | manual-decision    | Extension entry is missing from its parent      | `<parent> does not list <path>, which <id> installed.`                                                            | `open-forge index`                          |

### Libraries (reported under Workspace)

| Kind                                | Severity | Lane            | Title                                     | Message                                                                    | Action                            |
| ----------------------------------- | -------- | --------------- | ----------------------------------------- | -------------------------------------------------------------------------- | --------------------------------- |
| library.ownership-observation       | info     | informational   | No ownership record                       | family `ownership-observation` (`Libraries`)                               | none                              |
| library.source-root-invalid         | error    | blocked-repair  | Library source folder is invalid          | `The source folder of <id>, <path>, is not a folder inside the workspace.` | `open-forge library inspect <id>` |
| library.source-root-aliased         | error    | blocked-repair  | Library source root has an ambiguous path | `The source folder of <id>, <path>, resolves to an ambiguous location.`    | none                              |
| library.inventory-incomplete        | warning  | informational   | Library source scan is incomplete         | `The source folder of <id> could not be scanned completely: <reason>.`     | `open-forge library inspect <id>` |
| library.projection-missing          | warning  | manual-decision | Registered Library link is missing        | `<path>, a link of <id>, is missing.`                                      | `open-forge library sync <id>`    |
| library.projection-dangling         | error    | blocked-repair  | Library link target is missing            | `<path> links to <target>, which does not exist.`                          | `open-forge library inspect <id>` |
| library.projection-retargeted       | error    | blocked-repair  | Library link target changed               | `<path> no longer links to <expected>; it links to <actual>.`              | `open-forge library inspect <id>` |
| library.path-collision              | warning  | manual-decision | Library destination is occupied           | `<path> is used by <id> and by <other>.`                                   | fix by hand                       |
| library.link-capability-unsupported | error    | blocked-repair  | Required Library links are unsupported    | `This system cannot create the file links the <id> Library needs.`         | none                              |
| library.extension-collision         | warning  | manual-decision | Library and Extension paths conflict      | `<path> is claimed by the <id> Library and the <id> Extension.`            | fix by hand                       |
| library.recovery-safe-exact         | info     | safe-exact      | Verified Library recovery is available    | `A verified recovery step for <id> can restore <path>.`                    | `open-forge repair --automatic`   |

## Scenarios

### Catalogue situations

Fixtures only: `healthy`, `info-only` (no ownership record),
`warnings-only` (two broken links, one with candidates), `error-and-warnings`
(malformed frontmatter plus links), `incomplete` (Extension source
unreadable), `blocked-workspace`, `invalid-input`, `changed-extension-file`,
`stale-entries`, `library-drift`, `recovery-bundle`. Each at all four levels,
text and JSON.

### Open maintainer questions

Current native output uses `To list the warnings: open-forge doctor --detail standard` and `To list the info findings`. The catalogue's shorter hint is different. The renderer emits a manual-action sentence once when its reason repeats that sentence. The `error-and-warnings` situation currently has no error finding and reports `No errors. 3 warnings and 3 info findings were recorded.` The hint wording and situation-definition questions remain unresolved. **Maintainer decision/clarification remains open.**

## Limits

Doctor doesn't report a health score or percentage. It never edits authored
prose, labels, route topology, metadata, overwrites or lifecycle state.
It doesn't fetch or validate external URLs. If local checks are complete,
unchecked external URLs alone don't reduce coverage.

This Interface Contract is not execution proof.

## Public Verification

Conformance evidence must cover:

- The exact operand-free grammar, rejection of doctor-specific flags and aliases,
  all six shared global flags, terminal help and version, and shared repetition
  and composition rules.
- Exact current-directory and `--workspace` selection without parent, Git-root,
  package-root, or marker discovery.
- The six fixed domains in order, with every domain retained when a dependency is
  incomplete or blocked.
- Complete, incomplete, and blocked coverage independently of finding health.
- Fresh Extension installation and successful Index generation do not produce
  Framework drift solely because the recorded generated fingerprint predates
  current Entries. Real authored drift, stale navigation, ambiguous Entries headings,
  missing targets and unavailable source evidence remain diagnosed.
- A fresh Framework installation with a trusted empty Extension section has
  complete coverage and no false error. Installed embedded packages retain their
  recorded source identity without being treated as filesystem paths.
- Ordinary Markdown leaves do not require generated regions; missing or malformed
  regions on the Loader and recognized entrypoints remain diagnosable.
- Independent severity and resolution, stable kinds, typed subjects, evidence,
  provenance, candidates, proposals, and typed next actions.
- Every workspace and entry kind, including Loader, entrypoint, compatibility,
  identity, path, metadata, parsing, root, and detached boundaries.
- The finite Workspace Library subcatalogue. Test a readable record with zero
  Libraries and complete coverage without a finding. Test an absent,
  malformed or unavailable ownership record with an informational finding.
  Also test invalid or aliased source roots and primary content boundaries,
  incomplete inventories, missing, dangling and retargeted projections, path collisions,
  confirmed lack of link support, Library and Extension collisions and the
  safe-exact typed residual lane.
- The four recovery kinds for verified finals, incomplete drafts, final-name
  collisions, and unavailable provenance, with exact paths and no live-target or
  activity inference.
- Semantic representative payload validation with exact declared
  lengths and hashes, bounded buffers and memory independent of entry size, and
  no extraction, disclosure, retention, or materialization.
- Every route, metadata, overwrite, generated-region, generated-entry, and
  compatibility kind.
- The [`applyTo` checks](#workspace), including invalid or conflicting declarations
  on recognized native Skills and on sources missing required ordinary metadata.
  Diagnosis doesn't depend on current file matches. Include a valid pattern that matches no
  current file. Stale generated `applyTo` suffixes use
  `route.generated-entry-apply-to`, separate from tag drift.
- Every local-reference kind, including valid and missing targets, fragments,
  malformed and unsafe destinations, images, external unchecked facts, cycles,
  repeats, exact same-target corrections, bounded candidate evidence, and zero,
  one, or several candidates.
- Every Framework and Extension lifecycle kind without allowing general Repair
  to mutate those domains, including unified-document section isolation,
  absent/trusted/untrusted/incomplete/blocked states, ownership facts,
  and source-unavailable installed facts.
- Minimal, standard, JSON, and debug projections from one typed result, with no
  health score or percentage and no prompts.
- `completed`, `completed-with-warnings`, `incomplete`, `invalid-input`, `blocked`, `failed`, and
  `cancelled` meanings, including informational findings that do not create
  `completed-with-warnings`.
- Read-only, stateless, repeatable behavior with no plan, recovery-bundle,
  temporary, lifecycle, or public-command effect.
- The existing three public Doctor EndToEnd journeys remain unchanged; Library
  findings are covered within the existing six-domain result.

## Related Current Sources

- [Doctor Command Contract Set](_doctor.md)
- [Repair Interface Contract](../repair/interface.md)
- [Repair Behavior Contract](../repair/behavior.md)
- [CLI Command Contract Set — Interface Contract](../../command-contract-set.md#interface-contract)
- [Global CLI Flags Interface Contract](../shared/global-flags/interface.md)
- [Shared CLI Operation Contract](../../shared-operation-contract.md)

## Executable Wording References

CLI help syntax: [`doctor.help.syntax`](../../../../../../../src/cli/output-text/OpenForge.Cli.OutputText/Doctor/DoctorText.cs).

<!-- @OpenForgeTextRef doctor.help.syntax -->

## Targeted generated-navigation advice

A missing generated entry names its expected destination, never the diagnostic
sentinel `absent`. The actual/expected evidence still records absence faithfully.
Generated-region, generated-entry and independent-overwrite findings identify
the catalogue containing the incorrect Entries and target that catalogue with
`open-forge index <path>`. They do not append a contradictory default Index
suggestion. This works for an explicitly selectable detached Skill catalogue
without making that catalogue part of default rooted traversal.

For a workspace-relative path using only ASCII letters, digits, slash, period,
underscore, hyphen and ordinary spaces, the advice is a copyable command. Quote
the entire argument with double quotes when it contains spaces. For a path
beginning with hyphen or containing another character, show this sentence:
`Run open-forge index with <path> as its source argument, using your shell's quoting rules.`
Keep the exact path. This fallback does not reject, rename or stop supporting it.

The command explanation is `Refresh the generated Entries in this catalogue.`
Finding kinds, resolution lanes, status, exits, JSON shape and read-only
effects are unchanged. Other findings keep their existing fallback behavior.

## Recovery Stores

At `full` and `debug`, `data.recoveryStores` lists the [recovery stores](../../shared-operation-contract.md#reading-both-recovery-stores). Existing diagnosis fields remain. Producer-specific target comparison keeps its existing scope. Text reports candidate findings and warnings for unavailable stores. It does not print a separate inventory row for every readable store.
