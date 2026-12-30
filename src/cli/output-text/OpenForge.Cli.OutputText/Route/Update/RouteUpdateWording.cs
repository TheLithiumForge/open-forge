using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Update;

internal static class RouteUpdateWording
{
    internal static string Updated(string id) => $"Updated {id}";

    internal static string AlreadyMatching(string id)
        => $"{id} already has these values. Nothing to do.";

    internal static string WouldUpdate(string id) => $"Would update {id}";

    internal static string UpdatedProtected(string id)
        => $"Updated {id}, but the Template body was not copied.";

    internal static string Failed(int completed, int total)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"Route update stopped after {completed} of {total} changes.");

    internal static string Path(string path) => $"Path: {path}";

    internal static string TemplatePath(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.TemplatePath(path);

    internal static string MetadataChange(bool preview)
        => preview ? "metadata would be updated" : "metadata updated";

    internal static string TemplateBodyChange(bool preview)
        => preview ? "Template body would be added" : "Template body added";

    internal static string CombinedChange(string metadata, string body) => $"{metadata} and {body}";

    internal static string EntryUpdated(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.EntryUpdated(path);

    internal static string BodyCopied(string reference) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.BodyCopied(reference);

    internal static string ProtectedBody(string reference)
        => $"The file already has content, which was kept. The Template {reference} was not copied.";

    internal static string InvalidTarget(string reference)
        => $"{reference} is not a routed source that can be updated.";

    internal static string InvalidTemplate(string reference)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.InvalidTemplate(reference);

    internal static string FrontmatterUnsafe(string path, string reason)
        => $"The frontmatter of {path} cannot be rewritten safely: {reason}.";

    internal static string MetadataPreservationUnsafe(string path)
        => $"Other frontmatter keys in {path} could not be preserved, so nothing was changed.";
}
