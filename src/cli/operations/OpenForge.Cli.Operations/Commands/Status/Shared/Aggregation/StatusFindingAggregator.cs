using OpenForge.Cli.Core.Commands.Status.Models.Operation;
using OpenForge.Cli.Core.Commands.Status.Models.Result;
using OpenForge.Cli.Core.Framework.Ownership;

namespace OpenForge.Cli.Core.Commands.Status.Shared.Aggregation;

internal static class StatusFindingAggregator
{
    internal static IReadOnlyList<StatusFinding> Build(
        StatusObservationSet observations,
        StatusFacts facts)
    {
        var findings = new StatusFindingCollector();
        StatusContextFindingAggregator.Add(findings, observations, facts);
        StatusLifecycleFindingAggregator.Add(findings, observations, facts.Lifecycle);
        StatusRecoveryFindingAggregator.Add(findings, observations.RecoveryResiduals, facts.Recovery);
        IReadOnlyList<StatusFinding> all = [.. findings.Complete(), .. facts.Library.Findings];
        if (observations.LayoutRead?.Ownership is not { IsUnreadable: true } ownership) return all;

        // One damaged record is one problem. Everything it leaves unknown follows from it and needs no finding of its own.
        return
        [
            new StatusFinding
            {
                Code = StatusFindingCode.OwnershipRecordUnreadable,
                Status = StatusDefinitions.ReadFindingStatus(StatusFindingCode.OwnershipRecordUnreadable),
                Subject = WorkspaceOwnershipDefinitions.RelativePath,
                Cause = ownership.Cause ?? "The ownership record could not be read.",
            },
            .. all.Where(finding => !FollowsFromOwnershipRecord(finding.Code)),
        ];
    }

    private static bool FollowsFromOwnershipRecord(StatusFindingCode code)
        => code is StatusFindingCode.GeneratedNavigationUnavailable
            or StatusFindingCode.FrameworkOwnershipObservation
            or StatusFindingCode.ExtensionOwnershipObservation
            or StatusFindingCode.LibraryOwnershipObservation
            or StatusFindingCode.LibraryRecordMalformed
            or StatusFindingCode.LibraryRecordUnavailable;
}
