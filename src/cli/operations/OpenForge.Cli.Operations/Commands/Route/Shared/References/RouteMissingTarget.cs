using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;

namespace OpenForge.Cli.Core.Commands.Route.Shared.References;

/// <summary>
/// Shows that a broken link names a definite place. Every folder that exists on the way there is an ordinary one, so no
/// link or alias leads into the files a command moves or removes.
/// </summary>
internal static class RouteMissingTarget
{
    internal static bool HasOrdinaryAncestry(
        string physicalRoot,
        string targetPath,
        CancellationToken cancellationToken)
    {
        if (!IsCanonicalWorkspacePath(targetPath))
        {
            return false;
        }

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            var current = physicalRoot;
            if (!IsOrdinaryDirectory(LinkTargetReader.Read(current)))
            {
                return false;
            }

            foreach (var segment in targetPath.Split('/', StringSplitOptions.None))
            {
                cancellationToken.ThrowIfCancellationRequested();
                current = Path.Combine(current, segment);
                var component = LinkTargetReader.Read(current);
                if (component.State == PathComponentState.Missing)
                {
                    return true;
                }

                if (!IsOrdinaryDirectory(component))
                {
                    return false;
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return false;
        }

        return false;
    }

    private static bool IsCanonicalWorkspacePath(string path)
        => !string.IsNullOrEmpty(path)
            && path != "."
            && path.Split('/', StringSplitOptions.None)
                .All(SourceLogicalPath.IsCanonicalSegment);

    private static bool IsOrdinaryDirectory(PathComponent component)
        => component.State == PathComponentState.Ordinary
            && component.Attributes is { } attributes
            && (attributes & FileAttributes.Directory) != 0
            && (attributes & (FileAttributes.ReparsePoint | FileAttributes.Device)) == 0;
}
