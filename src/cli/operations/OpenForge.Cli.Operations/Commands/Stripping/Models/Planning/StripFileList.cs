namespace OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

/// <summary>
/// The project's files as canonical workspace-relative paths: Git's list, tracked plus untracked and not ignored,
/// or the .gitignore-aware walk outside Git. Null when the files cannot be listed.
/// </summary>
internal delegate ValueTask<IReadOnlyList<string>?> StripFileList(string root, CancellationToken token);
