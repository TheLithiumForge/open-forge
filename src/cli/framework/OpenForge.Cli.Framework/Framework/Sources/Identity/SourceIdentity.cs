using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;

namespace OpenForge.Cli.Core.Framework.Sources.Identity;

internal static class SourceIdentity
{

    internal static string? DeriveId(WorkspaceLayout layout, string? canonicalPath, SourceDocumentForm? observedForm = null)
    {
        if (SourceLogicalPath.IsOutsideSource(layout, canonicalPath))
        {
            var basePath = SourceOverwritePath.HasSuffix(canonicalPath)
                ? SourceOverwritePath.ReadBasePath(canonicalPath)
                : canonicalPath;
            return SourceWorkspaceRelativePath.LiteralReferencePrefix + basePath;
        }
        return DeriveId(new SourceContentRoots(layout), canonicalPath, observedForm);
    }

    internal static string? DeriveId(SourceContentRoots roots, string? canonicalPath, SourceDocumentForm? observedForm = null)
    {
        if (!SourceLogicalPath.IsPrimarySource(roots, canonicalPath))
        {
            return null;
        }

        var sourcePath = SourceLogicalPath.ReadSourceCoordinate(roots, canonicalPath);
        var segments = sourcePath.Split('/', StringSplitOptions.None);
        var fileName = segments[^1];
        var directorySegments = segments[..^1];

        SourceFormClassifier.TryClassify(roots, canonicalPath, out var form);
        form = observedForm ?? form;
        if (form == SourceDocumentForm.OverwriteCompanion)
        {
            fileName = SourceOverwritePath.ReadBasePath(fileName);
            var canonicalBasePath = SourceOverwritePath.ReadBasePath(canonicalPath);
            if (!SourceFormClassifier.TryClassify(roots, canonicalBasePath, out form))
            {
                return null;
            }
        }

        if (form == SourceDocumentForm.Skill || SourceFormClassifier.IsEntrypoint(form))
        {
            return string.Join('/', directorySegments);
        }

        if (fileName.EndsWith(SourceFormClassifier.MarkdownExtension, StringComparison.OrdinalIgnoreCase))
        {
            fileName = fileName[..^SourceFormClassifier.MarkdownExtension.Length];
        }

        return fileName.Length == 0
            ? null
            : string.Join('/', directorySegments.Append(fileName));
    }

    /// <summary>The ID that a moved source gets. A README that was its folder's catalogue stays the catalogue.</summary>
    internal static string? DeriveMovedId(WorkspaceLayout layout, string? sourceId, string sourcePath, string destinationPath)
        => DeriveId(layout, destinationPath, SourceFormClassifier.IsReadme(SourceLogicalPath.ReadFileName(sourcePath))
            && sourceId == DeriveId(layout, sourcePath, SourceDocumentForm.ReadmeEntrypoint) ? SourceDocumentForm.ReadmeEntrypoint : null);

    internal static bool IsValidId(string? id)
    {
        if (id is null || id.StartsWith(SourceLogicalPath.AgentsRoot + "/", StringComparison.Ordinal) || id.Length == 0)
        {
            return false;
        }

        return id.Split('/', StringSplitOptions.None).All(SourceLogicalPath.IsCanonicalSegment);
    }

    /// <summary>Whether the file's name is one that a folder's catalogue can have. The source catalogue knows which file it is.</summary>
    internal static bool IsRecognizedEntrypointPath(WorkspaceLayout layout, string canonicalPath)
        => SourceFormClassifier.TryClassify(layout, canonicalPath, out var form) && CanBeEntrypoint(layout.MainRoot, canonicalPath, form);

    internal static bool IsRecognizedEntrypointPath(SourceContentRoots roots, string canonicalPath)
        => SourceFormClassifier.TryClassify(roots, canonicalPath, out var form) && CanBeEntrypoint(roots.MainRoot, canonicalPath, form);

    private static bool CanBeEntrypoint(string mainRoot, string canonicalPath, SourceDocumentForm form)
        => SourceFormClassifier.IsEntrypoint(form)
            || SourceFormClassifier.IsReadme(SourceLogicalPath.ReadFileName(canonicalPath)) && SourceLogicalPath.ReadParent(canonicalPath) != mainRoot;
}
