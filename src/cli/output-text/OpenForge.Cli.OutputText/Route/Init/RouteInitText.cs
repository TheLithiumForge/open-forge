using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Init;

internal static class RouteInitText
{
    internal static string MessageRouteInitWasCancelledNothingWasChanged()
        => "Route init was cancelled. Nothing was changed.";

    internal static string MessageItsDescriptionAndTagsArePlaceholdersEditThemBeforeRelyingOnThisRoute()
        => "Its description and tags are placeholders. Edit them before relying on this route.";

    internal static string MessageCorrectTheNamedRouteInitInputThenRerunTheRequest()
        => "Correct the named Route Init input, then rerun the request.";

    internal static string MessageEstablishATrustedCurrentFrameworkInstallationBeforeRerunningRouteInitInFrameworkMode()
        => "Establish a trusted current Framework installation before rerunning Route Init in Framework mode.";

    internal static string MessageUpdateTheInstalledFrameworkStateToTheRunningCliSEmbeddedInventoryBeforeRerunningRouteInit()
        => "Update the installed Framework state to the running CLI's embedded inventory before rerunning Route Init.";

    internal static string MessageWaitForTheBlockingConditionOrInspectTheChangedTargetThenRerunRouteInitFromAFreshPlan()
        => "Wait for the blocking condition or inspect the changed target, then rerun Route Init from a fresh plan.";

    internal static string MessageInspectTheBlockedRouteInitBoundaryBeforeRerunningTheRequest()
        => "Inspect the blocked Route Init boundary before rerunning the request.";

    internal static string MessageInspectTheUnavailableRouteMetadataProjectionLifecycleOrRecoveryFactsBeforeRelyingOnThisRouteInitResult()
        => "Inspect the unavailable route, metadata, projection, lifecycle, or recovery facts before relying on this Route Init result.";

    internal static string MessageReviewAndRemoveTheReportedRecoveryArtifactAfterConfirmingTheVerifiedRouteInitResult()
        => "Review and remove the reported recovery artifact after confirming the verified Route Init result.";

    internal static string MessageReportTheFailureAndRetryTheSameRouteInitRequestWithBoundedDiagnostics()
        => "Report the failure and retry the same Route Init request with bounded diagnostics.";

    internal static string MessageRerunTheSameRouteInitRequest()
        => "Rerun the same Route Init request.";

    internal static string LabelEntrypointsCreated()
        => "entrypoints created";

    internal static string LabelEntrypointsPresent()
        => "entrypoints present";

    internal static string LabelAlreadyPresent()
        => "already present";

    internal static string LabelWouldCreate()
        => "would create";

    internal static string LabelNotARouteIdOrAnEntrypointPathUnderAgents()
        => "not a route ID or an entrypoint path under .agents";

    internal static string LabelTheRouteInitResultDidNotContainAFinding()
        => "the Route Init result did not contain a finding";

    internal static string LabelNotARouteIdOrAnEntrypointPathInContentFolders(string mainRoot)
        => $"not a route ID or an entrypoint path in {mainRoot} or the native Skills folder";

    internal static string MessageLoaderCouldNotBeVerifiedSafely(string loaderPath)
        => $"{loaderPath} could not be verified safely.";

    internal static string LabelAgentsOpenForgeLockJsonWouldUpdate()
        => ".agents/open-forge.lock.json  would update";

    internal static string LabelAgentsOpenForgeLockJsonUpdated()
        => ".agents/open-forge.lock.json  updated";

    internal static string MessageRecoveryNoRecoveryBundleWasNeeded()
        => "Recovery: no recovery bundle was needed.";

    internal static string MessageRecoveryNoRecoveryBundleWasCreated()
        => "Recovery: no recovery bundle was created.";

    internal static string MessageRecoveryTheRecoveryBundleWasRemoved()
        => "Recovery: the recovery bundle was removed.";

    internal static string MessageRecoveryTheRecoveryBundleWasRetained()
        => "Recovery: the recovery bundle was retained.";

    internal static string MessageRecoveryTheFinalRecoveryStateIsUnknown()
        => "Recovery: the final recovery state is unknown.";

    internal static string MessageTheLoaderCannotBeInitialized()
        => "The Loader cannot be initialized.";

    internal static string MessageRouteInitMetadataIsInvalid()
        => "Route Init metadata is invalid.";

    internal static string TitleLoaderIsUnsafe()
        => "Loader is unsafe";

    internal static string TitleFrameworkInstallationIsRequired()
        => "Framework installation is required";

    internal static string TitleFrameworkUpdateIsRequired()
        => "Framework update is required";

    internal static string TitleFrameworkScaffoldCannotBeUsed()
        => "Framework scaffold cannot be used";

    internal static string TitleOwnershipRecordIsBlocked()
        => "Ownership record is blocked";

    internal static string TitleRouteNeedsAuthoring()
        => "Route needs authoring";

    internal static string TitleOwnershipRecordCouldNotBeWritten()
        => "Ownership record could not be written";

    internal static string TitleRouteInitFailed()
        => "Route Init failed";

    internal static string TitleRouteInitWasCancelled()
        => "Route Init was cancelled";

    internal static string LabelInitializeTheRoute()
        => "initialize the route";

    internal static string MessageAgentsLoaderMdCouldNotBeVerifiedSafely()
        => ".agents/loader.md could not be verified safely.";

    internal static string MessageTheFrameworkScaffoldNeedsAnInstalledFramework()
        => "The Framework scaffold needs an installed Framework.";

    internal static string MessageTheInstalledFrameworkIsOlderThanTheOneThisCliShips()
        => "The installed Framework is older than the one this CLI ships.";

    internal static string TitleRouteInit()
        => "Route Init";

    internal static string HelpSyntax()
        => "open-forge route init <route-target> [options]";

    internal static string HelpTarget()
        => "<route-target> selects one exact route ID or .agents entrypoint path. A missing exact-path target must use the canonical entrypoint filename. Route Init creates missing entrypoints in that exact chain and never creates the Loader.";

    internal static string HelpMetadata()
        => "--description <text>, --responsibility <text>, ordered repeated --tag <tag> values, and repeated --apply-to <glob> values apply only to a missing generic final target. Each --apply-to value may hold comma-separated patterns. Patterns match from the workspace root and are case-insensitive. *.py matches root files, **/*.py any depth, and docs/** a folder. A leading ! is literal and does not exclude files. Supply description and responsibility only once. Empty or duplicate tags are invalid.";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to apply the complete checked plan. --dry-run previews the same directories, entrypoints, bundled files, settings, generated Entries navigation, and limited planned changes without writing files. Repeating the command makes no further changes.";

    internal static string HelpExamples()
        => "open-forge route init memory/project --dry-run\nopen-forge route init memory/project\nopen-forge route init templates --framework --dry-run";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route create --help", "Create a routed Markdown file."),
            ("route update --help", "Change routed metadata or Template content."),
            ("doctor", "Diagnose workspace problems."),
        ];

    internal static string HelpNotes()
        => "Route Init does not instantiate a Template, infer route meaning, rewrite authored content, normalize compatibility filenames, repair malformed generated regions, manipulate Git, or create commits.";

    internal static string HelpBehavior()
        => "Generic mode creates missing entrypoints. --framework restores selected bundled defaults.\n--dry-run shows the checked plan and writes nothing.\nExisting files stay protected. Repeating the command makes no further changes.\nThis command asks no questions. Interrupted writes report retained recovery data.";
    internal static string HelpTargetAndRestorationDetails()
        => "An exact-path target must use the canonical entrypoint filename. The Loader is never created. Generic mode uses fixed draft entrypoints. --framework uses the bundled layout. An exact canonical Core root route or Memory state restores missing bundled files and clears only its exact exclusions. Other targets get one entrypoint chain without all defaults. Restoration needs a safely installed Loader. Repeating --framework has no effect.";

    internal static string HelpMetadataDetails()
        => "Metadata applies only to a missing generic final target. Supply description and responsibility at most once. Tags are ordered. Empty or duplicate tags are invalid. Repeated --apply-to values may contain comma-separated patterns. Globs are case-insensitive and workspace-relative: *.py at root, **/*.py at any depth, docs/** below docs. ! is literal.";

    internal static string HelpBoundaryDetails()
        => "Init does not instantiate a Template, infer route meaning, rewrite authored content, normalize compatibility filenames, repair generated regions, manipulate Git, or create commits.";
}
