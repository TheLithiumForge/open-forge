using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Create;

internal static class ExtensionCreatePhrases
{
    internal static string FormatTheScaffoldCouldNotBeCreatedNothingWasChanged(string sentenceText)
        => $"The scaffold could not be created: {sentenceText}. Nothing was changed.";

    internal static string FormatCannotCreateTheExtension(string sentenceText)
        => $"Cannot create the Extension: {sentenceText}.";

    internal static string FormatCannotCreateAt(string idText, string folderText, string sentenceText)
        => $"Cannot create {idText} at {folderText}: {sentenceText}.";

    internal static string FormatDependencies(string joinText)
        => $"dependencies: {joinText}";
}
