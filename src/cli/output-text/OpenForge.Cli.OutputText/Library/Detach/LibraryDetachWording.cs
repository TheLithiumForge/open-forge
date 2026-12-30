using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Detach;

internal static class LibraryDetachWording
{
    internal static string DetachedNoLinks(string id)
        => $"Detached {id}. It had no links.";

    internal static string RemovalRecorded(string id)
        => $"Recorded removal intent for Library {id}.";

    internal static string WouldRecordRemoval(string id)
        => $"Would record removal intent for Library {id}.";

    internal static string NoOwnership(string id)
        => $"No ownership record exists, so {id} cannot be detached. Nothing was changed.";

    internal static string Failed(int completed, int total)
        => string.Create(CultureInfo.InvariantCulture,
            $"Library detach stopped after {completed} of {total} links were removed.");

    internal static string InvalidId(string value)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.FormatIsNotAValidLibraryId(value);

    internal static string OwnershipObservation(string id)
        => $"No ownership record exists, so {id} cannot be detached.";

    internal static string RegisteredLinkMissing(string path)
        => $"{path} is already absent, so no file was removed.";

    internal static string MappingBlocked(string path, string kind)
        => global::OpenForge.Cli.OutputText.Library.Shared.CanonicalPhrases.MappingBlocked(path, kind);

    internal static string RetainedDestination(string path)
        => $"{path} is an ordinary file, so its bytes were kept.";

    internal static string DestinationProtected(string path)
        => $"{path} is protected, owned by the source, or registered to another Library.";

    internal static string MappingUnavailable(string path)
        => $"{path} could not be checked, so nothing was changed.";

    internal static string ConsumerBlocked(string path)
        => $"{path} is managed by Open Forge and cannot be changed by detach.";
}
