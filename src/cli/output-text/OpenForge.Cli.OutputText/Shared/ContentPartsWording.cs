using System.Globalization;

namespace OpenForge.Cli.OutputText.Shared;

internal static class ContentPartsWording
{
    internal static string IncludedBecause(string reason)
        => $"included because {reason}";

    internal static string Route(string route)
        => $"route: {route}";

    internal static string Scope(string scope)
        => $"scope: {scope}";

    internal static string Order(int order)
        => string.Create(CultureInfo.InvariantCulture, $"order: {order}");

    internal static string Layer(string layer)
        => $"layer: {layer}";
}
