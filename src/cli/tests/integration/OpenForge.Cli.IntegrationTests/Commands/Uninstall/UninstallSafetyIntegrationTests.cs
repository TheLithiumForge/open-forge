using System.Text.Json;
using OpenForge.Cli.Core.Commands.Export;
using OpenForge.Cli.Core.Commands.Install;
using OpenForge.Cli.Core.Commands.Install.Models.Configuration;
using OpenForge.Cli.Core.Commands.Install.Shared.Configuration;
using OpenForge.Cli.Core.Commands.Route;
using OpenForge.Cli.Core.Commands.Route.Include;
using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Commands.Uninstall;
using OpenForge.Cli.Core.Framework.Sources.Loading;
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

    [Fact(DisplayName = "Uninstall and export show every line for an included document that goes with the loader, exactly as it is there"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task IncludedLinesAreShown()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-included-lines");
        string[] files = [.. Enumerable.Range(1, 6).Select(number => $"rules-{number}.md")];
        foreach (var file in files) workspace.Write(file, "# Rules\n");
        await workspace.InstallAsync();
        foreach (var file in files)
        {
            Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([RouteDefinitions.RouteGroup.Name, RouteIncludeDefinitions.Command.Name, file,
                RouteIncludeDefinitions.Description.Name, $"Call Ann about {file}", RouteIncludeDefinitions.Tag.Name, SourceLoadingClosureResolver.LoadNowTag, RouteIncludeDefinitions.ApplyTo.Name, "src/**"])).Status);
        }

        string[] lines = [.. files.Select(file => $"- [Call Ann about {file}](../{file}) - #LoadNow - applies to `src/**`")];
        var loader = workspace.Read(Loader);
        Assert.All(lines, line => Assert.Contains(line + "\n", loader.ReplaceLineEndings("\n"), StringComparison.Ordinal));

        var preview = await OutputAsync(UninstallDefinitions.CommandIdentity, StrippingDefinitions.DryRunOption);
        Assert.Contains($"These lines for what you included go with {Loader}. Copy the ones you want to keep:\n{Listed(lines[..5])}  and 1 more  (--detail standard lists them)\n", preview, StringComparison.Ordinal);
        Assert.Contains(Listed(lines), await OutputAsync(UninstallDefinitions.CommandIdentity, StrippingDefinitions.DryRunOption, CliSyntaxDefinitions.Detail.Name, CliPresentationDefinitions.Standard), StringComparison.Ordinal);
        Assert.Contains($"The copy leaves out {Loader} with these lines for what you included:\n{Listed(lines)}",
            await OutputAsync(ExportDefinitions.CommandIdentity, workspace.Destination, StrippingDefinitions.DryRunOption, CliSyntaxDefinitions.Detail.Name, CliPresentationDefinitions.Standard), StringComparison.Ordinal);
        using var json = JsonDocument.Parse(await OutputAsync(UninstallDefinitions.CommandIdentity, StrippingDefinitions.DryRunOption, CliSyntaxDefinitions.Format.Name, CliPresentationDefinitions.JsonFormat));
        Assert.Equal(files.Zip(lines), json.RootElement.GetProperty("data").GetProperty("includedLines").EnumerateArray()
            .Select(line => (line.GetProperty("path").GetString()!, line.GetProperty("line").GetString()!)));

        var applied = await OutputAsync(UninstallDefinitions.CommandIdentity, StrippingDefinitions.AutomaticOption);
        Assert.Contains($"These lines for what you included went with {Loader}. Copy the ones you want to keep:\n{Listed(lines)}", applied, StringComparison.Ordinal);
        Assert.False(workspace.Exists(Loader));
        Assert.All(files, file => Assert.True(workspace.Exists(file)));

        static string Listed(IEnumerable<string> lines) => string.Concat(lines.Select(line => $"  {line}\n"));
        async Task<string> OutputAsync(params string[] arguments)
        {
            var (completion, output, _) = await workspace.RunWithOutputAsync(arguments);
            Assert.Equal(CliSemanticStatus.Complete, completion.Status);
            return output.ReplaceLineEndings("\n");
        }
    }
}
