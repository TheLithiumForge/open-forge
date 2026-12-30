using System.Globalization;

namespace OpenForge.Cli.OutputText.References;

internal static class ReferencesText
{
    internal static string InvalidDirection(string value) => $"Invalid --direction value: {value}. Use in, out, or both.";

    internal static string MessageTheScanIsIncomplete()
        => "The scan is incomplete.";

    internal static string MessageDirectionMustBeInOutOrBoth()
        => "--direction must be in, out, or both.";

    internal static string MessageIncludeAndExcludeApplyToIncomingLinksUseDirectionInOrBoth()
        => "--include and --exclude apply to incoming links. Use --direction in or both.";

    internal static string LabelCheckTheWorkspaceForBrokenLinks()
        => "check the workspace for broken links";

    internal static string LabelListTheSourcesThatExist()
        => "list the sources that exist";

    internal static string HelpNextReason()
        => "see the accepted options";

    internal static string LabelSeeTheDiagnosticsForThisFailure()
        => "see the diagnostics for this failure";

    internal static string LabelRunItAgain()
        => "run it again";

    internal static string LabelIncoming()
        => "incoming";

    internal static string LabelOutgoing()
        => "outgoing";

    internal static string LabelSourcesScanned()
        => "sources scanned";

    internal static string LabelTheLink()
        => "the link";

    internal static string LabelNotAResolvableLink()
        => "not a resolvable link";

    internal static string LabelHeadingNotFound()
        => "heading not found";

    internal static string LabelTargetCouldNotBeRead()
        => "target could not be read";

    internal static string LabelMatchesTheSameAutomaticId()
        => "matches the same automatic ID";

    internal static string LabelResolvesToTheSamePhysicalFile()
        => "resolves to the same physical file";

    internal static string LabelListReferences()
        => "list references";

    internal static string TitleReferences()
        => "References";

    internal static string MessageTheSourceIdentityCollisionCouldNotBeDescribedBecauseItsIdIsUnavailable()
        => "The source identity collision could not be described because its ID is unavailable.";

    internal static string MessageThePhysicalAliasCouldNotBeDescribedBecauseItsPathsAreUnavailable()
        => "The physical alias could not be described because its paths are unavailable.";

    internal static string MessageTheIdentityOfTheSourceCouldNotBeDeterminedBecauseItsPathIsUnavailable()
        => "The identity of the source could not be determined because its path is unavailable.";

    internal static string LabelPointsOutsideTheWorkspace()
        => "points outside the workspace";

    internal static string LabelCouldPointToMoreThanOneFile()
        => "could point to more than one file";

    internal static string TitleDirectionIsInvalid()
        => "Direction is invalid";

    internal static string TitleFilterIsInvalid()
        => "Filter is invalid";

    internal static string TitleFilterIsAmbiguous()
        => "Filter is ambiguous";

    internal static string TitleFilterIsUnsafe()
        => "Filter is unsafe";

    internal static string TitleTwoSourcesShareAnIdentity()
        => "Two sources share an identity";

    internal static string TitleSourcesShareAPhysicalFile()
        => "Sources share a physical file";

    internal static string TitleSourceIdentityIsUnavailable()
        => "Source identity is unavailable";

    internal static string TitleSourceCouldNotBeScannedSafely()
        => "Source could not be scanned safely";

    internal static string TitleEntriesSectionCouldNotBeIdentified()
        => "Entries section could not be identified";

    internal static string TitleLinkIsNotResolvable()
        => "Link is not resolvable";

    internal static string TitleLinkWasNotFollowed()
        => "Link was not followed";

    internal static string TitleHeadingWasNotFound()
        => "Heading was not found";

    internal static string TitleLinkPointsOutsideTheWorkspace()
        => "Link points outside the workspace";

    internal static string TitleLinkCouldPointToMoreThanOneFile()
        => "Link could point to more than one file";

    internal static string TitleReferencesFailed()
        => "References failed";

    internal static string TitleReferencesWasCancelled()
        => "References was cancelled";

    internal static string MessageTheIncomingScanUsedEverySource()
        => "The incoming scan used every source.";

    internal static string HelpSyntax()
        => "open-forge references <source-reference> [options]";

    internal static string HelpExamples()
        => "open-forge references memory\nopen-forge references skills/open-forge-cli --direction out\nopen-forge references ./src/Order.cs --direction out";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("context --help", "Read agent instructions and context."),
            ("doctor", "Diagnose workspace problems."),
            ("repair --help", "Correct verified link and Library problems."),
        ];

    internal static string HelpNotes()
        => "References is a deterministic, read-only report of direct references. It does not fetch URLs, load target bodies, follow links, write files, build an index, or repair destinations.";

    internal static string HelpBehavior()
        => "Supply one source ID or exact ./path, including a code file. The default direction is both.\nMarkdown links and @open-forge or @rune comment links count. Generated Entries links are excluded. Incoming filters select which sources are inspected.\nThis command changes no files and asks no questions.";
    internal static string HelpDirectionAndFiltersDetails()
        => "Direction values in, out, and both are exact and case-sensitive. Each --include or --exclude consumes one source reference. Includes combine and exclusions take priority. Filters affect only incoming references and cannot accompany --direction out.";

    internal static string HelpBoundaryDetails()
        => "Comments use @open-forge <path> <text>. @OpenForge, @openForge, @open_forge and @rune work too. A plain path starts at the repository root. ./ and ../ start next to the comment's file. Markdown uses HTML comments. Markdown fragments select headings. Other files accept existing line ranges such as #L1-L3 or lexical symbols such as #Type.Member. Line and symbol findings give the destination and source location to fix by hand. This report does not fetch URLs, expand target bodies into context, build an index or repair destinations.";
    internal static string LabelLineRangeOutOfRange() => "line range out of range";

    internal static string LabelSymbolNotFound() => "symbol not found";

    internal static string TitleLineRangeIsOutOfRange() => "Line range is out of range";

    internal static string TitleSymbolWasNotFound() => "Symbol was not found";
}
