using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.List;

internal static class LibraryListText
{
    internal static string MessageNoLibrariesAreRegistered()
        => "No Libraries are registered.";

    internal static string MessageLibraryRegistrationCouldNotBeCheckedCompletely()
        => "Library registration could not be checked completely.";

    internal static string MessageLibraryListWasCancelled()
        => "Library list was cancelled.";

    internal static string MessageTheLibrarySectionOfAgentsOpenForgeLockJsonCouldNotBeReadSoNoLibrariesAreListed()
        => "The Library section of .agents/open-forge.lock.json could not be read, so no Libraries are listed.";

    internal static string HelpSyntax()
        => "open-forge library list [options]";

    internal static string HelpInspection()
        => "List registered Libraries and their link status without scanning all source files.";

    internal static string HelpExamples()
        => "open-forge library list\nopen-forge library list --format json";

    internal static string MessageRegisterALibraryBeforeListingIt()
        => "Register a Library before listing it.";

    internal static string MessageRepairTheMissingRegisteredLink()
        => "Repair the missing registered link.";

    internal static string HelpNextReason()
        => "Correct the Library list input.";

    internal static string MessageReportTheFailureAndRetryTheSameLibraryListRequestWithBoundedDiagnostics()
        => "Report the failure and retry the same Library list request with bounded diagnostics.";

    internal static string MessageRerunTheSameLibraryListRequest()
        => "Rerun the same Library list request.";

    internal static string LabelLibraries()
        => "libraries";

    internal static string LabelLinksUnavailable()
        => "links unavailable";

    internal static string MessageTheLibraryRecordDidNotProvideAnAuthoritativeRoster()
        => "The Library record did not provide an authoritative roster.";

    internal static string LabelLibraryList()
        => "library list";

    internal static string LabelLink()
        => "link";

    internal static string LabelLinks()
        => "links";

    internal static string LabelNeeds()
        => "needs";

    internal static string LabelNeed()
        => "need";

    internal static string TitleLibraryList()
        => "Library list";

    internal static string LabelListLibraries()
        => "list Libraries";

    internal static string TitleLibraryListFailed()
        => "Library list failed";

    internal static string TitleLibraryListWasCancelled()
        => "Library list was cancelled";

    internal static string MessageTheLibraryRegistrationWasNotChecked()
        => "The Library registration was not checked.";

    internal static string MessageTheLibraryRegistrationRecordIsMissing()
        => "The Library registration record is missing.";

    internal static string MessageTheLibraryRegistrationWasReadCompletely()
        => "The Library registration was read completely.";

    internal static string MessageTheLibraryRegistrationRecordIsInvalid()
        => "The Library registration record is invalid.";

    internal static string MessageTheLibraryRegistrationRecordCouldNotBeRead()
        => "The Library registration record could not be read.";

    internal static string MessageTheLibraryRegistrationRecordIsUnsafe()
        => "The Library registration record is unsafe.";

    internal static string MessageTheLibraryRegistrationCouldNotBeReadBecauseAnUnexpectedErrorOccurred()
        => "The Library registration could not be read because an unexpected error occurred.";

    internal static string LabelAvailable()
        => "available";

    internal static string HelpBehavior()
        => "List every registered Library and its link status in the selected workspace, without scanning all source files.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("library inspect --help", "Inspect one Library and its links."),
            ("library attach --help", "Link a local source folder."),
        ];
}
