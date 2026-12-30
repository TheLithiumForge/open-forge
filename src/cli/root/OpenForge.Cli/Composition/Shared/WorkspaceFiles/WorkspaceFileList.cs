using System.Text;
using OpenForge.Cli.Composition.Shared.Git;
using OpenForge.Cli.Composition.Shared.RouteInspectMatchingFiles;
using OpenForge.Cli.Core.Commands.Route.Inspect.Models.Result;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Composition.Shared.WorkspaceFiles;

/// <summary>
/// The one host helper that lists a workspace's files. Git's own list holds tracked files plus untracked files Git
/// does not ignore, and outside Git the workspace walk applies the .gitignore rules. Route inspect reads it through
/// its enumerator, and comment discovery and export read that enumerator's result. A command that only needs the files
/// with comment links lets Git find them. The shared GitOutput rules read Git's answer.
/// </summary>
internal static class WorkspaceFileList
{
    // Comment discovery: Git's list, or the ignore-aware workspace walk outside Git, through route inspect's enumerator.
    internal static async ValueTask<IReadOnlyList<string>?> ReadAsync(string workspaceRoot, CancellationToken cancellationToken)
    {
        var files = await new RouteInspectGitFileEnumerator().EnumerateAsync(workspaceRoot, cancellationToken).ConfigureAwait(false);
        return files.Failure is null ? files.Paths : null;
    }

    // Move, remove, uninstall and export: only the files that can hold a comment link. Git finds the marked tracked files
    // much faster than opening every file here would. It reads them as text whatever their attributes say, and an ignore
    // rule doesn't hide a tracked file. Any untracked file can hold one, and so can every file when Git has no answer.
    internal static ValueTask<IReadOnlyList<string>?> ReadMarkedAsync(string workspaceRoot, CancellationToken cancellationToken)
        => ReadMarkedAsync(new GitProcessRunner("git"), workspaceRoot, cancellationToken);

    internal static async ValueTask<IReadOnlyList<string>?> ReadMarkedAsync(GitProcessRunner git, string workspaceRoot, CancellationToken cancellationToken)
    {
        string[] markers = [.. SourceCommentLinkReader.Markers.SelectMany(marker => new[] { "-e", marker })];
        // Without a match git grep exits with 1.
        var tracked = await RunAsync(lastSuccess: 1,
            ["-c", "grep.fullName=false", "grep", "--no-recurse-submodules", "--no-color", "-a", "-l", "-z", "-F", .. markers, "--", "."]).ConfigureAwait(false);
        var untracked = tracked is null ? null
            : await RunAsync(lastSuccess: 0, ["ls-files", "--others", "--exclude-standard", "-z", "--", "."]).ConfigureAwait(false);
        return untracked is null ? await ReadAsync(workspaceRoot, cancellationToken).ConfigureAwait(false) : [.. tracked!, .. untracked];

        async Task<IReadOnlyList<string>?> RunAsync(int lastSuccess, string[] arguments)
        {
            try
            {
                var run = await new GitInvocationDeadline().RunAsync(token => git.RunAsync(workspaceRoot, arguments, token), cancellationToken).ConfigureAwait(false);
                return run is { } files && files.ExitCode >= 0 && files.ExitCode <= lastSuccess && string.IsNullOrWhiteSpace(files.Error)
                    ? GitOutput.ReadNulEntries(files.Output) : null;
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested
                && exception is OperationCanceledException or DecoderFallbackException or IOException or UnauthorizedAccessException)
            {
                return null;
            }
        }
    }

    // Export: the same list, except that a Git work tree needs Git's own list. The walk misses Git's exclude files, so
    // when Git metadata is at or above the root and Git cannot list the files, export has no list. Git also lists a
    // nested repository as one folder, so the walk adds the ones it passed over.
    internal static ValueTask<IReadOnlyList<string>?> ReadForExportAsync(string workspaceRoot, CancellationToken cancellationToken)
        => ReadForExportAsync(new RouteInspectGitFileEnumerator(), workspaceRoot, cancellationToken);

    internal static async ValueTask<IReadOnlyList<string>?> ReadForExportAsync(
        RouteInspectGitFileEnumerator enumerator, string workspaceRoot, CancellationToken cancellationToken)
    {
        var files = await enumerator.EnumerateAsync(workspaceRoot, cancellationToken).ConfigureAwait(false);
        if (files.Failure is not null || (files.Scope == RouteInspectMatchingFilesScope.WorkspaceFiles && HasGitMetadata(workspaceRoot)))
        {
            return null;
        }

        return [.. files.Paths, .. files.NestedRepositories];
    }

    private static bool HasGitMetadata(string workspaceRoot)
    {
        for (var directory = new DirectoryInfo(workspaceRoot); directory is not null; directory = directory.Parent)
        {
            if (Path.Exists(Path.Combine(directory.FullName, WorkspaceLayoutNames.GitMetadataDirectoryName)))
            {
                return true;
            }
        }

        return false;
    }

    // Null unless Git listed cleanly. checkpoint runs once per listed path so a caller can enforce its deadline.
    internal static async ValueTask<IReadOnlyList<string>?> ListAsync(
        GitProcessRunner git, string root, Action checkpoint, CancellationToken cancellationToken)
    {
        var inventory = await git.RunAsync(root,
            ["ls-files", "--cached", "--others", "--exclude-standard", "-z", "--", "."], cancellationToken).ConfigureAwait(false);
        if (inventory is not { ExitCode: 0 } files || GitOutput.IsUntrusted(files) || GitOutput.ReadNulEntries(files.Output) is not { } entries)
        {
            return null;
        }

        var paths = new List<string>();
        foreach (var entry in entries)
        {
            checkpoint();
            paths.Add(entry);
        }

        return paths;
    }
}
