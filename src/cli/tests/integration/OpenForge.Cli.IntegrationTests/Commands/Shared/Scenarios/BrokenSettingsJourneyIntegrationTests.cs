using System.Text;
using System.Text.Json;
using OpenForge.Cli.Core.Commands.Doctor;
using OpenForge.Cli.Core.Commands.Doctor.Models.Result;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Shared.Serialization;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Extension.Install;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Shared.Scenarios;

[Trait("Feature", "workspace-shapes"), Trait("Evidence", "Integration")]
public sealed class BrokenSettingsJourneyIntegrationTests
{
    private const string Settings = WorkspaceSettingsDefinitions.RelativePath;
    private const string Tools = WorkspaceSettingsDefinitions.ToolsProperty;

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "After a merge left a setting in the file twice, commands that only read go on with the last value and Doctor names it")]
    public async Task ReadingGoesOn()
    {
        using var workspace = ExtensionInstallIntegrationWorkspace.Create("repeated-setting-read");
        await workspace.SeedFrameworkAsync();
        var installed = workspace.ReadText(Settings);
        var merged = With(installed, (Tools, "codebase-memory"));
        var repeated = With(installed, (Tools, "codegraph"), (Tools, "codebase-memory"));

        foreach (var command in (string[])["context", "find --tag Core", "references .agents/loader.md", "index", "repair", "status"])
        {
            workspace.ReplaceText(Settings, merged);
            var expected = await workspace.RunAsync(command.Split(' '));
            workspace.ReplaceText(Settings, repeated);
            Assert.Equal((command, expected), (command, await workspace.RunAsync(command.Split(' '))));
        }

        var doctor = await workspace.RunAsync(["doctor", "--format", "json", "--detail", "full"]);
        Assert.Equal(CliSemanticStatus.Attention, doctor.Status);
        using var report = JsonDocument.Parse(doctor.StandardOutput);
        var finding = Assert.Single(report.RootElement.GetProperty("findings").EnumerateArray());
        Assert.Equal(DoctorDefinitions.ReadFindingKind(DoctorFindingKind.WorkspaceSettingRepeated), finding.GetProperty("code").GetString());
        Assert.Equal(WorkspaceSettingsDefinitions.RepeatedCause(Tools), finding.GetProperty("message").GetString());
        Assert.Equal(repeated, workspace.ReadText(Settings));
    }

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "Only a command that would rewrite the settings stops at the repeated setting, before it changes anything")]
    public async Task RewritingStops()
    {
        const string Note = "note";
        using var workspace = ExtensionInstallIntegrationWorkspace.Create("repeated-setting-write");
        await workspace.SeedFrameworkAsync();
        workspace.CreateOccupant($".agents/guidance/{Note}.md", OpenForgeDocumentSeed.Metadata("A note", ["Guidance"], "# Note\n"));
        foreach (var command in (string[])["extension install planning --automatic", "remove .agents/patterns --automatic", "index"])
        {
            await CompleteAsync(command);
        }

        // The link scope names the note, so the settings would have to follow when it moves.
        var repeated = With(workspace.ReadText(Settings),
            (WorkspaceSettingsDefinitions.IgnoreLinksToProperty, $".agents/guidance/{Note}.md"), (Tools, "codegraph"), (Tools, "codebase-memory"));
        workspace.ReplaceText(Settings, repeated);
        var before = workspace.Snapshot();
        var cause = WorkspaceSettingsDefinitions.RepeatedCause(Tools).TrimEnd('.');
        foreach (var command in (string[])[
            "install --automatic",
            "remove workspace-note.md --automatic",
            "route include workspace-note.md --description Notes",
            "route exclude workspace-note.md",
            "route init patterns --framework",
            $"route move guidance/{Note} guidance/renamed",
            $"route remove guidance/{Note} --automatic",
            "extension install collaboration --allow-path docs --automatic",
            "extension remove planning --automatic",
            "library attach shared docs --allow-path docs --automatic",
            "library detach shared --automatic"])
        {
            var run = await workspace.RunAsync(command.Split(' '));
            Assert.True(run.ExitCode != 0 && (run.StandardOutput + run.StandardError).Contains(cause, StringComparison.Ordinal),
                $"{command}\n{run.StandardOutput}\n{run.StandardError}");
            Assert.Equal(before, workspace.Snapshot());
        }

        await CompleteAsync("extension install collaboration --automatic");
        Assert.Equal(repeated, workspace.ReadText(Settings));

        async Task CompleteAsync(string command)
        {
            var run = await workspace.RunAsync(command.Split(' '));
            Assert.True(run.ExitCode == 0, $"{command}\n{run.StandardOutput}\n{run.StandardError}");
        }
    }

    [Trait("Boundary", "Host")]
    [Theory(DisplayName = "With settings that can't be used at all, reading commands name the file and the problem")]
    [InlineData("context")]
    [InlineData("find --tag Core")]
    [InlineData("references AGENTS.md")]
    public async Task UnusableSettingsAreNamed(string command)
    {
        const string Unusable = """{ "schemaVersion": 6, "tools": "codegraph" }""";
        using var workspace = TemporaryWorkspace.Create("unusable-settings");
        workspace.WriteText("AGENTS.md", "# Workspace\n");
        workspace.WriteText(Settings, Unusable);

        var run = await CliHostCapture.RunAsync([.. command.Split(' '), "--format", "json"], workspace.Path);

        using var report = JsonDocument.Parse(run.Output);
        var message = Assert.Single(report.RootElement.GetProperty("findings").EnumerateArray()).GetProperty("message").GetString();
        Assert.Contains(WorkspaceSettingsCodec.Read(Encoding.UTF8.GetBytes(Unusable)).Cause!, message, StringComparison.Ordinal);
        Assert.Equal(CliStatusDefinitions.Read(CliSemanticStatus.Failed).Disposition.ExitCode, run.ExitCode);
    }

    /// <summary>The settings text with one more line for each entry, also when its name is already there.</summary>
    private static string With(string settings, params (string Name, string Value)[] entries)
        => settings.TrimEnd()[..^1].TrimEnd() + string.Concat(entries.Select(entry => $",\n  \"{entry.Name}\": [\"{entry.Value}\"]")) + "\n}\n";
}
