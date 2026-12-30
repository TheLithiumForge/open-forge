using OpenForge.Cli.Core.Framework.Sources.Shared.Destinations;

namespace OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;

/// <summary>
/// Writes the new path of a comment link in the form its author chose: from the repository root, or with ./ or ../ from
/// the file that holds it. The fragment and a folder's closing slash stay as they are.
/// </summary>
internal static class SourceCommentDestination
{
    private const string CurrentPrefix = "./";
    private const string ParentPrefix = "../";

    internal static string Write(string sourcePath, string targetPath, string authored)
    {
        var fragmentAt = authored.IndexOf('#');
        var authoredPath = fragmentAt < 0 ? authored : authored[..fragmentAt];
        var fragment = fragmentAt < 0 ? string.Empty : authored[fragmentAt..];
        var closing = authoredPath.EndsWith('/') && !targetPath.EndsWith('/') ? "/" : string.Empty;
        // A line in a text that only looks like a comment can stand between apostrophes, such as in SQL. One more would end that text.
        var path = SourceDestinationEncoder.EncodeWhenNeeded(WritePath(sourcePath, targetPath, authoredPath)).Replace("'", "%27", StringComparison.Ordinal);
        return $"{path}{closing}{fragment}";
    }

    private static string WritePath(string sourcePath, string targetPath, string authoredPath)
    {
        if (!authoredPath.StartsWith(CurrentPrefix, StringComparison.Ordinal) && !authoredPath.StartsWith(ParentPrefix, StringComparison.Ordinal))
        {
            return targetPath;
        }

        var folder = Path.GetDirectoryName(sourcePath.Replace('/', Path.DirectorySeparatorChar)) ?? string.Empty;
        var relative = Path.GetRelativePath(folder.Length == 0 ? "." : folder, targetPath.Replace('/', Path.DirectorySeparatorChar))
            .Replace(Path.DirectorySeparatorChar, '/');
        return relative.StartsWith(ParentPrefix, StringComparison.Ordinal) ? relative : CurrentPrefix + relative;
    }
}
