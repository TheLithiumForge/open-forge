using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Remove;

internal static class RouteRemoveText
{
    internal static string MessageRouteRemoveWasCancelledNothingWasChanged()
        => "Route remove was cancelled. Nothing was changed.";

    internal static string MessageListTheRoutesThenRerunRouteRemoveWithAnExactSourceReference()
        => "List the routes, then rerun Route Remove with an exact source reference.";

    internal static string HelpReason()
        => "Correct the Route Remove input, then rerun the request.";

    internal static string MessageFixTheReportedSourceByHandThenRerunRouteRemove()
        => "Fix the reported source by hand, then rerun Route Remove.";

    internal static string MessageUpdateTheOwningRouteExplicitlyThenRerunRouteRemoveIfNeeded()
        => "Update the owning route explicitly, then rerun Route Remove if needed.";

    internal static string MessageRemoveTheOwningExtensionFirstThenRerunRouteRemove()
        => "Remove the owning Extension first, then rerun Route Remove.";

    internal static string MessageWaitForTheBlockingConditionOrInspectTheChangedTargetThenRerunRouteRemoveFromAFreshPlan()
        => "Wait for the blocking condition or inspect the changed target, then rerun Route Remove from a fresh plan.";

    internal static string MessageInspectTheReportedRouteRemoveBoundaryBeforeRelyingOnThisResult()
        => "Inspect the reported Route Remove boundary before relying on this result.";

    internal static string MessageReportTheFailureAndRetryTheSameRouteRemoveRequestWithBoundedDiagnostics()
        => "Address the reported failure, then retry the same Route Remove request.";

    internal static string MessageRerunTheSameRouteRemoveRequest()
        => "Rerun the same Route Remove request.";

    internal static string MessageNothingToDoForSource(string source)
        => string.Create(CultureInfo.InvariantCulture, $"Nothing to do for {source}.");

    internal static string ActionTitleRouteRemove()
        => "Route remove";

    internal static string LabelRemoveTheRoutedSource()
        => "remove the routed source";

    internal static string TitleRouteRemove()
        => "Route Remove";

    internal static string MessageRerunRouteRemoveWithAutomatic()
        => "Rerun Route Remove with --automatic.";

    internal static string LabelFilesRemoved()
        => "files removed";

    internal static string LabelLinksDetached()
        => "links detached";

    internal static string TitleSourceCannotBeRemoved()
        => "Source cannot be removed";

    internal static string TitleLinkCannotBeDetachedSafely()
        => "Link cannot be detached safely";

    internal static string TitleRouteRemoveFailed()
        => "Route remove failed";

    internal static string TitleRouteRemoveWasCancelled()
        => "Route remove was cancelled";

    internal static string TitleRemovalSettingsAreUnavailable()
        => "Removal settings are unavailable";

    internal static string TitleRouteTargetIsProtected()
        => "Route target is protected";

    internal static string LabelRemove()
        => "remove";

    internal static string HelpSyntax()
        => "open-forge route remove <source-reference> [options]";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to apply the complete removal plan while holding the workspace lock and rechecking the current files. The plan removes the subject, records exclusions, releases matching managed claims, detaches supported incoming references, and updates generated Entries navigation. --dry-run previews that same plan without writing. --automatic applies it without confirmation.";

    internal static string HelpExamples()
        => "open-forge route remove guidance --dry-run\nopen-forge route remove guidance\nopen-forge route remove guidance --automatic";

    internal static string HelpNotes()
        => "Route Remove records the selected file or directory exclusion and releases its Framework or Extension content claims after verified removal. It does not follow links or run another command. An interactive writing plan asks for confirmation unless --automatic is supplied. Redirected or JSON requests that would write need --automatic.";

    internal static string HelpBehavior()
        => "--dry-run shows the complete plan and writes nothing.\nA category selects its whole routed category, not just the entrypoint.\nFramework- and Extension-managed content can be removed when safety checks allow it.\nOpen Forge records the removal so updates do not restore it.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic.\nInterrupted removals report retained recovery data for review.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("remove --help", "Choose one exact removal target."),
            ("references --help", "Inspect authored links."),
            ("cleanup --dry-run", "Preview recovery-data cleanup."),
        ];

    internal static string HelpSafetyDetails()
        => "Select a Markdown file by exact ID, base path, or overwrite path, or a category by its recognized entrypoint. The Loader and .agents root are protected. A leaf cannot be a native Skill, non-Markdown resource, or orphan or ambiguous overwrite. Categories include all contained regular files and folders, including native and binary resources. Links, special files, incomplete scans, unsafe references, or nested .git repositories block the whole removal.";

    internal static string HelpReferencesAndRestorationDetails()
        => "Supported incoming links outside the subject become their visible labels. A comment link in Markdown keeps its explanation. Comments in code stay, and so do comments outside a registered folder when the subject is inside it. The result names each one that still points to the removed content. Apply locks the workspace, rechecks files, releases matching managed claims after verification, and updates generated Entries. Removal records file or directory exclusions. To restore content, clear every covering exclusion in .agents/open-forge.json and explicitly run the relevant installer or updater. Remove never follows links or invokes another command.";

    internal static string TitleCommentRemains() => "Comment points to the removed file";
}
