using OpenForge.Cli.IntegrationTests.Commands.Install;
using OpenForge.Cli.IntegrationTests.Hosting;

namespace OpenForge.Cli.IntegrationTests.Commands.Index;

[Trait("Feature", "index-command"), Trait("Evidence", "Integration"), Trait("Boundary", "Host")]
public sealed class IndexOwnListIntegrationTests
{
    private const string List = "docs/_docs.md";

    [Fact(DisplayName = "What a person's list loads still loads after index, and the list keeps their lines")]
    public async Task OwnListKeepsLoading()
    {
        using var site = InstallOperationWorkspace.Create("own-list");
        string[] rows =
        [
            "- [Always test the release](release.md) - #LoadNow",
            "- [Only for C#](rules.md) - #LoadNow - applies to `src/**`",
            "- [Setup guide](setup.md)",
        ];
        string[] own =
        [
            "- Nurse on call is Ann.",
        ];
        site.WriteText(List, "# Local rules\n\n## Entries\n\n" + string.Join('\n', [.. rows, .. own]) + "\n");
        foreach (var page in new[] { "release", "rules", "setup" }) site.WriteText($"docs/{page}.md", $"# Page {page}\n\nMARKER {page}\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        var before = await Loaded();
        Assert.Equal(["release", "rules"], before);

        await Execute(site, "route", "create", "./docs/new.md", "--description", "New", "--tag", "Docs");
        Assert.All(rows.Concat(own), line => Assert.Contains(line, Lines()));
        await Execute(site, "index");
        Assert.Equal(before, await Loaded());
        Assert.All(rows[..2].Concat(own).Append(rows[2] + " - #Workspace"), line => Assert.Contains(line, Lines()));
        Assert.StartsWith("---\ndescription: Only for C#\ntags: [LoadNow]\napplyTo: [\"src/**\"]\n---\n", File.ReadAllText(site.Combine("docs/rules.md")), StringComparison.Ordinal);

        var indexed = site.SnapshotHashes();
        await Execute(site, "index");
        await Execute(site, "doctor");
        await Execute(site, "status");
        Assert.Equal(indexed, site.SnapshotHashes());
        File.Delete(site.Combine("docs/new.md"));

        string[] Lines() => File.ReadAllLines(site.Combine(List));
        async Task<string[]> Loaded()
        {
            var context = await Execute(site, "context", "./" + List, "--for", "src/app.cs");
            return [.. context.Split('\n').Where(line => line.StartsWith("MARKER ", StringComparison.Ordinal)).Select(line => line[7..].TrimEnd('\r')).Order(StringComparer.Ordinal)];
        }
    }

    [Fact(DisplayName = "A first Install keeps every line of a person's own list, and index lists their page the same way")]
    public async Task FirstInstallKeepsOwnList()
    {
        using var site = InstallOperationWorkspace.Create("own-category-list");
        const string list = ".agents/guidance/_guidance.md";
        const string row = "- [Always test the release](release.md) - #LoadNow";
        const string own = "# My guidance\n\n## Entries\n\n" + row + "\n- Nurse on call is Ann.\n- [First call Joe on 1234](https://example.invalid/joe)\n\n"
            + "Also page Sid even after 10.\n\n## Emergencies\n\nNotify the team.\n";
        site.WriteText(list, own);
        site.WriteText(".agents/guidance/release.md", "# Release\n");

        await Execute(site, "install", "--automatic");
        Assert.Equal(own, File.ReadAllText(site.Combine(".agents/guidance/_guidance.overwrite.md")));
        await Execute(site, "index");
        Assert.Contains(row, File.ReadAllLines(site.Combine(list)));
        Assert.Equal(own, File.ReadAllText(site.Combine(".agents/guidance/_guidance.overwrite.md")));
        await Execute(site, "doctor");
    }

    [Fact(DisplayName = "Index says when a page's own metadata takes a required tag or a condition from its line")]
    public async Task PageMetadataWinsAndIsNamed()
    {
        using var site = InstallOperationWorkspace.Create("own-list-metadata");
        site.WriteText(List, "# Local rules\n\n## Entries\n\n- [Always test](release.md) - #LoadNow - applies to `src/**`\n- [Plain](plain.md) - #Team\n");
        foreach (var page in new[] { "release", "plain" }) site.WriteText($"docs/{page}.md", $"---\ndescription: Page {page}\ntags: [Docs]\n---\n# Page\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");

        var preview = await Execute(site, "index", "--dry-run");
        var index = await Execute(site, "index");
        const string lost = " #LoadNow and \"applies to src/**\", but the page's own metadata wins. To keep that, add LoadNow to its tags and applyTo: [\"src/**\"].";
        Assert.Contains("docs/release.md  its line has" + lost, preview, StringComparison.Ordinal);
        Assert.Contains("docs/release.md  its line had" + lost, index, StringComparison.Ordinal);
        Assert.DoesNotContain("docs/plain.md  its line", index, StringComparison.Ordinal);
        Assert.Contains("- [Page release](release.md) - #Docs", File.ReadAllText(site.Combine(List)), StringComparison.Ordinal);
        Assert.DoesNotContain("its line", await Execute(site, "index"), StringComparison.Ordinal);
    }

    private static async Task<string> Execute(InstallOperationWorkspace site, params string[] arguments)
    {
        var result = await CliHostCapture.RunAsync(arguments, site.PhysicalPath);
        Assert.True(result.ExitCode == 0, string.Join(' ', arguments) + "\n" + result.Error + result.Output);
        return result.Output;
    }
}
