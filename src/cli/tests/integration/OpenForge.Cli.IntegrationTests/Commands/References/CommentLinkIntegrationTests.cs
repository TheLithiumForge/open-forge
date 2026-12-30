using OpenForge.Cli.Composition.Shared.Git;
using OpenForge.Cli.Composition.Shared.WorkspaceFiles;
using OpenForge.Cli.Core.Commands.References;
using OpenForge.Cli.Core.Framework.Libraries.Shared.GitIgnore;
using OpenForge.Cli.IntegrationTests.Framework.Sources.Operational.Shared.RenameEvidence;
using OpenForge.Cli.Core.Commands.References.Models.Request;
using OpenForge.Cli.Core.Commands.References.Models.Result;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.Operational;
using OpenForge.Cli.Core.Framework.Sources.Operational.Models.References;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Sources.Operational.Shared.Routes;
using OpenForge.Cli.Core.Framework.Sources.Reading;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.References;

[Trait("Feature", "comment-links"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
public sealed class CommentLinkIntegrationTests
{
    private const string CodePath = "src/Order.cs";
    private static string GuidePath => $"{WorkspaceLayout.DefaultMainRoot}/guide.md";

    [Fact(DisplayName = "Code string Markdown images do not contribute references or Doctor findings")]
    public async Task CodeStringImage()
    {
        using var workspace = TemporaryWorkspace.Create("comment-code-image");
        const string source = "src/example.js";
        workspace.WriteText(GuidePath, "# Guide\n");
        workspace.WriteText(source,
            $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath} explains this choice\nconst example = \"![x](missing.png)\";\n");
        var before = workspace.SnapshotHashes();
        var paths = new PhysicalPathResolver();
        var contributor = new LocalReferenceOperationalContributor(new RouteSourceInspector(new SourceReadSessionReader(paths), paths),
            new SourceLinkDestinationResolver(paths, StrictUtf8FileReader.ReadAsync, new MarkdownDocumentParser().Parse), new LocalReferenceCandidateReader());
        var view = await contributor.ReadDoctorAsync(
            new CliWorkspace(workspace.Path, workspace.Path, CliWorkspaceSelectionMethod.ExplicitWorkspace),
            TestContext.Current.CancellationToken);
        var reference = Assert.Single(view.References, item => item.SourcePath == source);
        Assert.True(reference.IsComment);
        Assert.Equal(LocalReferenceKind.Link, reference.Kind);
        Assert.Equal(GuidePath, reference.Facts.Target.Path);
        Assert.Null(reference.Facts.Finding);
        var result = await Read(workspace, $"./{source}", ReferencesDirection.Out);
        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Single(result.Outgoing?.Occurrences ?? []);
        Assert.Empty(result.Findings);
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Fact(DisplayName = "References connects code and Markdown comments in both directions without changing bytes")]
    public async Task BothDirections()
    {
        using var workspace = TemporaryWorkspace.Create("comment-links");
        workspace.WriteText(GuidePath, $"# Guide\n\n## Rule\n\n<!-- {SourceCommentLinkReader.RuneMarker} ../{CodePath}#Order.Save implements the rule -->\n");
        workspace.WriteText(CodePath, $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath}#rule explains the behavior\nclass Order {{ void Save() {{}} }}\n");
        var before = workspace.SnapshotHashes();
        var result = await Read(workspace, "guide", ReferencesDirection.Both);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var incoming = Assert.Single(result.Incoming?.Occurrences ?? []);
        var outgoing = Assert.Single(result.Outgoing?.Occurrences ?? []);
        Assert.Equal(CodePath, incoming.Source.Path);
        Assert.Equal(GuidePath, incoming.Target.Path);
        Assert.Equal(CodePath, outgoing.Target.Path);
        Assert.Equal(before, workspace.SnapshotHashes());
        var code = await Read(workspace, $"./{CodePath}", ReferencesDirection.Out);
        Assert.Equal(CliSemanticStatus.Complete, code.Status);
        Assert.Equal(GuidePath, Assert.Single(code.Outgoing?.Occurrences ?? []).Target.Path);
    }

    [Fact(DisplayName = "References finds a file whose only comment link uses another spelling of the marker")]
    public async Task MarkerSpellings()
    {
        using var workspace = TemporaryWorkspace.Create("comment-spellings");
        workspace.WriteText(GuidePath, "# Guide\n");
        workspace.WriteText("src/camel.ts", $"// {SourceCommentLinkReader.OpenForgeCamelMarker} {GuidePath} explains this choice\n");
        workspace.WriteText("src/pascal.cs", $"// {SourceCommentLinkReader.OpenForgePascalMarker} {GuidePath} explains this choice\n");
        workspace.WriteText("src/snake.py", $"# {SourceCommentLinkReader.OpenForgeSnakeMarker} {GuidePath} explains this choice\n");
        var result = await Read(workspace, "guide", ReferencesDirection.In);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(["src/camel.ts", "src/pascal.cs", "src/snake.py"], result.Incoming?.Occurrences.Select(item => item.Source.Path));
    }

    [Fact(DisplayName = "Comment dot paths resolve beside the code file and keep target kinds distinct")]
    public async Task FileRelativePaths()
    {
        using var workspace = TemporaryWorkspace.Create("comment-relative");
        workspace.WriteText(GuidePath, "# Guide\n");
        workspace.WriteText("src/near.cs", "class Near {}\n");
        workspace.WriteText(CodePath, $"// {SourceCommentLinkReader.OpenForgeMarker} ../{GuidePath} reason\n// {SourceCommentLinkReader.RuneMarker} ./near.cs#Near reason\n");
        var result = await Read(workspace, $"./{CodePath}", ReferencesDirection.Out);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal([GuidePath, "src/near.cs"], result.Outgoing?.Occurrences.Select(item => item.Target.Path));
    }

    [Fact(DisplayName = "Comment discovery skips files that Git ignores")]
    public async Task GitIgnoredFiles()
    {
        using var repository = new RenameEvidenceGitWorkspace();
        await repository.InitializeAsync(unborn: true);
        const string ignoredDirectory = "ignored";
        var comment = $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath} explains this choice\n";
        repository.Write(GuidePath, "# Guide\n");
        repository.Write(LibraryGitIgnoreSection.Path, $"{ignoredDirectory}/\n");
        repository.Write(CodePath, comment);
        repository.Write($"{ignoredDirectory}/{CodePath}", comment);
        var result = await ReferencesOperationFactory.Create(WorkspaceFileList.ReadAsync).ExecuteAsync(
            new(repository.Workspace, "guide", ReferencesDirection.In, []), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(CodePath, Assert.Single(result.Incoming?.Occurrences ?? []).Source.Path);
    }

    [Fact(DisplayName = "The list for moving and removing holds every tracked file with a comment link and every untracked file Git shows")]
    public async Task MarkedFiles()
    {
        using var repository = new RenameEvidenceGitWorkspace();
        await repository.InitializeAsync(unborn: true);
        var comment = $"// {SourceCommentLinkReader.OpenForgeSnakeMarker} {GuidePath} explains this choice\n";
        const string plain = "src/Plain.cs";
        const string binaryByRule = "src/generated.cs";
        const string trackedButIgnored = "ignored/kept.cs";
        const string untracked = "src/new file.cs";
        repository.Write(".gitattributes", $"{binaryByRule} -diff\n");
        repository.Write(LibraryGitIgnoreSection.Path, "ignored/\n");
        foreach (var path in new[] { CodePath, binaryByRule, trackedButIgnored, "ignored/skipped.cs" }) repository.Write(path, comment);
        repository.Write(plain, "class Plain {}\n");
        await repository.GitAsync("add", ".gitattributes", LibraryGitIgnoreSection.Path, "src");
        await repository.GitAsync("add", "--force", trackedButIgnored);
        await repository.GitAsync("config", "color.ui", "always");
        repository.Write(untracked, "class New {}\n");

        var marked = await ReadAsync(new GitProcessRunner("git", repository.Configure));
        // Without an answer from Git, every file it lists can hold one.
        var all = await ReadAsync(new GitProcessRunner(repository.PathFor("missing-git")));

        Assert.Equal(new[] { CodePath, binaryByRule, trackedButIgnored, untracked }.Order(StringComparer.Ordinal), marked);
        Assert.Contains(plain, all);

        async Task<string[]> ReadAsync(GitProcessRunner git)
            => [.. (await WorkspaceFileList.ReadMarkedAsync(git, repository.Root, TestContext.Current.CancellationToken) ?? []).Order(StringComparer.Ordinal)];
    }

    [Fact(DisplayName = "A file with merge conflicts is searched once")]
    public async Task ConflictedFiles()
    {
        using var repository = new RenameEvidenceGitWorkspace();
        await repository.InitializeAsync(unborn: true);
        repository.Write(GuidePath, "# Guide\n");
        await CommitCodeAsync("base");
        await repository.GitAsync("branch", "theirs");
        await CommitCodeAsync("ours");
        await repository.GitAsync("branch", "ours");
        await repository.GitAsync("checkout", "--quiet", "theirs");
        await CommitCodeAsync("theirs");
        await repository.GitAsync("read-tree", "-m", "theirs~1", "theirs", "ours");

        var result = await ReferencesOperationFactory.Create(WorkspaceFileList.ReadAsync).ExecuteAsync(
            new(repository.Workspace, "guide", ReferencesDirection.In, []), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(CodePath, Assert.Single(result.Incoming?.Occurrences ?? []).Source.Path);

        async Task CommitCodeAsync(string version)
        {
            repository.Write(CodePath, $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath} {version}\n");
            await repository.GitAsync("add", "--all");
            await repository.GitAsync("-c", "user.name=Fixture", "-c", "user.email=fixture@example.test", "commit", "--quiet", "-m", version);
        }
    }

    [Fact(DisplayName = "A file that cannot be searched is named and the rest is still checked completely")]
    public async Task SkippedFiles()
    {
        using var workspace = TemporaryWorkspace.Create("comment-skipped");
        const string heldPath = "report.txt";
        const string largePath = "data.csv";
        var comment = $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath} explains this choice\n";
        workspace.WriteText(GuidePath, "# Guide\n");
        workspace.WriteText(CodePath, comment);
        workspace.WriteText(heldPath, comment);
        GrowAboveLimit(workspace.CreateFile(largePath, new string(' ', 8000)));
        GrowAboveLimit(workspace.CreateFile("model.bin"));
        using var held = new FileStream(workspace.Combine(heldPath), FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        var result = await Read(workspace, "guide", ReferencesDirection.In);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(CodePath, Assert.Single(result.Incoming?.Occurrences ?? []).Source.Path);
        Assert.All(result.Findings, finding => Assert.Equal(ReferencesFindingCode.FileSkipped, finding.Code));
        Assert.Equal([largePath, heldPath], result.Findings.Select(finding => finding.Path));

        // The added bytes are zeros. Only the file without text in front of them looks binary.
        static void GrowAboveLimit(string path)
        {
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Write);
            stream.SetLength((SourceCommentSourceReader.MaximumMegabytes * 1024L * 1024L) + 1);
        }
    }

    [Fact(DisplayName = "A workspace opened through a link and a linked file inside it are searched completely")]
    public async Task LinkedPaths()
    {
        using var workspace = TemporaryWorkspace.Create("comment-linked");
        const string root = "project";
        workspace.WriteText($"{root}/{GuidePath}", "# Guide\n");
        workspace.WriteText($"{root}/{CodePath}", $"// {SourceCommentLinkReader.OpenForgeMarker} {GuidePath} explains this choice\n");
        Assert.True(workspace.TryCreateFileSymbolicLink($"{root}/Linked.cs", workspace.Combine(root, "src", "Order.cs"), out _));
        Assert.True(workspace.TryCreateDirectorySymbolicLink("opened", workspace.Combine(root), out _));

        var result = await ReferencesOperationFactory.Create(ListAll).ExecuteAsync(new(
            new CliWorkspace(workspace.Combine("opened"), workspace.Combine(root), CliWorkspaceSelectionMethod.ExplicitWorkspace),
            "guide", ReferencesDirection.In, []), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Empty(result.Findings);
        Assert.Equal(CodePath, Assert.Single(result.Incoming?.Occurrences ?? []).Source.Path);

        // Git lists a tracked link like any other file.
        static ValueTask<IReadOnlyList<string>?> ListAll(string workspaceRoot, CancellationToken cancellationToken)
            => ValueTask.FromResult<IReadOnlyList<string>?>([GuidePath, CodePath, "Linked.cs"]);
    }

    [Fact(DisplayName = "Comment paths cannot leave the selected workspace")]
    public async Task WorkspaceEscape()
    {
        using var workspace = TemporaryWorkspace.Create("comment-escape");
        workspace.WriteText(CodePath, $"// {SourceCommentLinkReader.OpenForgeMarker} ../../outside.md reason\n");
        var result = await Read(workspace, $"./{CodePath}", ReferencesDirection.Out);

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Single(result.Findings, finding => finding.Code == ReferencesFindingCode.TargetUnsafe);
    }

    private static ValueTask<ReferencesResult> Read(TemporaryWorkspace workspace, string source, ReferencesDirection direction)
        => ReferencesOperationFactory.Create().ExecuteAsync(new(new CliWorkspace(workspace.Path, workspace.Path,
            CliWorkspaceSelectionMethod.ExplicitWorkspace), source, direction, []), TestContext.Current.CancellationToken);
}
