using System.Globalization;

namespace OpenForge.Cli.OutputText.Index;

internal static class IndexPhrases
{
    internal static string FormatEntriesSectionsAreCurrentInAllFilesNothingToDo(string filesText)
        => $"Entries sections are current in all {filesText} files. Nothing to do.";

    internal static string FormatUpdatedTheEntriesSectionInOf(string updatedText, string filesText, string pluralText)
        => $"Updated the Entries section in {updatedText} of {filesText} {pluralText}.";

    internal static string FormatWouldUpdateTheEntriesSectionInOf(string updatedText, string filesText, string pluralText)
        => $"Would update the Entries section in {updatedText} of {filesText} {pluralText}.";

    internal static string FormatIndexStoppedAfterOf(string updatedText, string filesText, string pluralText)
        => $"Index stopped after {updatedText} of {filesText} {pluralText}.";

    internal static string FormatIndexWasCancelledStoppedAfterOf(string updatedText, string filesText, string pluralText)
        => $"Index was cancelled. Stopped after {updatedText} of {filesText} {pluralText}.";

    internal static string FormatNothingWasWrittenTheOtherCurrent(string filesText, string pluralText, string pluralText2)
        => $"Nothing was written. The other {filesText} {pluralText} {pluralText2} current.";

    internal static string FormatCurrent(string filesText, string pluralText, string pluralText2)
        => $"{filesText} {pluralText} {pluralText2} current.";

    internal static string FormatEntries(string toStringText, string toStringText2)
        => $"{toStringText} -> {toStringText2} entries";

    internal static string FormatUpdatedTheEntriesSectionInOfOtherSourcesWereSkipped(
        string updatedText,
        string filesText,
        string pluralText)
        => $"Updated the Entries section in {updatedText} of {filesText} {pluralText}. Other sources were skipped.";

    internal static string FormatWouldUpdateTheEntriesSectionInOfOtherSourcesWereSkipped(
        string updatedText,
        string filesText,
        string pluralText)
        => $"Would update the Entries section in {updatedText} of {filesText} {pluralText}. Other sources were skipped.";

    internal static string FormatOptionalMetadataIsMissingForObservedValuesWereUsed(string pathText)
        => $"Optional metadata is missing for {pathText}; observed values were used.";

    internal static string FormatSkippedBecauseAuthoredMetadataIsMalformed(string pathText)
        => $"Skipped {pathText} because its frontmatter is missing or invalid. Other Entries sections can still be updated.";
}
