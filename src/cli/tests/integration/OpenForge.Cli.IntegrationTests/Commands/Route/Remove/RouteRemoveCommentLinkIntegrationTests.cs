using System.Text.Json;
using OpenForge.Cli.Core.Commands.Route.Remove;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Request;
using OpenForge.Cli.Core.Commands.Route.Remove.Models.Result;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.IntegrationTests.Commands.Route.Remove;

[Trait("Feature", "route-remove"), Trait("Evidence", "Integration"), Trait("Boundary", "Host")]
public sealed class RouteRemoveCommentLinkIntegrationTests
{
    private const string OldPath = ".agents/guidance/old%20guide.md";
    private const string CodePath = "src/Order.cs";

    [Fact(DisplayName = "Route Remove keeps the words of a comment in Markdown and names a comment in code without editing it")]
    public async Task CommentLinks()
    {
        using var workspace = RouteRemoveIntegrationWorkspace.Create("route-remove-comment-links");
        var code = $"// {SourceCommentLinkReader.OpenForgePascalMarker} {OldPath}#part why the order matters\nclass Order {{}}\n";
        workspace.WriteText(CodePath, code);
        workspace.WriteText("comments.md", $"# Comments\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} {OldPath} the reason lives there -->\nText <!-- {SourceCommentLinkReader.RuneMarker} {OldPath} -->stays.\n");

        var (exitCode, output) = await RunAsync(workspace, "route", "remove", RouteRemoveIntegrationWorkspace.LeafId, "--automatic", "--format", "json");

        Assert.Equal(2, exitCode);
        Assert.False(File.Exists(workspace.Combine(RouteRemoveIntegrationWorkspace.LeafPath)));
        Assert.Equal(code, workspace.ReadText(CodePath));
        Assert.Equal("# Comments\n\n<!-- the reason lives there -->\nText stays.\n", workspace.ReadText("comments.md"));
        using var report = JsonDocument.Parse(output);
        var finding = Assert.Single(report.RootElement.GetProperty("findings").EnumerateArray());
        Assert.Equal((RouteRemoveFindingCodes.CommentRemains, CodePath),
            (finding.GetProperty("code").GetString(), finding.GetProperty("subject").GetProperty("path").GetString()));
    }

    [Theory(DisplayName = "Links and comments that share a line all go, and every other word stays")]
    [InlineData($"See <!-- {SourceCommentLinkReader.RuneMarker} {OldPath} why --> [the guide](\n{OldPath}) and keep the invoices.\n\nNotes.\n", "See <!-- why --> the guide and keep the invoices.\n\nNotes.\n")]
    [InlineData($"See [the guide](\n{OldPath}) <!-- {SourceCommentLinkReader.RuneMarker} {OldPath} why --> and keep the invoices.\n\nNotes.\n", "See the guide <!-- why --> and keep the invoices.\n\nNotes.\n")]
    [InlineData($"[One](\n{OldPath}) and [two](\n{OldPath}) and [three]({OldPath}) end.\n\nNotes.\n", "One and two and three end.\n\nNotes.\n")]
    public async Task SharedLines(string document, string expected)
    {
        using var workspace = RouteRemoveIntegrationWorkspace.Create("route-remove-shared-lines");
        workspace.WriteText("shared.md", document);

        var (exitCode, _) = await RunAsync(workspace, "route", "remove", RouteRemoveIntegrationWorkspace.LeafId, "--automatic");

        Assert.Equal(0, exitCode);
        Assert.Equal(expected, workspace.ReadText("shared.md"));
    }

    [Fact(DisplayName = "Doctor and Repair treat a link to a removed document as an ordinary broken link and ask for the same edit")]
    public async Task RemovedTarget()
    {
        using var workspace = RouteRemoveIntegrationWorkspace.Create("route-remove-comment-after");
        workspace.WriteText(CodePath, $"// {SourceCommentLinkReader.OpenForgeMarker} {OldPath} why\n");
        await RunAsync(workspace, "route", "remove", RouteRemoveIntegrationWorkspace.LeafId, "--automatic");

        var doctor = await RunAsync(workspace, "doctor");
        var repair = await RunAsync(workspace, "repair", "--dry-run");

        const string edit = $"Update or remove this link in {CodePath} at line 1, column";
        Assert.Contains(edit, doctor.Output, StringComparison.Ordinal);
        Assert.Contains(edit, repair.Output, StringComparison.Ordinal);
    }

    [Theory(DisplayName = "A broken link to another place doesn't stop a removal and stays as it is")]
    [InlineData("src/gone.ts"), InlineData(".agents/guidance/never-there.md")]
    public async Task UnrelatedBrokenLink(string target)
    {
        using var workspace = RouteRemoveIntegrationWorkspace.Create("route-remove-unrelated-link");
        workspace.WriteText("outside.md", $"See [gone]({target}) and [the guide]({OldPath}).\n");

        var (exitCode, _) = await RunAsync(workspace, "route", "remove", RouteRemoveIntegrationWorkspace.LeafId, "--automatic");

        Assert.Equal(0, exitCode);
        Assert.Equal($"See [gone]({target}) and the guide.\n", workspace.ReadText("outside.md"));
    }

    [Fact(DisplayName = "Removing from a registered folder edits the comments inside it and names the ones outside")]
    public async Task RegisteredFolder()
    {
        using var workspace = new RouteRemoveOutsideWorkspace();
        const string outsidePath = "outside.md";
        var outside = $"<!-- {SourceCommentLinkReader.OpenForgeMarker} {RouteRemoveOutsideWorkspace.Leaf} why -->\n";
        workspace.Inner.WriteText(outsidePath, outside);
        workspace.Inner.WriteText(RouteRemoveOutsideWorkspace.Survivor, $"# Keep\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} ./old.md why -->\n");

        var result = await workspace.Execute(mode: RouteRemoveMode.Apply);

        Assert.Equal(CliSemanticStatus.Attention, result.Status);
        var finding = Assert.Single(result.Findings);
        Assert.Equal((RouteRemoveFindingCode.CommentRemains, outsidePath), (finding.Code, finding.Target));
        Assert.Equal(outside, workspace.Inner.ReadText(outsidePath));
        Assert.Equal("# Keep\n\n<!-- why -->\n", workspace.Inner.ReadText(RouteRemoveOutsideWorkspace.Survivor));
    }

    private static async Task<(int ExitCode, string Output)> RunAsync(RouteRemoveIntegrationWorkspace workspace, params string[] arguments)
    {
        var output = new StringWriter();
        var completion = await workspace.RunAsync(arguments, output, new StringWriter());
        return (completion.ExitCode, output.ToString());
    }
}
