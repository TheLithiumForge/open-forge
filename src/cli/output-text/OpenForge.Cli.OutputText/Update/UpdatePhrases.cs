using System.Globalization;

namespace OpenForge.Cli.OutputText.Update;

internal static class UpdatePhrases
{
    internal static string FrameworkUpdated(string countText, string pluralText)
        => $"Updated {countText} Framework {pluralText}.";

    internal static string FormatWouldUpdateFramework(string countText, string pluralText)
        => $"Would update {countText} Framework {pluralText}.";

    internal static string FormatTheFrameworkIsUpToDateBut(string keptCountText)
        => $"The Framework is up to date, but {keptCountText}.";

    internal static string FrameworkUpdatedWithKept(string updatedText, string pluralText, string keptCountText)
        => $"Updated {updatedText} Framework {pluralText}. {keptCountText}.";

    internal static string FormatUpdateCouldNotStartNothingWasChanged(string trimSentenceText)
        => $"Update could not start: {trimSentenceText}. Nothing was changed.";

    internal static string FormatIsNoLongerPartOfThisReleaseButCannotBeDeletedSafely(string pathText, string trimSentenceText)
        => $"{pathText} is no longer part of this release but cannot be deleted safely: {trimSentenceText}.";

    internal static string FormatPreventsTheUpdate(string pathText, string trimSentenceText)
        => $"{pathText} prevents the update: {trimSentenceText}.";

    internal static string FormatCouldNotBeWritten(string pathText, string trimSentenceText)
        => $"{pathText} could not be written: {trimSentenceText}.";

    internal static string FormatBundledFrameworkIdVersionFingerprint(string pathText, string idText, string valueText, string fingerprintText)
        => $"{pathText} bundled Framework: id={idText}; version={valueText}; fingerprint={fingerprintText}";

    internal static string FormatFromAnEarlierVersionKept(string countText, string pluralText, string valueText)
        => $"{countText} {pluralText} from an earlier version {valueText} kept";
}
