namespace OpenForge.Cli.OutputText.Extension.Shared;

internal static class CanonicalPhrases
{
    internal static string SourceUnreadable(string path)
        => $"The source {path} could not be read.";

    internal static string Source(string path)
        => $"Source: {path}";

    internal static string FormatIsInsideTheWorkspaceAndCannotBeUsedAsASource(string pathText)
        => $"{pathText} is inside the workspace and cannot be used as a source.";
}
