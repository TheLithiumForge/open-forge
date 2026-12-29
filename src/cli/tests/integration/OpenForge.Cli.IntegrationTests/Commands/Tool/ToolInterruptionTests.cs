using OpenForge.Cli.Core.Commands.Tool.Install;
using OpenForge.Cli.Core.Commands.Tool.Models;
using OpenForge.Cli.Core.Commands.Tool.Remove;
using OpenForge.Cli.Core.Commands.Tool.Shared.Application;
using OpenForge.Cli.Core.Commands.Tool.Shared.Observation;
using OpenForge.Cli.Core.Framework.Tools.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Interaction.Models;
using OpenForge.Cli.IntegrationTests.Commands.Tool.Shared;
using OpenForge.Cli.IntegrationTests.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Tool;

/// <summary>
/// A cancelled Tool command reports what it had already run and changed. The operations run directly with a token
/// the test cancels at an exact command, which the composed CLI can't do.
/// </summary>
[Trait("Feature", "tool-install"), Trait("Feature", "tool-remove"), Trait("Evidence", "Integration"), Trait("Boundary", "Process")]
public sealed class ToolInterruptionTests : IDisposable
{
    private readonly ToolCommandFixture _fixture = new();
    private readonly WorkspaceLockTestStore _locks = WorkspaceLockTestStore.Create("tool-interruption");
    private readonly CancellationTokenSource _stop = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
    private readonly CliWorkspace _workspace;

    public ToolInterruptionTests()
    {
        _workspace = new CliWorkspace(_fixture.Path, _fixture.Path, CliWorkspaceSelectionMethod.ExplicitWorkspace);
        _ = _locks.Track(_workspace);
    }

    [Fact(DisplayName = "Cancelling during setup keeps the finished install command in the report and changes no file")]
    public async Task InterruptedSetupKeepsTheInstallStep()
    {
        var entry = _fixture.CodeGraph;
        var before = _fixture.Files();
        CancelAt(entry.Setup!.Commands[0]);
        var install = new ToolInstallOperation(Observer, new ToolSteps(_fixture.Processes), new ToolFileApplication(_locks.StoreRoot), Interaction(uninstall: false));

        var result = await install.ExecuteAsync(Request(ToolCommandKind.Install, entry.Id), _stop.Token);

        Assert.Equal(CliSemanticStatus.Interrupted, result.Status);
        Assert.Equal(ToolFindingCode.Interrupted, Assert.Single(result.Findings).Code);
        var tool = Assert.Single(result.Data.Tools);
        Assert.Equal([ToolWire.Done, ToolWire.Interrupted], tool.Steps.Select(step => step.Outcome));
        Assert.All(tool.Changes, change => Assert.Equal(ToolWire.NotStarted, change.Outcome));
        Assert.Equal(before, _fixture.Files());
    }

    [Fact(DisplayName = "Cancelling during the tool's uninstall keeps Open Forge's finished changes and the finished command in the report")]
    public async Task InterruptedUninstallKeepsFinishedWork()
    {
        var entry = _fixture.CodeGraph;
        await InstallAsync(entry);
        CancelAt(entry.Uninstall.Commands[^1]);

        var result = await Remove(uninstall: true).ExecuteAsync(Request(ToolCommandKind.Remove, entry.Id), _stop.Token);

        Assert.Equal(CliSemanticStatus.Interrupted, result.Status);
        Assert.Equal(ToolFindingCode.Interrupted, Assert.Single(result.Findings).Code);
        var tool = Assert.Single(result.Data.Tools);
        Assert.Equal([ToolWire.Done, ToolWire.Interrupted], tool.Steps.Select(step => step.Outcome));
        Assert.All(tool.Changes, change => Assert.Equal(ToolWire.Done, change.Outcome));
        Assert.Empty(_fixture.ConfiguredTools());
        Assert.Null(_fixture.Read(entry.Integrations.Single().Path));
    }

    [Fact(DisplayName = "Cancelling the uninstall question ends as cancelled, with Open Forge's finished changes in the report")]
    public async Task CancelledQuestionIsCancelled()
    {
        var entry = _fixture.CodeGraph;
        await InstallAsync(entry);

        var result = await Remove(uninstall: null).ExecuteAsync(Request(ToolCommandKind.Remove, entry.Id), _stop.Token);

        Assert.Equal(CliSemanticStatus.Interrupted, result.Status);
        var tool = Assert.Single(result.Data.Tools);
        Assert.All(tool.Steps, step => Assert.Equal(ToolWire.NotRun, step.Outcome));
        Assert.All(tool.Changes, change => Assert.Equal(ToolWire.Done, change.Outcome));
        Assert.Empty(_fixture.Processes.Effects);
    }

    public void Dispose()
    {
        _stop.Dispose();
        _locks.Dispose();
        _fixture.Dispose();
    }

    private ToolObserver Observer => new(_fixture.Catalogue, _fixture.Processes);

    private ToolRemoveOperation Remove(bool? uninstall)
        => new(Observer, new ToolSteps(_fixture.Processes), new ToolFileApplication(_locks.StoreRoot), Interaction(uninstall));

    /// <summary>Answers the uninstall question, or cancels it when there is no answer. The plan question is never asked.</summary>
    private static ToolInteraction Interaction(bool? uninstall) => new()
    {
        CanPrompt = true,
        ConfirmPlan = (_, _, _, _) => throw new InvalidOperationException("These runs accept the plan with --yes."),
        ConfirmUninstall = (_, _, _) => ValueTask.FromResult(uninstall is { } answer ? CliPromptReply<bool>.Answered(answer) : CliPromptReply<bool>.Cancelled()),
        Announce = (_, _) => ValueTask.CompletedTask,
    };

    private ToolWriteRequest Request(ToolCommandKind kind, string id)
        => new() { Kind = kind, Id = id, Workspace = _workspace, Format = CliFormat.Text, Yes = kind == ToolCommandKind.Install };

    /// <summary>Installs through the composed CLI, then reports the tool as installed so Remove offers its uninstall.</summary>
    private async Task InstallAsync(ToolEntry entry)
    {
        var installed = await _fixture.RunAsync(ToolCommandFixture.Install(entry.Id, ToolCommandDefinitions.YesOption));
        Assert.Equal(ToolCommandFixture.Exit(CliSemanticStatus.Complete), installed.ExitCode);
        _fixture.Processes.Installed(entry);
        _fixture.Processes.Commands.Clear();
    }

    private void CancelAt(ToolCommand command)
        => _fixture.Processes.OnRun = request =>
        {
            if (request.Command == command) _stop.Cancel();
        };
}
