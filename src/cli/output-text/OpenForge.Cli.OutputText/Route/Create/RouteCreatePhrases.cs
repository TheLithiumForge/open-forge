using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Create;

internal static class RouteCreatePhrases
{
    internal static string FormatTheFileCouldNotBeCreatedNothingWasChanged(string trimSentenceText)
        => $"The file could not be created: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotCreateTheRoutedFile(string trimSentenceText)
        => $"Cannot create the routed file: {trimSentenceText}.";

    internal static string FormatCannotCreate(string pathText, string trimSentenceText)
        => $"Cannot create {pathText}: {trimSentenceText}.";

    internal static string FormatIsAnEntrypointAFolderOrAnOverwriteFileRouteCreateMakesOrdinaryFiles(string targetText)
        => $"{targetText} is an entrypoint, a folder or an overwrite file; route create makes ordinary files.";

    internal static string FormatMustBeAMarkdownFileBelowAnExistingRoute(string targetText)
        => $"{targetText} must be a Markdown file below an existing route.";
}
