using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Completion;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Sources.Routing;
using OpenForge.Cli.Core.Framework.Sources.Shared.Destinations;

namespace OpenForge.Cli.Core.Framework.GeneratedNavigation;

internal sealed class GeneratedNavigationRegionPlanner
{
    // A line in the Loader needs a tag. This is the one Index gives a folder that isn't one of the known categories.
    private const string LoaderRowTag = "Workspace";

    internal static string UnreadableChildCause(string path) => $"{path} needs readable frontmatter with a description and tags.";

    internal GeneratedNavigationRegion Plan(
        GeneratedNavigationProjectionRequest request,
        GeneratedNavigationRegionInput input)
    {
        var original = input.Document;
        // A README with nothing to list stays exactly as its author wrote it.
        if (input.Source.Base.Form == SourceDocumentForm.ReadmeEntrypoint && original?.GeneratedRegion.State == MarkdownGeneratedRegionState.Absent
            && ReadChildren(request, input.Source, original) is { IsComplete: true } listed && listed.ReadValue().Count == 0)
            return GeneratedNavigationRegion.Available(input.Source, [], BuildChange(original, new MarkdownTextSpan(original.Source.Length, 0), string.Empty, string.Empty));
        var append = request.AddMissingEntries && original?.GeneratedRegion.State == MarkdownGeneratedRegionState.Absent;
        if (append && original is not null)
        {
            var candidate = MarkdownEntriesSectionReader.AppendEntriesSection(original.Source);
            input = new GeneratedNavigationRegionInput(input.Source, new MarkdownDocumentParser().Parse(candidate));
        }
        var document = ReadRegionDocument(input);
        if (!document.IsComplete)
        {
            return GeneratedNavigationRegion.Unavailable(
                input.Source,
                document.ReadUnavailableReason(),
                document.ReadCause());
        }

        var childProjection = ReadChildren(request, input.Source, original ?? document.ReadValue());
        if (!childProjection.IsComplete)
        {
            return GeneratedNavigationRegion.Unavailable(
                input.Source,
                childProjection.ReadUnavailableReason(),
                childProjection.ReadCause());
        }

        var observedLoader = ReadObservedLoader(request, input.Source);
        var entryProjection = BuildEntries(request, input.Source, observedLoader ?? document.ReadValue(), childProjection.ReadValue());
        if (!entryProjection.IsComplete)
        {
            return GeneratedNavigationRegion.Unavailable(
                input.Source,
                entryProjection.ReadUnavailableReason(),
                entryProjection.ReadCause());
        }

        return BuildRegion(request.Formation.Catalogue.Layout, input.Source, document.ReadValue(), entryProjection.ReadValue(), observedLoader,
            request, append ? original : null);
    }

    // When an operation rewrites the Loader from the payload, the user's authored links live in the
    // Loader as it is on disk, so they are carried over from there.
    private static MarkdownDocumentFacts? ReadObservedLoader(
        GeneratedNavigationProjectionRequest request,
        SourceLogicalSource source)
    {
        return source.Base.Form == SourceDocumentForm.Loader && request.ObservedLoaderSource is { } observed
            ? new MarkdownDocumentParser().Parse(observed.Replace("\r\n", "\n", StringComparison.Ordinal))
            : null;
    }

    internal GeneratedNavigationRegion PlanProjectedEntries(WorkspaceLayout layout, GeneratedNavigationRegionInput input,
        IReadOnlyList<GeneratedNavigationEntry> entries)
    {
        var document = ReadRegionDocument(input);
        if (!document.IsComplete)
        {
            return GeneratedNavigationRegion.Unavailable(
                input.Source,
                document.ReadUnavailableReason(),
                document.ReadCause());
        }

        return BuildRegion(layout, input.Source, document.ReadValue(), entries, observedLoader: null);
    }

    private static GeneratedNavigationProjectionStage<MarkdownDocumentFacts> ReadRegionDocument(
        GeneratedNavigationRegionInput input)
    {
        if (!IsRegionSource(input.Source))
        {
            return GeneratedNavigationProjectionStage<MarkdownDocumentFacts>.Unavailable(
                GeneratedNavigationRegionUnavailableReason.RegionSourceUnsupported,
                "Generated navigation can only target the Loader or a recognized entrypoint.");
        }

        if (input.Document is not { } document)
        {
            return GeneratedNavigationProjectionStage<MarkdownDocumentFacts>.Unavailable(
                GeneratedNavigationRegionUnavailableReason.SourceDocumentUnavailable,
                input.UnavailableCause
                    ?? "The generated navigation source document is unavailable.");
        }

        if (document.GeneratedRegion.State != MarkdownGeneratedRegionState.Complete
            || document.GeneratedRegion.EntriesBlock is not { } block)
        {
            return GeneratedNavigationProjectionStage<MarkdownDocumentFacts>.Unavailable(
                ReadGeneratedRegionReason(document.GeneratedRegion.State),
                document.GeneratedRegion.Cause
                    ?? "The document does not contain one complete generated Entries section.");
        }

        var beforeBody = document.Source[block.Span.Start..block.Span.End];
        if (ContainsUnsupportedLineEnding(beforeBody) || ContainsUnsupportedLineEnding(block.LineEnding))
        {
            return GeneratedNavigationProjectionStage<MarkdownDocumentFacts>.Unavailable(
                GeneratedNavigationRegionUnavailableReason.GeneratedRegionLineEndingUnsupported,
                "The generated Entries section uses an unsupported line ending.");
        }

        return GeneratedNavigationProjectionStage<MarkdownDocumentFacts>.Complete(document);
    }

    private static GeneratedNavigationRegion BuildRegion(
        WorkspaceLayout layout,
        SourceLogicalSource source,
        MarkdownDocumentFacts document,
        IReadOnlyList<GeneratedNavigationEntry> entries,
        MarkdownDocumentFacts? observedLoader,
        GeneratedNavigationProjectionRequest? request = null,
        MarkdownDocumentFacts? appendTo = null)
    {
        try
        {
            var roots = new SourceContentRoots(layout);
            var linkSource = observedLoader ?? document;
            var authoredLines = ReadAuthoredLines(layout, source, linkSource, entries, request);
            if (observedLoader is null) authoredLines = KeepOpenItem(document, authoredLines);
            if (source.Base.Form == SourceDocumentForm.Loader && request?.LoaderEdit is { } loaderEdit)
            {
                authoredLines = ApplyLoaderEdit(roots, authoredLines, loaderEdit);
            }
            var expectedBody = BuildExpectedBlock(document, entries, authoredLines);
            var change = appendTo is null
                ? BuildGeneratedChange(document, expectedBody)
                : AppendSection(appendTo, document, expectedBody);
            return GeneratedNavigationRegion.Available(source, entries, change) with
            {
                AuthoredLinkCount = authoredLines.TakeWhile(line => line.Length > 0).Count(line => !MarkdownEntryRowParser.IsOwnText(line)),
                AuthoredLines = authoredLines,
            };
        }
        catch (ArgumentException exception)
        {
            return GeneratedNavigationRegion.Unavailable(
                source,
                GeneratedNavigationRegionUnavailableReason.ProjectionUnavailable,
                exception.Message);
        }
    }

    // The Loader's Entries are the user's list of what is switched on. When membership is preserved,
    // a root folder that exists on disk but is no longer listed stays off, and an empty list stays empty.
    // Only roots the operation itself turns on join the list.
    private static IReadOnlyList<string> ReadLoaderRootPaths(
        GeneratedNavigationProjectionRequest request,
        MarkdownDocumentFacts document)
    {
        var structural = request.Topology.LoaderRootPaths
            .Where(path => !SourceLogicalPath.IsOutsideSource(request.Formation.Catalogue.Layout, path)).ToArray();
        if (!request.PreserveLoaderMembership)
        {
            return structural;
        }

        var listed = SourceLoaderEntriesParser.Parse(request.Formation.Catalogue.Layout, request.ObservedLoaderSource ?? document.Source);
        if (listed.State != SourceLoaderEntriesParseState.Valid)
        {
            return structural;
        }

        var listedRoots = listed.Destinations
            .Where(destination => destination.State == SourceLoaderDestinationParseState.Valid)
            .Select(destination => destination.CanonicalPath)
            .ToHashSet(StringComparer.Ordinal);
        return structural
            .Where(path => !request.TurnedOffLoaderRoots.Contains(path)
                && (listedRoots.Contains(path) || request.TurnedOnLoaderRoots.Contains(path)))
            .ToArray();
    }

    internal static bool IsRegionSource(SourceLogicalSource source) => IsRegionForm(source.Base.Form);

    internal static bool IsRegionForm(SourceDocumentForm form) => form == SourceDocumentForm.Loader || SourceFormClassifier.IsEntrypoint(form);

    private static GeneratedNavigationProjectionStage<IReadOnlyList<SourceLogicalSource>> ReadChildren(
        GeneratedNavigationProjectionRequest request,
        SourceLogicalSource parent,
        MarkdownDocumentFacts document)
    {
        IReadOnlyList<string>? childPaths = parent.Base.Form == SourceDocumentForm.Loader
            ? ReadLoaderRootPaths(request, document)
            : request.Topology.FindByPath(parent.Identity.CanonicalBasePath)?.ChildPaths;
        if (childPaths is null)
        {
            return GeneratedNavigationProjectionStage<IReadOnlyList<SourceLogicalSource>>.Unavailable(
                GeneratedNavigationRegionUnavailableReason.TopologyUnavailable,
                "The generated navigation parent is not present in the accepted route topology.");
        }

        var selected = new List<SourceLogicalSource>();
        var physicalPaths = new HashSet<string>(PhysicalIdentityTracker.PathComparer);
        foreach (var childPath in childPaths)
        {
            if (!request.Sharing.Includes(childPath)) continue;
            var child = request.FindSource(childPath);
            if (child is null)
            {
                return GeneratedNavigationProjectionStage<IReadOnlyList<SourceLogicalSource>>.Unavailable(
                    GeneratedNavigationRegionUnavailableReason.TopologyUnavailable,
                    "The accepted route topology identifies a source unavailable to generated navigation.");
            }

            if (child.Base.Form == SourceDocumentForm.OverwriteCompanion)
            {
                continue;
            }

            if (PhysicalIdentityTracker.PathComparer.Equals(
                    child.Base.PhysicalPath,
                    parent.Base.PhysicalPath))
            {
                return GeneratedNavigationProjectionStage<IReadOnlyList<SourceLogicalSource>>.Unavailable(
                    GeneratedNavigationRegionUnavailableReason.TopologyUnsafe,
                    "A direct routed child aliases its containing generated navigation region.");
            }

            if (physicalPaths.Add(child.Base.PhysicalPath))
            {
                selected.Add(child);
            }
        }

        return GeneratedNavigationProjectionStage<IReadOnlyList<SourceLogicalSource>>.Complete(selected);
    }

    private static GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>> BuildEntries(
        GeneratedNavigationProjectionRequest request,
        SourceLogicalSource parent,
        MarkdownDocumentFacts document,
        IReadOnlyList<SourceLogicalSource> children)
    {
        var projected = new List<GeneratedNavigationEntry>();
        var destinations = new HashSet<string>(StringComparer.Ordinal);
        var listedRows = request.FromPagesOnly ? null : GeneratedNavigationListedRows.Read(request.Formation.Catalogue, parent, document);
        foreach (var child in children)
        {
            if (!TryReadDestination(request, parent, child, out var destination, out var cause))
            {
                return GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>>.Unavailable(
                    GeneratedNavigationRegionUnavailableReason.DestinationUnsafe,
                    cause);
            }

            if (!destinations.Add(destination))
            {
                return GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>>.Unavailable(
                    GeneratedNavigationRegionUnavailableReason.DestinationConflict,
                    "Direct routed children produce a duplicate generated navigation destination.");
            }

            var showsOnlyName = request.Formation.Catalogue.ShowsOnlyName(child);
            var metadata = showsOnlyName ? SourceAuthoredMetadataFacts.WithoutValues(SourceAuthoredMetadataState.Missing) : request.FindMetadata(child);
            if (metadata is null || metadata.State == SourceAuthoredMetadataState.NotApplicable)
            {
                return GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>>.Unavailable(
                    GeneratedNavigationRegionUnavailableReason.MetadataUnavailable,
                    "Every direct routed child requires complete authored source metadata or eligible observed metadata.");
            }

            var rows = listedRows?[child.Identity.CanonicalBasePath].ToArray() ?? [];
            var incomplete = metadata.State == SourceAuthoredMetadataState.Missing && !IsPartialMetadataSource(child.Base.Form);
            if (incomplete || metadata.State == SourceAuthoredMetadataState.Malformed || metadata.ApplyTo.State == ApplyToMetadataState.Invalid)
            {
                if (request.RequireReadableMetadata)
                {
                    return GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>>.Unavailable(
                        incomplete ? GeneratedNavigationRegionUnavailableReason.MetadataUnavailable : GeneratedNavigationRegionUnavailableReason.MetadataInvalid,
                        UnreadableChildCause(child.Identity.CanonicalBasePath));
                }

                // A page whose metadata can't be read never stops the other rows. It keeps the row it has.
                if ((GeneratedNavigationListedRows.Choose(rows, child) ?? rows.FirstOrDefault()) is { } kept) projected.Add(FormEntry(child, destination, kept.Description, kept.Tags, kept.ApplyTo));
                continue;
            }

            // The page's own description, tags and conditions win. What it doesn't say comes from the line that already lists it.
            var complete = metadata.State == SourceAuthoredMetadataState.Complete;
            var listed = GeneratedNavigationListedRows.Choose(rows, child);
            var description = MarkdownEntryRowFormatter.ToOneLine((metadata.IsDescriptionDerived ? null : metadata.ObservedDescription)
                ?? listed?.Description ?? metadata.Description ?? string.Empty);
            if (description.Length == 0)
                description = metadata.FrameworkMetadata?.HasUnusableField == true || showsOnlyName || request.Formation.Catalogue.IsLinked(child)
                    ? FrameworkMetadataDescriptionDeriver.ReadFileName(child.Identity.CanonicalBasePath) : child.Identity.AutomaticId;
            // Index never writes metadata into a README, so its line keeps saying what the README doesn't.
            var open = !complete || child.Base.Form == SourceDocumentForm.ReadmeEntrypoint && metadata.FrameworkMetadata?.HasUnusableField != true;
            var applyTo = !open || listed is null || metadata.ApplyTo.State != ApplyToMetadataState.Absent ? metadata.ApplyTo.Patterns : listed.ApplyTo;
            var tags = complete ? metadata.Tags : metadata.ObservedTags;
            if (open && tags.Count == 0 && listed is not null) tags = listed.Tags;
            if (complete && child.Base.Form == SourceDocumentForm.Skill) tags = ["Skill"];

            // An existing primary Loader row needs tags. A protected catalogue without
            // usable tags cannot supply them, so keep its last valid declaration.
            if (request.AddMissingEntries && parent.Base.Form == SourceDocumentForm.Loader && tags.Count == 0 && listed is { Tags.Count: > 0 })
            {
                projected.Add(FormEntry(child, destination, listed.Description, listed.Tags, listed.ApplyTo));
                continue;
            }
            if (parent.Base.Form == SourceDocumentForm.Loader && tags.Count == 0) tags = [LoaderRowTag];

            projected.Add(FormEntry(child, destination, description, tags, applyTo) with
            {
                ListedAs = listed?.Description,
                UnusableTags = metadata.FrameworkMetadata?.UnusableTags ?? [],
                LostTags = [.. rows.SelectMany(row => row.Tags).Where(FrameworkDocumentMetadataTagGrammar.IsRequired).Distinct(StringComparer.Ordinal).Except(tags, StringComparer.Ordinal)],
                LostApplyTo = applyTo.Count > 0 ? [] : [.. rows.SelectMany(row => row.ApplyTo).Select(pattern => pattern.Text).Distinct(StringComparer.Ordinal)],
            });
        }

        var entries = projected
            .OrderBy(entry => entry.Destination, StringComparer.Ordinal)
            .ThenBy(entry => entry.CanonicalPath, StringComparer.Ordinal)
            .ToArray();
        return GeneratedNavigationProjectionStage<IReadOnlyList<GeneratedNavigationEntry>>.Complete(entries);
    }

    private static GeneratedNavigationEntry FormEntry(
        SourceLogicalSource child, string destination, string description, IReadOnlyList<string> tags, IReadOnlyList<ApplyToPattern> applyTo)
    {
        var tagsSuffix = tags.Count == 0 ? string.Empty : $" - {string.Join(' ', tags.Select(tag => $"#{tag}"))}";
        return new GeneratedNavigationEntry(child, description, destination, tags,
            line: $"- [{MarkdownEntryRowFormatter.FormatLabel(description)}]({destination}){tagsSuffix}{MarkdownEntryRowFormatter.FormatApplyToSuffix(applyTo)}")
        {
            ApplyTo = applyTo,
        };
    }

    private static bool IsPartialMetadataSource(SourceDocumentForm form)
        => form == SourceDocumentForm.Markdown || SourceFormClassifier.IsEntrypoint(form);

    private static GeneratedNavigationRegionUnavailableReason ReadGeneratedRegionReason(
        MarkdownGeneratedRegionState state)
        => state switch
        {
            MarkdownGeneratedRegionState.Absent => GeneratedNavigationRegionUnavailableReason.GeneratedRegionMissing,
            MarkdownGeneratedRegionState.Invalid => GeneratedNavigationRegionUnavailableReason.GeneratedRegionInvalid,
            MarkdownGeneratedRegionState.Unavailable => GeneratedNavigationRegionUnavailableReason.GeneratedRegionUnavailable,
            MarkdownGeneratedRegionState.Complete => GeneratedNavigationRegionUnavailableReason.ProjectionUnavailable,
            _ => throw new ArgumentOutOfRangeException(nameof(state), state, "The generated region state is not defined."),
        };

    private static bool TryReadDestination(
        GeneratedNavigationProjectionRequest request,
        SourceLogicalSource parent,
        SourceLogicalSource child,
        out string destination,
        out string cause)
    {
        destination = string.Empty;
        cause = string.Empty;
        var parentDirectory = SourceLogicalPath.ReadParent(parent.Identity.CanonicalBasePath);
        var prefix = parentDirectory + "/";
        var childPath = child.Identity.CanonicalBasePath;
        if (parent.Base.Form != SourceDocumentForm.Loader && !childPath.StartsWith(prefix, StringComparison.Ordinal))
        {
            cause = "A direct routed child does not have a safe containing-file-relative destination.";
            return false;
        }

        var layout = request.Formation.Catalogue.Layout;
        var relative = childPath.StartsWith(prefix, StringComparison.Ordinal)
            ? childPath[prefix.Length..]
            : Path.GetRelativePath(
                SourceLogicalPath.ToLexicalPath(layout.Workspace.LexicalRoot, parentDirectory),
                SourceLogicalPath.ToLexicalPath(layout.Workspace.LexicalRoot, childPath)).Replace('\\', '/');
        if (relative.Length == 0)
        {
            cause = "A direct routed child does not have a non-empty destination.";
            return false;
        }

        var segments = relative.Split('/');
        if (segments.Any(segment => !SourceLogicalPath.IsCanonicalSegment(segment)
                && !(segment == ".." && parent.Base.Form == SourceDocumentForm.Loader)))
        {
            cause = "A direct routed child destination contains a non-canonical path segment.";
            return false;
        }

        try
        {
            destination = SourceDestinationEncoder.EncodePath(relative);
            return SourceGeneratedDestinationResolver.Resolve(layout, parent.Identity.CanonicalBasePath, parent.Base.Form == SourceDocumentForm.Loader, destination) == childPath;
        }
        catch (EncoderFallbackException)
        {
            cause = "A direct routed child destination is not valid strict UTF-8.";
            return false;
        }
    }

    private static string BuildExpectedBlock(
        MarkdownDocumentFacts document,
        IReadOnlyList<GeneratedNavigationEntry> entries,
        IReadOnlyList<string> authoredLines)
    {
        var block = document.GeneratedRegion.EntriesBlock
            ?? throw new InvalidOperationException("A complete Entries section requires its block boundary.");
        var lineEnding = block.LineEnding;
        string[] lines = [.. entries.Select(entry => entry.Line), .. authoredLines];
        var list = lines.Length == 0 ? MarkdownEntriesSectionReader.EmptyEntry : string.Join(lineEnding, lines);
        if (block.Exists)
        {
            return $"{list}{lineEnding}";
        }

        var content = document.GeneratedRegion.ContentSpan
            ?? throw new InvalidOperationException("A complete Entries section requires its content boundary.");
        var leadingBreaks = document.Source.AsSpan(content.Start, block.Span.Start - content.Start).Count('\n');
        var prefix = string.Concat(Enumerable.Repeat(lineEnding, Math.Max(0, 2 - leadingBreaks)));
        return $"{prefix}{list}{lineEnding}{lineEnding}";
    }

    // The last item can go on below the list, for example with a nested list. A generated row never does, so the item is
    // a person's own. When the generated row for its page replaced its first line, it stays whole after a blank line.
    private static IReadOnlyList<string> KeepOpenItem(MarkdownDocumentFacts document, IReadOnlyList<string> authoredLines)
    {
        if (document.GeneratedRegion.EntriesBlock is not { Exists: true } block
            || block.Span.End == document.Source.Length
            || document.Source[block.Span.End] is not (' ' or '\t')) return authoredLines;
        var firstLine = GeneratedNavigationListedRows.ReadLines(document, block)[^1];
        return authoredLines.LastOrDefault() == firstLine ? authoredLines : [.. authoredLines, string.Empty, firstLine];
    }

    // Every line a person wrote stays as written, after the generated rows and in its original order.
    private static IReadOnlyList<string> ReadAuthoredLines(
        WorkspaceLayout layout,
        SourceLogicalSource source,
        MarkdownDocumentFacts document,
        IReadOnlyList<GeneratedNavigationEntry> entries,
        GeneratedNavigationProjectionRequest? request)
    {
        var roots = new SourceContentRoots(layout);
        if (document.GeneratedRegion.EntriesBlock is not { Exists: true } block)
        {
            return [];
        }

        var authored = new List<string>();
        var generated = entries.ToDictionary(entry => entry.CanonicalPath, StringComparer.Ordinal);
        var aliases = request?.Formation.Catalogue.Aliases ?? new Dictionary<string, string>(StringComparer.Ordinal);
        var outside = SourceLogicalPath.IsOutsideSource(layout, source.Base.CanonicalPath);
        var isLoader = source.Base.Form == SourceDocumentForm.Loader;
        foreach (var line in GeneratedNavigationListedRows.ReadLines(document, block))
        {
            if (string.IsNullOrWhiteSpace(line) || line == MarkdownEntriesSectionReader.EmptyEntry
                || MarkdownEntriesSectionReader.IsRetiredGuard(line)) continue;
            if (MarkdownEntryRowParser.IsOwnText(line))
            {
                authored.Add(line);
                continue;
            }

            // In an outside catalogue, a row that stays inside the registered folder and reaches a routed
            // child, directly or through a proven physical alias, is that child's generated row.
            // Every other row there, including a link that leaves the folder, is authored.
            // The same goes anywhere for a row that can't be read.
            var readable = MarkdownEntryRowParser.TryParse(line, out var row, out _);
            var page = ReadGeneratedRow(row?.Destination ?? MarkdownEntryRowParser.ReadDestination(line));
            // One line becomes the row of its page. Another plain link to that page, with a label of its own, stays.
            var second = page?.ListedAs is { } label && row is { Tags.Count: 0, ApplyTo.Count: 0 }
                && row.Description != label && row.Description != page.Description && row.Description != page.Source.Identity.AutomaticId;
            if (second || page is null && (!readable || outside))
            {
                authored.Add(line);
                continue;
            }

            if (row is null || outside) continue;

            var path = isLoader
                ? SourceGeneratedDestinationResolver.Resolve(roots, source.Identity.CanonicalBasePath, true, row.Destination)
                : null;

            // Direct nested catalogue rows belong to the loader's authored membership.
            // Structural topology does not generate them or acquire their metadata.
            // Generated rows only point to Markdown files, so any other link is authored too.
            if (!SourceGeneratedDestinationResolver.IsMarkdown(row.Destination)
                || path is not null && !generated.ContainsKey(path) && RetainNestedCatalogue(roots, path, request)
                || SourceGeneratedDestinationResolver.IsAuthoredLink(row.Destination)
                && (roots.IsDefault || !isLoader || path is null))
            {
                authored.Add(line);
            }
        }

        return authored;

        GeneratedNavigationEntry? ReadGeneratedRow(string? destination)
            => destination is not null
                && SourceGeneratedDestinationResolver.Resolve(layout, source.Base.CanonicalPath, isLoader, destination) is { } reached
                ? generated.GetValueOrDefault(aliases.GetValueOrDefault(reached) ?? reached) : null;
    }

    private static bool RetainNestedCatalogue(SourceContentRoots roots, string path, GeneratedNavigationProjectionRequest? request)
    {
        if (!SourceFormClassifier.IsEntrypointPath(path)) return false;
        var directory = SourceLogicalPath.ReadParent(path);
        if (!SourceLogicalPath.IsPrimarySource(roots, directory)
            || SourceLogicalPath.IsPrimaryCategoryDirectory(roots, directory)) return false;
        if (request is null) return true;
        return request.FindSource(path) is { } source && source.Identity.CanonicalBasePath == path
            && SourceFormClassifier.IsEntrypoint(source.Base.Form)
            && request.Sharing.Includes(path) && !request.TurnedOffLoaderRoots.Contains(path);
    }

    private static IReadOnlyList<string> ApplyLoaderEdit(SourceContentRoots roots, IReadOnlyList<string> rows, GeneratedNavigationLoaderEdit edit)
    {
        var result = new List<string>();
        var replaced = false;
        foreach (var line in rows)
        {
            if (MarkdownEntryRowParser.TryParse(line, out var row, out _)
                && edit.Covers(SourceLoaderDestinationParser.Parse(roots, row.Destination).CanonicalPath))
            {
                if (!replaced && edit.Row is { } replacement) result.Add(replacement);
                replaced = true;
            }
            else result.Add(line);
        }

        if (!replaced && edit.Row is { } appended) result.Add(appended);
        return result;
    }

    private static GeneratedNavigationBoundedChange AppendSection(
        MarkdownDocumentFacts original, MarkdownDocumentFacts candidate, string expectedBlock)
    {
        var start = original.Source.Length;
        if (candidate.GeneratedRegion.EntriesBlock is not { } block || block.Span.Start < start
            || block.Span.End != candidate.Source.Length)
            throw new ArgumentException("Entries could not be added at the end of the document.");
        return BuildChange(original, new MarkdownTextSpan(start, 0), string.Empty,
            candidate.Source[start..block.Span.Start] + expectedBlock);
    }

    private static GeneratedNavigationBoundedChange BuildGeneratedChange(MarkdownDocumentFacts document, string expectedBlock)
    {
        var content = document.GeneratedRegion.ContentSpan
            ?? throw new InvalidOperationException("A complete Entries section requires its content boundary.");
        var block = document.GeneratedRegion.EntriesBlock
            ?? throw new InvalidOperationException("A complete Entries section requires its block boundary.");
        var guards = MarkdownEntriesSectionReader.ReadRetiredGuardSpans(document.Source, content);
        if (guards.Count == 0)
        {
            return BuildChange(document, block.Span, document.Source[block.Span.Start..block.Span.End], expectedBlock);
        }

        // Only known obsolete guard text is removed outside the generated list.
        // Authored prose and every surrounding line ending retain their bytes.
        var edits = guards.Select(span => (Span: span, Text: string.Empty))
            .Append((Span: block.Span, Text: expectedBlock))
            .OrderBy(edit => edit.Span.Start)
            .ThenBy(edit => edit.Span.Length);
        var builder = new StringBuilder();
        var cursor = content.Start;
        foreach (var edit in edits)
        {
            builder.Append(document.Source, cursor, edit.Span.Start - cursor);
            builder.Append(edit.Text);
            cursor = edit.Span.End;
        }

        builder.Append(document.Source, cursor, content.End - cursor);
        return BuildChange(document, content, document.Source[content.Start..content.End], builder.ToString());
    }

    private static bool ContainsUnsupportedLineEnding(string content)
    {
        for (var index = 0; index < content.Length; index++)
        {
            if (content[index] != '\r')
            {
                continue;
            }

            if (index + 1 >= content.Length || content[index + 1] != '\n')
            {
                return true;
            }

            index++;
        }

        return false;
    }

    private static GeneratedNavigationBoundedChange BuildChange(
        MarkdownDocumentFacts document,
        MarkdownTextSpan contentSpan,
        string beforeBody,
        string expectedBody)
    {
        var source = document.Source;
        var prefix = source[..contentSpan.Start];
        var suffix = source[contentSpan.End..];
        var location = new Utf8SourceMap(source).Map(
            contentSpan.Start,
            contentSpan.Length);
        return new GeneratedNavigationBoundedChange(
            new GeneratedNavigationBoundedChangeInput
            {
                ContentLocation = location,
                BeforeBody = beforeBody,
                ExpectedBody = expectedBody,
                Prefix = prefix,
                Suffix = suffix,
            });
    }

    private sealed record GeneratedNavigationProjectionStage<T>
        where T : class
    {
        private GeneratedNavigationProjectionStage(
            T? value,
            GeneratedNavigationRegionUnavailableReason? unavailableReason,
            string? cause)
        {
            Value = value;
            UnavailableReason = unavailableReason;
            Cause = cause;
        }

        internal bool IsComplete => UnavailableReason is null;

        private T? Value { get; }

        private GeneratedNavigationRegionUnavailableReason? UnavailableReason { get; }

        private string? Cause { get; }

        internal T ReadValue()
            => Value
                ?? throw new InvalidOperationException("A complete generated navigation stage requires its value.");

        internal GeneratedNavigationRegionUnavailableReason ReadUnavailableReason()
            => UnavailableReason
                ?? throw new InvalidOperationException("An unavailable generated navigation stage requires a typed reason.");

        internal string ReadCause()
            => Cause
                ?? throw new InvalidOperationException("An unavailable generated navigation stage requires a cause.");

        internal static GeneratedNavigationProjectionStage<T> Complete(T value)
        {
            ArgumentNullException.ThrowIfNull(value);
            return new(value, null, null);
        }

        internal static GeneratedNavigationProjectionStage<T> Unavailable(
            GeneratedNavigationRegionUnavailableReason reason,
            string cause)
        {
            if (!Enum.IsDefined(reason))
            {
                throw new ArgumentOutOfRangeException(nameof(reason), reason, "The unavailable reason is not defined.");
            }

            ArgumentException.ThrowIfNullOrWhiteSpace(cause);
            return new(null, reason, cause);
        }
    }
}
