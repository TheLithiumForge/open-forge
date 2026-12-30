using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.List;

internal static class RouteListWording
{
    internal static string InvalidSourceReference(string operand)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FilterNotASource(operand);

    internal static string PhysicalBoundary(string path)
        => $"{path} resolves outside the workspace and was not listed.";

    internal static string UnsupportedSource(string path)
        => $"{path} is not a routed Markdown source.";

    internal static string ReadUnavailable(string path)
        => $"{path} could not be read, so the routes below it are not listed.";

    internal static string MetadataMissing(string path)
        => $"{path} has no description in its frontmatter.";

    internal static string AuthoredForm(string path, string name)
        => $"{path} uses the compatibility entrypoint name {name}.";

    internal static string RenameEntrypoint(string path, string name)
        => $"Rename {path} to _{name}.md.";

    internal static string RepairMetadata(string id)
        => $"open-forge route update {id} --description \"...\"";

    internal static string NextReason(string action) => $"Use {action} to continue the route listing.";
}
