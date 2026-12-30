using System.Globalization;

namespace OpenForge.Cli.OutputText.Index;

internal static class IndexText
{
    internal static string HelpSyntax()
        => "open-forge index [<source-reference>...] [options]";

    internal static string HelpSelection()
        => "With no source operands, Index rebuilds the Loader and every reachable entrypoint region. An entrypoint selects its subtree and direct exposing parent. A routed leaf selects its direct exposing parent.";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to update Entries or append a missing section. --dry-run previews the same complete checked plan and writes nothing. Repeating the command makes no further changes.";

    internal static string HelpExamples()
        => "open-forge index --dry-run\nopen-forge index\nopen-forge index memory --dry-run";

    internal static string HelpNotes()
        => "Index appends a missing ## Entries section, updates a single section and removes retired generated guard comments there. It does not format complete files, modify overwrites, search for another workspace, or create Git commits.";

    internal static string MessageChooseASourceIdOrExactPath()
        => "Choose a source ID or exact path.";

    internal static string MessageCorrectTheNamedInput()
        => "Correct the named input.";

    internal static string MessageRetryWhenTheOtherCommandFinishes()
        => "Retry when the other command finishes.";

    internal static string MessageReviewTheRetainedRecoveryBundle()
        => "Review the retained recovery bundle.";

    internal static string MessageRerunTheSameIndexRequest()
        => "Rerun the same Index request.";

    internal static string MessageInspectTheReportedProblemBeforeRerunningIndex()
        => "Inspect the reported problem before rerunning Index.";

    internal static string MessageTheEntriesSectionsCouldNotBeRebuiltCompletelyNothingWasChanged()
        => "The Entries sections could not be rebuilt completely. Nothing was changed.";

    internal static string MessageIndexWasCancelledNothingWasChanged()
        => "Index was cancelled. Nothing was changed.";

    internal static string TitleSelectionLoaderRoots()
        => "Selection: loader roots";

    internal static string MessageTheFrontmatterBlockIsNotClosed()
        => "The frontmatter block is not closed.";

    internal static string TitleOptionalMetadataIsMissing()
        => "Optional metadata is missing";

    internal static string TitleMetadataWasSkipped()
        => "Metadata was skipped";

    internal static string LabelItIsAFolderNotASource()
        => "it is a folder, not a source";

    internal static string LabelFilesChecked()
        => "files checked";

    internal static string LabelFilesUpdated()
        => "files updated";

    internal static string LabelFilesCurrent()
        => "files current";

    internal static string MessageOpenForgeDoctorInspectBlockedTopologyMetadataOrGeneratedRegionFactsOpenForgeCleanupRemoveAReportedRetainedRecoveryArtifactAfterReview()
        => "open-forge doctor — inspect blocked topology, metadata, or generated-region facts.\n  open-forge cleanup — remove a reported retained recovery artifact after review.";

    internal static string TitleSourceIsNotListed()
        => "Source is not listed";

    internal static string TitleRoutesCouldNotBeRead()
        => "Routes could not be read";

    internal static string TitleIndexFailed()
        => "Index failed";

    internal static string TitleIndexWasCancelled()
        => "Index was cancelled";

    internal static string MessageTheEntriesSectionIsCurrentIn1FileNothingToDo()
        => "The Entries section is current in 1 file. Nothing to do.";

    internal static string LabelIndex()
        => "index";

    internal static string TitleIndex()
        => "Index";

    internal static string HelpBehavior()
        => "With no source, rebuild the Loader and every reachable entrypoint.\n--dry-run shows the complete checked plan and writes nothing.\nFill absent metadata and create missing navigation files below existing routed roots. Rebuild each routed file's Entries line from its current metadata. Keep supplied fields and authored content. This command asks no questions.\nRepeating it makes no further changes. Use Git or a backup to restore saved content.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("route list", "Browse routed sources."),
            ("doctor", "Diagnose workspace problems."),
            ("repair --help", "Correct verified link and Library problems."),
        ];
    internal static string HelpScopeDetails()
        => "An entrypoint selects its subtree and direct exposing parent. A routed leaf selects its direct exposing parent and any missing chain. If no other catalogue exists, Index uses README.md in any letter case. It reads the first heading when the description is missing and leaves frontmatter alone. Index adds a missing ## Entries section at the end of the loader or catalogue. It updates a single section and removes retired guard comments. If the section is ambiguous, Index warns, leaves that file alone and continues with the others.";
}
