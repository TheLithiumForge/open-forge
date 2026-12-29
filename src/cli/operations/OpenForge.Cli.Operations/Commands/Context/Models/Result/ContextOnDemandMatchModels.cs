namespace OpenForge.Cli.Core.Commands.Context.Models.Result;

/// <summary>
/// A source whose complete applyTo chain matches a supplied working path but which Context did not load. It is a pointer,
/// never a loaded body.
/// </summary>
internal sealed record ContextOnDemandMatch
{
    public required string Path { get; init; }

    public required string? Id { get; init; }

    /// <summary>
    /// The source reference that selects this source in a later Context request: its ID, or its exact path.
    /// </summary>
    public required string Reference { get; init; }

    public required string? Description { get; init; }

    public required IReadOnlyList<string> MatchingPaths { get; init; }

    /// <summary>
    /// The loaded catalogue whose Entries list this source, or null when no loaded source lists it.
    /// </summary>
    public required string? ExposedBy { get; init; }

    public required IReadOnlyList<string> Tags { get; init; }

    public required IReadOnlyList<ContextApplicabilityCondition> Conditions { get; init; }
}
