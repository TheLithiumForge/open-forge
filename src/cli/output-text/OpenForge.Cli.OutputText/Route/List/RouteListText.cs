using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.List;

internal static class RouteListText
{
    internal static string LabelMaintenanceRoot() => "Maintenance root";

    internal static string RegisteredIncludeUnlisted() => "Registered include (not in the loader)";

    internal static string MissingInclude(string description) => $"{description} (missing)";

    internal static string InvalidDepth(string value) => $"Invalid --depth value: {value}. Use a whole number from 0, or all.";

    internal static string DepthHelp() => "Choose a supported depth using Route List help.";

    internal static string MessageTheListingIsIncomplete()
        => "The listing is incomplete.";

    internal static string MessageRouteListWasCancelled()
        => "Route list was cancelled.";

    internal static string MessageTheLoaderIsTheRootOfEveryRouteRunRouteListWithoutAnOperand()
        => "The Loader is the root of every route. Run route list without an operand.";

    internal static string MessageLoaderCouldNotBeRead(string loaderPath)
        => $"{loaderPath} could not be read.";

    internal static string MessageLoaderHasNoUsableEntriesSection(string loaderPath)
        => $"{loaderPath} has no usable Entries section.";

    internal static string MessageAgentsLoaderMdCouldNotBeRead()
        => ".agents/loader.md could not be read.";

    internal static string MessageAgentsLoaderMdHasNoUsableEntriesSection()
        => ".agents/loader.md has no usable Entries section.";

    internal static string TitleSelectedAs()
        => "Selected as";

    internal static string LabelRoutes()
        => "routes";

    internal static string LabelRoots()
        => "roots";

    internal static string LabelDepth()
        => "depth";

    internal static string TitleInvalidDepth()
        => "Invalid depth";

    internal static string TitleSourceWasNotFound()
        => "Source was not found";

    internal static string TitleTheLoaderIsNotARoute()
        => "The Loader is not a route";

    internal static string TitleLoaderIsUnavailable()
        => "Loader is unavailable";

    internal static string TitleLoaderIsMalformed()
        => "Loader is malformed";

    internal static string TitleDescriptionIsMissing()
        => "Description is missing";

    internal static string TitleSourceMetadataIsMalformed()
        => "Source metadata is malformed";

    internal static string TitleRouteBoundaryIsUnreadable()
        => "Route boundary is unreadable";

    internal static string TitleRouteBoundaryIsOutsideTheWorkspace()
        => "Route boundary is outside the workspace";

    internal static string TitleRouteListFailed()
        => "Route list failed";

    internal static string TitleRouteListWasCancelled()
        => "Route list was cancelled";

    internal static string LabelTheSuppliedSource()
        => "the supplied source";

    internal static string TitleRouteList()
        => "Route list";

    internal static string MessageInspectTheRouteBoundaryWithOpenForgeDoctor()
        => "Inspect the route boundary with open-forge doctor.";

    internal static string MessageAddTheMissingRouteDescriptionThenRerunTheListing()
        => "Add the missing route description, then rerun the listing.";

    internal static string MessageRepairTheRouteMetadataThenRerunTheListing()
        => "Repair the route metadata, then rerun the listing.";

    internal static string MessageRenameTheCompatibilityEntrypointThenRerunTheListing()
        => "Rename the compatibility entrypoint, then rerun the listing.";

    internal static string MessageRetryTheSameRouteListingWithBoundedDiagnostics()
        => "Retry the same route listing with bounded diagnostics.";

    internal static string MessageRerunTheSameRouteListing()
        => "Rerun the same route listing.";

    internal static string MessageTheLoaderExposesNoRoutes()
        => "The Loader exposes no routes.";

    internal static string LabelEntrypoint()
        => "entrypoint";

    internal static string LabelLoaderRoot()
        => "loader root";

    internal static string LabelExplicitRoot()
        => "explicit root";

    internal static string LabelDetachedRoot()
        => "detached root";

    internal static string LabelDescendant()
        => "descendant";

    internal static string HelpHeadingDepth()
        => "Depth";

    internal static string TitleKind()
        => "Kind";

    internal static string TitleOverwrite()
        => "Overwrite";

    internal static string HelpSyntax()
        => "open-forge route list [<source-reference>] [options]";

    internal static string HelpSourceReferences()
        => "source-reference is either an exact source ID such as memory or an exact .agents/... Or ./.agents/... Path such as .agents/memory/_memory.md. IDs use the current workspace and are not fuzzy or path guesses.";

    internal static string HelpInheritedGlobalOptions()
        => "Available on this command: --workspace <path>, --format <text|json>, --detail <minimal|standard|full|debug>, --detail-filter <error|warning|info|all>, --help, and --version. --detail selects detail in text and JSON.";

    internal static string HelpExamples()
        => "open-forge route list\nopen-forge route list memory\nopen-forge route list memory --depth all";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route inspect --help", "Inspect one routed source."),
            ("context --help", "Read agent instructions and context."),
            ("find --help", "Find sources by tags or headings."),
        ];

    internal static string HelpBehavior()
        => "With no source, list the root routes and their direct children.\nThe default descendant depth is 1. --depth 0 lists selected roots only.\nThis command changes no files and asks no questions.";
    internal static string HelpSourcesAndDepthDetails()
        => "Exact .agents/... and ./.agents/... paths are accepted, such as .agents/memory/_memory.md. IDs belong to the current workspace and are not fuzzy matches or path guesses. Depth accepts integers from 0 to 2147483647 or all. Both --depth 1 and --depth=1 are accepted.";
}
