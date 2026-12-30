using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Move;

internal static class RouteMoveText
{
    internal static string MessageRouteMoveWasCancelledNothingWasChanged()
        => "Route move was cancelled. Nothing was changed.";

    internal static string LabelLinkSource()
        => "link source";

    internal static string TitleEntriesSection()
        => "Entries section";

    internal static string MessageTheSourceAndTheDestinationAreTheSame()
        => "The source and the destination are the same.";

    internal static string MessageTheDestinationIsInsideTheFolderBeingMoved()
        => "The destination is inside the folder being moved.";

    internal static string LabelChildMetadataCouldNotBeRead()
        => "child metadata could not be read";

    internal static string ActionTitleRouteMove()
        => "Route move";

    internal static string MessageCorrectTheNamedRouteMoveInputThenRerunTheRequest()
        => "Correct the named Route Move input, then rerun the request.";

    internal static string MessageListAllRoutesThenRerunRouteMoveWithAnExactSource()
        => "List all routes, then rerun Route Move with an exact source.";

    internal static string LabelChooseAnotherDestination()
        => "choose another destination";

    internal static string MessageChooseAnotherDestinationThenRerunRouteMove()
        => "Choose another destination, then rerun Route Move.";

    internal static string MessageInitializeTheExactMissingDestinationParentRouteThenRerunRouteMove()
        => "Initialize the exact missing destination parent route, then rerun Route Move.";

    internal static string MessageFixTheNamedBoundaryByHandThenRerunRouteMove()
        => "Fix the named boundary by hand, then rerun Route Move.";

    internal static string MessageReconcileTheManagedSourceBeforeRerunningRouteMove()
        => "Reconcile the managed source before rerunning Route Move.";

    internal static string MessageUpdateTheOwningExtensionBeforeRerunningRouteMove()
        => "Update the owning Extension before rerunning Route Move.";

    internal static string MessageReviewAndRemoveTheReportedRecoveryArtifactAfterConfirmingTheVerifiedRouteMoveResult()
        => "Review and remove the reported recovery artifact after confirming the verified Route Move result.";

    internal static string MessageInspectTheUnavailableInventoryReferenceProjectionOrRecoveryFactsBeforeRelyingOnThisRouteMoveResult()
        => "Inspect the unavailable inventory, reference, projection, or recovery facts before relying on this Route Move result.";

    internal static string MessageWaitForTheBlockingConditionOrInspectTheChangedTargetThenRerunRouteMoveFromAFreshPlan()
        => "Wait for the blocking condition or inspect the changed target, then rerun Route Move from a fresh plan.";

    internal static string MessageInspectTheBlockedWorkspaceRouteOwnershipReferenceGeneratedRegionDestinationOrRecoveryBoundaryBeforeRerunningRouteMove()
        => "Inspect the blocked workspace, route, ownership, reference, generated-region, destination, or recovery boundary before rerunning Route Move.";

    internal static string MessageReportTheFailureAndRetryTheSameRouteMoveRequestWithBoundedDiagnostics()
        => "Address the reported failure, then retry the same Route Move request.";

    internal static string MessageRerunTheSameRouteMoveRequest()
        => "Rerun the same Route Move request.";

    internal static string LabelFilesMoved()
        => "files moved";

    internal static string LabelLinksRewritten()
        => "links rewritten";

    internal static string LabelTheReferenceScanWasNotCompleted()
        => "the reference scan was not completed";

    internal static string LabelALinkLeavesIt()
        => "a link leaves it";

    internal static string LabelItsIdentityIsAmbiguous()
        => "its identity is ambiguous";

    internal static string LabelItIsMissing()
        => "it is missing";

    internal static string LabelThereIsMoreThanOne()
        => "there is more than one";

    internal static string LabelItIsMalformed()
        => "it is malformed";

    internal static string LabelAnotherManager()
        => "another manager";

    internal static string TitleRouteMove()
        => "Route Move";

    internal static string TitleInvalidSubject()
        => "Invalid subject";

    internal static string TitleInvalidDestination()
        => "Invalid destination";

    internal static string TitleOwnershipCouldNotBeRead()
        => "Ownership could not be read";

    internal static string TitleDestinationIsUnsafe()
        => "Destination is unsafe";

    internal static string TitleDestinationParentIsMissing()
        => "Destination parent is missing";

    internal static string TitleDestinationAlreadyExists()
        => "Destination already exists";

    internal static string TitleSourceAndDestinationAreTheSame()
        => "Source and destination are the same";

    internal static string TitleDestinationIsInsideSource()
        => "Destination is inside source";

    internal static string TitleReferenceCouldNotBeRewritten()
        => "Reference could not be rewritten";

    internal static string TitleRouteMoveFailed()
        => "Route move failed";

    internal static string TitleRouteMoveWasCancelled()
        => "Route move was cancelled";

    internal static string HeadingEffects()
        => "Effects:";

    internal static string LabelRewrite()
        => "rewrite";

    internal static string LabelPlanned()
        => "planned";

    internal static string LabelMove()
        => "move";

    internal static string HelpSyntax()
        => "open-forge route move <source-reference> <destination-target> [options]";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to apply the complete locked and revalidated move, reference, and generated-navigation plan. --dry-run previews that same plan without writing files.";

    internal static string HelpExamples()
        => "open-forge route move guidance/old .agents/guidance/new.md --dry-run\nopen-forge route move guidance/old .agents/guidance/new.md";

    internal static string HelpNotes()
        => "Route Move never moves lifecycle-managed content, initializes a missing parent route, overwrites a destination, prompts, or invokes Index as a subprocess.";

    internal static string HelpBehavior()
        => "Select one eligible unmanaged file or complete category. Managed content cannot be moved.\n--dry-run shows the complete move, reference, and generated Entries navigation plan and writes nothing.\nThe destination parent must already be routable. Existing destinations stay protected.\nThis command asks no questions. Interrupted writes report retained recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("references --help", "Inspect authored links."),
            ("route init --help", "Create missing navigation files."),
            ("route remove --help", "Remove a routed file or category."),
        ];
    internal static string HelpSourceAndDestinationDetails()
        => "Use an exact ID, base path, or overwrite path for an ordinary Markdown leaf, or the recognized entrypoint for a complete category. Destination is one exact workspace-relative path in the selected layout or the same registered outside route. Registered directories and root entrypoints stay protected. Leaf and category forms must match the subject. Links to the moved content follow, including comment links in code. Apply locks the workspace and revalidates the move, references, and generated navigation. Move never invokes Index.";
}
