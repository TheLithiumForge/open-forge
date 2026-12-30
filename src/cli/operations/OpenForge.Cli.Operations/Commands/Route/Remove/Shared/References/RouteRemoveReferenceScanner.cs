using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Result;
using OpenForge.Cli.Core.Commands.Route.Remove.Shared.Planning;
using OpenForge.Cli.Core.Commands.Route.Shared.Models.References;
using OpenForge.Cli.Core.Commands.Route.Shared.References;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Inline;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Mutation.Validation;
using OpenForge.Cli.Core.Framework.Mutation.Validation.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Models.Locations;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Settings.Shared.Planning;
using OpenForge.Cli.Core.Framework.Settings.Shared.Observation;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Settings.Models.Document;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.Core.Commands.Route.Remove.Shared.References;

internal sealed class RouteRemoveReferenceScanner(
    MarkdownDocumentParser markdownParser,
    SourceLinkDestinationResolver destinationResolver,
    FileExpectationValidator expectationValidator)
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private const string AbsenceInterruptedCause = "Route Remove absence reference inspection was interrupted.";
    private readonly MarkdownDocumentParser _markdownParser = markdownParser;
    private readonly SourceLinkDestinationResolver _destinationResolver = destinationResolver;
    private readonly FileExpectationValidator _expectationValidator = expectationValidator;

    internal async ValueTask<RouteRemoveReferenceScanResult> ScanAsync(
        RouteRemoveReferenceScanInput input,
        RouteRemoveCategoryInventory inventory,
        CancellationToken cancellationToken)
    {
        var documents = new List<RouteRemoveReferenceDocumentPlan>();
        var detachments = new List<RouteRemoveReferenceDetachment>();
        var comments = new List<RouteRemoveRemainingComment>();
        var occurrenceCount = 0;
        var removed = RemovedPaths(input.Request, inventory);
        foreach (var sourcePath in input.Catalogue.SelectedPaths)
        {
            var ignoredSource = WorkspaceLinkScope.IgnoresSource(inventory.Settings.Document, sourcePath);
            if (removed.Contains(sourcePath) || ignoredSource && input.Request.Subject.OutsideRoute is null)
            {
                continue;
            }

            if (cancellationToken.IsCancellationRequested)
            {
                return Boundary(input, RouteRemoveFindingCode.Interrupted, CliSemanticStatus.Interrupted,
                    sourcePath, "Route Remove reference inspection was interrupted.");
            }

            if (input.Request.Subject.OutsideRoute is { } selectedBoundary
                && RouteRemoveOutsideBoundaryInspector.Contains(selectedBoundary.DirectoryPath, sourcePath)
                && RouteRemoveOutsideBoundaryInspector.ValidateEffect(input.Request.Subject, sourcePath, cancellationToken) is { } inputCause)
                return Boundary(input, RouteRemoveFindingCode.ReferenceUnsafe, CliSemanticStatus.Blocked, sourcePath, inputCause);
            var read = await ReadDocumentAsync(input, sourcePath, cancellationToken).ConfigureAwait(false);
            if (read is null)
            {
                return Boundary(input, RouteRemoveFindingCode.ReferenceCoverageIncomplete, CliSemanticStatus.Incomplete,
                    sourcePath, "One Markdown reference source could not retain an exact readable snapshot.");
            }

            var scanned = RouteScannedLinks.Read(_markdownParser, sourcePath, read.Value.Text);
            var facts = scanned.Facts;
            var map = new Utf8SourceMap(read.Value.Text);
            var edits = new List<LineEdit>();
            var parsedRows = input.Request.Subject.OutsideRoute is null ? null : SourceGeneratedEntriesParser.Parse(facts);
            var rows = parsedRows is { State: SourceGeneratedEntriesState.Complete }
                ? RouteRemoveAuthoredRowProjector.Read(input.Request.Subject.Catalogue, sourcePath, facts, parsedRows, removed.Contains) : [];
            if (!rows.IsEmpty && RouteRemoveOutsideBoundaryInspector.ValidateEffect(input.Request.Subject, sourcePath, cancellationToken) is { } rowCause)
                return Boundary(input, RouteRemoveFindingCode.ReferenceUnsafe, CliSemanticStatus.Blocked, sourcePath, rowCause);
            if (parsedRows is { State: SourceGeneratedEntriesState.Unavailable })
            {
                foreach (var link in facts.Links.Where(link => !IsAuthoredLink(facts, link)))
                {
                    var target = await ResolveAsync(input, sourcePath, new SourceAuthoredLink(link), cancellationToken).ConfigureAwait(false);
                    if (TargetsRemoved(target, removed))
                        return Boundary(input, RouteRemoveFindingCode.ReferenceUnsafe, CliSemanticStatus.Blocked, sourcePath,
                            "A required outside Entries row has malformed or uncertain meaning.");
                }
            }
            foreach (var authored in scanned.Links.Where(authored => !ignoredSource && IsAuthoredLink(facts, authored.Link)))
            {
                occurrenceCount++;
                var link = authored.Link;
                var destination = await ResolveAsync(input, sourcePath, authored, cancellationToken).ConfigureAwait(false);
                if (WorkspaceLinkScope.IgnoresTarget(inventory.Settings.Document, destination.Target.Path)) continue;
                if (authored.IsComment)
                {
                    // A comment link to another place can be broken or unsafe without concerning this removal.
                    if (!TargetsRemoved(destination, removed)) continue;
                    if (scanned.IsMarkdown
                        && SourceCommentDetachment.Read(read.Value.Text, authored) is { } detached
                        && RouteRemoveOutsideBoundaryInspector.ValidateEffect(input.Request.Subject, sourcePath, cancellationToken) is null)
                    {
                        var line = ReadLine(read.Value.Text, detached);
                        edits.Add(new LineEdit(line.Start, line.Text.Length, authored, detached, string.Empty));
                    }
                    else
                    {
                        // The reader can take data in code for a comment, so a removal names such a comment and never edits it.
                        comments.Add(new RouteRemoveRemainingComment(sourcePath, map.Map(link.Span.Start, link.Span.Length), link.RawDestination));
                    }

                    continue;
                }

                if (!TargetsRemoved(destination, removed))
                {
                    if (destination.Target.Kind != SourceLinkTargetKind.External
                        && destination.Finding is { } unrelatedFinding
                        && destination.Target.Resolution is not (SourceLinkTargetResolution.FragmentMissing
                            or SourceLinkTargetResolution.LineOutOfRange or SourceLinkTargetResolution.SymbolMissing)
                        && !IsUnaffectedMissing(input.Request.Subject, destination, cancellationToken))
                    {
                        var blocked = unrelatedFinding.Code is SourceLinkDestinationFindingCode.TargetUnsafe
                            or SourceLinkDestinationFindingCode.IdentityCollision;
                        return Boundary(
                            input,
                            blocked ? RouteRemoveFindingCode.ReferenceUnsafe : RouteRemoveFindingCode.ReferenceCoverageIncomplete,
                            blocked ? CliSemanticStatus.Blocked : CliSemanticStatus.Incomplete,
                            sourcePath,
                            unrelatedFinding.Cause,
                            map.Map(link.Span.Start, link.Span.Length));
                    }

                    continue;
                }

                if (link.Form != MarkdownLinkForm.Inline || link.IsImage
                    || link.Label.State != MarkdownLinkLabelState.Supported
                    || link.Label.Text is not { } visibleLabel)
                {
                    return Boundary(input, RouteRemoveFindingCode.ReferenceUnsafe, CliSemanticStatus.Blocked,
                        sourcePath,
                        "An incoming Markdown reference cannot be detached without losing authored meaning.",
                        map.Map(link.Span.Start, link.Span.Length));
                }

                if (RouteRemoveOutsideBoundaryInspector.ValidateEffect(input.Request.Subject, sourcePath, cancellationToken) is { } referenceCause)
                    return Boundary(input, RouteRemoveFindingCode.ReferenceUnsafe, CliSemanticStatus.Blocked,
                        sourcePath, referenceCause, map.Map(link.Span.Start, link.Span.Length));

                var (start, text) = ReadLine(read.Value.Text, link.Span);
                edits.Add(new LineEdit(start, text.Length, authored, link.Span, visibleLabel));
            }

            if (edits.Count == 0 && rows.IsEmpty && input.Request.Subject.OutsideRoute is null)
            {
                continue;
            }

            var coalesced = Coalesce(read.Value.Text, edits);
            var intended = Apply(read.Value.Text, coalesced);
            ImmutableArray<RouteRemoveReferenceDocumentEdit> documentEdits = [.. coalesced.Select(edit => new RouteRemoveReferenceDocumentEdit
            {
                Location = map.Map(edit.Start, edit.Length),
                Before = edit.Before,
                Expected = edit.Expected,
            })];
            detachments.AddRange(coalesced.SelectMany(edit => edit.Links.Select(link => new RouteRemoveReferenceDetachment
            {
                SourcePath = sourcePath,
                Layer = ReadLayer(input.Request.Subject.Catalogue, sourcePath),
                Location = map.Map(link.Link.Span.Start, link.Link.Span.Length),
                Before = edit.Before,
                Expected = edit.Expected,
                OriginalDestination = link.Link.RawDestination,
                VisibleLabel = link.VisibleLabel,
                IsComment = link.Link.IsComment,
            })));
            documents.Add(new RouteRemoveReferenceDocumentPlan
            {
                SourcePath = sourcePath,
                Snapshot = read.Value.Snapshot,
                IntendedText = intended,
                Edits = documentEdits,
                RowEdits = rows,
            });
        }

        return new RouteRemoveReferenceScanResult(
            new RouteRemoveReferenceScan
            {
                Documents = [.. documents],
                Detachments = [.. detachments
                    .OrderBy(item => item.SourcePath, StringComparer.Ordinal)
                    .ThenBy(item => item.Location.ByteOffset)],
                RemainingComments = [.. comments],
                OccurrenceCount = occurrenceCount,
            },
            boundary: null);
    }

    internal async ValueTask<RouteRemoveReferenceAbsenceResult> ProveAbsenceAsync(
        RouteRemoveAbsenceScope scope,
        SourceCatalogue sourceCatalogue,
        RouteMarkdownCatalogue catalogue,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(sourceCatalogue);
        ArgumentNullException.ThrowIfNull(catalogue);
        WorkspaceSettingsDocument linkScope;
        if (scope.LinkScope is { } retainedScope) linkScope = retainedScope;
        else if (catalogue.SelectedPaths.Length == 0) linkScope = WorkspaceSettingsDocument.Empty;
        else
        {
            try
            {
                var settings = await WorkspaceSettingsReader.ReadAsync(new PhysicalPathResolver(), scope.Request.Workspace, cancellationToken).ConfigureAwait(false);
                linkScope = settings.Document;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                return AbsenceBoundary(RouteRemoveFindingCode.Interrupted, CliSemanticStatus.Interrupted, catalogue.SelectedPaths[0], AbsenceInterruptedCause);
            }
        }
        var occurrenceCount = 0;
        foreach (var sourcePath in catalogue.SelectedPaths)
        {
            if (cancellationToken.IsCancellationRequested)
            {
                return AbsenceBoundary(
                    RouteRemoveFindingCode.Interrupted,
                    CliSemanticStatus.Interrupted,
                    sourcePath,
                    AbsenceInterruptedCause);
            }
            var ignoredSource = WorkspaceLinkScope.IgnoresSource(linkScope, sourcePath);
            if (ignoredSource && scope.OutsideRoute is null) continue;

            var read = await ReadDocumentAsync(
                scope.Request.Workspace,
                sourcePath,
                cancellationToken).ConfigureAwait(false);
            if (read is null)
            {
                return AbsenceBoundary(
                    RouteRemoveFindingCode.ReferenceCoverageIncomplete,
                    CliSemanticStatus.Incomplete,
                    sourcePath,
                    "One Markdown source could not retain an exact readable absence-proof snapshot.");
            }

            var scanned = RouteScannedLinks.Read(_markdownParser, sourcePath, read.Value.Text);
            var facts = scanned.Facts;
            var map = new Utf8SourceMap(read.Value.Text);
            if (scope.OutsideRoute is not null)
            {
                var parsedRows = SourceGeneratedEntriesParser.Parse(facts);
                if (parsedRows.State == SourceGeneratedEntriesState.Unavailable)
                {
                    if (RouteRemoveOutsideBoundaryInspector.IsRequiredParent(sourceCatalogue, scope.IntendedPath,
                        scope.Subject.Kind == RouteRemoveSubjectKind.Category, sourcePath))
                        return AbsenceBoundary(RouteRemoveFindingCode.ProjectionIncomplete, CliSemanticStatus.Incomplete, sourcePath,
                            "A required outside structural parent's Entries could not be parsed completely.");
                    foreach (var link in facts.Links.Where(link => !IsAuthoredLink(facts, link)
                        || facts.GeneratedRegion.EntriesBlock is null))
                    {
                        var destination = await ResolveAsync(scope.Request.Workspace, sourceCatalogue, sourcePath, new SourceAuthoredLink(link), cancellationToken).ConfigureAwait(false);
                        if (destination.Target.Kind == SourceLinkTargetKind.Local && destination.Target.Path is { } path && scope.Contains(path))
                            return AbsenceBoundary(RouteRemoveFindingCode.GeneratedRegionUnsafe, CliSemanticStatus.Blocked, sourcePath,
                                "A required outside Entries row has malformed or uncertain meaning during absence proof.");
                    }
                }
                else if (parsedRows.State == SourceGeneratedEntriesState.Complete
                    && !RouteRemoveAuthoredRowProjector.Read(sourceCatalogue, sourcePath, facts, parsedRows, scope.Contains).IsEmpty)
                    return AbsenceBoundary(RouteRemoveFindingCode.GeneratedRegionUnsafe, CliSemanticStatus.Blocked, sourcePath,
                        "An authored Entries row still selects the exact outside removal boundary.");
            }
            foreach (var authored in scanned.Links.Where(authored => !ignoredSource && IsAuthoredLink(facts, authored.Link)))
            {
                occurrenceCount++;
                // The plan has named every comment that stays, so a comment never disproves the removal.
                if (authored.IsComment) continue;
                var link = authored.Link;
                var destination = await ResolveAsync(
                    scope.Request.Workspace,
                    sourceCatalogue,
                    sourcePath,
                    authored,
                    cancellationToken).ConfigureAwait(false);
                if (WorkspaceLinkScope.IgnoresTarget(linkScope, destination.Target.Path)) continue;
                if (destination.Target.Kind == SourceLinkTargetKind.Local
                    && destination.Target.Path is { } targetPath
                    && scope.Contains(targetPath))
                {
                    var supported = link.Form == MarkdownLinkForm.Inline
                        && !link.IsImage
                        && link.Label.State == MarkdownLinkLabelState.Supported
                        && link.Label.Text is not null;
                    return supported
                        ? AbsenceBoundary(
                            RouteRemoveFindingCode.SourceNotFound,
                            CliSemanticStatus.Invalid,
                            sourcePath,
                            "A residual incoming Markdown reference prevents verified Route Remove absence.",
                            map.Map(link.Span.Start, link.Span.Length))
                        : AbsenceBoundary(
                            RouteRemoveFindingCode.ReferenceUnsafe,
                            CliSemanticStatus.Blocked,
                            sourcePath,
                            "A residual incoming Markdown reference has an unsupported detachment form.",
                            map.Map(link.Span.Start, link.Span.Length));
                }

                if (destination.Target.Kind != SourceLinkTargetKind.External
                    && destination.Finding is { } unrelatedFinding
                    && destination.Target.Resolution is not (SourceLinkTargetResolution.FragmentMissing
                            or SourceLinkTargetResolution.LineOutOfRange or SourceLinkTargetResolution.SymbolMissing)
                    && !IsDefinitelyMissing(scope.Request.Workspace, destination, cancellationToken))
                {
                    var blocked = unrelatedFinding.Code is SourceLinkDestinationFindingCode.TargetUnsafe
                        or SourceLinkDestinationFindingCode.IdentityCollision;
                    return AbsenceBoundary(
                        blocked
                            ? RouteRemoveFindingCode.ReferenceUnsafe
                            : RouteRemoveFindingCode.ReferenceCoverageIncomplete,
                        blocked ? CliSemanticStatus.Blocked : CliSemanticStatus.Incomplete,
                        sourcePath,
                        unrelatedFinding.Cause,
                        map.Map(link.Span.Start, link.Span.Length));
                }
            }
        }

        return new RouteRemoveReferenceAbsenceResult
        {
            References = new RouteRemoveReferences
            {
                Coverage = RouteRemoveCoverage.Complete,
                ScannedSourceCount = catalogue.SelectedPaths.Length,
                IgnoredPathCount = catalogue.IgnoredPathCount,
                InspectedSourceCount = catalogue.SelectedPaths.Length,
                OccurrenceCount = occurrenceCount,
            },
        };
    }

    private async ValueTask<(string Text, FileStateSnapshot Snapshot)?> ReadDocumentAsync(
        RouteRemoveReferenceScanInput input,
        string sourcePath,
        CancellationToken cancellationToken)
        => await ReadDocumentAsync(
            input.Request.Subject.Request.Workspace,
            sourcePath,
            cancellationToken).ConfigureAwait(false);

    private async ValueTask<(string Text, FileStateSnapshot Snapshot)?> ReadDocumentAsync(
        CliWorkspace workspace,
        string sourcePath,
        CancellationToken cancellationToken)
    {
        var logical = Path.Combine(
            workspace.LexicalRoot,
            sourcePath.Replace('/', Path.DirectorySeparatorChar));
        var resolution = _expectationValidator.ResolvePath(workspace, logical);
        if (resolution.State != PhysicalPathState.Contained)
        {
            return null;
        }

        try
        {
            var physical = resolution.GetContainedPhysicalPath();
            var bytes = await File.ReadAllBytesAsync(physical, cancellationToken).ConfigureAwait(false);
            var snapshot = FileStateSnapshot.File(logical, physical, bytes);
            var validation = await _expectationValidator.ValidateAsync(
                workspace,
                snapshot.Expectation,
                cancellationToken).ConfigureAwait(false);
            return validation.State == FileExpectationValidationState.Matched
                ? (StrictUtf8.GetString(bytes), snapshot)
                : null;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception) when (exception is DecoderFallbackException
            or UnauthorizedAccessException or IOException)
        {
            return null;
        }
    }

    private async ValueTask<SourceLinkDestinationFacts> ResolveAsync(
        RouteRemoveReferenceScanInput input,
        string sourcePath,
        SourceAuthoredLink link,
        CancellationToken cancellationToken)
        => await ResolveAsync(
            input.Request.Subject.Request.Workspace,
            input.Request.Subject.Catalogue,
            sourcePath,
            link,
            cancellationToken).ConfigureAwait(false);

    private async ValueTask<SourceLinkDestinationFacts> ResolveAsync(
        CliWorkspace workspace,
        SourceCatalogue catalogue,
        string sourcePath,
        SourceAuthoredLink link,
        CancellationToken cancellationToken)
        => await _destinationResolver.ResolveAsync(
            new SourceLinkDestinationInput
            {
                Workspace = workspace,
                Catalogue = catalogue,
                SourceCanonicalPath = sourcePath,
                RawDestination = link.RawDestination,
                IsComment = link.IsComment,
            },
            cancellationToken).ConfigureAwait(false);

    private static RouteRemoveReferenceAbsenceResult AbsenceBoundary(
        RouteRemoveFindingCode code,
        CliSemanticStatus status,
        string? target,
        string cause,
        SourceLocation? location = null)
        => new()
        {
            References = new RouteRemoveReferences
            {
                Coverage = status switch
                {
                    CliSemanticStatus.Incomplete => RouteRemoveCoverage.Incomplete,
                    CliSemanticStatus.Blocked => RouteRemoveCoverage.Blocked,
                    CliSemanticStatus.Interrupted => RouteRemoveCoverage.Interrupted,
                    CliSemanticStatus.Invalid => RouteRemoveCoverage.Complete,
                    _ => throw new ArgumentOutOfRangeException(
                        nameof(status),
                        status,
                        "The Route Remove absence reference status is not defined."),
                },
                ScannedSourceCount = 0,
                InspectedSourceCount = 0,
                OccurrenceCount = 0,
            },
            Finding = new RouteRemoveFinding(code, status, target, cause, location),
        };

    private static bool TargetsRemoved(
        SourceLinkDestinationFacts destination,
        IReadOnlySet<string> removed)
        => destination.Target.Kind == SourceLinkTargetKind.Local
            && destination.Target.Path is { } path
            && removed.Contains(path);

    // A broken link to a place outside the removed files says nothing about whether the removal is safe.
    private static bool IsUnaffectedMissing(
        RouteRemoveResolvedSubject subject,
        SourceLinkDestinationFacts destination,
        CancellationToken cancellationToken)
    {
        var basePath = subject.SelectedSource.Base.CanonicalPath;
        var affected = destination.Target.Path is { } path && (subject.Kind == RouteRemoveSubjectKind.Category
            ? $"{path}/".StartsWith($"{SourceLogicalPath.ReadParent(basePath)}/", StringComparison.OrdinalIgnoreCase)
            : string.Equals(path, basePath, StringComparison.OrdinalIgnoreCase)
                || string.Equals(path, SourceOverwritePath.ReadAdjacentPath(basePath), StringComparison.OrdinalIgnoreCase));
        return !affected && IsDefinitelyMissing(subject.Request.Workspace, destination, cancellationToken);
    }

    private static bool IsDefinitelyMissing(
        CliWorkspace workspace,
        SourceLinkDestinationFacts destination,
        CancellationToken cancellationToken)
        => destination.Finding?.Code == SourceLinkDestinationFindingCode.TargetMissing
            && destination.Target is { Kind: SourceLinkTargetKind.Local, Resolution: SourceLinkTargetResolution.Missing, Path: { } path }
            && RouteMissingTarget.HasOrdinaryAncestry(workspace.PhysicalRoot, path, cancellationToken);

    private static HashSet<string> RemovedPaths(
        RouteRemoveReferencePlanningRequest request,
        RouteRemoveCategoryInventory inventory)
        => inventory.Items
            .Select(item => Path.GetRelativePath(
                    request.Subject.Request.Workspace.LexicalRoot,
                    item.SourcePath)
                .Replace(Path.DirectorySeparatorChar, '/'))
            .ToHashSet(PhysicalIdentityTracker.PathComparer);

    private static bool IsAuthoredLink(MarkdownDocumentFacts facts, MarkdownLinkFact link)
        => facts.GeneratedRegion.EntriesBlock?.Span is not { } generated
            || link.Span.Start < generated.Start
            || link.Span.End > generated.End;

    private static (int Start, string Text) ReadLine(string text, MarkdownTextSpan span)
    {
        var start = text.LastIndexOf('\n', Math.Max(0, span.Start - 1));
        start = start < 0 ? 0 : start + 1;
        var end = text.IndexOf('\n', span.End);
        end = end < 0 ? text.Length : end;
        return (start, text[start..end]);
    }

    // A link can span lines, and another link or a comment can stand on one of them. Edits that share a line become one.
    private static CoalescedLineEdit[] Coalesce(string source, IEnumerable<LineEdit> edits)
    {
        var groups = new List<List<LineEdit>>();
        var end = -1;
        foreach (var edit in edits.OrderBy(edit => edit.Start))
        {
            if (edit.Start > end) groups.Add([]);
            groups[^1].Add(edit);
            end = Math.Max(end, edit.Start + edit.Length);
        }

        return [.. groups.Select(group =>
        {
            var start = group[0].Start;
            var before = source[start..group.Max(edit => edit.Start + edit.Length)];
            var expected = before;
            foreach (var edit in group.OrderByDescending(edit => edit.Replaced.Start))
            {
                var offset = edit.Replaced.Start - start;
                expected = expected.Remove(offset, edit.Replaced.Length).Insert(offset, edit.VisibleLabel);
            }

            return new CoalescedLineEdit(start, before.Length, before, expected, [.. group.Select(edit => (edit.Link, edit.VisibleLabel))]);
        })];
    }

    private static string Apply(string source, IReadOnlyList<CoalescedLineEdit> edits)
    {
        var result = source;
        foreach (var edit in edits.Reverse())
        {
            result = result.Remove(edit.Start, edit.Length).Insert(edit.Start, edit.Expected);
        }

        return result;
    }

    private static RouteRemoveLayerKind? ReadLayer(SourceCatalogue catalogue, string path)
    {
        var source = catalogue.FindByPath(path);
        if (source is null)
        {
            return null;
        }

        return string.Equals(source.Overwrite?.CanonicalPath, path, StringComparison.Ordinal)
            ? RouteRemoveLayerKind.Overwrite
            : RouteRemoveLayerKind.Base;
    }

    private static RouteRemoveReferenceScanResult Boundary(
        RouteRemoveReferenceScanInput input,
        RouteRemoveFindingCode code,
        CliSemanticStatus status,
        string? target,
        string cause,
        SourceLocation? location = null)
        => new(
            scan: null,
            Stop(input, code, status, target, cause, location));

    internal static RouteRemoveResultFormation Stop(
        RouteRemoveReferenceScanInput input,
        RouteRemoveFindingCode code,
        CliSemanticStatus status,
        string? target,
        string cause,
        SourceLocation? location = null)
        => RouteRemoveBoundary.Stop(
            RouteRemoveBoundary.Start(input.Request.Subject.Request) with
            {
                Source = input.Request.Subject.Source,
                Subject = new RouteRemoveSubject { Kind = input.Request.Subject.Kind },
                References = RouteRemoveBoundary.Start(input.Request.Subject.Request).References with
                {
                    IgnoredPathCount = input.Catalogue.IgnoredPathCount,
                },
            },
            code,
            status,
            target,
            cause,
            location);

    private sealed record LineEdit(
        int Start,
        int Length,
        SourceAuthoredLink Link,
        MarkdownTextSpan Replaced,
        string VisibleLabel);

    private sealed record CoalescedLineEdit(
        int Start,
        int Length,
        string Before,
        string Expected,
        (SourceAuthoredLink Link, string VisibleLabel)[] Links);
}
