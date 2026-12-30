using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Create;

internal static class RouteCreateText
{
    internal static string MessageRouteCreateWasCancelledNothingWasChanged()
        => "Route create was cancelled. Nothing was changed.";

    internal static string MessageCorrectTheRouteCreateInputThenRerunTheRequest()
        => "Correct the Route Create input, then rerun the request.";

    internal static string MessageFindARoutedTemplateThenRerunRouteCreate()
        => "Find a routed Template, then rerun Route Create.";

    internal static string MessageCreateTheMissingParentRouteThenRerunRouteCreate()
        => "Create the missing parent route, then rerun Route Create.";

    internal static string MessageUpdateTheExistingRouteExplicitlyThenRerunRouteCreateIfNeeded()
        => "Update the existing route explicitly, then rerun Route Create if needed.";

    internal static string MessageWaitForTheBlockingConditionOrInspectTheChangedTargetThenRerunRouteCreateFromAFreshPlan()
        => "Wait for the blocking condition or inspect the changed target, then rerun Route Create from a fresh plan.";

    internal static string MessageReviewAndRemoveTheReportedRecoveryArtifactAfterConfirmingTheVerifiedRouteCreateResult()
        => "Review and remove the reported recovery artifact after confirming the verified Route Create result.";

    internal static string MessageReportTheFailureAndRetryTheSameRouteCreateRequestWithBoundedDiagnostics()
        => "Address the reported failure, then retry the same Route Create request.";

    internal static string MessageRerunTheSameRouteCreateRequest()
        => "Rerun the same Route Create request.";

    internal static string MessageTheRouteCreateResultDidNotContainAFinding()
        => "The Route Create result did not contain a finding.";

    internal static string LabelCreateTheRoutedFile()
        => "create the routed file";

    internal static string TitleRouteCreate()
        => "Route create";

    internal static string MessageInspectTheBlockedRouteCreateBoundaryBeforeRerunningTheRequest()
        => "Inspect the blocked Route Create boundary before rerunning the request.";

    internal static string LabelTheTargetFolder()
        => "the target folder";

    internal static string TitleExistingTargetDiffers()
        => "Existing target differs";

    internal static string TitleParentRouteIsMissing()
        => "Parent route is missing";

    internal static string TitleRouteCreateFailed()
        => "Route create failed";

    internal static string TitleRouteCreateWasCancelled()
        => "Route create was cancelled";

    internal static string HelpSyntax()
        => "open-forge route create <file-target> [options]";

    internal static string HelpTarget()
        => "<file-target> selects one ordinary Markdown source ID or exact .agents path below exactly one existing routable root. Missing intermediate route directories and entrypoints are created beneath that root. Unknown roots are refused.";

    internal static string HelpMetadata()
        => "--description <text>, ordered --tag <tag> values, repeatable --apply-to <glob> patterns, and --responsibility <text> are optional. Omitting description or tags creates the route with a warning and a next action to add them when useful. Supply --description, --responsibility, and --template at most once each. Repeat --tag for more tags. Exact duplicate tags are invalid. Each --apply-to value may hold comma-separated patterns. Patterns match from the workspace root and are case-insensitive. *.py matches root files, **/*.py any depth, and docs/** a folder. A leading ! is literal and does not exclude files.";

    internal static string HelpTemplate()
        => "--template <template-reference> copies only the body of one exact routed Markdown source tagged Template. The destination keeps its explicit metadata and no continuing Template relationship.";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to apply the complete destination and generated-navigation plan. --dry-run previews that same plan without writing files.";

    internal static string HelpExamples()
        => "open-forge route create memory/note --description \"Note\" --dry-run\nopen-forge route create memory/note --description \"Note\"\nopen-forge route create memory/note --template templates/route --dry-run";

    internal static string HelpNotes()
        => "Route Create does not initialize a new root, overwrite differing content, create lifecycle ownership, infer metadata, or invoke Index as a subprocess. It may create missing intermediate route directories and canonical entrypoints below an existing root.";

    internal static string HelpBehavior()
        => "Select a new Markdown file below an existing root route.\n--dry-run shows the same destination and generated Entries navigation changes and writes nothing.\nMissing intermediate route folders and entrypoints can be created. Differing existing content stays protected.\nThis command asks no questions. Interrupted writes report retained recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route init --help", "Create missing navigation files."),
            ("route update --help", "Change routed metadata or Template content."),
            ("index --dry-run", "Fill missing metadata and update Entries."),
        ];
    internal static string HelpTargetAndMetadataDetails()
        => "Use one ordinary Markdown source ID or exact .agents path below exactly one existing root. Unknown roots are refused. Missing description or tags yields a warning and a next action to add them. Supply --description, --responsibility, and --template at most once. Tags are ordered. Exact duplicates are invalid. Repeated --apply-to values may contain comma-separated patterns.";

    internal static string HelpGlobsAndTemplatesDetails()
        => "Globs are case-insensitive and relative to the workspace: *.py at root, **/*.py at any depth, docs/** below docs. ! is literal. --template copies only the body of one exact routed Markdown source tagged Template, keeping explicit destination metadata and no continuing Template relationship.";

    internal static string HelpBoundaryDetails()
        => "Create does not initialize a new root, create lifecycle ownership, infer metadata, or invoke Index. Intermediate entrypoints use canonical filenames.";
}
