using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Update;

internal static class ExtensionUpdateText
{
    internal static string MessageExtensionUpdateWasCancelledNothingWasChanged()
        => "Extension update was cancelled. Nothing was changed.";

    internal static string HelpSyntax()
        => "open-forge extension update [<stable-id>...] [options]";

    internal static string HelpSelection()
        => "Select exact managed Extension IDs or --all from one reviewed source. Dependencies, including dependencies of dependencies, are resolved first.";

    internal static string HelpAuthority()
        => "Ordinary Update replaces changed or restores missing eligible current content. --prune deletes eligible retired content. The recovery bundle retains previous bytes.";

    internal static string HelpResults()
        => "Dry-run writes nothing. Human and JSON output report each changed, restored, created, deleted, and kept path with the shared semantic status and next action.";

    internal static string LabelTheSelectedPackageChangesIt()
        => "the selected package changes it";

    internal static string LabelYouHadChangedItAndThisVersionChangesIt()
        => "you had changed it and this version changes it";

    internal static string LabelNewContentInThisVersion()
        => "new content in this version";

    internal static string LabelNotRequested()
        => "not requested";

    internal static string LabelPlannedButNotChecked()
        => "planned but not checked";

    internal static string LabelNotRequired()
        => "not required";

    internal static string LabelNotCreated()
        => "not created";

    internal static string LabelTheSelectedVersion()
        => "the selected version";

    internal static string MessageTheExtensionUpdateCouldNotBeClassified()
        => "The Extension Update could not be classified.";

    internal static string MessageInspectTheInstalledExtensionIdentityBeforeRetryingTheUpdate()
        => "Inspect the installed Extension identity before retrying the update.";

    internal static string MessageRerunExtensionUpdateWithAutomaticOrUseAnInteractiveTerminalToSupplyConfirmation()
        => "Rerun extension update with --automatic or use an interactive terminal to supply confirmation.";

    internal static string LabelPreviewDeletingTheKeptFile()
        => "preview deleting the kept file";

    internal static string MessageInspectThePartialUpdateAndItsRecoveryBundle()
        => "Inspect the partial update and its recovery bundle.";

    internal static string LabelPackagesUpdated()
        => "packages updated";

    internal static string PromptWhichExtensionsDoYouWantToUpdate()
        => "Choose Extensions to update";

    internal static string LabelRestoreItWasMissing()
        => "restore (it was missing)";

    internal static string LabelRestoredItWasMissing()
        => "restored (it was missing)";

    internal static string LabelDeleteNoLongerPartOfThePackage()
        => "delete (no longer part of the package)";

    internal static string LabelDeletedNoLongerPartOfThePackage()
        => "deleted (no longer part of the package)";

    internal static string LabelKeepNoLongerPartOfThePackage()
        => "keep; no longer part of the package";

    internal static string LabelKeptNoLongerPartOfThePackage()
        => "kept; no longer part of the package";

    internal static string TitleDependencyClosureNone()
        => "Dependency closure: none";

    internal static string TitleSourceOverlapsTheWorkspace()
        => "Source overlaps the workspace";

    internal static string TitleSourceIdentityConflicts()
        => "Source identity conflicts";

    internal static string TitleRetiredFileWasKept()
        => "Retired file was kept";

    internal static string TitleRecoveryBundleBlocksUpdate()
        => "Recovery bundle blocks update";

    internal static string TitleExtensionRecordWasNotUpdated()
        => "Extension record was not updated";

    internal static string TitleUpdateVerificationFailed()
        => "Update verification failed";

    internal static string TitleExtensionUpdateFailed()
        => "Extension update failed";

    internal static string TitleExtensionUpdateWasCancelled()
        => "Extension update was cancelled";

    internal static string TitleWorkspaceSettingsAreInvalid()
        => "Workspace settings are invalid";

    internal static string TitleWorkspaceSettingsAreUnavailable()
        => "Workspace settings are unavailable";

    internal static string TitleExtensionIsExcludedByWorkspaceSettings()
        => "Extension is excluded by workspace settings";

    internal static string TitleBulkUpdateSkippedAnExcludedExtension()
        => "Bulk update skipped an excluded Extension";

    internal static string TitleExtensionPathIsExcluded()
        => "Extension path is excluded";

    internal static string TitleRequiredParentIsExcluded()
        => "Required parent is excluded";

    internal static string MessageRepairSettingsThenRerunUpdate()
        => "Repair .agents/open-forge.json or remove the relevant exclusion there, then rerun extension update.";

    internal static string MessageRemoveExtensionFromSettingsThenRerunUpdate()
        => "Remove the Extension ID from removedExtensions in .agents/open-forge.json, then rerun extension update.";

    internal static string MessageRemovePathFromSettingsThenRerunUpdate()
        => "Remove the matching path from removedCategories, removedFiles, or removedDirectories in .agents/open-forge.json, then rerun extension update.";

    internal static string TitleExtensionUpdate()
        => "Extension update";

    internal static string LabelNotNeeded()
        => "not needed";

    internal static string LabelNotEvaluated()
        => "not evaluated";

    internal static string LabelNoAction()
        => "no action";

    internal static string LabelNoOutcomeRecorded()
        => "no outcome recorded";

    internal static string LabelRetained()
        => "retained";

    internal static string HelpExamples()
        => "open-forge extension update planning --dry-run\nopen-forge extension update planning\nopen-forge extension update --all --dry-run";

    internal static string HelpBehavior()
        => "Select installed Extension IDs or --all. Required packages are resolved first.\nChanged or missing eligible content is updated or restored. --prune permits deletion of eligible retired content.\n--dry-run shows the checked plan and writes nothing.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic. Previous bytes stay in the recovery bundle.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension list --installed", "List installed packages."),
            ("extension inspect --help", "Compare a package with its installation."),
            ("cleanup --dry-run", "Preview recovery-data cleanup."),
        ];
    internal static string HelpSourceAndPermissionsDetails()
        => "Use exact managed IDs from one reviewed source. Dependencies of dependencies are also resolved first. --allow-path records permission for an exact destination outside .agents. The target is verified before writing.";
}
