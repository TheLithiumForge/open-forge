using System.Text.Json;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Context;

public sealed class ContextCatalogueConditionsIntegrationTests
{
    [Trait("Boundary", "Host")]
    [Theory(DisplayName = "Context reads a folder's file conditions from its catalogue and not from a page beside it"), Trait("Feature", "context"), Trait("Evidence", "Integration")]
    [InlineData("src/Order.cs", true), InlineData("tests/OrderTests.cs", false)]
    public async Task ConditionsComeFromTheCatalogue(string file, bool applies)
    {
        using var workspace = CreateWorkspace();
        var before = workspace.SnapshotHashes();

        var result = await CliHostCapture.RunAsync(
            ["context", "--for", file, "--content=metadata", "--format", "json"],
            workspace.Path);

        Assert.Equal(0, result.ExitCode);
        using var document = JsonDocument.Parse(result.Output);
        var sources = document.RootElement.GetProperty("data").GetProperty("sources").EnumerateArray()
            .Select(source => source.GetProperty("path").GetString())
            .ToArray();
        Assert.Equal(applies, sources.Contains(".agents/products/child/_child.md"));
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    private static TemporaryWorkspace CreateWorkspace()
    {
        var workspace = TemporaryWorkspace.Create("context-catalogue-conditions");
        try
        {
            workspace.WriteText("AGENTS.md", "# Workspace\n\nRead `.agents/loader.md`.\n");
            workspace.WriteText(
                ".agents/loader.md",
                "# Loader\n\n## Entries\n\n- [Nested](products/child/_child.md) - #LoadNow\n");
            workspace.WriteText(
                ".agents/products/_products.md",
                Document("Products", ["Project"], ["src/**/*.cs"], []));
            workspace.WriteText(
                ".agents/products/index.md",
                Document("Page beside the catalogue", ["Project"], ["tests/**/*.cs"], []));
            workspace.WriteText(
                ".agents/products/child/_child.md",
                Document(
                    "Child",
                    ["Project"],
                    ["src/**/*.cs"],
                    ["- [Leaf](leaf.md)"]));
            workspace.WriteText(
                ".agents/products/child/leaf.md",
                Document("Leaf", ["Rule"], null, []));
            return workspace;
        }
        catch
        {
            workspace.Dispose();
            throw;
        }
    }

    private static string Document(
        string description,
        IReadOnlyList<string> tags,
        IReadOnlyList<string>? applyTo,
        IReadOnlyList<string> entries)
    {
        var tagsText = string.Join(", ", tags);
        var applyToLine = applyTo is { Count: > 0 }
            ? $"  applyTo: [{string.Join(", ", applyTo.Select(pattern => $"\"{pattern}\""))}]\n"
            : string.Empty;
        var entryLines = entries.Count == 0
            ? string.Empty
            : $"\n## Entries\n\n{string.Join('\n', entries)}\n";
        return $"---\nopen-forge:\n  description: {description}\n  tags: [{tagsText}]\n{applyToLine}---\n# {description}\n{entryLines}";
    }
}
