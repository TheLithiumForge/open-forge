using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Distribution.Models;
using System.Collections.ObjectModel;
using OpenForge.Cli.Core.Framework.Distribution.Shared.Sources;
using System.Text;
using OpenForge.Cli.Core.Commands.Route.Init.Models.Result;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Sources.Routing;
using OpenForge.Cli.Core.Framework.Workspace.Models;

using OpenForge.Cli.Core.Commands.Route.Init.Models.Planning;

namespace OpenForge.Cli.Core.Commands.Route.Init.Shared.Planning;

internal sealed class RouteInitFrameworkAlignmentBuilder
{
    private const string NoScaffold = "The Framework has no scaffold for this route. Leave out --framework to create the route without one.";

    private readonly SourceRouteTopologyBuilder _topologyBuilder = new();
    private readonly RouteInitTargetPlanner _targetPlanner = new();

    internal RouteInitFrameworkAlignmentBuild Build(
        WorkspaceLayout layout,
        RouteInitTargetFacts requested,
        IReadOnlyList<SourceLogicalSource> payloadSources,
        FrameworkPayload payload)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(requested);
        ArgumentNullException.ThrowIfNull(payloadSources);
        var requestedId = string.Join('/', requested.RequestedSegments);
        var canonical = payloadSources.SingleOrDefault(source =>
            SourceFormClassifier.IsEntrypoint(source.Base.Form)
            && source.Identity.AutomaticId == requestedId);
        var isRestoration = canonical is not null
            && (requested.RequestedSegments.Count == 1
                || requested.RequestedSegments.Count == 2 && requested.RequestedSegments[0] == WorkspaceCategoryNames.Memory)
            && (requested.Kind != RouteInitTargetKind.ExactPath
                || requested.CanonicalPath == canonical.Identity.CanonicalBasePath);
        if (requested.RequestedSegments.Count < 2 && !isRestoration)
        {
            return Blocked(NoScaffold);
        }

        var topology = _topologyBuilder.Build(payloadSources, loaderRootPaths: []);
        IReadOnlyList<FrameworkSourceAlignment.Candidate> candidates = isRestoration
            ? [new(requested.RequestedSegments, Enumerable.Range(0, requested.RequestedSegments.Count).ToArray())]
            : FrameworkSourceAlignment.ReadCandidates(requested.RequestedSegments, payloadSources);
        if (candidates.Count != 1)
        {
            return Blocked(candidates.Count == 0
                ? NoScaffold
                : "This route fits more than one Framework scaffold. Leave out --framework to create the route without one.");
        }

        var candidate = candidates[0];
        var concreteSegments = requested.RequestedSegments.ToArray();
        var managedPositions = candidate.ManagedPositions.ToArray();
        for (var index = 0; index < concreteSegments.Length; index++)
        {
            var managedIndex = Array.IndexOf(managedPositions, index);
            if (managedIndex >= 0)
            {
                concreteSegments[index] = candidate.ManagedSegments[managedIndex];
                continue;
            }

            if (requested.Kind == RouteInitTargetKind.SourceId)
            {
                if (!TrySlugScope(concreteSegments[index], out var slug))
                {
                    return Blocked("A Framework Route Init scope label cannot be converted to one safe concrete slug.");
                }

                concreteSegments[index] = slug;
            }
        }

        var alignedTarget = _targetPlanner.ResolveAlignedFrameworkTarget(layout, requested, concreteSegments);
        var alignedSegments = BuildSegments(
            layout,
            alignedTarget,
            candidate,
            payloadSources,
            payload);
        return new RouteInitFrameworkAlignmentBuild(
            RouteInitFrameworkAlignmentState.Complete,
            new RouteInitFrameworkAlignment(
                alignedTarget,
                alignedSegments,
                payloadSources,
                topology)
            { IsCanonicalRestoration = isRestoration },
            Cause: null);
    }

    private static IReadOnlyList<RouteInitFrameworkAlignedSegment> BuildSegments(
        WorkspaceLayout layout,
        RouteInitTargetFacts target,
        FrameworkSourceAlignment.Candidate candidate,
        IReadOnlyList<SourceLogicalSource> payloadSources,
        FrameworkPayload payload)
    {
        var concrete = target.CanonicalSegments
            ?? throw new InvalidOperationException("A complete Framework alignment requires concrete segments.");
        var results = new List<RouteInitFrameworkAlignedSegment>(concrete.Count);
        var managedPositions = candidate.ManagedPositions.ToArray();
        for (var position = 0; position < concrete.Count; position++)
        {
            var destinationSegments = concrete.Take(position + 1).ToArray();
            var destinationPath = position == concrete.Count - 1
                && target.Kind == RouteInitTargetKind.ExactPath
                ? target.CanonicalPath
                    ?? throw new InvalidOperationException(
                        "An exact Framework alignment requires its requested entrypoint path.")
                : RouteInitTargetPlanner.ReadChainPaths(
                    layout, new RouteInitTargetFacts(
                        target.Requested,
                        target.Kind,
                        target.RequestedSegments,
                        destinationSegments,
                        string.Join('/', destinationSegments),
                        canonicalPath: null))[^1];

            var managedIndex = Array.IndexOf(managedPositions, position);
            if (managedIndex < 0)
            {
                results.Add(new RouteInitFrameworkAlignedSegment(
                    concrete[position],
                    RouteInitFrameworkSegmentRole.Scope,
                    CreateDestinationSource(layout, destinationPath, source: null),
                    SourceAssetPath: null));
                continue;
            }

            var sourceId = string.Join('/', candidate.ManagedSegments.Take(managedIndex + 1));
            var source = payloadSources.Single(value =>
                SourceFormClassifier.IsEntrypoint(value.Base.Form)
                && string.Equals(value.Identity.AutomaticId, sourceId, StringComparison.Ordinal));
            results.Add(new RouteInitFrameworkAlignedSegment(
                concrete[position],
                managedIndex == 0
                    ? RouteInitFrameworkSegmentRole.InstalledRoot
                    : RouteInitFrameworkSegmentRole.Managed,
                CreateDestinationSource(layout, destinationPath, source),
                FrameworkSourceAlignment.ReadAsset(layout, source.Identity.CanonicalBasePath, payload)?.Path
                    ?? throw new InvalidOperationException("A Framework source requires its package asset.")));
        }

        return results;
    }

    private static SourceLogicalSource CreateDestinationSource(
        WorkspaceLayout layout,
        string canonicalPath,
        SourceLogicalSource? source)
    {
        if (!SourceFormClassifier.TryClassify(layout, canonicalPath, out var form)
            || !SourceFormClassifier.IsEntrypoint(form))
        {
            throw new InvalidOperationException("A Framework Route Init destination must be one canonical entrypoint.");
        }

        var id = SourceIdentity.DeriveId(layout, canonicalPath)
            ?? throw new InvalidOperationException("A Framework Route Init destination requires one source identity.");
        var baseLayer = new SourceLayer(
            canonicalPath,
            Path.GetFullPath(SourceLogicalPath.ToLexicalPath(layout.Workspace.PhysicalRoot, canonicalPath)),
            form,
            SourceLayerKind.Base);
        SourceLayer? overwrite = null;
        if (source?.Overwrite is not null)
        {
            var overwritePath = SourceOverwritePath.ReadAdjacentPath(canonicalPath);
            overwrite = new SourceLayer(
                overwritePath,
                Path.GetFullPath(SourceLogicalPath.ToLexicalPath(layout.Workspace.PhysicalRoot, overwritePath)),
                OpenForge.Cli.Core.Framework.Sources.Models.Identity.SourceDocumentForm.OverwriteCompanion,
                SourceLayerKind.Overwrite);
        }

        return new SourceLogicalSource(new SourceLogicalIdentity(id, canonicalPath), baseLayer, overwrite);
    }

    private static bool TrySlugScope(string value, out string slug)
    {
        var builder = new StringBuilder(value.Length);
        var pendingSeparator = false;
        foreach (var rune in value.EnumerateRunes())
        {
            if (Rune.IsLetter(rune))
            {
                AppendPendingSeparator(builder, ref pendingSeparator);
                builder.Append(Rune.ToLowerInvariant(rune));
            }
            else if (Rune.IsDigit(rune))
            {
                AppendPendingSeparator(builder, ref pendingSeparator);
                builder.Append(rune);
            }
            else if (Rune.IsWhiteSpace(rune) || rune.Value is '_' or '-')
            {
                pendingSeparator = builder.Length > 0;
            }
            else
            {
                slug = string.Empty;
                return false;
            }
        }

        slug = builder.ToString();
        return slug.Length > 0 && slug is not "." and not "..";
    }

    private static void AppendPendingSeparator(StringBuilder builder, ref bool pendingSeparator)
    {
        if (pendingSeparator && builder.Length > 0)
        {
            builder.Append('-');
        }

        pendingSeparator = false;
    }

    private static RouteInitFrameworkAlignmentBuild Blocked(string cause)
        => new(RouteInitFrameworkAlignmentState.Blocked, Alignment: null, cause);

}
