using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Inline;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Sources.Shared.Destinations;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

/// <summary>The facts one document's link pass needs.</summary>
internal sealed record StripLinkContext
{
    public required string LexicalRoot { get; init; }

    public required string Path { get; init; }

    public required bool StripLinks { get; init; }

    // Maps a canonical path to where it lives after flatten. Unmoved paths map to themselves.
    public required Func<string, string> Moved { get; init; }

    // Whether the plan removes the file or folder at a canonical path.
    public required Func<string, bool> IsGone { get; init; }

    // Another part takes this text out, together with the links in it.
    public StripTextEdit? Removed { get; init; }
}

/// <summary>
/// Turns links to documents into their text, removes the comments that hold comment links, and
/// rebases kept links whose source or target moved. The plain-docs Interface contract's links part and
/// flatten define all three.
/// </summary>
internal static class StripLinkEdits
{
    private const string ParentPrefix = "../";
    private const string CurrentPrefix = "./";

    internal static StripDocumentEdits Read(StripLinkContext context, MarkdownDocumentFacts facts)
    {
        if (context.StripLinks && facts.Frontmatter.State == MarkdownFrontmatterState.Unavailable)
        {
            // Without the end of its opening block nothing says where the text with the links starts.
            return new StripDocumentEdits([], [StripResultFactory.Info(StripFindingCode.DocumentUnsupported,
                $"Kept any links in '{context.Path}' because its opening --- block has no closing line.", context.Path)]);
        }

        var edits = new List<StripTextEdit>();
        var findings = new List<StripFinding>();
        var definitionUses = new Dictionary<int, DefinitionUse>();
        var kept = new KeptLinks(context, facts.Source, edits);
        var links = SourceAuthoredLinkReader.Read(context.Path, facts);
        var markers = links.Where(link => link.IsComment).Select(link => link.Span.Start).ToHashSet();
        foreach (var link in links)
        {
            if (context.Removed is { } removed && link.Span.Start >= removed.Start && link.Span.End <= removed.End)
            {
                continue;
            }

            if (link.IsComment)
            {
                if (context.StripLinks)
                {
                    var comment = StripCommentEdits.Read(context.Path, facts.Source, link.Span.Start, markers);
                    edits.AddRange(comment.Edits);
                    findings.AddRange(comment.Findings);
                    if (comment.Findings.IsEmpty)
                    {
                        continue;
                    }
                }

                kept.Rebase(link.Link, isComment: true);
                continue;
            }

            if (link.Link.Form == MarkdownLinkForm.Autolink)
            {
                continue;
            }

            var reference = link.Link.Form == MarkdownLinkForm.Reference && link.DestinationSpan is not null;
            DefinitionUse? use = null;
            if (reference)
            {
                var key = link.DestinationSpan!.Start;
                if (!definitionUses.TryGetValue(key, out use))
                {
                    use = new DefinitionUse(link.Link.DefinitionSpan);
                    definitionUses.Add(key, use);
                }

                use.Total++;
            }

            var strips = context.StripLinks && IsDocumentLink(context, link.RawDestination);
            if (strips && link.Link.LabelSpan is { } label)
            {
                // The link keeps its text by losing the source around it, so an edit inside the text, such as the
                // flatten relink of an image, still applies.
                edits.Add(new StripTextEdit(link.Span.Start, label.Start, string.Empty, StripRewritePart.Links));
                edits.Add(new StripTextEdit(label.End, link.Span.End, string.Empty, StripRewritePart.Links));
                if (use is not null)
                {
                    use.Stripped++;
                }

                continue;
            }

            if (strips)
            {
                findings.Add(StripResultFactory.Info(StripFindingCode.DocumentUnsupported,
                    $"Kept the link on line {StripSourceLines.LineNumber(facts.Source, link.Span.Start)} of '{context.Path}' because its text can't be read.", context.Path));
            }

            kept.Rebase(link.Link, isComment: false);
        }

        foreach (var image in facts.Images)
        {
            // The image stays, so it still needs a definition it shares with a stripped link.
            if (image.Form == MarkdownLinkForm.Reference && image.DestinationSpan is { } destination && definitionUses.TryGetValue(destination.Start, out var shared))
            {
                shared.Total++;
            }

            kept.Rebase(image, isComment: false);
        }

        // A definition goes with the whole lines it spans, its title included when the parser reads one.
        var unused = definitionUses.Values.Where(use => use.Total == use.Stripped).Select(use => use.Definition).OfType<MarkdownTextSpan>();
        foreach (var definition in unused.OrderBy(definition => definition.Start))
        {
            var start = StripSourceLines.LineStart(facts.Source, definition.Start);
            var end = StripSourceLines.NextLineStart(facts.Source, definition.End);
            edits.RemoveAll(edit => edit.Start >= start && edit.End <= end);
            edits.Add(new StripTextEdit(start, end, string.Empty, StripRewritePart.Links));
        }

        // Several links in one comment that stays are one line in the report.
        return new StripDocumentEdits(edits, [.. findings.DistinctBy(finding => finding.Message)]) { LinksWithoutTarget = kept.WithoutTarget };
    }

    private static bool IsDocumentLink(StripLinkContext context, string raw)
    {
        var destination = SourceLinkDestinationResolver.ReadLocalDestination(context.LexicalRoot, context.Path, raw);
        if (destination is not { Kind: SourceLocalDestinationKind.Local, CanonicalPath: { } path })
        {
            return false;
        }

        return destination.IsFragmentOnly
            || path.EndsWith(SourceFormClassifier.MarkdownExtension, StringComparison.Ordinal)
            || destination.LexicalPath is { } lexical && Directory.Exists(lexical);
    }

    private static string Encode(string path)
        => path.Any(character => char.IsWhiteSpace(character) || character is '(' or ')' or '<' or '>' or '%' or '#' or '?' or '\\')
            ? SourceDestinationEncoder.EncodePath(path)
            : path;

    private static string Parent(string path)
    {
        var slash = path.LastIndexOf('/');
        return slash < 0 ? string.Empty : path[..slash];
    }

    // Points each kept link at the place its target has after flatten, and counts those whose target the plan removes.
    private sealed class KeptLinks(StripLinkContext context, string source, List<StripTextEdit> edits)
    {
        private readonly HashSet<int> _seen = [];

        internal int WithoutTarget { get; private set; }

        internal void Rebase(MarkdownLinkFact link, bool isComment)
        {
            if (link.DestinationSpan is not { } span || !_seen.Add(span.Start))
            {
                return;
            }

            var destination = SourceLinkDestinationResolver.ReadLocalDestination(context.LexicalRoot, context.Path, link.RawDestination, isComment);
            if (destination is not { Kind: SourceLocalDestinationKind.Local, CanonicalPath: { } target } || destination.IsFragmentOnly)
            {
                return;
            }

            var from = context.Moved(context.Path);
            var to = context.Moved(target);
            if (context.IsGone(to))
            {
                WithoutTarget++;
            }

            if (from == context.Path && to == target)
            {
                return;
            }

            var rootRelative = isComment
                && !link.RawDestination.StartsWith(CurrentPrefix, StringComparison.Ordinal)
                && !link.RawDestination.StartsWith(ParentPrefix, StringComparison.Ordinal);
            var path = rootRelative ? to : RelativePath(Parent(from), to);
            if (isComment && !rootRelative && !path.StartsWith(ParentPrefix, StringComparison.Ordinal))
            {
                path = CurrentPrefix + path;
            }

            var hash = link.RawDestination.IndexOf('#');
            var rawPath = hash >= 0 ? link.RawDestination[..hash] : link.RawDestination;
            if (rawPath.EndsWith('/') && !path.EndsWith('/'))
            {
                path += "/";
            }

            var original = source[span.Start..span.End];
            var replacement = Encode(path) + destination.Suffix;
            if (original.Length >= 2 && original[0] == '<' && original[^1] == '>')
            {
                replacement = $"<{replacement}>";
            }

            if (!string.Equals(original, replacement, StringComparison.Ordinal))
            {
                edits.Add(new StripTextEdit(span.Start, span.End, replacement, StripRewritePart.Relink));
            }
        }
    }

    private sealed class DefinitionUse(MarkdownTextSpan? definition)
    {
        internal MarkdownTextSpan? Definition { get; } = definition;

        internal int Total { get; set; }

        internal int Stripped { get; set; }
    }

    // The plain relative path between two canonical workspace paths.
    internal static string RelativePath(string fromDirectory, string toPath)
    {
        var from = fromDirectory.Length == 0 ? [] : fromDirectory.Split('/');
        var to = toPath.Split('/');
        var common = 0;
        while (common < from.Length && common < to.Length - 1 && string.Equals(from[common], to[common], StringComparison.Ordinal))
        {
            common++;
        }

        return string.Concat(Enumerable.Repeat(ParentPrefix, from.Length - common)) + string.Join('/', to[common..]);
    }
}
