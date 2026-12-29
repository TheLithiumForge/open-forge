using OpenForge.Cli.Core.Commands.Route.Move.Models.Operation;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Request;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Result;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Models.Document;
using OpenForge.Cli.Core.Commands.Route.Shared.Ownership;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Commands.Route.Move.Shared.Planning;

namespace OpenForge.Cli.Core.Commands.Route.Move.Shared.Application;

internal sealed partial class RouteMovePostMoveObserver
{
    private async ValueTask<DestinationObservation> ResolveDestinationAsync(
        RouteMovePlan plan,
        CancellationToken cancellationToken)
    {
        var path = plan.Projection.Destination.Destination.Path
            ?? throw new InvalidOperationException("A complete Route Move plan requires its destination path.");
        var reference = SourceWorkspaceRelativePath.LiteralReferencePrefix + path;
        var request = new RouteMoveRequest(plan.Request.Workspace, reference, reference, RouteMoveMode.Apply);
        var resolved = await _subjectResolver.ResolveAsync(
            request,
            cancellationToken).ConfigureAwait(false);
        if (resolved.Subject is not { } subject)
        {
            return DestinationObservation.Stop(ReadBoundary(cancellationToken));
        }

        var read = await _inventoryReader.ReadAsync(
            subject,
            cancellationToken).ConfigureAwait(false);
        if (read.Inventory is not { } inventory)
        {
            return DestinationObservation.Stop(ReadBoundary(cancellationToken));
        }

        var mismatch = ReadDestinationMismatch(plan, inventory);
        return mismatch is null
            ? DestinationObservation.Complete(inventory)
            : DestinationObservation.Stop(Failed(mismatch));
    }

    private static string? ReadDestinationMismatch(
        RouteMovePlan plan,
        RouteMoveCategoryInventory actual)
    {
        var expected = plan.Projection.Destination;
        var subject = actual.Subject;
        var original = expected.Inventory.Subject;
        if (!RouteMoveMaintenanceBoundaryInspector.SameBoundary(original.Catalogue.Layout,
                original.SelectedSource.Base.CanonicalPath, subject.SelectedSource.Base.CanonicalPath))
            return "The final Route Move destination changed its maintenance registration.";
        if (RouteMoveMaintenanceBoundaryInspector.IsOutside(original.Catalogue, original.SelectedSource.Base.CanonicalPath))
        {
            var before = RouteMoveMaintenanceBoundaryInspector.Observation(plan.LayoutRead, original.SelectedSource.Base.CanonicalPath);
            var after = RouteMoveMaintenanceBoundaryInspector.Observation(subject.LayoutRead, subject.SelectedSource.Base.CanonicalPath);
            if (before is null || after is null || before.Descriptor.DirectoryPath != after.Descriptor.DirectoryPath
                || before.Descriptor.CataloguePath != after.Descriptor.CataloguePath
                || !string.Equals(before.PhysicalDirectory, after.PhysicalDirectory, StringComparison.Ordinal))
                return "The final Route Move destination changed its registered physical boundary.";
        }
        if (subject.Kind != expected.Subject.Kind
            || subject.SelectedSource.Identity.AutomaticId != expected.Destination.Id
            || subject.SelectedSource.Identity.CanonicalBasePath != expected.Destination.Path)
        {
            return "The final Route Move destination subject identity or form changed.";
        }

        if (ReadLifecycleMismatch(plan.Projection.Ownership, actual.Ownership) is { } lifecycleCause)
        {
            return lifecycleCause;
        }

        if (!LayersMatch(expected.Subject.Layers, subject.Layers))
        {
            return "The final Route Move destination layers changed.";
        }

        var itemsMatch = subject.Kind == RouteMoveSubjectKind.Leaf
            ? actual.Items.All(item => item.Kind != RouteMoveItemKind.Directory)
            : ItemsMatch(
                actual.Subject.Catalogue.Layout,
                expected.Subject.Items,
                actual.Items);
        return itemsMatch ? null : "The final Route Move destination inventory changed.";
    }

    private static bool LayersMatch(
        IReadOnlyList<RouteMoveSubjectLayer> expected,
        IReadOnlyList<RouteMoveResolvedLayer> actual)
        => expected.Count == actual.Count
            && expected.All(layer => actual.Any(candidate => candidate.Layer.Kind switch
            {
                SourceLayerKind.Base => layer.Layer == RouteMoveLayerKind.Base
                    && layer.DestinationPath == candidate.Layer.CanonicalPath,
                SourceLayerKind.Overwrite => layer.Layer == RouteMoveLayerKind.Overwrite
                    && layer.DestinationPath == candidate.Layer.CanonicalPath,
                _ => false,
            }));

    private static bool ItemsMatch(
        WorkspaceLayout layout,
        IReadOnlyList<RouteMoveSubjectItem> expected,
        IReadOnlyList<RouteMoveInventoryItem> actual)
        => expected.Count == actual.Count
            && expected.All(item => actual.Any(candidate =>
                item.DestinationPath == Canonical(layout.Workspace.LexicalRoot, candidate.SourcePath)
                && item.Kind == candidate.Kind
                && item.Layer == candidate.Layer
                && ExpectedDestinationId(layout, item) == candidate.SourceId));

    private static string? ExpectedDestinationId(WorkspaceLayout layout, RouteMoveSubjectItem item)
        => item.SourceId is null ? null : SourceIdentity.DeriveMovedId(layout, item.SourceId, item.SourcePath, item.DestinationPath);

    private static string? ReadLifecycleMismatch(
        WorkspaceOwnershipRead expected,
        WorkspaceOwnershipRead actual)
    {
        if (expected.State != actual.State || expected.Cause != actual.Cause)
        {
            return "The final Route Move ownership observation changed.";
        }

        if (expected.Snapshot?.Expectation != actual.Snapshot?.Expectation)
        {
            return "The final Route Move ownership lock expectation changed.";
        }

        return RouteOwnershipEvidence.Claims(expected).SequenceEqual(RouteOwnershipEvidence.Claims(actual))
            ? null
            : "The final Route Move ownership claims changed.";
    }

    private static string Canonical(string workspaceRoot, string path)
        => Path.GetRelativePath(workspaceRoot, path)
            .Replace(Path.DirectorySeparatorChar, '/');

    private sealed record DestinationObservation(
        RouteMoveCategoryInventory? Inventory,
        RouteMovePostMoveVerification? Verification)
    {
        internal static DestinationObservation Complete(RouteMoveCategoryInventory inventory)
            => new(inventory, Verification: null);

        internal static DestinationObservation Stop(RouteMovePostMoveVerification verification)
            => new(Inventory: null, verification);
    }
}
