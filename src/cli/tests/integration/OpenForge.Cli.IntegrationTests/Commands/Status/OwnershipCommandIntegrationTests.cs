using System.Text.Json;
using OpenForge.Cli.Core.Framework.Ownership;

namespace OpenForge.Cli.IntegrationTests.Commands.Status;

[Trait("Feature", "ownership-operational-readers"), Trait("Evidence", "Integration")]
public sealed class OwnershipCommandIntegrationTests
{
    [Trait("Boundary", "Host")]
    [Theory(DisplayName = "Status, Doctor and Index name a damaged ownership record once and never read an older record")]
    [InlineData("missing"), InlineData("malformed"), InlineData("folder")]
    public async Task MissingOrMalformedOwnershipPreservesTheOwnershipBoundary(string condition)
    {
        var damaged = condition != "missing";
        using var workspace = await StatusIntegrationWorkspace.CreateInstalledAsync("ownership-command");
        if (condition == "malformed") workspace.OverwriteInstalledText(WorkspaceOwnershipDefinitions.RelativePath, "malformed lock bytes");
        else if (condition == "folder") workspace.ReplaceInstalledTargetWithDirectory(WorkspaceOwnershipDefinitions.RelativePath);
        else workspace.DeleteInstalledTarget(WorkspaceOwnershipDefinitions.RelativePath);
        var before = workspace.SnapshotHashes();
        var recovery = StatusRecoveryCatalogue.SnapshotEntries(workspace.RecoveryDirectory());

        var statusRun = await StatusIntegrationApplication.RunAsync(workspace, "status", "--workspace", workspace.Path, "--format", "json", "--detail", "full");
        Assert.Equal(damaged ? 3 : 0, statusRun.ExitCode);
        using var status = StatusIntegrationApplication.ParseJson(statusRun);
        var facts = status.RootElement.GetProperty("data");
        Assert.True(facts.GetProperty("context").GetProperty("startup").GetProperty("current").GetProperty("files").GetInt64() > 0);
        var counts = status.RootElement.GetProperty("counts");
        var statusFindings = status.RootElement.GetProperty("findings").EnumerateArray().ToArray();
        if (damaged)
        {
            Assert.Equal("status.ownership-record-unreadable", Assert.Single(statusFindings).GetProperty("code").GetString());
            Assert.False(facts.TryGetProperty("frameworkFiles", out _));
            Assert.Equal(JsonValueKind.Null, facts.GetProperty("extensions").ValueKind);
            Assert.Equal(JsonValueKind.Null, facts.GetProperty("libraries").ValueKind);
            Assert.All(["entriesSectionsCurrent", "frameworkFilesCurrent", "extensionsInstalled", "librariesRegistered"],
                name => Assert.Equal(JsonValueKind.Null, counts.GetProperty(name).ValueKind));
        }
        else
        {
            Assert.Empty(facts.GetProperty("frameworkFiles").EnumerateArray());
            Assert.Empty(facts.GetProperty("extensions").EnumerateArray());
            Assert.Empty(facts.GetProperty("libraries").EnumerateArray());
            Assert.All(statusFindings, finding =>
                Assert.EndsWith("ownership-observation", finding.GetProperty("code").GetString(), StringComparison.Ordinal));
        }

        var doctorRun = await StatusIntegrationApplication.RunAsync(workspace, "doctor", "--workspace", workspace.Path, "--format", "json", "--detail", "full");
        using var doctor = StatusIntegrationApplication.ParseJson(doctorRun);
        var findings = doctor.RootElement.GetProperty("findings").EnumerateArray().ToArray();
        if (damaged)
        {
            Assert.Single(findings, finding => finding.GetProperty("code").GetString() == "framework.lifecycle-evidence-unavailable");
            Assert.DoesNotContain(findings, finding => finding.GetProperty("code").GetString()!.EndsWith("ownership-observation", StringComparison.Ordinal));

            var indexRun = await StatusIntegrationApplication.RunAsync(workspace, "index", "--dry-run", "--workspace", workspace.Path, "--format", "json");
            Assert.Equal(5, indexRun.ExitCode);
            using var index = JsonDocument.Parse(indexRun.StandardOutput);
            Assert.Contains(WorkspaceOwnershipDefinitions.RelativePath,
                Assert.Single(index.RootElement.GetProperty("findings").EnumerateArray()).GetProperty("message").GetString(), StringComparison.Ordinal);
        }
        else
        {
            foreach (var code in new[] { "framework.ownership-observation", "extension.ownership-observation", "library.ownership-observation" })
            {
                var finding = Assert.Single(findings, finding => finding.GetProperty("code").GetString() == code);
                Assert.Equal("info", finding.GetProperty("severity").GetString());
                Assert.Equal("informational", finding.GetProperty("resolution").GetString());
            }
        }
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.Equal(recovery, StatusRecoveryCatalogue.SnapshotEntries(workspace.RecoveryDirectory()));
    }
}
