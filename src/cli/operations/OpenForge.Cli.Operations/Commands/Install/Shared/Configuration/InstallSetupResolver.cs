using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Install.Models.Configuration;
using OpenForge.Cli.Core.Commands.Install.Models.Planning;
using OpenForge.Cli.Core.Commands.Install.Models.Request;
using OpenForge.Cli.Core.Commands.Install.Models.Result;
using OpenForge.Cli.Core.Commands.Install.Shared.Planning;
using OpenForge.Cli.Core.Framework.Distribution.Models;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Shared.Observation;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings.Shared.Observation;
using OpenForge.Cli.Core.Framework.Settings.Shared.Planning;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Shell.Interaction.Models;

namespace OpenForge.Cli.Core.Commands.Install.Shared.Configuration;

internal sealed class InstallSetupResolver(PhysicalPathResolver paths, InstallSetupInteraction? interaction)
{
    private readonly InstallTargetReader _reader = new(paths);

    internal async ValueTask<InstallSetupResolution> ResolveAsync(InstallRequest request, CancellationToken token)
    {
        var selection = request.RequestedMainRoot is null ? null
            : await new InstallLayoutPlanner(paths).ReadAsync(request, token).ConfigureAwait(false);
        if (selection?.Boundary is { } layoutBoundary) return Stopped(layoutBoundary.Code, layoutBoundary.Cause);
        var layoutRead = selection?.Observation ?? await new WorkspaceLayoutReader(paths).ReadAsync(request.Workspace, token).ConfigureAwait(false);
        var settings = layoutRead.Settings.ForEdit();
        if (layoutRead.Layout is not { } layout)
            return Stopped(settings.State == WorkspaceSettingsReadState.Invalid ? InstallFindingCode.InvalidInput : InstallFindingCode.LifecycleUnavailable,
                settings.Cause ?? "Workspace layout is unavailable for setup selection.");
        var loader = await _reader.ReadAsync(request.Workspace, layout.LoaderPath, token).ConfigureAwait(false);
        token.ThrowIfCancellationRequested();
        if (loader.State is not (InstallTargetReadState.Missing or InstallTargetReadState.File))
            return Stopped(ReadTargetCode(loader), loader.Cause ?? "The loader is unsafe or unavailable for setup selection.");
        var ownership = layoutRead.Ownership;
        if (request.Setup?.Configure == true && ownership.State is not (WorkspaceOwnershipReadState.Absent or WorkspaceOwnershipReadState.Complete))
            return Stopped(ownership.State == WorkspaceOwnershipReadState.Unavailable ? InstallFindingCode.LifecycleUnavailable : InstallFindingCode.LifecycleBlocked, ownership.Cause ?? "Ownership is unavailable for setup selection.");
        var installed = loader.State == InstallTargetReadState.File || ownership.Document.Framework is not null;
        if (request.Setup is { Preset: not null, Configure: false } && installed)
            return Stopped(InstallFindingCode.InvalidInput, "An explicit preset on an installed workspace requires --configure.");


        if (settings.State is not (WorkspaceSettingsReadState.Absent or WorkspaceSettingsReadState.Complete))
            return Stopped(settings.State == WorkspaceSettingsReadState.Invalid ? InstallFindingCode.InvalidInput : InstallFindingCode.LifecycleUnavailable, settings.Cause ?? "Workspace settings are unavailable for setup selection.");
        var canPrompt = request.AllowsInteractiveConfirmation && !request.Automatic && !request.IsDryRun && interaction is not null;
        var requestedMainRoot = request.RequestedMainRoot;
        if (selection?.IntendedLayout is { } intended) layout = intended;
        if (layoutRead.State == WorkspaceLayoutReadState.Uninstalled && requestedMainRoot is null && canPrompt && interaction is { } rootInteraction)
        {
            var question = new InstallMainRootQuestion(layout.MainRoot);
            var reply = await rootInteraction.MainRoot(question, new(true), token).ConfigureAwait(false);
            if (reply.State == CliPromptState.Cancelled) return new(null, Cancelled: true);
            if (reply.State == CliPromptState.Answered)
            {
                if (!question.IsValidAnswer(reply.Value))
                    return Stopped(InstallFindingCode.InvalidInput, "The context folder must be a canonical workspace-relative content directory.");
                if (reply.Value != layout.MainRoot) requestedMainRoot = reply.Value;
                layout = WorkspaceLayout.Create(request.Workspace, reply.Value);
            }
        }
        string? outsideRoute = null;
        if (layoutRead.State == WorkspaceLayoutReadState.Uninstalled && canPrompt && interaction?.OutsideRoute is { } outsideInteraction)
        {
            var question = new InstallOutsideRouteQuestion(layout.MainRoot);
            var reply = await outsideInteraction(question, new(true), token).ConfigureAwait(false);
            if (reply.State == CliPromptState.Cancelled) return new(null, Cancelled: true);
            if (reply.State == CliPromptState.Answered && !InstallOutsideRouteQuestion.IsSkip(reply.Value))
            {
                if (!question.IsValidAnswer(reply.Value))
                    return Stopped(InstallFindingCode.InvalidInput, "The docs folder must be a canonical workspace-relative folder outside the context folder and .agents.");
                // Folder Include admits only an existing directory. Checking here stops before any plan, so a missing
                // folder never leaves an installed Framework with a registration that cannot happen.
                if (!Directory.Exists(Path.Combine(request.Workspace.LexicalRoot, reply.Value)))
                    return Stopped(InstallFindingCode.InvalidInput, $"The docs folder '{reply.Value}' does not exist. Create it first, or leave the answer empty and run route include later.");
                outsideRoute = reply.Value;
            }
        }
        // A fresh Install keeps an unmanaged file already at the guide path, such as a docs folder's own README, and
        // leaves the optional guide out. --force keeps the explicit replacement path for that occupant.
        string? keptGuide = null;
        if (!installed && !request.Force && !WorkspaceRemovals.IsPathRemoved(layout, layout.HumanGuidePath, settings.Document))
        {
            var guide = await _reader.ReadAsync(request.Workspace, layout.HumanGuidePath, token).ConfigureAwait(false);
            if (guide.State == InstallTargetReadState.File) keptGuide = layout.HumanGuidePath;
        }
        var form = InstallFrontmatterResolver.Resolve(request.Setup, settings, installed, canPrompt);
        if (form.Boundary is { } formBoundary) return new(null, formBoundary);
        if (request.Setup?.Preset is null &&
            ((installed && request.Setup?.Configure != true) || !canPrompt || request.Setup is { Configure: true, Frontmatter: not null }))
            return new(null)
            {
                RequestedMainRoot = requestedMainRoot,
                OutsideRoute = outsideRoute,
                KeptGuide = keptGuide,
                Frontmatter = form.Selection,
                Recap = !installed ? new(false, InstallPreset.FullCore, CurrentRoutes(layout, settings, []), []) { OutsideRoute = outsideRoute } : null,
            };
        var ignore = await _reader.ReadAsync(request.Workspace, InstallIgnoreSection.Path, token).ConfigureAwait(false);
        if (ignore.Snapshot is not { } ignoreSnapshot)
            return Stopped(ReadTargetCode(ignore), ignore.Cause ?? "The Git-ignore file is unsafe or unavailable.");
        ImmutableArray<string> ignored;
        try { ignored = InstallIgnoreSection.Read(ignoreSnapshot.Bytes.AsSpan(), layout); }
        catch (Exception exception) when (exception is InvalidDataException or DecoderFallbackException)
        { return Stopped(InstallFindingCode.TargetUnsafe, exception.Message); }

        var previousRoutes = installed ? CurrentRoutes(layout, settings, ignored) : [];

        var preset = request.Setup?.Preset;
        if (preset is null && canPrompt && interaction is { } presetInteraction)
        {
            var reply = await presetInteraction.Preset(installed ? InstallPreset.Custom : InstallPreset.Minimal, new(true), token).ConfigureAwait(false);
            if (reply.State == CliPromptState.Cancelled) return new(null, Cancelled: true);
            if (reply.State == CliPromptState.Answered) preset = reply.Value;
            else canPrompt = false;
        }
        if (preset is null)
        {
            return await ResolveFrontmatterAsync(null).ConfigureAwait(false);
        }

        var rows = InstallConfigurationChoices.Defaults(preset.Value).ToDictionary(row => row.Id, row => row.Action, StringComparer.Ordinal);
        if (preset == InstallPreset.Custom && installed)
        {
            foreach (var row in previousRoutes) rows[row.Id] = row.Action;
        }
        var overrides = request.Setup?.Overrides ?? [];
        foreach (var row in overrides)
        {
            _ = InstallConfigurationChoices.Name(row.Action);
            rows[row.Id] = row.Action;
        }
        if (preset == InstallPreset.Custom && canPrompt && interaction is { } prompts)
        {
            var fixedIds = overrides.Select(row => row.Id).ToImmutableArray();
            var locks = overrides.Select(row => new InstallRouteLock(Id: row.Id, Action: InstallConfigurationChoices.Name(row.Action))).ToImmutableArray();
            var question = new InstallRouteQuestion(Materialize(rows), locks, installed);
            var reply = await prompts.Routes(question, new(true), token).ConfigureAwait(false);
            if (reply.State != CliPromptState.Answered) return new(null, Cancelled: true);
            var selected = reply.Value;
            if (selected.IsDefault || selected.Length != rows.Count
                || selected.Select(row => row.Id).Distinct(StringComparer.Ordinal).Count() != rows.Count
                || selected.Any(row => !rows.ContainsKey(row.Id)
                    || !Enum.IsDefined(row.Action) || fixedIds.Contains(row.Id, StringComparer.Ordinal) && rows[row.Id] != row.Action))
                throw new InvalidOperationException("Setup must return every Custom row once and preserve explicit route choices.");
            foreach (var row in selected)
            {
                rows[row.Id] = row.Action;
            }
        }
        return await ResolveFrontmatterAsync(new(request.Setup?.Configure == true, preset.Value, Materialize(rows))).ConfigureAwait(false);

        async ValueTask<InstallSetupResolution> ResolveFrontmatterAsync(InstallConfiguration? configuration)
        {
            var resolved = InstallFrontmatterResolver.Resolve(request.Setup, settings, installed, canPrompt);
            if (resolved.Boundary is { } boundary) return new(null, boundary);
            if (resolved.Question is { } question && interaction is { } prompts)
            {
                var answer = await prompts.Frontmatter(question, new(true), token).ConfigureAwait(false);
                if (answer.State == CliPromptState.Cancelled) return new(null, Cancelled: true);
                if (answer.State == CliPromptState.Answered)
                {
                    if (!WorkspaceSettingsDefinitions.TryReadFrontmatter(answer.Value, out var chosen))
                        throw new InvalidOperationException("Setup selected an unavailable frontmatter form.");
                    var setup = request.Setup ?? new(false, null, []);
                    resolved = InstallFrontmatterResolver.Resolve(setup with { Frontmatter = chosen }, settings, installed, canPrompt: false);
                }
                else resolved = InstallFrontmatterResolver.Resolve(request.Setup, settings, installed, canPrompt: false);
            }
            var routes = configuration?.Routes ?? CurrentRoutes(layout, settings, []);
            return new(configuration, resolved.Boundary)
            {
                RequestedMainRoot = requestedMainRoot,
                OutsideRoute = outsideRoute,
                KeptGuide = keptGuide,
                Frontmatter = resolved.Selection,
                Recap = new(request.Setup?.Configure == true, configuration?.Preset ?? InstallPreset.FullCore, routes, previousRoutes) { OutsideRoute = outsideRoute },
            };
        }
    }

    private static InstallSetupResolution Stopped(InstallFindingCode code, string cause) => new(null, new(code, cause));

    private static InstallFindingCode ReadTargetCode(InstallTargetRead read)
        => read.State == InstallTargetReadState.Unavailable ? InstallFindingCode.LifecycleUnavailable : InstallFindingCode.TargetUnsafe;

    private static ImmutableArray<InstallRouteSelection> Materialize(Dictionary<string, InstallRouteAction> rows)
        => InstallConfigurationChoices.RouteIds.Select(id => new InstallRouteSelection(id, rows[id])).ToImmutableArray();

    private static ImmutableArray<InstallRouteSelection> CurrentRoutes(WorkspaceLayout layout, WorkspaceSettingsRead settings, ImmutableArray<string> ignored)
        => InstallConfigurationChoices.RouteIds.Select(id => new InstallRouteSelection(id, CurrentAction(layout, id, settings, ignored))).ToImmutableArray();

    private static InstallRouteAction CurrentAction(WorkspaceLayout layout, string id, WorkspaceSettingsRead settings, ImmutableArray<string> ignored)
    {
        if (WorkspaceRemovals.IsPathRemoved(layout, InstallConfigurationChoices.Entrypoint(layout, id), settings.Document)) return InstallRouteAction.Remove;
        return ignored.Contains(id, StringComparer.Ordinal) ? InstallRouteAction.GitIgnore : InstallRouteAction.Add;
    }
}
