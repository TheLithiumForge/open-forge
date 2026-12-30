using System.Globalization;

namespace OpenForge.Cli.OutputText.Route.List;

internal static class RouteListPhrases
{
    internal static string FormatRenameTo(string compatibilityNameText)
        => $"rename to _{compatibilityNameText}";

    internal static string FormatListed(string countText, string pluralText)
        => $"{countText} {pluralText} listed.";

    internal static string FormatNoRoutesUnder(string idText)
        => $"No routes under {idText}.";

    internal static string FormatListedWithWarnings(string countText, string pluralText)
        => $"{countText} {pluralText} listed with warnings.";

    internal static string FormatCannotListRoutes(string trimSentenceText)
        => $"Cannot list routes: {trimSentenceText}.";

    internal static string FormatRouteListStoppedBecauseOfAnUnexpectedError(string trimSentenceText)
        => $"Route list stopped because of an unexpected error: {trimSentenceText}.";

    internal static string FormatTheFrontmatterOfCouldNotBeRead(string pathText, string trimSentenceText)
        => $"The frontmatter of {pathText} could not be read: {trimSentenceText}.";

    internal static string FormatToDepthDeeperRoutesOpenForgeRouteListDepthAll(string countText, string routeWordText, string machineValueText)
        => $"{countText} {routeWordText} to depth {machineValueText}. Deeper routes: open-forge route list --depth=all";
}
