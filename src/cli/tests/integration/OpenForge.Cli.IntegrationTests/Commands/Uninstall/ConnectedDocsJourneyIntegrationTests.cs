using System.Text;
using OpenForge.Cli.Core.Commands.Context;
using OpenForge.Cli.Core.Commands.Doctor;
using OpenForge.Cli.Core.Commands.Index;
using OpenForge.Cli.Core.Commands.Install;
using OpenForge.Cli.Core.Commands.Install.Models.Configuration;
using OpenForge.Cli.Core.Commands.Install.Shared.Configuration;
using OpenForge.Cli.Core.Commands.Status;
using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Uninstall;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

// One project from the first install to the last day. It had documents, a list and rules of its own before, and every step is
// a command that somebody types. No single command's own tests show whether they agree with each other.
public sealed class ConnectedDocsJourneyIntegrationTests
{
    private const string Docs = "docs";
    private const string Readme = Docs + "/README.md";
    private const string Release = Docs + "/release.md";
    private const string Note = WorkspaceLayout.DefaultMainRoot + "/memory/working/minutes.md";
    private const string OwnRules = WorkspaceLayout.DefaultMainRoot + "/directives/_directives.md";
    private const string OwnRule = WorkspaceLayout.DefaultMainRoot + "/directives/team.md";

    private static readonly Dictionary<string, string> Before = new(StringComparer.Ordinal)
    {
        [Readme] = "# Handbook\n\nWelcome.\n\n## Entries\n\n- Ask Mia first.\n- [Always test the release](release.md) - #LoadNow\n- [Test plan](test-plan.txt)\n- [First steps](guide.md#steps)\n",
        [Release] = "# Release\n\nRun it twice.\n",
        [Docs + "/guide.md"] = "# Guide\n\n## Steps\n\nOne.\n",
        [Docs + "/test-plan.txt"] = "Plan\n",
        [Docs + "/private/staff.md"] = "# Staff\n",
        [Docs + "/library/.git"] = "gitdir: ../../.git/modules/library\n",
        [Docs + "/library/README.md"] = "# Library\n",
        [Docs + "/library/page.md"] = "# Page\n",
        [OwnRules] = "# Our directions\n\nDo not call after hours.\n\n## Entries\n\n- Nurse on call is Ann.\n- [First call Joe](team.md)\n\n## Emergencies\n\nNotify the team.\n",
        [OwnRule] = "# Team\n",
        [InstallIgnoreSection.Path] = Docs + "/private/\n",
    };

    [Fact(DisplayName = "A project with its own docs, lists and rules keeps every line and every loaded rule from install to uninstall"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task NothingIsLost()
    {
        using var workspace = StripIntegrationWorkspace.Create("connected-docs-journey");
        foreach (var (path, text) in Before) workspace.Write(path, text);

        await RunAsync(workspace, InstallDefinitions.CommandIdentity, InstallDefinitions.PresetOption, InstallConfigurationChoices.Name(InstallPreset.Essentials), InstallDefinitions.Automatic.Name);
        await workspace.IncludeAsync(Docs);
        workspace.Write(Note, "# Minutes\n");
        AssertLinesStay(workspace);
        var loaded = await ReadLoadedAsync(workspace);
        Assert.Contains(Release, loaded);

        await RunAsync(workspace, IndexDefinitions.CommandIdentity);
        // A rule file always loads, so index tags the one that nothing had loaded before.
        Assert.Equal([.. loaded, OwnRule], (await ReadLoadedAsync(workspace)).OrderBy(path => path == OwnRule));
        var indexed = workspace.SnapshotHashes();
        await RunAsync(workspace, IndexDefinitions.CommandIdentity);
        Assert.Equal(indexed, workspace.SnapshotHashes());
        Assert.Contains("No problems found.", await RunAsync(workspace, DoctorDefinitions.CommandIdentity), StringComparison.Ordinal);
        Assert.DoesNotContain("Warning", await RunAsync(workspace, StatusDefinitions.CommandIdentity), StringComparison.Ordinal);
        AssertLinesStay(workspace);

        var copy = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata]));
        Assert.Equal(CliSemanticStatus.Complete, copy.Status);
        Assert.DoesNotContain(workspace.ExportFiles(), path => path == Note || path.StartsWith(Docs + "/private/", StringComparison.Ordinal) || path.StartsWith(Docs + "/library/", StringComparison.Ordinal));

        await RunAsync(workspace, UninstallDefinitions.CommandIdentity, StrippingDefinitions.StripOption, StrippingDefinitions.PartName(StripPart.Metadata), UninstallDefinitions.Automatic.Name);
        AssertLinesStay(workspace);
        Assert.Equal("# Minutes\n", workspace.Read(Note));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName));
        // Pages come back byte for byte. The README keeps its list, because some of its lines were there before.
        Assert.All(Before.Where(file => file.Key.StartsWith(Docs + "/", StringComparison.Ordinal) && file.Key != Readme),
            file => Assert.Equal(Encoding.UTF8.GetBytes(file.Value), workspace.ReadBytes(file.Key)));
        Assert.Equal(workspace.Read(Readme), workspace.ReadExport(Readme));
    }

    private static async Task<string[]> ReadLoadedAsync(StripIntegrationWorkspace workspace)
        => (await RunAsync(workspace, ContextDefinitions.CommandIdentity, "./" + Readme, ContextDefinitions.Content.Name, "paths"))
            .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    private static async Task<string> RunAsync(StripIntegrationWorkspace workspace, params string[] arguments)
    {
        var (completion, output, error) = await workspace.RunWithOutputAsync(arguments);
        Assert.True(completion.Status == CliSemanticStatus.Complete, $"{string.Join(' ', arguments)}\n{output}{error}");
        return output;
    }

    // Where Open Forge brings a file of its own, Install keeps the user's text in the companion beside it. It stays there.
    private static void AssertLinesStay(StripIntegrationWorkspace workspace)
        => Assert.All(Before, file =>
        {
            string[] places = [file.Key, SourceOverwritePath.ReadAdjacentPath(file.Key)];
            var now = string.Concat(places.Where(workspace.Exists).Select(workspace.Read));
            Assert.All(file.Value.Split('\n').Where(line => line.Length > 0), line => Assert.Contains(line, now, StringComparison.Ordinal));
        });
}
