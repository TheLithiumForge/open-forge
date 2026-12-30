using System.Globalization;

namespace OpenForge.Cli.OutputText.Install;

internal static class InstallText
{
    internal static string MessageOpenForgeIsAlreadyInstalledAndCurrentNothingToDo()
        => "Open Forge is already installed and current. Nothing to do.";

    internal static string MessageInstallWasCancelledNothingWasChanged()
        => "Install was cancelled. Nothing was changed.";

    internal static string MessageCreatedAgentsMdAndClaudeMdWithAnOpenForgeSection()
        => "Created AGENTS.md and CLAUDE.md with an Open Forge section.";

    internal static string MessageWouldCreateAgentsMdAndClaudeMdWithAnOpenForgeSection()
        => "Would create AGENTS.md and CLAUDE.md with an Open Forge section.";

    internal static string LabelCreatedWithAnOpenForgeSection()
        => "created with an Open Forge section";

    internal static string LabelWouldBeCreatedWithAnOpenForgeSection()
        => "would be created with an Open Forge section";

    internal static string MessageNothingThatAlreadyExistsWouldBeChanged()
        => "Nothing that already exists would be changed.";

    internal static string MessagePreviewReplacingTheOccupiedFrameworkTargets()
        => "Preview replacing the occupied Framework targets.";

    internal static string MessageUpdateTheExistingManagedFrameworkStateFromAFreshPlan()
        => "Update the existing managed Framework state from a fresh plan.";

    internal static string MessageRerunTheSameInstallRequestWithExplicitAutomaticMode()
        => "Rerun the same Install request with explicit automatic mode.";

    internal static string MessageReviewAndRemoveTheReportedRecoveryArtifactAfterConfirmingTheVerifiedInstallResult()
        => "Review and remove the reported recovery artifact after confirming the verified Install result.";

    internal static string MessageRerunTheSameInstallRequest()
        => "Rerun the same Install request.";

    internal static string MessageInspectTheReportedInstallBoundaryBeforeRerunningIt()
        => "Inspect the reported Install boundary before rerunning it.";

    internal static string MessageCorrectTheNamedInstallInputThenRerunTheRequest()
        => "Correct the named Install input, then rerun the request.";

    internal static string LabelRequiredFactsAreUnavailable()
        => "required facts are unavailable";

    internal static string LabelTheWorkspaceIsUnsafe()
        => "the workspace is unsafe";

    internal static string HelpSyntax()
        => "open-forge install [options]";

    internal static string HelpEstablishment()
        => "Install adds selected bundled defaults. An unattended first Install uses Full Core and keeps existing omissions. An identical managed installation needs no changes. Explicit configuration can restore missing selected defaults and keeps existing content. Use open-forge update to update other changed managed files.";

    internal static string HelpWritePolicy()
        => "--force may replace one eligible existing item during initial installation. It never updates or adopts managed state. --automatic suppresses confirmation without adding force. --dry-run previews the same complete checked plan and writes nothing. Repeating the command makes no further changes.";

    internal static string HelpConfirmation()
        => "First interactive Install offers a setup preset. --configure offers the current setup choices. A writing plan asks for confirmation once after selection and checks. Dry-run, unchanged installations, --automatic, JSON, and redirected requests never prompt. Redirected text requests that would write require --automatic.";

    internal static string HelpExamples()
        => "open-forge install --preset minimal --dry-run\nopen-forge install --preset essentials --dry-run\nopen-forge install --main-root docs/context --automatic";

    internal static string HelpContextFolderHeading() => "Context folder";

    internal static string HelpContextFolder(string defaultRoot, string controls)
        => $"Choose --main-root <folder> at first installation, or answer the wizard before route choices. The default is {defaultRoot}. The folder can already hold files. On first install, Open Forge saves your own loader.md in loader.overwrite.md beside the new loader. Settings and Skills stay in {controls}. Preview, JSON, automatic and redirected runs never ask. An omitted or unchanged value keeps ordinary Install behavior. A different root on an established installation is refused, including with --configure. A fresh interactive Install then offers to register one existing folder of your own docs as an outside route. Press Enter to skip it.";

    internal static string HelpNotes()
        => "Ordinary Install delivers only the Framework files bundled in the running CLI. With a form change, --configure also converts eligible owned Extension files from their recorded sources. Install does not choose another workspace, download content, change Git, repair markers, update changed managed files, or roll back target effects.";

    internal static string LabelSectionsAdded()
        => "sections added";

    internal static string MessageListedInAgentsOpenForgeLockJson()
        => "(listed in .agents/open-forge.lock.json).";

    internal static string MessagePlusAgentsMdAndClaudeMd()
        => ", plus AGENTS.md and CLAUDE.md.";

    internal static string LabelWouldBeCreated()
        => "would be created";

    internal static string LabelWouldAppendTheOpenForgeSection()
        => "would append the Open Forge section";

    internal static string TitleOpenForgeSectionAdded()
        => "Open Forge section added";

    internal static string LabelCreatedRecordsTheFilesAbove()
        => "created; records the files above";

    internal static string LabelOwnershipReceiptCreated()
        => "created as the ownership receipt";

    internal static string MigrationActionLabel(string action)
        => action switch
        {
            "metadata-completed" => "metadata updated",
            "entrypoint-created" => "entrypoint created",
            "entries-section-added" => "Entries section added",
            "navigation-updated" => "navigation updated",
            "content-preserved" => "content preserved",
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "The Install migration action is not defined."),
        };

    internal static string FormatMigrationActions(IEnumerable<string> actions)
    {
        ArgumentNullException.ThrowIfNull(actions);
        var values = actions
            .Select(action => action ?? throw new ArgumentException(
                "Install migration action labels cannot contain null members.",
                nameof(actions)))
            .ToArray();
        if (values.Length == 0)
        {
            throw new ArgumentException("An Install migration row must contain an action.", nameof(actions));
        }

        return string.Join(", ", values);
    }

    internal static string FormatMigrationRow(string outcome, string actions)
        => outcome switch
        {
            "planned" => $"Planned migration: {actions}",
            "applied" => $"Migrated: {actions}",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The Install migration outcome is not defined."),
        };

    internal static string FormatMigrationSummary(string outcome, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);
        var countText = count.ToString(CultureInfo.InvariantCulture);
        var source = count == 1 ? "source" : "sources";
        return outcome switch
        {
            "planned" => $"Planned migration for {countText} {source}.",
            "applied" => $"Migrated {countText} {source}.",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The Install migration outcome is not defined."),
        };
    }

    internal static string MessageCount1FileWasCreated()
        => "1 file was created.";

    internal static string MessageCount1DirectoryWasCreated()
        => "1 directory was created.";

    internal static string MessageCount1FileAnd1DirectoryWereCreated()
        => "1 file and 1 directory were created.";

    internal static string LabelSection()
        => "section";

    internal static string MessageNoOwnershipRecordChangeWasRequested()
        => "No ownership record change was requested.";

    internal static string MessageTheExistingOwnershipRecordWasPreserved()
        => "The existing ownership record was preserved.";

    internal static string MessageTheExistingOwnershipRecordWasPreservedBecauseTheInstallationIsCurrent()
        => "The existing ownership record was preserved because the installation is current.";

    internal static string MessageTheOwnershipRecordIsPlannedForPublication()
        => "The ownership record is planned for publication.";

    internal static string MessageOwnershipRecordPublicationDidNotStart()
        => "Ownership record publication did not start.";

    internal static string MessageTheOwnershipRecordWasPublishedAndVerified()
        => "The ownership record was published and verified.";

    internal static string MessageOwnershipRecordPublicationFailedVerification()
        => "Ownership record publication failed verification.";

    internal static string MessageTheFinalStateOfOwnershipRecordPublicationIsUnknown()
        => "The final state of ownership record publication is unknown.";

    internal static string MessageTheRecoveryBundleStateIsUnavailable()
        => "The recovery bundle state is unavailable.";

    internal static string TitleFrameworkFilesHaveChanged()
        => "Framework files have changed";

    internal static string TitleOwnershipRecordIsInvalid()
        => "Ownership record is invalid";

    internal static string TitleRecoveryDataBlocksInstallation()
        => "Recovery data blocks installation";

    internal static string TitleInstallationProjectionIsUnavailable()
        => "Installation projection is unavailable";

    internal static string TitleInstallFailed()
        => "Install failed";

    internal static string TitleInstallWasCancelled()
        => "Install was cancelled";

    internal static string MessageOpenForgeUpdateReconcileAnExistingManagedFrameworkInstallationOpenForgeDoctorInspectBlockedOrUnavailableLifecycleRetainedRecoveryArtifactAfterReview()
        => "open-forge update — reconcile an existing managed Framework installation.\n  open-forge doctor — inspect blocked or unavailable lifecycle and safety facts.\n  open-forge cleanup — remove a reported retained recovery artifact after review.";

    internal static string LabelDirectories()
        => "directories";

    internal static string LabelSections()
        => "sections";

    internal static string TitleInstall()
        => "Install";

    internal static string LabelInstall()
        => "install";

    internal static string HelpBehavior()
        => "Install adds selected bundled defaults and Open Forge sections to AGENTS.md and CLAUDE.md, preserving your other instructions.\nThe wizard starts with Minimal. Unattended Install and dry run use Full Core unless you name a preset. Fresh unattended metadata is root unless settings declare a preference.\nOmissions stay omitted. --configure offers current setup choices, keeps existing content, and can restore missing selected defaults. Identical installations need no writes.\n--dry-run shows every planned existing-file change without writes. Writing plans ask once after selection and checks unless --automatic. Preview, no-op, automatic, JSON, and redirected requests never prompt. JSON or redirected writes require --automatic, which adds no force.\nSave a Git copy or backup first. Successful installs keep no undo bundle. Use update for other changed managed files.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("status", "Check installation and context."),
            ("context", "Read agent instructions and context."),
            ("update --help", "Update managed Framework files."),
            ("doctor", "Diagnose workspace problems."),
            ("cleanup --dry-run", "Preview recovery-data cleanup."),
        ];

    internal static string HelpForceBoundaryDetails()
        => "--force may replace only the exact eligible existing item at a current Framework installation path before management is established. Checks must exclude trusted owners or competing managers, route or source collisions, ambiguous markers or containment, and unsafe recovery. Force cannot update managed files, widen adoption, repair malformed Entries or markers, delete retired content, or change other paths. Identity, ownership, expected-state, bundle, verification, and recovery checks still apply. Previous content is not adopted as ownership history.";

    internal static string HelpCustomRoutesDetails()
        => "Repeat --route <id>=<add|remove|git-ignore>. IDs: directives, guidance, maps, patterns, skills, templates, memory/working, memory/emerging, memory/crystallized, memory/archived. Remove keeps existing files and routes. Add + Git-ignore shares the entrypoint, ignores route contents, and omits private child Entries. Tracked files stay tracked.";

    internal static string HelpConversionAndBoundariesDetails()
        => "A form change with --configure also converts eligible owned Extension files from their recorded sources. Ordinary Install uses only the Framework bundled in this CLI. It does not choose another workspace, download content, change Git, repair markers, update other changed managed files, or roll back target effects.";
}
