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
        Assert.Contains("Edit the heading or add frontmatter", update.Error + update.Output, StringComparison.Ordinal);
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

    [Theory(DisplayName = "A README that is a link is listed by its title and never written through")]
    [InlineData("docs", ""), InlineData(WorkspaceLayout.DefaultMainRoot, "/patterns")]
    public async Task LinkedReadme(string root, string category)
    {
        using var site = InstallOperationWorkspace.Create("readme-link");
        const string package = "packages/tool/README.md";
        var folder = root + category + "/tool";
        site.WriteText(package, Original);
        site.WriteText(root + category + "/own.md", "# Own page\n");
        site.CreateDirectory(folder);
        var link = site.Combine(folder + "/README.md");
        File.CreateSymbolicLink(link, Path.GetRelativePath(site.Combine(folder), site.Combine(package)));
        await Execute(site, "install", "--automatic");
        if (category.Length == 0) await Execute(site, "route", "include", root);
        await Execute(site, "index");
        var catalogue = WorkspaceRoutePath.CanonicalEntrypointPath(folder);
        Assert.Contains("- [Team notes](README.md)", File.ReadAllText(site.Combine(catalogue)), StringComparison.Ordinal);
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
        Assert.Contains("- [Title of README.md](README.md)", File.ReadAllText(site.Combine(destination + "/_shared.md")), StringComparison.Ordinal);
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
