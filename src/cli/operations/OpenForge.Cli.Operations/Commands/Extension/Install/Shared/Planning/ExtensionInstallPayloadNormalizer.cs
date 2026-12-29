using OpenForge.Cli.Core.Commands.Extension.Shared.Permissions;
using OpenForge.Cli.Core.Framework.Filesystem.Shared.Paths;
using OpenForge.Cli.Core.Commands.Extension.Install.Models.Planning;
using OpenForge.Cli.Core.Commands.Extension.Install.Models.Result;
using OpenForge.Cli.Core.Framework.Distribution.Models;
using OpenForge.Cli.Core.Framework.Extensions.Identity;
using OpenForge.Cli.Core.Framework.Extensions.Models;
using OpenForge.Cli.Core.Framework.Settings.Models.Document;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Shared.Planning;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Commands.Extension.Install.Shared.Planning;

internal static class ExtensionInstallPayloadNormalizer
{
    internal static bool IsEntirePayloadExcluded(WorkspaceLayout layout, ExtensionPackageFact package, WorkspaceSettingsDocument settings)
        => package.Payload.Count > 0
            && package.Payload.All(file => WorkspaceRemovals.IsPathRemoved(layout, layout.MapPayloadPath(file.TargetPath ?? file.Path), settings));

    internal static IReadOnlyList<ExtensionInstallExcludedPackage> ReadExcludedPackages(
        WorkspaceLayout layout,
        IEnumerable<ExtensionPackageFact> packages,
        WorkspaceSettingsDocument settings,
        FrameworkPayload framework)
        => packages.Where(package => package.Payload.Any(file => WorkspaceRemovals.IsPathRemoved(layout, layout.MapPayloadPath(file.TargetPath ?? file.Path), settings)))
            .Select(package => new ExtensionInstallExcludedPackage(
                Id: package.Id,
                Name: package.Name,
                FileCount: package.Payload.Count(file => WorkspaceRemovals.IsPathRemoved(layout, layout.MapPayloadPath(file.TargetPath ?? file.Path), settings)),
                Categories: ReadLeftOutRoutes(layout, settings, framework).Where(route => package.Payload.Any(file =>
                        layout.MapPayloadPath(file.TargetPath ?? file.Path).StartsWith(layout.SourcePath(route) + "/", StringComparison.Ordinal)))
                    .ToArray(),
                EntirePayloadExcluded: IsEntirePayloadExcluded(layout, package, settings)))
            .ToArray();

    // Setup leaves out whole categories and single Framework folders, such as a Memory state. Route Init restores each by its
    // route ID, a parent before its children.
    private static IEnumerable<string> ReadLeftOutRoutes(WorkspaceLayout layout, WorkspaceSettingsDocument settings, FrameworkPayload framework)
        => settings.RemovedCategories
            .Concat(settings.RemovedDirectories
                .Where(directory => framework.Assets.Any(asset => layout.MapPayloadPath(asset.Path).StartsWith(directory + "/", StringComparison.Ordinal)))
                .Select(directory => layout.TryGetSourceRelativePath(directory, out var route) ? route : null)
                .OfType<string>())
            .Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal);

    internal static ExtensionInstallPayloadNormalization Normalize(
        WorkspaceLayout layout,
        IReadOnlyList<ExtensionPackageFact> packages,
        WorkspaceSettingsDocument settings)
    {
        ArgumentNullException.ThrowIfNull(packages);
        ArgumentNullException.ThrowIfNull(settings);
        var entries = new List<ExtensionInstallNormalizedPayload>();
        var excludedPaths = new List<string>();
        foreach (var package in packages)
        {
            foreach (var file in package.Payload)
            {
                var target = file.TargetPath ?? file.Path;
                if (!PortableWorkspacePath.TryNormalize(file.TargetPath, out var packagePath))
                {
                    return Stop(ExtensionInstallFindingCode.TargetUnsafe,
                        "The Extension destination is not an eligible workspace file.", target);
                }
                var normalized = layout.MapPayloadPath(packagePath);
                if (!ExtensionDestinationPolicy.IsAllowed(normalized))
                    return Stop(ExtensionInstallFindingCode.TargetUnsafe,
                        "The Extension destination is not an eligible workspace file.", normalized);
                var portableKey = PortableWorkspacePath.CreatePortableKey(normalized);

                if (WorkspaceRemovals.IsPathRemoved(layout, normalized, settings))
                {
                    excludedPaths.Add(normalized);
                    continue;
                }

                var availabilityFinding = ReadAvailabilityFinding(file, target);
                if (availabilityFinding is not null)
                {
                    return Stop(availabilityFinding);
                }

                entries.Add(new ExtensionInstallNormalizedPayload(package.Id, file, normalized, portableKey));
            }
        }

        var canonicalByPortableKey = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var group in entries.GroupBy(entry => entry.PortableKey, StringComparer.Ordinal))
        {
            var values = group.OrderBy(entry => entry.NormalizedPath, StringComparer.Ordinal)
                .ThenBy(entry => entry.PackageId, StringComparer.Ordinal)
                .ThenBy(entry => entry.File.Path, StringComparer.Ordinal)
                .ToArray();
            var canonical = values[0].NormalizedPath;
            if (!HaveEqualContent(values))
            {
                return Stop(
                    ExtensionInstallFindingCode.OwnershipConflict,
                    "Selected packages intend different content for one portable target.",
                    canonical);
            }

            canonicalByPortableKey.Add(group.Key, canonical);
        }

        var normalizedPackages = packages.Select(package => ExtensionPackageFact.Create(
            new ExtensionPackageManifestFact
            {
                Id = package.Id,
                Name = package.Name,
                Description = package.Description,
                Version = package.Version,
                Dependencies = [.. package.Dependencies],
            },
            new ExtensionPackageContentsFact
            {
                ManifestPath = package.ManifestPath,
                Payload = [.. entries.Where(entry => entry.PackageId == package.Id)
                    .GroupBy(entry => entry.PortableKey, StringComparer.Ordinal)
                    .Select(group => group.OrderBy(entry => entry.File.Path, StringComparer.Ordinal).First())
                    .Select(entry => ExtensionPackageFileFact.Create(new ExtensionPackageFileSnapshot
                    {
                        Path = entry.File.Path,
                        TargetPath = canonicalByPortableKey[entry.PortableKey],
                        State = entry.File.State,
                        ByteLength = entry.File.ByteLength,
                        Sha256 = entry.File.Sha256,
                        Bytes = entry.File.Bytes,
                    }))],
            })).ToArray();
        return new ExtensionInstallPayloadNormalization(
            normalizedPackages,
            finding: null,
            excludedPaths);
    }

    private static ExtensionInstallFinding? ReadAvailabilityFinding(
        ExtensionPackageFileFact file,
        string target)
    {
        return file.State switch
        {
            ExtensionPackageFileReadState.Available
                when file.Bytes is not null && file.Sha256 is not null => null,
            ExtensionPackageFileReadState.Available or ExtensionPackageFileReadState.Missing or ExtensionPackageFileReadState.Unavailable => new ExtensionInstallFinding(
                ExtensionInstallFindingCode.SourceUnavailable,
                "A selected Extension payload is unavailable or incomplete.",
                target),
            ExtensionPackageFileReadState.Invalid or ExtensionPackageFileReadState.Blocked => new ExtensionInstallFinding(
                ExtensionInstallFindingCode.SourceInvalid,
                "A selected Extension payload is invalid or blocked.",
                target),
            ExtensionPackageFileReadState.Cancelled => new ExtensionInstallFinding(
                ExtensionInstallFindingCode.Interrupted,
                "Extension payload reading was interrupted.",
                target),
            _ => throw new ArgumentOutOfRangeException(
                nameof(file),
                file.State,
                "The Extension package-file state is not defined."),
        };
    }

    private static bool HaveEqualContent(ExtensionInstallNormalizedPayload[] values)
    {
        if (values[0].File is not { Sha256: { } firstHash, Bytes: { } firstBytes })
        {
            throw new InvalidOperationException(
                "Available normalized Extension payloads require reviewed bytes and hashes.");
        }

        return values.Skip(1).All(value => value.File is { Sha256: { } hash, Bytes: { } bytes }
            && string.Equals(firstHash, hash, StringComparison.Ordinal)
            && firstBytes.Span.SequenceEqual(bytes.Span));
    }

    private static ExtensionInstallPayloadNormalization Stop(
        ExtensionInstallFindingCode code,
        string cause,
        string target)
        => Stop(new ExtensionInstallFinding(code, cause, target));

    private static ExtensionInstallPayloadNormalization Stop(ExtensionInstallFinding finding)
        => new(packages: [], finding);

}
