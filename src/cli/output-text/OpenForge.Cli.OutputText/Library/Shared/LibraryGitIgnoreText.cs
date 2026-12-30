using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Shared;

internal static class LibraryGitIgnoreText
{
    internal static string Blocked() => "Library Git-ignore rules are unsafe";
    internal static string Unavailable() => "Library Git-ignore rules are unavailable";
    internal static string Question() => "Add Git-ignore rules for this Library's links?";
    internal static string No() => "No";
    internal static string Yes() => "Yes";
    internal static string NoDescription() => "Attach the links without changing .gitignore.";
    internal static string YesDescription() => "Add ignore rules for the Library's individual links. These rules do not cover source files or shared folders. Already tracked files stay tracked.";
    internal static string WouldUpdate() => "Would update Library rules in .gitignore";
    internal static string Updated() => "Updated Library rules in .gitignore";
    internal static string Unknown() => "The Library rules in .gitignore could not be verified";
    internal static string Failed() => "The Library rules in .gitignore could not be updated";
    internal static string NotStarted() => "The Library rules in .gitignore were not changed";
    internal static string FilesUpdated() => "Git-ignore files updated";
    internal static string StoppedAfter(string operation, int verified, int total)
        => string.Create(CultureInfo.InvariantCulture, $"Library {operation} stopped after {verified} of {total} changes were verified.");
    internal static string CancelledAfter(string operation, int verified, int total)
        => string.Create(CultureInfo.InvariantCulture, $"Library {operation} was cancelled after {verified} of {total} changes were verified.");
}
