namespace OpenForge.Cli.Core.Framework.GeneratedNavigation.Models;

/// <summary>What the lines of a list said about when a page loads, and the page's own metadata doesn't: required tags and patterns.</summary>
internal sealed record GeneratedNavigationLineLoss(IReadOnlyList<string> Tags, IReadOnlyList<string> ApplyTo)
{
    /// <summary>A line loaded the page for every file, and the page's own patterns limit it now.</summary>
    internal bool EveryFile { get; init; }

    /// <summary>The page has patterns of its own.</summary>
    internal bool IsLimited { get; init; }
}
