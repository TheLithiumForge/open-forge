using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Inspect;

internal static class RouteInspectWording
{
    internal static string MatchingFilesSummary(string count, string scope, string completeness)
        => $"""
            Matching files: {count}
            Scan scope: {scope}
            Scan completeness: {completeness}
            """;

    internal static string MatchingListedPaths(int listed, int? count)
        => string.Create(CultureInfo.InvariantCulture, $"Listed paths: {listed} of {count}");

    internal static string UnknownSource(string reference)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.UnknownSource(reference);

    internal static string InvalidSourceReference(string operand)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FilterNotASource(operand);

    internal static string MissingSourceFile(string path)
        => $"{path} does not exist.";

    internal static string UnsupportedSource(string path)
        => $"{path} is not a Markdown source Open Forge routes.";

    internal static string AutomaticIdNotUnique(string id, string other)
        => $"The ID {id} also matches {other}. Use the exact path to be sure.";

    internal static string CompatibilityEntrypoint(string path, string name, string folder)
        => $"{path} uses the compatibility name {name}; the canonical name is _{folder}.md.";

    internal static string NotRouted(string path)
        => $"{path} is not reachable from any route, so agents never load it automatically.";

    internal static string Detached(string path)
        => $"{path} belongs to a route that no Loader entry reaches.";

    internal static string ValidOverwrite(string path, string basePath)
        => $"{path} is read together with {basePath}.";

    internal static string InspectionIncomplete(string path)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.InspectionIncomplete(path);
}
