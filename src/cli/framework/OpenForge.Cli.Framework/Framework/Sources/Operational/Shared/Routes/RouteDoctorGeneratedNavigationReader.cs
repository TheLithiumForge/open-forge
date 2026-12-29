using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.GeneratedNavigation;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.OperationalContributors.Models;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Models.Locations;
using OpenForge.Cli.Core.Framework.Sources.Operational.Models.GeneratedNavigation;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes.Models;
using OpenForge.Cli.Core.Framework.Sources.Sharing;

namespace OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes;

internal sealed class RouteDoctorGeneratedNavigationReader
{
    // Doctor needs every listed page to be readable before it judges a list. From the pages only, the rows are the ones index
    // writes into an empty list, which leaves out a page it can't read.
    internal IReadOnlyList<DoctorGeneratedNavigationTargetObservation> Read(
        RouteSourceInspection inspection,
        SourceSharing? sharing,
        bool fromPagesOnly = false)
    {
        var formation = new GeneratedNavigationFormationBuilder().Build(inspection.Catalogue);
        var observations = RouteGeneratedNavigationProjection.IndexSources(inspection.Sources);
        var regionSources = formation.Sources.Where(GeneratedNavigationRegionPlanner.IsRegionSource)
            .OrderBy(source => source.Identity.CanonicalBasePath, StringComparer.Ordinal).ToArray();
        if (sharing is null)
        {
            return regionSources.Select(source => DoctorGeneratedNavigationTargetObservation.Unavailable(
                source.Identity.CanonicalBasePath,
                OperationalGeneratedNavigationState.Unavailable,
                new DoctorGeneratedNavigationContent(observations[source.Identity.CanonicalBasePath].GeneratedEntries, [], []),
                new DoctorGeneratedNavigationUnavailability(GeneratedNavigationRegionUnavailableReason.ProjectionUnavailable, "Recorded route sharing is unavailable."))).ToArray();
        }

        regionSources = regionSources.Where(source => sharing.Includes(source.Identity.CanonicalBasePath)).ToArray();
        var projection = RouteGeneratedNavigationProjection.Project(formation, observations, regionSources, sharing, fromPagesOnly);
        return projection.Regions
            .OrderBy(region => region.CanonicalPath, StringComparer.Ordinal)
            .Select(region => Project(inspection.Catalogue.Layout, region, observations[region.CanonicalPath]))
            .ToArray();
    }

    // Where the person's own lines are, so a broken link in one of them is reported as theirs.
    private static IReadOnlyList<SourceLocation> ReadAuthoredLines(RouteSourceObservation source, GeneratedNavigationRegion region)
    {
        if (source.Layers[0].Text is not { } text || source.Document?.GeneratedRegion.EntriesBlock is not { Exists: true } block) return [];
        var locations = new Utf8SourceMap(text);
        var lines = new List<SourceLocation>();
        for (var start = block.Span.Start; start < block.Span.End;)
        {
            var end = text.IndexOf('\n', start, block.Span.End - start) is var next and >= 0 ? next : block.Span.End;
            var line = text[start..end].TrimEnd('\r');
            if (line.Length > 0 && region.AuthoredLines.Contains(line, StringComparer.Ordinal) && locations.Map(start, line.Length) is { } location) lines.Add(location);
            start = end + 1;
        }

        return lines;
    }

    private static DoctorGeneratedNavigationTargetObservation Project(
        WorkspaceLayout layout, GeneratedNavigationRegion region,
        RouteSourceObservation source)
    {
        if (region.State == GeneratedNavigationRegionState.Available)
        {
            var content = new DoctorGeneratedNavigationContent(
                source.GeneratedEntries,
                region.Entries,
                RouteGeneratedEntryComparisonReader.Read(layout, source.Source, source.GeneratedEntries, region, source.Layers[0].Text))
            {
                AuthoredLines = ReadAuthoredLines(source, region),
            };
            var state = region.Change?.IsUnchanged == true
                ? OperationalGeneratedNavigationState.Current
                : OperationalGeneratedNavigationState.Changed;
            return DoctorGeneratedNavigationTargetObservation.Available(
                region.CanonicalPath,
                state,
                content);
        }

        var reason = region.UnavailableReason
            ?? throw new InvalidOperationException(
                "An unavailable generated-navigation region requires a typed reason.");
        return DoctorGeneratedNavigationTargetObservation.Unavailable(
            region.CanonicalPath,
            RouteGeneratedNavigationProjection.ReadUnavailableState(reason, nameof(reason)),
            new DoctorGeneratedNavigationContent(
                source.GeneratedEntries,
                region.Entries,
                EntryComparisons: []),
            new DoctorGeneratedNavigationUnavailability(reason, region.Cause));
    }
}
