using OpenForge.Cli.Core.Commands.Tool.Models;
using OpenForge.Cli.Core.Commands.Tool.Shared.Application;
using OpenForge.Cli.Core.Framework.Recovery;
using OpenForge.Cli.Core.Framework.Recovery.Models.Catalogue;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Presentation.Shared.Models;
using OpenForge.Cli.Core.Presentation.Shared.Selection;
using OpenForge.Cli.Core.Presentation.Shared.Selection.Models;
using OpenForge.Cli.Core.Presentation.Tool;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.IntegrationTests.Commands.Tool.Shared;
using OpenForge.Cli.IntegrationTests.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Tool;

/// <summary>A write that stops part-way keeps its recovery bundle, and the report says where it is.</summary>
[Trait("Feature", "tool-install"), Trait("Evidence", "Integration"), Trait("Boundary", "Output")]
public sealed class ToolRecoveryReportTests
{
    private const string ConcurrentSettings = """{"other":true}""";

    [Fact(DisplayName = "A settings change after planning stops the write, and the report names the kept recovery bundle")]
    public async Task ReportsTheKeptBundle()
    {
        using var fixture = new ToolCommandFixture();
        using var locks = WorkspaceLockTestStore.Create("tool-recovery-report");
        var workspace = new CliWorkspace(fixture.Path, fixture.Path, CliWorkspaceSelectionMethod.ExplicitWorkspace);
        _ = locks.Track(workspace);
        var token = TestContext.Current.CancellationToken;
        var entry = fixture.CodebaseMemory;
        var plan = await ToolEditPlanner.PlanAsync(entry, workspace, removal: false, token);
        Assert.Null(plan.Conflict);
        fixture.Write(WorkspaceSettingsDefinitions.RelativePath, ConcurrentSettings);

        var applied = await new ToolFileApplication(locks.StoreRoot).ApplyAsync(workspace, ToolCommandKind.Install, plan.Edits, token);

        Assert.Equal(1, applied.Applied);
        Assert.Equal(ToolFindingCode.TargetChangedDuringApply, applied.Failure);
        Assert.NotNull(fixture.Read(entry.Integrations.Single().Path));
        Assert.Equal(ConcurrentSettings, fixture.Read(WorkspaceSettingsDefinitions.RelativePath));
        var bundle = Assert.Single((await RecoveryBundleCatalogue.ReadAsync(workspace, token)).Candidates);
        Assert.Equal(RecoveryBundleIntegrity.Verified, bundle.Integrity);
        Assert.Equal(bundle.Path, applied.RecoveryPath);

        var request = new ToolWriteRequest { Kind = ToolCommandKind.Install, Id = entry.Id, Workspace = workspace, Format = CliFormat.Text, Yes = true };
        var finding = new ToolFinding(ToolFindingCode.TargetChangedDuringApply, CliSemanticStatus.Failed, entry.Id, applied.Cause);
        var result = ToolResults.Create(request, CliSemanticStatus.Failed, [], [finding]) with { RecoveryPath = applied.RecoveryPath };
        var report = CliReportSelection.Select(result, new CliSelection(CliDetail.Standard), ToolWritePresentation.Rendering).Report;

        Assert.Equal(new CliRecovery(bundle.Path, CliRecoveryDisposition.Retained), report.Recovery);
        Assert.Contains(bundle.Path, Assert.Single(report.Findings).Message, StringComparison.Ordinal);
    }
}
