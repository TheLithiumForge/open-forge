using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.List;

internal static class ExtensionListText
{
    internal static string TitleAvailableBundledWithThisCli()
        => "Available (bundled with this CLI)";

    internal static string PlaceholderNoOwnershipRecordSoInstalledPackagesCannotBeListed()
        => "(no ownership record, so installed packages cannot be listed)";

    internal static string TitleSourceUnavailable()
        => "Source: unavailable";

    internal static string MessageExtensionListWasCancelled()
        => "Extension list was cancelled.";

    internal static string MessageInstallOneOfTheAvailableExtensions()
        => "Install one of the available Extensions.";

    internal static string MessageNoOwnershipRecordExistsSoInstalledPackagesCannotBeListedFromIt()
        => "No ownership record exists, so installed packages cannot be listed from it.";

    internal static string MessageExtensionListCouldNotBeReadCompletely()
        => "Extension list could not be read completely.";

    internal static string MessageExtensionListCompletedWithWarnings()
        => "Extension list completed with warnings.";

    internal static string LabelTheInstalled()
        => "the installed";

    internal static string LabelTheRecordedSource()
        => "the recorded source";

    internal static string LabelTheInstalledPackage()
        => "the installed package";

    internal static string LabelTheInstalledFile()
        => "the installed file";

    internal static string TitleExtensionList()
        => "Extension list";

    internal static string LabelInstalledPackages()
        => "installed packages";

    internal static string MessageInstalledPackageFactsAreUnavailable()
        => "Installed package facts are unavailable.";

    internal static string LabelAvailablePackages()
        => "available packages";

    internal static string MessageAvailablePackageFactsAreUnavailable()
        => "Available package facts are unavailable.";

    internal static string LabelTheSelectedInput()
        => "the selected input";

    internal static string TitleAvailable()
        => "Available";

    internal static string LabelSourceMissing()
        => "source missing";

    internal static string LabelSourceInvalid()
        => "source invalid";

    internal static string LabelSourceBlocked()
        => "source blocked";

    internal static string LabelSourceUnavailable()
        => "source unavailable";

    internal static string LabelFilesUnavailable()
        => "files unavailable";

    internal static string LabelFilesCouldNotBeChecked()
        => "files could not be checked";

    internal static string LabelSourcePackageMissing()
        => "source package missing";

    internal static string LabelSourceVersionDiffers()
        => "source version differs";

    internal static string LabelSourceDependenciesDiffer()
        => "source dependencies differ";

    internal static string LabelSourcePackageIsAmbiguous()
        => "source package is ambiguous";

    internal static string MessageTheInstalledFilesMatchTheirRecordedSources()
        => "The installed files match their recorded sources.";

    internal static string TitleExtensionSourceIsBlocked()
        => "Extension source is blocked";

    internal static string TitleInstalledExtensionSourceIsMissing()
        => "Installed Extension source is missing";

    internal static string TitleInstalledExtensionSourceIsUnavailable()
        => "Installed Extension source is unavailable";

    internal static string TitleInstalledExtensionSourceIsInvalid()
        => "Installed Extension source is invalid";

    internal static string TitleInstalledExtensionSourceIsBlocked()
        => "Installed Extension source is blocked";

    internal static string TitleInstalledFilesChanged()
        => "Installed files changed";

    internal static string TitleInstalledFilesAreMissing()
        => "Installed files are missing";

    internal static string TitleInstalledFileIsUnavailable()
        => "Installed file is unavailable";

    internal static string TitleInstalledFileCouldNotBeChecked()
        => "Installed file could not be checked";

    internal static string TitleInstalledFilesCouldNotBeCompared()
        => "Installed files could not be compared";

    internal static string TitleExtensionListFailed()
        => "Extension list failed";

    internal static string TitleExtensionListWasCancelled()
        => "Extension list was cancelled";

    internal static string MessageInspectTheInstalledExtensionFacts()
        => "Inspect the installed Extension facts.";

    internal static string LabelItIsInsideTheWorkspace()
        => "it is inside the workspace";

    internal static string HelpSyntax()
        => "open-forge extension list [options]";

    internal static string HelpExamples()
        => "open-forge extension list\nopen-forge extension list --installed\nopen-forge extension list --available --source packages";

    internal static string HelpNotes()
        => "Extension List is deterministic and read-only. An available package is not necessarily installed. Installed packages are still listed when their source is unavailable. The command writes no package files, installation records, generated navigation, backup, cache, temporary file, or diagnostic artifact.";

    internal static string HelpBehavior()
        => "By default, show both installed and available packages.\nAvailable packages come from the bundled catalogue unless --source names a local source.\nAn available package may not be installed. Installed packages remain listed when their source is unavailable.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension inspect --help", "Compare a package with its installation."),
            ("extension install --help", "Install an Extension package."),
        ];
    internal static string HelpFiltersAndSourcesDetails()
        => "--installed or --available selects one section. Together they select both. Installed precedes Available. Repeating a filter has no effect. Installed facts come from .agents/open-forge.lock.json. Unavailable ownership means unknown coverage. A local source must be disjoint. No network, registry, cache, or fallback is used. The command is deterministic and writes no package, installation, navigation, backup, cache, temporary, or diagnostic artifact.";
}
