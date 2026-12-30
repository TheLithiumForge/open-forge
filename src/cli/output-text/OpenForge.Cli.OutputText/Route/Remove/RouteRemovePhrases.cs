namespace OpenForge.Cli.OutputText.Route.Remove;

internal static class RouteRemovePhrases
{
    internal static string PlannedRemoval(string settingsPath, bool directory)
        => $"Would record this removal in {settingsPath} so updates keep this {(directory ? "folder" : "file")} removed.";
    internal static string FormatSomeFilesUnderCouldNotBeListedSoTheRemovalWasNotPlanned(string categoryFolderText)
        => $"Some files under {categoryFolderText} could not be listed, so the removal was not planned.";

    internal static string CommentRemains(string destination)
        => $"It points to {destination}.";

    internal static string FileCouldNotBeCheckedForLinks(string file)
        => $"{file} could not be checked for links, so the removal was not planned.";

    internal static string FormatRemovedTheRoute(string idText, string countText, string pluralText)
        => $"Removed the route {idText}  ({countText} {pluralText})";

    internal static string FormatWouldRemoveTheRoute(string idText, string countText, string pluralText)
        => $"Would remove the route {idText}  ({countText} {pluralText})";

    internal static string FormatCouldNotBeRemovedNothingWasChanged(string idText, string sentenceText)
        => $"{idText} could not be removed: {sentenceText}. Nothing was changed.";

    internal static string FormatDetachedThatPointedAtItTheLinkTextWasKept(string countText, string pluralText)
        => $"Detached {countText} {pluralText} that pointed at it; the link text was kept:";

    internal static string FormatWouldDetachThatPointedAtItTheLinkTextWouldBeKept(string countText, string pluralText)
        => $"Would detach {countText} {pluralText} that pointed at it; the link text would be kept:";

    internal static string FormatTheDeletedFileIsKeptInARecoveryBundleAt(string pathText)
        => $"The deleted file is kept in a recovery bundle at {pathText}.";

    internal static string FormatTheDeletedFilesAreKeptInARecoveryBundleAt(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatTheDeletedFilesAreKeptInARecoveryBundleAt(pathText);

    internal static string FormatScannedAndFound(string filesText, string pluralText, string occurrencesText, string pluralText2)
        => $"Scanned {filesText} {pluralText} and found {occurrencesText} {pluralText2}.";

    internal static string FormatIsTheLoaderAndCannotBeRemoved(string referenceText)
        => $"{referenceText} is the Loader and cannot be removed.";

    internal static string FormatIsAnOverwriteFileRemoveItsBaseFile(string referenceText)
        => $"{referenceText} is an overwrite file; remove its base file.";

    internal static string FormatContainsAFileThatCannotBeRemovedSafely(string folderText, string pathText, string sentenceText)
        => $"{folderText} contains a file that cannot be removed safely: {pathText} ({sentenceText}).";

    internal static string FormatTheLinkAtCannotBeDetachedSafely(string pathText, string lineText, string columnText, string sentenceText)
        => $"The link at {pathText}:{lineText}:{columnText} cannot be detached safely: {sentenceText}.";

    internal static string FormatRemovalIntentOutcome(string outcomeText, string targetsText, string settingsPathText)
        => $"{outcomeText} persistent route removal for {targetsText} in {settingsPathText}.";

    internal static string FormatOwnershipReleaseOutcome(string outcomeText, string countText, string pluralText)
        => $"{outcomeText} {countText} managed content ownership {pluralText}.";

    internal static string FormatOwnershipClaim(string managerText, string ownerText, string pathText)
        => $"{managerText} owner {ownerText}: {pathText}";

    internal static string FormatNoManagedContentOwnershipToRelease()
        => "No managed content ownership claims needed release.";
}
