using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Inspect;

internal static class LibraryInspectText
{
    internal static string MessageLibraryInspectWasCancelled()
        => "Library inspect was cancelled.";

    internal static string MessagePreviewTheSynchronizationBeforeChangingFiles()
        => "Preview the synchronization before changing files.";

    internal static string MessageRepairTheDestinationLinkManually()
        => "Repair the destination link manually.";

    internal static string HelpSyntax()
        => "open-forge library inspect <library-id> [options]";

    internal static string HelpInspection()
        => "Compare all source files and destination links for one registered Library.";

    internal static string HelpExamples()
        => "open-forge library inspect shared\nopen-forge library inspect shared --format json";

    internal static string TitleTheComparisonCouldNotFinish()
        => "The comparison could not finish";

    internal static string TitleTheRequestIsInvalid()
        => "The request is invalid";

    internal static string TitleTheInspectionIsBlocked()
        => "The inspection is blocked";

    internal static string LabelLibraryInspect()
        => "library inspect";

    internal static string LabelFilesAdded()
        => "files added";

    internal static string TitleLibraryInspect()
        => "Library inspect";

    internal static string LabelNewInTheSourceFolder()
        => "new in the source folder";

    internal static string LabelSourceFileGone()
        => "source file gone";

    internal static string TitleSourceFileIsNotLinked()
        => "Source file is not linked";

    internal static string TitleSourceFileIsGone()
        => "Source file is gone";

    internal static string TitleLibraryInspectFailed()
        => "Library inspect failed";

    internal static string TitleLibraryInspectWasCancelled()
        => "Library inspect was cancelled";

    internal static string HelpBehavior()
        => "Select exactly one registered Library. Inspect all its source files and destination links.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("library list", "List registered Libraries."),
            ("library sync --help", "Update links from current source files."),
            ("repair --help", "Correct verified link and Library problems."),
        ];
}
