using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Install;

internal static class ExtensionInstallPhrases
{
    internal static string FormatSource(string identityText, string enumNameText)
        => $"Source: {identityText} ({enumNameText})";

    internal static string FormatDependencyOrder(string joinText)
        => $"Dependency order: {joinText}";

    internal static string FormatPermissionScope(string joinText)
        => $"Permission scope: {joinText}";

    internal static string FormatPermissionEvaluationDecisionRequiredMissingSaved(string enumNameText, string lengthText, string lengthText2, string valueText)
        => $"Permission evaluation: decision {enumNameText}; required {lengthText}; missing {lengthText2}; saved {valueText}";

    internal static string FormatFrameworkFingerprint(string inventoryFingerprintText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FrameworkFingerprint(inventoryFingerprintText);

    internal static string FormatNext(string permissionNextText)
        => $"Next: {permissionNextText}";

    internal static string PreviewReplacingIt()
        => "Preview replacing it.";

    internal static string FormatReplaceTheExistingFileListedAboveYN(string countText, string valueText)
        => $"Allow replacing the {countText} existing file{valueText} listed above? [y/N]";

    internal static string FormatExtensions(string verbText, string countText, string joinText)
        => $"{verbText} {countText} Extensions: {joinText}.";

    internal static string FormatTheExtension(string verbText, string rootIdText)
        => $"{verbText} the {rootIdText} Extension.";

    internal static string FormatTheExtensionAndPackagesItRequires(string verbText, string rootIdText, int count, string joinText)
        => string.Create(CultureInfo.InvariantCulture,
            $"{verbText} the {rootIdText} Extension and {count} {(count == 1 ? "package" : "packages")} it requires: {joinText}.");

    internal static string FormatTheExtensionCouldNotBeInstalledNothingWasChanged(string idText, string sentenceText)
        => $"The {idText} Extension could not be installed: {sentenceText}. Nothing was changed.";

    internal static string FormatCannotInstall(string idText, string sentenceText)
        => $"Cannot install {idText}: {sentenceText}.";

    internal static string FormatOwnershipConflict(string causeText, string targetText)
        => $"{causeText} Target: {targetText}";

    internal static string FormatAlreadyWhereThePackageWouldWrite(string countText, string pluralText, string valueText)
        => $"{countText} {pluralText} already {valueText} where the package would write";

    internal static string FormatWouldCreate(string packageText)
        => $"Would create ({packageText})";

    internal static string FormatCreated(string packageText)
        => $"created ({packageText})";

    internal static string FormatUnder(string valueText, string countText, string pluralText, string directoriesText)
        => $"{valueText} {countText} {pluralText} under {directoriesText}";

    internal static string FormatTheEntriesSectionOf(string valueText, string countText, string pluralText)
        => $"{valueText} the Entries section of {countText} {pluralText}";

    internal static string FormatWouldSaveAGrantForToAgentsOpenForgeJson(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.WouldSaveGrant(pathText);

    internal static string FormatSavedAGrantForToAgentsOpenForgeJson(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.SavedGrant(pathText);

    internal static string FormatVerificationTargetsEntriesExtensionRecordFrameworkRecord(string humanNameText, string humanNameText2, string humanNameText3, string humanNameText4)
        => $"Verification: targets {humanNameText}; Entries {humanNameText2}; Extension record {humanNameText3}; Framework record {humanNameText4}";
}
