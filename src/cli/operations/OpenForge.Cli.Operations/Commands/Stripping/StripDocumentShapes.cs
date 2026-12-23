using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Shared.RouteScaffolding;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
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

    internal static bool IsEntrypoint(WorkspaceLayout layout, string path)
        => SourceFormClassifier.TryClassify(layout, path, out var form) && SourceFormClassifier.IsEntrypoint(form);

    internal static StripEntrypointShape ReadEntrypoint(StripDocument document)
    {
        var facts = new MarkdownDocumentParser().Parse(document.Source);
        var metadata = new FrameworkDocumentMetadataParser().Parse(facts, FrameworkMetadataReadScope.RoutedSource);
        if (metadata is not { State: FrameworkDocumentMetadataState.Complete, Metadata: { } values }
            || facts.Frontmatter.BodyStart is not { } bodyStart)
        {
            return StripEntrypointShape.Uncertain;
        }

        var frontmatter = StripMetadataEdits.Read(document.Path, facts);
        if (frontmatter.Edits is not [{ End: var end }] || end != bodyStart)
        {
            return StripEntrypointShape.Uncertain;
        }

        var source = document.Source;
        if (facts.GeneratedRegion is not { State: MarkdownGeneratedRegionState.Complete, RegionSpan: { } section, ContentSpan: { } content, EntriesBlock: { } block })
        {
            return StripEntrypointShape.Uncertain;
        }

        // The Markdown list span includes adjacent handwritten bullets. Check each row before setting the list aside.
        var generated = StripSourceLines.IsBlank(source, content.Start, block.Span.Start)
            && StripSourceLines.IsBlank(source, block.Span.End, content.End)
            && SourceGeneratedEntriesParser.Parse(facts).State == SourceGeneratedEntriesState.Complete;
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
