using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Shared;

internal static class MetadataText
{
    internal static string Tags(string tags)
        => $"tags: {tags}";
}
