using OpenForge.Cli.Core.Framework.Settings.Shared.Observation;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads.Models;
using OpenForge.Cli.Core.Framework.OperationalContributors.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Reading;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes.Models;
using OpenForge.Cli.Core.Framework.Sources.Reading;
using OpenForge.Cli.Core.Framework.Sources.Routing;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes;

internal sealed class RouteSourceInspector
{
    internal const int MaximumConcurrentSources = 8;
    private readonly FrameworkDocumentMetadataParser _frameworkMetadataParser = new();
    private readonly PhysicalPathResolver _physicalPathResolver;
    private readonly SourceAuthoredMetadataParser _sourceMetadataParser = new();
    private readonly SourceReadSessionReader _sessionReader;

    internal RouteSourceInspector(
        SourceReadSessionReader sessionReader,
        PhysicalPathResolver physicalPathResolver)
    {
        _sessionReader = sessionReader;
        _physicalPathResolver = physicalPathResolver;
    }

    internal async ValueTask<RouteSourceInspection> ReadAsync(
        WorkspaceLayout layout,
        CancellationToken cancellationToken)
    {
        var session = await _sessionReader.ReadAsync(layout, cancellationToken).ConfigureAwait(false);
        var routes = await new SourceRouteFactsResolver(reportMissingEntriesSeparately: true)
            .ResolveAsync(
                new SourceRouteFactsRequest(session.Catalogue, session.Catalogue.SelectAll()),
                session.DocumentReader,
                cancellationToken)
            .ConfigureAwait(false);
        var sources = new RouteSourceObservation[session.Catalogue.Sources.Count];
        await Parallel.ForEachAsync(Enumerable.Range(0, sources.Length), new ParallelOptions
        {
            MaxDegreeOfParallelism = MaximumConcurrentSources,
        }, async (index, _) =>
        {
            sources[index] = await ReadSourceAsync(session.Catalogue.Sources[index], session.DocumentReader, cancellationToken)
                .ConfigureAwait(false);
        }).ConfigureAwait(false);

        var entry = await ReadWorkspaceEntryAsync(layout.Workspace, cancellationToken).ConfigureAwait(false);
        return new RouteSourceInspection
        {
            Session = session,
            Catalogue = session.Catalogue,
            Routes = routes,
            WorkspaceEntry = entry.Layer,
            Sources = sources,
            State = RouteSourceInspectionPolicy.ReadViewState(
                session.Catalogue,
                routes,
                entry,
                sources),
        };
    }

    private async ValueTask<RouteSourceObservation> ReadSourceAsync(
        SourceLogicalSource source,
        SourceDocumentReader reader,
        CancellationToken cancellationToken)
    {
        var baseRead = await reader.ReadAsync(source.Base, cancellationToken).ConfigureAwait(false);
        var layers = new List<RouteSourceLayerObservation> { Layer(baseRead) };
        if (source.Overwrite is { } overwrite)
        {
            layers.Add(Layer(await reader.ReadAsync(overwrite, cancellationToken).ConfigureAwait(false)));
        }

        var text = baseRead.Read?.State == FileReadState.Complete
            ? baseRead.Read.Value
            : null;
        var document = text is null ? null : reader.ParseDocument(text);
        var locations = text is null ? null : new Utf8SourceMap(text);
        SourceAuthoredMetadataFacts authoredMetadata;
        FrameworkDocumentMetadataFacts frameworkMetadata;
        if (document is null)
        {
            authoredMetadata = SourceAuthoredMetadataFacts.WithoutValues(SourceAuthoredMetadataState.Malformed);
            frameworkMetadata = FrameworkDocumentMetadataFacts.WithoutValues(FrameworkDocumentMetadataState.Malformed);
        }
        else if (source.Base.Form is SourceDocumentForm.Markdown
            or SourceDocumentForm.CanonicalEntrypoint
            or SourceDocumentForm.IndexEntrypoint
            or SourceDocumentForm.UnderscoreIndexEntrypoint
            or SourceDocumentForm.ReferencesEntrypoint
            or SourceDocumentForm.UnderscoreReferencesEntrypoint)
        {
            frameworkMetadata = _frameworkMetadataParser.Parse(document, FrameworkMetadataReadScope.RoutedSource);
            authoredMetadata = SourceAuthoredMetadataParser.ProjectOpenForge(
                SourceOpenForgeMetadataParser.Project(frameworkMetadata), document);
        }
        else
        {
            authoredMetadata = _sourceMetadataParser.Parse(document, source.Base.Form);
            frameworkMetadata = authoredMetadata.FrameworkMetadata ?? _frameworkMetadataParser.Parse(document, FrameworkMetadataReadScope.ScopedOnly);
        }

        return new RouteSourceObservation
        {
            Source = source,
            Layers = layers.ToArray(),
            Document = document,
            AuthoredMetadata = authoredMetadata,
            FrameworkMetadata = frameworkMetadata,
            GeneratedEntries = document is null
                ? SourceGeneratedEntriesFacts.Unavailable("The source document is unavailable.")
                : SourceGeneratedEntriesParser.Parse(document, source.Base.Form),
            Structure = RouteSourceStructureReader.ReadStructure(
                document,
                source.Base.Form,
                locations),
            WorkspaceIssues = RouteSourceStructureReader.ReadWorkspaceIssues(
                source.Identity.CanonicalBasePath,
                document,
                frameworkMetadata,
                locations),
        };
    }

    private async ValueTask<RouteWorkspaceEntryObservation>
        ReadWorkspaceEntryAsync(
            CliWorkspace workspace,
            CancellationToken cancellationToken)
    {
        const string path = SourceLogicalPath.WorkspaceEntryPath;
        var resolution = _physicalPathResolver.ResolveCandidate(
            workspace.LexicalRoot,
            workspace.PhysicalRoot,
            Path.Combine(workspace.LexicalRoot, path));
        if (resolution.State == PhysicalPathState.Missing)
        {
            return new RouteWorkspaceEntryObservation(
                new RouteSourceLayerObservation(path, FileReadState.Missing, null),
                OperationalViewState.Incomplete);
        }

        if (resolution.State is PhysicalPathState.External
            or PhysicalPathState.Dangling
            or PhysicalPathState.Cycle
            or PhysicalPathState.Invalid
            or PhysicalPathState.Unsupported)
        {
            return new RouteWorkspaceEntryObservation(
                new RouteSourceLayerObservation(path, FileReadState.InputOutputFailure, null),
                OperationalViewState.Blocked);
        }

        if (resolution.State != PhysicalPathState.Contained)
        {
            return new RouteWorkspaceEntryObservation(
                new RouteSourceLayerObservation(path, FileReadState.InputOutputFailure, null),
                OperationalViewState.Incomplete);
        }

        var read = await StrictUtf8FileReader
            .ReadAsync(resolution.GetContainedPhysicalPath(), path, cancellationToken)
            .ConfigureAwait(false);
        var state = read.State switch
        {
            FileReadState.Complete => OperationalViewState.Complete,
            FileReadState.Cancelled => OperationalViewState.Interrupted,
            FileReadState.Missing
                or FileReadState.InvalidEncoding
                or FileReadState.InvalidSyntax
                or FileReadState.AccessDenied
                or FileReadState.InputOutputFailure => OperationalViewState.Incomplete,
            _ => throw new ArgumentOutOfRangeException(
                nameof(read),
                read.State,
                "The workspace-entry read state is not defined."),
        };
        return new RouteWorkspaceEntryObservation(
            new RouteSourceLayerObservation(path, read.State, read.Value, read.Failure?.DirectCause),
            state);
    }

    private static RouteSourceLayerObservation Layer(SourceDocumentReadResult read)
        => new(
            read.Layer.CanonicalPath,
            RouteSourceInspectionPolicy.ReadLayerState(read),
            read.Read?.Value,
            read.Verification.Failure?.DirectCause ?? read.Read?.Failure?.DirectCause);
}
