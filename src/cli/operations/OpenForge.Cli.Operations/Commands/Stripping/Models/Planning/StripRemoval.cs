using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;

namespace OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

/// <summary>A whole-file deletion or exact replacement chosen before strip plans its edits.</summary>
internal sealed record StripRemoval
{
    public required string Path { get; init; }

    public required StripPlanReason Reason { get; init; }

    public required FileStateSnapshot Before { get; init; }

    // Null deletes the file. Otherwise the host keeps these exact bytes.
    public ImmutableArray<byte>? After { get; init; }

    // It isn't what Open Forge installed, and goes only because the request named it.
    public bool Named { get; init; }
}

/// <summary>The Entries section that goes from a list that is the user's own file. The rest of the file stays.</summary>
internal sealed record StripListRemoval(StripTextEdit Section)
{
    // It holds more than Open Forge's rows, and goes only because the request named the file.
    public bool Named { get; init; }
}

/// <summary>A line in the loader for a document or folder that the user included.</summary>
internal sealed record StripIncludedLine(string Description, string Path);

internal sealed record StripRemovalSet
{
    public ImmutableArray<StripRemoval> Removals { get; init; } = [];

    // By document path. These edits join the ones the parts plan for the same document.
    public IReadOnlyDictionary<string, StripListRemoval> Lists { get; init; } = ImmutableDictionary<string, StripListRemoval>.Empty;

    public ImmutableArray<StripKeptFile> Kept { get; init; } = [];

    public ImmutableArray<StripFinding> Findings { get; init; } = [];

    public ImmutableArray<string> Linked { get; init; } = [];

    // Managed files that are already gone. An earlier run or the user may have left their folders empty.
    public ImmutableArray<string> Missing { get; init; } = [];

    // Uninstall sets this while ownership records exist, so the plan ends by removing the runtime folder.
    public bool RemovesRuntimeFolder { get; init; }

    // A blocking finding stops planning before strip plans any edit.
    public StripFinding? Stop { get; init; }
}
