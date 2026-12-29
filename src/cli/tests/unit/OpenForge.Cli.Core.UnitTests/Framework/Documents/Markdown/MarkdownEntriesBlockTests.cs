using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;
using OpenForge.Cli.Core.Framework.Sources.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Loading;
using OpenForge.Cli.Core.Framework.Sources.Models.Routing;
using OpenForge.Cli.Core.Framework.Sources.Routing;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.UnitTests.Framework.Documents.Markdown;

public sealed class MarkdownEntriesBlockTests
{
    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Generated Entries ApplyTo rows round-trip patterns with commas spaces and literal backticks")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void ApplyToRowsRoundTripCodeSpans()
    {
        var patterns = new[]
        {
            "**/*.cs",
            "{src,test}/**/*.cs",
            "[a-z].cs",
            "{a[,]b,c}.cs",
            "folder,sub/has space.cs",
            "`literal`/name`",
            "`leading/name",
            "trailing/name`",
            "`",
            "``",
            "   ",
        }
            .Select(ParsePattern)
            .ToArray();
        var line = "- [C# rules](rules.md) - #Guide"
            + MarkdownEntryRowFormatter.FormatApplyToSuffix(patterns);

        var generated = SourceGeneratedEntriesParser.Parse(
            new MarkdownDocumentParser().Parse("## Entries\n\n" + line + "\n"));
        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, LoaderContents(line));

        Assert.Equal(SourceGeneratedEntriesState.Complete, generated.State);
        Assert.Equal(patterns.Select(pattern => pattern.Text),
            Assert.Single(generated.Entries).ApplyTo.Select(pattern => pattern.Text));
        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Single(loader.Destinations);
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Generated Entries preserves legacy tagless rows and supports a tagless ApplyTo suffix")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void TaglessRowsRemainValid()
    {
        Assert.True(MarkdownEntryRowParser.TryParse("- [Legacy](legacy.md)", out var legacy, out _));
        Assert.NotNull(legacy);
        Assert.Empty(legacy.Tags);
        Assert.Empty(legacy.ApplyTo);

        var generated = SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(
            "## Entries\n\n- [Conditional](conditional.md) - applies to `**/*.cs`\n"));

        Assert.Equal(SourceGeneratedEntriesState.Complete, generated.State);
        Assert.Equal("**/*.cs", Assert.Single(Assert.Single(generated.Entries).ApplyTo).Text);
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "A line whose condition nobody can read is reported, because skipping it could unload a rule"),
        InlineData("- [C# rules](rules.md) - #Guide - applies to `../secret`"),
        InlineData("- [Rules](rules/_rules.md) - #LoadNow - applies to `../secret`"),
        InlineData("- [Rules](rules/_rules.md) #LoadNow applies to ")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void MalformedApplyToRowsAreUnavailable(string line)
    {
        var generated = SourceGeneratedEntriesParser.Parse(
            new MarkdownDocumentParser().Parse("## Entries\n\n" + line + "\n"));
        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, LoaderContents(line));

        Assert.Equal(SourceGeneratedEntriesState.Unavailable, generated.State);
        Assert.False(string.IsNullOrWhiteSpace(generated.Cause));
        Assert.Equal(SourceLoaderEntriesParseState.Malformed, loader.State);
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "A person's own line among the rows declares nothing"),
        InlineData("- Monday: called the supplier"),
        InlineData("- [ ] Ask Ana about billing"),
        InlineData("- [Wiki](https://wiki.example/x)"),
        InlineData("- [Wiki](https://wiki.example/x) - our wiki"),
        InlineData("- [Setup](#setup)"),
        InlineData("- [Guide](guide.md): how to start"),
        InlineData("- [Release](release.md) - ask in #releases before you ship"),
        InlineData("- [Release](release.md) - see issue #42"),
        InlineData("- [![icon](i.png) Docs](docs.md)")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void OwnLinesDeclareNothing(string line)
    {
        var source = LoaderContents("- [Rules](rules/_rules.md) - #LoadNow\n" + line + "\n- [Maps](maps/_maps.md) - #Map");

        var generated = SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(source));
        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, source);

        Assert.Equal(SourceGeneratedEntriesState.Complete, generated.State);
        Assert.Equal(["rules/_rules.md", "maps/_maps.md"], generated.Entries.Select(entry => entry.Destination));
        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Equal([".agents/rules/_rules.md", ".agents/maps/_maps.md"], loader.Destinations.Select(destination => destination.CanonicalPath));
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "A person's row doesn't have to be written exactly like a generated one"),
        InlineData("- [Rules](rules/_rules.md) #LoadNow", "Rules", "LoadNow", ""),
        InlineData("- [Rules](rules/_rules.md) - #LoadNow, #Team", "Rules", "LoadNow Team", ""),
        InlineData("- [Rules [v2]](rules/_rules.md) - #LoadNow", "Rules [v2]", "LoadNow", ""),
        InlineData("- [snake\\_case](rules/_rules.md) - #Guide", "snake_case", "Guide", ""),
        InlineData("- [Rules](rules/_rules.md) - #LoadNow - applies to **/*.cs", "Rules", "LoadNow", "**/*.cs"),
        InlineData("- [Rules](rules/_rules.md) - #Guide - applies to `**/*.cs, other.cs", "Rules", "Guide", "**/*.cs other.cs"),
        InlineData("- [Rules](rules/_rules.md) #LoadNow - read before every release", "Rules: read before every release", "LoadNow", "")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void LooseRowsAreRead(string line, string label, string tags, string applyTo)
    {
        var entry = Assert.Single(SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(LoaderContents(line))).Entries);

        Assert.Equal((label, tags, applyTo), (entry.Description, string.Join(' ', entry.Tags), string.Join(' ', entry.ApplyTo.Select(pattern => pattern.Text))));
        Assert.Equal(SourceLoaderEntriesParseState.Valid, SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, LoaderContents(line)).State);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Entries owns only the first top-level dash-space list inside its section")]
    [InlineData("## Entries\n\n- one\n- two\n", "- one\n- two\n", "\n")]
    [InlineData("## Entries\n\nBefore.\n\n- one\n", "- one\n", "\n")]
    [InlineData("## Entries\n\n- one\nAfter.\n", "- one\n", "\n")]
    [InlineData("## Entries\n\nBefore.\n\n- one\n\nAfter.\n", "- one\n", "\n")]
    [InlineData("## Entries\n\n\n- one\n\n\n", "- one\n", "\n")]
    [InlineData("## Entries\n\n- none - No entries - #Empty\n", "- none - No entries - #Empty\n", "\n")]
    [InlineData("## Entries\n\n- one\n\n- authored\n", "- one\n", "\n")]
    [InlineData("## Entries\r\n\r\nBefore.\r\n- one\r\nAfter.\r\n", "- one\r\n", "\r\n")]
    [InlineData("## Entries\n\n### Detail\n\n- one\n", "- one\n", "\n")]
    [InlineData("## Entries\n\n- one\n\n## Other\n- authored\n", "- one\n", "\n")]
    [InlineData("## Entries\n\n- one", "- one", "\n")]
    [Trait("Feature", "markdown-documents"), Trait("Evidence", "Unit")]
    public void FirstListBoundary(string source, string expected, string lineEnding)
    {
        var document = new MarkdownDocumentParser().Parse(source);
        var block = Assert.IsType<MarkdownEntriesBlock>(document.GeneratedRegion.EntriesBlock);

        Assert.True(block.Exists);
        Assert.Equal(expected, source[block.Span.Start..block.Span.End]);
        Assert.Equal(source.IndexOf(expected, StringComparison.Ordinal), block.Span.Start);
        Assert.Equal(lineEnding, block.LineEnding);
        Assert.Equal(block.Span, document.GeneratedRegion.OmissionSpan);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "An Entries section without a list has an empty insertion point before authored text")]
    [InlineData("## Entries", 10)]
    [InlineData("## Entries\n\nAuthored.\n", 12)]
    [InlineData("## Entries\r\n\r\nAuthored.\r\n", 14)]
    [Trait("Feature", "markdown-documents"), Trait("Evidence", "Unit")]
    public void MissingListHasInsertionPoint(string source, int expectedStart)
    {
        var block = Assert.IsType<MarkdownEntriesBlock>(new MarkdownDocumentParser().Parse(source).GeneratedRegion.EntriesBlock);

        Assert.False(block.Exists);
        Assert.Equal(expectedStart, block.Span.Start);
        Assert.Equal(0, block.Span.Length);
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Loader and generated-entry readers ignore prose and later authored lists")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void ReadersUseTheSameFirstList()
    {
        const string source = "# Loader\n\n## Entries\n\nBefore.\n\n- [Root](root/_root.md) - #Root\n\nAfter.\n\n- [Authored](authored/_authored.md) - #Authored\n";

        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, source);
        var generated = SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(source));

        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Equal(".agents/root/_root.md", Assert.Single(loader.Destinations).CanonicalPath);
        Assert.Equal(SourceGeneratedEntriesState.Complete, generated.State);
        Assert.Equal("root/_root.md", Assert.Single(generated.Entries).Destination);
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "First generated list spans blank-separated rows and preserves authored exterior")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void FirstListSpansBlankSeparatedRowsAndPreservesExterior(string lineEnding)
    {
        var prefix = "# Loader" + lineEnding + lineEnding + "## Entries" + lineEnding + lineEnding + "Before." + lineEnding + lineEnding;
        var generated = "- [Root](root/_root.md) - #Root" + lineEnding + lineEnding
            + "- [Child](child/_child.md) - #Child" + lineEnding;
        var suffix = lineEnding + "After." + lineEnding + lineEnding
            + "- [Authored](authored/_authored.md) - #Authored" + lineEnding;
        var source = prefix + generated + suffix;
        var document = new MarkdownDocumentParser().Parse(source);
        var block = Assert.IsType<MarkdownEntriesBlock>(document.GeneratedRegion.EntriesBlock);

        Assert.Equal(generated, source[block.Span.Start..block.Span.End]);
        Assert.Equal(prefix, source[..block.Span.Start]);
        Assert.Equal(suffix, source[block.Span.End..]);

        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, source);
        var generatedEntries = SourceGeneratedEntriesParser.Parse(document);
        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Equal(2, loader.Destinations.Count);
        Assert.Equal(SourceGeneratedEntriesState.Complete, generatedEntries.State);
        Assert.Equal(2, generatedEntries.Entries.Count);
        Assert.Equal(["root/_root.md", "child/_child.md"], generatedEntries.Entries.Select(entry => entry.Destination));
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "A blank-separated plain authored row remains outside generated Entries")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void BlankSeparatedPlainAuthoredRowPreservesExterior(string lineEnding)
    {
        var prefix = "# Loader" + lineEnding + lineEnding + "## Entries" + lineEnding + lineEnding;
        var generated = "- [Root](root/_root.md) - #Root" + lineEnding;
        var authored = "- authored prose" + lineEnding;
        var source = prefix + generated + lineEnding + authored;
        var document = new MarkdownDocumentParser().Parse(source);
        var block = Assert.IsType<MarkdownEntriesBlock>(document.GeneratedRegion.EntriesBlock);

        Assert.Equal(generated, source[block.Span.Start..block.Span.End]);
        Assert.Equal(prefix, source[..block.Span.Start]);
        Assert.Equal(lineEnding + authored, source[block.Span.End..]);

        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, source);
        var generatedEntries = SourceGeneratedEntriesParser.Parse(document);
        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Equal([".agents/root/_root.md"], loader.Destinations.Select(destination => destination.CanonicalPath));
        Assert.Equal(SourceGeneratedEntriesState.Complete, generatedEntries.State);
        Assert.Equal(["root/_root.md"], generatedEntries.Entries.Select(entry => entry.Destination));
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Prose-only Entries sections establish no generated declarations")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void ProseOnlyHasNoDeclarations()
    {
        const string source = "# Loader\n\n## Entries\nAuthored prose.\n";
        var loader = SourceLoaderEntriesParser.Parse(DefaultWorkspaceLayout, source);
        var generated = SourceGeneratedEntriesParser.Parse(new MarkdownDocumentParser().Parse(source));

        Assert.Equal(SourceLoaderEntriesParseState.Valid, loader.State);
        Assert.Empty(loader.Destinations);
        Assert.Equal(SourceGeneratedEntriesState.Complete, generated.State);
        Assert.Empty(generated.Entries);
    }

    private static ApplyToPattern ParsePattern(string text)
        => ApplyToPatternMatcher.Parse(text).Pattern
            ?? throw new InvalidOperationException($"Test pattern '{text}' must be valid.");

    private static string LoaderContents(string entry)
        => "# Loader\n\n## Entries\n\n" + entry + "\n";

    private static readonly WorkspaceLayout DefaultWorkspaceLayout = WorkspaceLayout.Create(
            new CliWorkspace(
                Path.GetFullPath(nameof(MarkdownEntriesBlockTests)),
                Path.GetFullPath(nameof(MarkdownEntriesBlockTests)),
                CliWorkspaceSelectionMethod.ExplicitWorkspace),
            WorkspaceLayout.DefaultMainRoot);
}
