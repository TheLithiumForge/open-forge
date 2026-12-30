using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Shared;

internal static class ExtensionSharedPhrases
{
    internal static string FormatIsNotAValidExtensionIdUseLowercaseLettersDigitsAndHyphens(string valueText)
        => $"{valueText} is not a valid Extension ID. Use lowercase letters, digits and hyphens.";

    internal static string FormatEntriesSectionsUnchanged(string joinText)
        => $"Entries sections unchanged: {joinText}";

    internal static string FormatRecoveryAtProtected(string nameText, string pathText, string countText, string pluralText)
        => $"Recovery: {nameText} at {pathText}; {countText} protected {pluralText}.";

    internal static string FormatIsNotAValidPackageOrPackageFolder(string pathText, string sentenceText)
        => $"{pathText} is not a valid package or package folder: {sentenceText}.";

    internal static string FormatVerificationTargetsEntriesExtensionRecord(string humanNameText, string humanNameText2, string humanNameText3)
        => $"Verification: targets {humanNameText}; Entries {humanNameText2}; Extension record {humanNameText3}";
}
