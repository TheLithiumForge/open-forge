using System.Text;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Distribution;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Content;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Sources;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes;
using OpenForge.Cli.Core.Framework.Sources.Reading;
using OpenForge.Cli.Core.Framework.Sources.Sharing;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

/// <summary>
/// Reads which files list their folder, and the exact Entries rows in them that are Open Forge's own: the ones index would
/// write now and the ones this version ships. The uninstall Interface contract's Rows Under Entries section defines both.
/// </summary>
internal static class StripListReader
{
    internal static async ValueTask<StripLists> ReadAsync(
        PhysicalPathResolver resolver, WorkspaceLayout layout, WorkspaceLayoutRead read, CancellationToken token)
    {
        var inspection = await new RouteSourceInspector(new SourceReadSessionReader(resolver), resolver).ReadAsync(layout, token).ConfigureAwait(false);
        var sharing = new SourceSharing(read.Ownership.Document.Framework?.GitIgnoredRoutes ?? []);
        // Index keeps the row that a page it can't read already has, whoever wrote it. So that row says nothing here.
        var unreadable = inspection.Sources
            .Where(source => source.AuthoredMetadata.State == SourceAuthoredMetadataState.Malformed || source.AuthoredMetadata.ApplyTo.State == ApplyToMetadataState.Invalid)
            .Select(source => source.Source.Base.CanonicalPath).ToHashSet(StringComparer.Ordinal);
        return new StripLists
        {
            Layout = layout,
            Entrypoints = inspection.Catalogue.Sources.Where(source => SourceFormClassifier.IsEntrypoint(source.Base.Form))
                .Select(source => source.Base.CanonicalPath).ToHashSet(StringComparer.Ordinal),
            Descriptions = inspection.Sources.Where(source => source.AuthoredMetadata.Description is not null)
                .ToDictionary(source => source.Source.Base.CanonicalPath, source => source.AuthoredMetadata.Description!, StringComparer.Ordinal),
            GeneratedRows = new RouteDoctorGeneratedNavigationReader().Read(inspection, sharing, requireReadablePages: false)
                .SelectMany(catalogue => catalogue.ExpectedEntries.Where(entry => !unreadable.Contains(entry.Source.Base.CanonicalPath))
                    .Select(entry => (catalogue.Path, entry.Line)))
                .Concat(ReadShipped(layout, read))
                .ToLookup(row => row.Path, row => row.Line, StringComparer.Ordinal),
        };
    }

    // A shipped row can lead to a file that is gone, by hand or in a run that stopped part way. Index would drop it now.
    private static IEnumerable<(string Path, string Line)> ReadShipped(WorkspaceLayout layout, WorkspaceLayoutRead read)
    {
        if (read.Ownership.Document.Framework is not { } framework || EmbeddedFrameworkPayloadReader.Read().Payload is not { } payload)
        {
            yield break;
        }

        foreach (var path in framework.Paths)
        {
            if (FrameworkSourceAlignment.ReadAsset(layout, path, payload) is not { } asset
                || WorkspacePayloadRenderer.Render(layout, asset.Path, asset.Bytes.AsMemory(), read.Settings.Document.Frontmatter).Bytes is not { } bytes)
            {
                continue;
            }

            var facts = new MarkdownDocumentParser().Parse(Encoding.UTF8.GetString(bytes.Span));
            foreach (var entry in SourceGeneratedEntriesParser.Parse(facts).Entries)
            {
                yield return (path, facts.Source[entry.Span.Start..entry.Span.End]);
            }
        }
    }
}
