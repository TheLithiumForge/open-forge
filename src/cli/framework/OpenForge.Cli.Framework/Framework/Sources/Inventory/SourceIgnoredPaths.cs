using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Framework.Filesystem.GitIgnore;
using OpenForge.Cli.Core.Framework.Filesystem.GitIgnore.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Framework.Sources.Inventory;

/// <summary>
/// What a registered outside folder leaves out: the paths below it that the workspace's <c>.gitignore</c> files name.
/// Registering a folder that is itself ignored still includes its pages, because a person chose it.
/// </summary>
internal sealed class SourceIgnoredPaths
{
    internal const string DependencyFolder = "node_modules";

    /// <summary>Whether the folder is a Git repository of its own. A submodule has a <c>.git</c> file instead of a folder.</summary>
    internal static bool IsRepository(string physicalFolder) => Path.Exists(Path.Combine(physicalFolder, WorkspaceLayoutNames.GitMetadataDirectoryName));

    private readonly ImmutableArray<GitIgnoreRule> _rules;

    private SourceIgnoredPaths(ImmutableArray<GitIgnoreRule> rules) => _rules = rules;

    /// <summary>The rules above a registered folder. The context folder has none, because Open Forge maintains all of it.</summary>
    internal static SourceIgnoredPaths? ForRoot(WorkspaceLayout layout, string logicalRoot, CancellationToken cancellationToken)
    {
        if (layout.OutsideRoutes.All(route => route.DirectoryPath != logicalRoot)) return null;
        var ignored = new SourceIgnoredPaths([]).Enter(layout.Workspace.PhysicalRoot, string.Empty, cancellationToken);
        var segments = logicalRoot.Split('/');
        for (var depth = 1; depth < segments.Length; depth++)
        {
            var folder = string.Join('/', segments[..depth]);
            ignored = ignored.Enter(SourceLogicalPath.ToLexicalPath(layout.Workspace.PhysicalRoot, folder), folder, cancellationToken);
        }

        return ignored;
    }

    internal SourceIgnoredPaths Enter(string physicalFolder, string canonicalFolder, CancellationToken cancellationToken)
    {
        try
        {
            var rules = GitIgnoreRules.ReadFolder(physicalFolder, canonicalFolder, cancellationToken).Rules;
            return rules.IsEmpty ? this : new(_rules.AddRange(rules));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or DecoderFallbackException)
        {
            // An unreadable ignore file leaves nothing out.
            return this;
        }
    }

    internal bool Contains(string canonicalPath, string physicalPath)
        => !_rules.IsEmpty && !GitIgnoreRules.IsIncluded(_rules, canonicalPath, Directory.Exists(physicalPath));
}
