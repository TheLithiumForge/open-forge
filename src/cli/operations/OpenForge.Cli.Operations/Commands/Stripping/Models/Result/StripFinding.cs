using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Shared.Models.Mutation;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

namespace OpenForge.Cli.Core.Commands.Stripping.Models.Result;

internal enum StripFindingCode
{
    InvalidInput,
    WorkspaceUnavailable,
    DocumentUnsupported,
    FrontmatterKept,
    EntrypointKept,
    LinksWithoutTarget,
    CommentsOutdated,
    TagsKept,
    FlattenCollision,
    LinkedFileSkipped,
    NestedRepositorySkipped,
    IgnoredKept,
    IncludedLines,
    LastDescriptions,
    TargetChanged,
    TargetChangedDuringApply,
    WorkspaceLockUnavailable,
    ConfirmationRequired,
    PermissionDeclined,
    RecoveryUnavailable,
    WriteFailed,
    RecoveryArtifactRetained,
    Interrupted,
    OwnershipUnavailable,
    RecordMissing,
    LibraryAttached,
    TargetUnavailable,
    EditedKept,
    FolderKept,
    RuntimeRetained,
    IgnoreRulesKept,
    ToolLinesKept,
}

internal enum StripFindingSeverity
{
    Error,
    Warning,
    Info,
}

internal sealed record StripFinding
{
    public required StripFindingCode Code { get; init; }

    public required StripFindingSeverity Severity { get; init; }

    public required string Message { get; init; }

    public string? Path { get; init; }

    // A Library ID when the finding names one instead of a path.
    public string? Identifier { get; init; }

    public WorkspaceLockFailureInfo? LockFailure { get; init; }

    // Every line of the user's that goes with the loader, so the report can show all of them.
    public ImmutableArray<StripIncludedLine> IncludedLines { get; init; } = [];
}

/// <summary>A line in the loader for a document or folder that the user included, exactly as it is there.</summary>
internal sealed record StripIncludedLine(string Path, string Line);

// Why an item stays that uninstall would otherwise remove.
internal enum StripKeptReason
{
    Differs,
    OwnEntries,
    NotCompared,
    UnclearSection,
    Unconfirmed,
    Unreadable,
    NotDeleted,
    RecoveryData,
    Link,
}

internal sealed record StripKeptFile(string Path, StripKeptReason Reason)
{
    // What Open Forge installed the item as. Null for an item its installation record doesn't name.
    public StripPlanReason? Source { get; init; }

    public string? Extension { get; init; }

    // The user's own file, such as a README. Only the list in it is at stake.
    public bool IsOwnFile { get; init; }

    internal string Because => StripResultFactory.KeptBecause(this);
}

// KeepsFile marks a destination that a file already in the flatten folder occupies, whether it stays or the plan removes it.
internal sealed record StripCollision(string Path, ImmutableArray<string> Sources, bool KeepsFile = false)
{
    internal int Count => Sources.Length + (KeepsFile ? 1 : 0);
}

internal enum StripRecoveryState
{
    NotRequired,
    Removed,
    Retained,
    Unknown,
}
