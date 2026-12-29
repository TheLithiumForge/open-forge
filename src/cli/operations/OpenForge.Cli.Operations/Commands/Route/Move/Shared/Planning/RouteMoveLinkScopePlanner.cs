using OpenForge.Cli.Core.Commands.Route.Move.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Result;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Shared.Serialization;
using OpenForge.Cli.Core.Framework.Sources.Identity;

namespace OpenForge.Cli.Core.Commands.Route.Move.Shared.Planning;

internal static class RouteMoveLinkScopePlanner
{
    /// <summary>The settings change when the link scope names a moved path, or the reason why the settings can't follow the move.</summary>
    internal static (PlannedFileChange? Change, string? Problem) Build(RouteMoveResolvedDestination destination)
    {
        if (destination.Inventory.Settings is not { Snapshot: { } snapshot } settings) return (null, null);
        var layers = destination.Subject.Layers.Select(layer => (Source: layer.SourcePath, Destination: layer.DestinationPath)).ToArray();
        (string Source, string Destination)? folderMove = null;
        if (destination.Subject.Kind == RouteMoveSubjectKind.Category)
            folderMove = (SourceLogicalPath.ReadParent(destination.Inventory.Subject.Source.Path
                ?? throw new InvalidOperationException("A move subject requires its path.")),
                SourceLogicalPath.ReadParent(destination.Destination.Path
                ?? throw new InvalidOperationException("A move destination requires its path.")));
        if (!WorkspaceSettingsCodec.MovesLinkScope(settings.Document, layers, folderMove)) return (null, null);
        if (settings.ForEdit() is { State: WorkspaceSettingsReadState.Invalid } unusable) return (null, unusable.Cause);
        var bytes = WorkspaceSettingsCodec.MoveLinkScope(snapshot.Bytes.ToArray(), layers, folderMove);
        return (bytes is null ? null : PlannedFileChange.Replace(snapshot.Expectation, bytes), null);
    }
}
