using OpenForge.Cli.Composition.Shared.RouteInspectMatchingFiles;
using OpenForge.Cli.Composition.Shared.WorkspaceFiles;
using OpenForge.Cli.Core.Commands.Export;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Export;

// Covers the export Interface contract's What The Copy Holds: Git's own list in a Git work tree, and never a link or
// anything inside one.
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

    // Git lists a submodule as its folder and an untracked nested repository with a slash. When a .git file leads nowhere, it
    // lists the files as if they were the project's own. Outside Git the walk passes over all of them.
    [Theory(DisplayName = "Export leaves out a submodule and a nested repository and names each one"), Trait("Feature", "export"), Trait("Evidence", "Integration")]
    [InlineData("nested/ vendor/sub")]
    [InlineData("nested/ vendor/sub/.git vendor/sub/readme.md vendor/sub/src/code.cs")]
    [InlineData(null)]
    public async Task NestedRepositoriesAreNamed(string? listedByGit)
    {
        using var workspace = StripIntegrationWorkspace.Create("export-nested-repository");
        workspace.Write(Note, "# Note\n");
        workspace.Write("nested/.git/HEAD", "ref: refs/heads/main\n");
        workspace.Write("nested/code.cs", "// Theirs.\n");
        workspace.Write("vendor/sub/.git", "gitdir: ../../.git/modules/sub\n");
        workspace.Write("vendor/sub/readme.md", "# Theirs\n");
        workspace.Write("vendor/sub/src/code.cs", "// Theirs.\n");
        var request = workspace.ExportRequest([]);

        var result = listedByGit is null
            ? await workspace.ExportAsync(request)
            : await new ExportOperation((_, _) => ValueTask.FromResult<IReadOnlyList<string>?>([Note, .. listedByGit.Split(' ')])).ExecuteAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal([Note], workspace.ExportFiles());
        Assert.Equal([(StripFindingCode.NestedRepositorySkipped, "nested"), (StripFindingCode.NestedRepositorySkipped, "vendor/sub")],
            result.Findings.Select(finding => (finding.Code, finding.Path!)));
    }

    // Private notes that Git ignores are common in Working Memory. The list below is Git's, so it doesn't hold them.
    [Fact(DisplayName = "An ignored file neither collides with a flattened name nor stops the export nor counts as copied"), Trait("Feature", "export"), Trait("Evidence", "Integration")]
    public async Task IgnoredFilesDoNotShapeTheCopy()
    {
        const string Shared = WorkspaceLayout.DefaultMainRoot + "/shared/plan.md";
        using var workspace = StripIntegrationWorkspace.Create("export-ignored-files");
        workspace.Write(Shared, "# Plan\n");
        workspace.Write(WorkspaceLayout.DefaultMainRoot + "/private/plan.md", "# My plan\n");
        workspace.WriteBytes(WorkspaceLayout.DefaultMainRoot + "/private/old.md", [0xFF, 0xFE, 0x23, 0x00]);
        var export = new ExportOperation((_, _) => ValueTask.FromResult<IReadOnlyList<string>?>([Shared]));

        var result = await export.ExecuteAsync(workspace.ExportRequest([], WorkspaceLayout.DefaultMainRoot), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Empty(result.Findings);
        Assert.Equal([WorkspaceLayout.DefaultMainRoot + "/plan.md"], workspace.ExportFiles());
        Assert.Equal(workspace.ExportFiles(), Assert.Single(result.OwnFiles).Paths);
    }

    // The .gitignore walk misses Git's own exclude files, so a Git work tree without a working Git has no safe list.
    [Fact(DisplayName = "Export stops and writes nothing when the project is a Git work tree but Git cannot list its files"), Trait("Feature", "export"), Trait("Evidence", "Integration")]
    public async Task GitWorkTreeWithoutGitStops()
    {
        using var workspace = StripIntegrationWorkspace.Create("export-git-unavailable");
        workspace.Write($"{WorkspaceLayoutNames.GitMetadataDirectoryName}/info/exclude", Secret + "\n");
        workspace.Write(Secret, "TOKEN=excluded\n");
        workspace.Write(Note, "# Note\n");
        var git = new RouteInspectGitFileEnumerator(Path.Combine(workspace.Path, "missing-git"));
        var export = new ExportOperation((root, token) => WorkspaceFileList.ReadForExportAsync(git, root, token));

        var result = await export.ExecuteAsync(workspace.ExportRequest([]), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal(StripFindingCode.WorkspaceUnavailable, Assert.Single(result.Findings).Code);
        Assert.Empty(workspace.ExportFiles());
    }
}
