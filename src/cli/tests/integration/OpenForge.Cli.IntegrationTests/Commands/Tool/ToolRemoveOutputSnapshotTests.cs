using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using OpenForge.Cli.Core.Commands.Tool.Models;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Shared.Serialization;
using OpenForge.Cli.Core.Framework.Tools;
using OpenForge.Cli.Core.Framework.Tools.Catalogue;
using OpenForge.Cli.Core.Framework.Tools.Models;
using OpenForge.Cli.Core.Framework.Tools.Shared.Integration;
using OpenForge.Cli.Core.Presentation.Shared.Rendering;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Tool.Shared;

namespace OpenForge.Cli.IntegrationTests.Commands.Tool;

[Trait("Feature", "tool-remove"), Trait("Evidence", "Integration"), Trait("Boundary", "Output")]
public sealed class ToolRemoveOutputSnapshotTests
{
    private const string Yes = ToolCommandDefinitions.YesOption;
    private const string DryRun = ToolCommandDefinitions.DryRunOption;
    private const string UnrelatedMember = "unrelated";

    [Fact(DisplayName = "Remove with --yes undoes Open Forge's changes, keeps the tool installed and shows its uninstall commands")]
    public async Task RemovesChangesAndKeepsTool()
    {
        using var preview = await ToolOutputCapture.MatchAsync(new("remove-dry-run", ToolCommandFixture.Remove(CodeGraphEntry.Id, DryRun))
        {
            Arrange = fixture => InstalledAsync(fixture, fixture.CodeGraph),
        });
        using var result = await ToolOutputCapture.MatchAsync(new("removed", ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes))
        {
            Arrange = fixture => InstalledAsync(fixture, fixture.CodeGraph),
        });
        using var again = await ToolOutputCapture.MatchAsync(new("nothing-left", ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes))
        {
            Arrange = async fixture =>
            {
                await InstalledAsync(fixture, fixture.CodeGraph);
                Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete),
                    (await fixture.RunAsync(ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes))).ExitCode);
            },
        });

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), result.Run.ExitCode);
        Assert.Null(result.Fixture.Read(CodeGraphEntry.ConfigurationPath));
        Assert.Empty(result.Fixture.ConfiguredTools());
        Assert.Empty(result.Fixture.Processes.Effects);
        Assert.Equal(again.Before, again.Fixture.Files());
    }

    [Fact(DisplayName = "Answering yes runs the tool's own uninstall after Open Forge's changes are removed")]
    public async Task InteractiveUninstall()
    {
        using var result = await ToolOutputCapture.MatchAsync(new("uninstalled", ToolCommandFixture.Remove(CodebaseMemoryEntry.Id))
        {
            Arrange = fixture => InstalledAsync(fixture, fixture.CodebaseMemory),
            Answers = "2" + Environment.NewLine,
        });
        var fixture = result.Fixture;

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), result.Run.ExitCode);
        Assert.Equal(fixture.CodebaseMemory.Uninstall.Commands.Select(command => command.Text), fixture.Processes.Effects);
        ToolInstallOutputSnapshotTests.AssertIntegrated(fixture, fixture.CodebaseMemory, ToolIntegrationState.Absent);
        ToolOutputCapture.MatchPrompt(result.Run.Prompts, "uninstall-prompt", nameof(ToolRemoveOutputSnapshotTests));
    }

    [Fact(DisplayName = "Enter keeps the tool installed")]
    public async Task EnterKeepsTool()
    {
        using var fixture = new ToolCommandFixture();
        await InstalledAsync(fixture, fixture.CodeGraph);
        fixture.Processes.Commands.Clear();

        var run = await fixture.RunAsync(ToolCommandFixture.Remove(CodeGraphEntry.Id), Environment.NewLine);

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), run.ExitCode);
        Assert.Empty(fixture.Processes.Effects);
    }

    [Fact(DisplayName = "Remove keeps unrelated content in the tool's own file")]
    public async Task KeepsUnrelatedContent()
    {
        using var fixture = new ToolCommandFixture();
        fixture.Write(CodeGraphEntry.ConfigurationPath, new JsonObject { [UnrelatedMember] = true }.ToJsonString());
        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete),
            (await fixture.RunAsync(ToolCommandFixture.Install(CodeGraphEntry.Id, Yes))).ExitCode);

        var run = await fixture.RunAsync(ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes));

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), run.ExitCode);
        var remaining = JsonNode.Parse(fixture.Read(CodeGraphEntry.ConfigurationPath)!)!.AsObject();
        Assert.True(remaining[UnrelatedMember]!.GetValue<bool>());
        ToolInstallOutputSnapshotTests.AssertIntegrated(fixture, fixture.CodeGraph, ToolIntegrationState.Absent);
    }

    [Fact(DisplayName = "Remove keeps a line that someone put inside Open Forge's block and says so")]
    public async Task KeepsLinesInsideTheBlock()
    {
        const string Mine = "my-own-folder/";
        using var result = await ToolOutputCapture.MatchAsync(new("added-lines", ToolCommandFixture.Remove(CodebaseMemoryEntry.Id, Yes))
        {
            Arrange = static async fixture =>
            {
                await InstalledAsync(fixture, fixture.CodebaseMemory);
                var block = (ToolMarkedBlock)fixture.CodebaseMemory.Integrations.Single();
                fixture.Write(block.Path, fixture.Read(block.Path)!.Replace(block.EndMarker, $"{Mine}\n{block.EndMarker}", StringComparison.Ordinal));
            },
        });

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), result.Run.ExitCode);
        Assert.Equal($"{Mine}\n", result.Fixture.Read(CodebaseMemoryEntry.IgnorePath));
    }

    [Fact(DisplayName = "Remove keeps an exclusion that a person wrote before Open Forge, whether or not the project lists the tool")]
    public async Task KeepsThePersonsExclusion()
    {
        static void WriteExclusion(ToolCommandFixture fixture) => fixture.Write(CodeGraphEntry.ConfigurationPath, new JsonObject
        {
            [CodeGraphEntry.ExcludeMember] = new JsonArray(JsonValue.Create(
                ToolIntegrationEditor.Pattern(fixture.CodeGraph.Integrations.Single(), WorkspaceSettingsDefinitions.MemoryArchivePath))),
        }.ToJsonString());

        using var listed = await ToolOutputCapture.MatchAsync(new("own-exclusion", ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes))
        {
            Arrange = static async fixture =>
            {
                WriteExclusion(fixture);
                await InstalledAsync(fixture, fixture.CodeGraph);
            },
        });
        using var unlisted = new ToolCommandFixture();
        WriteExclusion(unlisted);
        var before = unlisted.Files();
        var run = await unlisted.RunAsync(ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes));

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), listed.Run.ExitCode);
        Assert.Equal(listed.Before[CodeGraphEntry.ConfigurationPath], listed.Fixture.Files()[CodeGraphEntry.ConfigurationPath]);
        Assert.Empty(listed.Fixture.ConfiguredTools());
        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), run.ExitCode);
        Assert.Equal(before, unlisted.Files());
    }

    [Fact(DisplayName = "Without the tool on this machine, Remove says how to take its own setup out of the project")]
    public async Task WithoutTheTool()
    {
        using var result = await ToolOutputCapture.MatchAsync(new("without-tool", ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes))
        {
            Arrange = static async fixture =>
            {
                foreach (var entry in fixture.Catalogue.Entries)
                    Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), (await fixture.RunAsync(ToolCommandFixture.Install(entry.Id, Yes))).ExitCode);
            },
        });

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), result.Run.ExitCode);
        Assert.Equal([CodebaseMemoryEntry.Id], result.Fixture.ConfiguredTools());
        Assert.Empty(result.Fixture.Processes.Effects);

        // Codebase Memory sets up the account and leaves nothing in the project, so there is nothing to take out.
        var other = await result.Fixture.RunAsync(ToolCommandFixture.Remove(CodebaseMemoryEntry.Id, [Yes, .. ToolCommandFixture.Json]));
        using var report = JsonDocument.Parse(other.Output);
        Assert.Equal(JsonValueKind.Null, report.RootElement.GetProperty(CliJsonFields.Next).ValueKind);
    }

    [Fact(DisplayName = "In a Windows network folder Remove undoes Open Forge's changes and doesn't offer the tool's uninstall")]
    public async Task NetworkFolder()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("This evidence requires a Windows network path.");

        using var fixture = new ToolCommandFixture(ToolPlatform.Windows, networkFolder: true);
        fixture.Write(WorkspaceSettingsDefinitions.RelativePath,
            Encoding.UTF8.GetString(WorkspaceSettingsCodec.AddTool(ReadOnlyMemory<byte>.Empty, CodeGraphEntry.Id)!));
        fixture.Processes.Installed(fixture.CodeGraph);

        var run = await fixture.RunAsync(ToolCommandFixture.Remove(CodeGraphEntry.Id), "2" + Environment.NewLine);

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), run.ExitCode);
        Assert.Empty(fixture.ConfiguredTools());
        Assert.Empty(run.Prompts);
        Assert.Empty(fixture.Processes.Effects);
    }

    [Fact(DisplayName = "Remove reports nothing to do for a tool that isn't set up or installed")]
    public async Task NothingToRemove()
    {
        using var result = await ToolOutputCapture.MatchAsync(new("nothing", ToolCommandFixture.Remove(CodeGraphEntry.Id, Yes)));

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), result.Run.ExitCode);
        Assert.Equal(result.Before, result.Fixture.Files());
    }

    [Fact(DisplayName = "An unknown tool ID is invalid input")]
    public async Task UnknownTool()
    {
        using var result = await ToolOutputCapture.MatchAsync(new("unknown", ToolCommandFixture.Remove(nameof(UnknownTool), Yes)));

        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Invalid), result.Run.ExitCode);
    }

    private static async Task InstalledAsync(ToolCommandFixture fixture, ToolEntry entry)
    {
        var install = await fixture.RunAsync(ToolCommandFixture.Install(entry.Id, Yes));
        Assert.True(install.ExitCode == ToolCommandFixture.Exit(CliSemanticStatus.Complete), install.Output + install.Error);
        fixture.Processes.Installed(entry);
    }
}
