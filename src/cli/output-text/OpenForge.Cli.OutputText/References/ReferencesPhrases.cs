using System.Globalization;

namespace OpenForge.Cli.OutputText.References;

internal static class ReferencesPhrases
{
    internal static string FormatHasNoAuthoredLinksInOrOut(string pathText, string entriesNotCountedText)
        => $"{pathText} has no authored links in or out. {entriesNotCountedText}";

    internal static string FormatHasNoAuthoredLinksIn(string pathText, string entriesNotCountedText)
        => $"{pathText} has no authored links in. {entriesNotCountedText}";

    internal static string FormatHasNoAuthoredLinksOut(string pathText, string entriesNotCountedText)
        => $"{pathText} has no authored links out. {entriesNotCountedText}";

    internal static string FormatCannotListReferences(string reasonText)
        => $"Cannot list references: {reasonText}.";

    internal static string FormatThePhysicalAliasInvolvingCouldNotBeDescribedBecauseOneOfItsPathsIsUnavailable(string valueText)
        => $"The physical alias involving {valueText} could not be described because one of its paths is unavailable.";

    internal static string FormatAndResolveToTheSamePhysicalFile(string valueText, string valueText2)
        => $"{valueText} and {valueText2} resolve to the same physical file.";

    internal static string FormatTheIdentityOfCouldNotBeDetermined(string sourcePathText)
        => $"The identity of {sourcePathText} could not be determined.";

    internal static string FormatTheIncomingScanUsedOnly(string joinText)
        => $"The incoming scan used only {joinText}.";

    internal static string FormatTheIncomingScanSkipped(string joinText)
        => $"The incoming scan skipped {joinText}.";

    internal static string FormatTheIncomingScanUsedOnlyAndSkipped(string joinText, string joinText2)
        => $"The incoming scan used only {joinText} and skipped {joinText2}.";

    internal static string FormatScannedForIncomingLinks(string countText, string pluralText)
        => $"Scanned {countText} {pluralText} for incoming links.";
}
