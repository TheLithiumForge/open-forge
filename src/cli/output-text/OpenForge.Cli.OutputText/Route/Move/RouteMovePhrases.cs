using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Move;

internal static class RouteMovePhrases
{
    internal static string RewriteHeading(int count, string noun, string oldPath, bool preview)
    {
        var present = count == 1 ? "points" : "point";
        return string.Create(global::System.Globalization.CultureInfo.InvariantCulture,
            $"{(preview ? "Would update" : "Updated")} {count} {noun} that {(preview ? present : "pointed")} to the {oldPath}:");
    }

    internal static string RewriteNotStartedHeading(int count, string noun, string oldPath)
        => string.Create(global::System.Globalization.CultureInfo.InvariantCulture,
            $"Did not update {count} {noun} that still {(count == 1 ? "points" : "point")} to the {oldPath}:");

    internal static string RewriteUnconfirmedHeading(int count, string noun)
        => string.Create(global::System.Globalization.CultureInfo.InvariantCulture,
            $"Could not confirm the update of {count} {noun}:");

    internal static string FormatMovedTheRouteTo(string idText, string folderText, string countText, string pluralText)
        => $"Moved the route {idText} to {folderText}  ({countText} {pluralText})";

    internal static string FormatCouldNotBeMovedNothingWasChanged(string idText, string trimSentenceText)
        => $"{idText} could not be moved: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotMove(string referenceText, string trimSentenceText)
        => $"Cannot move {referenceText}: {trimSentenceText}.";

    internal static string FormatWouldMove(string fromText, string toText)
        => $"Would move {fromText} -> {toText}";

    internal static string FormatScannedFound(string filesText, string pluralText, string occurrencesText, string pluralText2)
        => $"{filesText} {pluralText} scanned; {occurrencesText} {pluralText2} found.";

    internal static string FormatIsAnOverwriteFileMoveItsBaseFile(string referenceText)
        => $"{referenceText} is an overwrite file; move its base file.";

    internal static string FormatIsTheLoaderAndCannotBeMoved(string referenceText)
        => $"{referenceText} is the Loader and cannot be moved.";

    internal static string FormatMustBeAnEntrypointPathWhenMovingARoute(string targetText)
        => $"{targetText} must be an entrypoint path when moving a route.";

    internal static string FormatMustBeAMarkdownFilePathUnderAgents(string targetText)
        => $"{targetText} must be a Markdown file path under .agents.";

    internal static string MarkdownDestinationInLayout(string target, string mainRoot)
        => $"{target} must be a Markdown file path in the {mainRoot} context folder or a native Skills route.";

    internal static string FormatContainsAFileThatCannotBeMovedSafely(string folderText, string pathText, string trimSentenceText)
        => $"{folderText} contains a file that cannot be moved safely: {pathText} ({trimSentenceText}).";

    internal static string ReferenceCannotRewriteLocation(string pathText, string lineText, string columnText, string trimSentenceText)
        => $"The link at {pathText}:{lineText}:{columnText} cannot be rewritten safely: {trimSentenceText}.";

    internal static string ReferenceCannotRewritePath(string pathText, string trimSentenceText)
        => $"The link at {pathText} cannot be rewritten safely: {trimSentenceText}.";
}
