using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

/// <summary>
/// Removes one comment link and keeps its words in the comment. A comment without any words goes with its links.
/// The plain-docs Interface contract's Comment Links section defines both.
/// </summary>
internal static class StripCommentEdits
{
    // The wordless markers are the positions of the document's comment links that have no words.
    internal static StripDocumentEdits Read(string path, string source, SourceAuthoredLink link, IReadOnlySet<int> wordless)
    {
        var marker = link.Span.Start;
        var start = source.LastIndexOf(SourceCommentLinkReader.HtmlOpen, marker, StringComparison.Ordinal);
        var close = source.IndexOf(SourceCommentLinkReader.HtmlClose, marker, StringComparison.Ordinal);
        if (start < 0 || close < 0)
        {
            return Keep(path, source, marker, $"it has no closing {SourceCommentLinkReader.HtmlClose}");
        }

        if (SourceCommentDetachment.Read(source, link) is not { } detached)
        {
            return Keep(path, source, marker, "its words would become another link");
        }

        if (SourceCommentDetachment.HasWords(link))
        {
            return Remove(new StripTextEdit(detached.Start, detached.End, string.Empty, StripRewritePart.Links));
        }

        var lines = ReadLines(source, start + SourceCommentLinkReader.HtmlOpen.Length, close);
        bool HoldsNoWords(MarkdownTextSpan line)
            => StripSourceLines.IsBlank(source, line.Start, line.End) || wordless.Any(position => position >= line.Start && position < line.End);
        if (lines.All(HoldsNoWords))
        {
            return Remove(WholeComment(source, start, close + SourceCommentLinkReader.HtmlClose.Length));
        }

        // The first and last lines also hold the comment's own delimiters, so only a line between them goes as a whole.
        var index = lines.FindIndex(line => marker >= line.Start && marker < line.End);
        return Remove(index > 0 && index < lines.Count - 1
            ? new StripTextEdit(lines[index].Start, lines[index].End, string.Empty, StripRewritePart.Links)
            : new StripTextEdit(detached.Start, detached.End, string.Empty, StripRewritePart.Links));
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
