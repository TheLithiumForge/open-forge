using System.Text.Json;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Repair;

[Trait("Feature", "repair"), Trait("Evidence", "Integration"), Trait("Boundary", "Host")]
public sealed class RepairChosenLinkIntegrationTests
{
    private const string AutomaticPath = "src/automatic.cs";
    private const string ChoicePath = "src/choice.cs";
    private const string HandEditPath = "src/hand-edit.cs";
    private const string BrokenDestination = ".agents/guidance/gone.md#moved-rule";
    private const string NewDestination = ".agents/guidance/guide.md#moved-rule";
    private const string CommentStart = "// ";
    private static readonly string Marker = SourceCommentLinkReader.OpenForgeMarker;

    [Theory(DisplayName = "The command after a preview of one chosen link changes exactly that link, and the next step repairs the rest"),
        InlineData("{0}@1:{1}", false), InlineData("./{0}:1:{1}", true)]
    public async Task SuggestedCommandKeepsTheChoice(string location, bool linkStart)
    {
        using var workspace = await SeedAsync();
        WriteComment(workspace, AutomaticPath, ".agents/guidance/guide.md#MOVED-RULE");
        WriteComment(workspace, ChoicePath, BrokenDestination);
        var before = workspace.SnapshotHashes();
        var column = CommentStart.Length + 1 + (linkStart ? 0 : Marker.Length + 1);
        var preview = await CliHostCapture.RunAsync(["repair", "--relink", string.Format(null, location, ChoicePath, column),
            BrokenDestination, NewDestination, "--dry-run", "--format", "json"], workspace.Path);

        using var shown = JsonDocument.Parse(preview.Output);
        Assert.Equal([ChoicePath], Paths(shown, "repairs"));
        Assert.Equal(before, workspace.SnapshotHashes());
        var command = shown.RootElement.GetProperty("next").GetProperty("command").GetString() ?? string.Empty;
        var applied = await CliHostCapture.RunAsync([.. command.Split(' ').Skip(1).Select(word => word.Trim('\''))], workspace.Path);

        using var result = JsonDocument.Parse(applied.Output);
        Assert.Equal([ChoicePath], Paths(result, "repairs"));
        Assert.Equal(Comment(NewDestination), File.ReadAllText(workspace.Combine(ChoicePath)));
        Assert.Equal(before[AutomaticPath], workspace.SnapshotHashes()[AutomaticPath]);
        Assert.Equal("automatic", Assert.Single(result.RootElement.GetProperty("data").GetProperty("remaining").EnumerateArray()).GetProperty("kind").GetString());
        Assert.Equal("open-forge repair --automatic", result.RootElement.GetProperty("next").GetProperty("command").GetString());
    }

    [Fact(DisplayName = "A preview without a selection shows the automatic repairs and the open choices in text and JSON")]
    public async Task PreviewWithoutSelection()
    {
        using var workspace = await SeedAsync();
        WriteComment(workspace, AutomaticPath, ".agents/guidance/guide.md#MOVED-RULE");
        WriteComment(workspace, ChoicePath, BrokenDestination);
        var before = workspace.SnapshotHashes();
        var text = await CliHostCapture.RunAsync(["repair", "--dry-run"], workspace.Path);
        var json = await CliHostCapture.RunAsync(["repair", "--dry-run", "--format", "json"], workspace.Path);

        using var shown = JsonDocument.Parse(json.Output);
        Assert.Equal(2, json.ExitCode);
        Assert.Equal(json.ExitCode, text.ExitCode);
        Assert.Equal([AutomaticPath], Paths(shown, "repairs"));
        Assert.Equal([ChoicePath], Paths(shown, "remaining"));
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Fact(DisplayName = "A broken link without a possible target ends with the edit to make, not with another command")]
    public async Task HandEditEndsTheSearch()
    {
        using var workspace = await SeedAsync();
        WriteComment(workspace, HandEditPath, ".agents/guidance/guide.md#nowhere");
        foreach (var command in new[] { "doctor", "repair" })
        {
            var run = await CliHostCapture.RunAsync([command, "--format", "json", .. command == "repair" ? ["--automatic"] : Array.Empty<string>()], workspace.Path);

            using var result = JsonDocument.Parse(run.Output);
            Assert.Equal(2, run.ExitCode);
            Assert.NotEqual("command", result.RootElement.GetProperty("next").GetProperty("kind").GetString());
        }
    }

    private static string[] Paths(JsonDocument result, string property)
        => [.. result.RootElement.GetProperty("data").GetProperty(property).EnumerateArray().Select(item => item.GetProperty("path").GetString() ?? string.Empty)];

    private static string Comment(string destination) => $"{CommentStart}{Marker} {destination} explains this\n";

    private static void WriteComment(TemporaryWorkspace workspace, string path, string destination) => workspace.WriteText(path, Comment(destination));

    private static async Task<TemporaryWorkspace> SeedAsync()
    {
        var workspace = TemporaryWorkspace.Create("repair-chosen-link");
        workspace.WriteText("AGENTS.md", "Read `.agents/loader.md`.\n");
        workspace.WriteText(".agents/loader.md", "# Open Forge Loader\n\n## Axioms\n\n- Follow the selected rules.\n\n## Entries\n\n- [Guidance](guidance/_guidance.md) - #Guidance\n");
        workspace.WriteText(".agents/guidance/_guidance.md", Note("Guidance", "# Guidance\n\n## Axioms\n\n- inherited - No local axioms; loaded ancestor axioms remain active.\n\n## Entries\n\n"));
        workspace.WriteText(".agents/guidance/guide.md", Note("Guide", "# Guide\n\n## Moved rule\n\nThe rule.\n"));
        Assert.Equal(0, (await CliHostCapture.RunAsync(["index"], workspace.Path)).ExitCode);
        return workspace;
    }

    private static string Note(string description, string body) => OpenForgeDocumentSeed.Metadata(description, ["Guidance"], body);
}
