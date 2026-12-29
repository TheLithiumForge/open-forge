using OpenForge.Cli.Core.Framework.Sources.Models.Reading;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using System.Collections.ObjectModel;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.Framework.Sources.Models.Inventory;

internal sealed class SourceCatalogue
{
    private readonly IReadOnlyDictionary<string, SourceCandidate> _candidatesByPath;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SourceCandidate>> _candidatesById;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<SourceLogicalSource>> _sourcesById;
    private readonly IReadOnlyDictionary<string, SourceLogicalSource> _sourcesByPath;
    private readonly IReadOnlyDictionary<string, IReadOnlyList<(SourceLogicalSource Source, SourceLayer Layer)>> _layersByPhysicalPath;

    internal SourceCatalogue(
        WorkspaceLayout layout,
        IEnumerable<SourceCandidate> candidates,
        IEnumerable<SourceLogicalSource> sources,
        IEnumerable<SourceCatalogueIssue> issues,
        bool isCancelled,
        IReadOnlyDictionary<string, string>? aliases = null)
        : this(layout, candidates, sources, issues, isCancelled, aliases, []) { }

    internal SourceCatalogue(
        WorkspaceLayout layout,
        IEnumerable<SourceCandidate> candidates,
        IEnumerable<SourceLogicalSource> sources,
        IEnumerable<SourceCatalogueIssue> issues,
        bool isCancelled,
        IReadOnlyDictionary<string, string>? aliases,
        IEnumerable<SourceIncludedEntryRow> includedRows)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(candidates);
        ArgumentNullException.ThrowIfNull(sources);
        ArgumentNullException.ThrowIfNull(issues);
        ArgumentNullException.ThrowIfNull(includedRows);

        var orderedCandidates = candidates
            .Select(candidate => candidate ?? throw new ArgumentException("A source catalogue cannot contain a null candidate.", nameof(candidates)))
            .OrderBy(candidate => candidate.CanonicalPath, StringComparer.Ordinal)
            .ToArray();
        if (orderedCandidates.Select(candidate => candidate.CanonicalPath)
            .Distinct(StringComparer.Ordinal)
            .Count() != orderedCandidates.Length)
        {
            throw new ArgumentException("A source catalogue requires unique candidate paths.", nameof(candidates));
        }

        var orderedSources = sources
            .Select(source => source ?? throw new ArgumentException("A source catalogue cannot contain a null source.", nameof(sources)))
            .OrderBy(source => source.Identity.AutomaticId, StringComparer.Ordinal)
            .ThenBy(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal)
            .ToArray();
        if (orderedSources.Select(source => source.Identity.CanonicalBasePath)
            .Distinct(StringComparer.Ordinal)
            .Count() != orderedSources.Length)
        {
            throw new ArgumentException("A source catalogue requires unique logical source bases.", nameof(sources));
        }

        if (orderedSources.Any(source => !SourceLogicalPath.IsPrimarySource(layout, source.Base.CanonicalPath)
            && source.Identity.AutomaticId != SourceWorkspaceRelativePath.LiteralReferencePrefix + source.Base.CanonicalPath))
            throw new ArgumentException("An included source outside the primary content locations requires its literal workspace identity.", nameof(sources));

        var orderedIssues = issues
            .Select(issue => issue ?? throw new ArgumentException("A source catalogue cannot contain a null issue.", nameof(issues)))
            .OrderBy(issue => issue.Stage)
            .ThenBy(issue => issue.Code)
            .ThenBy(issue => issue.AttemptedCanonicalPath, StringComparer.Ordinal)
            .ThenBy(issue => string.Join("\u001f", issue.RelatedPaths), StringComparer.Ordinal)
            .ToArray();

        Layout = layout;
        IncludedRows = Array.AsReadOnly(includedRows.ToArray());
        Candidates = new ReadOnlyCollection<SourceCandidate>(orderedCandidates);
        Sources = new ReadOnlyCollection<SourceLogicalSource>(orderedSources);
        Issues = new ReadOnlyCollection<SourceCatalogueIssue>(orderedIssues);
        IsCancelled = isCancelled;

        _candidatesByPath = new ReadOnlyDictionary<string, SourceCandidate>(
            orderedCandidates.ToDictionary(candidate => candidate.CanonicalPath, StringComparer.Ordinal));
        _candidatesById = new ReadOnlyDictionary<string, IReadOnlyList<SourceCandidate>>(
            orderedCandidates
                .Where(candidate => candidate.AutomaticId is not null)
                .GroupBy(
                    candidate => candidate.AutomaticId
                        ?? throw new InvalidOperationException("A candidate with an automatic ID must retain that ID."),
                    StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<SourceCandidate>)new ReadOnlyCollection<SourceCandidate>(group.ToArray()),
                    StringComparer.Ordinal));
        _sourcesById = new ReadOnlyDictionary<string, IReadOnlyList<SourceLogicalSource>>(
            orderedSources
                .GroupBy(source => source.Identity.AutomaticId, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => (IReadOnlyList<SourceLogicalSource>)new ReadOnlyCollection<SourceLogicalSource>(group.ToArray()),
                    StringComparer.Ordinal));

        var sourcesByPath = new Dictionary<string, SourceLogicalSource>(StringComparer.Ordinal);
        foreach (var source in orderedSources)
        {
            AddSourcePath(sourcesByPath, source.Identity.CanonicalBasePath, source);
            if (source.Overwrite is not null)
            {
                AddSourcePath(sourcesByPath, source.Overwrite.CanonicalPath, source);
            }
        }

        var retainedAliases = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var alias in aliases ?? new Dictionary<string, string>())
        {
            retainedAliases.Add(alias.Key, alias.Value);
            if (sourcesByPath.TryGetValue(alias.Value, out var source) && !sourcesByPath.ContainsKey(alias.Key))
            {
                sourcesByPath.Add(alias.Key, source);
            }
        }

        Aliases = new ReadOnlyDictionary<string, string>(retainedAliases);
        _sourcesByPath = new ReadOnlyDictionary<string, SourceLogicalSource>(sourcesByPath);
        _layersByPhysicalPath = orderedSources
            .SelectMany(source => (source.Overwrite is { } overwrite ? new[] { source.Base, overwrite } : [source.Base])
                .Select(layer => (Source: source, Layer: layer)))
            .GroupBy(item => item.Layer.PhysicalPath, PhysicalIdentityTracker.PathComparer)
            .ToDictionary(group => group.Key,
                group => (IReadOnlyList<(SourceLogicalSource Source, SourceLayer Layer)>)Array.AsReadOnly(group
                    .OrderBy(item => item.Source.Identity.AutomaticId, StringComparer.Ordinal)
                    .ThenBy(item => item.Source.Identity.CanonicalBasePath, StringComparer.Ordinal)
                    .ThenBy(item => item.Layer.Kind).ToArray()), PhysicalIdentityTracker.PathComparer);
    }

    internal WorkspaceLayout Layout { get; }

    /// <summary>Ordered authored edges, including aliases and unresolved targets, independently of inventory membership.</summary>
    internal IReadOnlyList<SourceIncludedEntryRow> IncludedRows { get; }

    internal CliWorkspace Workspace => Layout.Workspace;

    internal IReadOnlyList<SourceCandidate> Candidates { get; }

    internal IReadOnlyList<SourceLogicalSource> Sources { get; }

    internal IReadOnlyList<SourceCatalogueIssue> Issues { get; }

    internal bool IsCancelled { get; }

    internal IReadOnlyDictionary<string, string> Aliases { get; }

    /// <summary>The Git repositories inside registered folders. Their files are left out.</summary>
    internal IReadOnlyList<string> Repositories { get; init; } = [];

    /// <summary>The page itself is a link, in a folder that is no link. It's listed like any other page, but never changed.</summary>
    internal bool IsLinked(SourceLogicalSource source)
    {
        var place = SourceLogicalPath.ToLexicalPath(Workspace.PhysicalRoot, source.Base.CanonicalPath);
        return !PhysicalIdentityTracker.PathComparer.Equals(source.Base.PhysicalPath, place)
            && PhysicalIdentityTracker.PathComparer.Equals(FindCandidateByPath(source.Base.CanonicalPath)?.PhysicalParentPath, Path.GetDirectoryName(place));
    }

    /// <summary>
    /// The file behind a link can be a private note, so a list only shows the link's own file name. A file that is linked into
    /// the context folder from elsewhere in the workspace keeps its description and tags. A Library works that way.
    /// </summary>
    internal bool ShowsOnlyName(SourceLogicalSource source)
        => !PhysicalIdentityTracker.PathComparer.Equals(source.Base.PhysicalPath, SourceLogicalPath.ToLexicalPath(Workspace.PhysicalRoot, source.Base.CanonicalPath))
            && (SourceLogicalPath.IsOutsideSource(Layout, source.Base.CanonicalPath)
                || Layout.InventoryRoots.Any(root => PhysicalContainment.Contains(
                    SourceLogicalPath.ToLexicalPath(Workspace.PhysicalRoot, root), source.Base.PhysicalPath)));

    internal IReadOnlyList<(SourceLogicalSource Source, SourceLayer Layer)> FindLayersByPhysicalPath(string physicalPath)
        => _layersByPhysicalPath.TryGetValue(physicalPath, out var layers) ? layers : [];

    internal SourceCandidate? FindCandidateByPath(string canonicalPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(canonicalPath);
        return _candidatesByPath.TryGetValue(canonicalPath, out var candidate)
            ? candidate
            : null;
    }

    internal IReadOnlyList<SourceCandidate> FindAllCandidatesById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _candidatesById.TryGetValue(id, out var candidates)
            ? candidates.Where(candidate => candidate.Form != SourceDocumentForm.OverwriteCompanion).ToArray()
            : Array.Empty<SourceCandidate>();
    }

    internal IReadOnlyList<SourceLogicalSource> FindAllById(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return _sourcesById.TryGetValue(id, out var sources)
            ? sources
            : Array.Empty<SourceLogicalSource>();
    }

    internal SourceLogicalSource? FindByPath(string canonicalPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(canonicalPath);
        return _sourcesByPath.TryGetValue(canonicalPath, out var source)
            ? source
            : null;
    }

    internal SourceCatalogueSelection SelectAll()
    {
        return new SourceCatalogueSelection(
            Sources,
            Candidates,
            Issues.Where(issue => issue.Stage != SourceCatalogueIssueStage.Root),
            Issues.Where(issue => issue.Stage == SourceCatalogueIssueStage.Root));
    }

    internal SourceCatalogueSelection Select(SourceCatalogueSelectionRequest request)
    {
        var selectedSources = request.Sources
            .Select(source => RequireMember(source, nameof(request)))
            .ToArray();
        var selectedPaths = new HashSet<string>(
            selectedSources.Select(source => source.Identity.CanonicalBasePath),
            StringComparer.Ordinal);
        foreach (var source in selectedSources.Where(source => source.Overwrite is not null))
        {
            selectedPaths.Add(
                (source.Overwrite
                    ?? throw new InvalidOperationException("A selected source with an overwrite path must retain its overwrite layer.")).CanonicalPath);
        }

        var selectedCandidates = Candidates
            .Where(candidate => selectedPaths.Contains(candidate.CanonicalPath)
                || !_sourcesByPath.ContainsKey(candidate.CanonicalPath)
                    && IsWithinSelectedScope(candidate, request))
            .ToArray();
        var selectedCandidatePaths = selectedCandidates
            .Select(candidate => candidate.CanonicalPath)
            .ToHashSet(StringComparer.Ordinal);
        var selectedIssues = Issues
            .Where(issue => issue.Stage != SourceCatalogueIssueStage.Root)
            .Select(issue => ProjectIssue(issue, selectedCandidatePaths, request))
            .Where(issue => issue is not null)
            .Cast<SourceCatalogueIssue>()
            .ToArray();

        return new SourceCatalogueSelection(
            selectedSources,
            selectedCandidates,
            selectedIssues,
            Issues.Where(issue => issue.Stage == SourceCatalogueIssueStage.Root));
    }

    private SourceLogicalSource RequireMember(SourceLogicalSource source, string parameterName)
    {
        if (!_sourcesByPath.TryGetValue(source.Identity.CanonicalBasePath, out var member)
            || !ReferenceEquals(member, source))
        {
            throw new ArgumentException("Selection sources must be catalogue members.", parameterName);
        }

        return member;
    }

    private static bool IsWithinSelectedScope(
        SourceCandidate candidate,
        SourceCatalogueSelectionRequest request)
    {
        var included = request.IncludedScopes.Any(scope =>
            PhysicalContainment.Contains(scope.PhysicalDirectoryPath, candidate.PhysicalParentPath));
        if (!included)
        {
            return false;
        }

        return !request.ExcludedScopes.Any(scope =>
            PhysicalContainment.Contains(scope.PhysicalDirectoryPath, candidate.PhysicalParentPath));
    }

    private SourceCatalogueIssue? ProjectIssue(
        SourceCatalogueIssue issue,
        IReadOnlySet<string> selectedCandidatePaths,
        SourceCatalogueSelectionRequest request)
    {
        if (issue.Code == SourceCatalogueIssueCode.DirectoryUnavailable)
        {
            if (issue.ScopePhysicalPath is null
                || !request.IncludedScopes.Any(scope =>
                    PhysicalContainment.Contains(scope.PhysicalDirectoryPath, issue.ScopePhysicalPath))
                || request.ExcludedScopes.Any(scope =>
                    PhysicalContainment.Contains(scope.PhysicalDirectoryPath, issue.ScopePhysicalPath)))
            {
                return null;
            }

            return issue;
        }

        if (issue.Code is SourceCatalogueIssueCode.EntrypointAmbiguous
            or SourceCatalogueIssueCode.EntrypointCompatibilityCollision
            or SourceCatalogueIssueCode.IdentityCollision
            or SourceCatalogueIssueCode.PhysicalAlias)
        {
            var selectedRelatedPaths = issue.RelatedPaths
                .Where(selectedCandidatePaths.Contains)
                .OrderBy(path => path, StringComparer.Ordinal)
                .ToArray();
            if (issue.Code == SourceCatalogueIssueCode.PhysicalAlias
                && selectedRelatedPaths.Length < 2)
            {
                selectedRelatedPaths = ReadSelectedPhysicalAliases(issue, selectedCandidatePaths);
            }

            if (selectedRelatedPaths.Length < 2)
            {
                return null;
            }

            var attemptedPath = selectedCandidatePaths.Contains(issue.AttemptedCanonicalPath)
                ? issue.AttemptedCanonicalPath
                : selectedRelatedPaths[0];
            return new SourceCatalogueIssue(
                issue.Code,
                attemptedPath,
                selectedRelatedPaths,
                issue.ScopePhysicalPath,
                issue.Failure);
        }

        return selectedCandidatePaths.Contains(issue.AttemptedCanonicalPath)
            ? issue
            : null;
    }

    private string[] ReadSelectedPhysicalAliases(
        SourceCatalogueIssue issue,
        IReadOnlySet<string> selectedCandidatePaths)
    {
        var attemptedCandidate = FindCandidateByPath(issue.AttemptedCanonicalPath);
        if (attemptedCandidate?.PhysicalState != PhysicalPathState.Contained
            || attemptedCandidate.PhysicalPath is null)
        {
            throw new InvalidOperationException("A physical-alias issue requires a contained attempted candidate.");
        }

        return Candidates
            .Where(candidate => candidate.PhysicalState == PhysicalPathState.Contained
                && candidate.PhysicalPath is not null
                && PhysicalIdentityTracker.PathComparer.Equals(
                    candidate.PhysicalPath,
                    attemptedCandidate.PhysicalPath)
                && selectedCandidatePaths.Contains(candidate.CanonicalPath))
            .Select(candidate => candidate.CanonicalPath)
            .OrderBy(path => path, StringComparer.Ordinal)
            .ToArray();
    }

    private static void AddSourcePath(
        IDictionary<string, SourceLogicalSource> sourcesByPath,
        string path,
        SourceLogicalSource source)
    {
        if (!sourcesByPath.TryAdd(path, source))
        {
            throw new ArgumentException("Source base and overwrite paths must be unique.", nameof(source));
        }
    }
}
