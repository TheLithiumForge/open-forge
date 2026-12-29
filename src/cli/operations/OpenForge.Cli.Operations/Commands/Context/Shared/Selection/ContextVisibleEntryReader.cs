using OpenForge.Cli.Core.Commands.Context.Models.Operation;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;

namespace OpenForge.Cli.Core.Commands.Context.Shared.Selection;

/// <summary>
/// Reads the Entries rows of one catalogue as direct children of the Context graph. Closure selection and on-demand matching
/// share this reading, so both agree on which child a row names and which loading tags take effect.
/// </summary>
internal static class ContextVisibleEntryReader
{
    internal static IReadOnlyList<ContextVisibleEntry> Read(ContextGraph graph, ContextGraphSource parent)
    {
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(parent);
        if (parent.GeneratedEntries.State != SourceGeneratedEntriesState.Complete)
        {
            return [];
        }

        var entries = new List<ContextVisibleEntry>();
        foreach (var generated in parent.GeneratedEntries.Entries)
        {
            var targetPath = SourceGeneratedDestinationResolver.ResolveLinked(
                graph.Catalogue.Layout, parent.CanonicalPath, parent.IsLoader, generated.Destination) ?? SourceGeneratedDestinationResolver.Resolve(
                graph.Catalogue.Layout,
                parent.CanonicalPath,
                parent.IsLoader,
                generated.Destination);
            var target = targetPath is null ? null : graph.FindByPath(targetPath);
            if (target is null || !IsDirectChild(graph, parent, target))
            {
                continue;
            }

            var loadNow = generated.HasTag(SourceLoadingClosureResolver.LoadNowTag);
            var keepInMind = generated.HasTag(SourceLoadingClosureResolver.KeepInMindTag);
            var metadataUnavailable = false;
            if (!parent.IsLoader && !target.IsLinked && (loadNow || keepInMind))
            {
                if (target.Metadata.State != SourceAuthoredMetadataState.Complete)
                {
                    metadataUnavailable = true;
                    loadNow = false;
                    keepInMind = false;
                }
                else
                {
                    loadNow &= target.Metadata.Tags.Contains(SourceLoadingClosureResolver.LoadNowTag, StringComparer.Ordinal);
                    keepInMind &= target.Metadata.Tags.Contains(SourceLoadingClosureResolver.KeepInMindTag, StringComparer.Ordinal);
                }
            }

            entries.Add(new ContextVisibleEntry
            {
                Entry = generated,
                Target = target,
                LoadNow = loadNow,
                KeepInMind = keepInMind,
                MetadataUnavailable = metadataUnavailable,
            });
        }

        return entries;
    }

    private static bool IsDirectChild(ContextGraph graph, ContextGraphSource parent, ContextGraphSource target)
    {
        if (target.IsLinked)
        {
            return target.LinkedParentPath == parent.CanonicalPath;
        }

        if (parent.IsLoader)
        {
            return graph.RouteFacts.Topology.LoaderRootPaths.Contains(target.CanonicalPath, StringComparer.Ordinal);
        }

        var node = graph.RouteFacts.Topology.FindByPath(parent.CanonicalPath);
        return node is not null && node.ChildPaths.Contains(target.CanonicalPath, StringComparer.Ordinal);
    }
}
