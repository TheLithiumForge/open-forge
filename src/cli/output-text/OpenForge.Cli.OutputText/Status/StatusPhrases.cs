using System.Globalization;

namespace OpenForge.Cli.OutputText.Status;

internal static class StatusPhrases
{
    internal static string FormatOpenForgeIsInstalledButAttention(string countText, string pluralText, string valueText)
        => $"Open Forge is installed, but {countText} {pluralText} {valueText} attention.";

    internal static string FormatOpenForgeIsInstalledButAttentionAndSomeChecksCouldNotFinish(string attentionCountText, string pluralText, string valueText)
        => $"Open Forge is installed, but {attentionCountText} {pluralText} {valueText} attention and some checks could not finish.";

    internal static string FormatCannotCheckStatus(string trimEndText)
        => $"Cannot check status: {trimEndText}.";

    internal static string FormatCannotCheckThisWorkspace(string trimEndText)
        => $"Cannot check this workspace: {trimEndText}.";

    internal static string FormatStatusStoppedBecauseOfAnUnexpectedError(string trimEndText)
        => $"Status stopped because of an unexpected error: {trimEndText}.";

    internal static string FormatStartupReadsOfRoutedFiles(string filesText, string routedFilesText, string tokensText)
        => $"  Startup reads {filesText} of {routedFilesText} routed files, {tokensText}.";

    internal static string FormatStartupIs(string allRoutedFilesLabelText, string measurementSummaryText, string percentageText)
        => $"{allRoutedFilesLabelText}: {measurementSummaryText} (startup is {percentageText})";

    internal static string FormatComparedWithShipped(string joinText)
        => $"Compared with shipped: {joinText}";

    internal static string ShippedFileDifference(long count, bool more)
        => string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"{count} {(more ? "more" : "fewer")} {(count == 1 ? "file" : "files")}");

    internal static string ShippedTokenDifference(long count, bool more)
        => string.Create(System.Globalization.CultureInfo.InvariantCulture,
            $"about {count / 1000.0:0.0}k {(more ? "more" : "fewer")} tokens");

    internal static string CountsCurrent(string countText)
        => $"{countText} current";

    internal static string FormatAdded(string joinText)
        => $"added: {joinText}";

    internal static string FormatRemoved(string joinText)
        => $"removed: {joinText}";

    internal static string FrameworkUnavailableSummary(string frameworkFilesHeadingText)
        => $"{frameworkFilesHeadingText}: unavailable";

    internal static string FrameworkCurrentSummary(string frameworkFilesHeadingText, string toStringText)
        => $"{frameworkFilesHeadingText}: {toStringText} current";

    internal static string FormatExtensionsCurrent(string nameText, string currentText, string pluralText)
        => $"Extensions: {nameText} ({currentText} {pluralText} current)";

    internal static string FormatExtensionsFilesUnavailable(string nameText)
        => $"Extensions: {nameText} (files unavailable)";

    internal static string FormatExtensions(string nameText)
        => $"Extensions: {nameText}";

    internal static string FormatLibrariesCurrent(string nameText, string currentText, string pluralText)
        => $"Libraries: {nameText} ({currentText} {pluralText} current)";

    internal static string FormatLibrariesLinksUnavailable(string nameText)
        => $"Libraries: {nameText} (links unavailable)";

    internal static string FormatLibraries(string nameText)
        => $"Libraries: {nameText}";

    internal static string FormatExpectedObserved(string stateText, string expectedText, string observedText)
        => $"{stateText} (expected {expectedText}, observed {observedText})";

    internal static string FormatExpected(string stateText, string expectedText)
        => $"{stateText} (expected {expectedText})";

    internal static string FormatRecoveryBundle(string humanStateText, string humanStateText2)
        => $"{humanStateText} recovery bundle, {humanStateText2}";

    internal static string FormatStartupContextCouldNotBeMeasuredCompletelyCouldNotBeReadCompletely(string pathText)
        => $"Startup context could not be measured completely: {pathText} could not be read completely.";

    internal static string FormatTheRecoveryStoreAtCouldNotBeRead(string pathText)
        => $"The recovery store at {pathText} could not be read.";

    internal static string FormatTheEntriesSectionOfIsStale(string pathText)
        => $"The Entries section of {pathText} is stale.";

    internal static string FormatTheEntriesSectionOfCouldNotBeRead(string pathText)
        => $"The Entries section of {pathText} could not be read.";

    internal static string FormatTheEntriesSectionOfCouldNotBeReadSafely(string pathText)
        => $"The Entries section of {pathText} could not be read safely.";

    internal static string FormatAgentsOpenForgeLockJsonCouldNotBeReadCompletelyFor(string subjectText)
        => $".agents/open-forge.lock.json could not be read completely for {subjectText}.";

    internal static string FormatAgentsOpenForgeLockJsonCannotBeUsedFor(string subjectText, string trimSentenceText)
        => $".agents/open-forge.lock.json cannot be used for {subjectText}: {trimSentenceText}.";

    internal static string FormatAgentsOpenForgeLockJsonIsInvalidFor(string subjectText, string trimSentenceText)
        => $".agents/open-forge.lock.json is invalid for {subjectText}: {trimSentenceText}.";

    internal static string FormatCouldNotBeCheckedSafely(string trimSentenceText)
        => $"could not be checked safely: {trimSentenceText}";

    internal static string FormatTheSourceOfTheExtensionCannotBeReadSoItsFilesWereNotCompared(string idText, string valueText)
        => $"The source of the {idText} Extension, {valueText}, cannot be read, so its files were not compared.";

    internal static string FormatChangedSinceItWasInstalledBy(string valueText)
        => $"changed since it was installed by {valueText}";

    internal static string FormatTheRecoveryBundleAtIsDamagedAndCannotBeUsed(string pathText)
        => $"The recovery bundle at {pathText} is damaged and cannot be used.";

    internal static string FormatTheRecoveryBundleAtWasWrittenByAnUnsupportedVersion(string pathText)
        => $"The recovery bundle at {pathText} was written by an unsupported version.";

    internal static string FormatTheRecoveryBundleAtCouldNotBeRead(string pathText)
        => $"The recovery bundle at {pathText} could not be read.";

    internal static string FormatTheSourceFolderOfTheLibraryIsNotAFolderInsideTheWorkspace(string idText, string valueText)
        => $"The source folder of the {idText} Library, {valueText}, is not a folder inside the workspace.";

    internal static string FormatTheSourceFolderOfTheLibraryResolvesToAnAmbiguousLocation(string idText, string valueText)
        => $"The source folder of the {idText} Library, {valueText}, resolves to an ambiguous location.";

    internal static string FormatTheSourceFolderOfTheLibraryCannotBeRead(string idText, string valueText)
        => $"The source folder of the {idText} Library, {valueText}, cannot be read.";

    internal static string FormatMissingItIsALinkOfTheLibrary(string idText)
        => $"missing; it is a link of the {idText} Library";

    internal static string FormatIsNoLongerTheLinkTheLibraryCreated(string idText)
        => $"is no longer the link the {idText} Library created";

    internal static string FormatItsLocationCouldNotBeVerified(string trimSentenceText)
        => $"its location could not be verified ({trimSentenceText}).";

    internal static string CountsUnavailable(string pluralText)
        => $"unavailable {pluralText}";
}
