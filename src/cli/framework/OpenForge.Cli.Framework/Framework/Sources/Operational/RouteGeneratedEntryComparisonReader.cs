using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Sources.Operational.Models.GeneratedNavigation;

namespace OpenForge.Cli.Core.Framework.Sources.Operational;

internal static class RouteGeneratedEntryComparisonReader
{
    internal static IReadOnlyList<RouteGeneratedEntryComparison> Read(
        WorkspaceLayout layout, SourceLogicalSource parent,
        SourceGeneratedEntriesFacts current,
        GeneratedNavigationRegion region,
        string? text)
    {
        if (current.State != SourceGeneratedEntriesState.Complete || text is null)
        {
            return [];
        }

        var locations = new Utf8SourceMap(text);
        var expected = region.Entries;
        var expectedBySource = expected.ToDictionary(entry => entry.CanonicalPath, StringComparer.Ordinal);
        var matched = new HashSet<string>(StringComparer.Ordinal);
        var currentOrder = new List<string>();
        var comparisons = new List<RouteGeneratedEntryComparison>();
        foreach (var entry in current.Entries)
        {
            // Index keeps this line as the person's own, so there is nothing to compare.
            if (region.AuthoredLines.Contains(text[entry.Span.Start..entry.Span.End], StringComparer.Ordinal)) continue;
            var resolved = SourceGeneratedDestinationResolver.Resolve(
                layout,
                parent.Identity.CanonicalBasePath,
                parent.Base.Form == SourceDocumentForm.Loader,
                entry.Destination);
            var expectedEntry = resolved is null ? null : expectedBySource.GetValueOrDefault(resolved);
            var location = locations.Map(entry.Span.Start, entry.Span.Length);
            if (expectedEntry is null)
            {
                comparisons.Add(new RouteGeneratedEntryComparison(
                    kind: RouteGeneratedEntryComparisonKind.Extra,
                    expected: null,
                    actual: entry.Destination,
                    location: location));
                continue;
            }

            matched.Add(expectedEntry.CanonicalPath);
            currentOrder.Add(expectedEntry.CanonicalPath);
            if (!string.Equals(entry.Destination, expectedEntry.Destination, StringComparison.Ordinal))
            {
                comparisons.Add(new RouteGeneratedEntryComparison(
                    kind: RouteGeneratedEntryComparisonKind.Path,
                    expected: expectedEntry.Destination,
                    actual: entry.Destination,
                    location: location));
            }

            if (!string.Equals(entry.Description, expectedEntry.Description, StringComparison.Ordinal))
            {
                comparisons.Add(new RouteGeneratedEntryComparison(
                    kind: RouteGeneratedEntryComparisonKind.Description,
                    expected: expectedEntry.Description,
                    actual: entry.Description,
                    location: location));
            }

            if (!entry.Tags.SequenceEqual(expectedEntry.Tags, StringComparer.Ordinal))
            {
                comparisons.Add(new RouteGeneratedEntryComparison(
                    kind: RouteGeneratedEntryComparisonKind.Tags,
                    expected: string.Join(",", expectedEntry.Tags),
                    actual: string.Join(",", entry.Tags),
                    location: location));
            }

            if (!HaveEquivalentApplyToPatterns(entry.ApplyTo.Select(pattern => pattern.Text),
                    expectedEntry.ApplyTo.Select(pattern => pattern.Text)))
            {
                comparisons.Add(new RouteGeneratedEntryComparison(
                    kind: RouteGeneratedEntryComparisonKind.ApplyTo,
                    expected: string.Join(",", expectedEntry.ApplyTo.Select(pattern => pattern.Text)),
                    actual: string.Join(",", entry.ApplyTo.Select(pattern => pattern.Text)),
                    location: location));
            }
        }

        foreach (var entry in expected.Where(entry => !matched.Contains(entry.CanonicalPath)))
        {
            comparisons.Add(new RouteGeneratedEntryComparison(
                kind: RouteGeneratedEntryComparisonKind.Missing,
                expected: entry.Destination,
                actual: null,
                location: null));
        }

        var expectedOrder = expected.Where(entry => matched.Contains(entry.CanonicalPath))
            .Select(entry => entry.CanonicalPath)
            .ToArray();
        if (currentOrder.Count == expectedOrder.Length
            && !currentOrder.SequenceEqual(expectedOrder, StringComparer.Ordinal))
        {
            comparisons.Add(new RouteGeneratedEntryComparison(
                kind: RouteGeneratedEntryComparisonKind.Order,
                expected: string.Join("|", expectedOrder),
                actual: string.Join("|", currentOrder),
                location: locations.Map(current.Entries[0].Span.Start, current.Entries[^1].Span.End - current.Entries[0].Span.Start)));
        }

        return comparisons
            .OrderBy(comparison => comparison.Kind)
            .ThenBy(comparison => comparison.Expected, StringComparer.Ordinal)
            .ThenBy(comparison => comparison.Actual, StringComparer.Ordinal)
            .ToArray();
    }

    private static bool HaveEquivalentApplyToPatterns(
        IEnumerable<string> actual,
        IEnumerable<string> expected)
    {
        var actualSet = actual.ToHashSet(StringComparer.Ordinal);
        return actualSet.SetEquals(expected);
    }
}
