using System.Text;
using OpenForge.Cli.Core.Commands.Index;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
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

    private static readonly Dictionary<string, string> Pages = new(StringComparer.Ordinal)
    {
        [Edited] = "# Guide\n\nStart here.\n",
        [Docs + "/windows.md"] = "# Windows\r\n\r\nWith Windows line endings.\r\n",
        [Docs + "/blank.md"] = "\n# Blank\n\nStarts with an empty line.\n",
        [Docs + "/mark.md"] = "\uFEFF# Mark\n\nStarts with a byte order mark.\n",
        [Docs + "/intro.md"] = "---\ntitle: Intro\nsidebar_position: 1\n---\n\n# Intro\n",
        [Docs + "/setup/install.md"] = "# Install",
        [Tagged] = "---\ntitle: API\ntags:\n  - release notes\n  - API v2\n---\n\n# API\n",
    };

    [Fact(DisplayName = "Uninstall with strip metadata gives the pages of a documentation site back as the user wrote them"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task PagesComeBackAsWritten()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-documentation-site");
        foreach (var (path, text) in Pages)
        {
            workspace.Write(path, text);
        }

        await workspace.InstallAsync();
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity])).Status);
        Assert.Equal([Tagged], Pages.Keys.Where(path => workspace.ReadBytes(path).SequenceEqual(Encoding.UTF8.GetBytes(Pages[path]))));
        workspace.Write(Edited, workspace.Read(Edited) + OwnLine);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var expected = new Dictionary<string, string>(Pages, StringComparer.Ordinal) { [Edited] = Pages[Edited] + OwnLine };
        Assert.All(expected, page => Assert.Equal(Encoding.UTF8.GetBytes(page.Value), workspace.ReadBytes(page.Key)));
        Assert.Equal(expected.Keys.Order(StringComparer.Ordinal), Directory.GetFiles(workspace.Combine(Docs), "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(workspace.Path, file).Replace(Path.DirectorySeparatorChar, '/')).Order(StringComparer.Ordinal));
        Assert.Equal((StripFindingCode.TagsKept, Tagged), (Assert.Single(result.Findings).Code, result.Findings[0].Path));
    }
}
