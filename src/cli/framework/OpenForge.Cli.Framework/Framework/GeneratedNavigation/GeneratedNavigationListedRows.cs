using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries.Models;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;

namespace OpenForge.Cli.Core.Framework.GeneratedNavigation;

/// <summary>Reads the lines of a list that already lead to one page, whoever wrote them.</summary>
internal static class GeneratedNavigationListedRows
{
    /// <summary>
    /// The line that says most about the page: the first with tags or conditions, or else the first. It fills in what the page
    /// itself doesn't say. An ID as the label only stood in for a missing description.
    /// </summary>
    internal static MarkdownEntryRow? Choose(IEnumerable<MarkdownEntryRow> rows, SourceLogicalSource page)
    {
        var told = rows.Where(row => row.Description != page.Identity.AutomaticId).ToArray();
        return told.FirstOrDefault(row => row.Tags.Count > 0 || row.ApplyTo.Count > 0) ?? told.FirstOrDefault();
    }

    /// <summary>The rows of a list by the page each one leads to. A large folder has many of both, so the list is read once.</summary>
    internal static ILookup<string, MarkdownEntryRow> Read(SourceCatalogue catalogue, SourceLogicalSource list, MarkdownDocumentFacts document)
    {
        var rows = new List<(string Page, MarkdownEntryRow Row)>();
        foreach (var line in document.GeneratedRegion.EntriesBlock is { Exists: true } block ? ReadLines(document, block) : [])
        {
            if (MarkdownEntryRowParser.TryParse(line, out var row, out _) && ReadPage(catalogue, list, row.Destination) is { } page) rows.Add((page, row));
        }

        return rows.ToLookup(item => item.Page, item => item.Row, StringComparer.Ordinal);
    }

    /// <summary>The page of the folder that a link in its list leads to, also through a link to the same file.</summary>
    internal static string? ReadPage(SourceCatalogue catalogue, SourceLogicalSource list, string destination)
        => SourceGeneratedDestinationResolver.Resolve(catalogue.Layout, list.Base.CanonicalPath, list.Base.Form == SourceDocumentForm.Loader, destination) is { } reached
            ? catalogue.Aliases.GetValueOrDefault(reached) ?? reached : null;

    internal static string[] ReadLines(MarkdownDocumentFacts document, MarkdownEntriesBlock block)
        => document.Source[block.Span.Start..block.Span.End].Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
}
