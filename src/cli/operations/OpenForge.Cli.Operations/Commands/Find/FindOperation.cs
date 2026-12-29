using OpenForge.Cli.Core.Commands.Find.Models.Matching;
using OpenForge.Cli.Core.Commands.Find.Models.Operation;
using OpenForge.Cli.Core.Commands.Find.Models.Presentation;
using OpenForge.Cli.Core.Commands.Find.Models.Projection;
using OpenForge.Cli.Core.Commands.Find.Models.Request;
using OpenForge.Cli.Core.Commands.Find.Models.Result;
using OpenForge.Cli.Core.Commands.Find.Models.Documents;
using OpenForge.Cli.Core.Commands.Find.Models.Selection;
using OpenForge.Cli.Core.Commands.Find.Shared.Application;
using OpenForge.Cli.Core.Commands.Find.Shared.Documents;
using OpenForge.Cli.Core.Commands.Find.Shared.Matching;
using OpenForge.Cli.Core.Commands.Find.Shared.Projection;
using OpenForge.Cli.Core.Commands.Find.Shared.Selection;
using OpenForge.Cli.Core.Commands.Find.Shared.Result;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Reading;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;

namespace OpenForge.Cli.Core.Commands.Find;

internal sealed class FindOperation(
    FindSourceResolver sourceResolver,
    FindLayerInspector layerInspector,
    FindMatcher matcher,
    FindProjectionBuilder projectionBuilder,
    FindApplicabilityResolver applicabilityResolver,
    FindResultBuilder resultBuilder)
{
    private readonly FindSourceResolver _sourceResolver = sourceResolver;
    private readonly FindLayerInspector _layerInspector = layerInspector;
    private readonly FindMatcher _matcher = matcher;
    private readonly FindProjectionBuilder _projectionBuilder = projectionBuilder;
    private readonly FindApplicabilityResolver _applicabilityResolver = applicabilityResolver;
    private readonly FindResultBuilder _resultBuilder = resultBuilder;

    internal ValueTask<FindResult> ExecuteAsync(
        FindRequest request,
        CancellationToken cancellationToken)
        => ExecuteCoreAsync(request, cancellationToken);

    private async ValueTask<FindResult> ExecuteCoreAsync(
        FindRequest request,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestEcho = new FindRequestEcho(
            request.Workspace,
            request.UniverseFilter,
            request.NormalizedWorkingPaths,
            request.Query,
            request.Presentation);
        var inspections = new List<FindLayerInspectionFacts>();
        var matches = new List<FindMatch>();
        var projections = new List<FindProjection>();
        var findings = new List<FindFinding>();
        var projectionRequested = request.Presentation.Content.Effective.Count != 0;
        var matchingCoverage = FindCoverageState.NotStarted;
        var projectionCoverage = projectionRequested
            ? FindProjectionCoverageState.NotStarted
            : FindProjectionCoverageState.NotRequested;
        SourceReadSession? sourceSession = null;
        FindUniverseResolution? universeResolution = null;
        FindUniverse? universe = null;
        FindMatchingFacts? matchingFacts = null;
        SourceRouteFacts? applicabilityRouteFacts = null;
        SourceRouteFacts? projectionRouteFacts = null;
        FindTerminalEvent? terminalEvent = null;

        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            sourceSession = await _sourceResolver
                .ReadAsync(request.Workspace, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            terminalEvent = CreateInterruptedEvent();
            matchingCoverage = FindCoverageState.Interrupted;
        }
        catch (WorkspaceLayoutException exception)
        {
            findings.Add(FindResultFindingBuilder.CreateAggregateFinding(FindFindingCode.OperationFailed, exception.Message));
            terminalEvent = CreateFailedEvent();
            matchingCoverage = FindCoverageState.Failed;
        }
        catch (Exception)
        {
            terminalEvent = CreateFailedEvent();
            matchingCoverage = FindCoverageState.Failed;
        }

        if (terminalEvent is null)
        {
            if (sourceSession is null)
            {
                terminalEvent = CreateFailedEvent();
                matchingCoverage = FindCoverageState.Failed;
            }
            else
            {
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    _sourceResolver.ProbePairedOverwritePaths(request, sourceSession, cancellationToken);
                    universeResolution = _sourceResolver.ResolveUniverse(
                        new FindUniverseInput(request, sourceSession));
                    universe = universeResolution.Universe;
                    findings.AddRange(universeResolution.Findings);

                    if (sourceSession.Catalogue.IsCancelled
                        || universeResolution.Findings.Any(
                            finding => finding.Code == FindFindingCode.Interrupted))
                    {
                        terminalEvent = CreateInterruptedEvent();
                        matchingCoverage = FindCoverageState.Interrupted;
                    }
                    else
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                    }
                }
                catch (OperationCanceledException)
                {
                    terminalEvent = CreateInterruptedEvent();
                    matchingCoverage = FindCoverageState.Interrupted;
                }
                catch (Exception)
                {
                    terminalEvent = CreateFailedEvent();
                    matchingCoverage = FindCoverageState.Failed;
                }
            }
        }

        if (universe is not null && terminalEvent is null)
        {
            terminalEvent = await InspectSelectedLayers(
                request,
                universeResolution
                    ?? throw new InvalidOperationException("A Find universe resolution is required for selected-layer inspection."),
                sourceSession
                    ?? throw new InvalidOperationException("A Find source context is required for selected-layer inspection."),
                inspections,
                cancellationToken);
        }

        var terminalBeforeMatching = terminalEvent;
        if (universe is not null
            && (terminalEvent is null || inspections.Count != 0))
        {
            try
            {
                matchingFacts = _matcher.Match(new FindMatchingInput(request, universe, inspections));
                matches.AddRange(matchingFacts.Matches);
                findings.AddRange(matchingFacts.Findings);
                matchingCoverage = terminalBeforeMatching is null
                    ? matchingFacts.Coverage
                    : ReadTerminalCoverage(terminalBeforeMatching);
            }
            catch (OperationCanceledException)
            {
                terminalEvent ??= CreateInterruptedEvent();
                matchingCoverage = ReadTerminalCoverage(terminalEvent);
            }
            catch (Exception)
            {
                terminalEvent ??= CreateFailedEvent();
                matchingCoverage = ReadTerminalCoverage(terminalEvent);
            }
        }
        else if (terminalEvent is not null && matchingCoverage == FindCoverageState.NotStarted)
        {
            matchingCoverage = ReadTerminalCoverage(terminalEvent);
        }

        var applicabilityRouteFactsNeeded = matches.Count != 0
            && (request.WorkingPaths.Count != 0
                || request.Presentation.EffectiveView >= OpenForge.Cli.Core.Shell.Definitions.CliDetail.Standard);
        if (terminalEvent is null
            && applicabilityRouteFactsNeeded
            && !cancellationToken.IsCancellationRequested)
        {
            try
            {
                var establishedSourceSession = sourceSession
                    ?? throw new InvalidOperationException("A Find source context is required for route facts.");
                applicabilityRouteFacts = await _sourceResolver
                    .ReadRouteFactsAsync(
                        new FindRouteFactsInput(
                            establishedSourceSession,
                            establishedSourceSession.Catalogue.SelectAll()),
                        cancellationToken)
                    .ConfigureAwait(false);
                if (applicabilityRouteFacts.IsCancelled)
                {
                    terminalEvent = CreateInterruptedEvent();
                }
            }
            catch (OperationCanceledException)
            {
                terminalEvent = CreateInterruptedEvent();
            }
            catch (Exception)
            {
                applicabilityRouteFacts = null;
                terminalEvent = CreateFailedEvent();
                matchingCoverage = ReadTerminalCoverage(terminalEvent);
            }
        }

        var metadataProjectionRequested = matches.Count != 0
            && request.Presentation.Content.Effective.Any(
                part => part.Kind == FindContentPartKind.Metadata);
        if (terminalEvent is null
            && metadataProjectionRequested
            && !cancellationToken.IsCancellationRequested)
        {
            if (applicabilityRouteFacts is not null)
            {
                // Applicability route facts cover metadata for the filtered universe too.
                projectionRouteFacts = applicabilityRouteFacts;
            }
            else
            {
                try
                {
                    var establishedSourceSession = sourceSession
                        ?? throw new InvalidOperationException("A Find source context is required for route facts.");
                    projectionRouteFacts = await _sourceResolver
                        .ReadRouteFactsAsync(
                            new FindRouteFactsInput(
                                establishedSourceSession,
                                establishedSourceSession.Catalogue.SelectAll()),
                            cancellationToken)
                        .ConfigureAwait(false);
                    if (projectionRouteFacts.IsCancelled)
                    {
                        terminalEvent = CreateInterruptedEvent();
                    }
                }
                catch (OperationCanceledException)
                {
                    terminalEvent = CreateInterruptedEvent();
                }
                catch (Exception)
                {
                    projectionRouteFacts = null;
                }
            }
        }

        if (terminalEvent is null
            && matchingFacts is not null
            && matches.Count != 0
            && (request.WorkingPaths.Count != 0 || applicabilityRouteFacts is not null))
        {
            try
            {
                var evaluation = await _applicabilityResolver
                    .EvaluateAsync(
                        request,
                        sourceSession ?? throw new InvalidOperationException("A Find source context is required for applicability."),
                        applicabilityRouteFacts,
                        matches,
                        inspections,
                        cancellationToken)
                    .ConfigureAwait(false);
                matches.Clear();
                matches.AddRange(evaluation.Matches);
                AddDistinctFindings(findings, evaluation.Findings);
            }
            catch (OperationCanceledException)
            {
                terminalEvent = CreateInterruptedEvent();
            }
            catch (Exception)
            {
                terminalEvent = CreateFailedEvent();
            }
        }

        if (terminalEvent is null && cancellationToken.IsCancellationRequested)
        {
            terminalEvent = CreateInterruptedEvent();
            if (matchingCoverage == FindCoverageState.NotStarted)
            {
                matchingCoverage = FindCoverageState.Interrupted;
            }
        }

        if (universe is not null && matchingFacts is not null && projectionRequested)
        {
            if (terminalEvent is null && cancellationToken.IsCancellationRequested)
            {
                terminalEvent = CreateInterruptedEvent();
            }

            try
            {
                var projectionFacts = _projectionBuilder.Build(
                    new FindProjectionInput(
                        request,
                        universe,
                        inspections,
                        matches,
                        projectionRouteFacts));
                projections.AddRange(projectionFacts.Projections);
                findings.AddRange(projectionFacts.Findings);
                projectionCoverage = projectionFacts.Coverage;
            }
            catch (OperationCanceledException)
            {
                terminalEvent ??= CreateInterruptedEvent();
                projectionCoverage = ReadTerminalProjectionCoverage(terminalEvent);
            }
            catch (Exception)
            {
                terminalEvent ??= CreateFailedEvent();
                projectionCoverage = ReadTerminalProjectionCoverage(terminalEvent);
            }
        }

        var resultInput = new FindResultInput(
            requestEcho,
            universe,
            inspections,
            matches,
            projections,
            findings,
            new FindStageCompletion(matchingCoverage, projectionCoverage),
            terminalEvent);
        return _resultBuilder.Build(resultInput) with
        {
            CustomMainRoot = sourceSession?.Layout is { IsDefault: false } layout ? layout.MainRoot : null,
        };
    }

    private async ValueTask<FindTerminalEvent?> InspectSelectedLayers(
        FindRequest request,
        FindUniverseResolution universeResolution,
        SourceReadSession sourceSession,
        ICollection<FindLayerInspectionFacts> inspections,
        CancellationToken cancellationToken)
    {
        foreach (var source in universeResolution.Selection.Sources)
        {
            foreach (var layer in ReadLayers(source))
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    return CreateInterruptedEvent();
                }

                try
                {
                    var inspection = await _layerInspector
                        .InspectAsync(
                            new FindLayerInspectionInput(
                                source,
                                sourceSession.DocumentReader,
                                layer),
                            cancellationToken)
                        .ConfigureAwait(false);
                    inspections.Add(inspection);
                }
                catch (OperationCanceledException)
                {
                    return CreateInterruptedEvent();
                }
                catch (Exception)
                {
                    return CreateFailedEvent();
                }

                if (cancellationToken.IsCancellationRequested
                    || inspections.Last().Findings.Any(
                        finding => finding.Code == FindFindingCode.Interrupted))
                {
                    return CreateInterruptedEvent();
                }
            }
        }

        return null;
    }

    private static IEnumerable<SourceLayer> ReadLayers(SourceLogicalSource source)
    {
        yield return source.Base;
        if (source.Overwrite is { } overwrite)
        {
            yield return overwrite;
        }
    }

    private static FindTerminalEvent CreateInterruptedEvent()
        => new(
            FindTerminalEventKind.Interrupted,
            "The Find invocation was cancelled.");

    private static FindTerminalEvent CreateFailedEvent()
        => new(
            FindTerminalEventKind.Failed,
            "An unexpected failure prevented Find from completing.");

    private static void AddDistinctFindings(
        ICollection<FindFinding> findings,
        IEnumerable<FindFinding> additions)
    {
        foreach (var finding in additions)
        {
            if (!findings.Any(existing => existing.Code == finding.Code
                    && string.Equals(existing.Source?.Id, finding.Source?.Id, StringComparison.Ordinal)
                    && string.Equals(existing.Source?.Path, finding.Source?.Path, StringComparison.Ordinal)
                    && existing.Layer == finding.Layer
                    && string.Equals(existing.Path, finding.Path, StringComparison.Ordinal)
                    && string.Equals(existing.Region?.Name, finding.Region?.Name, StringComparison.Ordinal)))
            {
                findings.Add(finding);
            }
        }
    }

    private static FindCoverageState ReadTerminalCoverage(FindTerminalEvent terminalEvent)
        => terminalEvent.Kind switch
        {
            FindTerminalEventKind.Failed => FindCoverageState.Failed,
            FindTerminalEventKind.Interrupted => FindCoverageState.Interrupted,
            _ => throw new ArgumentOutOfRangeException(
                nameof(terminalEvent),
                terminalEvent.Kind,
                "The Find terminal event kind is not defined."),
        };

    private static FindProjectionCoverageState ReadTerminalProjectionCoverage(
        FindTerminalEvent terminalEvent)
        => terminalEvent.Kind switch
        {
            FindTerminalEventKind.Failed => FindProjectionCoverageState.Failed,
            FindTerminalEventKind.Interrupted => FindProjectionCoverageState.Interrupted,
            _ => throw new ArgumentOutOfRangeException(
                nameof(terminalEvent),
                terminalEvent.Kind,
                "The Find terminal event kind is not defined."),
        };
}
