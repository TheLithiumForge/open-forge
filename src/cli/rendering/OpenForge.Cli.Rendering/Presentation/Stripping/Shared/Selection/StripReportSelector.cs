using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Presentation.Shared.Models;
using OpenForge.Cli.Core.Presentation.Shared.Selection.Models;
using OpenForge.Cli.Core.Presentation.Stripping.Models;
using OpenForge.Cli.Core.Presentation.Stripping.Shared.Wording;
using OpenForge.Cli.Core.Presentation.Shared.Wording;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;
using OpenForge.Cli.OutputText.Export;
using OpenForge.Cli.OutputText.Strip;
using OpenForge.Cli.OutputText.Uninstall;

namespace OpenForge.Cli.Core.Presentation.Stripping.Shared.Selection;

internal static class StripReportSelector
{
    private const string DryRunMode = "dry-run";
    private const string ApplyMode = "apply";

    internal static CliReport<StripData> Select(StripResult result, CliSelection selection)
    {
        var error = result.Findings.FirstOrDefault(finding => finding.Severity == StripFindingSeverity.Error);
        var full = selection.Detail >= CliDetail.Full;
        var included = result.Findings.FirstOrDefault(finding => finding.Code == StripFindingCode.IncludedLines);
        return new CliReport<StripData>
        {
            Command = result.Command,
            Status = result.Status,
            Headline = Headline(result, error),
            HeadlineFindingCode = error is not null && result.Status is CliSemanticStatus.Invalid or CliSemanticStatus.Blocked or CliSemanticStatus.Incomplete
                ? StripWireVocabulary.FindingCode(result.Command, error.Code)
                : null,
            Workspace = result.WorkspacePath is { } workspace ? new CliWorkspaceEcho(workspace, result.WorkspaceExplicit) : null,
            Findings = [.. result.Findings.Select(finding => Finding(result, finding))],
            Effects = [.. result.Plan.SelectMany(entry => Effects(result.Kind, entry, EffectOutcome(result.Outcome), full))],
            Counts = Counts(result),
            Recovery = new CliRecovery(result.RecoveryPath, result.Recovery switch
            {
                StripRecoveryState.NotRequired => CliRecoveryDisposition.NotRequired,
                StripRecoveryState.Removed => CliRecoveryDisposition.Removed,
                StripRecoveryState.Retained => CliRecoveryDisposition.Retained,
                StripRecoveryState.Unknown => CliRecoveryDisposition.Unknown,
                _ => throw new ArgumentOutOfRangeException(nameof(result), result.Recovery, "The strip recovery state is not defined."),
            }),
            Next = result.Next,
            Data = new StripData
            {
                Mode = result.DryRun ? DryRunMode : ApplyMode,
                Strip = [.. result.PartNames],
                Flatten = result.Flatten,
                Destination = result.Destination,
                Plan = [.. result.Plan.Select(entry => new StripDataPlanEntry
                {
                    Action = StripWireVocabulary.ActionName(entry.Action),
                    Path = entry.Path,
                    To = entry.To,
                    Reason = StripWireVocabulary.ReasonName(entry.Reason),
                    Parts = [.. entry.Parts.Select(StripWireVocabulary.RewritePartName)],
                    Before = entry.Before,
                    After = entry.After,
                    Outcome = OutcomeName(result.Outcome),
                    Because = StripPlanWording.Because(entry),
                    IsExpected = !entry.Named && entry.Reason is StripPlanReason.Framework or StripPlanReason.Extension or StripPlanReason.EmptyFolder,
                })],
                PlanHeading = result.Plan.IsEmpty || result.Status is CliSemanticStatus.Complete or CliSemanticStatus.Attention
                    ? null : StripText.PlannedHeading(result.Outcome == StripRunOutcome.Unknown),
                Kept = [.. result.Kept.Select(kept => new StripDataKept(kept.Path, StripWireVocabulary.KeptReasonName(kept.Reason), kept.Because, kept.IsOwnFile))],
                KeptHints = StripKeptHints.Read(result),
                OwnFiles = result.OwnFiles.Sum(folder => folder.Paths.Length),
                OwnFolders = [.. result.OwnFiles.Select(folder => new StripDataOwnFiles(folder.Folder, folder.Paths))],
                // The shared report lists information findings at full detail or with an explicit filter. Otherwise each one
                // the Kept list doesn't show already gets its line here.
                Notices = !full && selection.Filter is null
                    ? [.. result.Findings.Where(finding => finding.Severity == StripFindingSeverity.Info && !HasItsOwnPart(finding.Code)).Select(finding => finding.Message)]
                    : [],
                IncludedLines = included is null ? null : [.. included.IncludedLines.Select(line => new StripDataIncludedLine(line.Path, line.Line))],
                IncludedIn = included?.Path,
                Collisions = [.. result.Collisions.Select(collision => new StripDataCollision(collision.Path, collision.Sources))],
                Verified = result.Verified,
            },
        };
    }

    // The Kept list and the list of included lines show these already.
    private static bool HasItsOwnPart(StripFindingCode code)
        => code is StripFindingCode.EditedKept or StripFindingCode.EntrypointKept or StripFindingCode.TargetUnavailable
            or StripFindingCode.FolderKept or StripFindingCode.RuntimeRetained or StripFindingCode.IncludedLines;

    private static CliHeadline Headline(StripResult result, StripFinding? error)
    {
        var changes = result.Plan.Length;
        if (result.Status == CliSemanticStatus.Complete && result.NoOp)
        {
            return new CliHeadline(result.Recorded ? UninstallText.NothingToDo() : UninstallText.NothingRecorded(), CliHeadlineKind.NothingToDo);
        }

        if (result.Status is CliSemanticStatus.Complete or CliSemanticStatus.Attention)
        {
            var kind = result.Status == CliSemanticStatus.Attention ? CliHeadlineKind.Warnings : CliHeadlineKind.Done;
            if (result.Kind == StripCommandKind.Export)
            {
                // An export writes every copied file plus every rewritten or moved one.
                var files = result.Copied + result.Plan.Count(entry => entry.Action != StripPlanAction.Delete);
                var destination = result.Destination ?? string.Empty;
                return result.DryRun
                    ? new CliHeadline(ExportText.Preview(files, destination), CliHeadlineKind.Preview)
                    : new CliHeadline(ExportText.Done(files, destination), kind);
            }

            return result.DryRun
                ? new CliHeadline(UninstallText.Preview(changes), CliHeadlineKind.Preview)
                : new CliHeadline(UninstallText.Done(changes), kind);
        }

        var message = error?.LockFailure is { } lockFailure
            ? CliFindingWording.WorkspaceLockUnavailable(lockFailure)
            : error?.Message ?? result.Findings.FirstOrDefault()?.Message ?? string.Empty;
        return new CliHeadline(StripText.Failure(message), result.Status switch
        {
            CliSemanticStatus.Invalid => CliHeadlineKind.CannotStart,
            CliSemanticStatus.Blocked => CliHeadlineKind.Blocked,
            CliSemanticStatus.Incomplete => CliHeadlineKind.Incomplete,
            CliSemanticStatus.Interrupted => CliHeadlineKind.Cancelled,
            _ => CliHeadlineKind.Failed,
        });
    }

    private static CliFinding Finding(StripResult result, StripFinding finding)
    {
        IReadOnlyList<CliNextAction> actions = finding.Severity == StripFindingSeverity.Error && result.Next is { } next ? [next] : [];
        return new()
        {
            Code = StripWireVocabulary.FindingCode(result.Command, finding.Code),
            Severity = finding.Severity switch
            {
                StripFindingSeverity.Error => CliSeverity.Error,
                StripFindingSeverity.Warning => CliSeverity.Warning,
                StripFindingSeverity.Info => CliSeverity.Info,
                _ => throw new ArgumentOutOfRangeException(nameof(finding), finding.Severity, "The strip finding severity is not defined."),
            },
            LockFailure = finding.LockFailure,
            Title = finding.LockFailure is not null
                ? global::OpenForge.Cli.OutputText.Shared.SharedText.TitleWorkspaceLockIsUnavailable()
                : StripText.FindingTitle(StripWireVocabulary.FindingSuffix(finding.Code)),
            Message = finding.LockFailure is { } lockFailure ? CliFindingWording.WorkspaceLockUnavailable(lockFailure) : finding.Message,
            Subject = Subject(result, finding),
            Resolution = Resolution(finding, actions),
            Actions = actions,
        };
    }

    private static CliSubject Subject(StripResult result, StripFinding finding)
    {
        if (finding.Path is { } path)
        {
            return new CliSubject(CliSubjectKind.File, Path: path);
        }

        return result.WorkspacePath is { } workspace
            ? new CliSubject(CliSubjectKind.Workspace, Path: workspace)
            : new CliSubject(CliSubjectKind.Identifier, Id: result.Command);
    }

    private static CliResolution Resolution(StripFinding finding, IReadOnlyList<CliNextAction> actions)
    {
        if (finding.Severity == StripFindingSeverity.Info)
        {
            return CliResolution.Informational;
        }

        return actions.Count > 0 ? CliResolution.TargetedOperation : CliResolution.ManualDecision;
    }

    // Every entry shares the run's outcome. A stopped run says how many changes it made in its finding.
    private static CliEffectOutcome EffectOutcome(StripRunOutcome outcome)
        => outcome switch
        {
            StripRunOutcome.Planned => CliEffectOutcome.Planned,
            StripRunOutcome.NotStarted => CliEffectOutcome.NotStarted,
            StripRunOutcome.Unknown => CliEffectOutcome.Unknown,
            StripRunOutcome.Done => CliEffectOutcome.Done,
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The strip run outcome is not defined."),
        };

    // An export's effects describe the copy: a rewrite is a rewritten file, a move a created one, and a left-out file has none.
    private static IEnumerable<CliEffect> Effects(StripCommandKind kind, StripPlanEntry entry, CliEffectOutcome outcome, bool full)
    {
        var reason = StripWireVocabulary.ReasonName(entry.Reason);
        if (kind == StripCommandKind.Export)
        {
            if (entry.Action == StripPlanAction.Move)
            {
                yield return new CliEffect { Path = entry.To!, Kind = CliEffectKind.File, Action = CliEffectAction.Created, Outcome = outcome, Reason = reason, After = full ? entry.After : null };
            }
            else if (entry.Action == StripPlanAction.Rewrite)
            {
                yield return new CliEffect { Path = entry.Path, Kind = CliEffectKind.File, Action = CliEffectAction.Rewritten, Outcome = outcome, Reason = reason, Before = full ? entry.Before : null, After = full ? entry.After : null };
            }

            yield break;
        }

        switch (entry.Action)
        {
            case StripPlanAction.Move:
                yield return new CliEffect { Path = entry.Path, Kind = CliEffectKind.File, Action = CliEffectAction.Deleted, Outcome = outcome, Reason = reason, Before = full ? entry.Before : null };
                yield return new CliEffect { Path = entry.To!, Kind = CliEffectKind.File, Action = CliEffectAction.Created, Outcome = outcome, Reason = reason, After = full ? entry.After : null };
                break;
            case StripPlanAction.DeleteDirectory:
                yield return new CliEffect { Path = entry.Path, Kind = CliEffectKind.Directory, Action = CliEffectAction.Deleted, Outcome = outcome, Reason = reason };
                break;
            case StripPlanAction.Delete:
                yield return new CliEffect { Path = entry.Path, Kind = CliEffectKind.File, Action = CliEffectAction.Deleted, Outcome = outcome, Reason = reason, Before = full ? entry.Before : null };
                break;
            case StripPlanAction.Rewrite:
                yield return new CliEffect { Path = entry.Path, Kind = CliEffectKind.File, Action = CliEffectAction.Rewritten, Outcome = outcome, Reason = reason, Before = full ? entry.Before : null, After = full ? entry.After : null };
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(entry), entry.Action, "The strip plan action is not defined.");
        }
    }

    private static IReadOnlyList<CliCount> Counts(StripResult result)
    {
        // A run that stopped says how far it came in its headline. The plan's totals would claim work it didn't do.
        if (result.Status is not (CliSemanticStatus.Complete or CliSemanticStatus.Attention)
            || result.Plan.IsEmpty && result.Kept.IsEmpty && result.Copied == 0)
        {
            return [];
        }

        var deleted = result.Plan.Count(entry => entry.Action == StripPlanAction.Delete);
        var rewritten = result.Plan.Count(entry => entry.Action == StripPlanAction.Rewrite);
        var moved = result.Plan.Count(entry => entry.Action == StripPlanAction.Move);
        var folders = result.Plan.Count(entry => entry.Action == StripPlanAction.DeleteDirectory);
        var kept = result.Kept.Length;
        if (result.Kind == StripCommandKind.Export)
        {
            return
            [
                new CliCount("filesCopied", StripText.LabelFilesCopied(result.Copied), result.Copied),
                new CliCount("filesRewritten", StripText.LabelFilesRewritten(rewritten), rewritten),
                new CliCount("filesMoved", StripText.LabelFilesMoved(moved), moved),
                new CliCount("filesLeftOut", StripText.LabelFilesLeftOut(deleted), deleted),
                new CliCount("filesKept", StripText.LabelKept(), kept),
            ];
        }

        return
        [
            new CliCount("filesDeleted", StripText.LabelFilesDeleted(deleted), deleted),
            new CliCount("filesRewritten", StripText.LabelFilesRewritten(rewritten), rewritten),
            new CliCount("filesMoved", StripText.LabelFilesMoved(moved), moved),
            new CliCount("foldersDeleted", StripText.LabelFoldersDeleted(folders), folders),
            new CliCount("filesKept", StripText.LabelKept(), kept),
        ];
    }

    private static string OutcomeName(StripRunOutcome outcome)
        => outcome switch
        {
            StripRunOutcome.Planned => "planned",
            StripRunOutcome.NotStarted => "not-started",
            StripRunOutcome.Unknown => "unknown",
            StripRunOutcome.Done => "done",
            _ => throw new ArgumentOutOfRangeException(nameof(outcome), outcome, "The strip run outcome is not defined."),
        };
}
