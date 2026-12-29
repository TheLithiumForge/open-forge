using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Shared.RouteScaffolding;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping;

internal enum StripManagedSectionState
{
    Absent,
    Removed,
    Emptied,
    Invalid,
}

internal sealed record StripManagedSectionRemoval(StripManagedSectionState State, ImmutableArray<byte> Bytes);

/// <summary>The Entries section of a list that is the user's own file.</summary>
internal sealed record StripListSection(StripTextEdit Edit, bool IsGenerated);

internal enum StripEntrypointShape
{
    Uncertain,
    Scaffold,
    EditedEntries,
    Navigation,
}

/// <summary>
/// Checks candidate entrypoints against the generated formats and finds managed sections in root hosts.
/// </summary>
internal static class StripDocumentShapes
{
    private const string LevelOneHeadingPrefix = "# ";
    private const char DefinitionTerminator = '.';
    private static readonly UTF8Encoding Utf8 = new(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

    internal static StripEntrypointShape ReadEntrypoint(StripRemovalInput input, StripDocument document)
    {
        var facts = new MarkdownDocumentParser().Parse(document.Source);
        var metadata = new FrameworkDocumentMetadataParser().Parse(facts, FrameworkMetadataReadScope.RoutedSource);
        if (metadata is not { State: FrameworkDocumentMetadataState.Complete, Metadata: { } values }
            || facts.Frontmatter.BodyStart is not { } bodyStart)
        {
            return StripEntrypointShape.Uncertain;
        }

        // One edit that reaches the body takes the whole block, so it holds nothing but Open Forge's keys.
        var frontmatter = StripMetadataEdits.Read(document.Path, facts);
        if (frontmatter.Edits is not [{ End: var end }] || end < bodyStart)
        {
            return StripEntrypointShape.Uncertain;
        }

        var source = document.Source;
        if (facts.GeneratedRegion is not { State: MarkdownGeneratedRegionState.Complete, RegionSpan: { } section, EntriesBlock: { } block })
        {
            return StripEntrypointShape.Uncertain;
        }

        var generated = HasOnlyGeneratedSection(input, document.Path, facts);
        source = string.Concat(source.AsSpan(0, section.Start), source.AsSpan(section.End));
        var lines = source[bodyStart..]
            .Split('\n')
            .Select(line => line.TrimEnd())
            .Where(line => line.Length > 0)
            .ToArray();
        if (lines.Length == 0 || !lines[0].StartsWith(LevelOneHeadingPrefix, StringComparison.Ordinal))
        {
            return StripEntrypointShape.Uncertain;
        }

        // An older name such as index.md can also be a handwritten list with document metadata.
        if (lines.Length == 1 && block.Exists && generated
            && !SourceFormClassifier.IsCompatibilityFileName(SourceLogicalPath.ReadFileName(document.Path)))
        {
            return StripEntrypointShape.Navigation;
        }

        if (lines.Length is not (3 or 4)
            || lines[^2] != RouteScaffoldComposer.AxiomsHeading
            || lines[^1] != RouteScaffoldComposer.InheritedAxiomsMarker
            || lines.Length == 4 && lines[1] != values.Description + DefinitionTerminator)
        {
            return StripEntrypointShape.Uncertain;
        }

        return generated ? StripEntrypointShape.Scaffold : StripEntrypointShape.EditedEntries;
    }

    /// <summary>
    /// The section to take out of a list that is the user's own file, such as a README. Null without exactly one section.
    /// </summary>
    internal static StripListSection? ReadOwnList(StripRemovalInput input, StripDocument document)
    {
        var facts = new MarkdownDocumentParser().Parse(document.Source);
        if (facts.GeneratedRegion is not { State: MarkdownGeneratedRegionState.Complete, RegionSpan: { } section })
        {
            return null;
        }

        // Index puts one empty line between the text and a section it adds at the end. Further ones are the user's.
        var source = document.Source;
        var (start, end) = (section.Start, section.End);
        if (StripSourceLines.IsBlank(source, end, source.Length))
        {
            end = source.Length;
            var previous = StripSourceLines.LineStart(source, Math.Max(start - 1, 0));
            if (StripSourceLines.IsBlank(source, previous, start))
            {
                start = previous;
            }
        }

        return new StripListSection(new StripTextEdit(start, end, string.Empty, StripRewritePart.Entrypoints), HasOnlyGeneratedSection(input, document.Path, facts));
    }

    // The Markdown list span includes adjacent handwritten bullets, so each row in it is checked too.
    private static bool HasOnlyGeneratedSection(StripRemovalInput input, string path, MarkdownDocumentFacts facts)
        => facts.GeneratedRegion is { ContentSpan: { } content, EntriesBlock.Span: { } block }
            && StripSourceLines.IsBlank(facts.Source, content.Start, block.Start)
            && StripSourceLines.IsBlank(facts.Source, block.End, content.End)
            && HasOnlyGeneratedEntries(input, path, facts);

    /// <summary>
    /// Whether the Entries list holds nothing but Open Forge's own rows. The user can write the same form, also for a
    /// document in the same folder, so only an exact row counts. A document without the section has none to lose.
    /// </summary>
    internal static bool HasOnlyGeneratedEntries(StripRemovalInput input, string path, MarkdownDocumentFacts facts)
    {
        var entries = SourceGeneratedEntriesParser.Parse(facts);
        if (entries.State != SourceGeneratedEntriesState.Complete || facts.GeneratedRegion.EntriesBlock is not { } block)
        {
            return entries.State == SourceGeneratedEntriesState.Absent;
        }

        var rows = entries.Entries
            .Where(entry => path == input.Layout.LoaderPath && ReadRegistered(input, entry.Destination) is not null)
            .Select(entry => facts.Source[entry.Span.Start..entry.Span.End])
            .Concat(input.Lists.GeneratedRows[path])
            .Append(MarkdownEntriesSectionReader.EmptyEntry)
            .ToHashSet(StringComparer.Ordinal);

        // Reading the entries may pass over a line that isn't a row. That line is the user's own, so every line counts here.
        return facts.Source[block.Span.Start..block.Span.End]
            .Split('\n')
            .Select(line => line.TrimEnd('\r'))
            .All(line => string.IsNullOrWhiteSpace(line) || rows.Contains(line));
    }

    /// <summary>The loader's lines for what the user included, as far as their words or conditions come from the user.</summary>
    internal static IReadOnlyList<StripIncludedLine> ReadIncludedLines(StripRemovalInput input, string loader)
    {
        var lines = new List<StripIncludedLine>();
        foreach (var entry in SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(loader)).Entries)
        {
            if (ReadRegistered(input, entry.Destination) is { } path
                && (entry.Tags.Count > 0 || entry.ApplyTo.Count > 0 || entry.Description != ReadDescription(input, path)))
            {
                lines.Add(new StripIncludedLine(entry.Description, path));
            }
        }

        return lines;
    }

    // Without options, route include takes the words for a folder from its catalogue.
    private static string? ReadDescription(StripRemovalInput input, string path)
        => input.Documents.FirstOrDefault(document => document.Path == path) is { } catalogue && SourceFormClassifier.TryClassify(input.Layout, path, out var form)
            ? new SourceAuthoredMetadataParser().Parse(new MarkdownDocumentParser().Parse(catalogue.Source), form).Description : null;

    // Route include writes the loader's rows for documents and folders outside the main root and registers each one.
    private static string? ReadRegistered(StripRemovalInput input, string rawDestination)
    {
        var target = SourceLinkDestinationResolver.ReadLocalDestination(input.Request.Workspace.LexicalRoot, input.Layout.LoaderPath, rawDestination).CanonicalPath;
        return target is not null && (input.LayoutRead.Settings.Document.Roots.Contains(target)
            || input.Layout.OutsideRoutes.Any(route => route.CataloguePath == target)) ? target : null;
    }

    internal static StripManagedSectionRemoval RemoveManagedSection(string source)
    {
        var facts = new MarkdownDocumentParser().Parse(source);
        if (facts.ManagedHost.State == MarkdownManagedHostState.Absent)
        {
            return new StripManagedSectionRemoval(StripManagedSectionState.Absent, []);
        }

        if (facts.ManagedHost is not { State: MarkdownManagedHostState.Present, Span: { } span })
        {
            return new StripManagedSectionRemoval(StripManagedSectionState.Invalid, []);
        }

        var start = span.Start;
        int end;
        if (StripSourceLines.IsBlank(source, span.End, source.Length))
        {
            end = source.Length;
            start = StripSourceLines.BackOverBlankLines(source, start, 0);
        }
        else
        {
            end = StripSourceLines.ForwardOverBlankLines(source, span.End);
        }

        var remaining = string.Concat(source.AsSpan(0, start), source.AsSpan(end));
        return string.IsNullOrWhiteSpace(remaining)
            ? new StripManagedSectionRemoval(StripManagedSectionState.Emptied, [])
            : new StripManagedSectionRemoval(StripManagedSectionState.Removed, [.. Utf8.GetBytes(remaining)]);
    }
}
