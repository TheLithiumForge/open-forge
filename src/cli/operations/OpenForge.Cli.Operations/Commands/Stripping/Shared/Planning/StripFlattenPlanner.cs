using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

internal sealed record StripFlattenPlan(ImmutableDictionary<string, string> Moves, ImmutableArray<StripCollision> Collisions);

/// <summary>
/// Moves documents below the flatten folder's subfolders into the folder itself.
/// Entrypoints and native Skill files stay. Names compare without regard to case.
/// </summary>
internal static class StripFlattenPlanner
{
    // The documents are the ones that stay after the selection and the entrypoints part.
    internal static StripFlattenPlan Plan(StripLists lists, string folder, IEnumerable<string> documents, IReadOnlySet<string>? files)
    {
        var moves = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var document in documents)
        {
            if (Target(lists, folder, document) is { } target)
            {
                moves.Add(document, target);
            }
        }

        // A file the plan removes still occupies its name, because one plan cannot both create and delete a path.
        // An export has only the files it copies in the way.
        var occupied = ReadDirectFiles(lists.Layout, folder)
            .Where(path => !moves.ContainsKey(path) && (files is null || files.Contains(path)))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var collisions = moves
            .GroupBy(move => move.Value, StringComparer.OrdinalIgnoreCase)
            .Where(group => group.Count() > 1 || occupied.Contains(group.Key))
            .Select(group => new StripCollision(
                occupied.FirstOrDefault(path => string.Equals(path, group.Key, StringComparison.OrdinalIgnoreCase)) ?? group.Select(move => move.Value).Min(StringComparer.Ordinal)!,
                [.. group.Select(move => move.Key).Order(StringComparer.Ordinal)],
                occupied.Contains(group.Key)))
            .OrderBy(collision => collision.Path, StringComparer.Ordinal)
            .ToImmutableArray();
        return new StripFlattenPlan(moves.ToImmutableDictionary(PhysicalIdentityTracker.PathComparer), collisions);
    }

    // Where flatten puts the document. Null when it stays where it is.
    internal static string? Target(StripLists lists, string folder, string document)
    {
        var name = document.LastIndexOf('/') + 1;
        return document.StartsWith(folder + "/", StringComparison.Ordinal) && name > folder.Length + 1 && !StaysInPlace(lists, document)
            ? $"{folder}/{document[name..]}" : null;
    }

    private static bool StaysInPlace(StripLists lists, string document)
        => lists.IsEntrypoint(document) || SourceFormClassifier.Matches(lists.Layout, document, SourceDocumentForm.Skill);

    private static IEnumerable<string> ReadDirectFiles(WorkspaceLayout layout, string folder)
    {
        var directory = new DirectoryInfo(SourceLogicalPath.ToLexicalPath(layout.Workspace.LexicalRoot, folder));
        return directory.Exists
            ? directory.EnumerateFileSystemInfos().Where(entry => entry is not DirectoryInfo).Select(entry => $"{folder}/{entry.Name}")
            : [];
    }
}
