using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Create;

internal static class ExtensionCreateWording
{
    internal static string InvalidExtensionId(string value)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"'{value}' is not a valid Extension ID. {ExtensionCreateText.MessageUseLowercaseLettersDigitsAndHyphens()}");

    internal static string Created(string id, string folder)
        => $"Created the {id} Extension scaffold at {folder}";

    internal static string WouldCreate(string id, string folder)
        => $"Would create the {id} Extension scaffold at {folder}";

    internal static string AlreadyMatches(string id, string folder)
        => $"The {id} scaffold at {folder} already matches. Nothing to do.";

    internal static string Failed(int completed, int total)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"Extension create stopped after {completed} of {total} files.");

    internal static string WouldCreateEffect(string path) => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatWouldCreate(path);

    internal static string ManifestName(string value) => $"name: {value}";

    internal static string ManifestDescription(string value) => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.MetadataDescription(value);

    internal static string ManifestVersion(string value) => $"version: {value}";

    internal static string CatalogueUnavailable(string folder)
        => $"{folder} could not be read.";

    internal static string CatalogueUnsafe(string folder, string reason)
        => $"{folder} cannot be used: {reason}.";

    internal static string DestinationCollision(string destination)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.TargetContentDiffers(destination);

    internal static string DestinationChanged(string destination)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.TargetChanged(destination);

    internal static string ApplicationFailed(int completed, int total)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"Extension create stopped after {completed} of {total} files. Created files were left in place.");

    internal static string VerificationFailed(string destination)
        => $"{destination} could not be verified after it was written. No recovery bundle was created.";
}
