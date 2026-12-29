using OpenForge.Cli.Core.Presentation.Route.Shared.Recovery;
using OpenForge.Cli.Core.Presentation.Shared.Wording;
using OpenForge.Cli.Core.Commands.Route.Include.Models.Result;
using OpenForge.Cli.Core.Presentation.Route.Include.Models;
using OpenForge.Cli.Core.Presentation.Shared.Models;
using OpenForge.Cli.Core.Presentation.Route.Shared.Inclusion.Shared.Selection;
using OpenForge.Cli.Core.Presentation.Shared.Rendering;
using OpenForge.Cli.Core.Presentation.Shared.Selection.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;

namespace OpenForge.Cli.Core.Presentation.Route.Include.Shared.Selection;

internal static class RouteIncludeReportSelector
{
    internal const string FindingPrefix = "route-include";

    internal static CliReport<RouteIncludeData> Select(RouteIncludeResult result, CliSelection selection)
    {
        var outcome = result.Outcome;
        var path = outcome.Path ?? result.Requested;
        var kind = result.Status switch
        {
            CliSemanticStatus.Complete when outcome.NoOp => CliHeadlineKind.NothingToDo,
            CliSemanticStatus.Complete when result.DryRun => CliHeadlineKind.Preview,
            CliSemanticStatus.Complete => CliHeadlineKind.Done,
            CliSemanticStatus.Attention => CliHeadlineKind.Warnings,
            CliSemanticStatus.Invalid => CliHeadlineKind.CannotStart,
            CliSemanticStatus.Blocked => CliHeadlineKind.Blocked,
            CliSemanticStatus.Incomplete => CliHeadlineKind.Incomplete,
            CliSemanticStatus.Failed => CliHeadlineKind.Failed,
            CliSemanticStatus.Interrupted => CliHeadlineKind.Cancelled,
            _ => throw new ArgumentOutOfRangeException(nameof(result)),
        };
        var lockMessage = outcome.LockFailure is { } lockFailure ? CliFindingWording.WorkspaceLockUnavailable(lockFailure) : null;
        var sentence = kind switch
        {
            CliHeadlineKind.NothingToDo => global::OpenForge.Cli.OutputText.Route.Include.RouteIncludeText.NothingChanged(path),
            CliHeadlineKind.Preview => global::OpenForge.Cli.OutputText.Route.Include.RouteIncludeText.Preview(path),
            CliHeadlineKind.Done or CliHeadlineKind.Warnings => global::OpenForge.Cli.OutputText.Route.Include.RouteIncludeText.Done(path),
            _ => global::OpenForge.Cli.OutputText.Route.Include.RouteIncludeText.Failure(lockMessage ?? outcome.Cause ?? "The request could not complete."),
        };
        var code = outcome.Code is { } findingCode ? RouteInclusionWireVocabulary.FindingCode(FindingPrefix, findingCode) : null;
        var recovery = RouteInclusionWireVocabulary.Recovery(outcome.Recovery);
        return new CliReport<RouteIncludeData>
        {
            Command = result.Command,
            Status = result.Status,
            Headline = new CliHeadline(sentence, kind),
            HeadlineFindingCode = result.Status is CliSemanticStatus.Invalid or CliSemanticStatus.Blocked or CliSemanticStatus.Incomplete ? code : null,
            Workspace = result.WorkspacePath is { } workspace ? new CliWorkspaceEcho(workspace, result.WorkspaceExplicit) : null,
            Findings = (code is null ? Array.Empty<CliFinding>() :
            [
                new CliFinding
                {
                    Code = code, Severity = CliReportVocabulary.Severity(result.Status),
                    LockFailure = outcome.LockFailure,
                    Title = lockMessage is null ? outcome.Cause ?? sentence : global::OpenForge.Cli.OutputText.Shared.SharedText.TitleWorkspaceLockIsUnavailable(),
                    Message = lockMessage ?? outcome.Cause ?? sentence,
                    Subject = new CliSubject(outcome.Catalogue is null ? CliSubjectKind.File : CliSubjectKind.Directory, Path: path),
                    Actions = result.Next is { } next ? [next] : [],
                },
            ]).Concat(RouteRecoveryHistoryFindings.Read(result.RecoveryHistory,
                    result.RecoveryHistoryCode,
                    result.RecoveryCoverageUnavailableCode)).ToArray(),
            Effects = outcome.Effects.Select(effect => new CliEffect
            {
                Path = effect.Path,
                Kind = RouteInclusionWireVocabulary.Kind(effect.Kind),
                Action = effect.Before is null ? CliEffectAction.Created : CliEffectAction.Replaced,
                Outcome = RouteInclusionWireVocabulary.Effect(effect.State),
                Before = selection.Detail >= CliDetail.Full ? effect.Before : null,
                After = selection.Detail >= CliDetail.Full ? effect.After : null,
            }).ToArray(),
            Counts = [new CliCount("filesChanged", "Files changed", result.DryRun ? outcome.Effects.Length : outcome.Effects.Count(effect => RouteInclusionWireVocabulary.Effect(effect.State) == CliEffectOutcome.Done))],
            Recovery = new CliRecovery(outcome.RecoveryPath, recovery),
            Next = result.Next,
            Data = new RouteIncludeData
            {
                Mode = result.DryRun ? "dry-run" : "apply",
                Target = path,
                TargetKind = RouteInclusionWireVocabulary.TargetKind(outcome.TargetKind),
                Catalogue = outcome.Catalogue,
                Before = outcome.Before,
                After = outcome.After,
                RegisteredBefore = outcome.RegisteredBefore,
                RegisteredAfter = outcome.RegisteredAfter,
                Verified = outcome.Verified,
                HasUnlistedDocuments = outcome.HasUnlistedDocuments,
            },
        };
    }
}
