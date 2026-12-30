using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries.Models;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;

namespace OpenForge.Cli.Core.Framework.GeneratedNavigation;

/// <summary>Reads the lines of a list that already lead to one page, whoever wrote them.</summary>
internal static class GeneratedNavigationListedRows
{
    /// <summary>
    /// What the lines say about the page, which fills in what the page itself doesn't say. The first line with tags or
    /// conditions gives the words, or else the first. When several have tags or conditions, all of those count, so what any of
    /// them loads still loads. An ID as the label only stood in for a missing description.
    /// </summary>
    internal static MarkdownEntryRow? Combine(IEnumerable<MarkdownEntryRow> rows, SourceLogicalSource page)
    {
        var told = rows.Where(row => row.Description != page.Identity.AutomaticId).ToArray();
        var declared = told.Where(row => row.Tags.Count > 0 || row.ApplyTo.Count > 0).ToArray();
        return declared.Length < 2
            ? declared.FirstOrDefault() ?? told.FirstOrDefault()
            : new MarkdownEntryRow(declared[0].Description, declared[0].Destination, declared.SelectMany(row => row.Tags).Distinct(StringComparer.Ordinal),
                declared.Any(LoadsForEveryFile) ? [] : declared.SelectMany(row => row.ApplyTo).DistinctBy(pattern => pattern.Text, StringComparer.Ordinal).OrderBy(pattern => pattern.Text, StringComparer.Ordinal));
    }

    /// <summary>What the lines said about when the page loads and its new row doesn't. Null when the row says all of it.</summary>
    internal static GeneratedNavigationLineLoss? ReadLoss(IReadOnlyCollection<MarkdownEntryRow> rows, IReadOnlyList<string> tags, IReadOnlyList<ApplyToPattern> applyTo)
    {
        // Next to a line without a condition, the patterns of another line never limited anything.
        var unlimited = rows.Any(LoadsForEveryFile);
        var everyFile = unlimited && applyTo.Count > 0;
        var loss = new GeneratedNavigationLineLoss(
            [.. rows.SelectMany(row => row.Tags).Where(FrameworkDocumentMetadataTagGrammar.IsRequired).Distinct(StringComparer.Ordinal).Except(tags, StringComparer.Ordinal)],
            unlimited ? [] : [.. rows.SelectMany(row => row.ApplyTo).Select(pattern => pattern.Text).Distinct(StringComparer.OrdinalIgnoreCase)
                .Except(applyTo.Select(pattern => pattern.Text), StringComparer.OrdinalIgnoreCase)])
        {
            EveryFile = everyFile,
            IsLimited = applyTo.Count > 0,
        };
        return everyFile || loss.Tags.Count + loss.ApplyTo.Count > 0 ? loss : null;
    }

    private static bool LoadsForEveryFile(MarkdownEntryRow row) => row.ApplyTo.Count == 0 && row.Tags.Any(FrameworkDocumentMetadataTagGrammar.IsRequired);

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
