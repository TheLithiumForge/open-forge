using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Mutation.Validation;
using OpenForge.Cli.Core.Framework.Mutation.Validation.Models;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Shared.Observation;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Models.Document;
using OpenForge.Cli.Core.Framework.Settings.Shared.Planning;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Framework.Settings.Shared.Observation;

internal sealed class WorkspaceLayoutReader(PhysicalPathResolver paths)
{
    internal ValueTask<WorkspaceLayoutRead> ReadAsync(CliWorkspace workspace, CancellationToken cancellationToken)
        => new Observation(paths, workspace).ReadAsync(cancellationToken);

    internal async ValueTask<(WorkspaceLayoutRead Read, FileStateSnapshot? Loader, FileStateSnapshot? DefaultLoader, bool HasLoaderPointer)>
        ReadWithLoadersAsync(CliWorkspace workspace, CancellationToken cancellationToken)
    {
        var observation = new Observation(paths, workspace);
        var read = await observation.ReadAsync(cancellationToken).ConfigureAwait(false);
        return (read, observation.Loader, observation.DefaultLoader, observation.HasLoaderPointer);
    }

    internal static bool IsForgeLoader(FileStateSnapshot? snapshot)
    {
        if (snapshot?.Kind != FileExpectationKind.File) return false;
        var document = new MarkdownDocumentParser().Parse(Encoding.UTF8.GetString(snapshot.Bytes.AsSpan()));
        return document.Headings.FirstOrDefault(heading => heading.IsTopLevel && heading.Level == 1)
            is { VisibleText: "Open Forge Loader" };
    }

    internal static bool IsUnexpectedMissingLoader(
        WorkspaceLayout layout,
        WorkspaceSettingsDocument settings,
        bool installationEvidence,
        FileExpectationKind? loaderKind)
        => installationEvidence && loaderKind == FileExpectationKind.Missing
            && !WorkspaceRemovals.IsPathRemoved(layout, layout.LoaderPath, settings);

    internal static (WorkspaceLayoutReadState State, ImmutableArray<WorkspaceLayoutIssue> Issues) Classify(
        bool installationEvidence,
        IReadOnlyCollection<WorkspaceLayoutIssue> layoutIssues,
        WorkspaceOwnershipRead ownership)
    {
        var state = installationEvidence ? WorkspaceLayoutReadState.Ready : WorkspaceLayoutReadState.Uninstalled;
        if (layoutIssues.Any(issue => issue.Code == WorkspaceLayoutIssueCode.ObservationUnavailable))
            state = WorkspaceLayoutReadState.Unavailable;
        else if (layoutIssues.Any(issue => issue.Code == WorkspaceLayoutIssueCode.UnsafeRoot))
            state = WorkspaceLayoutReadState.Invalid;
        else if (layoutIssues.Any(issue => issue.Code != WorkspaceLayoutIssueCode.MissingLoader))
            state = WorkspaceLayoutReadState.Mismatch;

        return (state, RecordOwnershipIssue(layoutIssues, ownership));
    }

    private static ImmutableArray<WorkspaceLayoutIssue> RecordOwnershipIssue(
        IReadOnlyCollection<WorkspaceLayoutIssue> layoutIssues,
        WorkspaceOwnershipRead ownership)
        => ownership.State is WorkspaceOwnershipReadState.Invalid or WorkspaceOwnershipReadState.Unavailable
            ? [.. layoutIssues, new(WorkspaceLayoutIssueCode.ObservationUnavailable,
                WorkspaceOwnershipDefinitions.RelativePath, ownership.Cause ?? "Ownership is unavailable.", [])]
            : [.. layoutIssues];

    private sealed class Observation(PhysicalPathResolver paths, CliWorkspace workspace)
    {
        private static readonly UTF8Encoding StrictUtf8 = new(false, true);
        private readonly List<WorkspaceLayoutIssue> _issues = [];
        private readonly Dictionary<string, FileExpectation> _expectations = new(StringComparer.Ordinal);
        private readonly HashSet<string> _directories = new(StringComparer.Ordinal);
        private readonly FileExpectationValidator _validator = new(paths);

        internal FileStateSnapshot? Loader { get; private set; }
        internal FileStateSnapshot? DefaultLoader { get; private set; }
        internal bool HasLoaderPointer { get; private set; }

        internal async ValueTask<WorkspaceLayoutRead> ReadAsync(CancellationToken cancellationToken)
        {
            var settings = await WorkspaceSettingsReader.ReadAsync(paths, workspace, cancellationToken).ConfigureAwait(false);
            var ownership = await WorkspaceOwnershipReader.ReadAsync(paths, workspace, cancellationToken).ConfigureAwait(false);
            Capture(settings.Snapshot);
            Capture(ownership.Snapshot);
            ObserveDirectory(WorkspaceLayout.DefaultMainRoot, cancellationToken);

            if (settings.State == WorkspaceSettingsReadState.Invalid)
                Issue(WorkspaceLayoutIssueCode.InvalidSetting, WorkspaceSettingsDefinitions.RelativePath, settings.Cause ?? "Settings are invalid.");
            if (settings.State == WorkspaceSettingsReadState.Unavailable)
                Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, WorkspaceSettingsDefinitions.RelativePath, settings.Cause ?? "Settings are unavailable.");

            if (settings.State is WorkspaceSettingsReadState.Invalid or WorkspaceSettingsReadState.Unavailable)
                return Result(settings.State == WorkspaceSettingsReadState.Invalid ? WorkspaceLayoutReadState.Invalid : WorkspaceLayoutReadState.Unavailable, null);

            var layout = WorkspaceLayout.Create(workspace, settings.Document.MainRoot).WithOutsideRoutes(settings.Document.OutsideRoutes);
            ObserveDirectory(layout.MainRoot, cancellationToken);
            ObserveDirectory(WorkspaceLayout.NativeSkillsPath, cancellationToken);
            if (!layout.IsDefault && ObserveDirectory(layout.MainRoot + "/" + WorkspaceLayoutNames.SkillsDirectoryName, cancellationToken) is { Exists: true })
                Issue(WorkspaceLayoutIssueCode.UnsafeRoot, layout.MainRoot + "/" + WorkspaceLayoutNames.SkillsDirectoryName, "A custom root cannot contain a competing Skills category.", WorkspaceLayout.NativeSkillsPath);

            var loader = await ReadFileAsync(layout.LoaderPath, cancellationToken).ConfigureAwait(false);
            var defaultLoader = layout.IsDefault ? loader : await ReadFileAsync(WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName, cancellationToken).ConfigureAwait(false);
            Loader = loader;
            DefaultLoader = defaultLoader;
            var document = loader?.Kind == FileExpectationKind.File
                ? new MarkdownDocumentParser().Parse(Encoding.UTF8.GetString(loader.Bytes.AsSpan()))
                : null;
            if (document is not null)
            {
                var readmes = SourceGeneratedEntriesParser.Parse(document).Entries
                    .Select(entry => SourceGeneratedDestinationResolver.Resolve(layout, layout.LoaderPath, isLoader: true, entry.Destination))
                    .OfType<string>()
                    .Where(path => SourceFormClassifier.IsReadme(SourceLogicalPath.ReadFileName(path)));
                layout = layout.WithListedReadmes(readmes);
            }
            var positive = loader?.Kind == FileExpectationKind.File || defaultLoader?.Kind == FileExpectationKind.File
                || ownership.Document.Framework is not null || !ownership.Document.Extensions.IsEmpty || !ownership.Document.Libraries.IsEmpty;

            foreach (var host in new[] { WorkspaceLayoutNames.AgentHostFileName, WorkspaceLayoutNames.ClaudeHostFileName })
            {
                var snapshot = await ReadFileAsync(host, cancellationToken).ConfigureAwait(false);
                if (snapshot?.Kind == FileExpectationKind.File) positive |= InspectHost(host, snapshot, layout);
            }

            // Once Open Forge records its installation in a custom root, a personal .agents/loader.md is an ordinary file.
            var personalDefaultLoader = ownership.IsTrustworthy && ownership.Document.Framework is not null && !IsForgeLoader(defaultLoader);
            if (!layout.IsDefault && defaultLoader?.Kind == FileExpectationKind.File && !personalDefaultLoader)
                Issue(WorkspaceLayoutIssueCode.ConflictingLoader, WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName, "The default loader conflicts with the selected main root.", layout.LoaderPath);
            if (ownership.IsTrustworthy && ownership.Document.Framework is { } framework)
            {
                var recordedLoaders = framework.Paths.Concat(framework.Regions.Select(region => region.Path))
                    .Where(path => path.EndsWith("/" + WorkspaceLayoutNames.LoaderFileName, StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.Ordinal);
                foreach (var recorded in recordedLoaders.Where(path => path != layout.LoaderPath))
                    Issue(WorkspaceLayoutIssueCode.OwnershipMismatch, recorded, "Recorded Framework ownership names another loader.", layout.LoaderPath);
            }
            if (IsUnexpectedMissingLoader(layout, settings.Document, positive, loader?.Kind))
                Issue(WorkspaceLayoutIssueCode.MissingLoader, layout.LoaderPath, "The selected loader is missing despite installation evidence.");

            var outsideReader = new WorkspaceOutsideRouteReader(paths, layout);
            var outsideRoutes = await outsideReader.ReadAsync(cancellationToken).ConfigureAwait(false);
            layout = layout.WithObservedOutsideRoutes(outsideRoutes.Select(route => route.Descriptor));

            foreach (var expectation in _expectations.Values)
            {
                var check = await _validator.ValidateAsync(workspace, expectation, cancellationToken).ConfigureAwait(false);
                if (check.State == FileExpectationValidationState.Cancelled) cancellationToken.ThrowIfCancellationRequested();
                if (check.State != FileExpectationValidationState.Matched)
                    Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, Relative(expectation.LogicalPath), "The layout changed while it was being observed.");
            }

            var classification = Classify(positive, _issues, ownership);
            foreach (var expectation in outsideReader.Expectations)
                _expectations.TryAdd(expectation.LogicalPath, expectation);
            return new(classification.State, settings, ownership, layout, classification.Issues, [.. _expectations.Values], outsideRoutes);

            WorkspaceLayoutRead Result(WorkspaceLayoutReadState state, WorkspaceLayout? selected)
                => new(state, settings, ownership, selected, RecordOwnershipIssue(_issues, ownership), [.. _expectations.Values]);
        }

        private FileExpectation? ObserveDirectory(string relative, CancellationToken cancellationToken)
        {
            if (!_directories.Add(relative)) return _expectations.GetValueOrDefault(Logical(relative));
            var slash = relative.LastIndexOf('/');
            if (slash >= 0 && ObserveDirectory(relative[..slash], cancellationToken) is null) return null;
            var logical = Logical(relative);
            var leaf = NoFollowLeafObserver.Observe(paths, workspace, logical, cancellationToken);
            FileExpectation expectation;
            if (leaf.State == NoFollowLeafState.Missing) expectation = FileExpectation.Missing(logical);
            else if (leaf.State == NoFollowLeafState.Directory)
            {
                var resolved = paths.ResolveCandidate(workspace.LexicalRoot, workspace.PhysicalRoot, logical);
                if (resolved.State != PhysicalPathState.Contained)
                {
                    Issue(WorkspaceLayoutIssueCode.UnsafeRoot, relative, "The content ancestry cannot be resolved safely.");
                    return null;
                }
                var physical = resolved.GetContainedPhysicalPath();
                try { _ = Directory.EnumerateFileSystemEntries(physical).Take(1).Any(); }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, relative, "The content directory is inaccessible.");
                    return null;
                }
                expectation = FileExpectation.Directory(logical, physical);
            }
            else
            {
                var code = leaf.State is NoFollowLeafState.Inaccessible or NoFollowLeafState.Unknown
                    ? WorkspaceLayoutIssueCode.ObservationUnavailable : WorkspaceLayoutIssueCode.UnsafeRoot;
                Issue(code, relative, "Content ancestry must be missing or an ordinary directory.");
                return null;
            }
            _expectations[logical] = expectation;
            return expectation;
        }

        private async ValueTask<FileStateSnapshot?> ReadFileAsync(string relative, CancellationToken cancellationToken)
        {
            var slash = relative.LastIndexOf('/');
            if (slash >= 0 && ObserveDirectory(relative[..slash], cancellationToken) is null) return null;
            var logical = Logical(relative);
            var leaf = NoFollowLeafObserver.Observe(paths, workspace, logical, cancellationToken);
            if (leaf.State == NoFollowLeafState.Missing)
            {
                var missing = FileStateSnapshot.Missing(logical);
                Capture(missing);
                return missing;
            }
            if (leaf.State != NoFollowLeafState.OrdinaryFile)
            {
                Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, relative, "The layout file is not an accessible ordinary file.");
                return null;
            }
            var resolution = paths.ResolveCandidate(workspace.LexicalRoot, workspace.PhysicalRoot, logical);
            if (resolution.State != PhysicalPathState.Contained)
            {
                Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, relative, "The layout file cannot be resolved safely.");
                return null;
            }
            try
            {
                var physical = resolution.GetContainedPhysicalPath();
                var bytes = await File.ReadAllBytesAsync(physical, cancellationToken).ConfigureAwait(false);
                var snapshot = FileStateSnapshot.File(logical, physical, bytes);
                Capture(snapshot);
                return snapshot;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, relative, "The layout file could not be read.");
                return null;
            }
        }

        private bool InspectHost(string host, FileStateSnapshot snapshot, WorkspaceLayout layout)
        {
            string text;
            try { text = StrictUtf8.GetString(snapshot.Bytes.AsSpan()); }
            catch (DecoderFallbackException)
            {
                Issue(WorkspaceLayoutIssueCode.ObservationUnavailable, host, "The host file is not valid UTF-8.");
                return false;
            }
            var facts = new MarkdownDocumentParser().Parse(text);
            if (facts.ManagedHost.State == MarkdownManagedHostState.Absent) return false;
            if (facts.ManagedHost.Span is not { } region)
            {
                Issue(WorkspaceLayoutIssueCode.PointerMismatch, host, "The managed host boundary is invalid.");
                return true;
            }
            var candidates = facts.OpaqueSpans.Where(value => value.IsCode && value.Span.Start >= region.Start && value.Span.End <= region.End)
                .Select(value => text[value.Span.Start..value.Span.End].Trim('`'))
                .Concat(facts.Links.Where(value => value.Span.Start >= region.Start && value.Span.End <= region.End).Select(value => value.RawDestination))
                .Concat(facts.VisibleText.Where(value => value.Span.Start >= region.Start && value.Span.End <= region.End)
                    .SelectMany(value => text[value.Span.Start..value.Span.End].Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
                    .Select(value => value.Trim())
                    .Where(value => value.StartsWith('@')).Select(value => value[1..]));
            foreach (var pointer in candidates.Where(value => value.EndsWith("/" + WorkspaceLayoutNames.LoaderFileName, StringComparison.OrdinalIgnoreCase)).Distinct(StringComparer.Ordinal))
            {
                HasLoaderPointer = true;
                if (pointer != layout.LoaderPath)
                    Issue(WorkspaceLayoutIssueCode.PointerMismatch, host, "The managed host points to another loader.", pointer, layout.LoaderPath);
            }
            return true;
        }

        private void Capture(FileStateSnapshot? snapshot)
        {
            if (snapshot is not null) _expectations[snapshot.LogicalPath] = snapshot.Expectation;
        }

        private void Issue(WorkspaceLayoutIssueCode code, string path, string cause, params string[] related)
            => _issues.Add(new(code, path, cause, [.. related]));

        private string Logical(string relative) => Path.Combine(workspace.LexicalRoot, relative.Replace('/', Path.DirectorySeparatorChar));
        private string Relative(string logical) => Path.GetRelativePath(workspace.LexicalRoot, logical).Replace(Path.DirectorySeparatorChar, '/');
    }
}
