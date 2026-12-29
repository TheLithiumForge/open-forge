using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Workspace.Shared.Runtime;

namespace OpenForge.Cli.Core.Commands.Stripping;

internal static class StripWorkspacePath
{
    // Git metadata and runtime storage are never part of a plan or a copy.
    internal static bool IsSkippedDirectory(string name)
        => string.Equals(name, WorkspaceLayoutNames.GitMetadataDirectoryName, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, WorkspaceRuntimePaths.DirectoryName, StringComparison.OrdinalIgnoreCase);

    // A submodule has a .git file instead of a folder.
    internal static bool IsRepository(string folder) => Path.Exists(Path.Combine(folder, WorkspaceLayoutNames.GitMetadataDirectoryName));

    // Reads every component below the root, because Git for Windows lists the files inside a junction as ordinary
    // paths. The first linked component is the link to report. A missing component means Git still lists a tracked
    // file that was deleted from the work tree.
    internal static (bool Exists, string? Link) Read(string root, string path, bool directory)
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

            if (index == parts.Length - 1)
            {
                return (attributes.HasFlag(FileAttributes.Directory) == directory, null);
            }

            if (!attributes.HasFlag(FileAttributes.Directory))
            {
                return (false, null);
            }
        }

        return (false, null);
    }
}
