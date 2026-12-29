using OpenForge.Cli.Core.Commands.Route.List;
using OpenForge.Cli.Core.Commands.Route.Shared.Models.Source;

namespace OpenForge.Cli.IntegrationTests.Commands.Route.List.Shared.Filesystem;

public sealed class RouteListInventorySourceFormRegressionIntegrationTests
{
    [Trait("Boundary", "OS")]
    [Theory(DisplayName = "Route-list inventory reads a file at the top of the main root as an ordinary page"),
        InlineData(".agents/SKILL.md"), InlineData(".agents/index.md"), InlineData(".agents/references.md")]
    [Trait("Feature", "route-list"), Trait("Evidence", "Integration")]
    public async Task RootFilesAreOrdinaryPages(string path)
    {
        using var workspace = RouteListFilesystemIntegrationWorkspace.Create();
        workspace.Write(path, RouteListFilesystemIntegrationWorkspace.OpenForgeMetadata("Root page", "Route"));

        var facts = await workspace.ReadAsync(TestContext.Current.CancellationToken);

        var source = Assert.Single(facts.Sources).Source;
        Assert.Equal((path, RouteSourceKind.Markdown), (source.CanonicalPath, source.Kind));
        Assert.Empty(facts.Findings);
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Route-list inventory retains the accepted finding for a suffix-only source form")]
    [Trait("Feature", "route-list"), Trait("Evidence", "Integration")]
    public async Task EdgeSourceFormsRetainOneAuthoredFormFinding()
    {
        const string path = ".agents/.overwrite.md";
        using var workspace = RouteListFilesystemIntegrationWorkspace.Create();
        workspace.Write(path, "orphan overwrite");
        var before = workspace.SnapshotHashes();

        var facts = await workspace.ReadAsync(TestContext.Current.CancellationToken);

        Assert.Empty(facts.Sources);
        var finding = Assert.Single(facts.Findings);
        Assert.Equal(RouteListFindingCode.AuthoredForm, finding.Code);
        Assert.Equal(path, finding.CanonicalLogicalSubject);
        Assert.Equal(before, workspace.SnapshotHashes());
    }
}
