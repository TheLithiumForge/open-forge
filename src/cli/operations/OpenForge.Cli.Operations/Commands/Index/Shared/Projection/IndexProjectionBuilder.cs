using OpenForge.Cli.Core.Commands.Index.Models.Projection;
using OpenForge.Cli.Core.Commands.Index.Models.Result;
using OpenForge.Cli.Core.Commands.Index.Models.Selection;
using OpenForge.Cli.Core.Commands.Index.Shared.Selection;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads.Models;
using OpenForge.Cli.Core.Framework.GeneratedNavigation;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models.Formation;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Reading;
using OpenForge.Cli.Core.Framework.Sources.Reading;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using System.Text;

namespace OpenForge.Cli.Core.Commands.Index.Shared.Projection;

internal sealed class IndexProjectionBuilder
{
    private const string CatalogueUnavailableCause =
        "Relevant source catalogue facts are unavailable for this target projection.";
    private const string AcquisitionUnavailableCause =
        "Required document acquisition is unavailable for this target projection.";

    private readonly MarkdownDocumentParser _markdownParser = new();
    private readonly SourceAuthoredMetadataParser _metadataParser = new();
    private readonly GeneratedNavigationProjector _projector = new();

    internal async ValueTask<IndexProjectionFormation> BuildAsync(
        IndexProjectionContext context,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (!context.Selection.IsComplete)
        {
            throw new ArgumentException(
                "Index projection requires a complete target selection.",
                nameof(context));
        }

        var catalogueReadiness = ResolveCatalogue(context.Formation, context.Selection);
        var readExpectations = new List<FileExpectation>();
        var findings = catalogueReadiness.Findings.ToList();
        if (context.Maintenance is { } maintenance)
            findings.AddRange(maintenance.Limitations.Where(item => item.Malformed).Select(item => new IndexFinding(
                IndexFindingCode.MetadataSkipped, sourceOccurrence: null,
                source: IndexLogicalSourceProjector.Project(context.Formation.Catalogue.FindByPath(item.Path) ?? throw new InvalidOperationException(), context.Formation),
                cause: item.Cause, candidates: [])));
        var metadataFindings = new List<IndexFinding>();
        var unavailableTargetPaths = catalogueReadiness.UnavailableTargetPaths.ToHashSet(StringComparer.Ordinal);
        var regions = new List<IndexProjectionRegionInput>();
        var metadata = new Dictionary<string, GeneratedNavigationMetadata>(StringComparer.Ordinal);
        foreach (var target in context.Selection.Targets)
        {
            var targetPath = target.Identity.CanonicalBasePath;
            if (context.Maintenance?.Limitations.Any(item => item.Malformed && (item.Path == targetPath
                || context.Formation.FindSource(item.Path) is { } malformed && SourceFormClassifier.IsEntrypoint(malformed.Base.Form)
                    && targetPath.StartsWith(SourceLogicalPath.ReadParent(item.Path) + "/", StringComparison.Ordinal))) == true)
            {
                unavailableTargetPaths.Add(targetPath);
                regions.Add(IndexProjectionRegionInput.Unavailable(target, "Malformed entrypoint metadata was left unchanged."));
                continue;
            }
            if (unavailableTargetPaths.Contains(targetPath))
            {
                regions.Add(IndexProjectionRegionInput.Unavailable(target, CatalogueUnavailableCause));
                continue;
            }

            var targetDocument = await ReadDocumentAsync(
                    context,
                    target,
                    IndexProjectionDocumentRole.Target,
                    readExpectations,
                    cancellationToken)
                .ConfigureAwait(false);
            if (!targetDocument.IsComplete)
            {
                findings.Add(CreateAcquisitionFinding(
                    targetDocument.ReadFindingCode(),
                    target,
                    context.Formation));
                unavailableTargetPaths.Add(targetPath);
                regions.Add(IndexProjectionRegionInput.Unavailable(target, AcquisitionUnavailableCause));
                continue;
            }

            var targetAvailable = true;
            foreach (var child in ReadDirectChildren(context.Formation, target))
            {
                if (context.Maintenance?.Limitations.Any(item => item.Path == child.Identity.CanonicalBasePath && item.Malformed) == true)
                {
                    if (SourceFormClassifier.IsEntrypoint(child.Base.Form)) targetAvailable = false;
                    continue;
                }
                if (metadata.ContainsKey(child.Identity.CanonicalBasePath))
                {
                    continue;
                }

                var childDocument = await ReadDocumentAsync(
                        context,
                        child,
                        IndexProjectionDocumentRole.Metadata,
                        readExpectations,
                        cancellationToken)
                    .ConfigureAwait(false);
                if (!childDocument.IsComplete)
                {
                    findings.Add(CreateAcquisitionFinding(
                        childDocument.ReadFindingCode(),
                        child,
                        context.Formation) with
                    { Details = new IndexFindingDetails { ParentPath = targetPath } });
                    targetAvailable = false;
                    continue;
                }

                var documentFacts = childDocument.ReadDocument();
                var metadataFacts = _metadataParser.Parse(documentFacts, child.Base.Form);
                metadata.Add(child.Identity.CanonicalBasePath, new GeneratedNavigationMetadata(child, metadataFacts));
                if (metadataFacts.State != SourceAuthoredMetadataState.Complete)
                {
                    var unclosed = documentFacts.Frontmatter.State == MarkdownFrontmatterState.Unavailable;
                    var missing = metadataFacts.State is SourceAuthoredMetadataState.Missing or SourceAuthoredMetadataState.NotApplicable;
                    var optional = metadataFacts.State == SourceAuthoredMetadataState.Missing
                        && IsOptionalMetadataSource(child.Base.Form);
                    metadataFindings.Add(new IndexFinding(
                        optional
                            ? IndexFindingCode.MetadataOptional
                            : missing ? IndexFindingCode.MetadataIncomplete : IndexFindingCode.MetadataUnsafe,
                        sourceOccurrence: null,
                        source: IndexLogicalSourceProjector.Project(child, context.Formation),
                        cause: unclosed ? "The frontmatter block is not closed." : missing
                            ? optional ? "Optional authored metadata is missing." : "Required authored metadata is missing."
                            : child.Base.Form == SourceDocumentForm.Skill
                                ? "The native Skill frontmatter is invalid."
                                : "The authored metadata is invalid.",
                        candidates: [])
                    {
                        Details = new IndexFindingDetails
                        {
                            ParentPath = targetPath,
                            IsNativeSkill = child.Base.Form == SourceDocumentForm.Skill,
                            MetadataProblem = unclosed ? IndexMetadataProblem.UnclosedFrontmatter
                                : missing ? IndexMetadataProblem.Missing : IndexMetadataProblem.Invalid,
                            Line = unclosed ? 1 : null,
                            Column = unclosed ? 1 : null,
                        },
                    });
                }
            }

            if (!targetAvailable)
            {
                unavailableTargetPaths.Add(targetPath);
                regions.Add(IndexProjectionRegionInput.Unavailable(target, AcquisitionUnavailableCause));
                continue;
            }

            var document = targetDocument.ReadDocument();
            regions.Add(IndexProjectionRegionInput.FromDocument(target, document));
        }

        var readiness = new IndexProjectionReadiness(
            context.Formation.Catalogue.Layout,
            DeduplicateFindings(findings.Where(finding => finding.Code != IndexFindingCode.MetadataSkipped)),
            unavailableTargetPaths,
            hasMetadataLimitations: findings.Any(finding => finding.Code == IndexFindingCode.MetadataSkipped));
        return Form(new IndexProjectionAssembly
        {
            Formation = context.Formation,
            Selection = context.Selection,
            Regions = regions,
            Metadata = metadata.Values,
            Readiness = readiness,
            MetadataFindings = metadataFindings.Concat(findings.Where(finding => finding.Code == IndexFindingCode.MetadataSkipped)).ToArray(),
        }) with
        { ReadExpectations = [.. readExpectations.Distinct()] };
    }

    internal IndexProjectionFormation Form(IndexProjectionAssembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var regionInputs = assembly.Regions
            .Select(region => region ?? throw new ArgumentException(
                "Index projection inputs cannot contain null members.",
                nameof(assembly)))
            .ToArray();
        var projection = _projector.Project(new GeneratedNavigationProjectionRequest(
            assembly.Formation,
            regionInputs.Select(region => region.Navigation),
            assembly.Metadata)
        {
            PreserveLoaderMembership = true,
            AddMissingEntries = true,
        });
        var countByPath = regionInputs.ToDictionary(
            region => region.Navigation.Source.Identity.CanonicalBasePath,
            region => region.BeforeEntryCount,
            StringComparer.Ordinal);
        var findings = assembly.Readiness.Findings.Concat(assembly.MetadataFindings).ToList();
        var unavailableTargetPaths = assembly.Readiness.UnavailableTargetPaths.ToHashSet(StringComparer.Ordinal);
        foreach (var region in projection.Regions.Where(region =>
                     region.State == GeneratedNavigationRegionState.Unavailable
                     && !unavailableTargetPaths.Contains(region.CanonicalPath)
                     && !findings.Any(finding => finding.Code != IndexFindingCode.MetadataOptional
                         && finding.Details?.ParentPath == region.CanonicalPath)))
        {
            var reason = region.UnavailableReason
                ?? throw new InvalidOperationException("An unavailable generated region requires a typed reason.");
            var code = ReadFindingCode(reason);
            if (code == IndexFindingCode.GeneratedRegionUnsafe)
                findings.RemoveAll(finding => finding.Code == IndexFindingCode.MetadataOptional && finding.Source?.Path == region.CanonicalPath);
            else if (findings.Any(finding => finding.Code == IndexFindingCode.MetadataSkipped))
                continue;
            findings.Add(new IndexFinding(
                code,
                sourceOccurrence: null,
                source: IndexLogicalSourceProjector.Project(
                    source: region.Source,
                    formation: assembly.Formation),
                cause: reason switch
                {
                    GeneratedNavigationRegionUnavailableReason.GeneratedRegionInvalid =>
                        "Skipped this file because it has more than one ## Entries section.",
                    GeneratedNavigationRegionUnavailableReason.GeneratedRegionMissing =>
                        "Skipped this file because the new ## Entries heading would be hidden.",
                    GeneratedNavigationRegionUnavailableReason.GeneratedRegionLineEndingUnsupported =>
                        "Skipped this file because its Entries section needs LF or CRLF line endings.",
                    _ => ReadProjectionCause(reason),
                },
                candidates: []));
        }

        var finalFindings = ConvertIndependentMetadataFindings(
            DeduplicateFindings(findings),
            projection,
            assembly);

        return new IndexProjectionFormation(
            selection: assembly.Selection,
            projection: projection,
            regions: projection.Regions.Select(region => new IndexProjectedRegion(
                region: region,
                source: IndexLogicalSourceProjector.Project(
                    source: region.Source,
                    formation: assembly.Formation),
                beforeEntryCount: countByPath[region.CanonicalPath])),
            findings: finalFindings);
    }

    internal static IndexProjectionReadiness ResolveCatalogue(
        GeneratedNavigationFormation formation,
        IndexSelectionResolution selection)
    {
        ArgumentNullException.ThrowIfNull(formation);
        ArgumentNullException.ThrowIfNull(selection);
        if (!selection.IsComplete)
        {
            throw new ArgumentException(
                "Index catalogue projection requires a complete target selection.",
                nameof(selection));
        }

        var findings = new List<IndexFinding>();
        var unavailableTargetPaths = new HashSet<string>(StringComparer.Ordinal);
        foreach (var target in selection.Targets)
        {
            var slice = formation.Catalogue.Select(CreateSlice(formation, target));
            var targetFindings = slice.Issues
                .Select(issue => ReadCatalogueFinding(issue, target, formation))
                .Where(finding => finding is not null)
                .Cast<IndexFinding>()
                .ToArray();
            if (targetFindings.Length == 0)
            {
                continue;
            }

            findings.AddRange(targetFindings);
            unavailableTargetPaths.Add(target.Identity.CanonicalBasePath);
        }

        return new IndexProjectionReadiness(
            formation.Catalogue.Layout,
            DeduplicateFindings(findings),
            unavailableTargetPaths);
    }

    internal static IndexFindingCode? ReadAcquisitionFindingCode(
        SourceDocumentReadResult result,
        IndexProjectionDocumentRole role)
    {
        ArgumentNullException.ThrowIfNull(result);
        _ = role switch
        {
            IndexProjectionDocumentRole.Target or IndexProjectionDocumentRole.Metadata => true,
            _ => throw new ArgumentOutOfRangeException(
                nameof(role),
                role,
                "The Index projection document role is not defined."),
        };

        return result.Verification.State switch
        {
            SourceLayerVerificationState.Verified => ReadVerifiedFindingCode(result, role),
            SourceLayerVerificationState.Missing
                or SourceLayerVerificationState.Changed => IndexFindingCode.TargetChanged,
            SourceLayerVerificationState.Unsafe => IndexFindingCode.TargetUnsafe,
            SourceLayerVerificationState.Unavailable => ReadUnavailableFindingCode(role),
            SourceLayerVerificationState.Cancelled => IndexFindingCode.Interrupted,
            _ => throw new ArgumentOutOfRangeException(
                nameof(result),
                result.Verification.State,
                "The source-layer verification state is not defined."),
        };
    }

    internal static IndexFindingCode ReadFindingCode(
        GeneratedNavigationRegionUnavailableReason reason)
        => reason switch
        {
            GeneratedNavigationRegionUnavailableReason.RegionSourceUnsupported
                or GeneratedNavigationRegionUnavailableReason.TopologyUnsafe
                or GeneratedNavigationRegionUnavailableReason.DestinationUnsafe
                or GeneratedNavigationRegionUnavailableReason.DestinationConflict => IndexFindingCode.TargetUnsafe,
            GeneratedNavigationRegionUnavailableReason.GeneratedRegionMissing
                or GeneratedNavigationRegionUnavailableReason.GeneratedRegionInvalid
                or GeneratedNavigationRegionUnavailableReason.GeneratedRegionLineEndingUnsupported => IndexFindingCode.GeneratedRegionUnsafe,
            GeneratedNavigationRegionUnavailableReason.MetadataInvalid
                or GeneratedNavigationRegionUnavailableReason.MetadataUnrepresentable => IndexFindingCode.MetadataUnsafe,
            GeneratedNavigationRegionUnavailableReason.TopologyUnavailable => IndexFindingCode.DiscoveryIncomplete,
            GeneratedNavigationRegionUnavailableReason.MetadataUnavailable => IndexFindingCode.MetadataIncomplete,
            GeneratedNavigationRegionUnavailableReason.SourceDocumentUnavailable
                or GeneratedNavigationRegionUnavailableReason.GeneratedRegionUnavailable
                or GeneratedNavigationRegionUnavailableReason.ProjectionUnavailable => IndexFindingCode.ProjectionIncomplete,
            _ => throw new ArgumentOutOfRangeException(
                nameof(reason),
                reason,
                "The generated-region unavailable reason is not defined."),
        };

    private async ValueTask<IndexProjectionDocumentAcquisition> ReadDocumentAsync(
        IndexProjectionContext context,
        SourceLogicalSource source,
        IndexProjectionDocumentRole role,
        List<FileExpectation> readExpectations,
        CancellationToken cancellationToken)
    {
        var path = source.Identity.CanonicalBasePath;
        var outside = SourceLogicalPath.IsOutsideSource(context.Formation.Catalogue.Layout, path);
        var proposed = context.Maintenance?.Entrypoints.Any(entrypoint => entrypoint.Source.Identity.CanonicalBasePath == path) == true;
        if (outside && !proposed && (context.Policy is not { } policy
            || !new IndexOutsideAdmission(context.Formation.Catalogue, policy).Allows(source, role, cancellationToken)))
            return IndexProjectionDocumentAcquisition.Unavailable(IndexFindingCode.TargetUnsafe);
        if (context.Maintenance?.Documents.TryGetValue(source.Identity.CanonicalBasePath, out var intended) == true)
            return IndexProjectionDocumentAcquisition.Complete(intended);
        if (outside)
        {
            var verification = context.Reader.Verify(source.Base, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (verification.State != SourceLayerVerificationState.Verified)
                return IndexProjectionDocumentAcquisition.Unavailable(ReadInvalidDocumentFindingCode(role));
            try
            {
                var snapshot = await new SourceDocumentSnapshotReader().ReadAsync(context.Reader.Workspace, verification, cancellationToken).ConfigureAwait(false);
                readExpectations.Add(snapshot.Expectation);
                return IndexProjectionDocumentAcquisition.Complete(_markdownParser.Parse(Encoding.UTF8.GetString(snapshot.Bytes.AsSpan())));
            }
            catch (DecoderFallbackException)
            {
                return IndexProjectionDocumentAcquisition.Unavailable(ReadInvalidDocumentFindingCode(role));
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                return IndexProjectionDocumentAcquisition.Unavailable(ReadUnavailableFindingCode(role));
            }
        }
        var result = await context.Reader
            .ReadAsync(source.Base, cancellationToken)
            .ConfigureAwait(false);
        var findingCode = ReadAcquisitionFindingCode(result, role);
        if (findingCode is not null)
        {
            return IndexProjectionDocumentAcquisition.Unavailable(findingCode.Value);
        }

        var sourceText = result.Read?.Value
            ?? throw new InvalidOperationException("A complete Index source acquisition requires its text.");
        return IndexProjectionDocumentAcquisition.Complete(_markdownParser.Parse(sourceText));
    }

    private static SourceCatalogueSelectionRequest CreateSlice(
        GeneratedNavigationFormation formation,
        SourceLogicalSource target)
    {
        var children = ReadDirectChildren(formation, target);
        var sources = children
            .Prepend(target)
            .Where(source => ReferenceEquals(formation.Catalogue.FindByPath(source.Identity.CanonicalBasePath), source))
            .DistinctBy(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal);
        var includedScope = CreateScope(target);
        var excludedScopes = children
            .Where(child => SourceFormClassifier.IsEntrypoint(child.Base.Form))
            .Select(CreateScope)
            .DistinctBy(scope => scope.CanonicalDirectoryPath, StringComparer.Ordinal);
        return new SourceCatalogueSelectionRequest(sources, [includedScope], excludedScopes);
    }

    private static SourceCatalogueSelectionScope CreateScope(SourceLogicalSource source)
    {
        var physicalDirectory = Path.GetDirectoryName(source.Base.PhysicalPath)
            ?? throw new InvalidOperationException("An Index projection source requires a physical parent directory.");
        return new SourceCatalogueSelectionScope(
            SourceLogicalPath.ReadParent(source.Identity.CanonicalBasePath),
            physicalDirectory);
    }

    private static IReadOnlyList<SourceLogicalSource> ReadDirectChildren(
        GeneratedNavigationFormation formation,
        SourceLogicalSource target)
    {
        IReadOnlyList<string> childPaths = target.Base.Form == SourceDocumentForm.Loader
            ? formation.Topology.LoaderRootPaths.Where(path => !SourceLogicalPath.IsOutsideSource(formation.Catalogue.Layout, path)).ToArray()
            : formation.Topology.FindByPath(target.Identity.CanonicalBasePath)?.ChildPaths
                ?? throw new InvalidOperationException("An Index projection target must retain its topology node.");
        return childPaths
            .Select(path => formation.FindSource(path)
                ?? throw new InvalidOperationException("An Index projection child path must retain its formation source."))
            .OrderBy(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal)
            .ToArray();
    }

    private static IndexFinding? ReadCatalogueFinding(
        SourceCatalogueIssue issue,
        SourceLogicalSource target,
        GeneratedNavigationFormation formation)
    {
        IndexFindingCode? code;
        if (issue.Code == SourceCatalogueIssueCode.PhysicalAlias)
        {
            if (ReadAliasCompatibility(issue, formation) == GeneratedNavigationPhysicalAliasCompatibility.Compatible)
            {
                return null;
            }

            code = IndexFindingCode.TargetUnsafe;
        }
        else
        {
            code = ReadCatalogueFindingCode(issue.Code);
        }
        if (code is null)
        {
            return null;
        }

        return new IndexFinding(
            code.Value,
            sourceOccurrence: null,
            source: IndexLogicalSourceProjector.Project(
                source: target,
                formation: formation),
            cause: ReadCatalogueCause(issue.Code),
            candidates: []);
    }

    internal static IndexFindingCode? ReadCatalogueFindingCode(SourceCatalogueIssueCode code)
    {
        return code switch
        {
            SourceCatalogueIssueCode.RootMissing
                or SourceCatalogueIssueCode.RootUnsafe
                or SourceCatalogueIssueCode.RootUnavailable => null,
            SourceCatalogueIssueCode.DirectoryUnavailable
                or SourceCatalogueIssueCode.CandidateUnavailable
                or SourceCatalogueIssueCode.IdentityUnavailable => IndexFindingCode.DiscoveryIncomplete,
            SourceCatalogueIssueCode.CandidateUnsafe => IndexFindingCode.TargetUnsafe,
            SourceCatalogueIssueCode.IdentityCollision
                or SourceCatalogueIssueCode.OrphanOverwrite => null,
            SourceCatalogueIssueCode.PhysicalAlias => throw new ArgumentOutOfRangeException(
                nameof(code),
                code,
                "A physical-alias issue requires formation compatibility."),
            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "The source catalogue issue code is not defined."),
        };
    }

    private static GeneratedNavigationPhysicalAliasCompatibility ReadAliasCompatibility(
        SourceCatalogueIssue issue,
        GeneratedNavigationFormation formation)
    {
        var issuePaths = issue.RelatedPaths
            .Append(issue.AttemptedCanonicalPath)
            .ToHashSet(StringComparer.Ordinal);
        var groups = formation.PhysicalAliasGroups
            .Where(group => group.Candidates.Count(candidate => issuePaths.Contains(candidate.CanonicalPath)) >= 2)
            .ToArray();
        return groups.Length == 1
            ? groups[0].Compatibility
            : throw new InvalidOperationException(
                "A selected physical-alias issue must retain one exact formation alias group.");
    }

    private static string ReadCatalogueCause(SourceCatalogueIssueCode code)
    {
        return code switch
        {
            SourceCatalogueIssueCode.DirectoryUnavailable =>
                "A directory required for the selected target projection could not be completely inspected.",
            SourceCatalogueIssueCode.CandidateUnsafe =>
                "A source candidate required by the selected target projection crosses an unsafe boundary.",
            SourceCatalogueIssueCode.CandidateUnavailable =>
                "A source candidate required by the selected target projection could not be inspected.",
            SourceCatalogueIssueCode.IdentityUnavailable =>
                "A source identity required by the selected target projection could not be established.",
            SourceCatalogueIssueCode.PhysicalAlias =>
                "Direct routed children have incompatible current-host physical aliases.",
            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "The catalogue issue does not produce a projection finding."),
        };
    }

    private static IndexFindingCode? ReadVerifiedFindingCode(
        SourceDocumentReadResult result,
        IndexProjectionDocumentRole role)
    {
        var state = result.Read?.State
            ?? throw new InvalidOperationException("A verified source layer requires a document read.");
        return state switch
        {
            FileReadState.Complete => null,
            FileReadState.Missing => IndexFindingCode.TargetChanged,
            FileReadState.InvalidEncoding
                or FileReadState.InvalidSyntax => ReadInvalidDocumentFindingCode(role),
            FileReadState.AccessDenied
                or FileReadState.InputOutputFailure => ReadUnavailableFindingCode(role),
            FileReadState.Cancelled => IndexFindingCode.Interrupted,
            _ => throw new ArgumentOutOfRangeException(nameof(result), state, "The source document read state is not defined."),
        };
    }

    private static IndexFindingCode ReadUnavailableFindingCode(IndexProjectionDocumentRole role)
        => role switch
        {
            IndexProjectionDocumentRole.Target => IndexFindingCode.ProjectionIncomplete,
            IndexProjectionDocumentRole.Metadata => IndexFindingCode.MetadataIncomplete,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "The Index projection document role is not defined."),
        };

    private static IndexFindingCode ReadInvalidDocumentFindingCode(IndexProjectionDocumentRole role)
        => role switch
        {
            IndexProjectionDocumentRole.Target => IndexFindingCode.TargetUnsafe,
            IndexProjectionDocumentRole.Metadata => IndexFindingCode.MetadataUnsafe,
            _ => throw new ArgumentOutOfRangeException(nameof(role), role, "The Index projection document role is not defined."),
        };

    private static IndexFinding CreateAcquisitionFinding(
        IndexFindingCode code,
        SourceLogicalSource source,
        GeneratedNavigationFormation formation)
    {
        var cause = code switch
        {
            IndexFindingCode.TargetChanged =>
                "A selected target or direct routed dependency changed after catalogue formation.",
            IndexFindingCode.TargetUnsafe =>
                "A selected target or direct routed dependency no longer has its accepted contained identity.",
            IndexFindingCode.MetadataUnsafe =>
                "A direct routed child document cannot be safely decoded for authored metadata.",
            IndexFindingCode.MetadataIncomplete =>
                "A direct routed child document could not be read for authored metadata.",
            IndexFindingCode.ProjectionIncomplete =>
                "A selected target document could not be read for exact generated navigation projection.",
            IndexFindingCode.Interrupted =>
                "Index projection was interrupted before document acquisition completed.",
            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "The finding is not a document-acquisition finding."),
        };
        return new IndexFinding(
            code,
            sourceOccurrence: null,
            source: IndexLogicalSourceProjector.Project(
                source: source,
                formation: formation),
            cause: cause,
            candidates: []);
    }

    private static string ReadProjectionCause(GeneratedNavigationRegionUnavailableReason reason)
    {
        return ReadFindingCode(reason) switch
        {
            IndexFindingCode.TargetUnsafe =>
                "The selected target or one of its direct routed dependencies is unsafe for generated navigation.",
            IndexFindingCode.GeneratedRegionUnsafe =>
                "The selected target does not contain one safe complete generated Entries region.",
            IndexFindingCode.MetadataUnsafe =>
                "Authored metadata for one direct routed child cannot be safely projected.",
            IndexFindingCode.DiscoveryIncomplete =>
                "The selected target topology could not be completely established.",
            IndexFindingCode.MetadataIncomplete =>
                "Required authored metadata for one direct routed child is unavailable.",
            IndexFindingCode.ProjectionIncomplete =>
                "The exact expected generated navigation projection is unavailable.",
            _ => throw new InvalidOperationException("The generated-region reason did not map to a projection finding."),
        };
    }

    private static IReadOnlyList<IndexFinding> ConvertIndependentMetadataFindings(
        IReadOnlyList<IndexFinding> findings,
        GeneratedNavigationProjection projection,
        IndexProjectionAssembly assembly)
    {
        if (!assembly.Selection.IsComplete
            || assembly.Readiness.Findings.Count != 0
            || assembly.Readiness.UnavailableTargetPaths.Count != 0)
        {
            return findings;
        }

        var unavailableRegions = projection.Regions
            .Where(region => region.State == GeneratedNavigationRegionState.Unavailable)
            .ToDictionary(region => region.CanonicalPath, StringComparer.Ordinal);
        var metadataByPath = assembly.Metadata
            .ToDictionary(
                value => value.Source.Identity.CanonicalBasePath,
                StringComparer.Ordinal);
        if (!projection.Regions.Any(region => region.State == GeneratedNavigationRegionState.Available
                && region.Change?.Kind == GeneratedNavigationChangeKind.Update))
        {
            return findings;
        }

        var nonOptionalFindings = findings
            .Where(finding => finding.Code != IndexFindingCode.MetadataOptional)
            .ToArray();
        if (nonOptionalFindings.Length == 0
            || nonOptionalFindings.Any(finding => !IsSkippableMetadataFinding(
                finding,
                unavailableRegions,
                metadataByPath)))
        {
            return findings;
        }

        var findingPaths = nonOptionalFindings
            .Select(finding => finding.Details?.ParentPath)
            .Where(path => path is not null)
            .Cast<string>()
            .ToHashSet(StringComparer.Ordinal);
        if (!findingPaths.SetEquals(unavailableRegions.Keys))
        {
            return findings;
        }

        return findings
            .Select(finding => finding.Code == IndexFindingCode.MetadataUnsafe
                ? new IndexFinding(
                    code: IndexFindingCode.MetadataSkipped,
                    sourceOccurrence: finding.SourceOccurrence,
                    source: finding.Source,
                    cause: finding.Cause,
                    candidates: finding.Candidates)
                {
                    Details = finding.Details,
                }
                : finding)
            .ToArray();
    }

    private static bool IsSkippableMetadataFinding(
        IndexFinding finding,
        IReadOnlyDictionary<string, GeneratedNavigationRegion> unavailableRegions,
        IReadOnlyDictionary<string, GeneratedNavigationMetadata> metadataByPath)
    {
        if (finding.Code != IndexFindingCode.MetadataUnsafe
            || finding.Details is not
            {
                ParentPath: { } parentPath,
                MetadataProblem: { } metadataProblem
            }
            || !unavailableRegions.TryGetValue(parentPath, out var region)
            || region.UnavailableReason is not (GeneratedNavigationRegionUnavailableReason.MetadataInvalid
                or GeneratedNavigationRegionUnavailableReason.MetadataUnavailable)
            || finding.Source is not { } source
            || !metadataByPath.TryGetValue(source.Path, out var metadata)
            || !IsIndependentSkippableMetadataSource(metadata.Source.Base.Form)
            || (metadataProblem == IndexMetadataProblem.Missing
                && !IsOptionalMetadataSource(metadata.Source.Base.Form)))
        {
            return false;
        }

        return metadataProblem is IndexMetadataProblem.Missing
            or IndexMetadataProblem.Invalid
            or IndexMetadataProblem.UnclosedFrontmatter;
    }

    private static bool IsOptionalMetadataSource(SourceDocumentForm form)
        => form == SourceDocumentForm.Markdown || SourceFormClassifier.IsEntrypoint(form);

    private static bool IsIndependentSkippableMetadataSource(SourceDocumentForm form)
        => IsOptionalMetadataSource(form) || form == SourceDocumentForm.Skill;

    private static IReadOnlyList<IndexFinding> DeduplicateFindings(IEnumerable<IndexFinding> findings)
    {
        return findings
            .DistinctBy(finding => (
                finding.Code,
                finding.SourceOccurrence,
                SourcePath: finding.Source?.Path,
                SourceId: finding.Source?.Id,
                finding.Cause))
            .ToArray();
    }

    private sealed record IndexProjectionDocumentAcquisition
    {
        private IndexProjectionDocumentAcquisition(
            MarkdownDocumentFacts? document,
            IndexFindingCode? findingCode)
        {
            Document = document;
            FindingCode = findingCode;
        }

        internal bool IsComplete => FindingCode is null;

        private MarkdownDocumentFacts? Document { get; }

        private IndexFindingCode? FindingCode { get; }

        internal MarkdownDocumentFacts ReadDocument()
            => Document
                ?? throw new InvalidOperationException("A complete Index document acquisition requires its document.");

        internal IndexFindingCode ReadFindingCode()
            => FindingCode
                ?? throw new InvalidOperationException("An unavailable Index document acquisition requires its finding code.");

        internal static IndexProjectionDocumentAcquisition Complete(MarkdownDocumentFacts document)
        {
            ArgumentNullException.ThrowIfNull(document);
            return new(document, null);
        }

        internal static IndexProjectionDocumentAcquisition Unavailable(IndexFindingCode findingCode)
        {
            return new(null, findingCode);
        }
    }
}

internal enum IndexProjectionDocumentRole
{
    Target,
    Metadata,
}
