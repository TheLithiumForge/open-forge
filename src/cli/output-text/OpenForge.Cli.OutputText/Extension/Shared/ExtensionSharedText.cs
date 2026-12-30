using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Shared;

internal static class ExtensionSharedText
{
    internal static string TitleInstalled()
        => "Installed";

    internal static string LabelTheExtension()
        => "the Extension";

    internal static string LabelItResolvesToAnUnsafeLocation()
        => "it resolves to an unsafe location";

    internal static string LabelNoLongerPartOfThePackage()
        => "no longer part of the package";

    internal static string LabelFilesChanged()
        => "files changed";

    internal static string LabelFilesMissing()
        => "files missing";

    internal static string LabelUnchanged()
        => "unchanged";

    internal static string TitleExtensionSourceIsInvalid()
        => "Extension source is invalid";

    internal static string LabelTheSelectedSource()
        => "the selected source";

    internal static string LabelTheSelected()
        => "the selected";

    internal static string TitleEntriesSectionsUnchangedNone()
        => "Entries sections unchanged: none";

    internal static string TitleSelectionIsRequired()
        => "Selection is required";

    internal static string TitleInteractionEnded()
        => "Interaction ended";

    internal static string TitleSourceIsUnavailable()
        => "Source is unavailable";

    internal static string TitleSourceIsInvalid()
        => "Source is invalid";

    internal static string TitleFrameworkIsUnsafe()
        => "Framework is unsafe";

    internal static string TitleExtensionRecordIsUnavailable()
        => "Extension record is unavailable";

    internal static string TitleEntriesVerificationFailed()
        => "Entries verification failed";

    internal static string TitleExtensionRecordCouldNotBeWritten()
        => "Extension record could not be written";

    internal static string MessageListTheInstalledExtensionsThenRerunTheRequestWithAnExplicitSelection()
        => "List the installed Extensions, then rerun the request with an explicit selection.";

    internal static string MessageInspectTheReportedExtensionState()
        => "Inspect the reported Extension state.";

    internal static string TitleExtensionRecordIsBlocked()
        => "Extension record is blocked";

    internal static string HelpCommandHelp()
        => "Use open-forge extension <command> --help for selection, write policy, and examples.";
}
