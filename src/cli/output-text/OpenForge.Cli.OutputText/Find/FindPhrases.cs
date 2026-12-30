using System.Globalization;

namespace OpenForge.Cli.OutputText.Find;

internal static class FindPhrases
{
    internal static string FormatMatchedIn(string kindText, string valueText, string regionText)
        => $"  matched {kindText} {valueText} in {regionText}";

    internal static string FormatSourceSet(string modeText)
        => $"  Source set: {modeText}";

    internal static string FormatOfSourcesInspected(string inspectedText, string candidatesText)
        => $"  {inspectedText} of {candidatesText} sources inspected";

    internal static string FormatFilters(string joinText)
        => $"  Filters: {joinText}";

    internal static string FormatRequire(string requireText)
        => $"  Require: {requireText}";

    internal static string FormatRegionsSearched(string joinText)
        => $"  Regions searched: {joinText}";

    internal static string FormatNoSourcesMatch(string queryText)
        => $"No sources match {queryText}.";

    internal static string FormatCannotSearch(string trimEndText)
        => $"Cannot search: {trimEndText}.";

    internal static string FormatFindStoppedBecauseOfAnUnexpectedError(string trimEndText)
        => $"Find stopped because of an unexpected error: {trimEndText}.";

    internal static string FormatCouldNotBeCheckedSafelyAndWasSkipped(string pathText)
        => $"{pathText} could not be checked safely and was skipped.";

    internal static string FormatHasNoBaseFileAndWasSkipped(string valueText)
        => $"{valueText} has no base file and was skipped.";

    internal static string FormatCouldNotBeReadAndWasSkipped(string pathText)
        => $"{pathText} could not be read and was skipped.";

    internal static string FormatIsNotValidUtf8AndWasSkipped(string pathText)
        => $"{pathText} is not valid UTF-8 and was skipped.";

    internal static string FormatTheFrontmatterOfCouldNotBeReadSoItsTagsWereNotMatched(string pathText)
        => $"The frontmatter of {pathText} could not be read, so its tags were not matched.";

    internal static string FormatHasMoreThanOneSectionNamedNoneWasReturned(string pathText, string valueText)
        => $"{pathText} has more than one section named {valueText}. None was returned.";

    internal static string FormatWithinIsNotAKnownRegion(string valueText)
        => $"--within {valueText} is not a known region.";

    internal static string FormatIsNotASourceIdOrAPathUnderAgents(string optionText, string valueText, string? mainRoot)
        => mainRoot is null ? $"{optionText} {valueText} is not a source ID or a path under .agents."
            : $"{optionText} {valueText} is not a source ID or an exact source path in this workspace.";
}
