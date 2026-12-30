using System.Globalization;

namespace OpenForge.Cli.OutputText.Context;

internal static class ContextPhrases
{
    internal static string FormatCannotReadContext(string trimEndText)
        => $"Cannot read context: {trimEndText}.";

    internal static string FormatContextStoppedBecauseOfAnUnexpectedError(string trimEndText)
        => $"Context stopped because of an unexpected error: {trimEndText}.";

    internal static string FormatFor(string referenceText)
        => $" for {referenceText}";

    internal static string FormatAtDepth(string valueText, string depthText)
        => $"{valueText} at depth {depthText}";

    internal static string FormatContentIsNotAKnownPartUseMetadataPathsFrontmatterHeadingsBodyOrSectionName(string valueText)
        => $"--content {valueText} is not a known part. Use metadata, paths, frontmatter, headings, body, or section:<name>.";

    internal static string FormatTheLinkAtCouldPointToMoreThanOneFileItWasNotFollowed(string locationText)
        => $"The link at {locationText} could point to more than one file. It was not followed.";

    internal static string FormatTheLinkAtPointsOutsideTheWorkspaceItWasNotFollowed(string locationText)
        => $"The link at {locationText} points outside the workspace. It was not followed.";

    internal static string FormatTheStartupFilesCouldNotBeResolved(string reasonText)
        => $"The startup files could not be resolved: {reasonText}.";

    internal static string FormatCouldNotBeReadSoItWasNotIncluded(string pathText)
        => $"{pathText} could not be read, so it was not included.";

    internal static string FormatIsNotValidUtf8SoItWasNotIncluded(string pathText)
        => $"{pathText} is not valid UTF-8, so it was not included.";

    internal static string FormatCouldNotBeParsedAsMarkdownSoItsWasNotProduced(string pathText, string valueText)
        => $"{pathText} could not be parsed as Markdown, so its {valueText} was not produced.";

    internal static string FormatTheLinkAtPointsToWhichDoesNotExistItWasNotFollowed(string locationText, string valueText)
        => $"The link at {locationText} points to {valueText}, which does not exist. It was not followed.";

    internal static string FormatTheLinkAtPointsToWhichHasNoHeadingItWasNotFollowed(string locationText, string pathText, string valueText)
        => $"The link at {locationText} points to {pathText}, which has no heading {valueText}. It was not followed.";

    internal static string FormatTheLinkAtHasAnEncodingThatCannotBeResolvedItWasNotFollowed(string locationText)
        => $"The link at {locationText} has an encoding that cannot be resolved. It was not followed.";

    internal static string FormatTheLinkAtPointsToWhichCouldNotBeReadItWasNotFollowed(string locationText, string pathText)
        => $"The link at {locationText} points to {pathText}, which could not be read. It was not followed.";

    internal static string FormatHasMoreThanOneSectionNamedNoneWasIncluded(string pathText, string valueText)
        => $"{pathText} has more than one section named {valueText}. None was included.";

    internal static string FormatTheLinkAtIsWrittenButTheFileIsNamed(string locationText, string valueText, string pathText)
        => $"The link at {locationText} is written {valueText}, but the file is named {pathText}.";

    internal static string FormatHasNoFrontmatter(string pathText)
        => $"{pathText} has no frontmatter.";
    internal static string FormatLinkLineRangeOutOfRange(string location, string path, string destination)
        => $"The link at {location} selects an invalid line range in {path}: {destination}. It was not followed.";

    internal static string FormatLinkSymbolMissing(string location, string path, string destination)
        => $"The link at {location} selects a missing symbol in {path}: {destination}. It was not followed.";
}
