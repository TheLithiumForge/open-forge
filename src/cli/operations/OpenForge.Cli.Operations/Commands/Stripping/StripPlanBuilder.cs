using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Application;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Application;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.Shared.Paths;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Shared.Observation;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.Core.Commands.Stripping;

/// <summary>
/// Forms the one deterministic plain-docs plan uninstall and export share: uninstall's selection, then the
/// parts, then flatten. It is the family's public planning entry, because uninstall and export both call it.
/// The plain-docs Behavior contract defines the order of reads, edits and effects.
/// </summary>
internal sealed class StripPlanBuilder(PhysicalPathResolver resolver, SourceCommentFileListRead? listCommentFiles = null)
{
    private const string CurrentDirectoryPrefix = "./";

    private readonly StripFileReader _files = new(resolver);

    // The files Git doesn't ignore. An export copies only these, so nothing outside them can shape or stop its plan. An
    // uninstall covers the whole workspace and needs them only for flatten.
    internal async ValueTask<StripPlanBuild> BuildAsync(StripRequest request, CancellationToken token, IReadOnlySet<string>? shown = null)
    {
        var files = request.Command == StripCommandKind.Export ? shown : null;
        var read = await new WorkspaceLayoutReader(resolver).ReadAsync(request.Workspace, token).ConfigureAwait(false);
        if (read.Layout is not { } layout)
        {
            return Stop(request, CliSemanticStatus.Blocked, SettingsProblem(request.Workspace, read));
        }

        // Every other layout problem concerns one host, folder or link. The selection keeps or skips it and carries on.
        if (read.Issues.FirstOrDefault(issue => issue.Code == WorkspaceLayoutIssueCode.OwnershipMismatch) is { } mismatch)
        {
            return Stop(request, CliSemanticStatus.Blocked, StripResultFactory.Error(StripFindingCode.WorkspaceUnavailable,
                $"Open Forge is installed with '{mismatch.Path}', but the settings expect '{layout.LoaderPath}'. Correct mainRoot in the settings and run the command again.", mismatch.Path));
        }

        // Only ownership records make a workspace Open Forge's. Without them uninstall has nothing to remove, strip or move,
        // so a second run is a no-op that takes no lock. Export has no such requirement.
        if (request.Command == StripCommandKind.Uninstall && read.Ownership.State == WorkspaceOwnershipReadState.Absent)
        {
            return new StripPlanBuild(null, new StripPlan
            {
                Request = request,
                LayoutRead = read,
                Entries = [],
                Files = [],
                Directories = [],
                Findings = read.State == WorkspaceLayoutReadState.Uninstalled ? [] : [StripResultFactory.Info(StripFindingCode.RecordMissing,
                    $"Open Forge files are still here. Delete them by hand, or restore '{WorkspaceOwnershipDefinitions.RelativePath}' and run the command again.", WorkspaceOwnershipDefinitions.RelativePath)],
            });
        }

        string? folder = null;
        string? linkedFolder = null;
        if (request.Flatten is { } flatten && (folder = ReadFlattenFolder(layout, flatten, out linkedFolder)) is null && linkedFolder is null)
        {
            return Stop(request, CliSemanticStatus.Invalid, StripResultFactory.Error(StripFindingCode.InvalidInput, StripResultFactory.Cannot(request.Command,
                $"'{flatten}' is not an existing folder below the main root, the native Skills folder or a registered outside route.")));
        }

        var inventory = StripDocumentInventory.Read(layout, token);
        var lists = await StripListReader.ReadAsync(resolver, layout, read, token).ConfigureAwait(false);
        var (documents, unread) = await ReadDocumentsAsync(request, lists, inventory.Documents(lists).Where(path => files is null || files.Contains(path)), token).ConfigureAwait(false);
        if (unread.FirstOrDefault(finding => finding.Severity == StripFindingSeverity.Error) is { } unreadable)
        {
            return Stop(request, CliSemanticStatus.Blocked, unreadable);
        }

        var removalSet = await new StripRemovalSource(resolver).ReadAsync(new StripRemovalInput
        {
            Request = request,
            LayoutRead = read,
            Layout = layout,
            Documents = documents,
            Lists = lists,
            Files = files,
            Read = (path, readToken) => _files.ReadAsync(request.Workspace, path, readToken),
        }, token).ConfigureAwait(false);
        if (removalSet.Stop is { } stop)
        {
            return Stop(request, stop.Code == StripFindingCode.InvalidInput ? CliSemanticStatus.Invalid : CliSemanticStatus.Blocked, stop);
        }

        var deleted = removalSet.Removals.Where(removal => removal.After is null)
            .Select(removal => removal.Path).ToHashSet(StringComparer.Ordinal);
        // The selection already decided about a managed file, readable or not. A README it keeps the list of is still the user's own.
        var decided = removalSet.Removals.Select(removal => removal.Path)
            .Concat(removalSet.Kept.Where(file => !file.IsOwnFile).Select(file => file.Path)).ToHashSet(StringComparer.Ordinal);
        var documentFindings = unread.Where(finding => finding.Path is null || !decided.Contains(finding.Path)).ToList();
        // Nothing stays managed after the selection, so the edited managed files it keeps are documents like any other.
        var remaining = documents.Where(document => !deleted.Contains(document.Path)).ToArray();

        // A private note that Git ignores in its folder could show up in Git from another one, so flatten leaves it there.
        var hidden = folder is null || shown is null ? []
            : remaining.Select(document => document.Path).Where(path => !shown.Contains(path) && StripFlattenPlanner.Target(lists, folder, path) is not null).ToArray();
        var flattenPlan = folder is null
            ? new StripFlattenPlan(ImmutableDictionary<string, string>.Empty, [])
            : StripFlattenPlanner.Plan(lists, folder, remaining.Select(document => document.Path).Except(hidden), files);
        if (!flattenPlan.Collisions.IsEmpty)
        {
            // Every collision is its own finding, with its destination and the files that would land there.
            var collisionFindings = flattenPlan.Collisions.Select(collision => StripResultFactory.Error(StripFindingCode.FlattenCollision,
                $"Flattening would place {collision.Count} files at {collision.Path}: {string.Join(", ", collision.Sources)}. Nothing was changed.",
                collision.Path)).ToImmutableArray();
            return new StripPlanBuild(StripResultFactory.Stop(request, CliSemanticStatus.Blocked, collisionFindings, flattenPlan.Collisions), null);
        }

        var lines = new List<PlannedLine>();
        foreach (var removal in removalSet.Removals)
        {
            lines.Add(removal.After is { } after
                ? PlannedLine.Rewrite(removal.Path, removal.Reason, [StripRewritePart.ManagedSection], removal.Before, after).WithName(removal.Named)
                : PlannedLine.Delete(removal));
        }

        // A managed file that is already gone can have left its folder empty, by hand or in a run that stopped part way.
        var vacated = deleted.Concat(flattenPlan.Moves.Keys).Concat(removalSet.Missing).ToHashSet(StringComparer.Ordinal);
        var created = flattenPlan.Moves.Values.ToHashSet(StringComparer.OrdinalIgnoreCase);
        var folders = StripFolderPlanner.Plan(request.Workspace, vacated, created, folder)
            .Select(path => (Path: path, Expectation: _files.ReadDirectory(request.Workspace, path)))
            .Where(item => item.Expectation is not null)
            .ToArray();
        var gone = deleted.Concat(folders.Select(item => item.Path)).ToHashSet(PhysicalIdentityTracker.PathComparer);

        // A folder that flatten emptied lives on in the flatten folder, together with its documents.
        string Moved(string path)
        {
            if (flattenPlan.Moves.TryGetValue(path, out var to)) return to;
            return folder is not null && gone.Contains(path) && flattenPlan.Moves.Keys.Any(moved => moved.StartsWith(path + "/", StringComparison.Ordinal)) ? folder : path;
        }

        var editor = new StripDocumentEditor();
        var withoutTarget = new List<(string Path, int Links)>();
        var withTags = new List<string>();
        foreach (var document in remaining)
        {
            token.ThrowIfCancellationRequested();
            var list = removalSet.Lists.GetValueOrDefault(document.Path);
            var rewrite = editor.Edit(document, request, list?.Section, new StripLinkContext
            {
                LexicalRoot = request.Workspace.LexicalRoot,
                Path = document.Path,
                StripLinks = request.Includes(StripPart.Links),
                Moved = Moved,
                IsGone = gone.Contains,
            });
            documentFindings.AddRange(rewrite.Findings);
            if (rewrite.LinksWithoutTarget > 0 && !decided.Contains(document.Path))
            {
                withoutTarget.Add((document.Path, rewrite.LinksWithoutTarget));
            }

            if (rewrite.KeepsTags)
            {
                withTags.Add(document.Path);
            }

            if (flattenPlan.Moves.TryGetValue(document.Path, out var destination))
            {
                lines.Add(PlannedLine.Move(document.Path, destination, rewrite.Parts, document.Snapshot, rewrite.Bytes,
                    _files.LexicalPath(request.Workspace, destination)));
            }
            else if (rewrite.Changed)
            {
                // Like a scaffold, a list that index wrote goes with the installation, also without a part that asks for it.
                var installed = read.Ownership.State != WorkspaceOwnershipReadState.Absent && rewrite.Parts is [StripRewritePart.Entrypoints];
                var reason = installed ? StripPlanReason.Scaffold : StripPlanReason.Strip;
                lines.Add(PlannedLine.Rewrite(document.Path, reason, rewrite.Parts, document.Snapshot, rewrite.Bytes).WithName(list is { Named: true }));
            }
        }

        if (hidden.Length > 0)
        {
            documentFindings.Add(StripResultFactory.HiddenKept(hidden));
        }

        if (gone.Count > 0 || !flattenPlan.Moves.IsEmpty)
        {
            var outdated = await new StripCodeComments(listCommentFiles).ReadAsync(
                request.Workspace, path => gone.Contains(path) || flattenPlan.Moves.ContainsKey(path), files, token).ConfigureAwait(false);
            if (outdated.Count > 0)
            {
                documentFindings.Add(StripResultFactory.CommentsOutdated(request.Command, outdated));
            }
        }

        if (withoutTarget.Count > 0)
        {
            documentFindings.Add(StripResultFactory.LinksWithoutTarget(request.Command, withoutTarget));
        }

        if (withTags.Count > 0)
        {
            documentFindings.Add(StripResultFactory.TagsKept(withTags));
        }

        // The runtime folder is the last step: it goes only when it holds nothing but the lease's own files.
        var kept = removalSet.Kept;
        var runtimeFindings = ImmutableArray<StripFinding>.Empty;
        StripPlanEntry? runtime = null;
        if (removalSet.RemovesRuntimeFolder && request.Command == StripCommandKind.Uninstall)
        {
            var state = StripRuntimeFolder.Classify(request.Workspace);
            if (state.State is StripRuntimeFolderState.Absent or StripRuntimeFolderState.Removable)
            {
                runtime = new StripPlanEntry { Action = StripPlanAction.DeleteDirectory, Path = StripRuntimeFolder.Path, Reason = StripPlanReason.State };
            }
            else
            {
                kept = kept.Add(new StripKeptFile(StripRuntimeFolder.Path, StripRuntimeFolder.KeptReason(state)));
                runtimeFindings = [StripResultFactory.Info(StripFindingCode.RuntimeRetained, StripRuntimeFolder.Retained(state), StripRuntimeFolder.Path)];
            }
        }

        // A copy holds these files as the project has them, so only uninstall names what stays in them.
        var leftovers = request.Command == StripCommandKind.Uninstall
            ? await StripLeftovers.ReadAsync(_files, request.Workspace, layout, token).ConfigureAwait(false)
            : [];

        lines.Sort((left, right) => string.CompareOrdinal(left.Entry.Path, right.Entry.Path));
        var entries = lines.Select(line => line.Entry)
            .Concat(folders.Select(item => new StripPlanEntry { Action = StripPlanAction.DeleteDirectory, Path = item.Path, Reason = StripPlanReason.EmptyFolder }))
            .Concat(runtime is null ? [] : [runtime])
            .ToImmutableArray();
        var effects = new List<StripFileEffect>();
        AddEffects(lines, effects, EffectStage.Create);
        AddEffects(lines, effects, EffectStage.Replace);
        AddEffects(lines, effects, EffectStage.Delete);
        AddEffects(lines, effects, EffectStage.StateDelete);
        var links = new SortedSet<string>(inventory.Linked, StringComparer.Ordinal);
        links.UnionWith(removalSet.Linked);
        if (linkedFolder is not null) links.Add(linkedFolder);
        // Export names the repositories itself, also the ones outside these folders.
        var repositories = request.Command == StripCommandKind.Uninstall ? inventory.Repositories : [];
        var findings = links
            .Select(path => StripResultFactory.SkippedLink(request.Command, path))
            .Concat(repositories.Select(path => StripResultFactory.SkippedRepository(request.Command, path)))
            .Concat(removalSet.Findings)
            .Concat(documentFindings)
            .Concat(runtimeFindings)
            .Concat(leftovers)
            .ToImmutableArray();
        return new StripPlanBuild(null, new StripPlan
        {
            Request = request,
            LayoutRead = read,
            Entries = entries,
            Files = [.. effects],
            Directories = [.. folders.Select((item, index) => new StripDirectoryEffect(item.Expectation!, lines.Count + index))],
            Kept = kept,
            OwnFiles = ReadOwnFiles(layout, inventory.Files.Where(path => !decided.Contains(path) && (files is null || files.Contains(path))).Select(Moved)),
            Findings = findings,
            RemovesRuntimeFolder = runtime is not null,
        });
    }

    // A document the change doesn't need can't stop it or clutter its report. Without edits or moves only an entrypoint can go.
    private async ValueTask<(ImmutableArray<StripDocument> Documents, IReadOnlyList<StripFinding> Unread)> ReadDocumentsAsync(
        StripRequest request, StripLists lists, IEnumerable<string> paths, CancellationToken token)
    {
        var editsDocuments = request.Flatten is not null || request.Parts.Any(part => part != StripPart.Entrypoints);
        var documents = ImmutableArray.CreateBuilder<StripDocument>();
        var unread = new List<StripFinding>();
        foreach (var path in paths)
        {
            var snapshot = await _files.ReadAsync(request.Workspace, path, token).ConfigureAwait(false);
            if (snapshot is { Kind: FileExpectationKind.File } file && StripFileReader.TryDecode(file, out var source))
            {
                documents.Add(new StripDocument(path, file, source));
            }
            else if (snapshot is not { Kind: FileExpectationKind.Missing } && (editsDocuments || lists.IsEntrypoint(path)))
            {
                unread.Add(StripResultFactory.Unread(request.Command, path, readable: snapshot is not null));
            }
        }

        return (documents.ToImmutable(), unread);
    }

    // Grouped by the outermost folder Open Forge works in, because the native Skills folder can lie inside the main root.
    private static ImmutableArray<StripOwnFiles> ReadOwnFiles(WorkspaceLayout layout, IEnumerable<string> paths)
        => [.. paths.Order(StringComparer.Ordinal)
            .GroupBy(path => layout.InventoryRoots.OrderBy(root => root.Length).First(root => path.StartsWith(root + "/", StringComparison.Ordinal)), StringComparer.Ordinal)
            .Select(folder => new StripOwnFiles(folder.Key, [.. folder]))];

    private static void AddEffects(List<PlannedLine> lines, List<StripFileEffect> effects, EffectStage stage)
    {
        var ordered = stage == EffectStage.StateDelete
            ? lines.Select((line, index) => (line, index)).OrderBy(item => item.line.IsOwnershipLock ? 1 : 0).ThenBy(item => item.line.Entry.Path, StringComparer.Ordinal)
            : lines.Select((line, index) => (line, index));
        foreach (var (line, index) in ordered)
        {
            foreach (var effect in line.Effects.Where(effect => effect.Stage == stage))
            {
                effects.Add(new StripFileEffect(effect.Change, effect.Before, index));
            }
        }
    }

    private static string? ReadFlattenFolder(WorkspaceLayout layout, string value, out string? link)
    {
        link = null;
        var path = value.Replace('\\', '/');
        if (path.StartsWith(CurrentDirectoryPrefix, StringComparison.Ordinal))
        {
            path = path[CurrentDirectoryPrefix.Length..];
        }

        path = path.TrimEnd('/');
        if (!PortableWorkspacePath.TryNormalize(path, out var normalized) || normalized != path
            || !layout.InventoryRoots.Any(root => path == root || path.StartsWith(root + "/", StringComparison.Ordinal)))
        {
            return null;
        }

        var folder = StripWorkspacePath.Read(layout.Workspace.LexicalRoot, path, directory: true);
        link = folder.Link;
        return folder.Exists ? path : null;
    }

    // Without readable settings there is no layout, so nothing says where Open Forge is installed.
    private static StripFinding SettingsProblem(CliWorkspace workspace, WorkspaceLayoutRead read)
        => StripWorkspacePath.Read(workspace.LexicalRoot, WorkspaceSettingsDefinitions.RelativePath, directory: false).Link is { } link
            ? StripResultFactory.Error(StripFindingCode.WorkspaceUnavailable,
                $"'{link}' is a link, so Open Forge can't read what it installed. Replace the link with what it leads to and run the command again.", link)
            : StripResultFactory.Unreadable(WorkspaceSettingsDefinitions.RelativePath, read.Settings.Cause);

    private static StripPlanBuild Stop(StripRequest request, CliSemanticStatus status, StripFinding finding)
        => new(StripResultFactory.Stop(request, status, finding), null);

    private enum EffectStage
    {
        Create,
        Replace,
        Delete,
        StateDelete,
    }

    private sealed record PlannedEffect(EffectStage Stage, PlannedFileChange Change, FileStateSnapshot Before);

    private sealed record PlannedLine(StripPlanEntry Entry, ImmutableArray<PlannedEffect> Effects)
    {
        internal bool IsOwnershipLock => Entry.Path.EndsWith("/" + WorkspaceLayoutNames.OwnershipFileName, StringComparison.Ordinal);

        internal PlannedLine WithName(bool named) => this with { Entry = Entry with { Named = named } };

        internal static PlannedLine Delete(StripRemoval removal)
            => new(new StripPlanEntry
            {
                Action = StripPlanAction.Delete,
                Path = removal.Path,
                Reason = removal.Reason,
                Parts = removal.Reason == StripPlanReason.Strip ? [StripRewritePart.Entrypoints] : [],
                Before = removal.Before.ContentHash,
                Named = removal.Named,
            }, [new(removal.Reason == StripPlanReason.State ? EffectStage.StateDelete : EffectStage.Delete,
                PlannedFileChange.Delete(removal.Before.Expectation), removal.Before)]);

        internal static PlannedLine Rewrite(string path, StripPlanReason reason, ImmutableArray<StripRewritePart> parts, FileStateSnapshot before, ImmutableArray<byte> after)
            => new(new StripPlanEntry
            {
                Action = StripPlanAction.Rewrite,
                Path = path,
                Reason = reason,
                Parts = parts,
                Before = before.ContentHash,
                After = FileExpectation.Hash(after.AsSpan()),
            }, [new(EffectStage.Replace, PlannedFileChange.Replace(before.Expectation, after.AsSpan()), before)]);

        internal static PlannedLine Move(string path, string to, ImmutableArray<StripRewritePart> parts, FileStateSnapshot before, ImmutableArray<byte> after, string destination)
            => new(new StripPlanEntry
            {
                Action = StripPlanAction.Move,
                Path = path,
                To = to,
                Reason = StripPlanReason.Flatten,
                Parts = parts,
                Before = before.ContentHash,
                After = FileExpectation.Hash(after.AsSpan()),
            },
            [
                new(EffectStage.Create, PlannedFileChange.Create(FileExpectation.Missing(destination), after.AsSpan()), FileStateSnapshot.Missing(destination)),
                new(EffectStage.Delete, PlannedFileChange.Delete(before.Expectation), before),
            ]);
    }
}
