using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

/// <summary>
/// Removes one comment link. A comment that holds nothing but comment links goes with them, and other text in a
/// comment stays. The plain-docs Interface contract's Comment Links section defines both.
/// </summary>
internal static class StripCommentEdits
{
    // The markers are the positions of every comment link in the document.
    internal static StripDocumentEdits Read(string path, string source, int marker, IReadOnlySet<int> markers)
    {
        var start = source.LastIndexOf(SourceCommentLinkReader.HtmlOpen, marker, StringComparison.Ordinal);
        var close = source.IndexOf(SourceCommentLinkReader.HtmlClose, marker, StringComparison.Ordinal);
        if (start < 0 || close < 0)
        {
            return Keep(path, source, marker, $"it has no closing {SourceCommentLinkReader.HtmlClose}");
        }

        var lines = ReadLines(source, start + SourceCommentLinkReader.HtmlOpen.Length, close);
        bool HoldsNoOtherText(MarkdownTextSpan line)
            => StripSourceLines.IsBlank(source, line.Start, line.End) || markers.Any(position => position >= line.Start && position < line.End);
        if (lines.All(HoldsNoOtherText))
        {
            return Remove(WholeComment(source, start, close + SourceCommentLinkReader.HtmlClose.Length));
        }

        // A marker with its description is one line. Text on the line below may be the rest of the description,
        // and the first and last lines also hold the comment's own delimiters.
        var index = lines.FindIndex(line => marker >= line.Start && marker < line.End);
        return index > 0 && index < lines.Count - 1 && HoldsNoOtherText(lines[index + 1])
            ? Remove(new StripTextEdit(lines[index].Start, lines[index].End, string.Empty, StripRewritePart.Links))
            : Keep(path, source, start, "it holds other text next to its link");
    }

    // A comment alone on its lines takes those lines with it.
    private static StripTextEdit WholeComment(string source, int start, int end)
    {
        var lineStart = StripSourceLines.LineStart(source, start);
        var lineEnd = StripSourceLines.NextLineStart(source, end);
        return StripSourceLines.IsBlank(source, lineStart, start) && StripSourceLines.IsBlank(source, end, lineEnd)
            ? new StripTextEdit(lineStart, lineEnd, string.Empty, StripRewritePart.Links)
            : new StripTextEdit(start, end, string.Empty, StripRewritePart.Links);
    }

    // The last line is the part before the closing delimiter, which is empty when that stands on a line of its own.
    private static List<MarkdownTextSpan> ReadLines(string source, int start, int end)
    {
        var lines = new List<MarkdownTextSpan>();
        for (var next = StripSourceLines.NextLineStart(source, start); next <= end; next = StripSourceLines.NextLineStart(source, start))
        {
            lines.Add(new MarkdownTextSpan(start, next - start));
            start = next;
        }

        lines.Add(new MarkdownTextSpan(start, end - start));
        return lines;
    }

    private static StripDocumentEdits Remove(StripTextEdit edit) => new([edit], []);

    private static StripDocumentEdits Keep(string path, string source, int position, string because)
        => new([], [StripResultFactory.Info(StripFindingCode.DocumentUnsupported,
            $"Kept the comment on line {StripSourceLines.LineNumber(source, position)} of '{path}' because {because}.", path)]);
}
