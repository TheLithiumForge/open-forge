using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Inline;
using OpenForge.Cli.Core.Framework.Sources.Models.References;

namespace OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;

/// <summary>
/// Takes a comment link out of a Markdown comment and keeps its words. The source-references contract's Comment Links
/// section defines the rule: the marker and the path go, and the rest of the comment stays as its author wrote it.
/// </summary>
internal static class SourceCommentDetachment
{
    private const string Spaces = " \t";

    internal static bool HasWords(SourceAuthoredLink link) => link.Label.State == MarkdownLinkLabelState.Supported;

    // The marker, the path and the space before the words. Null when the words would be read as a link of their own.
    internal static MarkdownTextSpan? Read(string source, SourceAuthoredLink link)
    {
        if (link.DestinationSpan is not { } destination)
        {
            return null;
        }

        if (!HasWords(link))
        {
            return ReadWordless(source, link.Span.Start, destination.End);
        }

        var words = destination.End;
        while (char.IsWhiteSpace(source[words]))
        {
            words++;
        }

        return SourceCommentLinkReader.FindMarker(source, words, link.Span.End) is not null
            ? null
            : new MarkdownTextSpan(link.Span.Start, words - link.Span.Start);
    }

    // A comment on one line that holds nothing but this link goes as a whole.
    private static MarkdownTextSpan ReadWordless(string source, int start, int end)
    {
        var open = source.AsSpan(0, start).TrimEnd(Spaces).Length;
        var close = source.Length - source.AsSpan(end).TrimStart(Spaces).Length;
        return source.AsSpan(0, open).EndsWith(SourceCommentLinkReader.HtmlOpen, StringComparison.Ordinal)
            && source.AsSpan(close).StartsWith(SourceCommentLinkReader.HtmlClose, StringComparison.Ordinal)
            ? new MarkdownTextSpan(open - SourceCommentLinkReader.HtmlOpen.Length, close + SourceCommentLinkReader.HtmlClose.Length - open + SourceCommentLinkReader.HtmlOpen.Length)
            : new MarkdownTextSpan(start, end - start);
    }
}
