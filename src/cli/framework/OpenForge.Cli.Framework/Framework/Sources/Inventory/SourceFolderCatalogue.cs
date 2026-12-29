using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Framework.Sources.Inventory;

internal static class SourceFolderCatalogue
{
    /// <summary>The file on disk that is the folder's catalogue. Another catalogue name beside it is an ordinary page.</summary>
    internal static string? Read(WorkspaceLayout layout, string directory)
    {
        var folder = SourceLogicalPath.ToLexicalPath(layout.Workspace.PhysicalRoot, directory);
        if (!Directory.Exists(folder)) return null;
        var names = Directory.EnumerateFileSystemEntries(folder).Select(entry => Path.GetFileName(entry));
        return SourceFormClassifier.ExistingCatalogue(directory, names) is { } name ? directory + "/" + name : null;
    }

    /// <summary>Whether the path is the folder's catalogue. While the folder has none, any catalogue name may have been it.</summary>
    internal static bool IsOrWas(WorkspaceLayout layout, string directory, string path, StringComparison comparison)
        => Read(layout, directory) is { } catalogue
            ? path.Equals(catalogue, comparison)
            : SourceIdentity.IsRecognizedEntrypointPath(layout, path)
                || comparison == StringComparison.OrdinalIgnoreCase && SourceIdentity.IsRecognizedEntrypointPath(layout, path.ToLowerInvariant());
}
