using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Remove;

internal static class ExtensionRemovePhrases
{
    internal static string FormatOwnersBeforeOwnersAfter(string ownersText, string ownersText2)
        => $"owners before: {ownersText}; owners after: {ownersText2}";

    internal static string FormatRemovalOrder(string joinText)
        => $"Removal order: {joinText}";

    internal static string FormatRemovedTheExtension(string valueText)
        => $"Removed the {valueText} Extension.";

    internal static string FormatRemovedExtensions(string countText, string joinText)
        => $"Removed {countText} Extensions: {joinText}.";

    internal static string FormatTheExtensionCouldNotBeRemovedNothingWasChanged(string idText, string sentenceText)
        => $"The {idText} Extension could not be removed: {sentenceText}. Nothing was changed.";

    internal static string FormatCannotRemove(string sentenceText)
        => $"Cannot remove: {sentenceText}.";

    internal static string FormatOwnershipRecordUnavailable(string causeText)
        => $"The ownership record is unavailable: {causeText}";

    internal static string FormatTheExtensionStillNeeds(string dependentText, string dependencyText)
        => $"The {dependentText} Extension still needs {dependencyText}.";

    internal static string FormatKeptStillOwnedBy(string joinText)
        => $"kept, still owned by {joinText}";

    internal static string DependencyRemovalPreview(string dependency, string id)
        => $"{dependency} would remain installed after removing {id}.";

    internal static string FormatRemainsInstalledAndIsNoLongerNeededBy(string dependencyText, string idText)
        => $"{dependencyText} remains installed and is no longer needed by {idText}.";

    internal static string FormatGeneratedNavigationPathExcluded(string pathText)
        => $"Generated navigation at '{pathText}' is excluded by workspace removal settings and was left unchanged.";
}
