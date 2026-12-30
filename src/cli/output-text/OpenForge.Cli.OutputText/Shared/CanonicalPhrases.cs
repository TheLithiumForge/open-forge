namespace OpenForge.Cli.OutputText.Shared;

internal static class CanonicalPhrases
{
    internal static string FormatWouldCreate(string pathText)
        => $"Would create {pathText}";

    internal static string MetadataDescription(string value)
        => $"description: {value}";

    internal static string TargetContentDiffers(string path)
        => $"{path} already exists with different content.";

    internal static string EntriesUpdated(string path)
        => $"Updated the Entries section of {path}";

    internal static string FormatTheDeletedFilesAreKeptInARecoveryBundleAt(string pathText)
        => $"The deleted files are kept in a recovery bundle at {pathText}.";

    internal static string FormatRecoveryData(string pathText)
        => $"Recovery data: {pathText}";

    internal static string SavedGrant(string path)
        => $"Saved a grant for {path} to .agents/open-forge.json";

    internal static string WouldSaveGrant(string path)
        => $"Would save a grant for {path} to .agents/open-forge.json";

    internal static string FilterNotASource(string value)
        => $"{value} is not a source ID or a path under .agents.";

    internal static string FrameworkFingerprint(string value)
        => $"Framework fingerprint: {value}";
}
