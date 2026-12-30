using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Inspect;

internal static class ExtensionInspectPhrases
{
    internal static string FormatInstalledSha256(string valueText)
        => $"Installed SHA-256: {valueText}";

    internal static string FormatPackageSha256(string valueText)
        => $"Package SHA-256: {valueText}";

    internal static string FormatSource(string sourceTextText)
        => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.Source(sourceTextText);

    internal static string FormatManifest(string valueText)
        => $"Manifest: {valueText}";

    internal static string FormatResolutionOrder(string joinText)
        => $"Resolution order: {joinText}";

    internal static string FormatRecordCoverage(string nameText)
        => $"Record coverage: {nameText}";

    internal static string FormatUnder(string lengthText, string pluralText, string directoryText)
        => $"{lengthText} {pluralText} under {directoryText}";

    internal static string FormatNoExtensionHasTheIdIn(string idText, string sourceText)
        => $"No Extension has the ID {idText} in {sourceText}.";

    internal static string FormatThePackageAtIsInvalid(string idText, string pathText, string trimPeriodText)
        => $"The package {idText} at {pathText} is invalid: {trimPeriodText}.";

    internal static string FormatIsNotAnExtensionPackageOrPackageFolder(string pathText, string trimPeriodText)
        => $"{pathText} is not an Extension package or package folder: {trimPeriodText}.";

    internal static string FormatTheSourceCouldNotBeReadSoTheComparisonCouldNotFinish(string pathText)
        => $"The source {pathText} could not be read, so the comparison could not finish.";

    internal static string FormatIsFoundMoreThanOnceIn(string idText, string sourceText)
        => $"{idText} is found more than once in {sourceText}.";

    internal static string FormatIsInsideTheWorkspaceAndCannotBeUsedAsASource(string pathText)
        => global::OpenForge.Cli.OutputText.Extension.Shared.CanonicalPhrases.FormatIsInsideTheWorkspaceAndCannotBeUsedAsASource(pathText);

    internal static string FormatTheOwnershipRecordNamesInAWayThatCannotBeMatchedToOnePackage(string valueText)
        => $"The ownership record names {valueText} in a way that cannot be matched to one package.";

    internal static string FormatChangedSinceItWasInstalled(string pathText)
        => $"{pathText}  changed since it was installed";

    internal static string FormatMissingItWasInstalledBy(string pathText, string idText)
        => $"{pathText}  missing; it was installed by {idText}";

    internal static string FormatNewInThePackageNotInstalledYet(string pathText)
        => $"{pathText}  new in the package; not installed yet";

    internal static string FormatNoLongerPartOfThePackage(string pathText)
        => $"{pathText}  no longer part of the package";

    internal static string FormatInThePackageIsNotAValidWorkspacePath(string pathText)
        => $"{pathText} in the package is not a valid workspace path.";

    internal static string FormatCouldNotBeRead(string pathText)
        => $"{pathText}  could not be read";

    internal static string FormatCouldNotBeCompared(string pathText)
        => $"{pathText} could not be compared.";

    internal static string FormatWasComparedByteForByteBecauseItIsNotMarkdown(string pathText)
        => $"{pathText} was compared byte for byte because it is not Markdown.";

    internal static string FormatTheDependencyOfCouldNotBeResolvedItWasNotCompared(string valueText, string idText, string trimPeriodText)
        => $"The dependency {valueText} of {idText} could not be resolved: {trimPeriodText}. It was not compared.";

    internal static string FormatIsAvailableNoOwnershipRecordExistsSoInstallationCannotBeChecked(string idText, string versionText)
        => $"{idText} {versionText} is available. No ownership record exists, so installation cannot be checked.";

    internal static string FormatIsAvailableAndNotInstalled(string idText, string versionText)
        => $"{idText} {versionText} is available and not installed.";

    internal static string FormatIsInstalledAndMatchesThePackage(string idText, string versionText)
        => $"{idText} {versionText} is installed and matches the package.";

    internal static string FormatIsAvailable(string idText)
        => $"{idText} is available.";

    internal static string FormatIsInstalledNeedAttention(string idText, string versionText, string countText, string pluralText)
        => $"{idText} {versionText} is installed. {countText} {pluralText} need attention.";

    internal static string FormatVersionIsAvailable(string versionText)
        => $" Version {versionText} is available.";

    internal static string FormatIsInstalledButTheComparisonCouldNotFinish(string idText, string trimPeriodText)
        => $"{idText} is installed, but the comparison could not finish: {trimPeriodText}.";

    internal static string FormatExtensionInspectStoppedBecauseOfAnUnexpectedError(string trimPeriodText)
        => $"Extension inspect stopped because of an unexpected error: {trimPeriodText}.";

    internal static string FormatNowRequiresWhichTheInstalledVersionDidNot(string idText, string dependencyText)
        => $"{idText} now requires {dependencyText}, which the installed version did not.";

    internal static string FormatRequiresWhichRequires(string fromText, string toText, string fromText2)
        => $"{fromText} requires {toText}, which requires {fromText2}.";

    internal static string FormatHasADependencyCycle(string idText)
        => $"{idText} has a dependency cycle.";
}
