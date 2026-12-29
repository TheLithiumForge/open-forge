namespace OpenForge.Cli.OutputText.Export;

internal static class ExportText
{
    internal static string HelpSyntax() => "open-forge export <destination> [--strip <parts>]... [--flatten <folder>] [--remove-edited <path>]... [--dry-run]";
    internal static string HelpExamples() => """
        open-forge export ../project-copy --dry-run
        open-forge export ../project-copy
        open-forge export ../plain-docs --strip metadata,entrypoints,links --flatten docs
        """;
    internal static string HelpBehavior() => """
        Export plans what uninstall would do and writes the result to a new or
        empty folder. The project itself never changes.
        The copy holds the files Git tracks and the untracked files it doesn't
        ignore. Without Git it holds every file the .gitignore rules allow. It is
        no backup, because ignored files are not in it.
        Open Forge's own files and state are left out. What uninstall would keep
        stays in the copy. Links, submodules and nested Git repositories are left
        out and reported.
        Prefer a folder outside the project. Export asks no question and keeps no
        recovery data. When writing stops part way, delete the destination and run
        the command again.
        """;
    internal static IReadOnlyList<(string Label, string? Description)> HelpRelated()
        => [("open-forge uninstall --help", "Apply the same plan to this workspace")];

    internal static string Preview(int files, string destination) => files == 1 ? $"Would write 1 file to {destination}." : $"Would write {files} files to {destination}.";
    internal static string Done(int files, string destination) => files == 1 ? $"Wrote 1 file to {destination}." : $"Wrote {files} files to {destination}.";
}
