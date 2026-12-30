using OpenForge.Cli.Core.Commands.Route.Move;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Request;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Result;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Hosting;

namespace OpenForge.Cli.IntegrationTests.Commands.Route.Move;

[Trait("Feature", "route-move"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
public sealed class RouteMoveCommentLinkIntegrationTests
{
    private const string OldPath = ".agents/guidance/old%20guide.md";
    private const string NewPath = ".agents/archive/new%20guide.md";

    // Each file as its author wrote it, with the path of the document left open.
    private static readonly IReadOnlyDictionary<string, Func<string, string>> Files = new Dictionary<string, Func<string, string>>(StringComparer.Ordinal)
    {
        ["src/Order.cs"] = path => $"// {SourceCommentLinkReader.OpenForgePascalMarker} {path}#section why the order matters\r\n"
            + $"class Order {{ const string Text = \"// {SourceCommentLinkReader.OpenForgeMarker} {OldPath}\"; }}\r\n",
        ["src/jobs/clean.py"] = path => $"# {SourceCommentLinkReader.OpenForgeSnakeMarker} ../../{path} keeps the old files\n",
        ["comments.md"] = path => $"# Comments\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} ./{path}#section the reason lives there -->\n",
    };

    [Fact(DisplayName = "Route Move updates every comment link to the moved document and keeps its form, its words and all other text")]
    public async Task CommentLinksFollow()
    {
        using var workspace = RouteMoveIntegrationWorkspace.Create("move-comment-links");
        foreach (var (path, text) in Files) workspace.WriteText(path, text(OldPath));
        var before = workspace.SnapshotHashes();
        string[] command = ["route", "move", RouteMoveIntegrationWorkspace.LeafId, RouteMoveIntegrationWorkspace.CrossRouteDestination];

        var preview = await CliHostCapture.RunAsync([.. command, "--dry-run"], workspace.Workspace.LexicalRoot);

        Assert.Equal(0, preview.ExitCode);
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.All(Files.Keys, path => Assert.Contains($"  {path}:", preview.Output, StringComparison.Ordinal));

        workspace.OwnLeafDestination(crossRoute: true);
        var applied = await CliHostCapture.RunAsync(command, workspace.Workspace.LexicalRoot);

        Assert.Equal(0, applied.ExitCode);
        Assert.All(Files, file => Assert.Equal(file.Value(NewPath), workspace.ReadText(file.Key)));
    }

    [Fact(DisplayName = "On Windows, Doctor names a link whose letter case differs, and the link and a comment like it follow a move")]
    public async Task OtherLetterCase()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("This physical path comparison requires Windows.");
        using var workspace = RouteMoveIntegrationWorkspace.Create("move-letter-case");
        static string Text(string path) => $"[Guide]({path})\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} {path} why -->\n";
        workspace.WriteText("cases.md", Text(".agents/Guidance/Old%20Guide.md"));
        workspace.OwnLeafDestination(crossRoute: true);

        var doctor = await CliHostCapture.RunAsync(["doctor", "--detail", "full"], workspace.Workspace.LexicalRoot);
        Assert.Contains("differs from the file's name only by letter case", doctor.Output.ReplaceLineEndings(" ").Replace("         ", string.Empty, StringComparison.Ordinal), StringComparison.Ordinal);

        var result = await RouteMoveOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
            workspace.Request(destinationTarget: RouteMoveIntegrationWorkspace.CrossRouteDestination, mode: RouteMoveMode.Apply), TestContext.Current.CancellationToken);

        RouteMoveOutsideApplicationIntegrationTests.Complete(result);
        Assert.Equal(Text(NewPath), workspace.ReadText("cases.md"));
    }

    [Theory(DisplayName = "A comment link that leads somewhere else never stops a move, whatever is wrong with it")]
    [InlineData("src/gone.ts"), InlineData("../../../outside.md"), InlineData("C:/elsewhere.md"), InlineData(".agents/guidance/topics/_topics.md#no-such-heading")]
    public async Task UnrelatedCommentLink(string target)
    {
        using var workspace = RouteMoveIntegrationWorkspace.Create("move-unrelated-comment");
        var code = $"// {SourceCommentLinkReader.OpenForgeMarker} {target} why\n";
        workspace.WriteText("src/Order.cs", code);
        workspace.OwnLeafDestination(crossRoute: true);

        var result = await RouteMoveOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
            workspace.Request(destinationTarget: RouteMoveIntegrationWorkspace.CrossRouteDestination, mode: RouteMoveMode.Apply), TestContext.Current.CancellationToken);

        RouteMoveOutsideApplicationIntegrationTests.Complete(result);
        Assert.Equal(code, workspace.ReadText("src/Order.cs"));
    }

    [Fact(DisplayName = "A comment link follows a document that moves inside a registered folder")]
    public async Task CommentOutsideTheRegisteredFolder()
    {
        using var workspace = new RouteMoveOutsideWorkspace(custom: false);
        workspace.Write("src/note.ts", $"// {SourceCommentLinkReader.OpenForgeMarker} docs/team/left/old%20note.md why\n");
        workspace.OwnLeaf();

        var result = await RouteMoveOperationFactory.Create(workspace.LockStore.StoreRoot).ExecuteAsync(
            workspace.Request(mode: RouteMoveMode.Apply), TestContext.Current.CancellationToken);

        RouteMoveOutsideApplicationIntegrationTests.Complete(result);
        Assert.Equal($"// {SourceCommentLinkReader.OpenForgeMarker} docs/team/right/new%20note.md why\n", workspace.Read("src/note.ts"));
    }

    [Fact(DisplayName = "A Markdown link outside the registered folder still stops the move, also next to a comment link")]
    public async Task LinkOutsideTheRegisteredFolder()
    {
        using var workspace = new RouteMoveOutsideWorkspace(custom: false);
        workspace.Write("foreign.md", $"<!-- {SourceCommentLinkReader.OpenForgeMarker} docs/team/left/old%20note.md why -->\n\n[Note](docs/team/left/old%20note.md)\n");
        var before = workspace.Snapshot();

        var result = await RouteMoveOperationFactory.Create(workspace.LockStore.StoreRoot).ExecuteAsync(
            workspace.Request(mode: RouteMoveMode.Apply), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal(RouteMoveFindingCode.ReferenceUnsafe, Assert.Single(result.Findings).Code);
        Assert.Equal(before, workspace.Snapshot());
    }
}
