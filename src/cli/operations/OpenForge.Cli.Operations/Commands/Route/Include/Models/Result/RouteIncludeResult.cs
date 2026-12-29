using OpenForge.Cli.Core.Commands.Route.Shared.Recovery.Models;
using OpenForge.Cli.Core.Commands.Route.Shared.Inclusion.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Definitions.Shared.Commands;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;

namespace OpenForge.Cli.Core.Commands.Route.Include.Models.Result;

internal sealed record RouteIncludeResult : ICliCommandResult
{
    internal RouteRecoveryHistory RecoveryHistory { get; init; } = RouteRecoveryHistory.Empty;

    internal string RecoveryHistoryCode => RouteIncludeDefinitions.RecoveryHistoryCode;

    internal string RecoveryCoverageUnavailableCode => RouteIncludeDefinitions.RecoveryCoverageUnavailableCode;

    public string Command => RouteIncludeDefinitions.CommandIdentity;
    public CliSemanticStatus Status => Outcome.Status;
    public required CliWorkspace? Workspace { get; init; }
    public CliNextAction? Next => Status switch
    {
        CliSemanticStatus.Complete when !Outcome.HasUnlistedDocuments => null,
        CliSemanticStatus.Complete when DryRun =>
            new(CliRetryCommand.Build(["route", "include", Requested]), "Apply the checked plan.") { AppliesRequest = true },
        CliSemanticStatus.Complete => new("open-forge index", "List the folder's documents in its catalogue."),
        CliSemanticStatus.Invalid => new("open-forge route include --help", "Correct the named input and retry."),
        CliSemanticStatus.Attention => new("open-forge cleanup", "Review the retained recovery artifact."),
        _ => new("open-forge route include --help", "Review the reported cause and retry from a fresh preview."),
    };
    internal string? WorkspacePath => Workspace?.LexicalRoot;
    internal bool WorkspaceExplicit => Workspace?.SelectedBy == CliWorkspaceSelectionMethod.ExplicitWorkspace;
    internal required string Requested { get; init; }
    internal bool DryRun { get; init; }
    internal required RouteInclusionOutcome Outcome { get; init; }
}
