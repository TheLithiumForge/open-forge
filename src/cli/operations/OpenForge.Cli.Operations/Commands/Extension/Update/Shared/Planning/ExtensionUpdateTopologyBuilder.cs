using OpenForge.Cli.Core.Framework.Extensions;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using System.Text;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Content;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Transformation.Models;
using OpenForge.Cli.Core.Commands.Extension.Shared.Permissions;
using OpenForge.Cli.Core.Commands.Extension.Update.Models.Planning;
using OpenForge.Cli.Core.Commands.Extension.Update.Models.Planning.Topology;
using OpenForge.Cli.Core.Commands.Extension.Update.Models.Request;
using OpenForge.Cli.Core.Commands.Extension.Update.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Extensions.Identity;
using OpenForge.Cli.Core.Framework.Extensions.Models;
using OpenForge.Cli.Core.Framework.Filesystem.Shared.Paths;
using OpenForge.Cli.Core.Framework.GeneratedNavigation;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Mutation.Validation;
using OpenForge.Cli.Core.Framework.Mutation.Validation.Models;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;
using OpenForge.Cli.Core.Framework.Settings.Shared.Planning;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Commands.Shared.NavigationSharing;

namespace OpenForge.Cli.Core.Commands.Extension.Update.Shared.Planning;

internal sealed class ExtensionUpdateTopologyAliasException(string message)
    : Exception(message);

internal sealed class ExtensionUpdateTopologyBuilder
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private readonly FileExpectationValidator _validator;
    private readonly SourceCatalogueReader _catalogueReader = new();
    private readonly GeneratedNavigationFormationBuilder _formationBuilder = new();
    private readonly MarkdownDocumentParser _markdownParser = new();
    private readonly SourceAuthoredMetadataParser _metadataParser = new();
    private readonly GeneratedNavigationProjector _projector = new();
    private readonly ExtensionUpdateIndependentMetadataProof _independentMetadataProof = new();

    internal ExtensionUpdateTopologyBuilder(FileExpectationValidator validator)
    {
        ArgumentNullException.ThrowIfNull(validator);
        _validator = validator;
    }

    internal async ValueTask<ExtensionUpdateTopology> BuildAsync(
        ExtensionUpdateTopologyInput input,
        CancellationToken cancellationToken)
    {
        var request = input.Request;
        var sharing = input.Sharing;
        if (sharing is null)
        {
            var observation = await NavigationSharingReader.ReadAsync(request.Workspace, cancellationToken).ConfigureAwait(false);
            sharing = observation.Sharing ?? throw new InvalidDataException(observation.Cause);
        }
        var catalogue = await _catalogueReader.ReadAsync(
            new SourceCatalogueRequest(input.Layout, input.Layout.SourceRoots),
            cancellationToken).ConfigureAwait(false);
        if (catalogue.IsCancelled)
        {
            throw new OperationCanceledException(cancellationToken);
        }

        var packageBytes = input.Packages
            .SelectMany(package => package.Payload)
            .Where(file => !IsExcluded(input.Layout, file.TargetPath ?? file.Path, input.Settings))
            .Select(file => ReadPayload(input.Layout, file))
            .GroupBy(payload => payload.PortableKey, StringComparer.Ordinal)
            .Select(ReadSharedPayload)
            .ToArray()
            .ToDictionary(payload => payload.Path,
                payload => RenderPayload(input.Layout, payload, input.Settings.Frontmatter), StringComparer.Ordinal);
        var packagePaths = packageBytes.Keys.ToHashSet(StringComparer.Ordinal);
        foreach (var excluded in input.Admission.Exclusions)
        {
            _ = packageBytes.Remove(excluded);
        }

        foreach (var pair in input.Admission.Overrides)
        {
            if (!WorkspaceRemovals.IsPathRemoved(input.Layout, pair.Key, input.Settings))
            {
                packageBytes[pair.Key] = [.. pair.Value];
            }
        }
        if (catalogue.Issues.Any(issue => issue.Code != SourceCatalogueIssueCode.RootMissing && !issue.LeavesFilesUsable
            && !(issue.Code == SourceCatalogueIssueCode.IdentityUnavailable
                && packagePaths.Contains(issue.AttemptedCanonicalPath)
                && issue.RelatedPaths.All(packagePaths.Contains))))
        {
            throw new InvalidDataException(
                "Current authored source catalogue facts are unsafe or unavailable.");
        }

        var packageSources = packageBytes
            .Where(pair => ExtensionDestinationPolicy.IsImplicit(input.Layout, pair.Key) && SourceFormClassifier.TryClassify(input.Layout, pair.Key, out _))
            .Select(pair => CreatePackageSource(input.Layout, pair.Key))
            .ToDictionary(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal);
        var intendedSources = SourceFolderCatalogue.Beside(input.Layout, packageSources.Values, catalogue.Sources
                .Where(source => !input.RetiredPaths.Contains(source.Identity.CanonicalBasePath)
                    && !packageSources.ContainsKey(source.Identity.CanonicalBasePath)))
            .Concat(packageSources.Values)
            .OrderBy(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal)
            .ToArray();
        var formation = _formationBuilder.Build(catalogue, intendedSources);
        if (formation.Ambiguities.Count > 0 || formation.IntendedTargetCollisions.Count > 0)
        {
            throw new InvalidDataException(
                "The intended Extension topology contains an ambiguous route, alias, or target collision.");
        }

        var documents = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var source in intendedSources)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var path = source.Identity.CanonicalBasePath;
            var bytes = packageBytes.TryGetValue(path, out var packaged)
                ? packaged
                : await File.ReadAllBytesAsync(source.Base.PhysicalPath, cancellationToken)
                    .ConfigureAwait(false);
            documents.Add(path, SourceText.Read(path, bytes));
        }

        var metadata = intendedSources
            .Where(source => source.Base.Form != SourceDocumentForm.Loader)
            .Select(source => new GeneratedNavigationMetadata(
                source,
                _metadataParser.Parse(
                    _markdownParser.Parse(documents[source.Identity.CanonicalBasePath]),
                    source.Base.Form)))
            .ToArray();
        var candidateRegionInputs = intendedSources
            .Where(source => source.Base.Form == SourceDocumentForm.Loader
                || SourceFormClassifier.IsEntrypoint(source.Base.Form))
            .Select(source => new
            {
                Source = source,
                Document = _markdownParser.Parse(documents[source.Identity.CanonicalBasePath]),
            })
            .Where(value => value.Document.GeneratedRegion.State
                == MarkdownGeneratedRegionState.Complete)
            .ToArray();
        var excludedHosts = candidateRegionInputs
            .Where(value => WorkspaceRemovals.IsPathRemoved(
                input.Layout, value.Source.Identity.CanonicalBasePath,
                input.Settings))
            .Select(value => value.Source.Identity.CanonicalBasePath)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var regionInputs = candidateRegionInputs
            .Where(value => !WorkspaceRemovals.IsPathRemoved(
                input.Layout, value.Source.Identity.CanonicalBasePath,
                input.Settings))
            .Select(value => new GeneratedNavigationRegionInput(value.Source, value.Document))
            .ToArray();
        var projection = _projector.Project(new GeneratedNavigationProjectionRequest(
            formation,
            regionInputs,
            metadata,
            sharing)
        {
            RequireReadableMetadata = true,
            PreserveLoaderMembership = true,
            TurnedOnLoaderRoots = LoaderMembership.ReadTurnedOn(
                formation.Topology.LoaderRootPaths,
                path => catalogue.FindByPath(path) is not null),
        });
        var metadataByPath = metadata.ToDictionary(
            value => value.Source.Identity.CanonicalBasePath,
            value => value.Facts,
            StringComparer.Ordinal);
        var omittedRegions = _independentMetadataProof.ReadOmittableRegions(
            projection,
            formation,
            regionInputs,
            metadata,
            metadataByPath,
            documents,
            packagePaths,
            input.RetiredPaths,
            input.Admission,
            _projector);
        if (projection.Regions.Any(region => region.State != GeneratedNavigationRegionState.Available
            && !omittedRegions.Contains(region.CanonicalPath)))
        {
            var boundary = projection.Regions.First(region =>
                region.State != GeneratedNavigationRegionState.Available
                && !omittedRegions.Contains(region.CanonicalPath));
            throw new InvalidDataException(
                boundary.Cause ?? "The intended generated navigation projection is unavailable.");
        }

        var generated = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        var generatedEntries = new Dictionary<string, IReadOnlyList<GeneratedNavigationEntry>>(
            StringComparer.Ordinal);
        var regions = new List<ExtensionUpdateGeneratedRegion>();
        var excludedHostPaths = new HashSet<string>(excludedHosts, StringComparer.Ordinal);
        foreach (var region in projection.Regions
                     .Where(value => value.State == GeneratedNavigationRegionState.Available
                         && !omittedRegions.Contains(value.CanonicalPath))
                     .OrderBy(value => value.CanonicalPath, StringComparer.Ordinal))
        {
            var change = region.Change
                ?? throw new InvalidDataException(
                    "An available generated region requires its bounded change.");
            if (WorkspaceRemovals.IsPathRemoved(input.Layout, region.CanonicalPath, input.Settings))
            {
                _ = excludedHostPaths.Add(region.CanonicalPath);
                continue;
            }

            var actual = await ObserveDestinationAsync(
                request.Workspace,
                region.CanonicalPath,
                cancellationToken).ConfigureAwait(false);

            regions.Add(new ExtensionUpdateGeneratedRegion(
                region.CanonicalPath,
                IsGeneratedRegionUnchanged(input.Layout, region, actual)
                    ? ExtensionUpdateGeneratedRegionState.Unchanged
                    : ExtensionUpdateGeneratedRegionState.Changed));
            generatedEntries.Add(region.CanonicalPath, region.Entries);
            if (packageBytes.ContainsKey(region.CanonicalPath))
            {
                packageBytes[region.CanonicalPath] = [.. change.ExpectedDocumentBytes];
            }
            else
            {
                generated.Add(region.CanonicalPath, [.. change.ExpectedDocumentBytes]);
            }
        }

        return new ExtensionUpdateTopology
        {
            IntendedTargetBytes = packageBytes,
            GeneratedTargetBytes = generated,
            Regions = regions,
            GeneratedEntries = generatedEntries,
            ProtectedPaths = catalogue.Candidates
                .Select(candidate => candidate.CanonicalPath)
                .ToHashSet(StringComparer.Ordinal),
            ExcludedPaths = excludedHostPaths.Order(StringComparer.Ordinal).ToArray(),
        };
    }

    private async ValueTask<FileStateSnapshot> ObserveDestinationAsync(
        CliWorkspace workspace,
        string canonicalPath,
        CancellationToken cancellationToken)
    {
        var logicalPath = Path.GetFullPath(Path.Combine(
            workspace.LexicalRoot,
            canonicalPath.Replace('/', Path.DirectorySeparatorChar)));
        var check = await _validator.ValidateAsync(
            workspace,
            FileExpectation.Missing(logicalPath),
            cancellationToken).ConfigureAwait(false);
        if (check.State == FileExpectationValidationState.Cancelled)
        {
            throw new OperationCanceledException(cancellationToken);
        }

        if (check.State is not (FileExpectationValidationState.Matched
            or FileExpectationValidationState.Mismatched)
            || check.Actual is not { } actual)
        {
            throw new InvalidDataException(
                check.Failure?.DirectCause
                    ?? check.Cause
                    ?? "The generated navigation destination is unsafe or unavailable.");
        }

        return actual;
    }

    private bool IsGeneratedRegionUnchanged(
        WorkspaceLayout layout,
        GeneratedNavigationRegion region,
        FileStateSnapshot actual)
    {
        if (actual.Kind == FileExpectationKind.Missing)
        {
            return false;
        }

        if (actual.Kind != FileExpectationKind.File)
        {
            throw new InvalidDataException(
                "The generated navigation destination is not an ordinary file.");
        }

        MarkdownDocumentFacts document;
        try
        {
            document = _markdownParser.Parse(StrictUtf8.GetString(actual.Bytes.AsSpan()));
        }
        catch (Exception exception) when (exception is DecoderFallbackException
            or ArgumentException
            or InvalidOperationException)
        {
            return false;
        }

        var projected = new GeneratedNavigationRegionPlanner().PlanProjectedEntries(
            layout, new GeneratedNavigationRegionInput(region.Source, document),
            region.Entries);
        return projected.State == GeneratedNavigationRegionState.Available
            && projected.Change is { IsUnchanged: true };
    }

    private static bool IsExcluded(WorkspaceLayout layout, string path, OpenForge.Cli.Core.Framework.Settings.Models.Document.WorkspaceSettingsDocument settings)
    {
        if (!PortableWorkspacePath.TryNormalize(path, out var normalized))
        {
            return false;
        }

        return WorkspaceRemovals.IsPathRemoved(layout, normalized, settings);
    }

    private static PayloadBytes ReadPayload(WorkspaceLayout layout, ExtensionPackageFileFact file)
    {
        if (!PortableWorkspacePath.TryNormalize(file.TargetPath, out var normalized)
            || file.Bytes is not { } bytes
            || file.Sha256 is not { } sha256
            || !ExtensionDestinationPolicy.IsAllowed(normalized))
        {
            throw new InvalidDataException(
                "A selected Extension payload lost its safe normalized target or reviewed bytes.");
        }

        var portableKey = PortableWorkspacePath.CreatePortableKey(normalized);
        if (portableKey == PortableWorkspacePath.CreatePortableKey(WorkspaceOwnershipDefinitions.RelativePath)
            || SourceFormClassifier.TryClassify(layout, portableKey, out var form)
            && form == SourceDocumentForm.OverwriteCompanion)
        {
            throw new InvalidDataException(
                "An Extension payload targets a reserved workspace state or overwrite-companion path.");
        }

        return new PayloadBytes(
            normalized,
            file.Path.StartsWith(ExtensionPackageLayout.ContentPathPrefix, StringComparison.Ordinal)
                ? file.Path[ExtensionPackageLayout.ContentPathPrefix.Length..] : file.Path,
            portableKey,
            sha256,
            bytes.ToArray());
    }

    private static PayloadBytes ReadSharedPayload(IGrouping<string, PayloadBytes> group)
    {
        var values = group.OrderBy(payload => payload.Path, StringComparer.Ordinal).ToArray();
        var canonical = values[0];
        if (values.Skip(1).Any(value => !string.Equals(
                canonical.Path,
                value.Path,
                StringComparison.Ordinal)
            || !string.Equals(canonical.Sha256, value.Sha256, StringComparison.Ordinal)
            || !canonical.Bytes.AsSpan().SequenceEqual(value.Bytes)))
        {
            throw new ExtensionUpdateTopologyAliasException(
                $"Selected packages disagree on portable target '{canonical.Path}'.");
        }

        return canonical;
    }

    private static byte[] RenderPayload(WorkspaceLayout layout, PayloadBytes payload, FrontmatterForm form)
    {
        var rendered = WorkspacePayloadRenderer.Render(layout, payload.PackagePath, payload.Bytes, form);
        if (rendered.State == FrameworkFrontmatterTransformState.Invalid)
        {
            throw new ExtensionUpdatePayloadRenderingException(payload.Path,
                rendered.Cause ?? "The Extension payload cannot be rendered in the workspace's frontmatter form.");
        }

        return (rendered.Bytes
            ?? throw new InvalidOperationException("A valid Extension payload rendering requires bytes.")).ToArray();
    }

    internal static SourceLogicalSource CreatePackageSource(
        WorkspaceLayout layout,
        string path)
    {
        if (!SourceFormClassifier.TryClassify(layout, path, out var form))
        {
            throw new ArgumentException("The Extension package path is not an authored source.", nameof(path));
        }

        var id = SourceIdentity.DeriveId(layout, path)
            ?? throw new InvalidDataException(
                $"The Extension package source '{path}' has no canonical identity.");
        var physical = Path.GetFullPath(Path.Combine(
            layout.Workspace.PhysicalRoot,
            path.Replace('/', Path.DirectorySeparatorChar)));
        return new SourceLogicalSource(
            new SourceLogicalIdentity(id, path),
            new SourceLayer(path, physical, form, SourceLayerKind.Base));
    }

    private sealed record PayloadBytes(
        string Path,
        string PackagePath,
        string PortableKey,
        string Sha256,
        byte[] Bytes);
}
