using OpenForge.Cli.Core.Commands.Context.Models.Result;
using OpenForge.Cli.Core.Commands.Context.Models.Selection;
using OpenForge.Cli.Core.Presentation.Context.Models;
using OpenForge.Cli.Core.Presentation.Context.Shared.Wording;
using OpenForge.Cli.Core.Presentation.Shared.Content;
using OpenForge.Cli.Core.Presentation.Shared.Content.Models;
using OpenForge.Cli.Core.Presentation.Shared.Models;
using OpenForge.Cli.Core.Presentation.Shared.Rendering;
using OpenForge.Cli.Core.Presentation.Shared.Selection.Models;
using OpenForge.Cli.Core.Presentation.Shared.Text.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;

namespace OpenForge.Cli.Core.Presentation.Context.Shared.Selection;

internal static class ContextReportSelector
{
    internal static CliSelectedReport<ContextData> SelectText(CliSelectedReport<ContextData> selected)
    {
        var report = selected.Report;
        var data = report.Data;
        var findings = selected.TextFindings
            .Where(finding => finding.Code != report.HeadlineFindingCode
                || finding.Candidates.Count > 0 || finding.Evidence.Count > 0 || finding.Actions.Count > 0 || finding.Provenance is not null)
            .Select(finding => finding.Code == report.HeadlineFindingCode ? finding with { Message = string.Empty } : finding)
            .Select(finding => finding.Code == "context.applicability-pending" && finding.Subject.Kind == CliSubjectKind.Workspace
                ? finding with { Subject = new CliSubject(CliSubjectKind.Identifier, Id: "context") } : finding)
            .ToArray();
        if (data.StartupMissing && selected.Selection.Detail == CliDetail.Minimal)
            findings = findings.Where(finding => finding.Code is not ("context.closure-unavailable" or "context.layer-unavailable")).ToArray();
        var limitations = selected.TextLimitations.Where(limitation => limitation.CountName is null).ToArray();
        var headline = selected.TextHeadline;
        var next = selected.TextNext ?? report.Next;
        if (data.StartupMissing)
        {
            headline = new CliHeadline(global::OpenForge.Cli.OutputText.Context.ContextText.StartupUnavailable(report.Workspace?.Path ?? "the selected workspace"), CliHeadlineKind.Incomplete);
        }
        else if (data.MissingForValue)
        {
            headline = new CliHeadline(global::OpenForge.Cli.OutputText.Context.ContextText.MissingForValue(), CliHeadlineKind.CannotStart);
        }
        return selected with
        {
            ShowHeadline = report.Status is CliSemanticStatus.Invalid or CliSemanticStatus.Blocked or CliSemanticStatus.Failed or CliSemanticStatus.Interrupted
                || data.EmptyAdditions || data.StartupMissing,
            ShowWorkspace = !data.StartupMissing && selected.ShowWorkspace,
            TextHeadline = headline,
            TextNext = next,
            ShowNextReason = next?.Kind != CliNextActionKind.Sentence,
            TextFindings = findings,
            TextCounts = [],
            TextLimitations = limitations,
        };
    }

    internal static CliReport<ContextData> Select(ContextResult result, CliSelection selection)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(selection);
        var standard = selection.Detail >= CliDetail.Standard;
        var full = selection.Detail >= CliDetail.Full;
        var selectedLayers = result.Sources
            .SelectMany(source => source.Layers.Select(layer => SelectLayer(
                result,
                source,
                layer,
                selection.Detail,
                standard,
                full)))
            .ToArray();
        var data = new ContextData
        {
            Sources = selectedLayers.Select(selected => selected.Source).ToArray(),
            ContentBlocks = selectedLayers.Where(selected => selected.WasRead || result.Presentation.Content.Effective is [{ Kind: ContextContentPartKind.Paths }])
                .Select(selected => selected.Block).ToArray(),
            Summary = standard && result.Counts.Sources is { } sources && result.Counts.Tokens is { } tokens
                ? ContextWording.Summary(sources, tokens)
                : null,
            Links = full ? result.Links.Select(Link).ToArray() : null,
            PendingConditions = result.PendingConditions.Select(PendingCondition).ToArray(),
            WorkingPaths = result.Selection.WorkingPathsSupplied
                ? result.Selection.WorkingPaths
                : null,
            OnDemandMatches = result.Selection.WorkingPathsSupplied
                ? result.OnDemandMatches.Select(match => OnDemandMatch(match, standard)).ToArray()
                : null,
            OnDemandLoadCommand = OnDemandLoadCommand(result),
            PathsOnly = result.Presentation.Content.Effective is [{ Kind: ContextContentPartKind.Paths }],
            EmptyAdditions = result.Selection.AdditionsOnly && selectedLayers.Length == 0,
            SourceCount = result.Counts.Sources,
            TokenCount = result.Counts.Tokens,
            LinksFollowed = result.Counts.LinksFollowed,
            LinksNotFollowed = result.Counts.LinksNotFollowed,
            StartupMissing = result.Status == CliSemanticStatus.Incomplete && result.Findings.Any(finding => finding.StartupMissing),
            MissingForValue = result.Findings.Any(finding => finding.MissingOptionValue),
            CountLimitation = result.Counts.UnavailableReason,
            CountsNotEstablished = result.Counts.NotEstablished,
            TextGuidance = Guidance(result),
        };
        var findings = result.Findings.Select(finding => Finding(result, finding)).ToArray();
        var counts = Counts(result);
        return new CliReport<ContextData>
        {
            Command = result.Command,
            Status = result.Status,
            Headline = Headline(result),
            HeadlineFindingCode = ShowsConcreteHeadlineFinding(result)
                ? ContextWording.FindingCode(result.Findings[0].Code)
                : null,
            Workspace = result.WorkspacePath is { } path ? new CliWorkspaceEcho(path, result.WorkspaceExplicit) : null,
            Findings = findings,
            Counts = counts,
            Limitations = result.Findings
                .Where(finding => finding.Code == ContextFindingCode.ProjectionUnavailable)
                .Select(finding => new CliLimitation(
                    finding.Part?.CanonicalValue ?? "content",
                    finding.Cause,
                    Subject(result, finding)))
                .Concat(result.PendingConditions.Count > 0
                    ? [new CliLimitation(
                        ContextWording.ApplicabilityLabel(),
                        ContextWording.ApplicabilityPendingLimitation(),
                        null)]
                    : [])
                .ToArray(),
            Data = data,
            Next = OpenForge.Cli.Core.Shell.Definitions.Shared.Commands.CliRetryCommand.InWorkspace(Next(result), result.WorkspacePath, result.WorkspaceExplicit),
            Diagnostics = selection.Detail == CliDetail.Debug
                ? result.Findings.Select(finding => finding.Cause).ToArray()
                : [],
        };
    }

    private static IReadOnlyList<string> Guidance(ContextResult result)
    {
        if (result.Findings.Any(finding => finding.StartupMissing))
            return [global::OpenForge.Cli.OutputText.Context.ContextText.MissingLoader(result.SelectedLoaderPath), global::OpenForge.Cli.OutputText.Context.ContextText.InstallGuidance()];
        if (result.Findings.Any(finding => finding.MissingOptionValue))
            return [global::OpenForge.Cli.OutputText.Context.ContextText.ForExample()];
        return [];
    }

    private static SelectedLayer SelectLayer(
        ContextResult result,
        ContextSource source,
        ContextLayer layer,
        CliDetail detail,
        bool standard,
        bool full)
    {
        var parts = Parts(result, source, layer, detail);
        return new SelectedLayer(
            Source(source, layer, parts, standard, full),
            Block(source, layer, parts, standard, full), layer.WasRead);
    }

    private static CliHeadline Headline(ContextResult result)
    {
        if (result.Selection.AdditionsOnly && result.Sources.Count == 0
            && result.Status is CliSemanticStatus.Complete or CliSemanticStatus.Attention)
        {
            return new(ContextWording.NoAdditional(), CliHeadlineKind.NothingToDo);
        }

        return result.Status switch
        {
            CliSemanticStatus.Complete => new(ContextWording.Completed(), CliHeadlineKind.Done),
            CliSemanticStatus.Attention => new(ContextWording.CompletedWithWarnings(), CliHeadlineKind.Warnings),
            CliSemanticStatus.Incomplete => new(ContextWording.Incomplete(), CliHeadlineKind.Incomplete),
            CliSemanticStatus.Invalid or CliSemanticStatus.Blocked => new(
                ContextWording.CannotRead(FirstMessage(result)),
                result.Status == CliSemanticStatus.Invalid ? CliHeadlineKind.CannotStart : CliHeadlineKind.Blocked),
            CliSemanticStatus.Failed => new(ContextWording.Failed(FirstCause(result)), CliHeadlineKind.Failed),
            CliSemanticStatus.Interrupted => new(ContextWording.Cancelled(), CliHeadlineKind.Cancelled),
            _ => throw new ArgumentOutOfRangeException(nameof(result), result.Status, "The Context status is not defined."),
        };
    }

    private static string FirstMessage(ContextResult result)
    {
        var finding = result.Findings.FirstOrDefault();
        if (finding is null)
        {
            return global::OpenForge.Cli.OutputText.Context.ContextText.LabelTheRequestedSourcesCouldNotBeResolved();
        }

        return ContextWording.FindingProblem(finding);
    }

    private static string FirstCause(ContextResult result)
        => result.Findings.FirstOrDefault()?.Cause ?? global::OpenForge.Cli.OutputText.Shared.SharedText.LabelTheOperationFailed();

    private static bool ShowsConcreteHeadlineFinding(ContextResult result)
    {
        if (result.Findings.Count != 1)
        {
            return false;
        }

        return result.Status switch
        {
            CliSemanticStatus.Invalid
                or CliSemanticStatus.Blocked
                or CliSemanticStatus.Failed
                or CliSemanticStatus.Interrupted => true,
            _ => false,
        };
    }

    private static CliNextAction? Next(ContextResult result)
    {
        if (result.Findings.Any(finding => finding.Code is ContextFindingCode.InvalidLinkDepth or ContextFindingCode.InvalidOnDemandMatches))
            return result.Next;

        if (result.Status == CliSemanticStatus.Incomplete && result.Findings.Any(finding => finding.StartupMissing))
        {
            var arguments = new List<string> { "install" };
            if (result.WorkspaceExplicit) Shell.Definitions.Shared.Commands.CliRetryCommand.Add(arguments, "--workspace", result.WorkspacePath);
            arguments.Add("--dry-run");
            return new CliNextAction(Shell.Definitions.Shared.Commands.CliRetryCommand.Build(arguments), global::OpenForge.Cli.OutputText.Context.ContextText.InstallPreviewNext());
        }
        if (result.Findings.Any(finding => finding.MissingOptionValue))
            return new CliNextAction("open-forge context --help", global::OpenForge.Cli.OutputText.Context.ContextText.HelpNext());
        if (result.Findings.Any(finding => finding.Code == ContextFindingCode.InvalidSource))
        {
            return new CliNextAction(
                "open-forge route list --depth all",
                global::OpenForge.Cli.OutputText.Shared.CliInputWording.SourceDiscoveryNext());
        }

        if (result.Findings.Count > 0 && result.Findings.All(IsManualFragmentFinding))
            return ManualFragmentCorrection(result.Findings[0]);

        if (result.Findings.Any(finding => finding.Code is
            ContextFindingCode.ClosureUnavailable
                or ContextFindingCode.LayerUnavailable
                or ContextFindingCode.InvalidEncoding
                or ContextFindingCode.MarkdownUnavailable
                or ContextFindingCode.TargetMissing
                or ContextFindingCode.FragmentMissing
                or ContextFindingCode.LineOutOfRange
                or ContextFindingCode.SymbolMissing
                or ContextFindingCode.LinkEncodingInvalid
                or ContextFindingCode.TargetUnreadable
                or ContextFindingCode.ProjectionUnavailable
                or ContextFindingCode.ApplicabilityInvalid))
        {
            return new CliNextAction(
                "open-forge doctor",
                ContextWording.InspectUnavailableNext());
        }

        if (result.Findings.Any(finding => finding.Code == ContextFindingCode.ApplicabilityPending))
        {
            var references = result.Selection.RequestedSources
                .Select(source => OpenForge.Cli.Core.Shell.Definitions.Shared.Commands.CliCommandText.Quote(source.Supplied));
            var command = string.Join(" ", new[] { "open-forge context" }.Concat(references));
            return new CliNextAction(
                $"{command} --for <path>",
                ContextWording.SupplyWorkingPathsNext());
        }

        if (result.Findings.Any(finding => finding.Code == ContextFindingCode.TargetCaseMismatch))
        {
            return new CliNextAction(
                "open-forge repair --automatic",
                ContextWording.RepairCaseMismatchNext());
        }

        return null;
    }

    private static IReadOnlyList<CliCount> Counts(ContextResult result)
    {
        var reason = result.Counts.UnavailableReason;
        return
        [
            new CliCount("sources", global::OpenForge.Cli.OutputText.Shared.SharedText.LabelSources(), result.Counts.Sources, reason),
            new CliCount("tokens", global::OpenForge.Cli.OutputText.Context.ContextText.LabelTokens(), result.Counts.Tokens, reason),
            new CliCount("bytes", global::OpenForge.Cli.OutputText.Context.ContextText.LabelBytes(), result.Counts.Bytes, reason),
            new CliCount("linksFollowed", global::OpenForge.Cli.OutputText.Context.ContextText.LabelLinksFollowed(), result.Counts.LinksFollowed, reason),
            new CliCount("linksNotFollowed", global::OpenForge.Cli.OutputText.Context.ContextText.LabelLinksNotFollowed(), result.Counts.LinksNotFollowed, reason),
        ];
    }

    private static ContextDataSource Source(
        ContextSource source,
        ContextLayer layer,
        IReadOnlyList<ContextDataPart> parts,
        bool standard,
        bool full)
        => new()
        {
            Path = layer.Path,
            Id = source.Id ?? SelectedIncludedReference(source),
            Layer = ContextWording.Layer(layer.Kind),
            Parts = parts,
            Standard = standard
                ? new ContextDataSourceStandard
                {
                    IncludedBecause = Reasons(source, layer),
                    Route = source.Route,
                    Scope = source.Scope,
                    Applicability = Applicability(source.Applicability),
                }
                : null,
            Full = full
                ? new ContextDataSourceFull { Order = layer.PathPosition }
                : null,
        };

    private static ContextDataApplicability? Applicability(ContextApplicability? applicability)
        => applicability is null
            ? null
            : new ContextDataApplicability
            {
                State = ContextWording.ApplicabilityState(applicability.State),
                Conditions = applicability.Conditions.Select(condition => new ContextDataApplicabilityCondition
                {
                    Source = condition.Source,
                    Patterns = condition.Patterns,
                }).ToArray(),
                MatchingPaths = applicability.MatchingPaths,
            };

    private static ContextDataOnDemandMatch OnDemandMatch(ContextOnDemandMatch match, bool standard)
        => new()
        {
            Path = match.Path,
            Id = match.Id,
            Description = match.Description,
            MatchingPaths = match.MatchingPaths,
            Standard = standard
                ? new ContextDataOnDemandMatchStandard
                {
                    ExposedBy = match.ExposedBy,
                    Tags = match.Tags,
                    Conditions = match.Conditions.Select(condition => new ContextDataApplicabilityCondition
                    {
                        Source = condition.Source,
                        Patterns = condition.Patterns,
                    }).ToArray(),
                }
                : null,
        };

    private static string? OnDemandLoadCommand(ContextResult result)
    {
        if (!result.Selection.WorkingPathsSupplied || result.OnDemandMatches.Count == 0)
        {
            return null;
        }

        var first = result.OnDemandMatches[0];
        var command = OpenForge.Cli.Core.Shell.Definitions.Shared.Commands.CliRetryCommand.BuildInWorkspace(
            ["context", first.Reference],
            result.WorkspacePath,
            result.WorkspaceExplicit);
        return $"{command} --for <path>";
    }

    private static ContextDataPendingCondition PendingCondition(ContextPendingCondition condition)
        => new()
        {
            Source = condition.Source,
            Patterns = condition.Patterns,
        };

    private static CliContentBlock Block(
        ContextSource source,
        ContextLayer layer,
        IReadOnlyList<ContextDataPart> parts,
        bool standard,
        bool full)
        => new()
        {
            Path = SelectedIncludedReference(source) ?? layer.Path,
            Id = source.Id,
            DelimiterLayer = ContextWording.Layer(layer.Kind),
            Parts = parts
                .Select(ContentPart)
                .ToArray(),
            IncludedBecause = standard
                ? Reasons(source, layer)
                : [],
            Route = full ? source.Route : null,
            Scope = full ? source.Scope : null,
            Order = full ? layer.PathPosition : null,
            Layer = full ? ContextWording.Layer(layer.Kind) : null,
        };

    private static string? SelectedIncludedReference(ContextSource source)
        => source.Id is null
            ? source.InclusionReasons.FirstOrDefault(reason => reason.Kind == ContextInclusionReasonKind.SelectedSource)?.Reference
            : null;

    private static IReadOnlyList<ContextDataPart> Parts(
        ContextResult result,
        ContextSource source,
        ContextLayer layer,
        CliDetail detail)
    {
        var values = new List<ContextDataPart>();
        foreach (var requested in result.Presentation.Content.Effective)
        {
            switch (requested.Kind)
            {
                case ContextContentPartKind.Metadata:
                    values.Add(MetadataPart(source));
                    break;
                case ContextContentPartKind.Paths:
                    values.Add(new ContextDataPart
                    {
                        Kind = ContextDataPartKind.Paths,
                        Part = requested.CanonicalValue,
                        Paths = [layer.Path],
                    });
                    break;
                default:
                    if (layer.Projections.FirstOrDefault(projection => Matches(projection, requested)) is { } projection)
                    {
                        values.Add(ProjectionPart(projection, detail));
                    }

                    break;
            }
        }

        return values;
    }

    private static ContextDataPart MetadataPart(ContextSource source)
    {
        var rows = new List<ContextDataMetadata>();
        if (source.Id is { } id)
        {
            rows.Add(new ContextDataMetadata { Name = global::OpenForge.Cli.OutputText.Context.ContextText.LabelId(), Value = id });
        }

        if (source.Route is not null)
        {
            rows.Add(new ContextDataMetadata { Name = global::OpenForge.Cli.OutputText.Shared.SharedText.LabelRoute(), Value = source.Route });
        }

        if (source.Metadata.Description is { } description)
        {
            rows.Add(new ContextDataMetadata { Name = global::OpenForge.Cli.OutputText.Context.ContextText.LabelDescription(), Value = description });
        }

        if (source.Metadata.Tags.Count > 0)
        {
            rows.Add(new ContextDataMetadata { Name = global::OpenForge.Cli.OutputText.Context.ContextText.LabelTags(), Value = string.Join(", ", source.Metadata.Tags) });
        }

        return new ContextDataPart
        {
            Kind = ContextDataPartKind.Metadata,
            Part = ContextWording.MetadataPartName,
            Text = rows.Count == 0
                ? null
                : string.Join("\n", rows.Select(row => ContentPartsWording.Metadata(row.Name, row.Value))) + "\n",
            Metadata = rows,
        };
    }

    private static ContextDataPart ProjectionPart(ContextProjection projection, CliDetail detail)
        => projection.Part == ContextProjectionPart.Headings
            ? new ContextDataPart
            {
                Kind = ContextDataPartKind.Headings,
                Part = projection.Part.ToString().ToLowerInvariant(),
                Headings = projection.Headings.Select(heading => new ContextDataHeading
                {
                    Text = heading.Text,
                    Level = heading.Level,
                    Line = detail >= CliDetail.Full ? heading.LocationView.Line : null,
                }).ToArray(),
                State = State(projection.State),
            }
            : new ContextDataPart
            {
                Kind = ContextDataPartKind.Text,
                Part = projection.Part == ContextProjectionPart.Section
                    ? $"section:{projection.Name}"
                    : projection.Part.ToString().ToLowerInvariant(),
                Text = projection.Text,
                State = projection.Text is null ? State(projection.State) : null,
            };

    private static CliContentPart ContentPart(ContextDataPart part)
        => part.Kind switch
        {
            ContextDataPartKind.Paths => new CliContentPart
            {
                Name = part.Part,
                Kind = CliContentPartKind.Paths,
                Paths = part.Paths ?? [],
            },
            ContextDataPartKind.Metadata => new CliContentPart
            {
                Name = part.Part,
                Kind = CliContentPartKind.Metadata,
                Metadata = part.Metadata.Select(row => new CliContentMetadata
                {
                    Name = row.Name,
                    Value = row.Value,
                }).ToArray(),
            },
            ContextDataPartKind.Headings => new CliContentPart
            {
                Name = part.Part,
                Kind = CliContentPartKind.Headings,
                Headings = part.Headings is { } headings
                    ? headings.Select(heading => new CliContentHeading
                    {
                        Text = heading.Text,
                        Level = heading.Level,
                        Line = heading.Line,
                    }).ToArray()
                    : [],
            },
            ContextDataPartKind.Text => new CliContentPart
            {
                Name = part.Part,
                Kind = CliContentPartKind.Text,
                State = part.State,
                AuthoredText = part.Text is null ? null : new CliAuthoredSpan(part.Text),
            },
            _ => throw new ArgumentOutOfRangeException(nameof(part), part.Kind, "The Context data part kind is not defined."),
        };

    private static bool Matches(ContextProjection projection, ContextContentPart requested)
        => projection.Part switch
        {
            ContextProjectionPart.Frontmatter => requested.Kind == ContextContentPartKind.Frontmatter,
            ContextProjectionPart.Headings => requested.Kind == ContextContentPartKind.Headings,
            ContextProjectionPart.Body => requested.Kind == ContextContentPartKind.Body,
            ContextProjectionPart.Section => requested.Kind == ContextContentPartKind.Section
                && string.Equals(projection.Name, requested.Name, StringComparison.Ordinal),
            _ => throw new ArgumentOutOfRangeException(nameof(projection), projection.Part, "The Context projection part is not defined."),
        };

    private static string State(ContextProjectionState state)
        => state switch
        {
            ContextProjectionState.Available => "available",
            ContextProjectionState.Missing => "missing",
            ContextProjectionState.Unavailable => "unavailable",
            ContextProjectionState.Ambiguous => "ambiguous",
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, "The Context projection state is not defined."),
        };

    private static ContextDataLink Link(ContextLink link)
        => new()
        {
            From = link.Source.Path,
            Location = new ContextDataLocation { Line = link.LocationView.Line, Column = link.LocationView.Column },
            Destination = link.RawDestination,
            ResolvedPath = link.Target.Path,
            Resolution = ContextWording.Resolution(link.Target.Resolution),
            Followed = link.FollowState == ContextLinkFollowState.Followed,
        };

    private static CliFinding Finding(ContextResult result, ContextFinding finding)
    {
        return new CliFinding
        {
            Severity = CliReportVocabulary.Severity(finding.Status),
            Code = ContextWording.FindingCode(finding.Code),
            Title = ContextWording.FindingTitle(finding.Code),
            Message = ContextWording.FindingMessage(finding),
            Subject = Subject(result, finding),
            Actions = IsManualFragmentFinding(finding) ? [ManualFragmentCorrection(finding)] : [],
            Candidates = finding.Candidates.Select(candidate => new CliCandidate(
                new CliSubject(CliSubjectKind.Source, candidate.Path, candidate.Id),
                [])).ToArray(),
        };
    }

    private static CliSubject Subject(ContextResult result, ContextFinding finding)
    {
        var path = finding.Source?.Path ?? finding.Path ?? finding.Subject;
        var id = finding.Source?.Id ?? finding.Subject;
        if (path is null && id is null)
        {
            return result.WorkspacePath is { } workspacePath
                ? new CliSubject(CliSubjectKind.Workspace, Path: workspacePath)
                : new CliSubject(CliSubjectKind.Identifier, Id: result.Command);
        }

        return new CliSubject(
            finding.Source is null ? CliSubjectKind.Identifier : CliSubjectKind.Source,
            path,
            id,
            finding.LocationView is { } location ? new CliSourceLocation(location.Line, location.Column) : null);
    }

    private static bool IsManualFragmentFinding(ContextFinding finding)
        => finding.Code is ContextFindingCode.LineOutOfRange or ContextFindingCode.SymbolMissing;

    private static CliNextAction ManualFragmentCorrection(ContextFinding finding)
    {
        var sentence = ContextWording.ManualFragmentCorrection(finding);
        return new CliNextAction(sentence, sentence) { Kind = CliNextActionKind.Sentence };
    }

    private static IReadOnlyList<string> Reasons(ContextSource source, ContextLayer layer)
        => source.InclusionReasons
            .Concat(layer.InclusionReasons)
            .Distinct()
            .Select(ContextWording.Reason)
            .ToArray();

    private sealed record SelectedLayer(ContextDataSource Source, CliContentBlock Block, bool WasRead);
}
