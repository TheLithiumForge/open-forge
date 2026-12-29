using System.Text.RegularExpressions;
using OpenForge.Cli.Core.Commands.Install;
using OpenForge.Cli.Core.Commands.Install.Models.Configuration;
using OpenForge.Cli.Core.Commands.Install.Shared.Configuration;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Libraries.Shared.GitIgnore;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Tools.Catalogue;
using OpenForge.Cli.Core.Framework.Tools.Shared.Integration;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Presentation.Stripping;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Shared.Snapshots;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;
using OpenForge.Cli.TestSupport.Snapshots;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

public sealed partial class UninstallOutputSnapshotTests
{
    // Framework file hashes follow the bundled payload, so the snapshot keeps their place, not their value.
    private static readonly CommandOutputRenderers<StripResult> Renderers = CommandOutputRenderers<StripResult>.From(StripPresentation.Rendering,
        normalizeText: Normalize,
        normalizeJson: Normalize);

    [Fact(DisplayName = "Uninstall previews keep their text and JSON plan at every detail level"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task Preview()
    {
        using var workspace = await UninstallIntegrationTests.InstalledAsync("uninstall-output-preview");

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], dryRun: true));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Renderers.MatchDetails(result, "preview");
    }

    // What a user reads on a project that isn't tidy: each kept item with its reason, and what they can do about it.
    [Fact(DisplayName = "Uninstall names every item it keeps and what to do about it, before and after it applies"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task KeptItems()
    {
        using var workspace = await UninstallIntegrationTests.InstalledAsync("uninstall-output-kept");
        await UninstallKeptItemsIntegrationTests.InstallPackageAsync(workspace);
        workspace.Write("docs/team/notes.md", "# Notes\n");
        workspace.Write(WorkspaceLayout.DefaultMainRoot + "/patterns/layers.svg", "<svg/>\n");
        await workspace.IncludeAsync("docs");
        workspace.Write("docs/_docs.md", workspace.Read("docs/_docs.md").TrimEnd() + "\n- [Release steps](https://wiki.example/release)\n");
        var section = workspace.Read(WorkspaceLayoutNames.ClaudeHostFileName);
        workspace.Write(WorkspaceLayoutNames.ClaudeHostFileName, $"{section}\n{section}");
        var request = workspace.Request(StripCommandKind.Uninstall, []);

        CommandOutputSnapshot.MatchDetailSnapshot(new Dictionary<string, string>(
        [
            .. ReadText(await workspace.UninstallAsync(request with { DryRun = true }), "preview"),
            .. ReadText(await workspace.UninstallAsync(request with { DryRun = true, RemoveEdited = [UninstallIntegrationTests.Directives] }), "named"),
            .. ReadText(await workspace.UninstallAsync(request), "applied"),
            .. ReadText(await workspace.UninstallAsync(request), "nothing-recorded"),
        ]));
    }

    // Install puts a block into .gitignore, and tool install adds lines to a tool's file. Uninstall edits neither.
    [Fact(DisplayName = "Uninstall names Open Forge's lines that stay in .gitignore and in the file of a code search tool"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task Leftovers()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-output-leftovers");
        workspace.Write(LibraryGitIgnoreSection.Path, "dist/\n");
        workspace.Write(CodebaseMemoryEntry.IgnorePath, "notes/\n");
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([InstallDefinitions.CommandIdentity, InstallDefinitions.PresetOption,
            InstallConfigurationChoices.Name(InstallPreset.Essentials), InstallDefinitions.Automatic.Name])).Status);
        workspace.WriteBytes(CodeGraphEntry.ConfigurationPath, ToolIntegrationEditor.Add(Assert.Single(CodeGraphEntry.Create().Integrations), null, WorkspaceSettingsDefinitions.MemoryArchivePath));
        string[] files = [LibraryGitIgnoreSection.Path, CodebaseMemoryEntry.IgnorePath, CodeGraphEntry.ConfigurationPath];
        var before = files.Select(workspace.Read).ToArray();

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal([(StripFindingCode.IgnoreRulesKept, LibraryGitIgnoreSection.Path), (StripFindingCode.ToolLinesKept, CodeGraphEntry.ConfigurationPath)],
            result.Findings.Select(finding => (finding.Code, finding.Path!)));
        Assert.Equal(before, files.Select(workspace.Read));
        CommandOutputSnapshot.MatchDetailSnapshot(ReadText(result, "applied"));
    }

    // The words a user reads at every detail level. The preview above covers the JSON of the same plan.
    internal static Dictionary<string, string> ReadText(StripResult result, string situation)
    {
        var captures = new Dictionary<string, string>(StringComparer.Ordinal);
        Renderers.MatchDetails(result, situation, result.RecoveryPath, snapshotCollector: captures);
        return new(captures.Where(capture => !capture.Key.Contains(CommandOutputSnapshot.JsonContentNameSegment, StringComparison.Ordinal)));
    }

    private static string Normalize(string text) => Sha256().Replace(text, "<sha256>");

    [GeneratedRegex("[0-9a-f]{64}")]
    private static partial Regex Sha256();
}
