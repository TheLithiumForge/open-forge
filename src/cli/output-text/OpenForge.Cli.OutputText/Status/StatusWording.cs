using System.Globalization;

namespace OpenForge.Cli.OutputText.Status;

internal static class StatusWording
{
    internal static string OwnershipRecordUnreadable(string path, string reason)
        => $"{path} cannot be read: {reason}. Status cannot tell which Framework files, Extensions and Libraries are installed, or whether the Entries sections are current.";

    internal static string OutsideRoutesHeading() => "Outside routes";

    internal static string OutsideRoute(string path, string state, bool? listed)
    {
        var listing = listed switch { true => "listed", false => "unlisted", null => "listing unknown" };
        return $"{path}: {state}, {listing}";
    }

    internal static string IncludedFiles(int listed, int unlisted, int missing, int handWritten)
        => string.Create(CultureInfo.InvariantCulture, $"Included files: {listed} listed, {unlisted} unlisted, {missing} missing, {handWritten} hand-written loader {(handWritten == 1 ? "row" : "rows")}.");

    internal static string IncludedStartup(string measurement, string? contextFolder = null)
        => contextFolder is null ? $"Startup outside .agents/: {measurement}" : $"Startup outside the context folders: {measurement}";

    internal static string IncludedPending(string path)
        => $"Pending included file: {path}. Supply working files to context to resolve its conditions.";

    internal static string NotInstalled(string workspace)
        => $"Open Forge is not installed in {workspace}.";

    internal static string ExtensionFilesHeading(string id)
        => $"Extension {id} files";

    internal static string LibraryLinksHeading(string id)
        => $"Library {id} links";

    internal static string ExtensionList(string names)
        => $"  Extensions: {names}";

    internal static string LibraryList(string names)
        => $"  Libraries: {names}";

    internal static string GeneratedNavigationMetadataInvalid(string path, string cause)
        => $"The generated navigation metadata in {path} is malformed: {cause}.";

    internal static string GeneratedNavigationMetadataInvalidTitle()
        => "Generated navigation metadata is malformed";
}
