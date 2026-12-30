using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Inspect;

internal static class RouteInspectPhrases
{
    internal static string FormatCompatibilityNameTheCanonicalNameIsMd(string nameText, string folderText)
        => $"{nameText} (compatibility name; the canonical name is _{folderText}.md)";

    internal static string FormatAboutTokens(string estimatedTokensText)
        => $"about {estimatedTokensText} tokens";

    internal static string FormatCannotUseAsTheWorkspaceItDoesNotExistOrCannotBeRead(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.WorkspaceUnavailable(pathText);

    internal static string FormatCannotUseAsTheWorkspaceItsLocationCouldNotBeVerified(string subjectText, string trimSentenceText)
        => global::OpenForge.Cli.OutputText.Shared.CliFindingWording.WorkspaceUnsafe(subjectText, trimSentenceText);

    internal static string FormatIsRead(string relatedSourceIdText)
        => $"{relatedSourceIdText} is read";

    internal static string FormatReadAutomaticallyWhen(string automaticExplanationText)
        => $"Read automatically when {automaticExplanationText}";

    internal static string ReadingFinalAlternative(string valueText)
        => $", or {valueText}";

    internal static string FormatHasNoBesideIt(string fileNameText, string baseNameText)
        => $"{fileNameText} has no {baseNameText} beside it.";

    internal static string FormatTheRouteChainAboveCouldNotBeEstablishedCompletely(string pathText, string trimSentenceText)
        => $"The route chain above {pathText} could not be established completely: {trimSentenceText}.";

    internal static string FormatCouldNotBeMeasured(string factText, string trimSentenceText)
        => $"{factText} could not be measured: {trimSentenceText}.";

    internal static string FormatRouteInspectStoppedBecauseOfAnUnexpectedError(string trimSentenceText)
        => $"Route inspect stopped because of an unexpected error: {trimSentenceText}.";

    internal static string FormatKiB(string valueText)
        => $"{valueText} KiB";

    internal static string FormatMiB(string valueText)
        => $"{valueText} MiB";

    internal static string ReadingAlternatives(string joinText, string valueText)
        => $"{joinText}, or {valueText}";
}
