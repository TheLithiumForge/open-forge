using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Shared;

internal static class LibrarySharedPhrases
{
    internal static string FormatIsNotAValidLibraryIdUseLowercaseLettersDigitsAndHyphens(string suppliedText)
        => $"{suppliedText} is not a valid Library ID. Use lowercase letters, digits and hyphens.";

    internal static string FormatCouldNotBeCheckedSafely(string pathText, string reasonText)
        => $"{pathText}  could not be checked safely: {reasonText}.";

    internal static string FormatExpectedTarget(string valueText)
        => $"Expected target: {valueText}";

    internal static string FormatObservedTarget(string valueText)
        => $"Observed target: {valueText}";
}
