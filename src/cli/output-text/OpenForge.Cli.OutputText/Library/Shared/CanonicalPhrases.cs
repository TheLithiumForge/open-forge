namespace OpenForge.Cli.OutputText.Library.Shared;

internal static class CanonicalPhrases
{
    internal static string DestinationCollision(string path)
        => $"{path} already exists and is not a link this Library would create.";

    internal static string ConsumerBlocked(string path)
        => $"{path} is managed by Open Forge and cannot receive Library links.";

    internal static string FormatIsNotAValidLibraryId(string isNullOrWhiteSpaceText)
        => $"{isNullOrWhiteSpaceText} is not a valid Library ID.";

    internal static string RetiredLinkMissing(string path)
        => $"{path} is registered but no longer exists, so its removal cannot be confirmed.";

    internal static string MappingBlocked(string path, string occupant)
        => $"{path} is {occupant} and is not the link the Library created.";

    internal static string SourceRootInvalid(string path)
        => $"The source folder {path} is not a folder inside the workspace.";

    internal static string SourceRootBlocked(string path)
        => $"The source folder {path} resolves to an unsafe location.";

    internal static string LinkMissing(string path)
        => $"{path}  missing";

    internal static string LinkChanged(string path, string id)
        => $"{path}  is no longer the link {id} created";
}
