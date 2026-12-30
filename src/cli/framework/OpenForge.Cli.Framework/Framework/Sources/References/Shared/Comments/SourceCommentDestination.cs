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
    private const string PlainPunctuation = "/._-+@";

    internal static string Write(string sourcePath, string targetPath, string authored)
    {
        var fragmentAt = authored.IndexOf('#');
        var authoredPath = fragmentAt < 0 ? authored : authored[..fragmentAt];
        var fragment = fragmentAt < 0 ? string.Empty : authored[fragmentAt..];
        var closing = authoredPath.EndsWith('/') && !targetPath.EndsWith('/') ? "/" : string.Empty;
        var path = WritePath(sourcePath, targetPath, authoredPath);
        return $"{(path.All(IsPlain) ? path : SourceDestinationEncoder.EncodePath(path))}{closing}{fragment}";
    }

    // A comment can stand in any language, and a line that only looks like one can stand inside a quoted text. A path stays as
    // its author would type it only when none of its characters can end either of them.
    private static bool IsPlain(char character)
        => char.IsAscii(character) ? char.IsAsciiLetterOrDigit(character) || PlainPunctuation.Contains(character) : !char.IsWhiteSpace(character);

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
