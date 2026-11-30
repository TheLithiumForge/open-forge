using OpenForge.Cli.Core.Commands.Export;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Export;

// Covers the export Interface contract's rule that the copy never holds a link or anything inside one.
public sealed class ExportCopySafetyIntegrationTests
{
    private const string Note = "docs/note.md";
    private const string LinkedFolder = "linked";
    private const string Secret = "secret.env";

    // Git for Windows lists the files inside a junction as ordinary paths, while Git elsewhere lists a link as one
    // entry. The list below is what Git for Windows returns, so this evidence is the same on every platform.
    [Fact(DisplayName = "Export leaves out a file listed inside a linked folder and reports the link"), Trait("Feature", "export"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
    public async Task FileInsideLinkedFolderStaysOut()
    {
        using var workspace = StripIntegrationWorkspace.Create("export-linked-folder");
        using var outside = TemporaryWorkspace.Create("export-linked-folder-target");
        outside.CreateFile(Secret, "TOKEN=outside\n");
        workspace.Write(Note, "# Note\n");
        workspace.CreateDirectoryLink(LinkedFolder, outside.Path);
        var export = new ExportOperation((_, _) => ValueTask.FromResult<IReadOnlyList<string>?>([Note, LinkedFolder + "/" + Secret]));

        var result = await export.ExecuteAsync(workspace.ExportRequest([]), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal([Note], workspace.ExportFiles());
        Assert.Equal(LinkedFolder, Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.LinkedFileSkipped).Path);
    }
}
