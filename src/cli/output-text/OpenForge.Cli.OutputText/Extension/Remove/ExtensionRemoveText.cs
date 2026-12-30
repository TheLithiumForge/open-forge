using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Remove;

internal static class ExtensionRemoveText
{
    internal static string MessageExtensionRemoveWasCancelledNothingWasChanged()
        => "Extension remove was cancelled. Nothing was changed.";

    internal static string LabelWasAlreadyGoneItsOwnershipWasReleased()
        => "was already gone; its ownership was released";

    internal static string LabelWouldReleaseOwnership()
        => "would release ownership of the already-gone file";

    internal static string SettingsEffect(bool planned)
        => planned
            ? "would record the removal in workspace settings"
            : "recorded the removal in workspace settings";

    internal static string DirectoryEffect(bool planned)
        => planned
            ? "would create the workspace settings directory"
            : "created the workspace settings directory";

    internal static string HelpSyntax()
        => "open-forge extension remove [<stable-id>...] [options]";

    internal static string HelpSelection()
        => "Select exact managed Extension IDs, or choose from the interactive package list. A dependency cannot be removed while a retained package needs it.";

    internal static string HelpOwnership()
        => "Shared paths remain owned by retained packages. When the last owner is removed, eligible existing files are deleted, including edited files. A recovery bundle preserves their bytes before deletion and remains after success.";

    internal static string HelpResults()
        => "Dry-run writes nothing. Human and JSON output report each removed, retained, released, and updated path with the shared semantic status and next action.";

    internal static string MessageRemoveTheUnusedDependencyWhenItIsNoLongerNeeded()
        => "Remove the unused dependency when it is no longer needed.";

    internal static string MessageCorrectTheExtensionRemoveInputThenRerunTheRequest()
        => "Correct the Extension Remove input, then rerun the request.";

    internal static string LabelPackagesRemoved()
        => "packages removed";

    internal static string LabelFilesReleased()
        => "files released";

    internal static string PromptWhichExtensionsDoYouWantToRemove()
        => "Choose Extensions to remove";

    internal static string LabelWouldDelete()
        => "would delete";

    internal static string LabelKeptStillOwnedByNone()
        => "kept, still owned by none";

    internal static string DependencyAfterRemoval(string dependency)
        => $"After applying this removal, you can preview removing {dependency} too.";

    internal static string ApplySelectedRemoval()
        => "Apply this removal before previewing removal of its dependencies.";

    internal static string LabelWouldUpdate()
        => "would update";

    internal static string TitleDependencyRemainsInstalled()
        => "Dependency remains installed";

    internal static string TitleDependencyBlocksRemoval()
        => "Dependency blocks removal";

    internal static string TitleSettingsAreInvalid()
        => "Workspace settings are invalid";

    internal static string TitleSettingsAreUnavailable()
        => "Workspace settings are unavailable";

    internal static string TitleGeneratedNavigationPathExcluded()
        => "Generated navigation was left unchanged";

    internal static string MessageClearCoveringExclusionsThenRunIndex()
        => "To regenerate this navigation, remove all exclusions covering this path from removedCategories, removedFiles, and removedDirectories in .agents/open-forge.json, then run open-forge index.";

    internal static string MessageGeneratedNavigationPathExcluded(string path)
        => ExtensionRemovePhrases.FormatGeneratedNavigationPathExcluded(path);

    internal static string MessageFixInvalidSettings()
        => "Correct .agents/open-forge.json, then rerun the removal.";

    internal static string MessageSettingsUnavailable()
        => "Restore access to .agents/open-forge.json, then rerun the removal.";

    internal static string TitleRemovalVerificationFailed()
        => "Removal verification failed";

    internal static string TitleExtensionRemoveFailed()
        => "Extension remove failed";

    internal static string TitleExtensionRemoveWasCancelled()
        => "Extension remove was cancelled";

    internal static string TitleExtensionRemove()
        => "Extension remove";

    internal static string HelpExamples()
        => "open-forge extension remove planning --dry-run\nopen-forge extension remove planning\nopen-forge extension remove planning --automatic";

    internal static string HelpBehavior()
        => "Select installed Extension IDs or use the interactive picker.\nA dependency stays while a retained package needs it. Shared paths stay.\n--dry-run shows the checked plan and writes nothing.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic. Retained recovery data supports review after an interruption.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension list --installed", "List installed packages."),
            ("extension inspect --help", "Compare a package with its installation."),
            ("remove --help", "Choose one exact removal target."),
        ];
    internal static string HelpOwnershipAndPermissionsDetails()
        => "Removing the last owner deletes eligible existing files, including edited files. A recovery bundle saves their bytes before deletion and remains after success. --allow-path records permission for an exact destination outside .agents. The target is verified before writing.";
}
