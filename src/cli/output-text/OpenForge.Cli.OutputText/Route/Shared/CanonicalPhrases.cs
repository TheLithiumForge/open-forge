namespace OpenForge.Cli.OutputText.Route.Shared;

internal static class CanonicalPhrases
{
    internal static string Listed(string path)
        => $"Listed in {path}";

    internal static string WouldList(string path)
        => $"Would list it in {path}";

    internal static string BodyCopied(string reference)
        => $"Body copied from the Template {reference}";

    internal static string Created(string path)
        => $"Created {path}";

    internal static string FormatNotStarted(string pathText)
        => $"{pathText}  not started";

    internal static string FormatFinalStateUnknown(string pathText)
        => $"{pathText}  final state unknown";

    internal static string FormatFailed(string pathText)
        => $"{pathText}  failed";

    internal static string MetadataResponsibility(string value)
        => $"responsibility: {value}";

    internal static string TemplatePath(string path)
        => $"Template: {path}";

    internal static string FileHeader(string path)
        => $"--- {path} (new file) ---";

    internal static string EntriesSection(string path)
        => $"Entries section: {path}";

    internal static string Verification(string value)
        => $"Verification: {value}";

    internal static string InvalidTemplate(string reference)
        => $"--template {reference} is not a routed Template.";

    internal static string FormatTheTemplateCouldNotBeVerifiedSafely(string templateText)
        => $"The Template {templateText} could not be verified safely.";

    internal static string FormatTheTemplateCouldNotBeRead(string templateText)
        => $"The Template {templateText} could not be read.";

    internal static string IdentityCollision(string id)
        => $"The new ID {id} would collide with another source.";

    internal static string EntryUpdated(string path)
        => $"Entry updated in {path}";

    internal static string EntryRemoved(string path)
        => $"Entry removed from {path}";
}
