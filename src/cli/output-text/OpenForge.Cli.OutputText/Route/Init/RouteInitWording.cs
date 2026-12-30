using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Init;

internal static class RouteInitWording
{
    internal static string Restored(string id, bool preview)
        => preview ? $"Would restore {id}." : $"Restored {id}.";

    internal static string PayloadFilesCreated() => "payload files created";

    internal static string SettingsUpdated() => "settings updated";

    internal static string Updated(string path, bool preview)
        => preview ? $"Would update {path}." : $"Updated {path}.";

    internal static string Created(string path)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Created(path);

    internal static string CreatedMany(int count, string id)
        => string.Create(CultureInfo.InvariantCulture, $"Created {count} entrypoints for {id}.");

    internal static string WouldCreate(string path)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatWouldCreate(path);

    internal static string WouldCreateMany(int count, string id)
        => string.Create(CultureInfo.InvariantCulture, $"Would create {count} entrypoints for {id}.");

    internal static string AlreadyInitialized(string id)
        => $"{id} is already initialized. Nothing to do.";

    internal static string Failed(int completed, int total)
        => string.Create(CultureInfo.InvariantCulture,
            $"Route init stopped after {completed} of {total} changes.");

    internal static string Listed(string path)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Listed(path);

    internal static string WouldList(string path)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.WouldList(path);

    internal static string MetadataDescription(string value)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.MetadataDescription(value);

    internal static string MetadataResponsibility(string value)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.MetadataResponsibility(value);

    internal static string MetadataApplyTo(IReadOnlyList<string> values)
        => $"Applies to: {string.Join(", ", values.Select(value => $"`{value}`"))}";

    internal static string Scaffold(string value)
        => $"Scaffold: {value}";

    internal static string FileHeader(string path)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FileHeader(path);

    internal static string EntriesSection(string path)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.EntriesSection(path);

    internal static string Verification(string value)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.Verification(value);

    internal static string FrameworkFingerprint(string value)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FrameworkFingerprint(value);

    internal static string IdentityCollision(string id)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.IdentityCollision(id);
}
