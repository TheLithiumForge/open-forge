using System.Text;
using System.Text.Json.Nodes;
using OpenForge.Cli.Core.Commands.Extension;
using OpenForge.Cli.Core.Commands.Extension.Install;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Extension.Install;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

// The uninstall contracts' promise for a project that isn't tidy: one item uninstall can't judge stays with its reason,
// and the rest still goes. Only an installation record it can't read stops the run.
public sealed class UninstallKeptItemsIntegrationTests
{
    private const string Agents = WorkspaceLayoutNames.AgentHostFileName;
    private const string Claude = WorkspaceLayoutNames.ClaudeHostFileName;
    private const string Guide = WorkspaceLayout.DefaultMainRoot + "/notes/guide.md";
    private const string GuideContents = "---\ndescription: Team guide\ntags: [Team]\n---\n# Guide\n";
    private const string HumanGuide = WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.HumanGuideFileName;
    private const string PackageId = "team-notes";

    // Appending a line to AGENTS.md puts it right after the section, where Markdown reads both as one paragraph.
    [Fact(DisplayName = "Uninstall removes the section and keeps a line the user added right after it"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task LineAfterTheSectionStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-line-after-section");
        await workspace.InstallAsync();
        const string Added = "Always run the tests.\n";
        File.AppendAllText(workspace.Combine(Agents), Added);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Empty(result.Kept);
        Assert.Equal(Added, workspace.Read(Agents));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot));
    }

    [Theory(DisplayName = "Uninstall keeps a host whose section has no clear start and end and removes the rest"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UnclearSectionStays(bool doubled)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-unclear-section");
        await workspace.InstallAsync();
        var section = workspace.Read(Agents);
        var unclear = doubled ? $"{section}\n{section}" : section[..section.LastIndexOf("**End", StringComparison.Ordinal)] + "Our own rule.\n";
        workspace.Write(Agents, unclear);

        await FinishesAsync(workspace, Agents, StripKeptReason.UnclearSection);

        Assert.Equal(unclear, workspace.Read(Agents));
    }

    [Fact(DisplayName = "Uninstall leaves a linked host and a linked Skills folder alone and removes the rest"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
    public async Task LinksStay()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-linked-host");
        workspace.Write("shared/skills/ours/SKILL.md", "---\nname: ours\ndescription: Ours\n---\n# Ours\n");
        await workspace.InstallAsync();
        File.Delete(workspace.Combine(Claude));
        File.CreateSymbolicLink(workspace.Combine(Claude), Agents);
        Directory.CreateSymbolicLink(workspace.Combine(WorkspaceLayout.NativeSkillsPath), workspace.Combine("shared/skills"));

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal([WorkspaceLayout.NativeSkillsPath, Claude],
            result.Findings.Where(finding => finding.Code == StripFindingCode.LinkedFileSkipped).Select(finding => finding.Path));
        Assert.Equal(Agents, new FileInfo(workspace.Combine(Claude)).LinkTarget);
        Assert.True(workspace.Exists("shared/skills/ours/SKILL.md"));
        Assert.False(workspace.Exists(WorkspaceOwnershipDefinitions.RelativePath));
    }

    // Update keeps such a file and leaves it recorded, so a later uninstall still meets it.
    [Fact(DisplayName = "Uninstall keeps a recorded file this version no longer ships unless it is named"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task RetiredFileStays()
    {
        const string Retired = WorkspaceLayout.DefaultMainRoot + "/retired.md";
        using var workspace = StripIntegrationWorkspace.Create("uninstall-retired-file");
        await workspace.InstallAsync();
        workspace.Write(Retired, "# Retired\n");
        var ownership = JsonNode.Parse(workspace.Read(WorkspaceOwnershipDefinitions.RelativePath))!;
        ownership["framework"]!["paths"]!.AsArray().Add((JsonNode?)Retired);
        workspace.Write(WorkspaceOwnershipDefinitions.RelativePath, ownership.ToJsonString());

        var named = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], dryRun: true) with { RemoveEdited = [Retired] });
        await FinishesAsync(workspace, Retired, StripKeptReason.NotCompared);

        Assert.Empty(named.Kept);
        Assert.True(Assert.Single(named.Plan, entry => entry.Path == Retired).Named);
        Assert.True(workspace.Exists(Retired));
    }

    // A local Extension's folder is often missing on a teammate's clone.
    [Fact(DisplayName = "Uninstall keeps an Extension file whose source is gone unless it is named"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task ExtensionFileWithoutItsSourceStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-extension-source-gone");
        await workspace.InstallAsync();
        await InstallPackageAsync(workspace);

        var named = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], dryRun: true) with { RemoveEdited = [Guide] });
        var result = await FinishesAsync(workspace, Guide, StripKeptReason.NotCompared);

        Assert.Empty(named.Kept);
        Assert.Equal(PackageId, result.Kept[0].Extension);
        Assert.Equal(GuideContents, workspace.Read(Guide));
    }

    [Fact(DisplayName = "Uninstall keeps a folder that stands where a recorded file was"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task FolderInPlaceOfAFileStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-folder-for-file");
        await workspace.InstallAsync();
        File.Delete(workspace.Combine(HumanGuide));
        workspace.Write(HumanGuide + "/notes.txt", "Ours.\n");

        await FinishesAsync(workspace, HumanGuide, StripKeptReason.Unreadable);

        Assert.Equal("Ours.\n", workspace.Read(HumanGuide + "/notes.txt"));
    }

    // Uninstall without parts changes no document, so it doesn't even read this one. With a part it leaves the file as it is.
    [Fact(DisplayName = "A note that isn't UTF-8 never stops uninstall, and a part reports it and strips the others"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task NoteInAnotherEncodingStays()
    {
        const string Latin = WorkspaceLayout.DefaultMainRoot + "/notes/cafe.md";
        var bytes = Encoding.Latin1.GetBytes("---\ntags: [Caf\u00e9]\n---\n# Caf\u00e9\n");
        using var workspace = StripIntegrationWorkspace.Create("uninstall-other-encoding");
        await workspace.InstallAsync();
        workspace.WriteBytes(Latin, bytes);
        workspace.Write(Guide, GuideContents);

        var plain = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], dryRun: true));
        var stripped = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata]));

        Assert.Equal((CliSemanticStatus.Complete, CliSemanticStatus.Complete), (plain.Status, stripped.Status));
        Assert.Empty(plain.Findings);
        Assert.Equal((StripFindingCode.DocumentUnsupported, Latin), (Assert.Single(stripped.Findings).Code, stripped.Findings[0].Path));
        Assert.Equal(bytes, workspace.ReadBytes(Latin));
        Assert.Equal("# Guide\n", workspace.Read(Guide));
    }

    [Theory(DisplayName = "Uninstall stops before any write when the settings or the ownership lock can't be read"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData(WorkspaceOwnershipDefinitions.RelativePath)]
    [InlineData(WorkspaceSettingsDefinitions.RelativePath)]
    public async Task UnreadableRecordBlocks(string path)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-record-unreadable");
        await workspace.InstallAsync();
        workspace.Write(path, "{");
        var before = workspace.SnapshotHashes();

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal((StripFindingCode.OwnershipUnavailable, path), (Assert.Single(result.Findings).Code, result.Findings[0].Path));
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Fact(DisplayName = "Uninstall says that the installation record is missing while Open Forge files are still there"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task MissingRecordIsNamed()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-record-missing");
        await workspace.InstallAsync();
        File.Delete(workspace.Combine(WorkspaceOwnershipDefinitions.RelativePath));
        var before = workspace.SnapshotHashes();

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []) with { RemoveEdited = [HumanGuide] });

        Assert.Equal((CliSemanticStatus.Complete, true, false), (result.Status, result.NoOp, result.Recorded));
        Assert.Equal(StripFindingCode.RecordMissing, Assert.Single(result.Findings).Code);
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    // Installs a one-file Extension from a folder that is deleted right after.
    internal static async Task InstallPackageAsync(StripIntegrationWorkspace workspace)
    {
        using var source = ExtensionInstallCatalogue.Create("uninstall-extension-source");
        source.AddPackage(PackageId, [], (Guide, GuideContents));
        var installed = await workspace.RunAsync([
            ExtensionDefinitions.ExtensionGroup.Name, ExtensionInstallDefinitions.InstallCommand.Name, PackageId,
            ExtensionInstallDefinitions.Source.Name, source.Path, ExtensionInstallDefinitions.Automatic.Name]);
        Assert.Equal(CliSemanticStatus.Complete, installed.Status);
    }

    private static async Task<StripResult> FinishesAsync(StripIntegrationWorkspace workspace, string kept, StripKeptReason reason)
    {
        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal((kept, reason), (Assert.Single(result.Kept).Path, result.Kept[0].Reason));
        Assert.Contains(result.Findings, finding => finding.Path == kept && finding.Severity == StripFindingSeverity.Info);
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName));
        Assert.False(workspace.Exists(WorkspaceOwnershipDefinitions.RelativePath));
        return result;
    }
}
