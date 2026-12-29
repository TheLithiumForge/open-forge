using OpenForge.Cli.Core.Commands.Install.Models.Result;
using OpenForge.Cli.Core.Presentation.Shared.Text;
using OpenForge.Cli.OutputText.Install;

namespace OpenForge.Cli.Core.Presentation.Install.Shared.Selection;

/// <summary>Names each page Install leaves as it is, with the reason and the next step.</summary>
internal static class InstallSkippedPageSelector
{
    private const string IndexCommand = "open-forge index";

    internal static IReadOnlyList<string> Select(InstallResult result)
        => [.. result.Facts.SkippedPages.Select(page => InstallSetupText.SkippedPage(CliText.Escape(page.Cause), IndexCommand))];
}
