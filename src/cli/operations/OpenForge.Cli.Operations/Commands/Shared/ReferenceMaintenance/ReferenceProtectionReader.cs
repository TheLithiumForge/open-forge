using OpenForge.Cli.Core.Commands.Shared.ReferenceMaintenance.Models;
using OpenForge.Cli.Core.Commands.Shared.RoutedMaintenance.Metadata;
using OpenForge.Cli.Core.Commands.Shared.RoutedMaintenance.Metadata.Models;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Shared.Observation;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Shared.Observation;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.Commands.Shared.ReferenceMaintenance;

internal sealed class ReferenceProtectionReader(PhysicalPathResolver paths)
{
    private static readonly RoutedMetadataCompletionPolicy ProtectionPolicy = new();
    internal async ValueTask<ReferenceProtectionRead> ReadAsync(CliWorkspace workspace, CancellationToken token)
    {
        var observation = await new WorkspaceLayoutReader(paths).ReadAsync(workspace, token).ConfigureAwait(false);
        return Read(observation);
    }

    internal static ReferenceProtectionRead Read(WorkspaceLayoutRead observation)
    {
        var ownership = observation.Ownership;
        var settings = observation.Settings;
        if (observation.State is not (WorkspaceLayoutReadState.Ready or WorkspaceLayoutReadState.Uninstalled)
            || observation.Layout is not { } layout) return new(null, []);
        if (ownership.State is not (WorkspaceOwnershipReadState.Absent or WorkspaceOwnershipReadState.Complete)
            || settings.State is not (WorkspaceSettingsReadState.Absent or WorkspaceSettingsReadState.Complete)) return new(null, []);
        return new(new()
        {
            Layout = layout,
            LayoutRead = observation,
            Settings = settings.Document,
            Ownership = ownership.Document,
        }, [ownership.Snapshot?.Expectation ?? FileExpectation.Missing(ownership.LogicalPath),
            settings.Snapshot?.Expectation ?? FileExpectation.Missing(settings.LogicalPath)]);
    }

    internal static bool Allows(string path, RoutedMetadataPolicyContext policy)
        // Library records do not own ordinary authored bytes; physical projections retain their no-follow boundaries.
        => ProtectionPolicy.Protection(path, policy)
            is RoutedMetadataEligibility.Eligible or RoutedMetadataEligibility.LibraryProjection;

    internal static bool AllowsAuthoredFile(string path, RoutedMetadataPolicyContext policy)
        => ProtectionPolicy.ReferenceProtection(path, policy)
            is RoutedMetadataEligibility.Eligible or RoutedMetadataEligibility.LibraryProjection;

    /// <summary>A file that was removed on purpose has no owner left to ask, so a link to it is an ordinary broken link.</summary>
    internal static bool IsRemoved(SourceLinkTarget target, RoutedMetadataPolicyContext policy)
        => target is { Resolution: SourceLinkTargetResolution.Missing, Path: { } path }
            && ProtectionPolicy.ReferenceProtection(path, policy) == RoutedMetadataEligibility.SettingsExcluded;

    internal static ReferenceProtection Read(string path, RoutedMetadataPolicyContext policy)
        => new(ProtectionPolicy.Protection(path, policy),
            policy.Ownership.ManagedPaths().FirstOrDefault(claim => claim.Path == path));

    internal static ReferenceProtection ReadAuthoredFile(string path, RoutedMetadataPolicyContext policy)
        => new(ProtectionPolicy.ReferenceProtection(path, policy),
            policy.Ownership.ManagedPaths().FirstOrDefault(claim => claim.Path == path));
}
