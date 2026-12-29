using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Result;
using OpenForge.Cli.Core.Commands.Route.Shared.Filesystem;
using OpenForge.Cli.Core.Commands.Route.Shared.Models.Filesystem;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Models.Document;
using OpenForge.Cli.Core.Commands.Route.Shared.Ownership;
using OpenForge.Cli.Core.Framework.Mutation.Validation;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Framework.Workspace.Shared.Runtime;

namespace OpenForge.Cli.Core.Commands.Route.Remove.Shared.Planning;

internal sealed class RouteRemoveCategoryInventoryReader(
    PhysicalPathResolver physicalPathResolver,
    FileExpectationValidator expectationValidator)
{
    private readonly RouteCategoryFilesystemReader _filesystemReader = new(
        physicalPathResolver,
        expectationValidator);

    internal async ValueTask<RouteRemoveCategoryInventoryResult> ReadAsync(
        RouteRemoveResolvedSubject subject,
        WorkspaceLayoutRead layoutRead,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(subject);
        var ownership = layoutRead.Ownership;
        var settings = layoutRead.Settings.ForEdit();
        if (RouteRemovePersistencePlanner.ValidateObservedState(subject, ownership, settings) is { } persistenceFinding)
        {
            return Stop(
                subject,
                ownership,
                persistenceFinding.Code,
                persistenceFinding.Status,
                persistenceFinding.Cause,
                persistenceFinding.Target);
        }

        return await ReadTrustedInventoryAsync(subject, ownership, settings, cancellationToken)
            .ConfigureAwait(false);
    }

    private async ValueTask<RouteRemoveCategoryInventoryResult> ReadTrustedInventoryAsync(
        RouteRemoveResolvedSubject subject,
        WorkspaceOwnershipRead ownership,
        WorkspaceSettingsRead settings,
        CancellationToken cancellationToken)
    {
        if (subject.Kind == RouteRemoveSubjectKind.Leaf)
        {
            return ReadLeaf(subject, ownership, settings);
        }

        var directory = SourceLogicalPath.ReadParent(subject.SelectedSource.Base.CanonicalPath);
        var readme = subject.Catalogue.Sources.FirstOrDefault(source =>
            source.Base.Form == SourceDocumentForm.ReadmeEntrypoint
            && source.Base.CanonicalPath.StartsWith(directory + "/", StringComparison.Ordinal));
        if (readme is not null)
        {
            return Stop(subject, ownership, RouteRemoveFindingCode.ProtectedTarget, CliSemanticStatus.Blocked,
                $"Removing this folder would delete '{readme.Base.CanonicalPath}'. Move the README out of the folder first.");
        }

        if (subject.Layers.Any(layer =>
            WorkspaceRuntimePaths.Contains(subject.Request.Workspace,
                SourceLogicalPath.ToLexicalPath(subject.Request.Workspace.PhysicalRoot, layer.Layer.CanonicalPath))
            || WorkspaceRuntimePaths.Contains(subject.Request.Workspace, layer.Layer.PhysicalPath)))
        {
            return Stop(subject, ownership, RouteRemoveFindingCode.CategoryUnsafe, CliSemanticStatus.Blocked,
                "The selected category is inside the reserved workspace runtime directory.");
        }

        var read = await _filesystemReader.ReadAsync(
            new RouteCategoryFilesystemRequest
            {
                Workspace = subject.Request.Workspace,
                EntrypointLogicalPath = subject.Layers[0].Snapshot.LogicalPath,
                Catalogue = subject.Catalogue,
                EntrypointPaths = [.. subject.Layers.Select(layer => layer.Layer.CanonicalPath)],
                ExposedPaths = subject.NavigationExposure.ExposedPaths,
            },
            cancellationToken).ConfigureAwait(false);
        return ReadFilesystemResult(subject, ownership, settings, read);
    }

    private static RouteRemoveCategoryInventoryResult ReadFilesystemResult(
        RouteRemoveResolvedSubject subject,
        WorkspaceOwnershipRead ownership,
        WorkspaceSettingsRead settings,
        RouteCategoryFilesystemRead read)
    {
        if (read.State == RouteCategoryFilesystemReadState.Complete)
        {
            return new RouteRemoveCategoryInventoryResult(
                new RouteRemoveCategoryInventory
                {
                    Subject = subject,
                    Ownership = ownership,
                    Settings = settings,
                    Items = [.. read.Items.Select(ProjectItem)],
                },
                boundary: null);
        }

        if (read.State == RouteCategoryFilesystemReadState.Interrupted)
        {
            return Stop(
                subject,
                ownership,
                RouteRemoveFindingCode.Interrupted,
                CliSemanticStatus.Interrupted,
                read.Cause ?? "Route Remove category inventory was interrupted.");
        }

        if (read.State == RouteCategoryFilesystemReadState.Unsafe)
        {
            return Stop(
                subject,
                ownership,
                RouteRemoveFindingCode.CategoryUnsafe,
                CliSemanticStatus.Blocked,
                read.Cause ?? "The selected category contains an unsafe filesystem item.");
        }

        return Stop(
            subject,
            ownership,
            RouteRemoveFindingCode.CategoryInventoryIncomplete,
            CliSemanticStatus.Incomplete,
            read.Cause ?? "The complete category filesystem inventory could not be established.");
    }

    private static RouteRemoveInventoryItem ProjectItem(RouteCategoryFilesystemItem item)
        => new()
        {
            Kind = item.Kind switch
            {
                RouteCategoryFilesystemItemKind.Directory => RouteRemoveItemKind.Directory,
                RouteCategoryFilesystemItemKind.Entrypoint => RouteRemoveItemKind.Entrypoint,
                RouteCategoryFilesystemItemKind.NativeSource => RouteRemoveItemKind.NativeSource,
                RouteCategoryFilesystemItemKind.RoutedMarkdown => RouteRemoveItemKind.RoutedMarkdown,
                RouteCategoryFilesystemItemKind.UnroutedMarkdown => RouteRemoveItemKind.UnroutedMarkdown,
                RouteCategoryFilesystemItemKind.Resource => RouteRemoveItemKind.Resource,
                _ => throw new ArgumentOutOfRangeException(nameof(item), item.Kind, "The category item kind is not defined."),
            },
            Layer = item.Layer is { } layer ? ReadLayer(layer) : null,
            SourceId = item.SourceId,
            SourcePath = item.SourcePath,
            RelativePath = item.RelativePath,
            Snapshot = item.Snapshot,
        };

    private static RouteRemoveCategoryInventoryResult ReadLeaf(
        RouteRemoveResolvedSubject subject,
        WorkspaceOwnershipRead ownership,
        WorkspaceSettingsRead settings)
        => new(
            new RouteRemoveCategoryInventory
            {
                Subject = subject,
                Ownership = ownership,
                Settings = settings,
                Items = [.. subject.Layers.Select(layer => new RouteRemoveInventoryItem
                {
                    Kind = RouteRemoveItemKind.RoutedMarkdown,
                    Layer = ReadLayer(layer.Layer.Kind),
                    SourceId = subject.SelectedSource.Identity.AutomaticId,
                    SourcePath = layer.Snapshot.LogicalPath,
                    RelativePath = Path.GetFileName(layer.Snapshot.LogicalPath),
                    Snapshot = layer.Snapshot,
                })],
            },
            boundary: null);

    private static RouteRemoveLayerKind ReadLayer(SourceLayerKind kind)
        => kind switch
        {
            SourceLayerKind.Base => RouteRemoveLayerKind.Base,
            SourceLayerKind.Overwrite => RouteRemoveLayerKind.Overwrite,
            _ => throw new ArgumentOutOfRangeException(
                nameof(kind),
                kind,
                "The source layer kind is not defined."),
        };

    private static RouteRemoveCategoryInventoryResult Stop(
        RouteRemoveResolvedSubject subject,
        WorkspaceOwnershipRead ownership,
        RouteRemoveFindingCode code,
        CliSemanticStatus status,
        string cause,
        string? target = null)
    {
        var formation = RouteRemoveBoundary.Start(subject.Request) with
        {
            Source = subject.Source,
            Subject = new RouteRemoveSubject { Kind = subject.Kind },
            Ownership = RouteRemoveOwnershipProjector.Project(ownership, subject),
        };
        return new RouteRemoveCategoryInventoryResult(
            inventory: null,
            RouteRemoveBoundary.Stop(
                formation,
                code,
                status,
                target ?? subject.SelectedSource.Identity.CanonicalBasePath,
                cause));
    }

}
