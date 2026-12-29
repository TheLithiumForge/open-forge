using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Libraries.Shared.GitIgnore;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Tools;
using OpenForge.Cli.Core.Framework.Tools.Catalogue;
using OpenForge.Cli.Core.Framework.Tools.Shared.Integration;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;

/// <summary>
/// Names what Open Forge wrote into files that uninstall doesn't edit: its block in .gitignore and the lines it added for
/// a code search tool. The What Stays section of the uninstall Interface contract defines both.
/// </summary>
internal static class StripLeftovers
{
    // Install and Libraries both start their block with this.
    private const string IgnoreBlockStart = "# BEGIN OPEN FORGE";

    internal static async ValueTask<ImmutableArray<StripFinding>> ReadAsync(
        StripFileReader files, CliWorkspace workspace, WorkspaceLayout layout, CancellationToken token)
    {
        var findings = ImmutableArray.CreateBuilder<StripFinding>();
        if (await ReadFileAsync(LibraryGitIgnoreSection.Path).ConfigureAwait(false) is { } ignored
            && Encoding.UTF8.GetString(ignored).Split('\n').Any(line => line.StartsWith(IgnoreBlockStart, StringComparison.Ordinal)))
        {
            findings.Add(StripResultFactory.Info(StripFindingCode.IgnoreRulesKept,
                "Open Forge's block in .gitignore stays, so private notes stay out of Git. Delete the block by hand when you don't need it.", LibraryGitIgnoreSection.Path));
        }

        // Under another main root, tool remove finds the lines only through the settings, and uninstall deletes those.
        var archive = layout.MapPayloadPath(WorkspaceSettingsDefinitions.MemoryArchivePath);
        foreach (var tool in ToolCatalogue.Create(ToolDefinitions.CurrentPlatform).Entries)
        {
            foreach (var integration in tool.Integrations)
            {
                if (await ReadFileAsync(integration.Path).ConfigureAwait(false) is { } bytes
                    && ToolIntegrationEditor.Read(integration, bytes, archive).State == ToolIntegrationState.Present)
                {
                    findings.Add(StripResultFactory.Info(StripFindingCode.ToolLinesKept,
                        $"{integration.Path} keeps the lines Open Forge added for {tool.Name}. "
                            + $"Run {CliSyntaxDefinitions.ExecutableName} tool remove {tool.Id} before you uninstall, or delete them by hand.", integration.Path));
                }
            }
        }

        return findings.ToImmutable();

        async ValueTask<byte[]?> ReadFileAsync(string path)
            => await files.ReadAsync(workspace, path, token).ConfigureAwait(false) is { Kind: FileExpectationKind.File } file ? [.. file.Bytes] : null;
    }
}
