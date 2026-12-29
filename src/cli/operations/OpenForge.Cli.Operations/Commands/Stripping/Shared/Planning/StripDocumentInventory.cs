using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

internal sealed record StripInventory(ImmutableArray<string> Files, ImmutableArray<string> Linked)
{
    // The parts and flatten only ever work on Markdown files. A README that lists its folder can also end in .MD.
    internal IEnumerable<string> Documents(StripLists lists)
        => Files.Where(path => path.EndsWith(SourceFormClassifier.MarkdownExtension, StringComparison.Ordinal) || lists.Entrypoints.Contains(path));
}

/// <summary>
/// Lists the files below the layout's inventory roots in ordinal order,
/// without entering Git metadata, runtime storage or any symbolic link.
/// </summary>
internal static class StripDocumentInventory
{
    internal static StripInventory Read(WorkspaceLayout layout, CancellationToken token)
    {
        var files = new SortedSet<string>(StringComparer.Ordinal);
        var linked = new SortedSet<string>(StringComparer.Ordinal);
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
                Walk(directory, root, files, linked, token);
            }
        }

        return new StripInventory([.. files], [.. linked]);
    }

    private static void Walk(DirectoryInfo directory, string path, SortedSet<string> files, SortedSet<string> linked, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        foreach (var entry in directory.EnumerateFileSystemInfos())
        {
            var child = $"{path}/{entry.Name}";
            if (entry.Attributes.HasFlag(FileAttributes.ReparsePoint))
            {
                linked.Add(child);
            }
            else if (entry is DirectoryInfo nested)
            {
                if (!StripWorkspacePath.IsSkippedDirectory(entry.Name))
                {
                    Walk(nested, child, files, linked, token);
                }
            }
            else
            {
                files.Add(child);
            }
        }
    }
}
