using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Commands.Route.Update.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Update.Models.Request;
using OpenForge.Cli.Core.Commands.Route.Update.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Yaml;
using OpenForge.Cli.Core.Framework.Documents.Yaml.Models;

namespace OpenForge.Cli.Core.Commands.Route.Update.Shared.Planning;

internal sealed class RouteUpdateTargetObserver(
    RouteUpdateSourceSelector sourceSelector,
    RouteUpdateLayerObserver layerObserver,
    MarkdownDocumentParser markdownParser,
    YamlDocumentParser yamlParser)
{
    private readonly RouteUpdateSourceSelector _sourceSelector = sourceSelector;
    private readonly RouteUpdateLayerObserver _layerObserver = layerObserver;
    private readonly MarkdownDocumentParser _markdownParser = markdownParser;
    private readonly YamlDocumentParser _yamlParser = yamlParser;

    private readonly FrameworkDocumentMetadataParser _metadataParser = new();

    internal async ValueTask<RouteUpdateObservationBuild> ObserveAsync(
        RouteUpdateRequest request,
        CancellationToken cancellationToken)
        => await ObserveAsync(request, null, cancellationToken).ConfigureAwait(false);

    internal async ValueTask<RouteUpdateObservationBuild> ObserveAsync(
        RouteUpdateRequest request,
        WorkspaceLayoutRead? retainedLayout,
        CancellationToken cancellationToken)
    {
        var selectionBuild = await _sourceSelector.SelectAsync(request, retainedLayout, cancellationToken)
            .ConfigureAwait(false);
        if (selectionBuild.Selection is not { } selection)
        {
            return RouteUpdateObservationBuild.Stop(
                selectionBuild.Boundary
                    ?? throw new InvalidOperationException(
                        "An incomplete Route Update source selection requires one boundary."));
        }

        var operation = selection.Request;
        var target = selection.Target;
        var source = selection.Source;
        var targetLayerBuild = await _layerObserver.ObserveAsync(
                new RouteUpdateLayerObservationInput
                {
                    Workspace = operation.Workspace,
                    Layer = source.Base,
                    LayoutRead = selection.LayoutRead,
                },
                cancellationToken)
            .ConfigureAwait(false);
        if (targetLayerBuild.Layer is not { } targetLayer)
        {
            return FromLayerFailure(selection, targetLayerBuild);
        }

        var text = targetLayer.Text;
        var markdown = _markdownParser.Parse(text);
        if (markdown.Frontmatter.State == MarkdownFrontmatterState.Unavailable)
        {
            return Stop(selection, RouteUpdateFindingCode.FrontmatterUnsafe,
                "The selected source does not expose one complete leading frontmatter block.");
        }

        YamlDocumentFacts? yaml = null;
        if (markdown.Frontmatter.YamlSpan is { } yamlSpan)
        {
            yaml = _yamlParser.Parse(text[yamlSpan.Start..yamlSpan.End]);
            if (yaml.State != YamlDocumentState.Complete)
            {
                return Stop(selection, RouteUpdateFindingCode.FrontmatterUnsafe,
                    "The selected source frontmatter is not complete parsed YAML.");
            }
        }

        var metadata = yaml is null
            ? _metadataParser.Parse(markdown, FrameworkMetadataReadScope.RoutedSource)
            : _metadataParser.Read(yaml, FrameworkMetadataReadScope.RoutedSource);
        // A page that has no usable tag or description yet needs it in the same update.
        var needed = new List<string>();
        if (metadata.ObservedDescription is null && !operation.Patch.Description.Requested) needed.Add("--description");
        if (metadata.ObservedTags.IsEmpty && !operation.Patch.Tags.Requested) needed.Add("--tag");
        if (metadata.HasUnusableField && needed.Count > 0)
            return Stop(selection, RouteUpdateFindingCode.InvalidPatch,
                $"Add {string.Join(" and ", needed)} to this command. The page has no usable value there yet.");

        WorkspaceSettingsRead? settings = null;
        if (metadata.Syntax.AuthoredForm is null)
        {
            if (source.Base.Form == SourceDocumentForm.ReadmeEntrypoint)
            {
                return Stop(selection, RouteUpdateFindingCode.InvalidPatch,
                    "Open Forge doesn't add metadata to a README. Change its line in the list that shows it, or add frontmatter yourself.");
            }

            if (!operation.Patch.Description.Requested || !operation.Patch.Tags.Requested
                || string.IsNullOrWhiteSpace(operation.Patch.Description.Value)
                || operation.Patch.Tags.Values.IsEmpty)
            {
                return Stop(selection, RouteUpdateFindingCode.InvalidPatch,
                    "The intended document requires complete description and tag metadata.");
            }

            settings = selection.LayoutRead.Settings;
            if (settings.State is WorkspaceSettingsReadState.Invalid or WorkspaceSettingsReadState.Unavailable)
            {
                return Stop(selection, RouteUpdateFindingCode.FrontmatterUnsafe,
                    settings.Cause ?? "Workspace settings are unavailable for metadata creation.");
            }
        }

        RouteUpdateObservedLayer? overwriteLayer = null;
        if (source.Overwrite is { } overwrite)
        {
            var overwriteBuild = await _layerObserver.ObserveAsync(
                    new RouteUpdateLayerObservationInput
                    {
                        Workspace = operation.Workspace,
                        Layer = overwrite,
                        LayoutRead = selection.LayoutRead,
                    },
                    cancellationToken)
                .ConfigureAwait(false);
            if (overwriteBuild.Layer is not { } observedOverwrite)
            {
                return FromLayerFailure(selection, overwriteBuild);
            }

            overwriteLayer = observedOverwrite;
        }

        return RouteUpdateObservationBuild.Complete(
            new RouteUpdateObservation
            {
                Request = operation,
                LayoutRead = selection.LayoutRead,
                Target = target,
                Catalogue = selection.Catalogue,
                TargetSource = source,
                TargetSnapshot = targetLayer.Snapshot,
                SupportingSnapshots = selection.SupportingSnapshots,
                OverwriteSnapshot = overwriteLayer?.Snapshot,
                TargetText = text,
                Markdown = markdown,
                Frontmatter = yaml,
                Metadata = metadata,
                MetadataSettings = settings,
            });
    }

    private static RouteUpdateObservationBuild FromLayerFailure(
        RouteUpdateSourceSelection selection,
        RouteUpdateObservedLayerBuild build)
        => RouteUpdateObservationBuild.Stop(
            RouteUpdateObservationBoundaryProjector.Stop(
                new RouteUpdateObservationBoundaryInput
                {
                    Request = selection.Request,
                    Target = selection.Target,
                    Code = build.FailureCode
                        ?? throw new InvalidOperationException(
                            "An incomplete layer observation requires one finding code."),
                    Cause = build.FailureCause
                        ?? throw new InvalidOperationException(
                            "An incomplete layer observation requires one cause."),
                    IsIncomplete = build.IsIncomplete,
                }));

    private static RouteUpdateObservationBuild Stop(
        RouteUpdateSourceSelection selection,
        RouteUpdateFindingCode code,
        string cause)
        => RouteUpdateObservationBuild.Stop(
            RouteUpdateObservationBoundaryProjector.Stop(
                new RouteUpdateObservationBoundaryInput
                {
                    Request = selection.Request,
                    Target = selection.Target,
                    Code = code,
                    Cause = cause,
                    IsIncomplete = false,
                }));
}
