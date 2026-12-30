using System.Globalization;

namespace OpenForge.Cli.OutputText.Update;

internal static class UpdateWording
{
    internal static string Failed(int completed, int total)
        => string.Create(CultureInfo.InvariantCulture, $"Update stopped after {completed} of {total} changes.");

    internal static string CancelledAfter(int completed, int total)
        => string.Create(CultureInfo.InvariantCulture, $"Update was cancelled. Stopped after {completed} of {total} changes.");

    internal static string TargetUnavailable(string path) => $"{path} could not be read, so it was not updated.";

    internal static string SourceProvenanceInvalid(string path)
        => $"The ownership record names an unknown source for {path}.";

    internal static string FingerprintUnsupported(string path)
        => $"{path} could not be compared with the version this CLI ships.";

    internal static string RetiredPreserved(string path)
        => $"{path} is no longer part of this release, so it was kept.";

    internal static string CurrentHash(string path, string hash) => $"{path} current SHA-256: {hash}";

    internal static string ShippedHash(string path, string hash) => $"{path} shipped SHA-256: {hash}";

    internal static string SourceAsset(string path, string source) => $"{path} source asset: {source}";

    internal static string RecoveryData(string path) => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatRecoveryData(path);
}
