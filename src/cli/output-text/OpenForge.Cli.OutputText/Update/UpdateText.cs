using System.Globalization;

namespace OpenForge.Cli.OutputText.Update;

internal static class UpdateText
{
    internal static string ChangedSourceFiles(int count, bool preview)
        => string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"{(preview ? "Would change" : "Changed")} {count} source {(count == 1 ? "file" : "files")}.");

    internal static string PreviousContentInBundle(string path)
        => $"Previous content is in the recovery bundle at {path}.";

    internal static string PreviousContentWillBeKept()
        => "Previous content will be kept in a recovery bundle.";

    internal static string MetadataCompleted(bool preview)
        => preview ? "metadata would be completed, your content would be kept" : "metadata completed, your content was kept";

    internal static string LocalEntrypointCreated(bool preview)
        => preview ? "local entrypoint would be created" : "local entrypoint created";

    internal static string ContentKept(bool preview)
        => preview ? "your content would be kept" : "your content was kept";
    internal static string MessageTheFrameworkIsUpToDateNothingToDo()
        => "The Framework is up to date. Nothing to do.";

    internal static string MessageUpdateWasCancelledNothingWasChanged()
        => "Update was cancelled. Nothing was changed.";

    internal static string MessageNoOwnershipRecordExistsSoUpdateCannotTellWhichFilesItManagesNothingWasChanged()
        => "No ownership record exists, so update cannot tell which files it manages. Nothing was changed.";

    internal static string MessageNoOwnershipRecordExistsAgentsOpenForgeLockJsonIsMissingSoUpdateCannotTellWhichFilesItManages()
        => "No ownership record exists (.agents/open-forge.lock.json is missing), so update cannot tell which files it manages.";

    internal static string MessageTheOwnershipRecordNamesFilesThatCannotBeInterpretedSoNothingWasChanged()
        => "The ownership record names files that cannot be interpreted, so nothing was changed.";

    internal static string LabelNewContentInThisRelease()
        => "new content in this release";

    internal static string LabelYouHadChangedItAndThisReleaseChangesIt()
        => "you had changed it and this release changes it";

    internal static string LabelNewInThisRelease()
        => "new in this release";

    internal static string LabelNoLongerPartOfThisRelease()
        => "no longer part of this release";

    internal static string LabelYouHaveChangedItARecoveryBundleIsWrittenFirst()
        => "you have changed it; a recovery bundle is written first";

    internal static string LabelKeptNoLongerPartOfThisRelease()
        => "kept; no longer part of this release";

    internal static string MessageCorrectTheNamedUpdateInputThenRerunTheRequest()
        => "Correct the named Update input, then rerun the request.";

    internal static string MessageRerunTheSameUpdateRequestWithExplicitAutomaticMode()
        => "Rerun the same Update request with explicit automatic mode.";

    internal static string MessagePreviewDeletingTheRetainedFilesBeforeApplyingThePrune()
        => "Preview deleting the retained files before applying the prune.";

    internal static string MessageReviewAndRemoveTheReportedRecoveryArtifactAfterConfirmingTheVerifiedUpdateResult()
        => "Review and remove the reported recovery artifact after confirming the verified Update result.";

    internal static string MessageInspectTheBlockedUnavailableOrIncompleteUpdateFactsBeforeRerunning()
        => "Inspect the blocked, unavailable, or incomplete Update facts before rerunning.";

    internal static string MessageRerunTheSameUpdateRequest()
        => "Rerun the same Update request.";

    internal static string LabelRequiredInformationWasUnavailable()
        => "required information was unavailable";

    internal static string LabelTheInputWasInvalid()
        => "the input was invalid";

    internal static string LabelTheWorkspaceIsBlocked()
        => "the workspace is blocked";

    internal static string TitleWorkspaceUnavailable()
        => "Workspace unavailable";

    internal static string TitleWorkspaceUnsafe()
        => "Workspace unsafe";

    internal static string TitleFrameworkUnavailable()
        => "Framework unavailable";

    internal static string TitleFrameworkInvalid()
        => "Framework invalid";

    internal static string TitleOwnershipRecordMissing()
        => "Ownership record missing";

    internal static string TitleOwnershipRecordUnavailable()
        => "Ownership record unavailable";

    internal static string TitleOwnershipRecordBlocked()
        => "Ownership record blocked";

    internal static string TitleOwnershipRecordObserved()
        => "Ownership record observed";

    internal static string TitleTargetUnavailable()
        => "Target unavailable";

    internal static string TitleTargetUnsafe()
        => "Target unsafe";

    internal static string TitleSourceProvenanceInvalid()
        => "Source provenance invalid";

    internal static string TitleFingerprintUnavailable()
        => "Fingerprint unavailable";

    internal static string TitleRetiredContentKept()
        => "Retired content kept";

    internal static string TitleRetirementBlocked()
        => "Retirement blocked";

    internal static string TitleEntriesProjectionUnavailable()
        => "Entries projection unavailable";

    internal static string TitleEntriesSectionUnsafe()
        => "Entries section unsafe";

    internal static string TitlePlanBlocked()
        => "Plan blocked";

    internal static string TitleRecoveryConflict()
        => "Recovery conflict";

    internal static string TitleRecoveryUnavailable()
        => "Recovery unavailable";

    internal static string TitleRecoveryArtifactRetained()
        => "Recovery artifact retained";

    internal static string TitleUpdateFailed()
        => "Update failed";

    internal static string TitleUpdateCancelled()
        => "Update cancelled";

    internal static string LabelRestored()
        => "restored";

    internal static string Deleted(bool preview)
        => preview ? "would be deleted" : Shared.SharedText.LabelDeleted();

    internal static string Restored(bool preview)
        => preview ? "would be restored" : LabelRestored();

    internal static string CreatedWithSection(bool preview)
        => preview ? "would be created with an Open Forge section" : "created with an Open Forge section";

    internal static string LabelMigrationMetadataCompleted()
        => "metadata updated";

    internal static string LabelMigrationEntrypointCreated()
        => "local entrypoint created";

    internal static string LabelMigrationEntriesSectionAdded()
        => "Entries section added";

    internal static string LabelMigrationNavigationUpdated()
        => "navigation updated";

    internal static string LabelMigrationContentPreserved()
        => "content preserved";

    internal static string FormatMigrationActions(IEnumerable<string> actions)
        => string.Join(", ", actions.Select(MigrationActionLabel));

    internal static string FormatMigrationRow(bool applied, string actions)
        => applied
            ? $"Migrated: {actions}"
            : $"Planned migration: {actions}";

    internal static string FormatMigrationSummary(bool applied, int count)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(count);

        if (applied && count == 1)
        {
            return "Migrated 1 source.";
        }

        if (applied)
        {
            return string.Create(CultureInfo.InvariantCulture, $"Migrated {count} sources.");
        }

        if (count == 1)
        {
            return "Planned migration for 1 source.";
        }

        return string.Create(CultureInfo.InvariantCulture, $"Planned migrations for {count} sources.");
    }

    internal static string FormatMigrationHeadline(int appliedCount, int plannedCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(appliedCount);
        ArgumentOutOfRangeException.ThrowIfNegative(plannedCount);
        if (appliedCount == 0 && plannedCount == 0)
        {
            throw new ArgumentOutOfRangeException(nameof(appliedCount));
        }

        if (appliedCount > 0 && plannedCount > 0)
        {
            return $"{FormatMigrationSummary(true, appliedCount)} {FormatMigrationSummary(false, plannedCount)}";
        }

        if (appliedCount > 0)
        {
            return FormatMigrationSummary(true, appliedCount);
        }

        return FormatMigrationSummary(false, plannedCount);
    }

    private static string MigrationActionLabel(string action)
        => action switch
        {
            "metadata-completed" => LabelMigrationMetadataCompleted(),
            "entrypoint-created" => LabelMigrationEntrypointCreated(),
            "entries-section-added" => LabelMigrationEntriesSectionAdded(),
            "navigation-updated" => LabelMigrationNavigationUpdated(),
            "content-preserved" => LabelMigrationContentPreserved(),
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "The Update migration action is not defined."),
        };

    internal static string TitleUpdate()
        => "Update";

    internal static string HelpSyntax()
        => "open-forge update [options]";

    internal static string HelpAuthority()
        => "Ordinary Update replaces changed or restores missing eligible current managed content. --prune may delete eligible retired managed content. The recovery bundle retains previous bytes. --automatic skips confirmation.";

    internal static string HelpExamples()
        => "open-forge update --dry-run\nopen-forge update\nopen-forge update --prune --dry-run";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("install --help", "Install or configure the Framework."),
            ("doctor", "Diagnose workspace problems."),
            ("cleanup --dry-run", "Preview recovery-data cleanup."),
        ];

    internal static string HelpNotes()
        => "Update requires complete Framework management and uses the bundled files in the running CLI. It can adopt compatible missing metadata or required entrypoints in selected standard local routes. It does not establish absent or unknown Framework management, claim whole-file ownership of adopted files, fetch content, manipulate Git, or remove recovery artifacts owned by Cleanup.";

    internal static string HelpBehavior()
        => "Matching content needs no writes. Changed or missing eligible managed content is updated or restored.\n--dry-run shows the checked plan and writes nothing.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic.\n--automatic adds no force or prune permission. Previous bytes are kept in the recovery bundle.";
    internal static string HelpAuthorityDetails()
        => "Interactive confirmation happens once after checks. JSON and redirected requests never prompt.";

    internal static string HelpManagementBoundaryDetails()
        => "Update requires complete Framework management and uses this CLI's bundled version. It may adopt compatible missing metadata or required entrypoints in selected standard local routes, without claiming whole-file ownership of adopted files. It cannot establish absent or unknown management, fetch content, change Git, or delete recovery artifacts owned by Cleanup.";
}
