using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

/// <summary>Which files list their folder, and which rows in them are Open Forge's own.</summary>
internal sealed record StripLists
{
    public required WorkspaceLayout Layout { get; init; }

    // The one entrypoint of each folder. Only the source catalogue knows whether a README is one.
    public required IReadOnlySet<string> Entrypoints { get; init; }

    // What each listed document says about itself, by path.
    public required IReadOnlyDictionary<string, string> Descriptions { get; init; }

    // The lists with a label that is otherwise only in the metadata of the page it leads to.
    public required IReadOnlySet<string> RepeatsMetadata { get; init; }

    // The exact Entries rows that are Open Forge's own, by catalogue path.
    public required ILookup<string, string> GeneratedRows { get; init; }

    internal bool IsEntrypoint(string path)
        => Entrypoints.Contains(path) || SourceFormClassifier.TryClassify(Layout, path, out var form) && SourceFormClassifier.IsEntrypoint(form);

    /// <summary>
    /// Whether the user's own file serves as its folder's list. Open Forge names the ones it creates after the folder, so
    /// a README or an index.md was there before.
    /// </summary>
    internal bool IsOwnFile(string path)
        => Entrypoints.Contains(path)
            && (IsReadme(path) || SourceFormClassifier.IsCompatibilityFileName(SourceLogicalPath.ReadFileName(path)));

    internal static bool IsReadme(string path) => SourceFormClassifier.IsReadme(SourceLogicalPath.ReadFileName(path));
}
