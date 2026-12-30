using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Shared;

internal static class RouteSharedText
{
    internal static string TitleRecoveryHistoryRetained()
        => "Recovery history is retained";

    internal static string TitleRecoveryHistoryUnavailable()
        => "Recovery history is unavailable";

    internal static string LabelTheBlockingConditionIsNotDefined()
        => "the blocking condition is not defined";

    internal static string NextRecoveryConflictReason()
        => "Review the recovery file and preview what cleanup would remove before deleting anything.";

    internal static string NextFileSkippedReason() => "Check the links in the files that were skipped.";

    internal static string TitleInvalidTarget()
        => "Invalid target";

    internal static string TitleInvalidMetadata()
        => "Invalid metadata";

    internal static string TitleInvalidTemplate()
        => "Invalid Template";

    internal static string TitleIdentityCollision()
        => "Identity collision";

    internal static string TitleMetadataIsUnsafe()
        => "Metadata is unsafe";

    internal static string TitleTemplateIsUnsafe()
        => "Template is unsafe";

    internal static string TitleInspectionIsIncomplete()
        => "Inspection is incomplete";

    internal static string TitleMetadataCouldNotBeRead()
        => "Metadata could not be read";

    internal static string TitleTemplateCouldNotBeRead()
        => "Template could not be read";

    internal static string TitleCompatibilityEntrypoint()
        => "Compatibility entrypoint";

    internal static string TitleInvalidSourceReference()
        => "Invalid source reference";

    internal static string TitleSourceIsUnsupported()
        => "Source is unsupported";

    internal static string TitleRouteIsAmbiguous()
        => "Route is ambiguous";

    internal static string LabelMatchesTheRequestedSourceReference()
        => "matches the requested source reference";

    internal static string TitleParent()
        => "Parent";

    internal static string LabelFilesScanned()
        => "files scanned";

    internal static string LabelTheFramework()
        => "the Framework";

    internal static string TitleCategoryIsUnsafe()
        => "Category is unsafe";

    internal static string TitleSourceIsManaged()
        => "Source is managed";

    internal static string TitleCategoryInventoryIsIncomplete()
        => "Category inventory is incomplete";

    internal static string TitleReferenceScanIsIncomplete()
        => "Reference scan is incomplete";

    internal static string HelpCommandHelp()
        => "Use open-forge route <command> --help for arguments, write policy, and examples.";
}
