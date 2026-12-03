using OpenForge.Cli.Core.Commands.Context.Models.Operation;
using OpenForge.Cli.Core.Commands.Context.Models.Request;
using OpenForge.Cli.Core.Commands.Context.Models.Result;
using OpenForge.Cli.Core.Commands.Context.Models.Selection;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Sources.Shared.Applicability.Models;

namespace OpenForge.Cli.Core.Commands.Context.Shared.Selection;

/// <summary>
/// Lists sources whose complete applyTo chain matches a supplied working path but that the combined Context closure did not
/// load. They are pointers for the reader to open on demand, never loaded bodies. The on-demand matches Decision under
/// <c>.agents/memory/crystallized/decisions/framework/</c> records why.
/// </summary>
internal sealed class ContextOnDemandMatchCollector
{
    private readonly ContextGraph _graph;
    private readonly IReadOnlyList<string> _workingPaths;
    private readonly ContextOnDemandMatchScope _scope;
    private readonly IReadOnlyList<ContextSelectedGraphSource> _loaded;
    private readonly HashSet<string> _loadedPaths;
    private readonly HashSet<string> _expanded = new(StringComparer.Ordinal);
    private readonly HashSet<string> _considered = new(StringComparer.Ordinal);
    private readonly List<ContextOnDemandMatch> _matches = [];

    private ContextOnDemandMatchCollector(
        ContextRequest request,
        ContextGraph graph,
        IReadOnlyList<ContextSelectedGraphSource> loaded)
    {
        _graph = graph;
        _workingPaths = request.WorkingPaths;
        _scope = request.OnDemandMatches;
        _loaded = loaded;
        _loadedPaths = loaded.Select(source => source.Source.CanonicalPath).ToHashSet(StringComparer.Ordinal);
    }

    /// <summary>
    /// Collects matches in route traversal order: Entries rows in order, with a catalogue's rows right after the row that
    /// lists it. Returns no matches when no working path was supplied.
    /// </summary>
    internal static IReadOnlyList<ContextOnDemandMatch> Collect(
        ContextRequest request,
        ContextGraph graph,
        IReadOnlyList<ContextSelectedGraphSource> loaded)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(graph);
        ArgumentNullException.ThrowIfNull(loaded);
        if (!request.WorkingPathsSupplied || request.WorkingPaths.Count == 0)
        {
            return [];
        }

        return new ContextOnDemandMatchCollector(request, graph, loaded).Collect();
    }

    private IReadOnlyList<ContextOnDemandMatch> Collect()
    {
        if (_scope == ContextOnDemandMatchScope.Workspace
            && _graph.Sources.FirstOrDefault(source => source.IsLoader) is { } loader)
        {
            Walk(loader);
        }

        // The closure lists the Loader first, so the visible walk follows route order from there. A loaded catalogue
        // that the walk does not reach, such as one selected through a followed link, still exposes its rows.
        foreach (var loaded in _loaded.Select(source => source.Source).Where(IsCatalogue))
        {
            Walk(loaded);
        }

        if (_scope == ContextOnDemandMatchScope.Workspace)
        {
            foreach (var source in _graph.Sources.Where(source => source.RouteState == SourceRouteState.Routed || source.IsLinked))
            {
                Consider(source, visible: null, parent: null);
            }
        }

        return _matches;
    }

    private void Walk(ContextGraphSource root)
    {
        if (!_expanded.Add(root.CanonicalPath))
        {
            return;
        }

        var stack = new Stack<WalkFrame>();
        stack.Push(new WalkFrame(root, ContextVisibleEntryReader.Read(_graph, root)));
        while (stack.TryPeek(out var frame))
        {
            if (frame.NextIndex >= frame.Entries.Count)
            {
                stack.Pop();
                continue;
            }

            var visible = frame.Entries[frame.NextIndex++];
            Consider(visible.Target, visible, frame.Parent);
            if (IsCatalogue(visible.Target)
                && (_scope == ContextOnDemandMatchScope.Workspace || _loadedPaths.Contains(visible.Target.CanonicalPath))
                && _expanded.Add(visible.Target.CanonicalPath))
            {
                stack.Push(new WalkFrame(visible.Target, ContextVisibleEntryReader.Read(_graph, visible.Target)));
            }
        }
    }

    private void Consider(ContextGraphSource source, ContextVisibleEntry? visible, ContextGraphSource? parent)
    {
        if (!_considered.Add(source.CanonicalPath)
            || source.IsLoader
            || _loadedPaths.Contains(source.CanonicalPath))
        {
            return;
        }

        // The visible scope lists only rows that stay on demand: a row whose loading tag takes effect would load when it matches.
        if (_scope == ContextOnDemandMatchScope.Visible
            && (visible is null || visible.HasLoadingTag || visible.MetadataUnavailable))
        {
            return;
        }

        var result = ContextApplicabilityProjector.Evaluate(_graph, source, _workingPaths);
        if (result?.State != SourceApplicabilityState.Matched
            || ContextApplicabilityProjector.Project(result, workingPathsSupplied: true) is not { } applicability)
        {
            return;
        }

        _matches.Add(new ContextOnDemandMatch
        {
            Path = source.CanonicalPath,
            Id = source.Id,
            Reference = source.Id ?? SourceWorkspaceRelativePath.LiteralReferencePrefix + source.CanonicalPath,
            Description = source.Metadata.ObservedDescription ?? visible?.Entry.Description,
            MatchingPaths = applicability.MatchingPaths,
            ExposedBy = parent is not null && _loadedPaths.Contains(parent.CanonicalPath) ? parent.CanonicalPath : null,
            Tags = ReadTags(source, visible),
            Conditions = applicability.Conditions,
        });
    }

    private static IReadOnlyList<string> ReadTags(ContextGraphSource source, ContextVisibleEntry? visible)
    {
        if (source.IsLinked && visible is not null)
        {
            return visible.Entry.Tags;
        }

        return source.Metadata.Tags.Count > 0 ? source.Metadata.Tags : source.Metadata.ObservedTags;
    }

    private static bool IsCatalogue(ContextGraphSource source)
        => source.IsLoader || source.IsCatalogue;

    private sealed class WalkFrame(ContextGraphSource parent, IReadOnlyList<ContextVisibleEntry> entries)
    {
        internal ContextGraphSource Parent { get; } = parent;

        internal IReadOnlyList<ContextVisibleEntry> Entries { get; } = entries;

        internal int NextIndex { get; set; }
    }
}
