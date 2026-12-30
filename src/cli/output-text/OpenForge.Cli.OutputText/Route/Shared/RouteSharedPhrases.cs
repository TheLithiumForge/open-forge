using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Shared;

internal static class RouteSharedPhrases
{
    internal static string FormatBefore(string beforeText)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.BeforeHash(beforeText);

    internal static string FormatAfter(string afterText)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.AfterHash(afterText);

    internal static string FormatTheExtension(string ownerText)
        => $"the {ownerText} Extension";

    internal static string InspectSelection(string reference, int count)
        => string.Create(CultureInfo.InvariantCulture, $"\"{reference}\" matches {count} paths. Choose the one to inspect.");

    internal static string MoveSelection(string reference, int count)
        => string.Create(CultureInfo.InvariantCulture, $"\"{reference}\" matches {count} paths. Choose the one to move.");

    internal static string RemoveSelection(string reference, int count)
        => string.Create(CultureInfo.InvariantCulture, $"\"{reference}\" matches {count} paths. Choose the one to remove.");

    internal static string UpdateSelection(string reference, int count)
        => string.Create(CultureInfo.InvariantCulture, $"\"{reference}\" matches {count} paths. Choose the one to update.");
}
