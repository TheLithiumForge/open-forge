using System.Globalization;

namespace OpenForge.Cli.OutputText.Status;

internal static class StatusText
{
    internal static string RootCategoriesUnavailable(string loaderPath)
        => $"The root categories could not be read from {loaderPath}.";

    internal static string MessageOpenForgeIsInstalledAndCurrent()
        => "Open Forge is installed and current.";

    internal static string MessageStatusWasCancelled()
        => "Status was cancelled.";

    internal static string TitleStartupContext()
        => "Startup context";

    internal static string HeadingShippedByThisCli()
        => "Shipped by this CLI:";

    internal static string HeadingThisWorkspace()
        => "This workspace:";

    internal static string HeadingMayLoadAgainLater()
        => "May load again later:";

    internal static string TitleAllRoutedFiles()
        => "All routed files";

    internal static string TitleRoutes()
        => "Routes";

    internal static string TitleEntriesSections()
        => "Entries sections";

    internal static string TitleLargestMayLoadAgainSources()
        => "Largest may-load-again sources";

    internal static string MessageTheCurrentStartupContextCouldNotBeMeasured()
        => "The current startup context could not be measured.";

    internal static string MessageTheMayLoadAgainContextCouldNotBeMeasured()
        => "The may-load-again context could not be measured.";

    internal static string MessageTheRootCategoriesCouldNotBeReadFromAgentsLoaderMd()
        => "The root categories could not be read from .agents/loader.md.";

    internal static string MessageAgentsMdCouldNotBeRead()
        => "AGENTS.md could not be read.";

    internal static string MessageNoOwnershipRecordExistsSoFrameworkFilesCannotBeCheckedAgainstIt()
        => "No ownership record exists, so Framework files cannot be checked against it.";

    internal static string MessageNoOwnershipRecordExistsSoInstalledExtensionsCannotBeListedFromIt()
        => "No ownership record exists, so installed Extensions cannot be listed from it.";

    internal static string MessageDoesNotExistOrCannotBeRead()
        => "does not exist or cannot be read.";

    internal static string MessageIsNotADirectory()
        => "is not a directory.";

    internal static string MessagePreviewTheInstallationForThisWorkspace()
        => "Preview the installation for this workspace.";

    internal static string LabelRoutedFiles()
        => "routed files";

    internal static string LabelStartupFiles()
        => "startup files";

    internal static string LabelStartupTokens()
        => "startup tokens";

    internal static string LabelMayLoadAgainFiles()
        => "may-load-again files";

    internal static string LabelMayLoadAgainTokens()
        => "may-load-again tokens";

    internal static string LabelAllRoutedTokens()
        => "all routed tokens";

    internal static string LabelStartupShare()
        => "startup share";

    internal static string LabelRootCategories()
        => "root categories";

    internal static string LabelCurrentEntriesSections()
        => "current Entries sections";

    internal static string LabelStaleEntriesSections()
        => "stale Entries sections";

    internal static string LabelMissingEntriesSections()
        => "missing Entries sections";

    internal static string LabelCurrentFrameworkFiles()
        => "current Framework files";

    internal static string LabelChangedFrameworkFiles()
        => "changed Framework files";

    internal static string LabelMissingFrameworkFiles()
        => "missing Framework files";

    internal static string LabelRegisteredLibraries()
        => "registered Libraries";

    internal static string LabelCurrentLibraryLinks()
        => "current Library links";

    internal static string LabelMissingLibraryLinks()
        => "missing Library links";

    internal static string LabelChangedLibraryLinks()
        => "changed Library links";

    internal static string LabelRecoveryDrafts()
        => "recovery drafts";

    internal static string MessageOpenForgeIsInstalledButSomeChecksCouldNotFinish()
        => "Open Forge is installed, but some checks could not finish.";

    internal static string LabelRootCategory()
        => "root category";

    internal static string MessageStartupContextCouldNotBeMeasuredCompletely()
        => "Startup context could not be measured completely.";

    internal static string MessageTheRecoveryStoreCouldNotBeRead()
        => "The recovery store could not be read.";

    internal static string MessageTheEntriesSectionIsStale()
        => "The Entries section is stale.";

    internal static string MessageThereIsNoEntriesSection()
        => "There is no Entries section.";

    internal static string MessageTheEntriesSectionCouldNotBeRead()
        => "The Entries section could not be read.";

    internal static string MessageTheEntriesSectionCouldNotBeReadSafely()
        => "The Entries section could not be read safely.";

    internal static string LabelMissingItWasInstalledByTheFramework()
        => "missing; it was installed by the Framework";

    internal static string MessageARecoveryBundleFromAnEarlierCommandIsKept()
        => "A recovery bundle from an earlier command is kept.";

    internal static string MessageAnUnfinishedRecoveryDraftIsPresentACommandDidNotFinish()
        => "An unfinished recovery draft is present. A command did not finish.";

    internal static string MessageTheRecoveryBundleIsDamagedAndCannotBeUsed()
        => "The recovery bundle is damaged and cannot be used.";

    internal static string MessageTheRecoveryBundleWasWrittenByAnUnsupportedVersion()
        => "The recovery bundle was written by an unsupported version.";

    internal static string MessageTheRecoveryBundleCouldNotBeRead()
        => "The recovery bundle could not be read.";

    internal static string MessageTheLibrarySectionOfAgentsOpenForgeLockJsonCouldNotBeRead()
        => "The Library section of .agents/open-forge.lock.json could not be read.";

    internal static string TitleEntryIsUnavailable()
        => "Entry is unavailable";

    internal static string TitleStartupContextIsIncomplete()
        => "Startup context is incomplete";

    internal static string TitleMayLoadAgainContextIsUnavailable()
        => "May-load-again context is unavailable";

    internal static string TitleRootCategoriesAreUnavailable()
        => "Root categories are unavailable";

    internal static string TitleFrameworkOwnershipIsUnavailable()
        => "Framework ownership is unavailable";

    internal static string TitleExtensionOwnershipIsUnavailable()
        => "Extension ownership is unavailable";

    internal static string TitleLibraryOwnershipIsUnavailable()
        => "Library ownership is unavailable";

    internal static string TitleFrameworkFilesCannotBeChecked()
        => "Framework files cannot be checked";

    internal static string TitleFrameworkFilesCouldNotBeCheckedCompletely()
        => "Framework files could not be checked completely";

    internal static string TitleFrameworkFilesCannotBeCheckedSafely()
        => "Framework files cannot be checked safely";

    internal static string TitleChangedSinceItWasInstalled()
        => "Changed since it was installed";

    internal static string TitleMissingManagedFile()
        => "Missing managed file";

    internal static string TitleManagedFileIsUnavailable()
        => "Managed file is unavailable";

    internal static string TitleManagedFileIsUnsafe()
        => "Managed file is unsafe";

    internal static string TitleExtensionsCannotBeChecked()
        => "Extensions cannot be checked";

    internal static string TitleExtensionsCouldNotBeCheckedCompletely()
        => "Extensions could not be checked completely";

    internal static string TitleExtensionsCannotBeCheckedSafely()
        => "Extensions cannot be checked safely";

    internal static string TitleRecoveryDraftIsIncomplete()
        => "Recovery draft is incomplete";

    internal static string TitleRecoveryBundleIsUnsupported()
        => "Recovery bundle is unsupported";

    internal static string TitleLibrarySourceFolderIsAmbiguous()
        => "Library source folder is ambiguous";

    internal static string TitleLibrarySourceFolderIsUnavailable()
        => "Library source folder is unavailable";

    internal static string TitleMissingLibraryLink()
        => "Missing Library link";

    internal static string TitleChangedLibraryLink()
        => "Changed Library link";

    internal static string TitleLibraryLinkIsUnavailable()
        => "Library link is unavailable";

    internal static string TitleLibraryLinkIsUnsafe()
        => "Library link is unsafe";

    internal static string TitleLibraryAndExtensionOverlap()
        => "Library and Extension overlap";

    internal static string TitleStatusFailed()
        => "Status failed";

    internal static string TitleStatusWasCancelled()
        => "Status was cancelled";

    internal static string MessageUpdateTheFrameworkFilesThatNeedAttention()
        => "Update the Framework files that need attention.";

    internal static string MessageUpdateTheExtensionFileThatNeedsAttention()
        => "Update the Extension file that needs attention.";

    internal static string MessageInspectTheExtensionSourceBeforeComparingItsFiles()
        => "Inspect the Extension source before comparing its files.";

    internal static string MessageSynchronizeTheMissingLibraryLink()
        => "Synchronize the missing Library link.";

    internal static string MessageInspectTheLibrarySourceAndLinkBoundary()
        => "Inspect the Library source and link boundary.";

    internal static string MessageRebuildTheEntriesSection()
        => "Rebuild the Entries section.";

    internal static string MessageReviewAndRemoveTheRecoveryData()
        => "Review and remove the recovery data.";

    internal static string MessageCorrectTheStatusInputThenRerunTheRequest()
        => "Correct the Status input, then rerun the request.";

    internal static string MessageRerunTheSameStatusRequest()
        => "Rerun the same Status request.";

    internal static string MessageInspectTheReportedOperationalFactsBeforeRerunningStatus()
        => "Inspect the reported operational facts before rerunning Status.";

    internal static string LabelNotAvailable()
        => "not available";

    internal static string LabelFinal()
        => "final";

    internal static string LabelDraft()
        => "draft";

    internal static string LabelMalformed()
        => "malformed";

    internal static string LabelUnsupported()
        => "unsupported";

    internal static string LabelIncomplete()
        => "incomplete";

    internal static string LabelUnavailableTokens()
        => "unavailable tokens";

    internal static string LabelThe()
        => "the";

    internal static string HelpSyntax()
        => "open-forge status [options]";

    internal static string HelpInspection()
        => "Inspect the selected workspace's installation, startup and continuity context, generated navigation, lifecycle, managed targets, and exact recovery candidates.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("doctor", "Diagnose workspace problems."),
            ("context", "Read agent instructions and context."),
            ("install --help", "Install or configure the Framework."),
        ];

    internal static string HelpNotes()
        => "Status is deterministic, stateless, and read-only. It does not acquire a workspace lock, repair lifecycle state, restore recovery data, or modify the workspace.";

    internal static string HelpExamples()
        => "open-forge status\nopen-forge status --detail standard\nopen-forge status --format json";

    internal static string HelpBehavior()
        => "Inspect the current workspace, or select another with --workspace.\nThe default gives a short installation and context summary.\nUse --detail standard for reasons and next actions. This command changes no files and asks no questions.";
    internal static string HelpCoverageDetails()
        => "Inspect installation, startup and continuity context, generated navigation, lifecycle, managed targets, and recovery candidates in the workspace and legacy stores. Use --format json --detail full for each store's path, coverage and candidates. This deterministic, stateless command creates neither store, takes no workspace lock, repairs no lifecycle state, and restores no recovery data.";
}
