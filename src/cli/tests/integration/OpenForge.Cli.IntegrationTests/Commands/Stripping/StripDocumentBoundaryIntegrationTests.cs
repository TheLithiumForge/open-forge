using System.Text;
using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;
using OpenForge.Cli.Core.Shell.Definitions;

namespace OpenForge.Cli.IntegrationTests.Commands.Stripping;

// Covers the plain-docs Behavior contract's Required Evidence for single parts, folder links and every document refusal.
// The parts run through export, because uninstall changes nothing in a workspace without ownership records.
public sealed class StripDocumentBoundaryIntegrationTests
{
    private const string Docs = "docs";
    private const string Notes = WorkspaceLayout.DefaultMainRoot + "/notes";
    private const string Note = Notes + "/note.md";
    private const string Chart = "chart.png";
    private const string MemoryCategory = WorkspaceLayout.DefaultMainRoot + "/memory/crystallized";

    // Each case names its part by the wire name the contract gives it.
    public static TheoryData<string, string> PartsLeftAlone => new()
    {
        { "---\ntitle: Plan: phase 2\n---\n# Note\n", StrippingDefinitions.PartName(StripPart.Metadata) },
        { "---\nopen-forge:\n  description: A\nopen-forge:\n  description: B\n---\n# Note\n", StrippingDefinitions.PartName(StripPart.Metadata) },
        { "---\n{description: Note, title: Keep}\n---\n# Note\n", StrippingDefinitions.PartName(StripPart.Metadata) },
        // The title repeats the value that description names, so the block can't be read without description.
        { "---\ndescription: &title Note\ntitle: *title\n---\n# Note\n", StrippingDefinitions.PartName(StripPart.Metadata) },
        { "# Note\n\n<!-- @open-forge ./other.md explains this\n", StrippingDefinitions.PartName(StripPart.Links) },
        { "---\n# Note\n\nSee [the other](other.md).\n", StrippingDefinitions.PartName(StripPart.Links) },
        // Without its own marker and path, the first link's words would become a link of their own.
        { "<!-- @open-forge ./other.md @open-forge ./third.md explains this -->\n", StrippingDefinitions.PartName(StripPart.Links) },
        { "<!-- @open-forge ./other.md * @rune ./third.md explains this -->\n", StrippingDefinitions.PartName(StripPart.Links) },
    };

    // The failure cases of the harness's frontmatter.test.ts at 6edb7de66. Strip leaves each document as it is, and says so
    // where it can't tell whether Open Forge's keys are in there. The harness rejects them all.
    public static TheoryData<byte[], bool> HarnessFailureCases => new()
    {
        { Encoding.UTF8.GetBytes("---\nname: x\n"), true },
        { Encoding.UTF8.GetBytes("---\nname: [\n---\n"), true },
        { Encoding.UTF8.GetBytes("---\nname: x\nname: y\n---\n"), false },
        { Encoding.UTF8.GetBytes("---\n- list\n---\n"), false },
        { [255], true },
    };

    [Fact(DisplayName = "Strip entrypoints leaves scaffolds out of the copy and keeps an authored file and an edited managed one unless it is named"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task EntrypointsInTheCopy()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-entrypoints-export");
        await workspace.InstallAsync();
        workspace.Write(Docs + "/rules/rules.md", "# Rules\n");
        workspace.Write(Docs + "/rules/_rules.md", "# Rules\n\nNotes the user wrote.\n");
        await workspace.IncludeAsync(Docs);
        var managed = MemoryCategory + "/" + Path.GetFileName(Assert.Single(Directory.GetFiles(workspace.Combine(MemoryCategory))));
        workspace.Write(managed, workspace.Read(managed) + "\nAn edit.\n");
        var before = workspace.SnapshotHashes();

        var named = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Entrypoints], dryRun: true) with { RemoveEdited = [managed] });
        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Entrypoints]));

        Assert.DoesNotContain(named.Kept, file => file.Path == managed);
        Assert.Contains(named.Plan, entry => entry.Path == managed && entry.Named);
        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Contains(result.Kept, file => file.Path == managed && file.Reason == StripKeptReason.Differs);
        Assert.Equal([managed, Docs + "/rules/_rules.md", Docs + "/rules/rules.md"], workspace.ExportFiles());
        Assert.Equal(workspace.ReadBytes(managed), workspace.ReadExportBytes(managed));
        Assert.Equal(workspace.ReadBytes(Docs + "/rules/_rules.md"), workspace.ReadExportBytes(Docs + "/rules/_rules.md"));
        Assert.Equal(before, workspace.SnapshotHashes());
    }

    [Theory(DisplayName = "Strip entrypoints keeps a handwritten index alone or beside a generated entrypoint"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [InlineData(true, "# My index\r\n\r\nRead this first.\r\n")]
    [InlineData(false, "# My index\r\n\r\nRead this first.\r\n")]
    [InlineData(false, "---\ndescription: My index\ntags: [Docs]\n---\n# My index\n\n## Entries\n\n- [Other](other.md)\n")]
    public async Task HandwrittenIndexStays(bool besideEntrypoint, string text)
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-handwritten-index");
        await workspace.InstallAsync();
        const string Folder = Docs + "/guide";
        const string Index = Folder + "/" + SourceFormClassifier.IndexFileName;
        const string Guide = Folder + "/_guide.md";
        workspace.Write(Folder + "/other.md", "# Other\n");
        await workspace.IncludeAsync(besideEntrypoint ? Folder : Docs);
        Assert.Equal(besideEntrypoint, workspace.Exists(Guide));
        workspace.Write(Index, text);

        var result = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Entrypoints]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(Encoding.UTF8.GetBytes(text), workspace.ReadBytes(Index));
        Assert.Contains(result.Findings, finding => finding.Code == StripFindingCode.EntrypointKept && finding.Path == Index);
        Assert.False(workspace.Exists(Guide));
        Assert.False(workspace.Exists(WorkspaceLayout.DefaultMainRoot + "/" + WorkspaceLayoutNames.OwnershipFileName));
    }

    [Fact(DisplayName = "Strip frontmatter removes the whole block with foreign keys, wins over metadata and keeps the Skill keys of a SKILL.md"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task FrontmatterRemovesTheWholeBlock()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-frontmatter");
        var skill = WorkspaceLayout.NativeSkillsPath + "/notes/" + SourceFormClassifier.NativeSkillFileName;
        const string SkillDocument = "---\nname: notes\ndescription: Notes\n---\n# Notes\n";
        workspace.Write(Note, "\uFEFF---\r\ntitle: \"Public\"\r\nopen-forge:\r\n  description: Note\r\n---\r\n# Note\r\n");
        workspace.Write(skill, "---\nname: notes\ndescription: Notes\ntags: [Docs]\n---\n# Notes\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata, StripPart.Frontmatter]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.All(result.Plan, entry => Assert.Equal(StripRewritePart.Frontmatter, Assert.Single(entry.Parts)));
        Assert.Equal(Encoding.UTF8.GetBytes("\uFEFF# Note\r\n"), workspace.ReadExportBytes(Note));
        Assert.Equal(SkillDocument, workspace.ReadExport(skill));
    }

    [Theory(DisplayName = "Strip frontmatter keeps opening text that isn't a YAML mapping and strips the next document"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [InlineData("---\r\nA note between two rules.\r\n---\r\n# Body\r\n")]
    [InlineData("---\n- First\n- Second\n---\n# Body\n")]
    [InlineData("---\nname: [\n---\n# Broken\n")]
    [InlineData("---\ntitle: Note\n# Note\n")]
    public async Task FrontmatterKeepsOpeningText(string source)
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-opening-text");
        const string Other = Notes + "/other.md";
        workspace.Write(Note, source);
        workspace.Write(Other, "---\ntitle: Other\n---\n# Other\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Frontmatter]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var finding = Assert.Single(result.Findings);
        Assert.Equal((StripFindingCode.FrontmatterKept, StripFindingSeverity.Info, Note), (finding.Code, finding.Severity, finding.Path));
        Assert.Equal(Encoding.UTF8.GetBytes(source), workspace.ReadExportBytes(Note));
        Assert.Equal("# Other\n", workspace.ReadExport(Other));
    }

    // Links between documents go everywhere, generated Entries lists included. A comment link leaves its words behind, and
    // a comment without any goes completely. Alone on its lines, it takes those lines with it.
    [Fact(DisplayName = "Strip links removes links in Entries lists and comment links, and keeps the words of a comment"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task LinksRemoveEntriesListsAndComments()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-links-comments");
        workspace.Write(Notes + "/other.md", "# Other\n");
        workspace.Write(Notes + "/_notes.md", "# Notes\n\n## Entries\n\n- [Other](other.md) - #Docs\n");
        workspace.Write(Note, "# Note\n\n<!-- @open-forge ./other.md explains this -->\nKept text <!-- @rune other.md --> stays.\n<!--\n  @OpenForge ./other.md\n  @rune ./other.md\n-->\nEnd.\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal("# Notes\n\n## Entries\n\n- Other - #Docs\n", workspace.ReadExport(Notes + "/_notes.md"));
        Assert.Equal("# Note\n\n<!-- explains this -->\nKept text  stays.\nEnd.\n", workspace.ReadExport(Note));
    }

    [Fact(DisplayName = "Strip links removes a link to a folder, which reads as its entrypoint, and keeps a link to another file"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task FolderLinks()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-folder-links");
        workspace.Write(Notes + "/rules/rules.md", "# Rules\n");
        workspace.Write(Note, $"# Note\n\nSee [the rules](rules/) and [the chart]({Chart}).\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var link = Assert.Single(new MarkdownDocumentParser().Parse(workspace.ReadExport(Note)).Links);
        Assert.Equal(Chart, link.RawDestination);
    }

    // A quoted line after a definition is its title only when the Markdown parser reads it as one. The first line below
    // continues with text, so it is a paragraph and stays. The indented line after the second definition is its title.
    [Fact(DisplayName = "Strip links removes a definition with the title the Markdown parser reads and keeps a following line that is not a title"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task DefinitionTitleComesFromTheParser()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-definition-title");
        workspace.Write(Note, "# Note\n\n[c]: ./setup.md\n\"A\" is not a \"title\"\nUse [c][c] and [d].\n\n[d]: ./setup.md\n  \"A real title\"\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal("# Note\n\n\"A\" is not a \"title\"\nUse c and d.\n\n", workspace.ReadExport(Note));
    }

    // The stripped link keeps its text, so the image inside that text still gets its flatten relink.
    [Fact(DisplayName = "Strip links with flatten keeps an image inside a stripped link and relinks it from the moved document"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task ImageInsideStrippedLinkIsRelinked()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-image-inside-link");
        workspace.Write(Notes + "/rules/rules.md", $"See [![diagram](./img/{Chart})](../guide/setup.md).\n");
        workspace.Write(Notes + "/rules/img/" + Chart, "png");
        workspace.Write(Notes + "/guide/setup.md", "# Setup\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links], flatten: Notes));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal($"See ![diagram](rules/img/{Chart}).\n", workspace.ReadExport(Notes + "/rules.md"));
        Assert.Contains(Notes + "/rules/img/" + Chart, workspace.ExportFiles());
    }

    [Theory(DisplayName = "A part leaves what it can't edit safely in one document, reports it once and strips the next document"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [MemberData(nameof(PartsLeftAlone))]
    public async Task UnclearPartStays(string document, string partName)
    {
        const string Other = Notes + "/other.md";
        using var workspace = StripIntegrationWorkspace.Create("strip-part-left-alone");
        workspace.Write(Note, document);
        workspace.Write(Other, "---\ntags: [Docs]\n---\nSee [the note](note.md).\n");

        var part = Enum.GetValues<StripPart>().Single(value => StrippingDefinitions.PartName(value) == partName);
        var result = await workspace.ExportAsync(workspace.ExportRequest([part]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var finding = Assert.Single(result.Findings);
        Assert.Equal((StripFindingSeverity.Info, Note), (finding.Severity, finding.Path));
        Assert.Equal(document, workspace.ReadExport(Note));
        Assert.Equal(Other, Assert.Single(result.Plan).Path);
    }

    // Another program can open a document so that nothing else may read it until it closes the file.
    [Fact(DisplayName = "Uninstall keeps a document another program holds open, and an export that has to read it stops before any write"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task HeldDocument()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-held-document");
        await workspace.InstallAsync();
        workspace.Write(Note, "---\ntags: [Docs]\n---\n# Note\n");
        var before = workspace.ReadBytes(Note);
        StripResult uninstall;
        StripResult export;
        using (new FileStream(workspace.Combine(Note), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            export = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata]));
            uninstall = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [StripPart.Metadata]));
        }

        Assert.Equal((CliSemanticStatus.Blocked, CliSemanticStatus.Complete), (export.Status, uninstall.Status));
        Assert.Equal((StripFindingCode.WorkspaceUnavailable, Note), (Assert.Single(export.Findings).Code, export.Findings[0].Path));
        Assert.Equal((StripFindingCode.DocumentUnsupported, Note), (Assert.Single(uninstall.Findings).Code, uninstall.Findings[0].Path));
        Assert.Empty(workspace.ExportFiles());
        Assert.Equal(before, workspace.ReadBytes(Note));
    }

    [Theory(DisplayName = "Strip links takes the marker and the path out of a comment and keeps every word"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [InlineData("<!--\nSigned off by Alice\n@open-forge ./other.md explains this\nDo not release before Monday\n-->\n", "<!--\nSigned off by Alice\nexplains this\nDo not release before Monday\n-->\n")]
    [InlineData("<!--\r\n@open-forge ./other.md\r\n\r\nDo not release before Monday\r\n-->\r\n", "<!--\r\n\r\nDo not release before Monday\r\n-->\r\n")]
    [InlineData("<!-- @open-forge ./other.md @alice please check -->\n", "<!-- @alice please check -->\n")]
    public async Task TextNextToACommentLinkStays(string document, string expected)
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-comment-text");
        workspace.Write(Notes + "/other.md", "# Other\n");
        workspace.Write(Note, document);

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(expected, workspace.ReadExport(Note));
    }

    [Fact(DisplayName = "Uninstall and export name the comments in code that lead to a moved document and leave the code alone"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task CommentsInCode()
    {
        const string Nested = Notes + "/formats/dates.md";
        const string Code = "src/dates.ts";
        using var workspace = StripIntegrationWorkspace.Create("strip-code-comments");
        await workspace.InstallAsync();
        workspace.Write(Nested, "# Dates\n");
        workspace.Write(Note, "# Note\n");
        var code = $"// {SourceCommentLinkReader.OpenForgeMarker} {Nested} why\n// {SourceCommentLinkReader.OpenForgeMarker} {Note} stays where it is\n";
        workspace.Write(Code, code);
        workspace.Write("src/other.ts", "export const other = 1;\n");

        var export = await workspace.ExportAsync(workspace.ExportRequest([], flatten: Notes));
        var uninstall = await workspace.UninstallAsync(workspace.Request(StripCommandKind.Uninstall, [], flatten: Notes));

        foreach (var result in new[] { export, uninstall })
        {
            Assert.Equal(CliSemanticStatus.Complete, result.Status);
            var finding = Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.CommentsOutdated);
            Assert.StartsWith("1 comment in code leads to a document that", finding.Message, StringComparison.Ordinal);
            Assert.EndsWith($": 1 in '{Code}'.", finding.Message, StringComparison.Ordinal);
        }

        Assert.Equal((code, code), (workspace.ReadExport(Code), workspace.Read(Code)));
        Assert.True(workspace.Exists(Notes + "/dates.md"));
    }

    [Fact(DisplayName = "On Windows, flatten follows a link and a comment whose letter case differs from the document's name"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task OtherLetterCase()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("This physical path comparison requires Windows.");
        using var workspace = StripIntegrationWorkspace.Create("strip-letter-case");
        workspace.Write(Notes + "/formats/dates.md", "# Dates\n");
        workspace.Write(Note, $"[Dates](formats/Dates.md)\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} ./formats/Dates.md why -->\n");
        workspace.Write("src/dates.ts", $"// {SourceCommentLinkReader.OpenForgeMarker} {Notes}/formats/Dates.md why\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([], flatten: Notes));

        Assert.Equal($"[Dates](dates.md)\n\n<!-- {SourceCommentLinkReader.OpenForgeMarker} ./dates.md why -->\n", workspace.ReadExport(Note));
        Assert.Single(result.Findings, finding => finding.Code == StripFindingCode.CommentsOutdated);
    }

    [Fact(DisplayName = "Strip links keeps a definition an image still uses"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    public async Task DefinitionSharedWithAnImageStays()
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-shared-definition");
        workspace.Write(Note, "[Read it][guide] and [the other][only].\n\n![Preview][guide]\n\n[guide]: real.md\n[only]: other.md\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Links]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal("Read it and the other.\n\n![Preview][guide]\n\n[guide]: real.md\n", workspace.ReadExport(Note));
    }

    // The YAML parser ends a list where the next key starts, past any comment between them.
    [Theory(DisplayName = "Strip metadata keeps a comment between a removed list and the next key"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [InlineData("tags:\n  - a\n  - b\n# about the author\n\nauthor: me\n", "# about the author\n\nauthor: me\n")]
    [InlineData("open-forge:\n  tags:\n    - a\n# about the author\nauthor: me\n", "# about the author\nauthor: me\n")]
    [InlineData("tags: [\n  a,\n  b\n]\n# about the author\nauthor: me\n", "# about the author\nauthor: me\n")]
    public async Task CommentAfterAListStays(string yaml, string expected)
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-comment-after-list");
        workspace.Write(Note, $"---\n{yaml}---\n# Note\n");

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal($"---\n{expected}---\n# Note\n", workspace.ReadExport(Note));
    }

    [Theory(DisplayName = "Strip metadata handles the eval harness's frontmatter failure cases without changing their bytes"), Trait("Feature", "strip"), Trait("Evidence", "Integration")]
    [MemberData(nameof(HarnessFailureCases))]
    public async Task HarnessFrontmatterFailures(byte[] document, bool reported)
    {
        using var workspace = StripIntegrationWorkspace.Create("strip-harness-frontmatter-failures");
        workspace.WriteBytes(Note, document);

        var result = await workspace.ExportAsync(workspace.ExportRequest([StripPart.Metadata]));

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        Assert.Equal(reported ? [Note] : [], result.Findings.Select(finding => finding.Path));
        Assert.Empty(result.Plan);
        Assert.Equal(document, workspace.ReadExportBytes(Note));
    }
}
