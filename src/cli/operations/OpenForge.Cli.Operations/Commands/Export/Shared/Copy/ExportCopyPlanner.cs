using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Export.Models.Copy;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Workspace.Shared.Runtime;

namespace OpenForge.Cli.Core.Commands.Export.Shared.Copy;

/// <summary>
/// Matches the project's files against the shared plan. The export Interface contract's What The
/// Copy Holds section defines which files are listed and what each plan action means for the copy.
/// </summary>
internal static class ExportCopyPlanner
{
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    // Null when the project's files cannot be listed.
    internal static async ValueTask<ExportCopy?> PlanAsync(StripPlan plan, string root, string destination, ExportFileList list, CancellationToken token)
    {
        var inside = Path.GetRelativePath(root, destination).Replace(Path.DirectorySeparatorChar, '/');
        var excluded = inside.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(inside) ? null : inside;
        if (await list(root, token).ConfigureAwait(false) is not { } listed)
        {
            return null;
        }

        var files = new SortedSet<string>(StringComparer.Ordinal);
        var linked = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var path in listed)
        {
            token.ThrowIfCancellationRequested();
            if (Within(path, WorkspaceRuntimePaths.DirectoryName) || excluded is not null && Within(path, excluded))
            {
                continue;
            }

            var (file, link) = Read(root, path);
            if (link is not null)
            {
                linked.Add(link);
            }
            else if (file)
            {
                files.Add(path);
            }
        }

        var bytes = plan.Files.Where(effect => effect.Change.HasIntendedBytes)
            .ToDictionary(effect => effect.Entry, effect => effect.Change.IntendedBytes);
        var planned = plan.Entries.Select((entry, index) => (Entry: entry, Index: index))
            .Where(item => item.Entry.Action != StripPlanAction.DeleteDirectory)
            .ToDictionary(item => item.Entry.Path, StringComparer.Ordinal);
        var copied = new List<ExportFile>();
        foreach (var path in files)
        {
            if (!planned.TryGetValue(path, out var item))
            {
                copied.Add(new ExportFile(path, path, null));
                continue;
            }

            switch (item.Entry.Action)
            {
                case StripPlanAction.Rewrite:
                    copied.Add(new ExportFile(path, path, bytes[item.Index]));
                    break;
                case StripPlanAction.Move:
                    copied.Add(new ExportFile(path, item.Entry.To!, bytes[item.Index]));
                    break;
                case StripPlanAction.Delete:
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(plan), item.Entry.Action, "The plan action has no meaning in a copy.");
            }
        }

        return new ExportCopy(
            [.. copied.OrderBy(file => file.Target, StringComparer.Ordinal)],
            [.. plan.Entries.Where(entry => entry.Action != StripPlanAction.DeleteDirectory && files.Contains(entry.Path))],
            [.. linked]);
    }

    // Reads every component below the root, because Git for Windows lists the files inside a junction as ordinary
    // paths. The first linked component is the link to report. A missing component means Git still lists a tracked
    // file that was deleted from the work tree.
    private static (bool File, string? Link) Read(string root, string path)
    {
        var parts = path.Split('/');
        var current = root;
        for (var index = 0; index < parts.Length; index++)
        {
            current = Path.Combine(current, parts[index]);
            FileAttributes attributes;
            try
            {
                attributes = File.GetAttributes(current);
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                return (false, null);
            }

            if (attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                return (false, string.Join('/', parts[..(index + 1)]));
            }

            if (!attributes.HasFlag(FileAttributes.Directory))
            {
                return (index == parts.Length - 1, null);
            }
        }

        return (false, null);
    }

    private static bool Within(string path, string folder)
        => string.Equals(path, folder, PathComparison) || path.StartsWith(folder + "/", PathComparison);
}
