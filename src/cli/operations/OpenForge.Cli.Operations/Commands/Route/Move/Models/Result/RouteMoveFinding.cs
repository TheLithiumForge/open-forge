using OpenForge.Cli.Core.Commands.Shared.Models.Mutation;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.Core.Commands.Route.Move.Models.Result;

internal sealed record RouteMoveFinding
{
    internal WorkspaceLockFailureInfo? LockFailure { get; init; }

    /// <summary>The files an ambiguous source ID could mean.</summary>
    internal IReadOnlyList<string> CandidatePaths { get; init; } = [];

    private const int MaximumCauseLength = 256;

    internal RouteMoveFinding(
        RouteMoveFindingCode code,
        CliSemanticStatus status,
        string? target,
        string cause)
    {
        if (!Enum.IsDefined(code))
        {
            throw new ArgumentOutOfRangeException(
                nameof(code),
                code,
                "The Route Move finding code is not defined.");
        }

        _ = CliStatusDefinitions.Read(status);
        if (status == CliSemanticStatus.Complete && code is not (RouteMoveFindingCode.OwnershipUnavailable or RouteMoveFindingCode.FileSkipped))
        {
            throw new ArgumentException(
                "A Route Move finding cannot carry complete status.",
                nameof(status));
        }

        if (target is not null && target.Length == 0)
        {
            throw new ArgumentException(
                "A Route Move finding target cannot be empty.",
                nameof(target));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(cause);
        if (code == RouteMoveFindingCode.RecoveryConflict)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(target);
        }

        Code = code;
        Status = status;
        Target = target;
        Cause = cause.Length <= MaximumCauseLength
            ? cause
            : cause[..MaximumCauseLength];
    }

    internal RouteMoveFindingCode Code { get; }

    internal CliSemanticStatus Status { get; }

    internal string? Target { get; }

    internal string Cause { get; }
}
