using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Inspect;

internal static class RouteInspectText
{
    internal static string LabelMaintenanceRoot() => "Maintenance root";

    internal static string MatchingAllFiles() => "Matching files: all files";

    internal static string MatchingUnavailable() => "unavailable";

    internal static string MatchingComplete() => "complete";

    internal static string MatchingIncomplete() => "incomplete";

    internal static string MatchingGitScope()
        => "existing Git tracked and untracked files, excluding ignored untracked files";

    internal static string MatchingWorkspaceScope()
        => "workspace files filtered by .gitignore using Open Forge rules";

    internal static string MatchingSourceUnavailable()
        => "The source could not be resolved for matching-file inspection.";

    internal static string MatchingConditionUnavailable()
        => "The source's effective applyTo conditions could not be established.";

    internal static string MatchingGitUnavailable()
        => "Git could not provide the workspace file inventory.";

    internal static string MatchingScanTimeout()
        => "The matching-file scan did not finish within 30 seconds.";

    internal static string MatchingScanFailed()
        => "The matching-file scan could not be completed.";

    internal static string MatchingPathsUnavailable()
        => "Required file information or .gitignore content could not be read or decoded.";

    internal static string MatchingUnsafePath()
        => "The matching-file scan encountered a path outside the workspace boundary.";

    internal static string MatchingCancelled()
        => "The matching-file scan was cancelled.";

    internal static string MessageASourceReferenceIsRequired()
        => "A source reference is required.";

    internal static string MessageRouteInspectTakesOneSource()
        => "Route inspect takes one source.";

    internal static string MessageTheLoaderIsNotARouteInspectOneOfItsRoutesInstead()
        => "The Loader is not a route. Inspect one of its routes instead.";

    internal static string MessageRouteInspectWasCancelled()
        => "Route inspect was cancelled.";

    internal static string TitleRouteChain()
        => "Route chain";

    internal static string LabelNoneLoaderRoot()
        => "none (Loader root)";

    internal static string LabelNoneDetachedRoot()
        => "none (detached root)";

    internal static string TitleDirectChildren()
        => "Direct children";

    internal static string TitleEntrypointName()
        => "Entrypoint name";

    internal static string TitleOverwriteFile()
        => "Overwrite file";

    internal static string TitleAtTaskStartOrResume()
        => "At task start or resume";

    internal static string TitleReadAutomaticallyAfterAnotherRoute()
        => "Read automatically after another route";

    internal static string TitleReadWhenThisRouteIsSelected()
        => "Read when this route is selected";

    internal static string TitleReadAutomaticallyWhen()
        => "Read automatically when";

    internal static string TitleReadAutomatically()
        => "Read automatically";

    internal static string TitleMayBeReadAgain()
        => "May be read again";

    internal static string TitleFileApplicability()
        => "File applicability";

    internal static string LabelApplicabilityState()
        => "state";

    internal static string LabelConditionFrom()
        => "condition from";

    internal static string LabelMatchingPaths()
        => "matching paths";

    internal static string LabelSupplyForToEvaluate()
        => "pending. Supply --for paths to evaluate the conditions.";

    internal static string TitleInvalidWorkingPath()
        => "Invalid working path";

    internal static string MessageInvalidWorkingPath()
        => "Each --for path must resolve inside the selected workspace.";

    internal static string TitleThisFile()
        => "This file";

    internal static string TitleSelectingThisRouteAdds()
        => "Selecting this route adds";

    internal static string LabelNothingAlreadyInStartupContext()
        => "nothing (already in startup context)";

    internal static string TitleReadAutomaticallyBelowItThroughLoadNow()
        => "Read automatically below it through #LoadNow";

    internal static string TitleSelectedContext()
        => "Selected context";

    internal static string TitleAlreadyInStartupContext()
        => "Already in startup context";

    internal static string TitleInheritedRulesFrom()
        => "Inherited rules from";

    internal static string TitleLocalRules()
        => "Local rules";

    internal static string LabelSourceId()
        => "source ID";

    internal static string LabelSourcePath()
        => "source path";

    internal static string LabelAutomaticId()
        => "automatic ID";

    internal static string LabelExactPath()
        => "exact path";

    internal static string LabelInteractiveSelection()
        => "interactive selection";

    internal static string LabelAnotherSource()
        => "another source";

    internal static string TitleRouteFacts()
        => "Route facts";

    internal static string TitleIdIsNotUnique()
        => "ID is not unique";

    internal static string TitleSourceIsDetached()
        => "Source is detached";

    internal static string TitleSourceIsNotRouted()
        => "Source is not routed";

    internal static string TitleOverwriteIsValid()
        => "Overwrite is valid";

    internal static string TitleTooManySources()
        => "Too many sources";

    internal static string TitleLoaderIsNotARoute()
        => "Loader is not a route";

    internal static string TitleSourceFileIsMissing()
        => "Source file is missing";

    internal static string TitleOverwriteIsOrphaned()
        => "Overwrite is orphaned";

    internal static string TitleRouteIsIncomplete()
        => "Route is incomplete";

    internal static string TitleRouteFactIsUnavailable()
        => "Route fact is unavailable";

    internal static string TitleRouteInspectFailed()
        => "Route inspect failed";

    internal static string TitleRouteInspectWasCancelled()
        => "Route inspect was cancelled";

    internal static string LabelOwnBytes()
        => "own bytes";

    internal static string LabelOwnTokens()
        => "own tokens";

    internal static string LabelAddedFiles()
        => "added files";

    internal static string LabelAddedBytes()
        => "added bytes";

    internal static string LabelAddedTokens()
        => "added tokens";

    internal static string TitleLoadNowFiles()
        => "LoadNow files";

    internal static string TitleLoadNowBytes()
        => "LoadNow bytes";

    internal static string TitleLoadNowTokens()
        => "LoadNow tokens";

    internal static string LabelDirectChildren()
        => "direct children";

    internal static string LabelDescendants()
        => "descendants";

    internal static string LabelTheLoaderIsRead()
        => "the Loader is read";

    internal static string LabelThisRouteIsSelected()
        => "this route is selected";

    internal static string LabelTheBaseSourceIsRead()
        => "the base source is read";

    internal static string TitleReadWhenThisRouteIsSelectedYes()
        => "Read when this route is selected: yes";

    internal static string LabelAfterContextRestoration()
        => "after context restoration";

    internal static string LabelBeforeHandoffOrCloseout()
        => "before handoff or closeout";

    internal static string LabelAfterAChangeThatMayAffectItsFollowUpWork()
        => "after a change that may affect its follow-up work";

    internal static string LabelAtTheDefinedLaterReviewOccasions()
        => "at the defined later review occasions";

    internal static string LabelSubstantiveLocalAxioms()
        => "substantive local Axioms";

    internal static string LabelInheritsAncestorAxiomsWithoutLocalRules()
        => "inherits ancestor Axioms without local rules";

    internal static string LabelEmptyLocalAxioms()
        => "empty local Axioms";

    internal static string LabelNoLocalAxiomsSection()
        => "no local Axioms section";

    internal static string LabelAllApplicableRouteFactsAreAvailable()
        => "all applicable route facts are available";

    internal static string LabelTheSourceIsSafeAndCompleteButItsAutomaticIdIsNotUnique()
        => "the source is safe and complete but its automatic ID is not unique";

    internal static string LabelARequiredRouteFactOrMeasurementIsUnavailable()
        => "a required route fact or measurement is unavailable";

    internal static string LabelTheSourceReferenceWasNotAccepted()
        => "the source reference was not accepted";

    internal static string LabelASafeSourceOrRouteBoundaryCouldNotBeEstablished()
        => "a safe source or route boundary could not be established";

    internal static string LabelAnUnexpectedFailureStoppedRouteInspection()
        => "an unexpected failure stopped route inspection";

    internal static string LabelRouteInspectionWasInterruptedBeforeCompletion()
        => "route inspection was interrupted before completion";

    internal static string LabelTheDefinedAutomaticReadingEvents()
        => "the defined automatic-reading events";

    internal static string LabelItsExposingParentIsRead()
        => "its exposing parent is read";

    internal static string LabelItsRouteIsSelected()
        => "its route is selected";

    internal static string LabelItIsVisibleFromTaskStartRouting()
        => "it is visible from task-start routing";

    internal static string LabelItsScopeIsSelected()
        => "its scope is selected";

    internal static string LabelItIsNeededAsAnAncestor()
        => "it is needed as an ancestor";

    internal static string LabelATaskReviewPointIsReachedWhileItsScopeIsActive()
        => "a task review point is reached while its scope is active";

    internal static string LabelALaterReviewPointIsReachedWhileItsScopeIsActive()
        => "a later review point is reached while its scope is active";

    internal static string TitleTags()
        => "Tags";

    internal static string TitleDescendants()
        => "Descendants";

    internal static string LabelNo()
        => "no";

    internal static string LabelYes()
        => "yes";

    internal static string TitleWhen()
        => "When";

    internal static string TitleAxioms()
        => "Axioms";

    internal static string TitleWhy()
        => "Why";

    internal static string LabelUnresolved()
        => "unresolved";

    internal static string HelpSyntax()
        => "open-forge route inspect <source-reference> [options]";

    internal static string HelpSourceReferences()
        => "Use one source-id or one exact .agents/... Or ./.agents/... Path. Supply a source reference to run this command.";

    internal static string HelpInheritedGlobalOptions()
        => "--workspace <path>, --format <text|json>, --detail <minimal|standard|full|debug>, --detail-filter <error|warning|info|all>, --help, and --version.\n  You can also use --detail=<minimal|standard|full|debug> or --detail:<minimal|standard|full|debug>.\n  --detail selects detail in text and JSON.";

    internal static string HelpExamples()
        => "open-forge route inspect memory\nopen-forge route inspect memory --for src/a.cs --for tests/a.cs\nopen-forge route inspect directives --matching-files";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route list", "Browse routed sources."),
            ("context --help", "Read agent instructions and context."),
            ("doctor", "Diagnose workspace problems."),
        ];

    internal static string HelpNotes()
        => "Inspect reports one route profile without authored source bodies, ordinary links, diagnosis, recommendations, or mutation. JSON always writes one complete result document to stdout. Verbose diagnostics are bounded and use stderr.";

    internal static string HelpBehavior()
        => "Select exactly one source ID or exact .agents path.\nRepeat --for for known working files to evaluate file conditions. Without paths, affected conditions stay pending.\n--matching-files scans for files the source applies to. Source bodies are not returned.\nThis command changes no files and asks no questions.";
    internal static string HelpSourceAndMatchingFilesDetails()
        => "Exact .agents/... and ./.agents/... paths are accepted. Inspect returns no ordinary links, diagnosis, or recommendations. Matching files do not select or load a source. No restrictive applyTo condition means all files without a scan. --for is independent of scanning. At most 100 matches are listed. Git scans use existing tracked and untracked files, excluding ignored untracked files. Otherwise Open Forge walks the workspace with its .gitignore rules. Scans stay contained, never following symbolic links or entering submodules.";
}
