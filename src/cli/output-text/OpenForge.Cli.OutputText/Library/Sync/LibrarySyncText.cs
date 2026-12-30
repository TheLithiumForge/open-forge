using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Sync;

internal static class LibrarySyncText
{
    internal static string MessageLibrarySyncWasCancelledNothingWasChanged()
        => "Library sync was cancelled. Nothing was changed.";

    internal static string MessageSettingsWouldBeUpdated()
        => ".agents/open-forge.json would be updated.";

    internal static string MessageSettingsWereUpdated()
        => ".agents/open-forge.json was updated.";

    internal static string MessageSettingsWereNotUpdated()
        => ".agents/open-forge.json was not updated.";

    internal static string MessageSettingsUpdateFailed()
        => ".agents/open-forge.json update failed.";

    internal static string MessageSettingsUpdateFinalStateIsUnknown()
        => ".agents/open-forge.json final state is unknown.";

    internal static string HelpSyntax()
        => "open-forge library sync <library-id> [options]";

    internal static string HelpWritePolicy()
        => "Bring a registered Library's links into agreement with its complete source-file inventory. Use --dry-run to preview all changes without writing, or --automatic for an unattended apply.";

    internal static string HelpExamples()
        => "open-forge library sync shared --dry-run\nopen-forge library sync shared\nopen-forge library sync shared --automatic";

    internal static string MessageInspectTheDestinationLinkBeforeSynchronizingIt()
        => "Inspect the destination link before synchronizing it.";

    internal static string LabelItsSourceFileIsGone()
        => "its source file is gone";

    internal static string LabelLinksAdded()
        => "links added";

    internal static string LabelLinksUnchanged()
        => "links unchanged";

    internal static string LabelWouldBeUpdated()
        => "would be updated";

    internal static string MessageNoOwnershipRecordExists()
        => "No ownership record exists.";

    internal static string LabelRequiredLibraryFactsAreUnavailable()
        => "required Library facts are unavailable";

    internal static string LabelTheSynchronizationIsBlocked()
        => "the synchronization is blocked";

    internal static string RemoveExcludedLibraryNext(string id)
        => $"Remove Library ID '{id}' from removedLibraries in .agents/open-forge.json, then rerun open-forge library sync.";

    internal static string TitleAdd()
        => "Add";

    internal static string TitleRemove()
        => "Remove";

    internal static string TitleAdded()
        => "Added";

    internal static string TitleUpdated()
        => "Updated";

    internal static string TitlePermissionDataIsInvalid()
        => "Permission data is invalid";

    internal static string TitlePermissionDataIsUnavailable()
        => "Permission data is unavailable";

    internal static string TitlePermissionDataChanged()
        => "Permission data changed";

    internal static string TitlePermissionWriteFailed()
        => "Permission write failed";

    internal static string TitleConsumerPathIsManaged()
        => "Consumer path is managed";

    internal static string TitleLibraryMappingIsBlocked()
        => "Library mapping is blocked";

    internal static string TitleLibraryMappingIsUnavailable()
        => "Library mapping is unavailable";

    internal static string TitleLibraryOwnershipConflicts()
        => "Library ownership conflicts";

    internal static string TitleEntriesNavigationIsUnavailable()
        => "Entries navigation is unavailable";

    internal static string TitleEntriesNavigationIsUnsafe()
        => "Entries navigation is unsafe";

    internal static string TitleLibrarySyncCouldNotWrite()
        => "Library sync could not write";

    internal static string TitleLibrarySyncVerificationFailed()
        => "Library sync verification failed";

    internal static string TitleLibrarySyncFailed()
        => "Library sync failed";

    internal static string TitleLibrarySyncWasCancelled()
        => "Library sync was cancelled";

    internal static string TitleDestinationIsOccupied()
        => "Destination is occupied";

    internal static string TitleRegisteredLinkWasRestored()
        => "Registered link was restored";

    internal static string HelpBehavior()
        => "Select one registered Library. Compare its links with the complete current source inventory.\n--dry-run shows the complete plan and writes nothing.\nAn interactive writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests that would write need --automatic. External destinations need permission. Interrupted writes report recovery data.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("library inspect --help", "Inspect one Library and its links."),
            ("repair --help", "Correct verified link and Library problems."),
            ("library detach --help", "Detach links while keeping source files."),
        ];
    internal static string HelpPermissionDetails()
        => "--allow-path records permission for an exact destination outside .agents. The target is verified before writing.";
}
