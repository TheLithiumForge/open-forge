using OpenForge.Cli.Core.Commands.Install.Models.Result;
using OpenForge.Cli.Core.Commands.Shared.WorkspaceAdoption.Models.Result;
using OpenForge.Cli.Core.Presentation.Shared.Text;
using OpenForge.Cli.OutputText.Install;

namespace OpenForge.Cli.Core.Presentation.Install.Shared.Selection;

/// <summary>Says that a personal loader saved beside the new one is read as startup instructions from now on.</summary>
internal static class InstallSavedLoaderSelector
{
    private const string SavedLoaderSuffix = "/loader.overwrite.md";

    internal static IReadOnlyList<string> Select(InstallResult result)
        => [.. result.Facts.Migrations
            .Where(migration => migration.Actions.Contains(WorkspaceAdoptionAction.ContentPreserved)
                && migration.Path.EndsWith(SavedLoaderSuffix, StringComparison.Ordinal))
            .Select(migration => InstallSetupText.SavedLoader(CliText.Escape(migration.Path)))];
}
