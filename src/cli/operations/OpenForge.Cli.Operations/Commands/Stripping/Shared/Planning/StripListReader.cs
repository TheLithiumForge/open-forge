using System.Text;
using OpenForge.Cli.Core.Commands.Shared.RouteScaffolding;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Distribution;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Content;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Sources;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Completion;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes.Models;
using OpenForge.Cli.Core.Framework.Sources.Reading;
using OpenForge.Cli.Core.Framework.Sources.Sharing;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

/// <summary>
/// Reads which files list their folder, and the exact Entries rows in them that are Open Forge's own: the ones the pages give
/// now and the ones this version ships. The uninstall Interface contract's Rows Under Entries section defines both.
/// </summary>
internal static class StripListReader
{
    internal static async ValueTask<StripLists> ReadAsync(
        PhysicalPathResolver resolver, WorkspaceLayout layout, WorkspaceLayoutRead read, CancellationToken token)
    {
        var inspection = await new RouteSourceInspector(new SourceReadSessionReader(resolver), resolver).ReadAsync(layout, token).ConfigureAwait(false);
        var sharing = new SourceSharing(read.Ownership.Document.Framework?.GitIgnoredRoutes ?? []);
        var catalogues = new RouteDoctorGeneratedNavigationReader().Read(inspection, sharing, fromPagesOnly: true);
        var pages = RouteGeneratedNavigationProjection.IndexSources(inspection.Sources);
        return new StripLists
        {
            Layout = layout,
            Entrypoints = inspection.Catalogue.Sources.Where(source => SourceFormClassifier.IsEntrypoint(source.Base.Form))
                .Select(source => source.Base.CanonicalPath).ToHashSet(StringComparer.Ordinal),
            Descriptions = inspection.Sources.Where(source => source.AuthoredMetadata.Description is not null)
                .ToDictionary(source => source.Source.Base.CanonicalPath, source => source.AuthoredMetadata.Description!, StringComparer.Ordinal),
            RepeatsMetadata = catalogues.Where(catalogue => catalogue.ExpectedEntries.Any(entry => IsOnlyInMetadata(layout, entry, pages[entry.CanonicalPath])))
                .Select(catalogue => catalogue.Path).ToHashSet(StringComparer.Ordinal),
            GeneratedRows = catalogues.SelectMany(catalogue => catalogue.ExpectedEntries.Select(entry => (catalogue.Path, entry.Line)))
                .Concat(ReadShipped(layout, read))
                .ToLookup(row => row.Path, row => row.Line, StringComparer.Ordinal),
        };
    }

    private static bool IsOnlyInMetadata(WorkspaceLayout layout, GeneratedNavigationEntry entry, RouteSourceObservation page)
        => page.Document is { } document
            && entry.Description != FrameworkMetadataDescriptionDeriver.ReadHeading(document)
            && entry.Description != FrameworkMetadataDescriptionDeriver.ReadFileName(entry.CanonicalPath)
            && entry.Description != RouteScaffoldComposer.DefaultDescription(layout, SourceLogicalPath.ReadParent(entry.CanonicalPath));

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
