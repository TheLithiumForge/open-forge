using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

internal sealed record StripDocumentRewrite(ImmutableArray<byte> Bytes, ImmutableArray<StripRewritePart> Parts, ImmutableArray<StripFinding> Findings)
{
    internal bool Changed => !Parts.IsEmpty;

    internal int LinksWithoutTarget { get; init; }

    internal bool KeepsTags { get; init; }
}

/// <summary>
/// Plans every selected part for one document against its original source, then
/// applies the non-overlapping edits from the end so spans never shift.
/// </summary>
internal sealed class StripDocumentEditor
{
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    private readonly MarkdownDocumentParser _parser = new();

    // The list is the Entries section the selection takes out of this document. Null when it takes none.
    internal StripDocumentRewrite Edit(StripDocument document, StripRequest request, StripTextEdit? list, StripLinkContext links)
    {
        var facts = _parser.Parse(document.Source);
        var parts = Read(document, request, list, links, facts).ToArray();
        var findings = parts.SelectMany(part => part.Findings).ToImmutableArray();
        var ordered = parts.SelectMany(part => part.Edits).OrderBy(edit => edit.Start).ThenByDescending(edit => edit.End).ToList();
        var kept = new List<StripTextEdit>();
        foreach (var edit in ordered)
        {
            if (kept.Any(existing => existing.Contains(edit)))
            {
                continue;
            }

            if (kept.Count > 0 && kept[^1].End > edit.Start)
            {
                return new StripDocumentRewrite(document.Snapshot.Bytes, [], [StripResultFactory.Info(StripFindingCode.DocumentUnsupported,
                    $"Kept '{document.Path}' as it is because two of its edits overlap.", document.Path)]);
            }

            kept.Add(edit);
        }

        var unchanged = new StripDocumentRewrite(document.Snapshot.Bytes, [], findings)
        {
            LinksWithoutTarget = parts.Sum(part => part.LinksWithoutTarget),
            KeepsTags = parts.Any(part => part.KeepsTags),
        };
        if (kept.Count == 0)
        {
            return unchanged;
        }

        var text = new StringBuilder(document.Source);
        for (var index = kept.Count - 1; index >= 0; index--)
        {
            var edit = kept[index];
            text.Remove(edit.Start, edit.End - edit.Start).Insert(edit.Start, edit.Replacement);
        }

        var bytes = Utf8.GetBytes(text.ToString());
        return bytes.AsSpan().SequenceEqual(document.Snapshot.Bytes.AsSpan())
            ? unchanged
            : unchanged with { Bytes = [.. bytes], Parts = [.. kept.Select(edit => edit.Part).Distinct().Order()] };
    }

    private static IEnumerable<StripDocumentEdits> Read(
        StripDocument document,
        StripRequest request,
        StripTextEdit? list,
        StripLinkContext links,
        MarkdownDocumentFacts facts)
    {
        // frontmatter removes the whole block, so it wins over metadata.
        if (request.Includes(StripPart.Frontmatter))
        {
            yield return StripFrontmatterEdits.Read(document.Path, facts);
        }
        else if (request.Includes(StripPart.Metadata))
        {
            yield return StripMetadataEdits.Read(document.Path, facts);
        }

        if (list is not null)
        {
            yield return new StripDocumentEdits([list], []);
        }

        yield return StripLinkEdits.Read(links with { Removed = list }, facts);
    }
}
