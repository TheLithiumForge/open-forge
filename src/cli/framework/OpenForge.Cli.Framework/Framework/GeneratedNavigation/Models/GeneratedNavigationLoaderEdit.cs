namespace OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;

// A null row removes every authored declaration of this workspace path.
internal sealed record GeneratedNavigationLoaderEdit(string Path, string? Row)
{
    /// <summary>Earlier lists of the same folder. Their rows go when the new row comes.</summary>
    internal IReadOnlyCollection<string> FormerPaths { get; init; } = [];

    internal bool Covers(string? path) => path is not null && (path == Path || FormerPaths.Contains(path, StringComparer.Ordinal));
}
