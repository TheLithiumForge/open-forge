using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Inspect;

internal static class LibraryInspectWording
{
    internal static string Empty(string id, string source)
        => $"{id} is current. The source folder {source} has no eligible files and no links are registered.";

    internal static string NoOwnership(string id)
        => $"No ownership record exists, so {id} cannot be inspected.";

    internal static string SourceRootInvalid(string path)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.SourceRootInvalid(path);

    internal static string SourceRootUnavailable(string path)
        => $"The source folder {path} cannot be read, so the comparison could not finish.";

    internal static string SourceRootBlocked(string path)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.SourceRootBlocked(path);

    internal static string InventoryIncomplete(string source)
        => $"Some files under {source} could not be listed, so the comparison could not finish.";

    internal static string PathAdded(string path)
        => $"{path}  not linked yet; new in the source folder";

    internal static string PathRetired(string path)
        => $"{path}  linked, but its source file is gone";

    internal static string LinkMissing(string path)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.LinkMissing(path);

    internal static string LinkChanged(string path, string id)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.LinkChanged(path, id);
}
