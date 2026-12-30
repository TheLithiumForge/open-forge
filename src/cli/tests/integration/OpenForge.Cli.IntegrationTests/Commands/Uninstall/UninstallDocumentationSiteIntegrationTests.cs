using System.Text;
using OpenForge.Cli.Core.Commands.Index;
using OpenForge.Cli.Core.Commands.Install.Shared.Configuration;
using OpenForge.Cli.Core.Commands.Shared.RouteScaffolding;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Commands.Uninstall;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

// Somebody connects the folder of their documentation site, works with Open Forge for a while and takes it out again.
// Git must then show only what they wrote themselves.
public sealed class UninstallDocumentationSiteIntegrationTests
{
    private const string Docs = "docs";
    private const string Edited = Docs + "/guide.md";
    private const string Tagged = Docs + "/api.md";
    private const string OwnLine = "\nWritten while Open Forge was installed.\n";
    private const string Readme = Docs + "/README.md";
    private const string Handbook = "# Handbook\r\n\r\nWelcome.\r\n";
    private const string Unclear = Docs + "/about.md";

    private static readonly Dictionary<string, string> Pages = new(StringComparer.Ordinal)
    {
        [Edited] = "# Guide\n\nStart here.\n",
        [Docs + "/windows.md"] = "# Windows\r\n\r\nWith Windows line endings.\r\n",
        [Docs + "/blank.md"] = "\n# Blank\n\nStarts with an empty line.\n",
        [Docs + "/mark.md"] = "\uFEFF# Mark\n\nStarts with a byte order mark.\n",
        [Docs + "/intro.md"] = "---\ntitle: Intro\nsidebar_position: 1\n---\n\n# Intro\n",
        [Docs + "/setup/install.md"] = "# Install",
        [Docs + "/teams/README.md"] = "# Teams\n\nWho does what.\n\n## Contact\n\nAsk Mia.\n",
        [Docs + "/teams/design.md"] = "# Design\n",
        [Tagged] = "---\ntitle: API\ntags:\n  - release notes\n  - API v2\n---\n\n# API\n",
        // Open Forge can't read this description, so it lists the page nowhere and leaves its tags alone too.
        [Unclear] = "---\ntitle: About\ntags: [how to]\ndescription: [some, values]\n---\n\n# About\n",
    };

    [Theory(DisplayName = "Uninstall with strip metadata gives the pages of a documentation site back as the user wrote them, whichever page lists the folder"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData(null)]
    [InlineData(Readme)]
    [InlineData(Docs + "/index.md")]
    public async Task PagesComeBackAsWritten(string? list)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-documentation-site");
        var pages = new Dictionary<string, string>(Pages, StringComparer.Ordinal);
        if (list is not null) pages.Add(list, Handbook);
        foreach (var (path, text) in pages)
        {
            workspace.Write(path, text);
        }

        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Incomplete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity])).Status);
        Assert.Equal([Tagged, Unclear], pages.Keys.Where(path => workspace.ReadBytes(path).SequenceEqual(Encoding.UTF8.GetBytes(pages[path]))));
        workspace.Write(Edited, workspace.Read(Edited) + OwnLine);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var expected = new Dictionary<string, string>(pages, StringComparer.Ordinal) { [Edited] = pages[Edited] + OwnLine };
        Assert.All(expected, page => Assert.Equal(Encoding.UTF8.GetBytes(page.Value), workspace.ReadBytes(page.Key)));
        Assert.Equal(expected.Keys.Order(StringComparer.Ordinal), Directory.GetFiles(workspace.Combine(Docs), "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(workspace.Path, file).Replace(Path.DirectorySeparatorChar, '/')).Order(StringComparer.Ordinal));
        Assert.Equal([(StripFindingCode.FrontmatterKept, Unclear), (StripFindingCode.TagsKept, Tagged)], result.Findings.Select(finding => (finding.Code, finding.Path!)));
    }

    [Fact(DisplayName = "Uninstall never edits or moves what index leaves out of a connected folder"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task IgnoredPagesStay()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-ignored-pages");
        const string Page = "---\ndescription: Not for Open Forge\n---\n# Page\n";
        string[] ignored = [Docs + "/private/staff.md", Docs + "/node_modules/tool/README.md"];
        workspace.Write(InstallIgnoreSection.Path, "docs/private/\n");
        workspace.Write(Docs + "/api/rest.md", Page);
        foreach (var path in ignored) workspace.Write(path, Page);
        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], flatten: Docs));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.All(ignored, path => Assert.Equal(Page, workspace.Read(path)));
        Assert.Equal("# Page\n", workspace.Read(Docs + "/rest.md"));
        Assert.Equal([Docs + "/rest.md"], Assert.Single(result.OwnFiles).Paths);
    }

    [Fact(DisplayName = "A README always stays. Its list stays too once the user added a line, unless they name the file"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task ReadmeKeepsAListWithAnOwnLine()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-readme-list");
        const string Setup = Docs + "/setup/README.md";
        const string Renamed = Docs + "/old/README.md";
        workspace.Write(Readme, Handbook);
        workspace.Write(Setup, "# Setup\n");
        workspace.Write(Docs + "/setup/install.md", "# Install\n");
        workspace.Write(Docs + "/guides/release.md", "# Release\n");
        workspace.Write(Renamed, $"---\ndescription: Old\ntags: [Docs]\n---\n# Old\n\n{RouteScaffoldComposer.AxiomsHeading}\n\n{RouteScaffoldComposer.InheritedAxiomsMarker}\n\n## Entries\n");
        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity])).Status);
        var edited = workspace.Read(Readme) + "- Ask Mia before you publish.\r\n";
        workspace.Write(Readme, edited);

        var named = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata], flatten: Docs) with { RemoveEdited = [Readme] });
        Assert.Equal((CliSemanticStatus.Complete, Handbook), (named.Status, workspace.ReadExport(Readme)));
        Assert.Equal([Readme, Docs + "/install.md", Renamed, Docs + "/release.md", Setup], workspace.ExportFiles());

        var (completion, output, _) = await workspace.RunWithOutputAsync([UninstallDefinitions.CommandIdentity, UninstallDefinitions.Automatic.Name]);
        Assert.Equal(CliSemanticStatus.Complete, completion.Status);
        Assert.Contains($"  rewrite   {Setup}  (only the Entries section goes, the rest stays)", output, StringComparison.Ordinal);
        Assert.Contains($"  the list in {Readme} because it has a line under Entries that Open Forge wouldn't write", output, StringComparison.Ordinal);
        Assert.Contains($"Delete the list in {Readme} by hand if you don't need it.", output, StringComparison.Ordinal);
        Assert.Contains($"1 link leads to a file or folder that uninstall removes: 1 in '{Readme}'.", output, StringComparison.Ordinal);
        Assert.Equal((edited, "# Setup\n"), (workspace.Read(Readme), workspace.Read(Setup)));
        Assert.True(workspace.Exists(Renamed));
        Assert.False(workspace.Exists(Docs + "/guides/_guides.md"));
    }

    [Theory(DisplayName = "A line the user wrote stays in their README, unless index gave its words to the page"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData("- [Who does what](teams/README.md)", Readme, "- [Who does what](teams/README.md)\n")]
    [InlineData("- [Always test the release](release.md) - #LoadNow", Docs + "/release.md", "description: Always test the release\n")]
    public async Task UsersWordsStay(string line, string file, string words)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-readme-words");
        workspace.Write(Readme, $"# Handbook\n\n## Entries\n\n{line}\n");
        workspace.Write(Docs + "/release.md", "# Release\n");
        workspace.Write(Docs + "/teams/README.md", "# Teams\n");
        workspace.Write(Docs + "/teams/design.md", "# Design\n");
        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity])).Status);

        // Without its metadata the page loses the words too, so the plan says that before anything happens.
        var plan = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], dryRun: true));
        Assert.Equal(file == Readme ? [] : [$"Some descriptions are only in the list of '{Readme}' and in the metadata of the pages. Both go. Copy the list first if you want to keep them."],
            plan.Findings.Where(finding => finding.Code == StripFindingCode.LastDescriptions).Select(finding => finding.Message));
        Assert.DoesNotContain((await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata], dryRun: true))).Findings, finding => finding.Code == StripFindingCode.LastDescriptions);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.DoesNotContain(result.Findings, finding => finding.Code == StripFindingCode.LastDescriptions);
        Assert.Contains(words, workspace.Read(file), StringComparison.Ordinal);
        Assert.Equal(file == Readme, result.Kept.Any(kept => kept is { Path: Readme, Reason: StripKeptReason.OwnEntries }));
    }
}
