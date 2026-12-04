using OpenForge.Cli.Core.Framework.Sources.Models.Loading;

namespace OpenForge.Cli.Core.Commands.Context.Models.Operation;

/// <summary>
/// One Entries row of a catalogue that resolves to a direct child in the Context graph, with the loading tags that take effect.
/// </summary>
internal sealed record ContextVisibleEntry
{
    public required SourceGeneratedEntry Entry { get; init; }

    public required ContextGraphSource Target { get; init; }

    public required bool LoadNow { get; init; }

    public required bool KeepInMind { get; init; }

    /// <summary>
    /// True when the row asks for a loading tag but the child's own metadata cannot confirm it.
    /// </summary>
    public required bool MetadataUnavailable { get; init; }

    internal bool HasLoadingTag => LoadNow || KeepInMind;
}
