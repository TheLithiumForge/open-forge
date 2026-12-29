using System.Text.Json.Nodes;
using OpenForge.Cli.Core.Commands.Extension;
using OpenForge.Cli.Core.Commands.Extension.Install;
using OpenForge.Cli.Core.Commands.Index;
using OpenForge.Cli.Core.Commands.Library;
using OpenForge.Cli.Core.Commands.Library.Attach;
using OpenForge.Cli.Core.Commands.Remove;
using OpenForge.Cli.Core.Commands.Shared;
using OpenForge.Cli.Core.Commands.Shared.RouteScaffolding;
using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Application;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Extension.Install;
using OpenForge.Cli.IntegrationTests.Commands.Stripping;

namespace OpenForge.Cli.IntegrationTests.Commands.Uninstall;

// Covers the uninstall Behavior contract's Required Evidence beyond the ordinary removal boundary.
public sealed class UninstallBoundaryIntegrationTests
{
    private const string Docs = "docs";
    private const string Heading = "# Team\n\nOur rules.\n";
    private const string LibraryId = "shared";
    private const string LibrarySource = "vendor/" + LibraryId;
    private const string SharedTarget = WorkspaceLayout.DefaultMainRoot + "/shared.txt";
    private const string SharedContents = "shared package bytes\n";
    private const string Alpha = "alpha";
    private const string Beta = "beta";
    private const string GuideFolder = WorkspaceLayout.DefaultMainRoot + "/notes";
    private const string Guide = GuideFolder + "/team/guide.md";
    private const string GuideContents = "---\ndescription: Team guide\ntags: [Team]\n---\n# Guide\n";
    private const string Directives = WorkspaceLayout.DefaultMainRoot + "/directives/_directives.md";
    private const string Loader = WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName;
    private const string DocsCatalogue = Docs + "/_" + Docs + ".md";

    [Fact(DisplayName = "Uninstall removes the section from a host with user text and deletes a host with nothing else"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task RootHostsWithAndWithoutUserText()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-root-hosts");
        await workspace.InstallAsync();
        workspace.Write(WorkspaceLayoutNames.ClaudeHostFileName, $"{Heading}\n{workspace.Read(WorkspaceLayoutNames.ClaudeHostFileName)}");

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var claude = Assert.Single(result.Plan, entry => entry.Path == WorkspaceLayoutNames.ClaudeHostFileName);
        var agents = Assert.Single(result.Plan, entry => entry.Path == WorkspaceLayoutNames.AgentHostFileName);
        Assert.Equal((StripPlanAction.Rewrite, StripPlanReason.RootHost), (claude.Action, claude.Reason));
        Assert.Equal([StripRewritePart.ManagedSection], claude.Parts);
        Assert.Equal((StripPlanAction.Delete, StripPlanReason.RootHost), (agents.Action, agents.Reason));
        Assert.Equal(Heading, workspace.Read(WorkspaceLayoutNames.ClaudeHostFileName));
        Assert.False(workspace.Exists(WorkspaceLayoutNames.AgentHostFileName));
    }

    [Theory(DisplayName = "Uninstall gives AGENTS.md and CLAUDE.md back byte for byte with either line ending"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public async Task RootHostsComeBackByteForByte(string newline)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-root-host-bytes");
        var text = Heading.ReplaceLineEndings(newline);
        workspace.Write(WorkspaceLayoutNames.AgentHostFileName, text);
        workspace.Write(WorkspaceLayoutNames.ClaudeHostFileName, text);
        await workspace.InstallAsync();
        Assert.NotEqual(text, workspace.Read(WorkspaceLayoutNames.AgentHostFileName));

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal((text, text), (workspace.Read(WorkspaceLayoutNames.AgentHostFileName), workspace.Read(WorkspaceLayoutNames.ClaudeHostFileName)));
    }

    // The user deleted a catalogue and left its folder, or an earlier run stopped right after deleting it. The loader's
    // own row still leads there.
    [Fact(DisplayName = "Uninstall plans no effect for an owned target that is already missing and removes its empty folder"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task MissingTargetNeedsNoEffect()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-missing-target");
        await workspace.InstallAsync();
        var request = workspace.Request(StripCommandKind.Uninstall, []);
        File.Delete(workspace.Combine(Directives));

        var result = await workspace.UninstallAsync(request);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.DoesNotContain(result.Plan, entry => entry.Path == Directives);
        Assert.DoesNotContain(result.Findings, finding => finding.Path == Directives);
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot));
    }

    // The user may remove the section by hand, or an earlier uninstall may rewrite the host and then stop part way.
    [Fact(DisplayName = "Uninstall plans no effect for a root host whose managed section is already gone and removes the rest"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task HostWithoutManagedSectionNeedsNoEffect()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-host-section-gone");
        await workspace.InstallAsync();
        workspace.Write(WorkspaceLayoutNames.AgentHostFileName, Heading);
        var request = workspace.Request(StripCommandKind.Uninstall, []);

        var preview = await workspace.UninstallAsync(request with { DryRun = true });
        var result = await workspace.UninstallAsync(request);

        Assert.Equal((CliSemanticStatus.Complete, CliSemanticStatus.Complete), (preview.Status, result.Status));
        Assert.DoesNotContain(result.Plan, entry => entry.Path == WorkspaceLayoutNames.AgentHostFileName);
        Assert.Equal(Heading, workspace.Read(WorkspaceLayoutNames.AgentHostFileName));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot));
    }

    [Fact(DisplayName = "Uninstall deletes a file two Extensions share once"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task SharedPackageFileGoesOnce()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-shared-package-file");
        await workspace.InstallAsync();
        using var source = ExtensionInstallCatalogue.Create("uninstall-shared-package-file-source");
        source.AddPackage(Alpha, [], (SharedTarget, SharedContents));
        source.AddPackage(Beta, [], (SharedTarget, SharedContents));
        var installed = await workspace.RunAsync([
            ExtensionDefinitions.ExtensionGroup.Name, ExtensionInstallDefinitions.InstallCommand.Name, ExtensionInstallDefinitions.All.Name,
            ExtensionInstallDefinitions.Source.Name, source.Path, ExtensionInstallDefinitions.Automatic.Name]);
        Assert.Equal(CliSemanticStatus.Complete, installed.Status);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var shared = Assert.Single(result.Plan, entry => entry.Path == SharedTarget);
        Assert.Equal((StripPlanAction.Delete, StripPlanReason.Extension), (shared.Action, shared.Reason));
        Assert.False(workspace.Exists(SharedTarget));
    }

    [Fact(DisplayName = "Uninstall flattens a folder whose managed files are all being removed"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task FlattenAfterManagedFilesAreRemoved()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-flatten-managed-removed");
        await workspace.InstallAsync();
        var note = WorkspaceLayout.DefaultMainRoot + "/team/rules/note.md";
        workspace.Write(note, "# Note\n");

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], WorkspaceLayout.DefaultMainRoot));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var moved = Assert.Single(result.Plan, entry => entry.Action == StripPlanAction.Move);
        Assert.Equal((note, WorkspaceLayout.DefaultMainRoot + "/note.md"), (moved.Path, moved.To));
        Assert.True(workspace.Exists(moved.To!));
    }

    // The plan deletes the installed loader, so the user's own loader.md would land on a file the same plan removes.
    [Fact(DisplayName = "Uninstall reports a flatten collision with a file the same plan deletes and writes nothing"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task FlattenOntoRemovedFileCollides()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-flatten-onto-removed");
        await workspace.InstallAsync();
        var loader = WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.LoaderFileName;
        var own = WorkspaceLayout.DefaultMainRoot + "/memory/" + WorkspaceLayoutNames.LoaderFileName;
        workspace.Write(own, "# Our loader notes\n");
        var before = workspace.SnapshotHashes();

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], WorkspaceLayout.DefaultMainRoot));

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal((StripFindingCode.FlattenCollision, loader), (Assert.Single(result.Findings).Code, Assert.Single(result.Collisions).Path));
        Assert.Equal([own], result.Collisions[0].Sources);
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    // Nothing stays managed after uninstall, so a kept edited file is a user document like any other.
    [Fact(DisplayName = "Uninstall flattens a folder holding an edited managed file it keeps, stripping and moving that file"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task FlattenMovesKeptManagedFile()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-flatten-managed-kept");
        await workspace.InstallAsync();
        using var source = ExtensionInstallCatalogue.Create("uninstall-flatten-managed-kept-source");
        source.AddPackage(Alpha, [], (Guide, GuideContents));
        var installed = await workspace.RunAsync([
            ExtensionDefinitions.ExtensionGroup.Name, ExtensionInstallDefinitions.InstallCommand.Name, Alpha,
            ExtensionInstallDefinitions.Source.Name, source.Path, ExtensionInstallDefinitions.Automatic.Name]);
        Assert.Equal(CliSemanticStatus.Complete, installed.Status);
        workspace.Write(Guide, workspace.Read(Guide) + "\nOur own rule.\n");

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], GuideFolder));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Contains(result.Kept, kept => kept.Path == Guide && kept.Reason == StripKeptReason.Differs);
        var moved = Assert.Single(result.Plan, entry => entry.Action == StripPlanAction.Move);
        Assert.Equal((Guide, GuideFolder + "/" + Path.GetFileName(Guide)), (moved.Path, moved.To));
        Assert.Contains(StripRewritePart.Metadata, moved.Parts);
        Assert.Equal(MarkdownFrontmatterState.Missing, new MarkdownDocumentParser().Parse(workspace.Read(moved.To!)).Frontmatter.State);
    }

    [Fact(DisplayName = "Uninstall deletes the route scaffold it wrote and keeps an entrypoint the user wrote in"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task RouteScaffolds()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-route-scaffolds");
        await workspace.InstallAsync();
        var authored = $"---\nopen-forge:\n  description: Team notes\n  tags: [Team]\n---\n# Team\n\nTeam notes.\n\nAsk the team lead before changing these notes.\n\n{RouteScaffoldComposer.AxiomsHeading}\n\n{RouteScaffoldComposer.InheritedAxiomsMarker}\n";
        workspace.Write(Docs + "/team/_team.md", authored);
        workspace.Write(Docs + "/team/notes.md", "# Notes\n");
        await workspace.IncludeAsync(Docs);
        var catalogue = Docs + "/_" + Docs + ".md";
        Assert.True(workspace.Exists(catalogue));

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Contains(result.Plan, entry => entry.Path == catalogue && entry.Reason == StripPlanReason.Scaffold);
        Assert.False(workspace.Exists(catalogue));
        Assert.Equal(authored, workspace.Read(Docs + "/team/_team.md"));
    }

    // The loader lists docs/_docs.md, which route include wrote there. That row alone never keeps the loader.
    [Theory(DisplayName = "Uninstall and export keep a file with a line the user added under Entries and drop the untouched ones"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    [InlineData(DocsCatalogue, "- Check with the team before publishing.")]
    [InlineData(DocsCatalogue, "- [Release steps](https://wiki.example/release) - #Team")]
    [InlineData(DocsCatalogue, "- [Shared rules](../shared/rules.md) - #Team")]
    [InlineData(DocsCatalogue, "- [Read this before you publish](team/notes.md)")]
    [InlineData(Directives, "- Never deploy on Friday, ask Ana first")]
    [InlineData(Loader, "- [How we deploy](../deploy.md) - #LoadNow")]
    public async Task HandwrittenEntryStays(string path, string line)
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-handwritten-entry");
        await workspace.InstallAsync();
        workspace.Write(Docs + "/team/notes.md", "# Notes\n");
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity, "./" + DocsCatalogue])).Status);
        string[] generated = [DocsCatalogue, Docs + "/team/_team.md", Directives, Loader];
        Assert.All(generated, file => Assert.True(workspace.Exists(file)));
        var edited = workspace.Read(path).TrimEnd() + $"\n{line}\n";
        workspace.Write(path, edited);

        var export = await workspace.ExportAsync(workspace.ExportRequest([]));
        var request = workspace.Request(StripCommandKind.Uninstall, []);
        var named = await workspace.UninstallAsync(request with { DryRun = true, RemoveEdited = [path] });
        var result = await workspace.UninstallAsync(request);

        Assert.Equal((CliSemanticStatus.Complete, CliSemanticStatus.Complete), (export.Status, result.Status));
        Assert.Empty(named.Kept);
        Assert.True(Assert.Single(named.Plan, entry => entry.Path == path).Named);
        Assert.Equal((path, StripKeptReason.OwnEntries), (Assert.Single(result.Kept).Path, result.Kept[0].Reason));
        Assert.Equal((edited, edited), (workspace.Read(path), workspace.ReadExport(path)));
        Assert.Equal([path], generated.Where(workspace.Exists));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.OwnershipFileName));
    }

    // The user changed the words of a row that index wrote. Index would write the note's own description again.
    [Fact(DisplayName = "Uninstall keeps a catalogue with a generated row the user changed"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task ChangedRowStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-changed-row");
        await workspace.InstallAsync();
        workspace.Write(Docs + "/notes.md", GuideContents);
        await workspace.IncludeAsync(Docs);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.RunAsync([IndexDefinitions.CommandIdentity, "./" + DocsCatalogue])).Status);
        const string Row = "[Team guide]";
        Assert.Contains(Row, workspace.Read(DocsCatalogue), StringComparison.Ordinal);
        workspace.Write(DocsCatalogue, workspace.Read(DocsCatalogue).Replace(Row, "[Team guide, ask Ana first]", StringComparison.Ordinal));

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal((DocsCatalogue, StripKeptReason.OwnEntries), (Assert.Single(result.Kept).Path, result.Kept[0].Reason));
        Assert.True(workspace.Exists(DocsCatalogue));
    }

    [Fact(DisplayName = "Uninstall skips a route below a linked parent and processes the other documents"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
    public async Task LinkedRouteParentStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-linked-route-parent");
        await workspace.InstallAsync();
        const string Parent = "linked";
        const string Target = "original";
        const string Catalogue = Target + "/guide/_guide.md";
        const string Note = Target + "/guide/note.md";
        var scaffold = $"---\ndescription: Guide\ntags: [Team]\n---\n# Guide\n\n{RouteScaffoldComposer.AxiomsHeading}\n\n{RouteScaffoldComposer.InheritedAxiomsMarker}\n\n## Entries\n\n{MarkdownEntriesSectionReader.EmptyEntry}\n";
        workspace.Write(Catalogue, scaffold);
        workspace.Write(Note, GuideContents);
        workspace.Write(Guide, GuideContents);
        workspace.CreateDirectoryLink(Parent, workspace.Combine(Target));
        var settings = Assert.IsType<JsonObject>(JsonNode.Parse(workspace.Read(WorkspaceSettingsDefinitions.RelativePath)));
        settings[WorkspaceSettingsDefinitions.OutsideRoutesProperty] = new JsonArray(Parent + "/guide");
        workspace.Write(WorkspaceSettingsDefinitions.RelativePath, settings.ToJsonString());

        var export = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Frontmatter], flatten: Parent + "/guide"));
        Assert.Equal(CliSemanticStatus.Complete, export.Status);
        Assert.Equal(Parent, Assert.Single(export.Findings, finding => finding.Code == StripFindingCode.LinkedFileSkipped).Path);
        Assert.DoesNotContain(workspace.ExportFiles(), path => path.StartsWith(Parent + "/", StringComparison.Ordinal));
        Assert.Equal("# Guide\n", workspace.ReadExport(Guide));

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Frontmatter]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(Parent, Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.LinkedFileSkipped).Path);
        Assert.Equal(scaffold, workspace.Read(Catalogue));
        Assert.Equal(GuideContents, workspace.Read(Note));
        Assert.Equal("# Guide\n", workspace.Read(Guide));
    }

    [Fact(DisplayName = "A second uninstall writes nothing, even over an entrypoint with the route scaffold's shape"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task SecondRunWritesNothing()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-second-run");
        await workspace.InstallAsync();
        workspace.Write(Docs + "/team/notes.md", "# Notes\n");
        await workspace.IncludeAsync(Docs);
        var request = workspace.Request(StripCommandKind.Uninstall, []);
        Assert.Equal(CliSemanticStatus.Complete, (await workspace.UninstallAsync(request)).Status);
        var catalogue = Docs + "/_" + Docs + ".md";
        Assert.False(workspace.Exists(catalogue));
        workspace.Write(catalogue, $"# Our docs\n\nWhat we wrote.\n\n{RouteScaffoldComposer.AxiomsHeading}\n\n{RouteScaffoldComposer.InheritedAxiomsMarker}\n");
        var before = workspace.SnapshotHashes();

        var result = await workspace.UninstallAsync(request);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal((true, false), (result.NoOp, result.Recorded));
        Assert.Empty(result.Findings);
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.False(workspace.Exists(StripRuntimeFolder.Path));
    }

    // Strip and flatten change nothing either. A folder that is no longer a registered route, as after a complete
    // uninstall with --flatten docs, is no reason to refuse.
    [Fact(DisplayName = "Uninstall without ownership records changes nothing, even with strip and flatten or over a file with the scaffold's shape"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task AbsentOwnershipChangesNothing()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-absent-ownership");
        workspace.Write(WorkspaceLayout.DefaultMainRoot + "/notes/_notes.md",
            $"# Notes\n\nNotes.\n\n{RouteScaffoldComposer.AxiomsHeading}\n\n{RouteScaffoldComposer.InheritedAxiomsMarker}\n");
        workspace.Write(GuideFolder + "/team/a.md", "---\ntitle: A\n---\n# A\n\nSee [the guide](../_notes.md).\n");
        workspace.Write(WorkspaceLayout.NativeSkillsPath + "/foo/" + SourceFormClassifier.NativeSkillFileName, "---\nname: foo\ndescription: Foo\ntags: [Tools]\n---\n# Foo\n");
        workspace.Write(Docs + "/rules/rules.md", "# Rules\n");
        var before = workspace.SnapshotHashes();

        StripResult[] results =
        [
            await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [])),
            await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall,
                [StripPart.Frontmatter, StripPart.Entrypoints, StripPart.Links], WorkspaceLayout.DefaultMainRoot)),
            await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata, StripPart.Entrypoints], Docs)),
        ];

        Assert.All(results, result => Assert.Equal((CliSemanticStatus.Complete, true), (result.Status, result.NoOp)));
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.False(workspace.Exists(StripRuntimeFolder.Path));
    }

    [Fact(DisplayName = "Uninstall stops before any write while a Library is attached and points at library detach"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task AttachedLibraryBlocks()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-library-attached");
        await workspace.InstallAsync();
        workspace.Write(LibrarySource + "/note.md", "# Shared\n");
        var attached = await workspace.RunAsync([
            LibraryDefinitions.Group.Name, LibraryAttachDefinitions.Command.Name, LibraryId, LibrarySource,
            LibraryDefinitions.DestinationRoot.Name, WorkspaceLayout.DefaultMainRoot + "/" + LibraryId, LibraryAttachDefinitions.Automatic.Name]);
        Assert.Equal(CliSemanticStatus.Complete, attached.Status);
        var before = workspace.SnapshotHashes();

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal(StripFindingCode.LibraryAttached, Assert.Single(result.Findings).Code);
        Assert.Equal(StripResultFactory.LibraryDetach(LibraryId), result.Next?.Command);
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Fact(DisplayName = "Uninstall ends its plan with the runtime folder and removes it after the lease"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task RuntimeFolderIsThePlansLastStep()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-runtime-step");
        await workspace.InstallAsync();
        var request = workspace.Request(StripCommandKind.Uninstall, []);

        var preview = await workspace.UninstallAsync(request with { DryRun = true });
        var applied = await workspace.UninstallAsync(request);

        var planned = preview.Plan[^1];
        Assert.Equal((StripPlanAction.DeleteDirectory, StripRuntimeFolder.Path, StripPlanReason.State), (planned.Action, planned.Path, planned.Reason));
        Assert.Equal(CliSemanticStatus.Complete, applied.Status);
        Assert.Equal((StripRunOutcome.Done, StripRuntimeFolder.Path), (applied.Outcome, applied.Plan[^1].Path));
        Assert.False(workspace.Exists(StripRuntimeFolder.Path));
    }

    [Fact(DisplayName = "Uninstall keeps the runtime folder as a plan entry when it still holds earlier recovery data"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task RuntimeFolderWithEarlierRecovery()
    {
        using var workspace = StripIntegrationWorkspace.Create("uninstall-runtime-retained");
        await workspace.InstallAsync();
        workspace.Write("scratch.txt", "scratch\n");
        var removed = await workspace.RunAsync([RemoveDefinitions.CommandIdentity, "scratch.txt", RemoveDefinitions.AutomaticOption]);
        Assert.Equal(CliSemanticStatus.Complete, removed.Status);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, []));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Contains(result.Kept, kept => kept.Path == StripRuntimeFolder.Path && kept.Reason == StripKeptReason.RecoveryData);
        Assert.Contains(result.Findings, finding => finding.Code == StripFindingCode.RuntimeRetained);
        Assert.DoesNotContain(result.Plan, entry => entry.Path == StripRuntimeFolder.Path);
        Assert.Equal(CommandLines.Cleanup, result.Next?.Command);
        Assert.True(workspace.Exists(StripRuntimeFolder.Path));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot));
    }
}
