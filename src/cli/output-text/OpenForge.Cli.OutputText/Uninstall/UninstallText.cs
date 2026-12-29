namespace OpenForge.Cli.OutputText.Uninstall;

internal static class UninstallText
{
    internal static string HelpSyntax() => "open-forge uninstall [--strip <parts>]... [--flatten <folder>] [--remove-edited <path>]... [--dry-run] [--automatic]";
    internal static string HelpExamples() => """
        open-forge uninstall --dry-run
        open-forge uninstall
        open-forge uninstall --strip metadata,entrypoints,links --flatten docs --dry-run
        """;
    internal static string HelpBehavior() => """
        Uninstall removes what Open Forge installed and you didn't change: its
        files, its sections in AGENTS.md and CLAUDE.md, the route files it
        generated, its settings and lock, and folders left empty.
        Files you wrote stay. An item it can't judge stays too, the result says
        why, and the rest still goes.
        It stops before any write only when its settings or lock can't be read,
        a Library is attached or flattened names collide.
        Applying asks first unless you add --automatic. Redirected or JSON
        requests that would write need --automatic.
        Recovery data is kept until every change verifies. After a run that
        stopped part way, run the same command again.
        """;
    internal static string HelpKept() => "Uninstall keeps a file or section that differs from what this version installs, because you edited it or another version installed it. It keeps a catalogue, the loader or a generated route file when a line under Entries isn't one that open-forge index would write. Everything behind a symbolic link or junction stays. Name a kept item with --remove-edited to remove it anyway. After uninstall nothing is recorded any more, so delete what you don't need by hand. Git-ignore rules stay. Detach Libraries first.";
    internal static IReadOnlyList<(string Label, string? Description)> HelpRelated()
        => [("open-forge export --help", "Write the same plan to a new folder instead"), ("open-forge status --help", "See which managed files you edited")];

    internal static string Preview(int changes) => changes == 1 ? "Would remove Open Forge with 1 change." : $"Would remove Open Forge with {changes} changes.";
    internal static string Done(int changes) => changes == 1 ? "Removed Open Forge with 1 change." : $"Removed Open Forge with {changes} changes.";
    internal static string NothingToDo() => "Nothing to do.";
    internal static string NothingRecorded() => "Nothing to remove. No Open Forge installation is recorded here.";
}
