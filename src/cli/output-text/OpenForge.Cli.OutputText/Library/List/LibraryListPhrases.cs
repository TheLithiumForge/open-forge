using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.List;

internal static class LibraryListPhrases
{
    internal static string FormatRegistered(string countText, string pluralText)
        => $"{countText} {pluralText} registered.";

    internal static string FormatRegisteredAttention(string librariesText, string libraryWordText, string linksText, string linkWordText, string verbText)
        => $"{librariesText} {libraryWordText} registered. {linksText} {linkWordText} {verbText} attention.";

    internal static string FormatAgentsOpenForgeLockJsonIsInvalid(string reasonText)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.LifecycleBlocked(reasonText);

    internal static string FormatCannotListLibraries(string reasonText)
        => $"Cannot list Libraries: {reasonText}.";

    internal static string FormatCurrent(string currentText, string pluralText)
        => $"{currentText} {pluralText} current";

    internal static string FormatMissing(string missingText)
        => $"{missingText} missing";

    internal static string FormatChanged(string changedText)
        => $"{changedText} changed";

    internal static string FormatUnavailable(string unavailableText)
        => $"{unavailableText} unavailable";

    internal static string FormatSourceId(string valueText)
        => $"Source ID: {valueText}";
}
