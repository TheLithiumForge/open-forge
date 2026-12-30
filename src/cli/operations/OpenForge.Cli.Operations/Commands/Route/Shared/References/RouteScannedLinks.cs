using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References;

namespace OpenForge.Cli.Core.Commands.Route.Shared.References;

/// <summary>
/// The links in one scanned file: Markdown links and comment links in a document, and only comment links in any other
/// file. The Markdown facts of such a file are empty, because its text isn't Markdown.
/// </summary>
internal sealed record RouteScannedLinks(MarkdownDocumentFacts Facts, IReadOnlyList<SourceAuthoredLink> Links, bool IsMarkdown)
{
    internal static RouteScannedLinks Read(MarkdownDocumentParser parser, string path, string text)
    {
        var parsed = parser.Parse(text);
        var markdown = SourceGeneratedDestinationResolver.IsMarkdown(path);
        return new RouteScannedLinks(markdown ? parsed : parser.Parse(string.Empty), SourceAuthoredLinkReader.Read(path, parsed), markdown);
    }
}
