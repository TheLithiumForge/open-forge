using System.CommandLine;
using OpenForge.Cli.Core.Commands.Context;
using OpenForge.Cli.Core.Commands.Context.Models.Binding;
using OpenForge.Cli.Core.Commands.Context.Models.Request;
using OpenForge.Cli.Core.Commands.Context.Models.Result;
using OpenForge.Cli.Core.Commands.Context.Models.Selection;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Shell.Composition.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Invocation.Models;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;
using OpenForge.Cli.Core.Shell.Presentation.Models;

namespace OpenForge.Cli.Core.UnitTests.Commands.Context;

public sealed class ContextBindingContractTests
{
    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Context symbols expose the exact direct-root operand and operation options"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    public void SymbolsExposeExactDirectGrammar()
    {
        var symbols = ContextBinding.CreateSymbols();

        Assert.Equal("context", symbols.ContextCommand.Name);
        Assert.Empty(symbols.ContextCommand.Aliases);
        Assert.Empty(symbols.ContextCommand.Subcommands);
        Assert.Single(symbols.ContextCommand.Arguments);
        Assert.Equal("source-reference", symbols.Sources.Name);
        Assert.Equal(ArgumentArity.ZeroOrMore, symbols.Sources.Arity);
        Assert.Equal(typeof(string[]), symbols.Sources.ValueType);
        Assert.Equal(
            ["--additions-only", "--content", "--follow-links", "--for", "--on-demand-matches"],
            symbols.ContextCommand.Options.Select(option => option.Name));
        Assert.Equal(ArgumentArity.Zero, symbols.AdditionsOnly.Arity);
        Assert.Equal(ArgumentArity.ZeroOrMore, symbols.Content.Arity);
        Assert.Equal(ArgumentArity.ZeroOrMore, symbols.FollowLinks.Arity);
        Assert.False(symbols.Content.AllowMultipleArgumentsPerToken);
        Assert.False(symbols.FollowLinks.AllowMultipleArgumentsPerToken);
        Assert.Equal("part[,part...]", symbols.Content.HelpName);
        Assert.Equal("positive-depth|all", symbols.FollowLinks.HelpName);
        Assert.Equal(ArgumentArity.ZeroOrMore, symbols.For.Arity);
        Assert.Equal("path", symbols.For.HelpName);
        Assert.Equal(ArgumentArity.ZeroOrMore, symbols.OnDemandMatches.Arity);
        Assert.False(symbols.OnDemandMatches.AllowMultipleArgumentsPerToken);
        Assert.Equal("visible|workspace", symbols.OnDemandMatches.HelpName);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Context binding reads the on-demand match scope and defaults to visible"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    [InlineData(null, "Visible")]
    [InlineData("visible", "Visible")]
    [InlineData("workspace", "Workspace")]
    public void BindingReadsOnDemandMatchScope(string? value, string expected)
    {
        var symbols = ContextBinding.CreateSymbols();
        string[] arguments = value is null ? ["--for", "src/main.cs"] : ["--for", "src/main.cs", $"--on-demand-matches={value}"];

        var bound = new ContextRequestBinder(symbols).Bind(
            new CliBindingParse(symbols.ContextCommand.Parse(arguments), arguments),
            Invocation(CliDetail.Minimal));

        Assert.Equal(Enum.Parse<ContextOnDemandMatchScope>(expected), Assert.IsType<ContextRequest>(bound.Request).OnDemandMatches);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Context binding preserves operand order, idempotent additions, canonical content, link depth, and supplied view"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    public void BindingPreservesNormalizedRequest()
    {
        var symbols = ContextBinding.CreateSymbols();
        string[] arguments =
        [
            "alpha", ".agents/docs.md", "alpha",
            "--additions-only", "--additions-only",
            @"--content=section:Rules\, Limits,body,paths,body",
            "--follow-links=2",
        ];
        var parse = symbols.ContextCommand.Parse(arguments);
        var bound = new ContextRequestBinder(symbols).Bind(
            new CliBindingParse(parse, arguments),
            Invocation(CliDetail.Minimal));

        var request = Assert.IsType<ContextRequest>(bound.Request);
        Assert.Null(bound.InvalidResult);
        Assert.Equal(["alpha", ".agents/docs.md", "alpha"], request.SourceReferences);
        Assert.True(request.AdditionsOnly);
        Assert.Equal(
            ["section:Rules, Limits", "body", "paths", "body"],
            request.Content.Supplied.Select(value => value.CanonicalValue));
        Assert.Equal(
            ["paths", "body", "section:Rules, Limits"],
            request.Content.Effective.Select(value => value.CanonicalValue));
        Assert.Equal(ContextLinkExpansionMode.Bounded, request.LinkExpansion.Mode);
        Assert.Equal(2, request.LinkExpansion.Depth);
        Assert.Null(request.SuppliedDetail);
        Assert.Equal(CliDetail.Minimal, request.EffectiveView);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Context binding consumes typed parser values across native option forms"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    [InlineData("equals")]
    [InlineData("colon")]
    [InlineData("separate")]
    public void BindingConsumesTypedNativeOptionValues(string form)
    {
        var symbols = ContextBinding.CreateSymbols();
        string[] arguments = form switch
        {
            "equals" => ["alpha", "--content=body", "--follow-links=2"],
            "colon" => ["alpha", "--content:body", "--follow-links:2"],
            "separate" => ["alpha", "--content", "body", "--follow-links", "2"],
            _ => throw new ArgumentOutOfRangeException(nameof(form), form, "The native option value form is not defined."),
        };

        var bound = new ContextRequestBinder(symbols).Bind(
            new CliBindingParse(symbols.ContextCommand.Parse(arguments), arguments),
            Invocation(CliDetail.Minimal, suppliedDetail: true));

        var request = Assert.IsType<ContextRequest>(bound.Request);
        Assert.Equal(["body"], request.Content.Supplied.Select(value => value.CanonicalValue));
        Assert.Equal(ContextLinkExpansionMode.Bounded, request.LinkExpansion.Mode);
        Assert.Equal(2, request.LinkExpansion.Depth);
        Assert.Equal(CliDetail.Minimal, request.SuppliedDetail);
        Assert.Equal(CliDetail.Minimal, request.EffectiveView);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Context normalizes and deduplicates repeated working paths"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    public void BindingNormalizesRepeatedWorkingPaths()
    {
        var symbols = ContextBinding.CreateSymbols();
        string[] arguments = [
            "--for", "src/./main.cs",
            "--for=src/../src/main.cs",
            "--for", "docs/readme.md",
        ];
        var bound = new ContextRequestBinder(symbols).Bind(
            new CliBindingParse(symbols.ContextCommand.Parse(arguments), arguments),
            Invocation(CliDetail.Standard));

        var request = Assert.IsType<ContextRequest>(bound.Request);
        Assert.True(request.WorkingPathsSupplied);
        Assert.Equal(["src/main.cs", "docs/readme.md"], request.WorkingPaths);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Context binding returns typed invalid results for exact semantic input errors"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    [InlineData("additions-without-source", "context.invalid-input")]
    [InlineData("repeated-content", "context.invalid-content")]
    [InlineData("empty-content-part", "context.invalid-content")]
    [InlineData("zero-link-depth", "context.invalid-link-depth")]
    [InlineData("repeated-link-depth", "context.invalid-link-depth")]
    [InlineData("invalid-source", "context.invalid-source")]
    [InlineData("invalid-for-path", "context.invalid-working-path")]
    [InlineData("additions-only-for-without-source", "context.invalid-input")]
    [InlineData("unknown-on-demand-matches", "context.invalid-on-demand-matches")]
    [InlineData("differently-cased-on-demand-matches", "context.invalid-on-demand-matches")]
    [InlineData("repeated-on-demand-matches", "context.invalid-on-demand-matches")]
    public void BindingFormsTypedInvalidResults(string scenario, string expectedCode)
    {
        var symbols = ContextBinding.CreateSymbols();
        var arguments = InvalidArguments(scenario);
        var parse = symbols.ContextCommand.Parse(arguments);
        var bound = new ContextRequestBinder(symbols).Bind(
            new CliBindingParse(parse, arguments),
            Invocation(CliDetail.Standard));

        var result = Assert.IsType<ContextResult>(bound.InvalidResult);
        Assert.Null(bound.Request);
        Assert.Equal(CliSemanticStatus.Invalid, result.Status);
        Assert.Equal(ContextCoverageState.NotStarted, result.Coverage.State);
        var finding = Assert.Single(
            result.Findings,
            value => ContextDefinitions.Read(value.Code).Code == expectedCode);
        if (scenario == "invalid-source")
        {
            Assert.Equal(ContextInvalidSourceKind.Other, finding.InvalidSourceKind);
        }
        Assert.Equal("open-forge context --help", Assert.IsType<CliNextAction>(result.Next).Command);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Context definitions expose only the accepted ordered finding vocabulary and fixed statuses"), Trait("Feature", "context"), Trait("Evidence", "Unit")]
    public void DefinitionsExposeExactFindingVocabulary()
    {
        Assert.Equal(
        [
            ("context.invalid-input", CliSemanticStatus.Invalid),
            ("context.invalid-source", CliSemanticStatus.Invalid),
            ("context.invalid-content", CliSemanticStatus.Invalid),
            ("context.invalid-link-depth", CliSemanticStatus.Invalid),
            ("context.invalid-working-path", CliSemanticStatus.Invalid),
            ("context.invalid-on-demand-matches", CliSemanticStatus.Invalid),
            ("context.workspace-unavailable", CliSemanticStatus.Blocked),
            ("context.workspace-unsafe", CliSemanticStatus.Blocked),
            ("context.source-ambiguous", CliSemanticStatus.Blocked),
            ("context.source-unsafe", CliSemanticStatus.Blocked),
            ("context.overwrite-ambiguous", CliSemanticStatus.Blocked),
            ("context.target-ambiguous", CliSemanticStatus.Blocked),
            ("context.target-unsafe", CliSemanticStatus.Blocked),
            ("context.closure-unavailable", CliSemanticStatus.Incomplete),
            ("context.applicability-pending", CliSemanticStatus.Incomplete),
            ("context.applicability-invalid", CliSemanticStatus.Incomplete),
            ("context.layer-unavailable", CliSemanticStatus.Incomplete),
            ("context.invalid-encoding", CliSemanticStatus.Incomplete),
            ("context.markdown-unavailable", CliSemanticStatus.Incomplete),
            ("context.target-missing", CliSemanticStatus.Incomplete),
            ("context.fragment-missing", CliSemanticStatus.Incomplete),
            (ContextDefinitions.Read(ContextFindingCode.LineOutOfRange).Code, CliSemanticStatus.Incomplete),
            (ContextDefinitions.Read(ContextFindingCode.SymbolMissing).Code, CliSemanticStatus.Incomplete),
            ("context.link-encoding-invalid", CliSemanticStatus.Incomplete),
            ("context.target-unreadable", CliSemanticStatus.Incomplete),
            ("context.section-ambiguous", CliSemanticStatus.Incomplete),
            ("context.projection-unavailable", CliSemanticStatus.Incomplete),
            ("context.identity-collision", CliSemanticStatus.Attention),
            ("context.target-case-mismatch", CliSemanticStatus.Attention),
            ("context.frontmatter-missing", CliSemanticStatus.Attention),
            ("context.section-missing", CliSemanticStatus.Attention),
            ("context.operation-failed", CliSemanticStatus.Failed),
            ("context.interrupted", CliSemanticStatus.Interrupted),
        ],
            Enum.GetValues<ContextFindingCode>()
                .Select(ContextDefinitions.Read)
                .Select(value => (value.Code, value.Status)));
    }

    private static CliInvocation Invocation(CliDetail view, bool suppliedDetail = false)
    {
        var root = Path.GetFullPath(Path.Combine(Path.GetTempPath(), "context-binding-contract"));
        var workspace = new CliWorkspace(root, root, CliWorkspaceSelectionMethod.CurrentDirectory);
        return new CliInvocation(
            new CliProcessIdentity("open-forge", "1.0.0"),
            new CliPresentation(CliFormat.Text, view, null),
            CliTerminalMode.None,
            new CliWorkspaceRequest(null, root),
            workspace)
        {
            SuppliedDetail = suppliedDetail ? view : null,
        };
    }

    private static string[] InvalidArguments(string scenario)
        => scenario switch
        {
            "additions-without-source" => ["--additions-only"],
            "repeated-content" => ["--content=body", "--content=body"],
            "empty-content-part" => ["--content=body,,headings"],
            "zero-link-depth" => ["--follow-links=0"],
            "repeated-link-depth" => ["--follow-links=1", "--follow-links=1"],
            "invalid-source" => [".agents/../outside.md"],
            "invalid-for-path" => ["--for", "../outside.cs"],
            "additions-only-for-without-source" => ["--additions-only", "--for", "src/main.cs"],
            "unknown-on-demand-matches" => ["--for", "src/main.cs", "--on-demand-matches", "all"],
            "differently-cased-on-demand-matches" => ["--for", "src/main.cs", "--on-demand-matches", "Workspace"],
            "repeated-on-demand-matches" => ["--on-demand-matches", "visible", "--on-demand-matches", "visible"],
            _ => throw new ArgumentOutOfRangeException(nameof(scenario), scenario, "The Context invalid binding scenario is not defined."),
        };
}
