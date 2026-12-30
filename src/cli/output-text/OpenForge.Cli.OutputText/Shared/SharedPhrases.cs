using System.Globalization;

namespace OpenForge.Cli.OutputText.Shared;

internal static class SharedPhrases
{
    internal static string FormatFixLinkByHand(string destination, string location)
        => $"Fix {destination} by hand at {location}.";

    internal static string LinkedFolderMissing(string destination)
        => $"The linked folder was not found: {destination}.";

    internal static string FolderHasNoHeadings(string destination)
        => $"The linked folder has no headings: {destination}.";

    internal static string RemoveFolderHeadingFragment(string path, int? line, int? column)
    {
        if (line is { } number)
            return string.Create(CultureInfo.InvariantCulture, $"Remove the heading fragment from this link in {path} at line {number}, column {column}.");
        return $"Remove the heading fragment from this link in {path}.";
    }

    internal static string UpdateOrRemoveLink(string path, int? line, int? column)
    {
        if (line is { } number)
            return string.Create(CultureInfo.InvariantCulture, $"Update or remove this link in {path} at line {number}, column {column}.");
        return $"Update or remove this link in {path}.";
    }

    internal static string FormatFrom(string originText)
        => $" from {originText}";

    internal static string FormatCouldBelongToMoreThanOneBaseFile(string pathText)
        => $"{pathText} could belong to more than one base file.";

    internal static string FormatTheOfCouldNotBeProduced(string valueText, string pathText, string reasonText)
        => $"The {valueText} of {pathText} could not be produced: {reasonText}.";

    internal static string FormatHasNoSectionNamed(string pathText, string valueText)
        => $"{pathText} has no section named {valueText}.";

    internal static string FormatARecoveryBundleFromAnEarlierCommandIsKeptAt(string pathText)
        => $"A recovery bundle from an earlier command is kept at {pathText}.";

    internal static string FormatAnUnfinishedRecoveryDraftIsAtACommandDidNotFinish(string pathText)
        => $"An unfinished recovery draft is at {pathText}. A command did not finish.";

    internal static string FormatHasNoEntriesSection(string pathText)
        => $"{pathText} has no Entries section.";

    internal static string FormatNotChecked(string externalText, string cliTextPluralText)
        => $"{externalText} {cliTextPluralText} not checked";

    internal static string FormatChecked(string routesText, string cliTextPluralText)
        => $"{routesText} {cliTextPluralText} checked";

    internal static string FormatMissingItWasInstalledBy(string firstOrDefaultText)
        => $"missing; it was installed by {firstOrDefaultText}";

    internal static string FormatCannotInspect(string referenceText, string trimPeriodText)
        => $"Cannot inspect {referenceText}: {trimPeriodText}.";

    internal static string FormatCannotInstall(string sentenceText)
        => $"Cannot install: {sentenceText}.";

    internal static string FormatRecovery(string nameText)
        => $"Recovery: {nameText}.";

    internal static string FormatCannotRemove(string idText, string sentenceText)
        => $"Cannot remove {idText}: {sentenceText}.";

    internal static string UpdateCannotUpdate(string sentenceText)
        => $"Cannot update: {sentenceText}.";

    internal static string UpdateCannotUpdatePackage(string idText, string sentenceText)
        => $"Cannot update {idText}: {sentenceText}.";

    internal static string FormatUnchanged(string countText, string pluralText)
        => $"{countText} {pluralText} unchanged";

    internal static string FormatTheRecoveryBundleWasRetainedAt(string pathText)
        => $"The recovery bundle was retained at {pathText}.";

    internal static string FormatRecoveryAt(string stateText, string pathText)
        => $"Recovery: {stateText} at {pathText}.";

    internal static string FormatDidNotVerifyAfterItWasWritten(string pathText, string trimSentenceText)
        => $"{pathText} did not verify after it was written: {trimSentenceText}.";

    internal static string FormatTheLibrarySectionOfAgentsOpenForgeLockJsonIsInvalid(string trimSentenceText)
        => $"The Library section of .agents/open-forge.lock.json is invalid: {trimSentenceText}.";

    internal static string FormatAboutKTokens(string valueText)
        => $"about {valueText}k tokens";

    internal static string FormatUse(string commandText)
        => $"use {commandText}";

    internal static string FormatNeedsToKnowWhichPackagesPassTheirIdsOrAllThisSessionCannotAsk(string commandText)
        => $"{commandText} needs to know which packages. Pass their IDs or --all. This session cannot ask.";

    internal static string FormatNeedsToKnowWhichPackagesPassTheirIdsOrAll(string commandText)
        => $"{commandText} needs to know which packages. Pass their IDs or --all.";

    internal static string FormatRemovingAlsoRemoves(string dependencyText, string dependentsText)
        => $"Removing {dependencyText} also removes {dependentsText}.";
}
