using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Settings.Models.Document;

namespace OpenForge.Cli.Core.Framework.Settings.Models.Observation;

internal enum WorkspaceSettingsReadState
{
    /// <summary>No settings file. The defaults apply and nothing is wrong.</summary>
    Absent,

    /// <summary>The file was read and understood.</summary>
    Complete,

    /// <summary>The file exists but could not be understood. <see cref="WorkspaceSettingsRead.Cause"/> says why.</summary>
    Invalid,

    /// <summary>The file exists but could not be read at all.</summary>
    Unavailable,
}

/// <summary>
/// One reading of the authored settings. <see cref="Document"/> is never null:
/// an absent, invalid, or unreadable file yields the defaults, so a consumer
/// always has settings to inspect and reports the state separately. A consumer
/// that requires removal intent must block on invalid or unavailable settings;
/// other consumers choose their own policy.
/// </summary>
internal sealed record WorkspaceSettingsRead(
    WorkspaceSettingsReadState State,
    WorkspaceSettingsDocument Document,
    string LogicalPath,
    string? Cause)
{
    internal FileStateSnapshot? Snapshot { get; init; }

    /// <summary>
    /// This read for a command that rewrites the file. A rewrite keeps one value of each name, so a file with a repeated
    /// name counts as invalid here. Commands that only read go on with the last value.
    /// </summary>
    internal WorkspaceSettingsRead ForEdit()
        => Document.RepeatedNames is [var name, ..]
            ? this with { State = WorkspaceSettingsReadState.Invalid, Cause = WorkspaceSettingsDefinitions.RepeatedCause(name) }
            : this;

    internal bool MatchesObservation(WorkspaceSettingsRead current)
        => State == current.State
            && Document.DeclaredFrontmatter == current.Document.DeclaredFrontmatter
            && Document.Frontmatter == current.Document.Frontmatter
            && Document.AllowInstallPaths.SequenceEqual(current.Document.AllowInstallPaths, StringComparer.Ordinal)
            && Document.HasIgnoreLinksFrom == current.Document.HasIgnoreLinksFrom
            && Document.IgnoreLinksFrom.SequenceEqual(current.Document.IgnoreLinksFrom, StringComparer.Ordinal)
            && Document.IgnoreLinksTo.SequenceEqual(current.Document.IgnoreLinksTo, StringComparer.Ordinal)
            && Document.RemovedCategories.SequenceEqual(current.Document.RemovedCategories, StringComparer.Ordinal)
            && Document.RemovedFiles.SequenceEqual(current.Document.RemovedFiles, StringComparer.Ordinal)
            && Document.RemovedDirectories.SequenceEqual(current.Document.RemovedDirectories, StringComparer.Ordinal)
            && Document.RemovedExtensions.SequenceEqual(current.Document.RemovedExtensions, StringComparer.Ordinal)
            && Document.RemovedLibraries.SequenceEqual(current.Document.RemovedLibraries, StringComparer.Ordinal)
            && Document.SchemaVersion == current.Document.SchemaVersion
            && MatchesSnapshot(current);

    private bool MatchesSnapshot(WorkspaceSettingsRead current)
    {
        if (Snapshot is not { } expected)
        {
            return current.Snapshot is null;
        }
        return current.Snapshot is { } actual
            && expected.Expectation == actual.Expectation
            && expected.Bytes.AsSpan().SequenceEqual(actual.Bytes.AsSpan());
    }

    internal static WorkspaceSettingsRead Absent(string logicalPath)
        => new(WorkspaceSettingsReadState.Absent, WorkspaceSettingsDocument.Empty, logicalPath, Cause: null)
        {
            Snapshot = FileStateSnapshot.Missing(logicalPath),
        };
}
