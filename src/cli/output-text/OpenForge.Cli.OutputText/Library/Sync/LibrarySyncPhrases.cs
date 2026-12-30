using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Sync;

internal static class LibrarySyncPhrases
{
    internal static string FormatTarget(string targetText)
        => $"Target: {targetText}";

    internal static string FormatTheSourceFolderIsNotAFolderInsideTheWorkspace(string pathText)
        => $"the source folder {pathText} is not a folder inside the workspace";

    internal static string FormatTheSourceFolderCannotBeRead(string pathText)
        => $"the source folder {pathText} cannot be read";

    internal static string FormatTheSourceFolderResolvesToAnUnsafeLocation(string pathText)
        => $"the source folder {pathText} resolves to an unsafe location";

    internal static string FormatSomeFilesUnderCouldNotBeListed(string pathText)
        => $"some source files under {pathText} could not be listed";

    internal static string PlanFailureReason(string trimSentenceText)
        => $"the link plan could not be completed: {trimSentenceText}";

    internal static string FormatAdded(string addedText, string pluralText)
        => $"{addedText} {pluralText} added";

    internal static string FormatRemoved(string removedText)
        => $"{removedText} removed";

    internal static string FormatUnchanged(string unchangedText)
        => $"{unchangedText} unchanged";

    internal static string FormatSynchronized(string idText, string joinText)
        => $"Synchronized {idText}: {joinText}.";

    internal static string FormatToAdd(string addedText, string pluralText)
        => $"{addedText} {pluralText} to add";

    internal static string FormatToRemove(string removedText)
        => $"{removedText} to remove";

    internal static string FormatWouldSynchronize(string idText, string joinText)
        => $"Would synchronize {idText}: {joinText}.";

    internal static string FormatCouldNotBeSynchronizedNothingWasChanged(string idText, string trimSentenceText)
        => $"{idText} could not be synchronized: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCouldNotBeFullySynchronized(string idText, string limitationText)
        => $"{idText} could not be fully synchronized: {limitationText}.";

    internal static string FormatCannotSynchronize(string idText, string trimSentenceText)
        => $"Cannot synchronize {idText}: {trimSentenceText}.";

    internal static string FormatCannotSynchronizeNothingWasChanged(string idText, string trimSentenceText)
        => $"Cannot synchronize {idText}: {trimSentenceText}. Nothing was changed.";

    internal static string FormatIsNotAValidLibraryId(string isNullOrWhiteSpaceText)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.FormatIsNotAValidLibraryId(isNullOrWhiteSpaceText);

    internal static string PlanFailed(string trimSentenceText)
        => $"The link plan could not be completed: {trimSentenceText}.";

    internal static string FormatInventory(string eligibleText, string pluralText)
        => $"Inventory: {eligibleText} {pluralText}, ";

    internal static string FormatExpectedStateIs(string pathText, string stateText)
        => $"Expected state: {pathText} is {stateText}.";

    internal static string FormatExpectedStateIsTarget(string pathText, string stateText, string targetText)
        => $"Expected state: {pathText} is {stateText}; target {targetText}.";

    internal static string FormatVerificationRecordPublication(string humanStateText, string humanStateText2)
        => $"Verification: {humanStateText}; record publication: {humanStateText2}.";
}
