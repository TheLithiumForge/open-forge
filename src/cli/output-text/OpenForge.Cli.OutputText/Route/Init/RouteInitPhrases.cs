using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.Init;

internal static class RouteInitPhrases
{
    internal static string FormatWouldCreate(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatWouldCreate(pathText);

    internal static string FormatNotStarted(string pathText)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatNotStarted(pathText);

    internal static string FormatFinalStateUnknown(string pathText)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatFinalStateUnknown(pathText);

    internal static string FormatFailed(string pathText)
        => global::OpenForge.Cli.OutputText.Route.Shared.CanonicalPhrases.FormatFailed(pathText);

    internal static string FormatTheRouteCouldNotBeInitializedNothingWasChanged(string trimSentenceText)
        => $"The route could not be initialized: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotInitialize(string targetText, string trimSentenceText)
        => $"Cannot initialize {targetText}: {trimSentenceText}.";

    internal static string FormatRecoveryTheRecoveryBundleWasRetainedAt(string pathText)
        => $"Recovery: the recovery bundle was retained at {pathText}.";

    internal static string FormatIsNotARouteIdOrAnEntrypointPathInContentFolders(string target, string mainRoot)
        => $"{target} is not a route ID or an entrypoint path in {mainRoot} or the native Skills folder.";

    internal static string FormatIsNotARouteIdOrAnEntrypointPathUnderAgents(string targetText)
        => $"{targetText} is not a route ID or an entrypoint path under .agents.";
}
