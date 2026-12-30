using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Install;

internal static class ExtensionInstallText
{
    internal static string MessageExtensionInstallWasCancelledNothingWasChanged()
        => "Extension install was cancelled. Nothing was changed.";

    internal static string HelpSyntax()
        => "open-forge extension install [<stable-id>...] [options]";

    internal static string HelpSelection()
        => "Select exact Extension IDs, --all, or the sole package in a one-package source. Dependencies are mandatory and installed first.";

    internal static string HelpLayout()
        => "A package directory holds extension.json beside a content/ directory. Package files live under content/, for example content/.agents/guidance/example.md. The manifest accepts exactly id, name, description, version and dependencies. A catalogue is a directory of such packages.";

    internal static string HelpInteraction()
        => "Interactive text requests can offer a list of packages to choose from. --automatic and non-interactive requests do not choose packages or enable --force.";

    internal static string HelpForce()
        => "--force replaces only eligible existing content during initial installation. Use extension update for changes to managed content.";

    internal static string HelpResults()
        => "Dry-run writes nothing. Human and JSON output preserve the shared semantic status, stream, and exit mapping.";

    internal static string MessageListTheAvailableExtensionsThenRerunTheRequestWithAnExplicitSelection()
        => "List the available Extensions, then rerun the request with an explicit selection.";

    internal static string MessageUseExtensionUpdateToReconcileTheManagedPackage()
        => "Use Extension Update to reconcile the managed package.";

    internal static string MessageUseExtensionUpdateToBringTheRecordedPackageBackInStepWithTheSource()
        => "Use Extension Update to bring the recorded package back in step with the source.";

    internal static string MessagePreviewReplacingTheExistingFileBeforeRerunningTheInstallation()
        => "Preview replacing the existing file before rerunning the installation.";

    internal static string MessageRepairWorkspaceSettingsThenRerunInstall()
        => "Repair .agents/open-forge.json, then rerun extension install.";

    internal static string MessageRemoveExtensionFromRemovedExtensionsThenRerunInstall()
        => "Remove the Extension ID from removedExtensions in .agents/open-forge.json, then rerun extension install.";

    internal static string MessageRemoveMatchingPathFromWorkspaceRemovalSettingsThenRerunInstall()
        => "Remove the matching path from removedCategories, removedFiles, or removedDirectories in .agents/open-forge.json, then rerun extension install.";

    internal static string LabelTheRequiredExtensionInstallFactsAreUnavailable()
        => "the required Extension install facts are unavailable";

    internal static string TitleExtensionInstall()
        => "Extension install";

    internal static string MessageThePackageHasNoContentDirectory()
        => "The package has no content directory.";

    internal static string HeadingTheEntriesSectionsDidNotMatchTheInstalledFilesAfterWritingRecoveryData()
        => "The Entries sections did not match the installed files after writing. Recovery data:";

    internal static string LabelPackagesInstalled()
        => "packages installed";

    internal static string LabelYourPreviousFileIsInTheRecoveryBundle()
        => "your previous file is in the recovery bundle";

    internal static string LabelTheFinalStateIsUnknown()
        => "the final state is unknown";

    internal static string PromptWhichExtensionsDoYouWantToInstall()
        => "Choose Extensions to install";

    internal static string TitleWouldInstall()
        => "Would install";

    internal static string TitleExtensionRecordIsInvalid()
        => "Extension record is invalid";

    internal static string TitleOwnershipObservationIsIncomplete()
        => "Ownership observation is incomplete";

    internal static string TitleManagedContentChanged()
        => "Managed content changed";

    internal static string TitleRecordedPackageDiffers()
        => "Recorded package differs";

    internal static string TitleRecoveryBundleBlocksInstallation()
        => "Recovery bundle blocks installation";

    internal static string TitlePackageContentIsMissing()
        => "Package content is missing";

    internal static string TitleInstallationVerificationFailed()
        => "Installation verification failed";

    internal static string TitleExtensionInstallFailed()
        => "Extension install failed";

    internal static string TitleExtensionInstallWasCancelled()
        => "Extension install was cancelled";

    internal static string TitleWorkspaceSettingsAreInvalid()
        => "Workspace settings are invalid";

    internal static string TitleWorkspaceSettingsAreUnavailable()
        => "Workspace settings are unavailable";

    internal static string TitleExtensionIsExcludedByWorkspaceSettings()
        => "Extension is excluded by workspace settings";

    internal static string TitleExtensionPathIsExcluded()
        => "Extension path is excluded";

    internal static string TitleRequiredParentIsExcluded()
        => "Required parent is excluded";

    internal static string LabelSelected()
        => "selected";

    internal static string LabelPackage()
        => "package";

    internal static string HelpExamples()
        => "open-forge extension install planning --dry-run\nopen-forge extension install planning\nopen-forge extension install planning --automatic";

    internal static string HelpBehavior()
        => "Use the bundled catalogue unless --source names a local source. Required packages are installed first.\nInteractive text can offer a package picker and asks for confirmation of a writing plan.\n--dry-run shows the checked plan and writes nothing.\nRedirected or JSON requests that would write need --automatic and a complete selection.\n--automatic adds no force. --force applies only during first installation. Interrupted writes report recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension list", "List installed and available packages."),
            ("extension inspect --help", "Compare a package with its installation."),
            ("extension update --help", "Update managed Extension files."),
        ];
    internal static string HelpSelectionAndLayoutDetails()
        => "Select exact IDs, --all, or the sole package in a one-package source. Automatic and non-interactive requests never choose packages. A package has extension.json beside content/, with files such as content/.agents/guidance/example.md. The manifest accepts exactly id, name, description, version, and dependencies. A catalogue contains such packages.";

    internal static string HelpManagedChangesDetails()
        => "Use extension update to change already managed content.";
}
