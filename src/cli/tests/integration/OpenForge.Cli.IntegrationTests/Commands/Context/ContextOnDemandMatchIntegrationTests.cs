using System.Text.Json;
using OpenForge.Cli.Hosting;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport;
using OpenForge.Cli.TestSupport.Snapshots;

namespace OpenForge.Cli.IntegrationTests.Commands.Context;

public sealed class ContextOnDemandMatchIntegrationTests
{
    private const string Directives = ".agents/directives/_directives.md";
    private const string CSharp = ".agents/directives/csharp/_csharp.md";
    private const string Design = ".agents/directives/csharp/design.md";
    private const string Board = ".agents/directives/csharp/board.md";
    private const string WorkingFile = "src/Game/Board.cs";

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "Context lists on-demand matches in JSON and text at every detail without loading them"), Trait("Feature", "context"), Trait("Evidence", "Integration")]
    public async Task OnDemandMatchesRenderAtEveryDetail()
    {
        using var workspace = CreateWorkspace();
        var before = workspace.SnapshotHashes();
        var snapshots = new Dictionary<string, string>(StringComparer.Ordinal);

        foreach (var scope in new[] { "visible", "workspace" })
        {
            foreach (var detail in new[] { "minimal", "standard", "full", "debug" })
            {
                string[] arguments = ["--for", WorkingFile, "--on-demand-matches", scope, "--content", "paths", "--detail", detail];
                var text = await RunContextAsync(workspace, arguments);
                var json = await RunContextAsync(workspace, [.. arguments, "--format", "json"]);

                Assert.Equal(0, text.ExitCode);
                Assert.Equal(0, json.ExitCode);
                Assert.True(string.IsNullOrWhiteSpace(json.Error), json.Error);
                using var document = JsonDocument.Parse(json.Output);
                var data = document.RootElement.GetProperty("data");
                Assert.Equal("completed", document.RootElement.GetProperty("status").GetString());
                Assert.DoesNotContain(CSharp, SourcePaths(data));
                var matches = data.GetProperty("onDemandMatches").EnumerateArray().ToArray();
                string[] expected = scope == "visible" ? [CSharp] : [CSharp, Design, Board];
                Assert.Equal(expected, matches.Select(match => match.GetProperty("path").GetString()));
                Assert.All(matches, match => Assert.Equal(
                    [WorkingFile],
                    match.GetProperty("matchingPaths").EnumerateArray().Select(path => path.GetString())));
                Assert.Equal(detail != "minimal", matches[0].TryGetProperty("exposedBy", out _));
                Assert.Equal(detail != "minimal", matches[0].TryGetProperty("conditions", out _));
                snapshots.Add($"{scope}.{detail}", CommandOutputNormalization.Normalize(
                    text.Output, workspace.Path, CliBuildVersion.InformationalVersion, normalizeTextPaths: true));
                snapshots.Add($"{scope}.json.{detail}", CommandOutputNormalization.Normalize(
                    json.Output, workspace.Path, CliBuildVersion.InformationalVersion));
            }
        }

        CommandOutputSnapshot.MatchDetailSnapshot(snapshots);
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "Context reports exposure, tags and the condition chain at standard detail"), Trait("Feature", "context"), Trait("Evidence", "Integration")]
    public async Task StandardDetailReportsExposureTagsAndChain()
    {
        using var workspace = CreateWorkspace();

        var result = await RunContextAsync(
            workspace, "--for", WorkingFile, "--on-demand-matches", "workspace", "--format", "json", "--detail", "standard");

        Assert.Equal(0, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var matches = document.RootElement.GetProperty("data").GetProperty("onDemandMatches").EnumerateArray().ToArray();
        Assert.Equal(Directives, matches[0].GetProperty("exposedBy").GetString());
        Assert.Equal("directives/csharp", matches[0].GetProperty("id").GetString());
        Assert.Equal(JsonValueKind.Null, matches[1].GetProperty("exposedBy").ValueKind);
        Assert.Equal(["LoadNow", "Directive"], matches[1].GetProperty("tags").EnumerateArray().Select(tag => tag.GetString()));
        Assert.Equal(
            [CSharp, Board],
            matches[2].GetProperty("conditions").EnumerateArray().Select(condition => condition.GetProperty("source").GetString()));
    }

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "Context omits on-demand matches without for and lists none for a nonmatching path"), Trait("Feature", "context"), Trait("Evidence", "Integration")]
    public async Task FieldFollowsSuppliedWorkingPaths()
    {
        using var workspace = CreateWorkspace();

        var withoutFor = await RunContextAsync(workspace, "--on-demand-matches", "workspace", "--format", "json");
        var nonmatching = await RunContextAsync(workspace, "--for", "docs/guide.md", "--format", "json");

        Assert.Equal(0, withoutFor.ExitCode);
        Assert.Equal(0, nonmatching.ExitCode);
        using var withoutDocument = JsonDocument.Parse(withoutFor.Output);
        using var nonmatchingDocument = JsonDocument.Parse(nonmatching.Output);
        Assert.False(withoutDocument.RootElement.GetProperty("data").TryGetProperty("onDemandMatches", out _));
        Assert.Equal(0, nonmatchingDocument.RootElement.GetProperty("data").GetProperty("onDemandMatches").GetArrayLength());
        var snapshots = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var detail in new[] { "minimal", "standard", "full", "debug" })
        {
            var text = await RunContextAsync(workspace, "--for", "docs/guide.md", "--content", "paths", "--detail", detail);
            Assert.Equal(0, text.ExitCode);
            snapshots.Add($"no-matches.{detail}", CommandOutputNormalization.Normalize(
                text.Output, workspace.Path, CliBuildVersion.InformationalVersion, normalizeTextPaths: true));
        }

        CommandOutputSnapshot.MatchDetailSnapshot(snapshots);
    }

    [Trait("Boundary", "Host")]
    [Fact(DisplayName = "Context excludes loaded sources and overwrite companions from on-demand matches, also with additions-only"), Trait("Feature", "context"), Trait("Evidence", "Integration")]
    public async Task LoadedSourcesAndCompanionsAreExcluded()
    {
        using var workspace = CreateWorkspace();

        var selected = await RunContextAsync(
            workspace, "directives/csharp", "--for", WorkingFile, "--on-demand-matches", "workspace", "--format", "json");
        var additions = await RunContextAsync(
            workspace, "directives/csharp", "--additions-only", "--for", WorkingFile, "--format", "json");

        Assert.Equal(0, selected.ExitCode);
        Assert.Equal(0, additions.ExitCode);
        using var selectedDocument = JsonDocument.Parse(selected.Output);
        using var additionsDocument = JsonDocument.Parse(additions.Output);
        var selectedData = selectedDocument.RootElement.GetProperty("data");
        Assert.Contains(CSharp, SourcePaths(selectedData));
        Assert.Contains(".agents/directives/csharp/_csharp.overwrite.md", SourcePaths(selectedData));
        Assert.Equal([Board], MatchPaths(selectedData));
        Assert.Equal([Board], MatchPaths(additionsDocument.RootElement.GetProperty("data")));
    }

    private static TemporaryWorkspace CreateWorkspace()
    {
        var workspace = TemporaryWorkspace.Create("context-on-demand");
        try
        {
            workspace.WriteText("AGENTS.md", "# Workspace\n\nRead `.agents/loader.md`.\n");
            workspace.WriteText(".agents/loader.md", $"# Loader\n\n## Entries\n\n{Entry("Rules", "directives/_directives.md", ["LoadNow"])}\n");
            workspace.WriteText(Directives, Document("Rules", ["LoadNow", "Directive"], null, Catalogue(
                "Rules",
                Entry("Shared rules", "shared.md", ["LoadNow"]),
                Entry("C# rules", "csharp/_csharp.md", [], "src/**/*.cs"))));
            workspace.WriteText(".agents/directives/shared.md", Document("Shared rules", ["LoadNow", "Directive"], null, "# Shared\n\nShared rule.\n"));
            workspace.WriteText(CSharp, Document("C# rules", ["Directive"], "src/**/*.cs", Catalogue(
                "C# rules",
                Entry("C# design", "design.md", ["LoadNow"]),
                Entry("Board rules", "board.md", [], "**/Board*.cs"))));
            workspace.WriteText(".agents/directives/csharp/_csharp.overwrite.md", "# Local C# rules\n\nLocal rule.\n");
            workspace.WriteText(Design, Document("C# design", ["LoadNow", "Directive"], null, "# Design\n\nDesign rule.\n"));
            workspace.WriteText(Board, Document("Board rules", ["Directive"], "**/Board*.cs", "# Board\n\nBoard rule.\n"));
            return workspace;
        }
        catch
        {
            workspace.Dispose();
            throw;
        }
    }

    private static string Catalogue(string title, params string[] entries)
        => OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
        {
            Entries = string.Join('\n', entries),
            Prefix = $"# {title}",
        });

    private static string Document(string description, IReadOnlyList<string> tags, string? applyTo, string body)
    {
        var applyToLine = applyTo is null ? string.Empty : $"  applyTo: [\"{applyTo}\"]\n";
        return $"---\nopen-forge:\n  description: {description}\n  tags: [{string.Join(", ", tags)}]\n{applyToLine}---\n{body}";
    }

    private static string Entry(string label, string target, IReadOnlyList<string> tags, string? applyTo = null)
    {
        var tagSuffix = tags.Count > 0 ? $" - {string.Join(' ', tags.Select(tag => $"#{tag}"))}" : string.Empty;
        var applyToSuffix = applyTo is null ? string.Empty : $" - applies to `{applyTo}`";
        return $"- [{label}]({target}){tagSuffix}{applyToSuffix}";
    }

    private static Task<CliHostCaptureResult> RunContextAsync(TemporaryWorkspace workspace, params string[] arguments)
        => CliHostCapture.RunAsync(["context", .. arguments], workspace.Path);

    private static string[] SourcePaths(JsonElement data)
        => data.GetProperty("sources").EnumerateArray().Select(source => source.GetProperty("path").GetString()!).ToArray();

    private static string[] MatchPaths(JsonElement data)
        => data.GetProperty("onDemandMatches").EnumerateArray().Select(match => match.GetProperty("path").GetString()!).ToArray();
}
