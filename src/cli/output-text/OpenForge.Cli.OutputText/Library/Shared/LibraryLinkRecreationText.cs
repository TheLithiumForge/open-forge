namespace OpenForge.Cli.OutputText.Library.Shared;

internal static class LibraryLinkRecreationText
{
    internal static string Unreadable(string path)
        => $"Library link {path} is unreadable on Windows because its target uses forward slashes.";

    internal static string Headline(string id)
        => $"Library {id} has unreadable links on Windows.";

    internal static string Title() => "Library link unreadable on Windows";

    internal static string Reason()
        => "Detach, clear the saved Library exclusion, then attach again with the same options. Source files are kept.";

    internal static string Steps(string detach, string id, string settings, string attach)
        => $"Run {detach}. Remove Library ID '{id}' from removedLibraries in {settings}. Then run {attach}.";
}
