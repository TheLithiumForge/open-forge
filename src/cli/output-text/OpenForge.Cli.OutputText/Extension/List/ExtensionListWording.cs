using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.List;

internal static class ExtensionListWording
{
    internal static string AvailableFrom(string path) => $"Available (from {path})";

    internal static string RecordedSource(string path) => $"Recorded source: {path}";

    internal static string Source(string path) => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.Source(path);

    internal static string InstalledVersion(string version) => $"installed: {version}";

    internal static string SourceUnavailable(string path) => $"{path} could not be read, so available packages are not listed.";

    internal static string SourceFailureHeadline(string path) => $"Available Extensions could not be listed from {path}.";

    internal static string ManifestInvalid(string path) => $"{path} is not a valid Extension manifest.";

    internal static string ManifestEncodingInvalid(string path) => $"{path} is not valid UTF-8.";

    internal static string ManifestAccessDenied(string path) => $"{path} could not be read: permission was denied.";

    internal static string ManifestInUse(string path) => $"{path} could not be read because it is in use.";

    internal static string ManifestIoFailed(string path) => $"{path} could not be read because a filesystem operation failed.";

    internal static string ManifestInvalidNext() => "Check the manifest's required fields and values, then retry.";

    internal static string ManifestEncodingInvalidNext() => "Save the manifest as UTF-8, then retry.";

    internal static string ManifestAccessDeniedNext() => "Check read access to the named file, then retry.";

    internal static string ManifestInUseNext() => "Close the program holding the file, then retry.";

    internal static string ManifestIoFailedNext() => "Check that the file is accessible, then retry.";

    internal static string InstalledSourceMissing(string id, string path)
        => $"The {id} Extension's source {path} is missing.";

    internal static string InstalledSourceUnavailable(string id, string path)
        => $"The {id} Extension's source {path} could not be read.";

    internal static string InstalledFilesUnavailable(string id)
        => $"The files installed by {id} could not be compared.";

    internal static string InstalledTargetBlocked(string path)
        => $"The installed file {path} could not be checked safely.";
}
