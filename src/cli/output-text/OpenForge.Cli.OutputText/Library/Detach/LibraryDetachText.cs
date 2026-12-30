using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Detach;

internal static class LibraryDetachText
{
    internal static string MessageLibraryDetachWasCancelledNothingWasChanged()
        => "Library detach was cancelled. Nothing was changed.";

    internal static string MessageThisSystemCannotHandleTheFileLinksLibrariesUse()
        => "This system cannot handle the file links Libraries use.";

    internal static string MessageItWritesOutsideAgentsAndNoGrantAllowsThat()
        => "it writes outside .agents and no grant allows that.";

    internal static string HelpSyntax()
        => "open-forge library detach <library-id> [options]";

    internal static string HelpPolicy()
        => "Remove the registered destination links while preserving source files. Use --dry-run to preview all changes without writing, or --automatic for a non-interactive apply.";

    internal static string HelpExamples()
        => "open-forge library detach shared --dry-run\nopen-forge library detach shared\nopen-forge library detach shared --automatic";

    internal static string MessageReviewTheDetachedLibraryStateIfNeeded()
        => "Review the detached Library state if needed.";

    internal static string MessageRetryTheSameLibraryDetachRequestWithBoundedDiagnostics()
        => "Retry the same Library detach request with bounded diagnostics.";

    internal static string MessageRerunTheSameLibraryDetachRequest()
        => "Rerun the same Library detach request.";

    internal static string LabelTheDetachCouldNotBeChecked()
        => "the detach could not be checked";

    internal static string LabelTheDetachIsBlocked()
        => "the detach is blocked";

    internal static string MessageGrantTheDestinationPathThenRerunTheDetachRequest()
        => "Grant the destination path, then rerun the detach request.";

    internal static string MessageRerunTheSameLibraryDetachRequestWithExplicitAutomaticMode()
        => "Rerun the same Library Detach request with explicit automatic mode.";

    internal static string LabelLinkRemoved()
        => "link removed";

    internal static string LabelDetach()
        => "detach";

    internal static string TitleLibraryDetach()
        => "Library detach";

    internal static string LabelWouldRemove()
        => "would remove";

    internal static string LabelRegistrationWouldBeRemoved()
        => "registration would be removed";

    internal static string LabelRegistrationRemoved()
        => "registration removed";

    internal static string LabelSettingsWouldBeUpdated()
        => "settings would be updated";

    internal static string LabelSettingsUpdated()
        => "settings updated";

    internal static string LabelNoResidualEffects()
        => "no residual effects";

    internal static string LabelWasNotRequested()
        => "was not requested";

    internal static string LabelAllChangedTargetsWereVerified()
        => "all changed targets were verified";

    internal static string LabelChangedTargetsDidNotVerify()
        => "changed targets did not verify";

    internal static string LabelCouldNotBeCompleted()
        => "could not be completed";

    internal static string LabelWasNotPublished()
        => "was not published";

    internal static string LabelWasPublishedAndVerified()
        => "was published and verified";

    internal static string LabelPublicationFailed()
        => "publication failed";

    internal static string LabelFinalPublicationStateIsUnknown()
        => "final publication state is unknown";

    internal static string TitleLibraryConsumerIsBlocked()
        => "Library consumer is blocked";

    internal static string TitleLibraryDestinationIsProtected()
        => "Library destination is protected";

    internal static string TitleDetachVerificationFailed()
        => "Detach verification failed";

    internal static string TitleLibraryDetachFailed()
        => "Library detach failed";

    internal static string TitleLibraryDetachWasCancelled()
        => "Library detach was cancelled";

    internal static string LabelAFolder()
        => "a folder";

    internal static string HelpBehavior()
        => "Select one registered Library. Its source files stay.\n--dry-run shows all registration and link changes and writes nothing.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic. External destinations need permission. Interrupted writes report recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("library list", "List registered Libraries."),
            ("library inspect --help", "Inspect one Library and its links."),
            ("remove --help", "Choose one exact removal target."),
        ];
    internal static string HelpPermissionDetails()
        => "--allow-path records permission for an exact destination outside .agents. The target is verified before writing.";
}
