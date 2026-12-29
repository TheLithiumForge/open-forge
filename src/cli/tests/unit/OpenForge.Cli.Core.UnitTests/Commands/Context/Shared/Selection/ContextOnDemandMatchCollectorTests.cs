using OpenForge.Cli.Core.Commands.Context.Models.Operation;
using OpenForge.Cli.Core.Commands.Context.Models.Request;
using OpenForge.Cli.Core.Commands.Context.Models.Result;
using OpenForge.Cli.Core.Commands.Context.Models.Selection;
using OpenForge.Cli.Core.Commands.Context.Shared.Selection;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads.Models;
using OpenForge.Cli.Core.Framework.Ownership;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Settings.Models.Observation;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.Core.UnitTests.Commands.Context.Shared.Selection;

[Trait("Boundary", "Processing"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
public sealed class ContextOnDemandMatchCollectorTests
{
    private const string Loader = ".agents/loader.md";
    private const string Directives = ".agents/directives/_directives.md";
    private const string Shared = ".agents/directives/shared.md";
    private const string CSharp = ".agents/directives/csharp/_csharp.md";
    private const string Design = ".agents/directives/csharp/design.md";
    private const string Board = ".agents/directives/csharp/board.md";
    private const string Python = ".agents/directives/python.md";
    private const string Docs = ".agents/docs/_docs.md";
    private const string DocsCSharp = ".agents/docs/csharp.md";
    private const string WorkingFile = "src/Game/Board.cs";

    [Fact(DisplayName = "Visible on-demand matches list the untagged matching entry of a loaded catalogue")]
    public void VisibleListsUntaggedMatchingEntryOfLoadedCatalogue()
    {
        var fixture = Fixture.Create(cSharpTags: []);

        var matches = fixture.Collect(ContextOnDemandMatchScope.Visible, [WorkingFile]);

        var match = Assert.Single(matches);
        Assert.Equal(CSharp, match.Path);
        Assert.Equal("directives/csharp", match.Id);
        Assert.Equal("directives/csharp", match.Reference);
        Assert.Equal("C# rules", match.Description);
        Assert.Equal([WorkingFile], match.MatchingPaths);
        Assert.Equal(Directives, match.ExposedBy);
        Assert.Equal(["Directive"], match.Tags);
        var condition = Assert.Single(match.Conditions);
        Assert.Equal(CSharp, condition.Source);
        Assert.Equal(["src/**/*.cs"], condition.Patterns);
    }

    [Fact(DisplayName = "Workspace on-demand matches include descendants of unselected scopes in route order")]
    public void WorkspaceListsDescendantsOfUnselectedScopesInRouteOrder()
    {
        var fixture = Fixture.Create(cSharpTags: []);

        var matches = fixture.Collect(ContextOnDemandMatchScope.Workspace, [WorkingFile]);

        Assert.Equal([CSharp, Design, Board], matches.Select(match => match.Path));
        Assert.Equal(new string?[] { Directives, null, null }, matches.Select(match => match.ExposedBy));
        var board = matches[2];
        Assert.Equal(
            new[] { (CSharp, "src/**/*.cs"), (Board, "**/Board*.cs") },
            board.Conditions.Select(condition => (condition.Source, condition.Patterns.Single())));
        Assert.Equal(["LoadNow", "Directive"], matches[1].Tags);
    }

    [Fact(DisplayName = "On-demand matches require one working path to match every condition in the chain")]
    public void ChainConditionsMustMatchTheSamePath()
    {
        var fixture = Fixture.Create(cSharpTags: []);

        var matches = fixture.Collect(ContextOnDemandMatchScope.Workspace, ["docs/guide.md", "tests/Board.cs"]);

        var match = Assert.Single(matches);
        Assert.Equal(Docs, match.Path);
        Assert.Equal(["docs/guide.md"], match.MatchingPaths);
    }

    [Fact(DisplayName = "On-demand matches ignore case and report the supplied working path")]
    public void MatchingIgnoresCaseAndKeepsSuppliedSpelling()
    {
        var fixture = Fixture.Create(cSharpTags: []);

        var matches = fixture.Collect(ContextOnDemandMatchScope.Visible, ["SRC/Game/BOARD.CS"]);

        var match = Assert.Single(matches);
        Assert.Equal(CSharp, match.Path);
        Assert.Equal(["SRC/Game/BOARD.CS"], match.MatchingPaths);
    }

    [Fact(DisplayName = "Visible on-demand matches leave out entries whose loading tag takes effect")]
    public void VisibleLeavesOutTaggedEntries()
    {
        var fixture = Fixture.Create(cSharpTags: ["LoadNow"]);
        var loaded = fixture.Startup().Where(source => source.Source.CanonicalPath is not (CSharp or Design or Board)).ToArray();

        var visible = fixture.Collect(ContextOnDemandMatchScope.Visible, [WorkingFile], loaded);
        var workspace = fixture.Collect(ContextOnDemandMatchScope.Workspace, [WorkingFile], loaded);

        Assert.Empty(visible);
        Assert.Equal([CSharp, Design, Board], workspace.Select(match => match.Path));
        Assert.Equal(Directives, workspace[0].ExposedBy);
    }

    [Fact(DisplayName = "On-demand matches leave out loaded sources and list rows of a loaded scope")]
    public void LoadedSourcesAreExcludedAndLoadedScopesExposeTheirRows()
    {
        var fixture = Fixture.Create(cSharpTags: ["LoadNow"]);

        var visible = fixture.Collect(ContextOnDemandMatchScope.Visible, [WorkingFile]);
        var workspace = fixture.Collect(ContextOnDemandMatchScope.Workspace, [WorkingFile]);

        Assert.Contains(fixture.Startup(), source => source.Source.CanonicalPath == CSharp);
        var board = Assert.Single(visible);
        Assert.Equal(Board, board.Path);
        Assert.Equal(CSharp, board.ExposedBy);
        Assert.Equal([Board], workspace.Select(match => match.Path));
    }

    [Fact(DisplayName = "On-demand matches are empty without working paths")]
    public void WithoutWorkingPathsNothingIsListed()
    {
        var fixture = Fixture.Create(cSharpTags: []);

        Assert.Empty(fixture.Collect(ContextOnDemandMatchScope.Workspace, []));
    }

    private sealed class Fixture
    {
        private readonly ContextGraph _graph;
        private readonly CliWorkspace _workspace;

        private Fixture(ContextGraph graph, CliWorkspace workspace)
        {
            _graph = graph;
            _workspace = workspace;
        }

        internal static Fixture Create(IReadOnlyList<string> cSharpTags)
        {
            var physicalRoot = Path.GetFullPath("context-on-demand-unit");
            var workspace = new CliWorkspace(physicalRoot, physicalRoot, CliWorkspaceSelectionMethod.CurrentDirectory);
            var layout = WorkspaceLayout.Create(workspace, WorkspaceLayout.DefaultMainRoot);
            var cSharpRow = cSharpTags.Count == 0 ? string.Empty : " - #LoadNow";
            var specs = new[]
            {
                new Spec(Loader, null, null, null, [], null,
                    "- [Rules](directives/_directives.md) - #LoadNow\n- [Docs](docs/_docs.md)"),
                new Spec(Directives, "directives", Loader, "Rules", ["LoadNow", "Directive"], null,
                    "- [Shared](shared.md) - #LoadNow\n"
                    + $"- [C# rules](csharp/_csharp.md){cSharpRow} - applies to `src/**/*.cs`\n"
                    + "- [Python](python.md) - applies to `**/*.py`"),
                new Spec(Shared, "directives/shared", Directives, "Shared", ["LoadNow", "Directive"], null, null),
                new Spec(CSharp, "directives/csharp", Directives, "C# rules", [.. cSharpTags, "Directive"], "src/**/*.cs",
                    "- [C# design](design.md) - #LoadNow\n- [Board rules](board.md) - applies to `**/Board*.cs`"),
                new Spec(Design, "directives/csharp/design", CSharp, "C# design", ["LoadNow", "Directive"], null, null),
                new Spec(Board, "directives/csharp/board", CSharp, "Board rules", ["Directive"], "**/Board*.cs", null),
                new Spec(Python, "directives/python", Directives, "Python", ["Directive"], "**/*.py", null),
                new Spec(Docs, "docs", Loader, "Docs", ["Project"], "docs/**", "- [Docs C#](csharp.md) - applies to `**/*.cs`"),
                new Spec(DocsCSharp, "docs/csharp", Docs, "Docs C#", ["Project"], "**/*.cs", null),
            };
            var sources = specs.Select(spec => spec.Build(layout, physicalRoot)).ToArray();
            var nodes = specs.Select((spec, index) => new SourceRouteNode(
                sources[index].LogicalSource!.Identity,
                spec.Parent is null ? SourceRouteParentState.None : SourceRouteParentState.Resolved,
                spec.Parent is null ? [] : [spec.Parent],
                specs.Where(child => child.Parent == spec.Path).Select(child => child.Path)));
            var catalogue = new SourceCatalogue(layout, [], sources.Select(source => source.LogicalSource!), [], false);
            var observation = new WorkspaceLayoutRead(WorkspaceLayoutReadState.Ready,
                WorkspaceSettingsRead.Absent(Path.Combine(physicalRoot, WorkspaceSettingsDefinitions.RelativePath)),
                WorkspaceOwnershipRead.Absent(Path.Combine(physicalRoot, WorkspaceOwnershipDefinitions.RelativePath)), layout, [], []);
            var entry = new Spec(SourceLogicalPath.WorkspaceEntryPath, null, null, null, [], null, null).Build(layout, physicalRoot);
            var routeFacts = new SourceRouteFacts(
                new SourceRouteTopology(nodes, [Directives, Docs]),
                sources.Select(source => new SourceRouteFact(source.LogicalSource!.Identity, SourceRouteState.Routed, true)),
                [],
                true,
                false);
            return new Fixture(new ContextGraph(observation, catalogue, routeFacts, entry, sources), workspace);
        }

        internal IReadOnlyList<ContextSelectedGraphSource> Startup(IReadOnlyList<string>? workingPaths = null)
            => new ContextLoadingClosureResolver()
                .Resolve(_graph, [], new ContextSelectionAccumulator(), workingPaths ?? [WorkingFile], workingPathsSupplied: true)
                .Selection.CombinedSources;

        internal IReadOnlyList<ContextOnDemandMatch> Collect(
            ContextOnDemandMatchScope scope,
            IReadOnlyList<string> workingPaths,
            IReadOnlyList<ContextSelectedGraphSource>? loaded = null)
        {
            var request = new ContextRequest(
                workspace: _workspace,
                sourceReferences: [],
                additionsOnly: false,
                content: new ContextContentSelection(supplied: [], effective: []),
                linkExpansion: ContextLinkExpansion.None,
                suppliedDetail: null,
                effectiveView: CliDetail.Minimal)
            {
                WorkingPaths = workingPaths,
                WorkingPathsSupplied = workingPaths.Count != 0,
                OnDemandMatches = scope,
            };
            return ContextOnDemandMatchCollector.Collect(request, _graph, loaded ?? Startup(workingPaths));
        }
    }

    private sealed record Spec(
        string Path,
        string? Id,
        string? Parent,
        string? Description,
        IReadOnlyList<string> Tags,
        string? ApplyTo,
        string? Entries)
    {
        internal ContextGraphSource Build(WorkspaceLayout layout, string physicalRoot)
        {
            var form = Path switch
            {
                Loader => SourceDocumentForm.Loader,
                _ when System.IO.Path.GetFileName(Path).StartsWith('_') => SourceDocumentForm.CanonicalEntrypoint,
                _ => SourceDocumentForm.Markdown,
            };
            var frontmatter = Description is null
                ? string.Empty
                : $"---\nopen-forge:\n  description: {Description}\n  tags: [{string.Join(", ", Tags)}]\n"
                    + (ApplyTo is null ? string.Empty : $"  applyTo: [\"{ApplyTo}\"]\n")
                    + "---\n";
            var title = $"# {Description ?? "Loader"}";
            var text = frontmatter + (Entries is null
                ? $"{title}\n"
                : OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed { Entries = Entries, Prefix = title }));
            var physical = System.IO.Path.Combine(physicalRoot, Path.Replace('/', System.IO.Path.DirectorySeparatorChar));
            var layer = new SourceLayer(Path, physical, form, SourceLayerKind.Base);
            var identity = new SourceLogicalIdentity(Id ?? SourceWorkspaceRelativePath.LiteralReferencePrefix + Path, Path);
            var document = new MarkdownDocumentParser().Parse(text);
            return new ContextGraphSource(
                layout: layout,
                logicalSource: new SourceLogicalSource(identity, layer),
                id: Id,
                canonicalPath: Path,
                form: form,
                routeState: SourceRouteState.Routed,
                route: Id,
                metadata: new SourceAuthoredMetadataParser().Parse(document, form),
                generatedEntries: SourceGeneratedEntriesParser.Parse(document),
                layers: [new ContextGraphLayer
                {
                    Kind = SourceLayerKind.Base,
                    CanonicalPath = Path,
                    PhysicalPath = physical,
                    ReadState = FileReadState.Complete,
                    Text = text,
                    Document = document,
                }]);
        }
    }
}
