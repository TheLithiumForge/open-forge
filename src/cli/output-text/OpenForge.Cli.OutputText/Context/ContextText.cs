using System.Globalization;

namespace OpenForge.Cli.OutputText.Context;

internal static class ContextText
{
    internal static string InvalidFollowLinks(string value) => $"Invalid --follow-links value: {value}. Use a positive number or all.";

    internal static string InvalidOnDemandMatches(string value) => $"Invalid --on-demand-matches value: {value}. Use visible or workspace.";

    internal static string HeadingOnDemandMatches() => "On-demand sources matching --for (not loaded):";

    internal static string OnDemandLoadHint(string command) => $"Load one with: {command}";

    internal static string StartupUnavailable(string path) => $"Startup context is unavailable in {path}.";

    internal static string MissingLoader(string? loaderPath) => loaderPath is null
        ? "This folder has no .agents/loader.md."
        : $"This folder has no {loaderPath}.";

    internal static string InstallGuidance() => "Choose your project with --workspace, or preview an installation here.";

    internal static string CountsUnavailable(string? reason) => reason is null
        ? "Context counts are unavailable."
        : $"Context counts are unavailable. {reason}";

    internal static string MissingForValue() => "Option --for needs one workspace file path.";

    internal static string ForExample() => "For example: open-forge context --for src/app.cs";

    internal static string InstallPreviewNext() => "Preview setup without changing files.";

    internal static string HelpNext() => "Check the Context options.";
    internal static string HelpSyntax()
        => "open-forge context [<source-reference>...] [options]";

    internal static string HelpSelection()
        => "With no source reference, Context returns required startup context. Each source ID or exact .agents path adds that source and its required route context. Repeat --for with file paths inside the workspace to evaluate applyTo conditions. Conditions inherited along a route must all match the same path. --additions-only requires an explicit source and removes the startup set from the result.";

    internal static string HelpContent()
        => "Parts are metadata, paths, frontmatter, headings, body, and section:<name>. Default: frontmatter,body. Use one --content value. Comma and backslash may be escaped inside section names.";

    internal static string HelpLinks()
        => "--follow-links accepts a positive base-10 depth or all. It follows contained local Markdown links breadth-first, never fetches external URLs, and records broken edges.";

    internal static string HelpExamples()
        => "open-forge context\nopen-forge context memory --for src/app.cs\nopen-forge context memory/archived --additions-only --content body";

    internal static string HelpNotes()
        => "Context preserves authored source bytes and adds generated delimiters around each physical layer. ApplyTo conditions require --for paths. Without them, affected selection is reported as incomplete. It never changes source files or follows external links.";

    internal static string MessageContextIsComplete()
        => "Context is complete.";

    internal static string MessageContextCompletedWithWarnings()
        => "Context completed with warnings.";

    internal static string MessageContextCouldNotBeReadCompletely()
        => "Context could not be read completely.";

    internal static string MessageContextWasCancelled()
        => "Context was cancelled.";

    internal static string MessageNoAdditionalContextTheSelectedSourcesAreAlreadyReadAtStartup()
        => "No additional context. The selected sources are already read at startup.";

    internal static string MessageListSourceIdsAndExactPathsThenRerunContext()
        => "List source IDs and exact paths, then rerun Context.";

    internal static string MessageInspectTheUnavailableClosureSourceLinkOrProjectionFactsBeforeRelyingOnThisContextResult()
        => "Inspect the unavailable closure, source, link, or projection facts before relying on this Context result.";

    internal static string MessageRunRepairWithAutomaticToCorrectTheLinkTargetCasingThenRerunContext()
        => "Run Repair with --automatic to correct the link target casing, then rerun Context.";

    internal static string HeadingLinks()
        => "Links:";

    internal static string LabelTheRequestedSourcesCouldNotBeResolved()
        => "the requested sources could not be resolved";

    internal static string LabelTokens()
        => "tokens";

    internal static string LabelBytes()
        => "bytes";

    internal static string LabelLinksFollowed()
        => "links followed";

    internal static string LabelLinksNotFollowed()
        => "links not followed";

    internal static string LabelWorkspaceEntry()
        => "workspace entry";

    internal static string TitleLoader()
        => "Loader";

    internal static string LabelLoadNow()
        => "#LoadNow";

    internal static string LabelKeepInMind()
        => "#KeepInMind";

    internal static string LabelApplicability()
        => "applyTo";

    internal static string LabelAncestorRequired()
        => "ancestor required";

    internal static string LabelSelectedSource()
        => "selected source";

    internal static string LabelScopeLocalLoading()
        => "scope-local loading";

    internal static string LabelLinkedSource()
        => "linked source";

    internal static string LabelOverwriteCompanion()
        => "overwrite companion";

    internal static string TitleInvalidContent()
        => "Invalid content";

    internal static string TitleInvalidLinkDepth()
        => "Invalid link depth";

    internal static string TitleInvalidWorkingPath()
        => "Invalid working path";

    internal static string TitleInvalidOnDemandMatches()
        => "Invalid on-demand matches";

    internal static string TitleApplicabilityPending()
        => "applyTo conditions are pending";

    internal static string TitleApplicabilityInvalid()
        => "Source applicability is invalid";

    internal static string TitleLinkTargetIsAmbiguous()
        => "Link target is ambiguous";

    internal static string TitleLinkTargetIsUnsafe()
        => "Link target is unsafe";

    internal static string TitleSourceMarkdownIsUnavailable()
        => "Source Markdown is unavailable";

    internal static string TitleLinkHeadingIsMissing()
        => "Link heading is missing";

    internal static string TitleLinkTargetCasingDiffers()
        => "Link target casing differs";

    internal static string TitleFrontmatterIsMissing()
        => "Frontmatter is missing";

    internal static string TitleContextFailed()
        => "Context failed";

    internal static string TitleContextWasCancelled()
        => "Context was cancelled";

    internal static string LabelTheRequestedSource()
        => "the requested source";

    internal static string MessageForMustHaveOneWorkspaceFilePath()
        => "Each --for occurrence must resolve to a file path inside the selected workspace.";

    internal static string MessageApplyToCouldNotBeEvaluatedWithoutFor()
        => "Some applyTo conditions could not be evaluated because no --for path was supplied.";

    internal static string MessageApplyToInvalid()
        => "A source has invalid applyTo metadata or unresolved route ancestry and was not selected automatically.";

    internal static string MessageApplicabilityPendingLimitation()
        => "Context is incomplete while applyTo conditions await one or more --for paths.";

    internal static string MessageSupplyWorkingPathsNext()
        => "Supply the files you are working on so applyTo conditions can be evaluated.";

    internal static string TitleContext()
        => "Context";

    internal static string LabelFollowed()
        => "followed";

    internal static string LabelId()
        => "id";

    internal static string LabelDescription()
        => "description";

    internal static string LabelTags()
        => "tags";

    internal static string HelpBehavior()
        => "With no source, read the required startup files.\nAdd source IDs or exact .agents paths to read their required context.\nRepeat --for for every known working file, including planned files.\nFile conditions are evaluated against those workspace paths. Without them, affected conditions remain pending.\nUnloaded sources whose applyTo matches a --for path are listed as on-demand matches.\n--additions-only needs a source and omits the startup set.\nBy default, return frontmatter and body. Source content stays exact.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route list", "Browse routed sources."),
            ("route inspect --help", "Inspect one routed source."),
            ("find --help", "Find sources by tags or headings."),
        ];
    internal static string HelpSelectionDetails()
        => "All inherited file conditions must match the same --for path. Without paths, affected selection is incomplete. On-demand matches list entries of loaded catalogues without a loading tag by default. --on-demand-matches workspace lists every matching source, including those below unselected scopes. Matches are pointers, never loaded content.";

    internal static string HelpContentAndLinksDetails()
        => "Content parts are metadata, paths, frontmatter, headings, body, and section:<name>. Supply one comma-separated --content value. Escape commas and backslashes in section names. Generated delimiters surround each physical layer without changing authored bytes. --follow-links accepts a positive base-10 depth or all. It follows contained local Markdown links breadth-first and records broken edges. Code-file links are checked without selecting their bodies. Line and symbol failures give the destination and source location to fix by hand. External URLs are never fetched.";
    internal static string TitleLinkLineRangeIsOutOfRange() => "Link line range is out of range";

    internal static string TitleLinkSymbolIsMissing() => "Link symbol is missing";
}
