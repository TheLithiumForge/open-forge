using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.List;

internal static class ExtensionListPhrases
{
    internal static string FormatTheResultContainsInstalledAndAvailable(string installedText, string pluralText, string availableText, string pluralText2)
        => $"The result contains {installedText} installed {pluralText} and {availableText} available {pluralText2}.";

    internal static string FormatInstalledFileCoverage(string coverageText)
        => $"Installed file coverage: {coverageText}.";

    internal static string FormatNeeds(string joinText)
        => global::OpenForge.Cli.OutputText.Shared.CliPromptWording.Needs(joinText);

    internal static string FormatCannotListExtensions(string trimPeriodText)
        => $"Cannot list Extensions: {trimPeriodText}.";

    internal static string FormatIsNotAnExtensionPackageOrPackageFolder(string pathText, string trimPeriodText, string expectedManifestText)
        => $"{pathText} is not an Extension package or package folder: {trimPeriodText}. {expectedManifestText}";

    internal static string FormatCannotBeUsedAsASource(string pathText, string blockedReasonText)
        => $"{pathText} cannot be used as a source: {blockedReasonText}.";

    internal static string FormatInstalledByChangedSinceInstallation(string countText, string pluralText, string idText, string valueText)
        => $"{countText} {pluralText} installed by {idText} {valueText} changed since installation.";

    internal static string FormatInstalledByMissing(string countText, string pluralText, string idText, string valueText)
        => $"{countText} {pluralText} installed by {idText} {valueText} missing.";

    internal static string FormatExtensionListStoppedBecauseOfAnUnexpectedError(string trimPeriodText)
        => $"Extension list stopped because of an unexpected error: {trimPeriodText}.";
}
