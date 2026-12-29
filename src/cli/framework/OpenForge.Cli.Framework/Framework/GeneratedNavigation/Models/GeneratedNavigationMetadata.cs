using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;

namespace OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;

internal sealed record GeneratedNavigationMetadata
{
    internal GeneratedNavigationMetadata(
        SourceLogicalSource source,
        SourceAuthoredMetadataFacts facts)
    {
        Source = source;
        Facts = facts;
    }

    /// <summary>The facts of a page that can't be read. It keeps the row it has, and never stops its siblings.</summary>
    internal static GeneratedNavigationMetadata Unreadable(SourceLogicalSource source)
        => new(source, SourceAuthoredMetadataFacts.WithoutValues(SourceAuthoredMetadataState.Malformed));

    internal SourceLogicalSource Source { get; }

    internal SourceAuthoredMetadataFacts Facts { get; }
}
