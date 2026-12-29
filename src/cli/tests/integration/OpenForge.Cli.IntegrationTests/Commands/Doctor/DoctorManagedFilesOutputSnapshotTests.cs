using OpenForge.Cli.IntegrationTests.Commands.Extension.Install;
using OpenForge.Cli.IntegrationTests.Commands.Shared.Snapshots;
using OpenForge.Cli.IntegrationTests.Commands.Shared.Snapshots.Models;

namespace OpenForge.Cli.IntegrationTests.Commands.Doctor;

[Trait("Feature", "doctor-command"), Trait("Evidence", "Integration")]
public sealed class DoctorManagedFilesOutputSnapshotTests
{
    [Fact(DisplayName = "Doctor names edited shipped files and the exact update commands without claiming a failed update")]
    [Trait("Boundary", "Output")]
    public async Task EditedShippedFiles()
    {
        using var workspace = ExtensionInstallIntegrationWorkspace.Create("doctor-output-edited");
        Assert.Equal(0, (await workspace.RunAsync(["install", "--automatic"])).ExitCode);
        Assert.Equal(0, (await workspace.RunAsync(["extension", "install", "observations-and-handoffs", "--automatic"])).ExitCode);
        foreach (var path in new[] { ".agents/README.md", ".agents/templates/observations-and-handoffs/handoff.md" })
            workspace.ReplaceText(path, workspace.ReadText(path) + "\nMy own note.\n");
        await new ReadCommandOutputCapture(workspace.Path).MatchDetailsAsync(new ReadOutputScenario
        {
            Situation = "edited-shipped-files",
            Arguments = ["doctor"],
            ExitCode = 2,
        });
    }
}
