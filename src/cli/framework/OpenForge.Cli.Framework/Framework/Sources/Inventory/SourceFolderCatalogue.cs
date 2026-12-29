using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Framework.Sources.Inventory;

internal static class SourceFolderCatalogue
{
    /// <summary>
    /// The name of the folder's catalogue among its entries on disk. An `index.md` or a README that is a link stays a page,
    /// because the file behind it belongs to another place.
    /// </summary>
    internal static string? Choose(string directory, IEnumerable<string> entries)
        => SourceFormClassifier.ExistingCatalogue(directory, entries.Where(entry => !IsLinkedName(entry)).Select(entry => Path.GetFileName(entry)));

    private static bool IsLinkedName(string entry)
        => Path.GetFileName(entry) is { } name && (SourceFormClassifier.IsReadme(name) || SourceFormClassifier.IsCompatibilityFileName(name))
            && LinkTargetReader.Read(entry).State == PathComponentState.Link;

    /// <summary>The current sources as they are beside the added ones. A README is a page again once its folder gets a stronger catalogue.</summary>
    internal static IEnumerable<SourceLogicalSource> Beside(WorkspaceLayout layout, IEnumerable<SourceLogicalSource> added, IEnumerable<SourceLogicalSource> current)
    {
        var folders = added.Where(source => SourceFormClassifier.IsEntrypoint(source.Base.Form))
            .Select(source => SourceLogicalPath.ReadParent(source.Base.CanonicalPath)).ToHashSet(StringComparer.Ordinal);
        return current.Select(source => source.Base.Form != SourceDocumentForm.ReadmeEntrypoint
            || !folders.Contains(SourceLogicalPath.ReadParent(source.Base.CanonicalPath)) ? source
            : new SourceLogicalSource(
                new SourceLogicalIdentity(SourceIdentity.DeriveId(layout, source.Base.CanonicalPath)
                    ?? throw new InvalidOperationException("A README keeps its place as a page."), source.Base.CanonicalPath),
                new SourceLayer(source.Base.CanonicalPath, source.Base.PhysicalPath, SourceDocumentForm.Markdown, SourceLayerKind.Base),
                source.Overwrite));
    }

    /// <summary>The file on disk that is the folder's catalogue. Another catalogue name beside it is an ordinary page.</summary>
    internal static string? Read(WorkspaceLayout layout, string directory)
    {
        var folder = SourceLogicalPath.ToLexicalPath(layout.Workspace.PhysicalRoot, directory);
        if (!Directory.Exists(folder)) return null;
        return Choose(directory, Directory.EnumerateFileSystemEntries(folder)) is { } name ? directory + "/" + name : null;
    }

    /// <summary>Whether the path is the folder's catalogue. While the folder has none, any catalogue name may have been it.</summary>
    internal static bool IsOrWas(WorkspaceLayout layout, string directory, string path, StringComparison comparison)
        => Read(layout, directory) is { } catalogue
            ? path.Equals(catalogue, comparison)
            : SourceIdentity.IsRecognizedEntrypointPath(layout, path)
                || comparison == StringComparison.OrdinalIgnoreCase && SourceIdentity.IsRecognizedEntrypointPath(layout, path.ToLowerInvariant());
}
