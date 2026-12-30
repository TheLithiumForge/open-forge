using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Update;

internal static class ExtensionUpdateWording
{
    internal static string UpToDate(string id)
        => $"The {id} Extension is up to date. Nothing to do.";

    internal static string AllUpToDate(int count)
        => $"All {count} Extensions are up to date. Nothing to do.";

    internal static string Updated(string id, string version)
        => $"Updated the {id} Extension to {version}.";

    internal static string Updated(int count) => $"Updated {count} Extensions.";

    internal static string WouldUpdate(string id, string version)
        => $"Would update the {id} Extension to {version}.";

    internal static string OwnershipUnknown(string id)
        => $"Cannot update {id}: Extension ownership could not be established.";

    internal static string Failed(int completed, int total)
        => $"Extension update stopped after {completed} of {total} changes.";

    internal static string Source(string path) => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.Source(path);

    internal static string PreviousContent(string value) => $"Previous content is in the recovery bundle at {value}.";

    internal static string PreviousContentWillBeKept() => "Previous content will be kept in a recovery bundle.";

    internal static string SourceUnreadable(string path) => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.SourceUnreadable(path);

    internal static string SourceOverlap(string path) => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.FormatIsInsideTheWorkspaceAndCannotBeUsedAsASource(path);

    internal static string SourceIdentityConflict(string path, string id) => $"The source at {path} does not contain {id}, which is what is installed.";
}
