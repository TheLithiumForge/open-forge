using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Export.Models.Copy;
using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Sources.Inventory;
using OpenForge.Cli.Core.Framework.Workspace.Shared.Runtime;

namespace OpenForge.Cli.Core.Commands.Export.Shared.Copy;

/// <summary>
/// Selects the project files a copy starts from, then matches them against the shared plan. The export Interface
/// contract's What The Copy Holds section defines which files are listed and what each plan action means for the copy.
/// </summary>
internal static class ExportCopyPlanner
{
    private static readonly StringComparison PathComparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

    // Null when the project's files cannot be listed.
    internal static async ValueTask<ExportSelection?> SelectAsync(string root, string destination, StripFileList list, CancellationToken token)
    {
        var inside = Path.GetRelativePath(root, destination).Replace(Path.DirectorySeparatorChar, '/');
        var excluded = inside.StartsWith("..", StringComparison.Ordinal) || Path.IsPathRooted(inside) ? null : inside;
        if (await list(root, token).ConfigureAwait(false) is not { } listed)
        {
            return null;
        }

        var files = ImmutableSortedSet.CreateBuilder<string>(StringComparer.Ordinal);
        var linked = ImmutableSortedSet.CreateBuilder<string>(StringComparer.Ordinal);
        var repositories = ImmutableSortedSet.CreateBuilder<string>(StringComparer.Ordinal);
        var folders = new Dictionary<string, string?>(StringComparer.Ordinal);
        foreach (var path in listed)
        {
            token.ThrowIfCancellationRequested();
            if (Within(path, WorkspaceRuntimePaths.DirectoryName) || excluded is not null && Within(path, excluded))
            {
                continue;
            }

            var (file, link) = StripWorkspacePath.Read(root, path, directory: false);
            if (link is not null)
            {
                linked.Add(link);
            }
            else if (ReadRepository(path) is { } repository)
            {
                repositories.Add(repository);
            }
            else if (file)
            {
                files.Add(path);
            }
            else if (SourceIgnoredPaths.IsRepository(Path.Combine(root, path)))
            {
                // A submodule or nested repository is listed as its folder, without its files.
                repositories.Add(path.TrimEnd('/'));
            }
        }

        return new ExportSelection(files.ToImmutable(), linked.ToImmutable(), repositories.ToImmutable());

        // The outermost repository around a path. Git lists the files of one it can't open like ordinary ones, for example of
        // a submodule whose .git file leads nowhere.
        string? ReadRepository(string path)
        {
            var end = path.LastIndexOf('/');
            if (end < 0) return null;
            var folder = path[..end];
            if (!folders.TryGetValue(folder, out var repository))
            {
                repository = ReadRepository(folder) ?? (SourceIgnoredPaths.IsRepository(Path.Combine(root, folder)) ? folder : null);
                folders.Add(folder, repository);
            }

            return repository;
        }
    }

    internal static ExportCopy Plan(StripPlan plan, ExportSelection selection)
    {
        var bytes = plan.Files.Where(effect => effect.Change.HasIntendedBytes)
            .ToDictionary(effect => effect.Entry, effect => effect.Change.IntendedBytes);
        var planned = plan.Entries.Select((entry, index) => (Entry: entry, Index: index))
            .Where(item => item.Entry.Action != StripPlanAction.DeleteDirectory)
            .ToDictionary(item => item.Entry.Path, StringComparer.Ordinal);
        var copied = new List<ExportFile>();
        foreach (var path in selection.Files)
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
            [.. plan.Entries.Where(entry => entry.Action != StripPlanAction.DeleteDirectory && selection.Files.Contains(entry.Path))]);
    }

    private static bool Within(string path, string folder)
        => string.Equals(path, folder, PathComparison) || path.StartsWith(folder + "/", PathComparison);
}
