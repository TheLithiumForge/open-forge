using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Inspect;

internal static class ExtensionInspectText
{
    internal static string TitleRegisteredIn()
        => "Registered in";

    internal static string LabelNewInThePackage()
        => "new in the package";

    internal static string LabelCouldNotBeCompared()
        => "could not be compared";

    internal static string LabelCandidatePackage()
        => "candidate package";

    internal static string LabelFileUnchanged()
        => "file unchanged";

    internal static string LabelFileChanged()
        => "file changed";

    internal static string LabelFileMissing()
        => "file missing";

    internal static string LabelFileNew()
        => "file new";

    internal static string LabelFilesNew()
        => "files new";

    internal static string LabelFileRetired()
        => "file retired";

    internal static string MessageExtensionInspectWasCancelled()
        => "Extension inspect was cancelled.";

    internal static string LabelBundledWithThisCli()
        => "bundled with this CLI";

    internal static string LabelNewInThePackageNotInstalledYet()
        => "new in the package; not installed yet";

    internal static string TitleInvalidExtensionId()
        => "Invalid Extension ID";

    internal static string TitleExtensionSourceIsInsideTheWorkspace()
        => "Extension source is inside the workspace";

    internal static string TitleExtensionSourceIsAmbiguous()
        => "Extension source is ambiguous";

    internal static string TitleExtensionIdentityIsAmbiguous()
        => "Extension identity is ambiguous";

    internal static string TitleExtensionPackageIsUnavailable()
        => "Extension package is unavailable";

    internal static string TitleExtensionPackageIsInvalid()
        => "Extension package is invalid";

    internal static string TitleDependencyCouldNotBeResolved()
        => "Dependency could not be resolved";

    internal static string TitleDependencyCycle()
        => "Dependency cycle";

    internal static string TitleDependencyConflict()
        => "Dependency conflict";

    internal static string TitleFileCouldNotBeRead()
        => "File could not be read";

    internal static string TitleFilePathIsInvalid()
        => "File path is invalid";

    internal static string TitleFileCouldNotBeCompared()
        => "File could not be compared";

    internal static string TitleFileComparisonUsedBytes()
        => "File comparison used bytes";

    internal static string TitleGeneratedRegionIsInvalid()
        => "Generated region is invalid";

    internal static string TitleDependenciesChanged()
        => "Dependencies changed";

    internal static string TitleFileChanged()
        => "File changed";

    internal static string TitleFileIsMissing()
        => "File is missing";

    internal static string TitleFileIsNew()
        => "File is new";

    internal static string TitleFileIsRetired()
        => "File is retired";

    internal static string TitleExtensionInspectFailed()
        => "Extension inspect failed";

    internal static string TitleExtensionInspectWasCancelled()
        => "Extension inspect was cancelled";

    internal static string MessageNoOwnershipRecordExistsSoInstallationCannotBeChecked()
        => "No ownership record exists, so installation cannot be checked.";

    internal static string MessageListAvailableExtensions()
        => "List available Extensions.";

    internal static string MessageInspectTheRecordedWorkspaceFacts()
        => "Inspect the recorded workspace facts.";

    internal static string MessageReviewTheRetiredFilesBeforePruningThem()
        => "Review the retired files before pruning them.";

    internal static string MessageReviewTheSelectedPackageChangesBeforeApplyingThem()
        => "Review the selected package changes before applying them.";

    internal static string TitleExtension()
        => "Extension";

    internal static string LabelSomeFactsWereUnavailable()
        => "some facts were unavailable";

    internal static string LabelTheRequest()
        => "the request";

    internal static string LabelTheRequestIsBlocked()
        => "the request is blocked";

    internal static string LabelADependency()
        => "a dependency";

    internal static string TitleDependencies()
        => "Packages in this selection";

    internal static string PackagesInSelection(int count, string id)
        => string.Create(CultureInfo.InvariantCulture, $"{count} {(count == 1 ? "package" : "packages")}, including {id}.");

    internal static string TitleFiles()
        => "Files";

    internal static string TitleCause()
        => "Cause";

    internal static string TitlePackage()
        => "Package";

    internal static string TitleDependency()
        => "Dependency";

    internal static string TitlePath()
        => "Path";

    internal static string LabelDependency()
        => "dependency";

    internal static string LabelDependencies()
        => "dependencies";

    internal static string HelpSyntax()
        => "open-forge extension inspect <stable-id> [options]";

    internal static string HelpInspection()
        => "Inspect reports ownership, available package, dependency, path, current-byte, generated-boundary, and current-versus-intended comparison facts. It never writes, mutates, executes package content, or invokes another command.";

    internal static string HelpExamples()
        => "open-forge extension inspect planning\nopen-forge extension inspect planning --format json";

    internal static string HelpBehavior()
        => "Supply one exact Extension ID. Use the bundled catalogue unless --source names a local source.\nCompare the available package with its recorded installation and current files.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension list", "List installed and available packages."),
            ("extension install --help", "Install an Extension package."),
            ("extension update --help", "Update managed Extension files."),
        ];
    internal static string HelpSourceAndComparisonDetails()
        => "IDs are lowercase and exact. A local package or catalogue must be disjoint. There is no fallback, network, registry, cache, or approximate matching. Inspection reports ownership, dependencies, paths, current bytes, generated boundaries, and current-versus-intended differences. It does not execute package content or invoke another command.";

    internal static string HelpFingerprintsDetails()
        => "open-forge-markdown-v1 uses strict UTF-8, LF-only normalization, heading-bounded Entries exclusion, and exact-byte fallback. Current and intended hashes describe this comparison. No stored baseline is read.";
}
