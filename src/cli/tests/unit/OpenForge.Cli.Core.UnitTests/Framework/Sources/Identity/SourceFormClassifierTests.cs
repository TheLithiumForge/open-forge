using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Framework.Workspace.Models;

namespace OpenForge.Cli.Core.UnitTests.Framework.Sources.Identity;

public sealed class SourceFormClassifierTests
{
    [Fact(DisplayName = "A README is a folder's catalogue only when no other catalogue name is there")]
    [Trait("Boundary", "Processing"), Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void ExistingCatalogueUsesFolderPrecedence()
    {
        const string folder = "team";
        const string readme = "ReadMe.MD";
        var named = SourceFormClassifier.CanonicalEntrypointFileName(folder);
        Assert.Equal(readme, SourceFormClassifier.ExistingCatalogue(folder, [readme]));
        Assert.Equal(named, SourceFormClassifier.ExistingCatalogue(folder, [readme, SourceFormClassifier.IndexFileName, named]));
        Assert.Equal(SourceFormClassifier.ReferencesFileName,
            SourceFormClassifier.ExistingCatalogue(folder, [readme, SourceFormClassifier.ReferencesFileName]));
        Assert.Equal(SourceFormClassifier.IndexFileName,
            SourceFormClassifier.ExistingCatalogue(folder, [readme, SourceFormClassifier.ReferencesFileName, SourceFormClassifier.IndexFileName]));
        Assert.False(SourceFormClassifier.TryClassify(DefaultWorkspaceLayout, "wiki/" + readme, out _));
    }

    [Fact(DisplayName = "A README can be a page or its folder's catalogue, and its name alone doesn't decide it")]
    [Trait("Boundary", "Processing"), Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void ReadmeMatchesBothForms()
    {
        Assert.True(SourceFormClassifier.Matches(DefaultWorkspaceLayout, ".agents/root/README.md", SourceDocumentForm.Markdown));
        Assert.True(SourceFormClassifier.Matches(DefaultWorkspaceLayout, ".agents/root/README.md", SourceDocumentForm.ReadmeEntrypoint));
        Assert.False(SourceFormClassifier.Matches(DefaultWorkspaceLayout, ".agents/root/leaf.md", SourceDocumentForm.ReadmeEntrypoint));
    }

    [Fact(DisplayName = "Plain Markdown classification does not allocate parent-path facts"),
        Trait("Boundary", "Processing"), Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void PlainMarkdownDoesNotDeriveParents()
    {
        var shortPath = Allocated(".agents/a/note.md");
        var longPath = Allocated(".agents/long/parent/tree/with/many/folders/and/a/long/directory/name/note.md");
        Assert.True(longPath <= shortPath, $"The long path allocated {longPath} bytes, compared with {shortPath} bytes for the short path.");

        // Runtime work such as tier-up can land in one measured window, as seen once on a hosted win-x64 runner.
        // A real per-call allocation shows in every round, so each path keeps its best of three.
        static long Allocated(string path)
        {
            for (var index = 0; index < 100; index++) Assert.True(SourceFormClassifier.Matches(DefaultWorkspaceLayout, path, SourceDocumentForm.Markdown));
            var allocated = long.MaxValue;
            for (var round = 0; round < 3; round++)
            {
                var before = GC.GetAllocatedBytesForCurrentThread();
                var classified = 0;
                for (var index = 0; index < 1000; index++) if (SourceFormClassifier.Matches(DefaultWorkspaceLayout, path, SourceDocumentForm.Markdown)) classified++;
                allocated = Math.Min(allocated, GC.GetAllocatedBytesForCurrentThread() - before);
                Assert.Equal(1000, classified);
            }
            return allocated;
        }
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "Neutral source-form classification recognizes every accepted source spelling"),
        InlineData(".agents/loader.md", nameof(SourceDocumentForm.Loader)),
        InlineData(".agents/root/_root.md", nameof(SourceDocumentForm.CanonicalEntrypoint)),
        InlineData(".agents/root/index.md", nameof(SourceDocumentForm.IndexEntrypoint)),
        InlineData(".agents/root/_index.md", nameof(SourceDocumentForm.UnderscoreIndexEntrypoint)),
        InlineData(".agents/root/references.md", nameof(SourceDocumentForm.ReferencesEntrypoint)),
        InlineData(".agents/root/_references.md", nameof(SourceDocumentForm.UnderscoreReferencesEntrypoint)),
        InlineData(".agents/skills/example/SKILL.md", nameof(SourceDocumentForm.Skill)),
        InlineData(".agents/root/ReAdMe.MD", nameof(SourceDocumentForm.Markdown)),
        InlineData(SourceLogicalPath.HumanGuidePath, nameof(SourceDocumentForm.Markdown)),
        InlineData(".agents/root/leaf.md", nameof(SourceDocumentForm.Markdown)),
        InlineData(".agents/root/leaf.overwrite.md", nameof(SourceDocumentForm.OverwriteCompanion))]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void TryClassifyRetainsTheExactIntrinsicForm(
        string canonicalPath,
        string expectedForm)
    {
        var classified = SourceFormClassifier.TryClassify(DefaultWorkspaceLayout, canonicalPath, out var form);

        Assert.True(classified);
        Assert.Equal(Enum.Parse<SourceDocumentForm>(expectedForm), form);
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "Neutral source-form matching rejects wrong or noncanonical forms"),
        InlineData(".agents/root/leaf.md", nameof(SourceDocumentForm.Loader)),
        InlineData(".agents/root/leaf.overwrite.md", nameof(SourceDocumentForm.Markdown)),
        InlineData(".agents/root/SKILL.md", nameof(SourceDocumentForm.Markdown)),
        InlineData(".agents/root/../leaf.md", nameof(SourceDocumentForm.Markdown)),
        InlineData(".agents/root\\leaf.md", nameof(SourceDocumentForm.Markdown))]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void MatchesUsesTheCanonicalFormGrammar(
        string canonicalPath,
        string formName)
    {
        Assert.False(SourceFormClassifier.Matches(
DefaultWorkspaceLayout, canonicalPath,
            Enum.Parse<SourceDocumentForm>(formName)));
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Neutral source-form predicates distinguish canonical and compatibility entrypoints")]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void EntrypointPredicatesRetainBothIntrinsicCategories()
    {
        Assert.True(SourceFormClassifier.IsEntrypoint(SourceDocumentForm.CanonicalEntrypoint));
        Assert.True(SourceFormClassifier.IsEntrypoint(SourceDocumentForm.IndexEntrypoint));
        Assert.True(SourceFormClassifier.IsCompatibilityEntrypoint(SourceDocumentForm.IndexEntrypoint));
        Assert.True(SourceFormClassifier.IsCompatibilityEntrypoint(SourceDocumentForm.UnderscoreIndexEntrypoint));
        Assert.True(SourceFormClassifier.IsCompatibilityEntrypoint(SourceDocumentForm.ReferencesEntrypoint));
        Assert.True(SourceFormClassifier.IsCompatibilityEntrypoint(SourceDocumentForm.UnderscoreReferencesEntrypoint));
        Assert.False(SourceFormClassifier.IsCompatibilityEntrypoint(SourceDocumentForm.CanonicalEntrypoint));
        Assert.False(SourceFormClassifier.IsEntrypoint(SourceDocumentForm.Markdown));
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "Neutral compatibility filename detection is finite and exact"),
        InlineData("index.md", true),
        InlineData("_index.md", true),
        InlineData("references.md", true),
        InlineData("_references.md", true),
        InlineData("_root.md", false),
        InlineData("SKILL.md", false),
        InlineData("index.MD", false)]
    [Trait("Feature", "source-catalogue"), Trait("Evidence", "Unit")]
    public void CompatibilityFileNamesHaveNoCaseOrSuffixNormalization(
        string fileName,
        bool expected)
    {
        Assert.Equal(expected, SourceFormClassifier.IsCompatibilityFileName(fileName));
    }

    private static readonly WorkspaceLayout DefaultWorkspaceLayout = WorkspaceLayout.Create(
            new CliWorkspace(
                Path.GetFullPath(nameof(SourceFormClassifierTests)),
                Path.GetFullPath(nameof(SourceFormClassifierTests)),
                CliWorkspaceSelectionMethod.ExplicitWorkspace),
            WorkspaceLayout.DefaultMainRoot);
}
