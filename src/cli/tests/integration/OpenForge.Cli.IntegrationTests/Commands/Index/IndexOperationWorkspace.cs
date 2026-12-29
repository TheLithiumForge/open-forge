using OpenForge.Cli.Core.Commands.Index.Models.Request;
using OpenForge.Cli.Core.Framework.Mutation.Locking.Models;
using OpenForge.Cli.Core.Framework.Recovery;
using OpenForge.Cli.Core.Framework.Recovery.Models.Catalogue;
using OpenForge.Cli.Core.Framework.Recovery.Shared.Storage;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.IntegrationTests.TestSupport;
using OpenForge.Cli.TestSupport;
using OpenForge.Cli.TestSupport.Isolation;

namespace OpenForge.Cli.IntegrationTests.Commands.Index;

internal sealed class IndexOperationWorkspace : IDisposable
{
    private const string StaleEntries = OpenForgeDocumentSeed.StaleEntry;

    internal const string RootPath = ".agents/root/_root.md";
    internal const string ChildPath = ".agents/root/child.md";
    internal const string ExpectedEntry = "- [Child](child.md) - #Docs";
    internal const string RootPrefix = "# Root\n\nUnrelated prose.";
    internal const string AlphaPath = ".agents/alpha/_alpha.md";
    internal const string AlphaChildPath = ".agents/alpha/child.md";
    internal const string AlphaExpectedEntry = "- [Alpha Child](child.md) - #Alpha";
    internal const string AlphaPrefix = "# Alpha\n\nAlpha unrelated prose.";
    internal const string BetaPath = ".agents/beta/_beta.md";
    internal const string BetaChildPath = ".agents/beta/child.md";
    internal const string BetaExpectedEntry = "- [Beta Child](child.md) - #Beta";
    internal const string BetaPrefix = "# Beta\n\nBeta unrelated prose.";
    internal const string LoaderPath = ".agents/loader.md";
    internal const string SkillsPath = ".agents/skills/_skills.md";
    internal const string NativeSkillPath = ".agents/skills/example/SKILL.md";
    internal const string NativeSkillOverwritePath = ".agents/skills/example/SKILL.overwrite.md";
    internal const string ReferencesPath = ".agents/skills/example/references/_references.md";
    internal const string RecipePath = ".agents/skills/example/references/recipe.md";
    internal const string RecipeOverwritePath = ".agents/skills/example/references/recipe.overwrite.md";
    internal const string GuidesPath = ".agents/skills/example/references/guides/_guides.md";
    internal const string GuidePath = ".agents/skills/example/references/guides/guide.md";
    internal const string SkillsPrefix = "# Skills\n\nAuthored skills route.";
    internal const string ReferencesPrefix = "# References\n\nAuthored reference notes.";
    internal const string GuidesPrefix = "# Guides\n\nAuthored guide notes.";
    internal const string LoaderExpectedEntry = "- [Skills](skills/_skills.md) - #Skill";
    internal const string SkillsExpectedEntry = "- [Native workflow skill](example/SKILL.md) - #Skill";
    internal const string GuidesExpectedEntry = "- [Guides](guides/_guides.md) - #Docs";
    internal const string RecipeExpectedEntry = "- [Planning recipe](recipe.md) - #Extension #Workflow #Planning";
    internal const string GuideExpectedEntry = "- [Getting started](guide.md) - #Docs";
    internal const string NativeSkillAuthoredBody = "# Native workflow skill\n\n## Entries\n\nThis is authored Skill text.\n";
    internal const string NativeSkillOverwriteText = "Authored Skill overwrite bytes.\r\n";
    internal const string RecipeOverwriteText = "Authored recipe overwrite bytes.\r\n";

    private readonly TemporaryWorkspace _temporary;
    private readonly WorkspaceLockTestStore _lockStore;

    private IndexOperationWorkspace(
        TemporaryWorkspace temporary,
        WorkspaceLockTestStore lockStore)
    {
        _temporary = temporary;
        _lockStore = lockStore;
        Workspace = new CliWorkspace(
            lexicalRoot: temporary.Path,
            physicalRoot: temporary.Path,
            selectedBy: CliWorkspaceSelectionMethod.ExplicitWorkspace);
        _ = _lockStore.Track(Workspace);
    }

    internal CliWorkspace Workspace { get; }

    internal WorkspaceLockStoreRoot LockStoreRoot => _lockStore.StoreRoot;

    internal string RootPhysicalPath => _temporary.Combine(RootPath);

    internal static IndexOperationWorkspace Create(
        string purpose,
        string generatedEntries = StaleEntries)
    {
        var temporary = TemporaryWorkspace.Create(purpose);
        var lockStore = WorkspaceLockTestStore.Create($"{purpose}-lock-store");
        try
        {
            temporary.WriteText(
                RootPath,
                OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
                {
                    Entries = generatedEntries,
                    Prefix = RootPrefix,
                }));
            temporary.WriteText(
                ChildPath,
                OpenForgeDocumentSeed.Metadata(
                    description: "Child",
                    tags: ["Docs"],
                    body: "# Child\n"));
            return new IndexOperationWorkspace(temporary, lockStore);
        }
        catch
        {
            lockStore.Dispose();
            temporary.Dispose();
            throw;
        }
    }

    internal static IndexOperationWorkspace CreateMultiTarget(string purpose)
    {
        var temporary = TemporaryWorkspace.Create(purpose);
        var lockStore = WorkspaceLockTestStore.Create($"{purpose}-lock-store");
        try
        {
            WriteTarget(
                temporary: temporary,
                seed: new TargetSeed
                {
                    TargetPath = AlphaPath,
                    ChildPath = AlphaChildPath,
                    Prefix = AlphaPrefix,
                    Description = "Alpha Child",
                    Tag = "Alpha",
                });
            WriteTarget(
                temporary: temporary,
                seed: new TargetSeed
                {
                    TargetPath = BetaPath,
                    ChildPath = BetaChildPath,
                    Prefix = BetaPrefix,
                    Description = "Beta Child",
                    Tag = "Beta",
                });
            return new IndexOperationWorkspace(temporary, lockStore);
        }
        catch
        {
            lockStore.Dispose();
            temporary.Dispose();
            throw;
        }
    }

    internal static IndexOperationWorkspace CreateSkillCatalogue(string purpose)
    {
        var temporary = TemporaryWorkspace.Create(purpose);
        var lockStore = WorkspaceLockTestStore.Create($"{purpose}-lock-store");
        try
        {
            temporary.WriteText(LoaderPath, GeneratedLoaderDocumentBuilder.Build("- [Old skills](skills/_skills.md) - #Old"));
            temporary.WriteText(
                SkillsPath,
                OpenForgeDocumentSeed.Metadata(
                    description: "Skills",
                    tags: ["Skill"],
                    body: OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
                    {
                        Entries = OpenForgeDocumentSeed.StaleEntry,
                        Prefix = SkillsPrefix,
                    })));
            temporary.WriteText(
                NativeSkillPath,
                OpenForgeDocumentSeed.Skill(
                    name: "example-workflow",
                    description: "Native workflow skill",
                    body: NativeSkillAuthoredBody));
            temporary.WriteText(NativeSkillOverwritePath, NativeSkillOverwriteText);
            temporary.WriteText(
                ReferencesPath,
                OpenForgeDocumentSeed.Metadata(
                    description: "References",
                    tags: ["Docs"],
                    body: OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
                    {
                        Entries = OpenForgeDocumentSeed.StaleEntry,
                        Prefix = ReferencesPrefix,
                    })));
            temporary.WriteText(
                RecipePath,
                OpenForgeDocumentSeed.Metadata(
                    description: "Planning recipe",
                    tags: ["Extension", "Workflow", "Planning"],
                    body: "# Planning recipe\n"));
            temporary.WriteText(RecipeOverwritePath, RecipeOverwriteText);
            temporary.WriteText(
                GuidesPath,
                OpenForgeDocumentSeed.Metadata(
                    description: "Guides",
                    tags: ["Docs"],
                    body: OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
                    {
                        Entries = OpenForgeDocumentSeed.StaleEntry,
                        Prefix = GuidesPrefix,
                    })));
            temporary.WriteText(
                GuidePath,
                OpenForgeDocumentSeed.Metadata(
                    description: "Getting started",
                    tags: ["Docs"],
                    body: "# Getting started\n"));
            return new IndexOperationWorkspace(temporary, lockStore);
        }
        catch
        {
            lockStore.Dispose();
            temporary.Dispose();
            throw;
        }
    }

    internal IndexRequest Request(IndexMode mode)
        => new(
            Workspace,
            [RootPath],
            mode);

    internal IndexRequest MultiTargetRequest(IndexMode mode)
        => new(
            Workspace,
            [BetaPath, AlphaPath],
            mode);

    internal IndexRequest AutomaticRequest(IndexMode mode)
        => new(Workspace, [], mode);

    internal IReadOnlyDictionary<string, string> SnapshotHashes()
        => _temporary.SnapshotHashes();

    internal void ReplaceRootBytes(byte[] bytes)
        => _temporary.ReplaceBytes(RootPath, bytes);

    internal void ReplaceRootText(string text)
        => _temporary.ReplaceText(RootPath, text);

    internal void ReplaceChildBytes(byte[] bytes)
        => _temporary.ReplaceBytes(ChildPath, bytes);

    internal void SeedLoader()
        => _temporary.WriteText(".agents/loader.md", GeneratedLoaderDocumentBuilder.Build(
            "- [Root](root/_root.md) - #LoadNow #Docs"));

    internal FileStream HoldLock()
        => _lockStore.OpenExclusive(Workspace);

    internal Task<string> ReadRootAsync(CancellationToken cancellationToken)
        => File.ReadAllTextAsync(RootPhysicalPath, cancellationToken);

    internal Task<string> ReadTargetAsync(
        string canonicalPath,
        CancellationToken cancellationToken)
        => File.ReadAllTextAsync(_temporary.Combine(canonicalPath), cancellationToken);

    internal byte[] ReadBytes(string canonicalPath)
        => File.ReadAllBytes(_temporary.Combine(canonicalPath));

    internal async ValueTask<int> ReadRecoveryCandidateCountAsync(
        CancellationToken cancellationToken)
    {
        var result = await RecoveryBundleCatalogue.ReadAsync(Workspace, cancellationToken);
        return result.State switch
        {
            RecoveryBundleCatalogueState.Available => result.Candidates.Length,
            RecoveryBundleCatalogueState.Unavailable => throw new InvalidOperationException(
                "The Index integration recovery catalogue was unavailable."),
            RecoveryBundleCatalogueState.Cancelled => throw new InvalidOperationException(
                "The Index integration recovery catalogue was cancelled."),
            _ => throw new ArgumentOutOfRangeException(
                paramName: null,
                actualValue: result.State,
                message: "The recovery catalogue state is not defined."),
        };
    }

    public void Dispose()
    {
        DeleteRecoveryArtifacts();
        _lockStore.Dispose();
        _temporary.Dispose();
    }

    private static void WriteTarget(
        TemporaryWorkspace temporary,
        TargetSeed seed)
    {
        temporary.WriteText(
            seed.TargetPath,
            OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
            {
                Entries = StaleEntries,
                Prefix = seed.Prefix,
            }));
        temporary.WriteText(
            seed.ChildPath,
            OpenForgeDocumentSeed.Metadata(
                description: seed.Description,
                tags: [seed.Tag],
                body: $"# {seed.Description}\n"));
    }

    private sealed record TargetSeed
    {
        public required string TargetPath { get; init; }

        public required string ChildPath { get; init; }

        public required string Prefix { get; init; }

        public required string Description { get; init; }

        public required string Tag { get; init; }
    }

    private void DeleteRecoveryArtifacts()
    {
        var storeRoot = TestDataHome.LocalRecoveryStoreRoot(Workspace.PhysicalRoot);
        if (storeRoot is null)
        {
            return;
        }

        var directory = RecoveryBundlePathIdentity.WorkspaceDirectory(
            storeRoot,
            Workspace.PhysicalRoot);
        if (!Directory.Exists(directory))
        {
            return;
        }

        foreach (var path in Directory.EnumerateFileSystemEntries(
                     directory,
                     "*",
                     SearchOption.TopDirectoryOnly))
        {
            File.Delete(path);
        }

        Directory.Delete(directory);
    }
}
