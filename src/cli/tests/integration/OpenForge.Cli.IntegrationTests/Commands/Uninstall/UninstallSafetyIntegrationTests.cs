using OpenForge.Cli.Core.Commands.Install;
using OpenForge.Cli.Core.Commands.Install.Models.Configuration;
using OpenForge.Cli.Core.Commands.Install.Shared.Configuration;
using OpenForge.Cli.Core.Commands.Route;
using OpenForge.Cli.Core.Commands.Route.Include;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

// What uninstall must not touch or reveal, although it lies in a folder Open Forge works in.
public sealed class UninstallSafetyIntegrationTests
{
    private const string Memory = WorkspaceLayout.DefaultMainRoot + "/memory";
    private const string Loader = WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName;
    private const string Docs = "docs";

    [Fact(DisplayName = "Flatten leaves a private note in the folder that Git ignores and says so"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task PrivateNoteStaysPrivate()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-private-note");
        workspace.Write(InstallIgnoreSection.Path, "bin/\n");
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([
            InstallDefinitions.CommandIdentity,
            InstallDefinitions.PresetOption,
            InstallConfigurationChoices.Name(InstallPreset.Essentials),
            InstallDefinitions.Automatic.Name])).Status);
        const string Private = Memory + "/working/minutes.md";
        const string Shared = Memory + "/crystallized/facts.md";
        workspace.Write(Private, "# Minutes\n");
        workspace.Write(Shared, "# Facts\n");

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], flatten: Memory));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal("# Minutes\n", workspace.Read(Private));
        Assert.False(workspace.Exists(Memory + "/minutes.md"));
        Assert.Equal("# Facts\n", workspace.Read(Memory + "/facts.md"));
        var finding = Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.IgnoredKept);
        Assert.Equal($"1 document stays in its folder, because Git ignores it there. Moving it could show it to Git: '{Private}'.", finding.Message);
    }

    [Theory(DisplayName = "Uninstall leaves another Git repository inside a connected folder alone and names it"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData(WorkspaceLayoutNames.GitMetadataDirectoryName + "/HEAD"), InlineData(WorkspaceLayoutNames.GitMetadataDirectoryName)]
    public async Task NestedRepositoryStays(string metadata)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-nested-repository");
        const string Library = Docs + "/library";
        const string Page = "---\ndescription: Guide\ntags: [Docs]\n---\n# Guide\n";
        workspace.Write($"{Library}/{metadata}", "ref: refs/heads/main\n");
        workspace.Write(Library + "/guides/guide.md", Page);
        workspace.Write(Docs + "/api/rest.md", Page);
        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], flatten: Docs));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(Page, workspace.Read(Library + "/guides/guide.md"));
        Assert.Equal("# Guide\n", workspace.Read(Docs + "/rest.md"));
        Assert.False(workspace.Exists(Docs + "/guide.md"));
        Assert.Equal($"'{Library}' is a Git repository of its own. It stays as it is.",
            Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.NestedRepositorySkipped).Message);
    }

    [Fact(DisplayName = "Uninstall names the lines for included documents that go with the loader, in the user's words"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task IncludedLinesAreNamed()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-included-lines");
        const string Rules = "CONTRIBUTING.md";
        workspace.Write(Rules, "# Contributing\n");
        await workspace.InstallAsync();
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([RouteDefinitions.RouteGroup.Name, RouteIncludeDefinitions.Command.Name, Rules,
            RouteIncludeDefinitions.Description.Name, "Call Ann before you deploy"])).Status);

        var export = await workspace.ExportAsync(workspace.ExportRequest([], dryRun: true));
        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Contains(result.Plan, entry => entry.Path == Loader && entry.Action == StripPlanAction.Delete);
        const string Line = $"the line for what you included: \"Call Ann before you deploy\" ({Rules}).";
        Assert.Equal([$"'{Loader}' is left out together with {Line}", $"'{Loader}' goes together with {Line}"],
            new[] { export, result }.Select(run => Assert.Single(run.Findings, finding => finding.Code == StripFindingCode.IncludedLines).Message));
        Assert.True(workspace.Exists(Rules));
    }
}
