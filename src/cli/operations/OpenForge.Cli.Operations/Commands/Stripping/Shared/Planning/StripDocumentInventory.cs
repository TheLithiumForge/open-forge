using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Inventory;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

internal sealed record StripInventory(ImmutableArray<string> Files, ImmutableArray<string> Linked, ImmutableArray<string> Repositories)
{
    // The parts and flatten only ever work on Markdown files. A README that lists its folder can also end in .MD.
    internal IEnumerable<string> Documents(StripLists lists)
        => Files.Where(path => path.EndsWith(SourceFormClassifier.MarkdownExtension, StringComparison.Ordinal) || lists.Entrypoints.Contains(path));
}

/// <summary>
/// Lists the files below the layout's inventory roots in ordinal order, without entering Git metadata, runtime storage,
/// any symbolic link or another Git repository. That one has its own history, so a plan for this project leaves it alone.
/// It also leaves out what index leaves out: dependencies, and below an outside route the paths that .gitignore files name.
/// </summary>
internal static class StripDocumentInventory
{
    internal static StripInventory Read(WorkspaceLayout layout, CancellationToken token)
    {
        var files = new SortedSet<string>(StringComparer.Ordinal);
        var linked = new SortedSet<string>(StringComparer.Ordinal);
        var repositories = new SortedSet<string>(StringComparer.Ordinal);
        foreach (var root in layout.InventoryRoots.Distinct(StringComparer.Ordinal))
        {
            var (exists, link) = StripWorkspacePath.Read(layout.Workspace.LexicalRoot, root, directory: true);
            if (link is not null)
            {
                linked.Add(link);
                continue;
            }

            if (exists)
            {
                var directory = new DirectoryInfo(SourceLogicalPath.ToLexicalPath(layout.Workspace.LexicalRoot, root));
                Walk(directory, root, SourceIgnoredPaths.ForRoot(layout, root, token));
            }
        }

        return new StripInventory([.. files], [.. linked], [.. repositories]);

        void Walk(DirectoryInfo directory, string path, SourceIgnoredPaths? above)
        {
            token.ThrowIfCancellationRequested();
            var ignored = above?.Enter(directory.FullName, path, token);
            foreach (var entry in directory.EnumerateFileSystemInfos())
            {
                var child = $"{path}/{entry.Name}";
                if (entry.Name == SourceIgnoredPaths.DependencyFolder || ignored?.Contains(child, entry.FullName) == true)
                {
                    continue;
                }

                if (entry.Attributes.HasFlag(FileAttributes.ReparsePoint))
                {
                    linked.Add(child);
                }
                else if (entry is not DirectoryInfo nested)
                {
                    files.Add(child);
                }
                else if (StripWorkspacePath.IsRepository(nested.FullName))
                {
                    repositories.Add(child);
                }
                else if (!StripWorkspacePath.IsSkippedDirectory(entry.Name))
                {
                    Walk(nested, child, ignored);
                }
            }
        }
    }
}
