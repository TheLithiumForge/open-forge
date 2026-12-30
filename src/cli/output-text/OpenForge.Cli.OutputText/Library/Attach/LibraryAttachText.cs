using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Attach;

internal static class LibraryAttachText
{
    internal static string MessageLibraryAttachWasCancelledNothingWasChanged()
        => "Library attach was cancelled. Nothing was changed.";

    internal static string LabelAgentsOpenForgeLockJsonRecordsTheLibrary()
        => ".agents/open-forge.lock.json records the Library";

    internal static string TitleWouldRecordTheLibraryInAgentsOpenForgeLockJson()
        => "Would record the Library in .agents/open-forge.lock.json";

    internal static string HelpSyntax()
        => "open-forge library attach <library-id> <source-root> [options]";

    internal static string HelpSourceAndDestination()
        => "Register a source directory contained in the workspace and create relative file links. Both paths are workspace-relative. --to defaults to the workspace root.";

    internal static string HelpPreviewAndPermissions()
        => "Use --dry-run to inspect the complete plan without writing. Use --automatic for a non-interactive apply. Destinations outside .agents require the applicable workspace permission. --git-ignore true ignores exact linked files and requires permission for .gitignore. Interactive omission offers No or Yes. Unattended and dry-run omission means false.";

    internal static string HelpExamples()
        => "open-forge library attach shared vendor/shared --to docs --dry-run\nopen-forge library attach shared vendor/shared --to docs\nopen-forge library attach shared vendor/shared --git-ignore true --dry-run";

    internal static string MessageInspectTheRegisteredLibraryBeforeChoosingAnotherId()
        => "Inspect the registered Library before choosing another ID.";

    internal static string MessageInspectTheReportedLibraryAttachState()
        => "Inspect the reported Library attach state.";

    internal static string MessageAllowTheDestinationFolderThenRerunTheSameRequest()
        => "Allow the destination folder, then rerun the same request.";

    internal static string MessageChooseAnotherToFolder()
        => "Choose another --to folder.";

    internal static string MessageReviewAndRemoveTheRetainedRecoveryDataAfterConfirmingTheResult()
        => "Review and remove the retained recovery data after confirming the result.";

    internal static string MessageTheLibraryAttachResultDidNotContainAFinding()
        => "The Library Attach result did not contain a finding.";

    internal static string LabelTheEntriesFile()
        => "the Entries file";

    internal static string LabelTheRecoveryStore()
        => "the recovery store";

    internal static string LabelTheRecoveryBundle()
        => "the recovery bundle";

    internal static string TitleLibraryAttach()
        => "Library attach";

    internal static string LabelChooseAnotherToFolder()
        => "choose another --to folder";

    internal static string MessageTheFinalStateCouldNotBeVerified()
        => "The final state could not be verified.";

    internal static string LabelLinksCreated()
        => "links created";

    internal static string LabelPermissionWasNotEvaluated()
        => "permission was not evaluated";

    internal static string LabelNoOutsidePermissionWasNeeded()
        => "no outside permission was needed";

    internal static string LabelTheDestinationPathsWereAlreadyAllowed()
        => "the destination paths were already allowed";

    internal static string LabelTheDestinationPathsWereApproved()
        => "the destination paths were approved";

    internal static string LabelPermissionIsRequired()
        => "permission is required";

    internal static string LabelTheDestinationPathsWereDeclined()
        => "the destination paths were declined";

    internal static string LabelThePermissionSettingsCouldNotBeUsed()
        => "the permission settings could not be used";

    internal static string LabelPermissionCouldNotBeChecked()
        => "permission could not be checked";

    internal static string LabelThePermissionSettingsChangedBeforeWriting()
        => "the permission settings changed before writing";

    internal static string LabelWillBeAbsent()
        => "will be absent";

    internal static string LabelWillBeAFile()
        => "will be a file";

    internal static string LabelWillBeARelativeFileLink()
        => "will be a relative file link";

    internal static string MessageNoRecoveryDataWasRequested()
        => "No recovery data was requested.";

    internal static string MessageRecoveryDataWasPrepared()
        => "Recovery data was prepared.";

    internal static string MessageRecoveryDataWasRemoved()
        => "Recovery data was removed.";

    internal static string MessageRecoveryDataWasRetained()
        => "Recovery data was retained.";

    internal static string MessageTheFinalStateOfRecoveryDataIsUnknown()
        => "The final state of recovery data is unknown.";

    internal static string LabelVerificationHasNotStarted()
        => "verification has not started";

    internal static string LabelAllTargetsWereVerified()
        => "all targets were verified";

    internal static string LabelVerificationCouldNotBeCompleted()
        => "verification could not be completed";

    internal static string TitleLibraryIdIsAlreadyRegistered()
        => "Library ID is already registered";

    internal static string TitleDestinationFolderIsInvalid()
        => "Destination folder is invalid";

    internal static string TitleDestinationCollision()
        => "Destination collision";

    internal static string TitleLinkPlanIsUnavailable()
        => "Link plan is unavailable";

    internal static string TitleLinkIsBlocked()
        => "Link is blocked";

    internal static string TitleDestinationIsManagedByOpenForge()
        => "Destination is managed by Open Forge";

    internal static string TitleDestinationOwnershipConflicts()
        => "Destination ownership conflicts";

    internal static string TitleRecoveryDataWasRetained()
        => "Recovery data was retained";

    internal static string TitleLinkCreationFailed()
        => "Link creation failed";

    internal static string TitleLibraryAttachFailed()
        => "Library attach failed";

    internal static string TitleLibraryAttachWasCancelled()
        => "Library attach was cancelled";

    internal static string HelpBehavior()
        => "Both source and destination paths are workspace-relative. --to defaults to the workspace root.\n--dry-run shows the complete plan and writes nothing.\nInteractive omission of --git-ignore offers No or Yes. Unattended and preview omission means false.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic. External destinations need permission. Interrupted writes report recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("library list", "List registered Libraries."),
            ("library inspect --help", "Inspect one Library and its links."),
            ("library sync --help", "Update links from current source files."),
        ];
    internal static string HelpLinksAndPermissionDetails()
        => "The source directory must be contained in the workspace. Created file links are relative. --git-ignore true ignores exact linked files and needs permission for .gitignore. Destinations outside .agents need the applicable workspace permission.";
}
