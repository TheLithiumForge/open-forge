using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Create;

internal static class RouteCreateWording
{
    internal static string Created(string path, string id) => $"Created {path}  ({id})";

    internal static string WouldCreate(string path, string id) => $"Would create {path}  ({id})";

    internal static string AlreadyMatching(string path)
        => $"{path} already has the requested content. Nothing to do.";

    internal static string Failed(int completed, int total)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"Route create stopped after {completed} of {total} changes.");

    internal static string Listed(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Listed(path);

    internal static string WouldList(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.WouldList(path);

    internal static string BodyCopied(string reference) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.BodyCopied(reference);

    internal static string CreatedEffect(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Created(path);

    internal static string WouldCreateEffect(string path) => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatWouldCreate(path);

    internal static string NotStarted(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatNotStarted(path);

    internal static string Unknown(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatFinalStateUnknown(path);

    internal static string FailedEffect(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatFailed(path);

    internal static string MetadataDescription(string value) => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.MetadataDescription(value);

    internal static string MetadataResponsibility(string value) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.MetadataResponsibility(value);

    internal static string MetadataApplyTo(IReadOnlyList<string> values)
        => $"Applies to: {string.Join(", ", values.Select(value => $"'{value}'"))}";

    internal static string TemplatePath(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.TemplatePath(path);

    internal static string FileHeader(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FileHeader(path);

    internal static string EntriesSection(string path) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.EntriesSection(path);

    internal static string Verification(string value) => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Verification(value);

    internal static string InvalidTemplate(string reference)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.InvalidTemplate(reference);

    internal static string ParentMissing(string folder)
        => $"{folder} has no entrypoint, so the file cannot be listed. Create the route first.";

    internal static string TargetContentDiffers(string path)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.TargetContentDiffers(path);

    internal static string TemplateUnsafe(string reference)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatTheTemplateCouldNotBeVerifiedSafely(reference);

    internal static string TemplateUnavailable(string reference)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatTheTemplateCouldNotBeRead(reference);

    internal static string IdentityCollision(string id)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.IdentityCollision(id);

    internal static string OptionalMetadataTitle()
        => "Optional metadata is missing";

    internal static string WouldCreateWithoutOptionalMetadata(string path)
        => $"Would create {path} without optional description or tags.";

    internal static string CreatedWithoutOptionalMetadata(string path)
        => $"Created {path} without optional description or tags.";

    internal static string CurrentWithoutOptionalMetadata(string path)
        => $"{path} has no optional description or tags.";

    internal static string OptionalMetadataMissing(string path)
        => $"Optional metadata is missing for {path}.";

    internal static string AddOptionalDescriptionOrTag()
        => "Add a description or tags when useful. See open-forge route update --help.";

    internal static string OptionalMetadataNext(string command)
        => $"Add a description or tags when useful. See {command}.";
}
