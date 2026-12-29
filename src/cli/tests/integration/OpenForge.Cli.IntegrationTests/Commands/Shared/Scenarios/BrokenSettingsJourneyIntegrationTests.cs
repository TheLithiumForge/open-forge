using System.Text;
using System.Text.Json;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Shared.Serialization;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Shared.Scenarios;

[Trait("Feature", "workspace-shapes"), Trait("Evidence", "Integration")]
public sealed class BrokenSettingsJourneyIntegrationTests
{
    [Trait("Boundary", "Host")]
    [Theory(DisplayName = "After a merge that left a setting in the file twice, reading commands name the file and the setting")]
    [InlineData("context")]
    [InlineData("find --tag Core")]
    [InlineData("references AGENTS.md")]
    public async Task ReadingCommandsNameTheRepeatedSetting(string command)
    {
        const string Settings = """{ "schemaVersion": 6, "tools": ["codegraph"], "tools": ["codebase-memory"] }""";
        using var workspace = TemporaryWorkspace.Create("repeated-setting");
        workspace.WriteText("AGENTS.md", "# Workspace\n");
        workspace.WriteText(WorkspaceSettingsDefinitions.RelativePath, Settings);

        var run = await CliHostCapture.RunAsync([.. command.Split(' '), "--format", "json"], workspace.Path);

        using var report = JsonDocument.Parse(run.Output);
        var message = Assert.Single(report.RootElement.GetProperty("findings").EnumerateArray()).GetProperty("message").GetString();
        Assert.Contains(WorkspaceSettingsCodec.Read(Encoding.UTF8.GetBytes(Settings)).Cause!, message, StringComparison.Ordinal);
        Assert.Equal(CliStatusDefinitions.Read(CliSemanticStatus.Failed).Disposition.ExitCode, run.ExitCode);
    }
}
