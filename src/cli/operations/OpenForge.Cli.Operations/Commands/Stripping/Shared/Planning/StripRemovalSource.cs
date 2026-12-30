using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Distribution.Operational;
using OpenForge.Cli.Core.Framework.Distribution.Operational.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Extensions;
using OpenForge.Cli.Core.Framework.Extensions.Operational;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.OperationalContributors.Models;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

/// <summary>
/// Selects what uninstall removes before the parts plan their edits. Uninstall and export share this
/// selection. The uninstall Interface and Behavior contracts define the targets, kept files and state.
/// A target it can't judge stays and says why. Only an unreadable installation record or an attached Library stops it.
/// </summary>
internal sealed class StripRemovalSource(PhysicalPathResolver resolver)
{
    private const string CurrentDirectoryPrefix = "./";

    internal async ValueTask<StripRemovalSet> ReadAsync(StripRemovalInput input, CancellationToken cancellationToken)
    {
        var ownership = input.LayoutRead.Ownership;
        if (ownership.State is WorkspaceOwnershipReadState.Invalid or WorkspaceOwnershipReadState.Unavailable)
        {
            return Stop(StripResultFactory.Unreadable(OwnershipPath, ownership.Cause));
        }

        if (ownership.Document.Libraries.FirstOrDefault() is { } library)
        {
            return Stop(StripResultFactory.Error(StripFindingCode.LibraryAttached, $"Library '{library.Id}' is attached. Detach it first.") with { Identifier = library.Id });
        }

        var selection = new Selection(input.Request.Workspace.LexicalRoot, input.Request.RemoveEdited.ToLookup(Normalize, StringComparer.Ordinal));
        foreach (var target in await ReadTargetsAsync(input.LayoutRead, cancellationToken).ConfigureAwait(false))
        {
            var named = selection.IsNamed(target.Path);
            if (!selection.SkipsLink(target.Path) && IsCopied(input, target.Path))
            {
                await SelectAsync(input, target, named, selection, cancellationToken).ConfigureAwait(false);
            }
        }

        var owned = ownership.State != WorkspaceOwnershipReadState.Absent;
        if (owned || input.Request.Includes(StripPart.Entrypoints))
        {
            SelectEntrypoints(input, owned, selection);
        }

        // A copy takes nothing away from the project, so an export needs no such line.
        if (input.Request is { Command: StripCommandKind.Uninstall, RemovesDescriptions: true }
            && selection.Lists.Keys.Where(input.Lists.RepeatsMetadata.Contains).ToArray() is { Length: > 0 } lists)
        {
            selection.Findings.Add(StripResultFactory.LastDescriptions(lists));
        }

        if (selection.Unused is { } unused)
        {
            return Stop(StripResultFactory.Error(StripFindingCode.InvalidInput, StripResultFactory.Cannot(input.Request.Command,
                $"'{unused}' is not a file or section Open Forge manages here.")));
        }

        foreach (var path in owned ? [SettingsPath, OwnershipPath] : Array.Empty<string>())
        {
            if (selection.SkipsLink(path) || !IsCopied(input, path)) continue;
            var snapshot = await input.Read(path, cancellationToken).ConfigureAwait(false);
            if (snapshot is null)
            {
                return Stop(StripResultFactory.Unreadable(path, cause: null));
            }

            if (snapshot.Kind == FileExpectationKind.File)
            {
                selection.Removals[path] = new StripRemoval { Path = path, Reason = StripPlanReason.State, Before = snapshot };
            }
        }

        return new StripRemovalSet
        {
            Removals = [.. selection.Removals.Values],
            Lists = selection.Lists,
            Kept = [.. selection.Kept.OrderBy(kept => kept.Path, StringComparer.Ordinal)],
            Findings = [.. selection.Findings.OrderBy(finding => finding.Path, StringComparer.Ordinal)],
            Linked = [.. selection.Linked],
            Missing = [.. selection.Missing],
            RemovesRuntimeFolder = owned,
        };
    }

    // The Framework comes first, so a path it shares with an Extension counts once.
    private async ValueTask<IReadOnlyList<OwnedTarget>> ReadTargetsAsync(WorkspaceLayoutRead read, CancellationToken cancellationToken)
    {
        var targets = new List<OwnedTarget>();
        if (read.Ownership.Document.Framework is not null)
        {
            var framework = await new FrameworkLifecycleOperationalContributor(resolver, new FrameworkLifecycleTargetReader(resolver))
                .ReadDoctorAsync(read, cancellationToken).ConfigureAwait(false);
            targets.AddRange(framework.Targets.Select(target => target.Target)
                .Where(target => target.Kind != FrameworkManagedTargetKind.GeneratedRegion)
                .Select(target => new OwnedTarget(target.Path, target.State,
                    target.Kind == FrameworkManagedTargetKind.ManagedRegion ? StripPlanReason.RootHost : StripPlanReason.Framework)));
        }

        if (!read.Ownership.Document.Extensions.IsEmpty)
        {
            var extensions = await new ExtensionLifecycleOperationalContributor(resolver, new ExtensionSourceReader(resolver), new ExtensionLifecycleTargetReader(resolver))
                .ReadDoctorAsync(read, cancellationToken).ConfigureAwait(false);
            targets.AddRange(extensions.Targets.Select(target => target.Target)
                .Select(target => new OwnedTarget(target.Path, target.State, StripPlanReason.Extension, target.Owners.FirstOrDefault())));
        }

        return [.. targets.DistinctBy(target => target.Path, StringComparer.Ordinal)];
    }

    private static async ValueTask SelectAsync(StripRemovalInput input, OwnedTarget target, bool named, Selection selection, CancellationToken token)
    {
        if (target.State == OperationalTargetState.Missing)
        {
            selection.Missing.Add(target.Path);
            return;
        }

        if (await input.Read(target.Path, token).ConfigureAwait(false) is not { Kind: FileExpectationKind.File } file)
        {
            selection.Keep(target, StripKeptReason.Unreadable);
            return;
        }

        var source = StripFileReader.TryDecode(file, out var text) ? text : null;
        ImmutableArray<byte>? after = null;
        if (target.Reason == StripPlanReason.RootHost)
        {
            if (source is null)
            {
                selection.Keep(target, StripKeptReason.Unreadable);
                return;
            }

            var section = StripDocumentShapes.RemoveManagedSection(source);
            switch (section.State)
            {
                // The user may have removed the section by hand, or an earlier uninstall rewrote the host and then stopped part way.
                case StripManagedSectionState.Absent:
                    return;
                case StripManagedSectionState.Invalid:
                    selection.Keep(target, StripKeptReason.UnclearSection);
                    return;
                case StripManagedSectionState.Removed:
                    after = section.Bytes;
                    break;
            }
        }

        var kept = ReadKeptReason(input, target, source);
        if (kept is { } reason && !named)
        {
            selection.Keep(target, reason);
            return;
        }

        selection.Removals[target.Path] = new StripRemoval { Path = target.Path, Reason = target.Reason, Before = file, After = after, Named = kept is not null };
        if (target.Path == input.Layout.LoaderPath && source is not null && StripDocumentShapes.ReadIncludedLines(input, source) is { IsEmpty: false } lines)
        {
            selection.Findings.Add(StripResultFactory.IncludedLines(input.Request.Command, target.Path, lines));
        }
    }

    // Null when the target still is what Open Forge installed.
    private static StripKeptReason? ReadKeptReason(StripRemovalInput input, OwnedTarget target, string? source)
        => target.State switch
        {
            // The comparison leaves the Entries list out, so a line the user added there needs its own check.
            OperationalTargetState.Current => target.Reason != StripPlanReason.RootHost && source is not null
                && SourceGeneratedDestinationResolver.IsMarkdown(target.Path)
                && !StripDocumentShapes.HasOnlyGeneratedEntries(input, target.Path, new MarkdownDocumentParser().Parse(source))
                    ? StripKeptReason.OwnEntries : null,
            OperationalTargetState.Unavailable => StripKeptReason.NotCompared,
            _ => StripKeptReason.Differs,
        };

    private static void SelectEntrypoints(StripRemovalInput input, bool owned, Selection selection)
    {
        var stripEntrypoints = input.Request.Includes(StripPart.Entrypoints);
        foreach (var document in input.Documents)
        {
            if (input.LayoutRead.Ownership.Document.HasManagedPath(document.Path) || !input.Lists.IsEntrypoint(document.Path))
            {
                continue;
            }

            // A README never goes, even when only the scaffold's text is left in it.
            if (StripLists.IsReadme(document.Path))
            {
                SelectOwnList(input, document, selection);
                continue;
            }

            var shape = StripDocumentShapes.ReadEntrypoint(input, document);
            if (shape == StripEntrypointShape.Uncertain && input.Lists.IsOwnFile(document.Path) && SelectOwnList(input, document, selection))
            {
                continue;
            }

            var named = shape == StripEntrypointShape.EditedEntries && selection.IsNamed(document.Path);
            if (owned && (named || shape == StripEntrypointShape.Scaffold))
            {
                selection.Removals.Add(document.Path, new StripRemoval { Path = document.Path, Reason = StripPlanReason.Scaffold, Before = document.Snapshot, Named = named });
            }
            else if (stripEntrypoints && shape is StripEntrypointShape.Scaffold or StripEntrypointShape.Navigation)
            {
                selection.Removals.Add(document.Path, new StripRemoval { Path = document.Path, Reason = StripPlanReason.Strip, Before = document.Snapshot });
            }
            else if (stripEntrypoints || shape == StripEntrypointShape.EditedEntries)
            {
                selection.KeepEntrypoint(document.Path, shape == StripEntrypointShape.EditedEntries ? StripKeptReason.OwnEntries : StripKeptReason.Unconfirmed);
            }
        }
    }

    // Index only wrote a section into the user's own file, so nothing else in it can go. False when it has no section.
    private static bool SelectOwnList(StripRemovalInput input, StripDocument document, Selection selection)
    {
        if (StripDocumentShapes.ReadOwnList(input, document) is not { } list)
        {
            return false;
        }

        var named = selection.IsNamed(document.Path);
        if (list.IsGenerated || named)
        {
            selection.Lists.Add(document.Path, new StripListRemoval(list.Edit) { Named = !list.IsGenerated });
        }
        else
        {
            selection.KeepEntrypoint(document.Path, StripKeptReason.OwnEntries, isOwnFile: true);
        }

        return true;
    }

    // Uninstall covers every target. An export only decides about the files it would copy.
    private static bool IsCopied(StripRemovalInput input, string path) => input.Files is null || input.Files.Contains(path);

    private static string SettingsPath => WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.SettingsFileName;

    private static string OwnershipPath => WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.OwnershipFileName;

    private static string Normalize(string value)
    {
        var path = value.Replace('\\', '/');
        return path.StartsWith(CurrentDirectoryPrefix, StringComparison.Ordinal) ? path[CurrentDirectoryPrefix.Length..] : path;
    }

    private static StripRemovalSet Stop(StripFinding finding) => new() { Stop = finding };

    private sealed record OwnedTarget(string Path, OperationalTargetState State, StripPlanReason Reason, string? Extension = null);

    // What the selection has decided so far.
    private sealed class Selection(string root, ILookup<string, string> named)
    {
        private readonly HashSet<string> _used = new(StringComparer.Ordinal);

        // The first --remove-edited value that names nothing Open Forge wrote, as the user spelled it.
        internal string? Unused => named.Where(value => !_used.Contains(value.Key)).SelectMany(value => value).FirstOrDefault();

        internal bool IsNamed(string path)
        {
            if (!named.Contains(path))
            {
                return false;
            }

            _used.Add(path);
            return true;
        }

        internal SortedDictionary<string, StripRemoval> Removals { get; } = new(StringComparer.Ordinal);

        internal SortedDictionary<string, StripListRemoval> Lists { get; } = new(StringComparer.Ordinal);

        internal List<StripKeptFile> Kept { get; } = [];

        internal List<StripFinding> Findings { get; } = [];

        // Managed targets and state files can enter the plan without going through the document inventory.
        internal SortedSet<string> Linked { get; } = new(StringComparer.Ordinal);

        internal List<string> Missing { get; } = [];

        internal bool SkipsLink(string path)
        {
            if (StripWorkspacePath.Read(root, path, directory: false).Link is not { } link)
            {
                return false;
            }

            Linked.Add(link);
            return true;
        }

        internal void Keep(OwnedTarget target, StripKeptReason reason)
            => Keep(new StripKeptFile(target.Path, reason) { Source = target.Reason, Extension = target.Extension },
                reason is StripKeptReason.Differs or StripKeptReason.OwnEntries ? StripFindingCode.EditedKept : StripFindingCode.TargetUnavailable);

        internal void KeepEntrypoint(string path, StripKeptReason reason, bool isOwnFile = false)
            => Keep(new StripKeptFile(path, reason) { IsOwnFile = isOwnFile }, StripFindingCode.EntrypointKept);

        private void Keep(StripKeptFile kept, StripFindingCode code)
        {
            Kept.Add(kept);
            Findings.Add(StripResultFactory.Kept(code, kept));
        }
    }
}
