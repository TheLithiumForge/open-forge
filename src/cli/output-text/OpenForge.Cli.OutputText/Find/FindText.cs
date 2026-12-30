using System.Globalization;

namespace OpenForge.Cli.OutputText.Find;

internal static class FindText
{
    internal static string InvalidRequire(string value) => $"Invalid --require value: {value}. Use all or any.";

    internal static string MessageTheSearchIsIncomplete()
        => "The search is incomplete.";

    internal static string MessageFindWasCancelled()
        => "Find was cancelled.";

    internal static string MessageListSourceIdsAndExactPathsThenRerunFind()
        => "List source IDs and exact paths, then rerun Find.";

    internal static string MessageInspectTheUnavailableSourceOrProjectionFactsBeforeRelyingOnThisFindResult()
        => "Inspect the unavailable source or projection facts before relying on this Find result.";

    internal static string HeadingSearchDetails()
        => "Search details:";

    internal static string LabelTheRequestedSearchCouldNotBeStarted()
        => "the requested search could not be started";

    internal static string LabelMatches()
        => "matches";

    internal static string LabelSourcesInspected()
        => "sources inspected";

    internal static string LabelSourceCandidates()
        => "source candidates";

    internal static string LabelSource()
        => "source";

    internal static string LabelMatch()
        => "match";

    internal static string MessageNoMarkdownSourcesWereFoundUnderAgents(string? mainRoot)
        => mainRoot is null ? "No Markdown sources were found under .agents."
            : $"No Markdown sources were found under {mainRoot} or the native Skills folder.";

    internal static string TitleInvalidSelector()
        => "Invalid selector";

    internal static string TitleSelectorIsAmbiguous()
        => "Selector is ambiguous";

    internal static string TitleSelectorIsUnsafe()
        => "Selector is unsafe";

    internal static string TitleSourceCandidateIsUnsafe()
        => "Source candidate is unsafe";

    internal static string TitleOverwriteHasNoBaseSource()
        => "Overwrite has no base source";

    internal static string TitleSourceCouldNotBeInspected()
        => "Source could not be inspected";

    internal static string TitleFindFailed()
        => "Find failed";

    internal static string TitleFindWasCancelled()
        => "Find was cancelled";

    internal static string LabelTheSelector()
        => "the selector";

    internal static string TitleFind()
        => "Find";

    internal static string LabelContent()
        => "content";

    internal static string HelpSyntax()
        => "open-forge find [options]";

    internal static string HelpSourceReferences()
        => "--include and --exclude accept one exact source ID or one exact .agents/... Markdown path per occurrence. All includes are combined, exclusions take priority, and an unresolved reference prevents the search.";

    internal static string FormatApplicability(string state)
        => $"applicability: {state}";

    internal static string FormatApplicabilityCondition(string source, string patterns)
        => $"  {source}: {patterns}";

    internal static string FormatMatchingPaths(string paths)
        => $"matching paths: {paths}";

    internal static string FormatWorkingPaths(string paths)
        => $"--for: {paths}";

    internal static string HelpInheritedGlobalOptions()
        => "Find inherits --workspace <path>, --format <text|json>, --detail <minimal|standard|full|debug>, --detail-filter <error|warning|info|all>, --help, and --version. These options work the same way across commands.";

    internal static string HelpExamples()
        => "open-forge find\nopen-forge find --tag Directive\nopen-forge find --for src/app.cs";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("context --help", "Read agent instructions and context."),
            ("references --help", "Inspect authored links."),
            ("route list", "Browse routed sources."),
        ];

    internal static string HelpNotes()
        => "Find is a deterministic, read-only source inventory. It creates no index, cache, receipt, network request, mutation authority, or workspace write.";

    internal static string HelpBehavior()
        => "With no filters, list the available Markdown sources.\nTags and headings select matching sources. Repeat --for for known working files.\nAll requested conditions must match by default. --require any accepts any requested condition.\nThis command changes no files and asks no questions.";
    internal static string HelpFiltersDetails()
        => "Each --include or --exclude takes one exact source ID or .agents Markdown path. Includes combine, exclusions take priority, and unresolved references prevent the search. Repeat tags or headings for more values. --for uses workspace-relative paths and keeps sources without file conditions. This filter combines with tag and heading predicates independently of --require.";

    internal static string HelpContentAndScopeDetails()
        => "--within selects document, frontmatter, body, or section:<name>. Combine parts with commas in one value. --content returns metadata, frontmatter, headings, body, or section:<name>. Find is deterministic and creates no index, cache, receipt, network request, mutation authority, or workspace write.";
}
