using System.Collections.Immutable;

namespace OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

internal enum StripPlanAction
{
    Delete,
    Rewrite,
    Move,
    DeleteDirectory,
}

internal enum StripPlanReason
{
    Framework,
    Extension,
    RootHost,
    Scaffold,
    State,
    Strip,
    Flatten,
    EmptyFolder,
}

internal enum StripRewritePart
{
    Metadata,
    Frontmatter,
    Entrypoints,
    Links,
    Relink,
    ManagedSection,
}

/// <summary>One reviewed plan line. Paths are canonical workspace-relative paths.</summary>
internal sealed record StripPlanEntry
{
    public required StripPlanAction Action { get; init; }

    public required string Path { get; init; }

    public string? To { get; init; }

    public required StripPlanReason Reason { get; init; }

    public ImmutableArray<StripRewritePart> Parts { get; init; } = [];

    public string? Before { get; init; }

    public string? After { get; init; }

    // It isn't what Open Forge installed, and goes only because the request named it.
    public bool Named { get; init; }

    internal bool SameAs(StripPlanEntry other)
        => Action == other.Action && Path == other.Path && To == other.To && Reason == other.Reason
            && Parts.SequenceEqual(other.Parts) && Before == other.Before && After == other.After;
}
