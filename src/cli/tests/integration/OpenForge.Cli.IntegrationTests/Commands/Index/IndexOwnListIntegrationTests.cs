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
            "- [How to set up](setup.md)",
            "- [Test plan](test-plan.txt) - #LoadNow",
            "- [Ship](release.md) - ask in #releases first",
            "- Nurse on call is Ann.",
        ];
        site.WriteText(List, "# Local rules\n\n## Entries\n\n" + string.Join('\n', [.. rows, .. own]) + "\n");
        foreach (var page in new[] { "release", "rules", "setup" }) site.WriteText($"docs/{page}.md", $"# Page {page}\n\nMARKER {page}\n");
        site.WriteText("docs/test-plan.txt", "MARKER plan\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        var before = await Loaded();
        Assert.Equal(["plan", "release", "rules"], before);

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

    [Fact(DisplayName = "Index joins several lines for one page, so it loads for every file that one of them names")]
    public async Task LinesForOnePageCountTogether()
    {
        using var site = InstallOperationWorkspace.Create("own-list-several-lines");
        site.WriteText(List, "# Local rules\n\n## Entries\n\n- [Before you ship](release.md) - #LoadNow - applies to `src/**`\n- [Before you change the API](release.md) - #KeepInMind - applies to `api/**`\n"
            + "- [Ask first](ask.md) - #LoadNow - applies to `src/**`\n- [Ask always](ask.md) - #LoadNow\n");
        foreach (var page in new[] { "release", "ask" }) site.WriteText($"docs/{page}.md", $"# Page\n\nMARKER {page}\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");

        Assert.DoesNotContain("  its line", await Execute(site, "index"), StringComparison.Ordinal);
        foreach (var (file, pages) in new[] { ("src/app.cs", "ask release"), ("api/app.cs", "ask release"), ("test/app.cs", "ask") }) Assert.Equal(pages, await Loaded(file));
        Assert.EndsWith("## Entries\n\n- [Ask first](ask.md) - #LoadNow\n- [Before you ship](release.md) - #LoadNow #KeepInMind - applies to `api/**`, `src/**`\n", File.ReadAllText(site.Combine(List)), StringComparison.Ordinal);
        Assert.Contains("Nothing to do.", await Execute(site, "index"), StringComparison.Ordinal);

        async Task<string> Loaded(string file)
        {
            var context = await Execute(site, "context", "./" + List, "--for", file);
            return string.Join(' ', context.Split('\n').Where(line => line.StartsWith("MARKER ", StringComparison.Ordinal)).Select(line => line[7..].TrimEnd('\r')).Order(StringComparer.Ordinal));
        }
    }

    [Fact(DisplayName = "Index says when a page's own metadata changes when its line loaded it")]
    public async Task PageMetadataWinsAndIsNamed()
    {
        using var site = InstallOperationWorkspace.Create("own-list-metadata");
        const string kept = "- [Ask Ann before you deploy](deploy.md)";
        (string Page, string Line, string Metadata, string? Lost)[] pages =
        [
            ("release", " - #LoadNow - applies to `src/**`", "tags: [Docs]", " #LoadNow and \"applies to src/**\", but the page's own metadata wins. To keep that, add LoadNow to its tags and add applyTo: [\"src/**\"]."),
            ("replaced", " - #LoadNow - applies to `src/*.ts`", "tags: [LoadNow]\napplyTo: ['*.json']", " \"applies to src/*.ts\", but the page's own metadata wins. To keep that, add \"src/*.ts\" to its applyTo."),
            ("partly", " - #LoadNow - applies to `lib/**`, `src/**`", "tags: [LoadNow]\napplyTo: ['src/**']", " \"applies to lib/**\", but the page's own metadata wins. To keep that, add \"lib/**\" to its applyTo."),
            ("limited", " - #LoadNow", "tags: [LoadNow]\napplyTo: ['*.json']", " no condition, but the page's own metadata wins. To keep that, remove its applyTo."),
            ("plain", " - #Team", "tags: [Docs]", null),
            ("wider", " - #LoadNow - applies to `src/**`", "tags: [LoadNow]\napplyTo: ['lib/**', 'src/**']", null),
        ];
        site.WriteText(List, "# Local rules\n\n## Entries\n\n" + string.Concat(pages.Select(page => $"- [My words]({page.Page}.md){page.Line}\n")) + kept + "\n");
        site.WriteText("docs/deploy.md", "---\ntags: [how to]\n---\n# Deploy\n");
        foreach (var (page, _, metadata, _) in pages) site.WriteText($"docs/{page}.md", $"---\ndescription: Page {page}\n{metadata}\n---\n# Page\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");

        Assert.Contains("{\"path\":\"docs/limited.md\",\"tags\":[],\"applyTo\":[],\"everyFile\":true}", await Execute(site, "index", "--dry-run", "--format", "json"), StringComparison.Ordinal);
        var preview = await Execute(site, "index", "--dry-run");
        var index = await Execute(site, "index");
        Assert.All(pages, page =>
        {
            Assert.Equal(page.Lost is not null, index.Contains($"docs/{page.Page}.md  its line", StringComparison.Ordinal));
            if (page.Lost is null) return;
            Assert.Contains($"docs/{page.Page}.md  its line has{page.Lost}", preview, StringComparison.Ordinal);
            Assert.Contains($"docs/{page.Page}.md  its line had{page.Lost}", index, StringComparison.Ordinal);
        });
        Assert.Contains("- [Page release](release.md) - #Docs", File.ReadAllText(site.Combine(List)), StringComparison.Ordinal);
        Assert.Contains(kept, File.ReadAllLines(site.Combine(List)));
        await Execute(site, "doctor");
        Assert.DoesNotContain("its line", await Execute(site, "index"), StringComparison.Ordinal);
    }

    [Fact(DisplayName = "A text file or a PDF in the list stops no command, and the folder's pages are listed beside it")]
    public async Task LinkedFilesStayInTheList()
    {
        using var site = InstallOperationWorkspace.Create("own-list-files");
        const string files = "- [Test plan](test-plan.txt) - #LoadNow\n- [Manual](manual.pdf)\n";
        site.WriteText(List, "# Docs\n\n## Entries\n\n" + files);
        site.WriteText("docs/test-plan.txt", "MARKER plan\n");
        site.WriteText("docs/manual.pdf", "%PDF\0");
        site.WriteText("docs/page.md", "# Page\n");
        foreach (var arguments in new string[][]
        {
            ["install", "--automatic"], ["route", "include", "docs"], ["index"], ["index", "./docs/page.md"],
            ["doctor"], ["status"], ["route", "list"], ["repair", "--automatic"],
        }) await Execute(site, arguments);
        Assert.EndsWith("- [Page](page.md) - #Workspace\n" + files, File.ReadAllText(site.Combine(List)), StringComparison.Ordinal);
        Assert.Contains("MARKER plan", await Execute(site, "context", "./" + List), StringComparison.Ordinal);
        var direct = await CliHostCapture.RunAsync(["index", "./docs/test-plan.txt"], site.PhysicalPath);
        Assert.Contains("docs/test-plan.txt isn't a Markdown file, so there's nothing for Index to write in it", direct.Output + direct.Error, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "Index keeps a line whose condition nobody can read, and Doctor names it")]
    public async Task UnreadableConditionIsNamed()
    {
        using var site = InstallOperationWorkspace.Create("own-list-unreadable");
        const string line = "- [Old wiki](../wiki/notes.md) - #LoadNow - applies to `../secret`";
        site.WriteText(List, "# Local rules\n\n## Entries\n\n" + line + "\n");
        site.WriteText("wiki/notes.md", "# Notes\n");
        site.WriteText("docs/setup.md", "# Setup\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        for (var run = 0; run < 2; run++) await Execute(site, "index");
        Assert.Contains(line, File.ReadAllLines(site.Combine(List)));
        var doctor = await CliHostCapture.RunAsync(["doctor"], site.PhysicalPath);
        Assert.Equal(2, doctor.ExitCode);
        Assert.Contains("docs/_docs.md has a line under Entries that can't be read, so nothing in that list loads by itself.", doctor.Output, StringComparison.Ordinal);
        Assert.Contains(line, doctor.Output, StringComparison.Ordinal);
    }

    [Theory(DisplayName = "Index and Doctor agree about links that aren't a plain page")]
    [InlineData(List), InlineData(".agents/guidance/_guidance.md")]
    public async Task OwnLinksAreNoRows(string list)
    {
        using var site = InstallOperationWorkspace.Create("own-links");
        var folder = list[..list.LastIndexOf('/')];
        string[] own =
        [
            "- [Steps](guide.md#steps)",
            "- [Today](guide.md \"Monday\")",
            "- [Mail us](mailto:team@example.invalid)",
            "- [Plan](plan.txt)",
            "- [Spaces](<my page.md>)",
        ];
        site.WriteText(folder + "/guide.md", "# Guide\n\n## Steps\n");
        site.WriteText(folder + "/my page.md", "# Mine\n");
        site.WriteText(folder + "/plan.txt", "plan\n");
        if (list == List) site.WriteText(list, "# Docs\n\n## Entries\n\n");
        await Execute(site, "install", "--automatic");
        if (list == List) await Execute(site, "route", "include", "docs");
        site.ReplaceInstalledText(list, File.ReadAllText(site.Combine(list)).ReplaceLineEndings("\n")
            .Replace("## Entries\n\n", "## Entries\n\n" + string.Join('\n', own) + "\n", StringComparison.Ordinal));

        await Execute(site, "index");
        await Execute(site, "doctor");
        Assert.Contains("Nothing to do.", await Execute(site, "index"), StringComparison.Ordinal);
        Assert.All(own, line => Assert.Contains(line, File.ReadAllLines(site.Combine(list))));

        File.Delete(site.Combine(folder + "/plan.txt"));
        var doctor = await CliHostCapture.RunAsync(["doctor"], site.PhysicalPath);
        Assert.Contains("Broken link", doctor.Output, StringComparison.Ordinal);
        Assert.DoesNotContain("Entry has no file", doctor.Output, StringComparison.Ordinal);
    }

    [Theory(DisplayName = "A Git repository inside a registered folder is left alone and named once")]
    [InlineData(false), InlineData(true)]
    public async Task NestedRepositoryStaysAlone(bool submodule)
    {
        using var site = InstallOperationWorkspace.Create("nested-repository");
        string[] pages = ["docs/library/README.md", "docs/library/deep/guide.md"];
        foreach (var page in pages) site.WriteText(page, "# Library page\n");
        site.WriteText("docs/page.md", "# Page\n");
        site.WriteText(List, "# Docs\n\n## Entries\n\n- [Library guide](library/deep/guide.md)\n");
        if (submodule) site.WriteText("docs/library/.git", "gitdir: ../../.git/modules/library\n");
        else site.CreateDirectory("docs/library/.git");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");

        var index = await Execute(site, "index");
        Assert.Equal(2, index.Split("docs/library ").Length);
        Assert.Contains("docs/library  a Git repository of its own, so its files stay as they are", index, StringComparison.Ordinal);
        await Execute(site, "doctor");
        Assert.All(pages, page => Assert.Equal("# Library page\n", File.ReadAllText(site.Combine(page))));
        Assert.False(File.Exists(site.Combine("docs/library/_library.md")));
        var list = File.ReadAllText(site.Combine(List));
        Assert.Contains("(page.md)", list, StringComparison.Ordinal);
        Assert.Contains("- [Library guide](library/deep/guide.md)\n", list, StringComparison.Ordinal);
        var direct = await CliHostCapture.RunAsync(["index", "./docs/library/README.md"], site.PhysicalPath);
        Assert.Contains("docs/library is a Git repository of its own, so Index leaves docs/library/README.md alone", direct.Output + direct.Error, StringComparison.Ordinal);
    }

    [Theory(DisplayName = "A page with an Entries section of its own is no list, for Status either")]
    [InlineData("docs", "docs/README.md"), InlineData(".agents", "docs/guide.md")]
    public async Task PageWithItsOwnEntries(string mainRoot, string page)
    {
        using var site = InstallOperationWorkspace.Create("own-entries-section", mainRoot);
        const string text = "# Handbook\n\n## Entries\n\n- Own notes for later\n";
        site.WriteText(page, text);
        await Execute(site, "install", "--automatic", "--main-root", mainRoot);
        if (mainRoot != "docs") await Execute(site, "route", "include", "docs");
        await Execute(site, "index");
        await Execute(site, "status");
        await Execute(site, "doctor");
        Assert.EndsWith(text, File.ReadAllText(site.Combine(page)), StringComparison.Ordinal);
        if (mainRoot != "docs") File.Delete(site.Combine(List));
    }

    private static async Task<string> Execute(InstallOperationWorkspace site, params string[] arguments)
    {
        var result = await CliHostCapture.RunAsync(arguments, site.PhysicalPath);
        Assert.True(result.ExitCode == 0, string.Join(' ', arguments) + "\n" + result.Error + result.Output);
        return result.Output;
    }
}
