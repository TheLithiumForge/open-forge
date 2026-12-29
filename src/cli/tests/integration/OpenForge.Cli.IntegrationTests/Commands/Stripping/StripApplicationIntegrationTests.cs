using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Application;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths;
using OpenForge.Cli.Core.Framework.Mutation.Models.Filesystem.Files;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Uninstall;
using OpenForge.Cli.TestSupport.Snapshots;

namespace OpenForge.Cli.IntegrationTests.Commands.Stripping;

// The uninstall Behavior contract requires a changed file under the lease and an interruption to stop, say how many
// changes it made and keep its recovery data. Each workspace is installed, because uninstall changes nothing without
// ownership records.
public sealed class StripApplicationIntegrationTests
{
    private const string Notes = WorkspaceLayout.DefaultMainRoot + "/notes";
    private const string Note = Notes + "/note.md";
    private const string Other = Notes + "/other.md";
    private const string Original = "---\nopen-forge:\n  description: Note\n  tags: [Docs]\n---\n# Note\n";

    [Fact(DisplayName = "Uninstall stops before any write when a planned file changes after the preview"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task ChangedFileUnderTheLease()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-target-changed");
        await workspace.InstallAsync();
        workspace.Write(Note, Original);
        var (request, builder, plan) = await PlanAsync(workspace, null);
        var changed = Original + "\nA later edit.\n";
        workspace.Write(Note, changed);

        var result = await Application(workspace)
            .ApplyAsync(plan, token => builder.BuildAsync(request, token), TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        Assert.Equal(StripFindingCode.TargetChanged, result.Findings[0].Code);
        Assert.Equal(changed, workspace.Read(Note));
    }

    // The edit lands after the rebuild under the lease has matched the preview, so only the per-file check sees it.
    [Fact(DisplayName = "Uninstall stops part way with target-changed-during-apply and keeps its recovery data when a later file changes"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task ChangedFileDuringApply()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-target-changed-during-apply");
        await workspace.InstallAsync();
        workspace.Write(Note, Original);
        workspace.Write(Other, Original);
        var (request, builder, plan) = await PlanAsync(workspace, null);
        var changed = Original + "\nA later edit.\n";

        var result = await Application(workspace).ApplyAsync(plan, async token =>
            {
                var rebuilt = await builder.BuildAsync(request, token);
                workspace.Write(Other, changed);
                return rebuilt;
            }, TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Failed, result.Status);
        Assert.Equal(StripFindingCode.TargetChangedDuringApply, result.Findings[0].Code);
        Assert.Equal(Other, result.Findings[0].Path);
        Assert.Equal(StripResultFactory.RetryCommand(request, automatic: true, dryRun: false), result.Next?.Command);
        Assert.Equal(StripRunOutcome.Unknown, result.Outcome);
        Assert.Equal(StripRecoveryState.Retained, result.Recovery);
        Assert.True(Path.Exists(result.RecoveryPath));
        Assert.Equal(plan.Entries.Single(entry => entry.Path == Note).After, Hash(workspace, Note));
        Assert.Equal(changed, workspace.Read(Other));
        CommandOutputSnapshot.MatchDetailSnapshot(UninstallOutputSnapshotTests.ReadText(result, "stopped"));

        // The suggested command finishes what the first run left.
        var rerun = await workspace.UninstallAsync(request);
        Assert.Equal(CliSemanticStatus.Complete, rerun.Status);
        Assert.Equal([Note, Other], Directory.GetFiles(workspace.Combine(WorkspaceLayout.DefaultMainRoot), "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(workspace.Path, file).Replace(Path.DirectorySeparatorChar, '/')).Order(StringComparer.Ordinal));
    }

    // A folder can't be deleted while a terminal is open in it or a new file lands in it. Every file is gone by then.
    [Fact(DisplayName = "Uninstall finishes and keeps a folder it can't delete"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task FolderThatCannotBeDeletedStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-folder-kept");
        await workspace.InstallAsync();
        const string Folder = WorkspaceLayout.DefaultMainRoot + "/memory/crystallized";
        var (request, builder, plan) = await PlanAsync(workspace, null);
        Assert.Contains(plan.Entries, entry => entry.Path == Folder && entry.Action == StripPlanAction.DeleteDirectory);

        var result = await Application(workspace).ApplyAsync(plan, async token =>
            {
                var rebuilt = await builder.BuildAsync(request, token);
                workspace.Write(Folder + "/late.txt", "Written while uninstall runs.\n");
                return rebuilt;
            }, TestContext.Current.CancellationToken);

        Assert.Equal((CliSemanticStatus.Complete, StripRunOutcome.Done), (result.Status, result.Outcome));
        Assert.Equal((Folder, StripKeptReason.NotDeleted), (Assert.Single(result.Kept).Path, result.Kept[0].Reason));
        Assert.DoesNotContain(result.Plan, entry => Folder.StartsWith(entry.Path, StringComparison.Ordinal));
        Assert.Equal([Folder + "/late.txt"], Directory.GetFiles(workspace.Combine(WorkspaceLayout.DefaultMainRoot), "*", SearchOption.AllDirectories)
            .Select(file => Path.GetRelativePath(workspace.Path, file).Replace(Path.DirectorySeparatorChar, '/')));
        Assert.False(workspace.Exists(StripRuntimeFolder.Path));
    }

    [Fact(DisplayName = "Uninstall reports an interruption before its first effect and writes nothing"), Trait("Feature", "uninstall"), Trait("Evidence", "Integration")]
    public async Task InterruptedBeforeEffects()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-interrupted");
        await workspace.InstallAsync();
        workspace.Write(Note, Original);
        var (request, builder, plan) = await PlanAsync(workspace, null);
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        var result = await Application(workspace)
            .ApplyAsync(plan, token => builder.BuildAsync(request, token), cancellation.Token);

        Assert.Equal(CliSemanticStatus.Interrupted, result.Status);
        Assert.Equal(StripFindingCode.Interrupted, result.Findings[0].Code);
        Assert.Equal(StripRunOutcome.NotStarted, result.Outcome);
        Assert.Equal(Original, workspace.Read(Note));
    }

    private static StripApplication Application(StripIntegrationWorkspace workspace)
        => new(new PhysicalPathResolver(), workspace.LockStoreRoot);

    private static async Task<(StripRequest Request, StripPlanBuilder Builder, StripPlan Plan)> PlanAsync(StripIntegrationWorkspace workspace, string? flatten)
    {
        var request = workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata], flatten);
        var builder = new StripPlanBuilder(new PhysicalPathResolver());
        var plan = Assert.IsType<StripPlan>((await builder.BuildAsync(request, TestContext.Current.CancellationToken)).Plan);
        return (request, builder, plan);
    }

    private static string Hash(StripIntegrationWorkspace workspace, string path) => FileExpectation.Hash(workspace.ReadBytes(path));
}
