using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Workspace.Shared.Paths;
using OpenForge.Cli.IntegrationTests.Commands.Install;
using OpenForge.Cli.IntegrationTests.Commands.Route.Shared.Inclusion;
using OpenForge.Cli.IntegrationTests.Hosting;
using OpenForge.Cli.TestSupport.Contracts;

namespace OpenForge.Cli.IntegrationTests.Commands.Index;

[Trait("Feature", "index-command"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
public sealed class IndexReadmeIntegrationTests
{
    private const string Folder = "wiki";
    private const string Root = Folder + "/ReAdMe.MD";
    private const string Nested = Folder + "/setup/" + WorkspaceLayoutNames.HumanGuideFileName;
    private const string Original = "# Team notes\r\n\r\nKeep this paragraph.\r\n";

    [Fact(DisplayName = "Include keeps the README and Index links nested README catalogues without adding metadata")]
    public async Task IncludeAndIndex()
    {
        using var site = new RouteInclusionWorkspace();
        site.Files.WriteText(Root, Original);
        site.Files.WriteText(Nested, "# Installation\n\nUse the installer.\n");
        site.Files.WriteText(Folder + "/setup/steps.md", "# Steps\n");
        var before = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder, PublishedTokens.RouteInclude.DryRun);
        Assert.Equal(before, site.Files.SnapshotHashes());
        await Run(site, PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder);
        Assert.Equal(Original, site.Read(Root));
        Assert.False(File.Exists(site.Files.Combine(WorkspaceRoutePath.CanonicalEntrypointPath(Folder))));
        var loader = SingleRow(site, SourceLogicalPath.LoaderPath);
        Assert.Equal("../" + Root, loader.Destination);
        Assert.Equal("Team notes", loader.Description);
        var registered = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Index.Command, PublishedTokens.Index.DryRun);
        Assert.Equal(registered, site.Files.SnapshotHashes());
        await Run(site, PublishedTokens.Index.Command);
        Assert.StartsWith(Original, site.Read(Root), StringComparison.Ordinal);
        var row = SingleRow(site, Root);
        Assert.Equal("Installation", row.Description);
        Assert.Equal("setup/" + WorkspaceLayoutNames.HumanGuideFileName, row.Destination);
        Assert.Equal("steps.md", SingleRow(site, Nested).Destination);
        Assert.StartsWith("# Installation", site.Read(Nested), StringComparison.Ordinal);
        var indexed = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Index.Command);
        await Run(site, PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder);
        var update = await CliHostCapture.RunAsync([PublishedTokens.Route.Command, PublishedTokens.RouteUpdate.Command,
            SourceWorkspaceRelativePath.LiteralReferencePrefix + Root, PublishedTokens.RouteUpdate.Description, "Other title"], site.Files.Path);
        Assert.NotEqual(0, update.ExitCode);
        Assert.Contains("Change its line in the list that shows it, or add frontmatter yourself.", update.Error + update.Output, StringComparison.Ordinal);
        var removal = await CliHostCapture.RunAsync([PublishedTokens.Route.Command, PublishedTokens.RouteRemove.Command,
            SourceWorkspaceRelativePath.LiteralReferencePrefix + Nested, PublishedTokens.RouteRemove.DryRun], site.Files.Path);
        Assert.Equal(5, removal.ExitCode);
        Assert.Contains("Move the README out of the folder first.", removal.Error + removal.Output, StringComparison.Ordinal);
        Assert.Equal(indexed, site.Files.SnapshotHashes());
    }

    [Fact(DisplayName = "Index keeps the guide and lists an ordinary README beside the named catalogue")]
    public async Task ExistingWorkspace()
    {
        using var site = new RouteInclusionWorkspace();
        site.AddRoot();
        const string parent = SourceLogicalPath.AgentsRoot + "/patterns";
        const string page = parent + "/" + WorkspaceLayoutNames.HumanGuideFileName;
        const string nested = parent + "/topic/readme.md";
        const string frontmatter = "---\ndescription: Saved label\ntags: [Topic]\nother: keep\n---\n# Other title\n";
        const string unlisted = SourceLogicalPath.AgentsRoot + "/unlisted/README.md";
        const string outside = "unregistered/README.md";
        site.Files.WriteText(unlisted, Original);
        site.Files.WriteText(outside, Original);
        site.Files.WriteText(SourceLogicalPath.HumanGuidePath, Original);
        site.Files.WriteText(page, Original);
        site.Files.WriteText(nested, frontmatter);
        site.SetRows("- [Patterns](patterns/_patterns.md) - #Pattern");
        await Run(site, PublishedTokens.Index.Command);
        Assert.Equal(Original, site.Read(SourceLogicalPath.HumanGuidePath));
        Assert.Equal(Original, site.Read(unlisted));
        Assert.Equal(Original, site.Read(outside));
        Assert.StartsWith(frontmatter, site.Read(nested), StringComparison.Ordinal);
        Assert.False(File.Exists(site.Files.Combine(WorkspaceRoutePath.CanonicalEntrypointPath(parent + "/topic"))));
        var catalogue = new MarkdownDocumentParser().Parse(site.Read(WorkspaceRoutePath.CanonicalEntrypointPath(parent)));
        var rows = SourceGeneratedEntriesParser.Parse(catalogue).Entries;
        Assert.Contains(rows, row => row.Destination == WorkspaceLayoutNames.HumanGuideFileName);
        Assert.Contains(rows, row => row.Destination == "topic/readme.md" && row.Description == "Saved label");
        var after = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Index.Command);
        Assert.Equal(after, site.Files.SnapshotHashes());
    }

    [Fact(DisplayName = "An existing README keeps foreign frontmatter and prose and a headingless child has a stable label")]
    public async Task ExistingEntries()
    {
        using var site = new RouteInclusionWorkspace();
        const string header = "---\ntitle: Wiki\n---\n# Team notes\n\n## Entries\n";
        const string prose = "Keep this introduction.\n\n## History\n\nKeep the history.\n";
        site.Files.WriteText(Root, header + "\n" + prose);
        site.Files.WriteText(Nested, "Plain text.\n");
        await Run(site, PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder);
        await Run(site, PublishedTokens.Index.Command);
        Assert.StartsWith(header, site.Read(Root), StringComparison.Ordinal);
        Assert.EndsWith(prose, site.Read(Root), StringComparison.Ordinal);
        Assert.Equal("Team notes", SingleRow(site, SourceLogicalPath.LoaderPath).Description);
        Assert.Equal("Readme", SingleRow(site, Root).Description);
        var indexed = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Index.Command);
        Assert.Equal(indexed, site.Files.SnapshotHashes());
    }

    [Fact(DisplayName = "A loader row can select a README at the root of a primary route")]
    public async Task ListedRoot()
    {
        using var site = new RouteInclusionWorkspace();
        const string path = SourceLogicalPath.AgentsRoot + "/local/ReadMe.MD";
        site.Files.WriteText(path, Original);
        site.Files.WriteText(SourceLogicalPath.AgentsRoot + "/local/topic.md", "# Topic\n");
        site.SetRows("- [Team notes](local/ReadMe.MD) - #Team");
        await Run(site, PublishedTokens.Index.Command);
        site.Files.WriteText(Root, Original);
        await Run(site, PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder);
        await Run(site, PublishedTokens.Index.Command);
        Assert.Contains("- [Team notes](local/ReadMe.MD) - #Team", site.Read(SourceLogicalPath.LoaderPath), StringComparison.Ordinal);
        Assert.StartsWith(Original, site.Read(path), StringComparison.Ordinal);
        Assert.Equal("topic.md", SingleRow(site, path).Destination);
        var indexed = site.Files.SnapshotHashes();
        await Run(site, PublishedTokens.Index.Command);
        Assert.Equal(indexed, site.Files.SnapshotHashes());
    }

    [Fact(DisplayName = "Doctor is clean after indexing a README tree in an installed workspace")]
    public async Task InstalledReadmes()
    {
        using var site = InstallOperationWorkspace.Create("readme-doctor");
        site.CreateDirectory(WorkspaceLayout.NativeSkillsPath);
        await Execute(PublishedTokens.Install.Command, PublishedTokens.Install.Automatic);
        var guide = File.ReadAllBytes(site.Combine(SourceLogicalPath.HumanGuidePath));
        site.WriteText(Root, Original);
        site.WriteText(Nested, "# Setup\n");
        const string skill = WorkspaceLayout.NativeSkillsPath + "/example";
        const string page = skill + "/" + WorkspaceLayoutNames.HumanGuideFileName;
        site.WriteText(skill + "/" + SourceFormClassifier.NativeSkillFileName, "---\nname: example\ndescription: Example skill\n---\n# Example\n");
        site.WriteText(page, Original);
        await Execute(PublishedTokens.Route.Command, PublishedTokens.RouteInclude.Command, Folder);
        await Execute(PublishedTokens.Index.Command);
        Assert.Equal(guide, File.ReadAllBytes(site.Combine(SourceLogicalPath.HumanGuidePath)));
        var document = new MarkdownDocumentParser().Parse(File.ReadAllText(site.Combine(page)));
        Assert.False(document.GeneratedRegion.EntriesBlock?.Exists == true);
        var indexed = site.SnapshotHashes();
        await Execute(PublishedTokens.Index.Command);
        await Execute(PublishedTokens.Doctor.Command);
        await Execute(PublishedTokens.Repair.Command, PublishedTokens.Repair.Automatic, PublishedTokens.Repair.DryRun);
        await Execute(PublishedTokens.Find.Command, PublishedTokens.Find.Heading, "Setup");
        await Execute(PublishedTokens.Context.Command, SourceWorkspaceRelativePath.LiteralReferencePrefix + Nested);
        await Execute(PublishedTokens.References.Command, SourceWorkspaceRelativePath.LiteralReferencePrefix + Root);
        Assert.Equal(indexed, site.SnapshotHashes());

        const string destination = Folder + "/moved/" + WorkspaceLayoutNames.HumanGuideFileName;
        await Execute(PublishedTokens.Route.Command, PublishedTokens.RouteMove.Command,
            SourceWorkspaceRelativePath.LiteralReferencePrefix + Nested, SourceWorkspaceRelativePath.LiteralReferencePrefix + destination);
        var root = new MarkdownDocumentParser().Parse(File.ReadAllText(site.Combine(Root)));
        var moved = Assert.Single(SourceGeneratedEntriesParser.Parse(root).Entries);
        Assert.Equal("moved/" + WorkspaceLayoutNames.HumanGuideFileName, moved.Destination);
        Assert.StartsWith("# Setup", File.ReadAllText(site.Combine(destination)), StringComparison.Ordinal);
        await Execute(PublishedTokens.Doctor.Command);
        await Execute(PublishedTokens.Route.Command, PublishedTokens.RouteMove.Command,
            SourceWorkspaceRelativePath.LiteralReferencePrefix + destination, SourceWorkspaceRelativePath.LiteralReferencePrefix + Nested);
        Assert.Equal(indexed, site.SnapshotHashes());

        async Task Execute(params string[] args)
        {
            var result = await CliHostCapture.RunAsync(args, site.PhysicalPath);
            Assert.True(result.ExitCode == 0, result.Error + result.Output);
            if (args[0] == PublishedTokens.Doctor.Command)
                Assert.Contains("No problems found.", result.Output, StringComparison.Ordinal);
        }
    }

    [Fact(DisplayName = "A README with nothing to list stays untouched")]
    public async Task ReadmeWithoutPages()
    {
        using var site = InstallOperationWorkspace.Create("readme-without-pages");
        const string leaf = "docs/leaf/README.md";
        site.WriteText(leaf, Original);
        site.WriteText("docs/page.md", "# Page\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        await Execute(site, "index");
        await Execute(site, "doctor");
        Assert.Equal(Original, File.ReadAllText(site.Combine(leaf)));
        var inspect = await CliHostCapture.RunAsync(["route", "inspect", "./" + leaf, "--detail", "full"], site.PhysicalPath);
        Assert.Equal(0, inspect.ExitCode);
        Assert.DoesNotContain("canonical name", inspect.Output, StringComparison.Ordinal);
        await Execute(site, "status");
        await Execute(site, "route", "move", "./" + leaf, "./docs/moved/README.md");
        await Execute(site, "route", "move", "./docs/moved/README.md", "./" + leaf);
        site.WriteText("docs/leaf/later.md", "# Later\n");
        await Execute(site, "index");
        Assert.StartsWith(Original, File.ReadAllText(site.Combine(leaf)), StringComparison.Ordinal);
        Assert.Contains("- [Later](later.md)", File.ReadAllText(site.Combine(leaf)), StringComparison.Ordinal);
        await Execute(site, "doctor");
        Directory.Delete(site.Combine("docs"), recursive: true);
    }

    [Fact(DisplayName = "A deleted list comes back with the next index, and Doctor names the list that still has a deleted page")]
    public async Task DeletedList()
    {
        using var site = InstallOperationWorkspace.Create("deleted-list");
        site.WriteText("docs/page.md", "# Page\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        await Execute(site, "index");
        var catalogue = site.Combine("docs/_docs.md");
        var listed = File.ReadAllText(catalogue);
        File.Delete(catalogue);
        await Execute(site, "index");
        Assert.Equal(listed, File.ReadAllText(catalogue));
        await Execute(site, "doctor");

        File.Delete(site.Combine("docs/page.md"));
        var doctor = await CliHostCapture.RunAsync(["doctor"], site.PhysicalPath);
        Assert.Contains("Next: docs/page.md is missing. Restore it or delete its line in docs/_docs.md.", doctor.Output, StringComparison.Ordinal);
        File.WriteAllText(catalogue, listed.Replace("- [Page](page.md) - #Workspace", string.Empty, StringComparison.Ordinal));
        await Execute(site, "index");
        await Execute(site, "doctor");
        File.Delete(catalogue);
    }

    [Fact(DisplayName = "A page and a folder can be created right after a folder is included, and its README can start with an HTML title")]
    public async Task CreateAfterInclude()
    {
        using var site = InstallOperationWorkspace.Create("readme-create");
        const string readme = "docs/README.md";
        const string htmlTitle = "<h1 align=\"center\">Team notes</h1>\n\nKeep this paragraph.\n";
        site.WriteText(readme, htmlTitle);
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        await Execute(site, "route", "create", "./docs/setup.md", "--description", "Setup", "--tag", "Docs");
        await Execute(site, "route", "init", "./docs/api/_api.md", "--description", "API", "--tag", "Docs");
        await Execute(site, "route", "create", "./docs/api/rest.md", "--description", "REST", "--tag", "Docs");
        await Execute(site, "doctor");
        var text = File.ReadAllText(site.Combine(readme));
        Assert.StartsWith(htmlTitle, text, StringComparison.Ordinal);
        Assert.All(new[] { "(setup.md)", "(api/_api.md)" }, row => Assert.Contains(row, text, StringComparison.Ordinal));
        Directory.Delete(site.Combine("docs"), recursive: true);
    }

    [Fact(DisplayName = "Index says when the loader still names an earlier list, and Include moves the row along")]
    public async Task FolderGetsAnotherList()
    {
        using var site = InstallOperationWorkspace.Create("readme-other-list");
        const string readme = "docs/README.md";
        const string named = "docs/_docs.md";
        site.WriteText(readme, Original);
        site.WriteText("docs/page.md", "# Page\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs", "--tag", "Team", "--apply-to", "src/**");
        await Execute(site, "index");
        site.WriteText(named, "# Documents\n");
        var index = await CliHostCapture.RunAsync(["index"], site.PhysicalPath);
        Assert.Contains($"docs  the loader lists it through {readme}, which isn't its list any more", index.Output, StringComparison.Ordinal);
        Assert.Contains("Next: open-forge route include docs", index.Output, StringComparison.Ordinal);
        await Execute(site, "route", "include", "docs");
        var loader = File.ReadAllText(site.Combine(SourceLogicalPath.LoaderPath));
        Assert.Contains($"- [Team notes](../{named}) - #Team - applies to `src/**`", loader, StringComparison.Ordinal);
        Assert.DoesNotContain($"(../{readme})", loader, StringComparison.Ordinal);
        await Execute(site, "index");
        await Execute(site, "doctor");
        Assert.Contains("(README.md)", File.ReadAllText(site.Combine(named)), StringComparison.Ordinal);
    }

    [Theory(DisplayName = "A person's own list in a README or index page keeps its lines and loads the same after index")]
    [InlineData("README.md"), InlineData("index.md")]
    public async Task OwnList(string name)
    {
        using var site = InstallOperationWorkspace.Create("own-readme-list");
        var list = "docs/" + name;
        string[] own =
        [
            "- [Always test the release](release.md) - #LoadNow",
            "- [Who does what](teams/README.md) - #LoadNow - applies to `src/**`",
            "- [Ask Mia before you call](shared.md) - #LoadNow",
            "- [Plan](plan.txt) - #LoadNow",
            "- [Manual](manual.pdf)",
            "- [Contact](teams/README.md#contact)",
            "- Nurse on call is Ann.",
        ];
        site.WriteText(list, "# Handbook\n\n## Entries\n\n" + string.Join('\n', own) + "\n");
        site.WriteText("docs/release.md", "# Release\n\nMARKER release\n");
        site.WriteText("docs/teams/README.md", "# Teams\n\nMARKER teams\n\n## Contact\n");
        site.WriteText("docs/teams/design.md", "# Design\n");
        site.WriteText("docs/plan.txt", "MARKER plan\n");
        site.WriteText("docs/manual.pdf", "%PDF\0");
        site.WriteText("packages/shared.md", "---\ndescription: Private words\n---\nMARKER shared\n");
        File.CreateSymbolicLink(site.Combine("docs/shared.md"), Path.Combine("..", "packages", "shared.md"));
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        var before = await Loaded();
        Assert.Equal(["plan", "release", "shared", "teams"], before);

        await Execute(site, "index");
        Assert.Equal(before, await Loaded());
        Assert.Equal(own.Order(StringComparer.Ordinal), File.ReadAllLines(site.Combine(list)).Where(line => line.StartsWith("- ", StringComparison.Ordinal)).Order(StringComparer.Ordinal));
        Assert.StartsWith("# Teams\n\nMARKER teams\n\n## Contact\n", File.ReadAllText(site.Combine("docs/teams/README.md")), StringComparison.Ordinal);
        foreach (var command in new[] { "index", "doctor", "status" }) await Execute(site, command);
        File.Delete(site.Combine("docs/shared.md"));

        async Task<string[]> Loaded()
        {
            var context = await CliHostCapture.RunAsync(["context", "./" + list, "--for", "src/app.cs"], site.PhysicalPath);
            return [.. context.Output.Split('\n').Where(line => line.StartsWith("MARKER ", StringComparison.Ordinal)).Select(line => line[7..].TrimEnd('\r')).Order(StringComparer.Ordinal)];
        }
    }

    [Theory(DisplayName = "A list never says anything about a private file behind a link")]
    [InlineData("docs/link.md", ".agents/memory/working/plan.md", false)]
    [InlineData("docs/link.md", "private/plan.md", true)]
    [InlineData(".agents/guidance/link.md", ".agents/memory/working/plan.md", true)]
    public async Task LinkToPrivateNote(string link, string target, bool listed)
    {
        using var site = InstallOperationWorkspace.Create("private-link");
        site.WriteText("docs/page.md", "# Page\n");
        site.WriteText(".gitignore", "private/\n");
        site.WriteText(target, "---\ndescription: Secret deal\ntags: [Secret]\n---\n# Secret title\n");
        await Execute(site, "install", "--automatic");
        await Execute(site, "install", "--configure", "--preset", "custom", "--route", "memory/working=git-ignore", "--automatic");
        File.CreateSymbolicLink(site.Combine(link), Path.GetRelativePath(Path.GetDirectoryName(site.Combine(link))!, site.Combine(target)));
        await Execute(site, "route", "include", "docs");
        await Execute(site, "index");
        var lists = new[] { "docs/_docs.md", ".agents/guidance/_guidance.md", SourceLogicalPath.LoaderPath }
            .Select(path => File.ReadAllText(site.Combine(path))).ToArray();
        Assert.All(lists, list => Assert.DoesNotContain("Secret", list, StringComparison.Ordinal));
        Assert.Equal(listed, lists.Any(list => list.Contains("- [Link](link.md)", StringComparison.Ordinal)));
        Assert.Contains("(page.md)", lists[0], StringComparison.Ordinal);
        File.Delete(site.Combine(link));
        File.Delete(site.Combine("docs/_docs.md"));
    }

    [Theory(DisplayName = "A README or index page that is a link is listed by its file name and never written through")]
    [InlineData("docs", "", "README.md", "Readme"), InlineData("docs", "", "index.md", "Index")]
    [InlineData(WorkspaceLayout.DefaultMainRoot, "/patterns", "README.md", "Readme")]
    public async Task LinkedPage(string root, string category, string name, string label)
    {
        using var site = InstallOperationWorkspace.Create("readme-link");
        const string package = "packages/tool/README.md";
        var folder = root + category + "/tool";
        site.WriteText(package, Original);
        site.WriteText(root + category + "/own.md", "# Own page\n");
        site.CreateDirectory(folder);
        var link = site.Combine(folder + "/" + name);
        File.CreateSymbolicLink(link, Path.GetRelativePath(site.Combine(folder), site.Combine(package)));
        await Execute(site, "install", "--automatic");
        if (category.Length == 0) await Execute(site, "route", "include", root);
        await Execute(site, "index");
        var catalogue = WorkspaceRoutePath.CanonicalEntrypointPath(folder);
        Assert.Contains($"- [{label}]({name})", File.ReadAllText(site.Combine(catalogue)), StringComparison.Ordinal);
        Assert.Contains("(own.md)", File.ReadAllText(site.Combine(WorkspaceRoutePath.CanonicalEntrypointPath(root + category))), StringComparison.Ordinal);
        Assert.Equal(Original, File.ReadAllText(site.Combine(package)));
        Assert.NotNull(new FileInfo(link).LinkTarget);
        var indexed = site.SnapshotHashes();
        await Execute(site, "index");
        await Execute(site, "doctor");
        Assert.Equal(indexed, site.SnapshotHashes());
        File.Delete(link);
        File.Delete(site.Combine(catalogue));
        if (category.Length == 0) File.Delete(site.Combine(WorkspaceRoutePath.CanonicalEntrypointPath(root)));
    }

    [Theory(DisplayName = "A Library brings its READMEs along, into the context folder and into a registered folder")]
    [InlineData(WorkspaceLayout.DefaultMainRoot + "/patterns/shared"), InlineData("docs/shared")]
    public async Task LibraryWithReadmes(string destination)
    {
        using var site = InstallOperationWorkspace.Create("readme-library");
        const string source = "vendor/shared";
        string[] names = ["README.md", "tips/README.md", "tips/one.md"];
        foreach (var name in names) site.WriteText($"{source}/{name}", $"# Title of {name}\n");
        site.WriteText("docs/README.md", Original);
        await Execute(site, "install", "--automatic");
        await Execute(site, "route", "include", "docs");
        await Execute(site, "library", "attach", "shared", source, "--to", destination, "--allow-path", "docs", "--automatic");
        await Execute(site, "index");
        await Execute(site, "library", "inspect", "shared");
        await Execute(site, "library", "sync", "shared", "--automatic");
        await Execute(site, "doctor");
        foreach (var name in names)
        {
            Assert.NotNull(new FileInfo(site.Combine($"{destination}/{name}")).LinkTarget);
            Assert.Equal($"# Title of {name}\n", File.ReadAllText(site.Combine($"{source}/{name}")));
        }
        Assert.Contains("- [Readme](README.md)", File.ReadAllText(site.Combine(destination + "/_shared.md")), StringComparison.Ordinal);
        await Execute(site, "library", "detach", "shared", "--automatic");
        Assert.All(names, name => Assert.False(File.Exists(site.Combine($"{destination}/{name}"))));
        Assert.All(names, name => Assert.Equal($"# Title of {name}\n", File.ReadAllText(site.Combine($"{source}/{name}"))));
        Directory.Delete(site.Combine(destination), recursive: true);
    }

    private static async Task Execute(InstallOperationWorkspace site, params string[] arguments)
    {
        var result = await CliHostCapture.RunAsync(arguments, site.PhysicalPath);
        Assert.True(result.ExitCode == 0, string.Join(' ', arguments) + "\n" + result.Error + result.Output);
        if (arguments[0] == "doctor") Assert.Contains("No problems found.", result.Output, StringComparison.Ordinal);
    }

    private static (string Destination, string Description) SingleRow(RouteInclusionWorkspace site, string path)
    {
        var document = new MarkdownDocumentParser().Parse(site.Read(path));
        var entry = Assert.Single(SourceGeneratedEntriesParser.Parse(document).Entries);
        return (entry.Destination, entry.Description);
    }

    private static async Task Run(RouteInclusionWorkspace site, params string[] arguments)
    {
        var result = await CliHostCapture.RunAsync(arguments, site.Files.Path);
        Assert.True(result.ExitCode == 0, result.Error + result.Output);
    }
}
