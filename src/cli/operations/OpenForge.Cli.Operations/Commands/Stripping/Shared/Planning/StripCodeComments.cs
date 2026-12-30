using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

/// <summary>
/// Finds the comment links in code that lead to a document the plan moves or removes. The plan never edits code, so it
/// names them. The plain-docs Interface contract's flatten section defines the line.
/// </summary>
internal sealed class StripCodeComments(SourceCommentFileListRead? listCommentFiles)
{
    // Changed says whether the document at a canonical path moves or goes.
    internal async ValueTask<IReadOnlyList<(string Path, int Links)>> ReadAsync(
        CliWorkspace workspace, Func<string, bool> changed, IReadOnlySet<string>? files, CancellationToken token)
    {
        var outdated = new List<(string Path, int Links)>();
        var candidates = listCommentFiles is null ? null : await listCommentFiles(workspace.LexicalRoot, token).ConfigureAwait(false);
        foreach (var path in (candidates ?? []).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            if (SourceGeneratedDestinationResolver.IsMarkdown(path) || files?.Contains(path) == false
                || StripWorkspacePath.Read(workspace.LexicalRoot, path, directory: false) is not { Exists: true, Link: null })
            {
                continue;
            }

            var (links, _) = await SourceCommentSourceReader.ReadFileAsync(path, SourceLogicalPath.ToLexicalPath(workspace.LexicalRoot, path), token).ConfigureAwait(false);
            var count = links.Count(link => SourceLinkDestinationResolver.ReadLocalDestination(workspace.LexicalRoot, path, link.RawDestination, isComment: true)
                is { CanonicalPath: { } target } && changed(target));
            if (count > 0)
            {
                outdated.Add((path, count));
            }
        }

        return outdated;
    }
}
