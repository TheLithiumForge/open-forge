using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.OutputText.Strip;

namespace OpenForge.Cli.Core.Presentation.Stripping.Shared.Selection;

/// <summary>
/// Says what the user can do about the items a plan keeps. Before uninstall applies, and for every export, they can
/// name a managed file. Once uninstall is done nothing is recorded any more, so only the user can act.
/// </summary>
internal static class StripKeptHints
{
    internal static IReadOnlyList<string> Read(StripResult result)
    {
        var hints = new List<string>();
        var applied = result is { Kind: StripCommandKind.Uninstall, Outcome: StripRunOutcome.Done };
        if (applied && result.Kept.Any(kept => kept.Source != StripPlanReason.RootHost && !kept.IsOwnFile
            && kept.Reason is StripKeptReason.Differs or StripKeptReason.OwnEntries or StripKeptReason.NotCompared or StripKeptReason.Unconfirmed or StripKeptReason.Unreadable))
        {
            hints.Add(StripText.KeptAfterUninstall());
        }

        // Update and extension remove would replace or delete the very edits the user may want to keep, so neither is offered.
        var export = result.Kind == StripCommandKind.Export;
        if (export || result.Outcome is StripRunOutcome.Planned or StripRunOutcome.NotStarted)
        {
            if (result.Kept.Any(kept => kept.Reason == StripKeptReason.Differs))
            {
                hints.Add(StripText.KeptDiffers());
            }

            if (result.Kept.Any(kept => !kept.IsOwnFile && kept.Reason is StripKeptReason.Differs or StripKeptReason.OwnEntries or StripKeptReason.NotCompared))
            {
                hints.Add(export ? StripText.KeptLeaveOut() : StripText.KeptRemove());
            }

            if (result.Kept.Any(kept => kept.IsOwnFile))
            {
                hints.Add(export ? StripText.KeptLeaveOutList() : StripText.KeptRemoveList());
            }
        }

        hints.AddRange(result.Kept
            .Where(kept => kept.Reason == StripKeptReason.UnclearSection || applied && kept.Source == StripPlanReason.RootHost)
            .Select(kept => StripText.KeptSection(kept.Path)));
        hints.AddRange(result.Kept.Where(kept => applied && kept.IsOwnFile).Select(kept => StripText.KeptList(kept.Path)));
        if (result.Kept.Any(kept => kept.Reason == StripKeptReason.NotDeleted))
        {
            hints.Add(StripText.KeptFolder());
        }

        if (applied && result.Kept.FirstOrDefault(kept => kept.Reason == StripKeptReason.RecoveryData) is { } recovery)
        {
            hints.Add(StripText.KeptRecovery(recovery.Path));
        }

        return hints;
    }
}
