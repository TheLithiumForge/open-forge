using System.Globalization;

namespace OpenForge.Cli.OutputText.Cleanup;

internal static class CleanupPhrases
{
    internal static string FormatLeftInPlace(string candidateRowReasonText)
        => $"left in place: {candidateRowReasonText}";

    internal static string FormatAnd(string verbText, string bundlesText, string pluralText, string draftsText, string pluralText2)
        => $"{verbText} {bundlesText} {pluralText} and {draftsText} {pluralText2}.";

    internal static string FormatCleanupWasCancelledAfterRemovingOfItems(string removedText, string totalText)
        => $"Cleanup was cancelled after removing {removedText} of {totalText} items.";

    internal static string FormatIsDamagedAndWasLeftInPlaceNothingWasRemoved(string pathText)
        => $"{pathText} is damaged and was left in place. Nothing was removed.";

    internal static string FormatIsFromAnUnsupportedVersionAndWasLeftInPlaceNothingWasRemoved(string pathText)
        => $"{pathText} is from an unsupported version and was left in place. Nothing was removed.";

    internal static string FormatIsUnreadableAndWasLeftInPlaceNothingWasRemoved(string pathText)
        => $"{pathText} is unreadable and was left in place. Nothing was removed.";

    internal static string FormatIsNotAnOrdinaryFileAndWasLeftInPlaceNothingWasRemoved(string pathText)
        => $"{pathText} is not an ordinary file and was left in place. Nothing was removed.";

    internal static string FormatCouldNotBeRemovedSafelyNothingWasRemoved(string pathText)
        => $"{pathText} could not be removed safely. Nothing was removed.";

    internal static string RemovalFailureReason(string trimSentenceText)
        => $"could not be removed: {trimSentenceText}";

    internal static string FormatIntegrityCheck(string integrityText)
        => $"integrity check: {integrityText}";

    internal static string FormatTheRecoveryStoreAtCouldNotBeReadCompletely(string trimSentenceText)
        => $"The recovery store at {trimSentenceText} could not be read completely.";

    internal static string FormatTheRecoveryStoreCouldNotBeReadCompletely(string trimSentenceText)
        => $"The recovery store could not be read completely: {trimSentenceText}.";

    internal static string FormatIsDamagedAndWasLeftInPlace(string pathText)
        => $"{pathText} is damaged and was left in place.";

    internal static string FormatWasWrittenByAnUnsupportedVersionAndWasLeftInPlace(string pathText)
        => $"{pathText} was written by an unsupported version and was left in place.";

    internal static string FormatCouldNotBeReadAndWasLeftInPlace(string pathText)
        => $"{pathText} could not be read and was left in place.";

    internal static string FormatIsNotAnOrdinaryFileAndWasLeftInPlace(string pathText)
        => $"{pathText} is not an ordinary file and was left in place.";

    internal static string FormatChangedWhileCleanupWasRunningAndWasLeftInPlace(string pathText)
        => $"{pathText} changed while cleanup was running and was left in place.";

    internal static string RemovalFailedPath(string pathText, string trimSentenceText)
        => $"{pathText} could not be removed: {trimSentenceText}";

    internal static string FormatStillExistsAfterRemoval(string pathText)
        => $"{pathText} still exists after removal";
}
