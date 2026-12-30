using System.Globalization;

namespace OpenForge.Cli.OutputText.Install;

internal static class InstallPhrases
{
    internal static string FormatInstalledTheOpenForgeFrameworkIntoReplacingExisting(string workspaceText, string replacementsText, string cliTextPluralText)
        => $"Installed the Open Forge Framework, replacing {replacementsText} existing {cliTextPluralText}.";

    internal static string FormatInstalledTheOpenForgeFrameworkInto(string workspaceText)
        => "Installed the Open Forge Framework.";

    internal static string FormatWouldInstallTheOpenForgeFrameworkIntoReplacingExisting(string workspaceText, string replacementsText, string cliTextPluralText)
        => $"Would install the Open Forge Framework, replacing {replacementsText} existing {cliTextPluralText}.";

    internal static string FormatWouldInstallTheOpenForgeFrameworkInto(string workspaceText)
        => "Would install the Open Forge Framework.";

    internal static string FormatInstallCouldNotStartNothingWasChanged(string trimSentenceText)
        => $"Install could not start: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotInstallAlreadyWhereTheFrameworkWouldWrite(string countText, string cliTextPluralText, string verbText)
        => $"Cannot install: {countText} {cliTextPluralText} already {verbText} where the Framework would write.";

    internal static string FormatCannotInstallFrameworkChangedSinceTheyWereInstalled(string countText, string cliTextPluralText, string verbText)
        => $"Cannot install: {countText} Framework {cliTextPluralText} {verbText} changed since they were installed.";

    internal static string FormatCreatedAndUnderAgents(string filesText, string cliTextPluralText, string directoriesText, string cliTextPluralText2)
        => $"Created {filesText} {cliTextPluralText} and {directoriesText} {cliTextPluralText2} under .agents";

    internal static string FormatWouldCreateAndUnderAgents(string filesText, string cliTextPluralText, string directoriesText, string cliTextPluralText2)
        => $"Would create {filesText} {cliTextPluralText} and {directoriesText} {cliTextPluralText2} under .agents";

    internal static string FormatWritingFailed(string pathText, string trimSentenceText)
        => $"Writing {pathText} failed: {trimSentenceText}.";

    internal static string FormatFilesWereCreated(string filesText)
        => $"{filesText} files were created.";

    internal static string FormatDirectoriesWereCreated(string directoriesText)
        => $"{directoriesText} directories were created.";

    internal static string FormatFilesAndDirectoriesWereCreated(string totalText)
        => $"{totalText} files and directories were created.";

    internal static string FormatWouldCreate(string countText, string nounText)
        => $"Would create {countText} {nounText}.";

    internal static string FormatCreated(string countText, string nounText)
        => $"Created {countText} {nounText}.";

    internal static string FormatWouldAdd(string countText, string nounText)
        => $"Would add {countText} {nounText}.";

    internal static string FormatAdded(string countText, string nounText)
        => $"Added {countText} {nounText}.";

    internal static string FormatOwnershipRecordLifecycleIs(string nameText, string nameText2)
        => $"Ownership record lifecycle is {nameText} / {nameText2}.";
}
