using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Sources.Metadata;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Metadata;

namespace OpenForge.Cli.Core.UnitTests.Framework.Sources.Metadata;

public sealed class SourceAuthoredMetadataParserTests
{
    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored native Skill keeps applyTo when ordinary metadata is missing")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void NativeSkillRetainsApplyToWithoutChangingItsMetadataRequirements()
    {
        var facts = Parse(
            "---\napplyTo: '**/*.md'\n---\n",
            SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Missing, facts.State);
        Assert.Equal(ApplyToMetadataState.Valid, facts.ApplyTo.State);
        Assert.Equal("**/*.md", Assert.Single(facts.ApplyTo.Patterns).Text);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored native Skill preserves complete metadata when applyTo is invalid")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void NativeSkillKeepsCompleteMetadataAndInvalidApplyTo()
    {
        var facts = Parse(
            "---\nname: skill\ndescription: Skill description\napplyTo: plain/*.md\n---\n",
            SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("Skill description", facts.Description);
        Assert.Equal(ApplyToMetadataState.Invalid, facts.ApplyTo.State);
        Assert.NotNull(facts.ApplyTo.Failure);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored Open Forge source preserves complete metadata when applyTo is invalid")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void CompleteOpenForgeMetadataRetainsInvalidApplyToIndependently()
    {
        var facts = Parse(
            "---\nopen-forge:\n"
                + "  description: Guide\n"
                + "  tags: [Docs]\n"
                + "  applyTo: '**//*.md'\n"
                + "---\n",
            SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("Guide", facts.Description);
        Assert.Equal(["Docs"], facts.Tags);
        Assert.Equal(ApplyToMetadataState.Invalid, facts.ApplyTo.State);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored native Skill retains duplicate scoped applyTo across duplicate open-forge mappings")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void NativeSkillRetainsDuplicateScopedApplyToFailure()
    {
        var facts = Parse(
            "---\n"
                + "name: skill\n"
                + "description: Skill description\n"
                + "open-forge:\n  applyTo: '**/*.cs'\n"
                + "open-forge:\n  applyTo: '**/*.ts'\n"
                + "---\n",
            SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Malformed, facts.State);
        Assert.Equal(ApplyToMetadataState.Invalid, facts.ApplyTo.State);
        Assert.Equal(ApplyToMetadataFailureKind.DuplicateField, facts.ApplyTo.Failure?.Kind);
        Assert.Equal(2, facts.ApplyTo.Declarations.Length);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored source keeps missing ordinary metadata alongside invalid applyTo")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void IncompleteOpenForgeMetadataRetainsInvalidApplyTo()
    {
        var facts = Parse(
            "---\nopen-forge:\n  applyTo: '**//*.md'\n---\n",
            SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Missing, facts.State);
        Assert.Null(facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Equal(ApplyToMetadataState.Invalid, facts.ApplyTo.State);
        Assert.Equal(ApplyToMetadataFailureKind.InvalidPattern, facts.ApplyTo.Failure?.Kind);
        Assert.Equal(ApplyToPatternFailure.Empty, facts.ApplyTo.Failure?.Cause);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored metadata preserves Open Forge semantics for every Markdown base form")]
    [InlineData(nameof(SourceDocumentForm.Markdown))]
    [InlineData(nameof(SourceDocumentForm.CanonicalEntrypoint))]
    [InlineData(nameof(SourceDocumentForm.IndexEntrypoint))]
    [InlineData(nameof(SourceDocumentForm.UnderscoreIndexEntrypoint))]
    [InlineData(nameof(SourceDocumentForm.ReferencesEntrypoint))]
    [InlineData(nameof(SourceDocumentForm.UnderscoreReferencesEntrypoint))]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void OpenForgeFormsPreserveExactAuthoredValues(string formName)
    {
        var facts = Parse(
            "---\r\nopen-forge:\r\n  description: '  Exact 描述  '\r\n  tags: [Route-List, Évidence2, 工作]\r\n---\r\nbody",
            Enum.Parse<SourceDocumentForm>(formName));

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("  Exact 描述  ", facts.Description);
        Assert.Equal(["Route-List", "Évidence2", "工作"], facts.Tags);
        Assert.Equal(facts.Tags, facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored Open Forge source metadata projects root applyTo")]
    [Trait("Feature", "apply-to-metadata"), Trait("Evidence", "Unit")]
    public void OpenForgeProjectionPreservesRootApplyTo()
    {
        var facts = Parse(
            "---\napplyTo: '**/*.md'\nopen-forge:\n  description: Guide\n  tags: [Docs]\n---\n",
            SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal(ApplyToMetadataState.Valid, facts.ApplyTo.State);
        Assert.Equal("**/*.md", Assert.Single(facts.ApplyTo.Patterns).Text);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored metadata ignores Rune as unrelated YAML")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void RuneRootHasNoOpenForgeMetadataMeaning()
    {
        var facts = Parse(
            "---\nrune:\n  description: Legacy route\n  tags: [Legacy, 工作2]\n  responsibility: Ignored by source facts\n---\n",
            SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Missing, facts.State);
        Assert.Null(facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored metadata reads Open Forge and ignores a sibling Rune root")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void OpenForgeRemainsAuthoritativeAlongsideRune()
    {
        var facts = Parse(
            "---\n"
                + "open-forge:\n  description: Canonical\n  tags: [Canonical]\n"
                + "rune:\n  description: Legacy\n  tags: [Legacy]\n"
                + "---\n",
            SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("Canonical", facts.Description);
        Assert.Equal(["Canonical"], facts.Tags);
        Assert.Equal(facts.Tags, facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored metadata keeps the accepted Open Forge missing and malformed classifications")]
    [InlineData("# body\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nopen-forge:\n  description: Value\n  tags: [Tag]\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nopen-forge: [\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nopen-forge:\n  tags: [Tag]\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nopen-forge:\n  description: [Value]\n  tags: [Tag]\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void OpenForgeFormsRetainAcceptedStateSemantics(string source, string expectedState)
    {
        var facts = Parse(source, SourceDocumentForm.Markdown);

        Assert.Equal(Enum.Parse<SourceAuthoredMetadataState>(expectedState), facts.State);
        Assert.Null(facts.Description);
        Assert.Empty(facts.Tags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored Open Forge metadata separates complete tags from observed tags")]
    [InlineData(
        "---\nopen-forge:\n  tags: [Route-List, Évidence2]\n---\n",
        nameof(SourceAuthoredMetadataState.Missing),
        null,
        null,
        "",
        "Route-List|Évidence2")]
    [InlineData(
        "---\nopen-forge:\n  description: Description\n---\n",
        nameof(SourceAuthoredMetadataState.Missing),
        null,
        "Description",
        "",
        "")]
    [InlineData("# body\n", nameof(SourceAuthoredMetadataState.Missing), null, null, "", "")]
    [InlineData(
        "---\nopen-forge:\n  description: Description\n  tags: [Route-List, Évidence2]\n---\n",
        nameof(SourceAuthoredMetadataState.Complete),
        "Description",
        "Description",
        "Route-List|Évidence2",
        "Route-List|Évidence2")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void OpenForgeMetadataPreservesObservedTagsWithoutDeclaringCompleteness(
        string source,
        string expectedState,
        string? expectedDescription,
        string? expectedObservedDescription,
        string expectedTags,
        string expectedObservedTags)
    {
        var facts = Parse(source, SourceDocumentForm.Markdown);

        Assert.Equal(Enum.Parse<SourceAuthoredMetadataState>(expectedState), facts.State);
        Assert.Equal(expectedDescription, facts.Description);
        Assert.Equal(expectedObservedDescription, facts.ObservedDescription);
        Assert.Equal(expectedObservedTags, string.Join("|", facts.ObservedTags));
        if (string.IsNullOrEmpty(expectedTags))
        {
            Assert.Empty(facts.Tags);
        }
        else
        {
            Assert.Equal(expectedTags.Split('|'), facts.Tags);
        }
    }

    [Theory(DisplayName = "A page with a field that can't be used is complete with its description or first heading")]
    [InlineData("description: Mine\ntags: my tag", "Mine", "")]
    [InlineData("tags: [Docs, getting started]", "Title", "Docs")]
    [InlineData("description:\ntags: [Docs]", "Title", "Docs")]
    [InlineData("description: Mine\ntags: []", "Mine", "")]
    [Trait("Boundary", "Input"), Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void UnusableFieldKeepsTheRest(string yaml, string description, string tags)
    {
        var facts = Parse($"---\n{yaml}\n---\n## Entries\n\n# Title\n", SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal(description, facts.Description);
        Assert.Equal(tags, string.Join('|', facts.Tags));
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Malformed Open Forge metadata never retains observed tags")]
    [InlineData("---\nopen-forge:\n  description: First\n  description: Second\n  tags: [Tag]\n---\n")]
    [InlineData("---\nopen-forge:\n  description: [Value]\n  tags: [Tag]\n---\n")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void MalformedOpenForgeMetadataHasNoObservedTags(string source)
    {
        var facts = Parse(source, SourceDocumentForm.Markdown);

        Assert.Equal(SourceAuthoredMetadataState.Malformed, facts.State);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored Skill metadata preserves native scalar aliases")]
    [InlineData("---\nname: &identity native-skill\ndescription: *identity\n---\n", "native-skill")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void SkillPreservesNativeScalarAliases(string source, string expectedDescription)
    {
        var facts = Parse(source, SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal(expectedDescription, facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored Skill metadata keeps native missing and malformed classifications")]
    [InlineData("skill body", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nnull\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\n~\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: skill\ndescription: Description\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: skill\ndescription: '  '\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: null\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: NULL\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: skill\ndescription: ~\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: &missing null\ndescription: *missing\n---\n", nameof(SourceAuthoredMetadataState.Missing))]
    [InlineData("---\nname: first\nname: second\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nname: [skill]\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nname: skill\ndescription: { value: Description }\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nname: skill\ndescription: *unknown\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\ndescription: *identity\nname: &identity native-skill\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [InlineData("---\nname: &identity [skill]\ndescription: *identity\n---\n", nameof(SourceAuthoredMetadataState.Malformed))]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void SkillRetainsAcceptedStateSemantics(string source, string expectedState)
    {
        var facts = Parse(source, SourceDocumentForm.Skill);

        Assert.Equal(Enum.Parse<SourceAuthoredMetadataState>(expectedState), facts.State);
        Assert.Null(facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored Skill metadata preserves a safe description across malformed names")]
    [InlineData("---\nname: skill\ndescription: '  '\n---\n", nameof(SourceAuthoredMetadataState.Missing), null)]
    [InlineData("---\nname: [skill]\ndescription: Description\n---\n", nameof(SourceAuthoredMetadataState.Malformed), "Description")]
    [InlineData("---\ndescription: Description\nname: [skill]\n---\n", nameof(SourceAuthoredMetadataState.Malformed), "Description")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void SkillObservedDescriptionIsIndependentOfNameOrder(
        string source,
        string expectedState,
        string? expectedObservedDescription)
    {
        var facts = Parse(source, SourceDocumentForm.Skill);

        Assert.Equal(Enum.Parse<SourceAuthoredMetadataState>(expectedState), facts.State);
        Assert.Equal(expectedObservedDescription, facts.ObservedDescription);
        Assert.Null(facts.Description);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Theory(DisplayName = "Authored Skill metadata reads name and description and ignores every other member")]
    // A Skill keeps the metadata its own runtime requires. Rejecting an unrecognized member
    // made a standard SKILL.md carrying `license` or `allowed-tools` block the workspace.
    [InlineData("---\nname: skill\ndescription: Description\nunmatched: value\n---\n")]
    [InlineData("---\nname: skill\ndescription: Description\nlicense: Apache-2.0\n---\n")]
    [InlineData("---\nname: skill\ndescription: Description\nallowed-tools: Read, Bash\n---\n")]
    [InlineData("---\nname: skill\ndescription: Description\nmetadata:\n  nested: true\n---\n")]
    [InlineData("---\nlicense: Apache-2.0\nname: skill\ndescription: Description\n---\n")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void SkillIgnoresUnrecognizedMembers(string source)
    {
        var facts = Parse(source, SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("Description", facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Equal(facts.Tags, facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored Skill metadata keeps quoted null spellings as scalar values")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void SkillKeepsQuotedNullValues()
    {
        var facts = Parse(
            "---\nname: \"null\"\ndescription: 'null'\n---\n",
            SourceDocumentForm.Skill);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Equal("null", facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored metadata treats loaders as not applicable without interpreting content")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void LoaderMetadataIsNotApplicable()
    {
        var facts = Parse("---\ninvalid: [\n---\n", SourceDocumentForm.Loader);

        Assert.Equal(SourceAuthoredMetadataState.NotApplicable, facts.State);
        Assert.Null(facts.Description);
        Assert.Empty(facts.Tags);
        Assert.Empty(facts.ObservedTags);
    }

    [Trait("Boundary", "Input")]
    [Fact(DisplayName = "Authored metadata rejects overwrite companions and undefined forms as logical bases")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void InvalidLogicalBaseFormsFailFast()
    {
        var document = new MarkdownDocumentParser().Parse("# body\n");
        var parser = new SourceAuthoredMetadataParser();

        _ = Assert.Throws<ArgumentOutOfRangeException>(
            () => parser.Parse(document, SourceDocumentForm.OverwriteCompanion));
        _ = Assert.Throws<ArgumentOutOfRangeException>(
            () => parser.Parse(document, (SourceDocumentForm)int.MaxValue));
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Authored metadata owns an immutable authored-tag snapshot")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void FactsOwnTheirTagSnapshot()
    {
        var tags = new List<string> { "First", "Second" };
        var facts = SourceAuthoredMetadataFacts.Complete("Description", tags);
        tags.Clear();

        Assert.Equal(["First", "Second"], facts.Tags);
    }

    [Trait("Boundary", "Processing")]
    [Fact(DisplayName = "Authored metadata facts own and validate observed tags")]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void FactsOwnAndValidateObservedTagSnapshot()
    {
        var tags = new List<string> { "First", "Second" };
        var facts = SourceAuthoredMetadataFacts.WithoutValues(
            SourceAuthoredMetadataState.Missing,
            observedTags: tags);
        tags.Clear();

        Assert.Equal(["First", "Second"], facts.ObservedTags);
        _ = Assert.Throws<ArgumentException>(() => SourceAuthoredMetadataFacts.WithoutValues(
            SourceAuthoredMetadataState.Missing,
            observedTags: ["1Invalid"]));
        _ = Assert.Throws<ArgumentException>(() => SourceAuthoredMetadataFacts.WithoutValues(
            SourceAuthoredMetadataState.Missing,
            observedTags: new[] { "Valid", (string)null! }));
    }

    [Trait("Boundary", "Processing")]
    [Theory(DisplayName = "Authored Open Forge tags use the accepted source grammar")]
    [InlineData("Tag", true)]
    [InlineData("Évidence2", true)]
    [InlineData("工作-2", true)]
    [InlineData("", false)]
    [InlineData("2Route", false)]
    [InlineData("-Route", false)]
    [InlineData("Route-", false)]
    [InlineData("Route--List", false)]
    [InlineData("Route_List", false)]
    [InlineData("#Route", false)]
    [InlineData("Route List", false)]
    [InlineData("Route%20List", false)]
    [Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void TagGrammarRemainsAuthoritative(string tag, bool expected)
    {
        Assert.Equal(expected, SourceOpenForgeMetadataParser.IsValidTag(tag));
    }

    [Theory(DisplayName = "All ordinary source forms retain complete Framework metadata syntax and coordinates")]
    [InlineData((int)SourceDocumentForm.Markdown, false)]
    [InlineData((int)SourceDocumentForm.Markdown, true)]
    [InlineData((int)SourceDocumentForm.CanonicalEntrypoint, false)]
    [InlineData((int)SourceDocumentForm.CanonicalEntrypoint, true)]
    [InlineData((int)SourceDocumentForm.IndexEntrypoint, false)]
    [InlineData((int)SourceDocumentForm.IndexEntrypoint, true)]
    [InlineData((int)SourceDocumentForm.UnderscoreIndexEntrypoint, false)]
    [InlineData((int)SourceDocumentForm.UnderscoreIndexEntrypoint, true)]
    [InlineData((int)SourceDocumentForm.ReferencesEntrypoint, false)]
    [InlineData((int)SourceDocumentForm.ReferencesEntrypoint, true)]
    [InlineData((int)SourceDocumentForm.UnderscoreReferencesEntrypoint, false)]
    [InlineData((int)SourceDocumentForm.UnderscoreReferencesEntrypoint, true)]
    [Trait("Boundary", "Input"), Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void OrdinaryFormsRetainFrameworkOrigins(int sourceForm, bool root)
    {
        var yaml = root
            ? "description: Example\ntags: [Docs]\nresponsibility: Owner\n"
            : "open-forge:\n  description: Example\n  tags: [Docs]\n  responsibility: Owner\n";
        var facts = Parse($"---\n{yaml}---\n", (SourceDocumentForm)sourceForm);
        var framework = Assert.IsType<FrameworkDocumentMetadataFacts>(facts.FrameworkMetadata);
        var openForge = SourceOpenForgeMetadataParser.Project(framework);

        Assert.Equal(SourceAuthoredMetadataState.Complete, facts.State);
        Assert.Same(framework, openForge.FrameworkMetadata);
        Assert.Same(framework, SourceAuthoredMetadataParser.ProjectOpenForge(openForge, new MarkdownDocumentParser().Parse(string.Empty)).FrameworkMetadata);
        Assert.Equal(root ? FrontmatterForm.Root : FrontmatterForm.Scoped, framework.Syntax.AuthoredForm);
        Assert.Equal("Owner", framework.Metadata?.Responsibility);
        Assert.Equal(3, framework.Syntax.Members.Length);
        var tagSpan = Assert.Single(framework.TagSpans);
        Assert.Equal("Docs", yaml[tagSpan.Start..tagSpan.End]);
        Assert.Equal(framework.ObservedDescription, facts.ObservedDescription);
        Assert.Equal(framework.ObservedTags, facts.ObservedTags);
    }

    [Theory(DisplayName = "Source projections preserve partial and malformed Framework origins")]
    [InlineData("description: Example\n", false)]
    [InlineData("description: Example\ntags: [Docs]\ntags: [Later]\n", true)]
    [Trait("Boundary", "Input"), Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void IncompleteFormsRetainFrameworkOrigins(string yaml, bool malformed)
    {
        var facts = Parse($"---\n{yaml}---\n", SourceDocumentForm.Markdown);
        var framework = Assert.IsType<FrameworkDocumentMetadataFacts>(facts.FrameworkMetadata);

        Assert.Equal(malformed ? SourceAuthoredMetadataState.Malformed : SourceAuthoredMetadataState.Missing, facts.State);
        Assert.Equal(FrontmatterForm.Root, framework.Syntax.AuthoredForm);
        Assert.NotEmpty(framework.Syntax.Members);
        Assert.Equal(malformed, framework.FailureSpan is not null);
    }

    [Fact(DisplayName = "Native Skill and Loader projections keep independent metadata contracts")]
    [Trait("Boundary", "Input"), Trait("Feature", "source-metadata"), Trait("Evidence", "Unit")]
    public void NativeSkillContractRemainsIndependent()
    {
        const string source = "---\nname: native-skill\ndescription: Native description\ntags: [invalid tag]\nresponsibility: [Foreign]\n---\n";
        var skill = Parse(source, SourceDocumentForm.Skill);
        var loader = Parse(source, SourceDocumentForm.Loader);

        Assert.Equal(SourceAuthoredMetadataState.Complete, skill.State);
        Assert.Equal("Native description", skill.Description);
        Assert.Empty(skill.Tags);
        Assert.Null(skill.FrameworkMetadata);
        Assert.Equal(SourceAuthoredMetadataState.NotApplicable, loader.State);
        Assert.Null(loader.FrameworkMetadata);
    }

    private static SourceAuthoredMetadataFacts Parse(string source, SourceDocumentForm form)
    {
        var document = new MarkdownDocumentParser().Parse(source);
        return new SourceAuthoredMetadataParser().Parse(document, form);
    }
}
