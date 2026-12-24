using System.Text;
using OpenForge.Cli.Core.Commands.Index;
using OpenForge.Cli.Core.Commands.Index.Models.Operation;
using OpenForge.Cli.Core.Commands.Index.Models.Planning;
using OpenForge.Cli.Core.Commands.Index.Models.Request;
using OpenForge.Cli.Core.Commands.Index.Models.Result;
using OpenForge.Cli.Core.Commands.Index.Models.Selection;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.TestSupport;

namespace OpenForge.Cli.IntegrationTests.Commands.Index;

public sealed class IndexOperationIntegrationTests
{
    [Fact(DisplayName = "Index skips both Entries lists and still verifies the independent catalogue")]
    [Trait("Feature", "index-command"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
    public async Task DuplicateDoesNotBlockSibling()
    {
        using var workspace = IndexOperationWorkspace.CreateMultiTarget("index-independent-catalogues");
        var alpha = Path.Combine(workspace.Workspace.LexicalRoot, IndexOperationWorkspace.AlphaPath);
        var original = Encoding.UTF8.GetBytes("# My list\n\n## Entries\n\n- Keep\n\n## Entries\n\n- Both\n");
        File.WriteAllBytes(alpha, original);
        var operation = IndexOperationFactory.Create(workspace.LockStoreRoot);
        var result = await operation.ExecuteAsync(workspace.MultiTargetRequest(IndexMode.Apply), TestContext.Current.CancellationToken);
        Assert.Equal(CliSemanticStatus.Attention, result.Status);
        Assert.Equal(IndexFindingCode.GeneratedRegionUnsafe, Assert.Single(result.Findings).Code);
        Assert.Equal(original, File.ReadAllBytes(alpha));
        Assert.Contains(result.Regions, item => item.Source.Path == IndexOperationWorkspace.BetaPath && item.Outcome == IndexRegionOutcome.Verified);
        Assert.Contains(IndexOperationWorkspace.BetaExpectedEntry, await workspace.ReadTargetAsync(IndexOperationWorkspace.BetaPath, TestContext.Current.CancellationToken));
    }

    [Fact(DisplayName = "Index appends Entries to the loader and lists primary roots only once")]
    [Trait("Feature", "index-command"), Trait("Evidence", "Integration"), Trait("Boundary", "OS")]
    public async Task LoaderWithoutEntries()
    {
        using var workspace = IndexOperationWorkspace.Create("index-loader-append");
        workspace.SeedLoader();
        var loader = Path.Combine(workspace.Workspace.LexicalRoot, IndexOperationWorkspace.LoaderPath);
        const string prefix = "# Open Forge Loader\n\nKeep this text.";
        File.WriteAllText(loader, prefix);
        var operation = IndexOperationFactory.Create(workspace.LockStoreRoot);
        var result = await operation.ExecuteAsync(workspace.AutomaticRequest(IndexMode.Apply), TestContext.Current.CancellationToken);
        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var text = File.ReadAllText(loader);
        Assert.StartsWith(prefix + "\n\n## Entries\n\n", text);
        Assert.Contains("root/_root.md", text);
        var repeated = await operation.ExecuteAsync(workspace.AutomaticRequest(IndexMode.Apply), TestContext.Current.CancellationToken);
        Assert.Equal(CliSemanticStatus.Complete, repeated.Status);
        Assert.Equal(0, repeated.Counts.Updates);
        Assert.Equal(text, File.ReadAllText(loader));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index appends missing Entries and refuses undecodable targets"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task MissingEntriesAndInvalidEncoding()
    {
        using var missing = IndexOperationWorkspace.Create("index-operation-missing-region");
        const string original = "\uFEFF---\r\ndescription: Root\r\ntags: [Docs]\r\n---\r\n# Root\r\n\r\nMy notes without a final newline";
        missing.ReplaceRootText(original);

        var missingResult = await IndexOperationFactory.Create(missing.LockStoreRoot).ExecuteAsync(
            missing.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, missingResult.Status);
        Assert.Equal(IndexRegionOutcome.Verified, Assert.Single(missingResult.Regions).Outcome);
        var expected = original + "\r\n\r\n## Entries\r\n\r\n" + IndexOperationWorkspace.ExpectedEntry + "\r\n";
        Assert.Equal(System.Text.Encoding.UTF8.GetBytes(expected), missing.ReadBytes(IndexOperationWorkspace.RootPath));

        using var unsafeTarget = IndexOperationWorkspace.Create("index-operation-unsafe-target");
        unsafeTarget.ReplaceRootBytes([0xC3, 0x28]);
        var unsafeBefore = unsafeTarget.SnapshotHashes();

        var unsafeResult = await IndexOperationFactory.Create(unsafeTarget.LockStoreRoot).ExecuteAsync(
            unsafeTarget.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Blocked, unsafeResult.Status);
        Assert.Equal(IndexFindingCode.TargetUnsafe, Assert.Single(unsafeResult.Findings).Code);
        Assert.Equal(IndexRecoveryState.NotRequired, unsafeResult.Recovery.State);
        Assert.Equal(unsafeBefore, unsafeTarget.SnapshotHashes());
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index dry-run reports exact updates without workspace or recovery effects"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task DryRunCreatesNoWritesOrRecoveryArtifact()
    {
        using var workspace = IndexOperationWorkspace.Create("index-operation-dry-run");
        var before = workspace.SnapshotHashes();

        var result = await IndexOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
            workspace.Request(IndexMode.DryRun),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, result.Status);
        var region = Assert.Single(result.Regions);
        Assert.Equal(IndexRegionAction.Update, region.Action);
        Assert.Equal(IndexRegionOutcome.NotRequested, region.Outcome);
        Assert.Equal(IndexRecoveryState.NotRequired, result.Recovery.State);
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index apply verifies exact bounded bytes, removes recovery, and is idempotent"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task ApplyPreservesUnrelatedBytesRemovesRecoveryAndSecondRunIsNoOp()
    {
        using var workspace = IndexOperationWorkspace.Create("index-operation-apply");
        var operation = IndexOperationFactory.Create(workspace.LockStoreRoot);

        var first = await operation.ExecuteAsync(
            workspace.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, first.Status);
        var applied = Assert.Single(first.Regions);
        Assert.Equal(IndexRegionAction.Update, applied.Action);
        Assert.Equal(IndexRegionOutcome.Verified, applied.Outcome);
        Assert.Equal(IndexRecoveryState.Removed, first.Recovery.State);
        Assert.Empty(first.Findings);
        Assert.Equal(
            OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
            {
                Entries = IndexOperationWorkspace.ExpectedEntry,
                Prefix = IndexOperationWorkspace.RootPrefix,
            }),
            await workspace.ReadRootAsync(TestContext.Current.CancellationToken));
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
        var afterFirst = workspace.SnapshotHashes();

        var second = await operation.ExecuteAsync(
            workspace.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, second.Status);
        var unchanged = Assert.Single(second.Regions);
        Assert.Equal(IndexRegionAction.Unchanged, unchanged.Action);
        Assert.Equal(IndexRegionOutcome.AlreadyCurrent, unchanged.Outcome);
        Assert.Equal(IndexRecoveryState.NotRequired, second.Recovery.State);
        Assert.Equal(afterFirst, workspace.SnapshotHashes());
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index applies ordinary missing metadata with an optional warning and preserves it on no-op")]
    [Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task OrdinaryMissingMetadataWarnsAcrossApplyAndNoOp()
    {
        using var workspace = IndexOperationWorkspace.Create("index-operation-optional-metadata");
        workspace.ReplaceChildBytes(Encoding.UTF8.GetBytes("# Child\n"));
        var operation = IndexOperationFactory.Create(workspace.LockStoreRoot);

        var first = await operation.ExecuteAsync(
            workspace.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Attention, first.Status);
        Assert.Equal(IndexFindingCode.MetadataOptional, Assert.Single(first.Findings).Code);
        Assert.Equal(IndexRegionOutcome.Verified, Assert.Single(first.Regions).Outcome);
        Assert.Equal(IndexRecoveryState.Removed, first.Recovery.State);
        var afterFirst = workspace.SnapshotHashes();

        var second = await operation.ExecuteAsync(
            workspace.Request(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Attention, second.Status);
        Assert.Equal(IndexFindingCode.MetadataOptional, Assert.Single(second.Findings).Code);
        Assert.Equal(IndexRegionOutcome.AlreadyCurrent, Assert.Single(second.Regions).Outcome);
        Assert.Equal(IndexRecoveryState.NotRequired, second.Recovery.State);
        Assert.Equal(afterFirst, workspace.SnapshotHashes());
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index apply verifies multiple targets in canonical order with one removed recovery bundle"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task MultiTargetApplyPreservesExactBytesRemovesRecoveryAndSecondRunIsNoOp()
    {
        using var workspace = IndexOperationWorkspace.CreateMultiTarget("index-operation-multi-target");
        var operation = IndexOperationFactory.Create(workspace.LockStoreRoot);

        var first = await operation.ExecuteAsync(
            workspace.MultiTargetRequest(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, first.Status);
        Assert.Collection(
            first.Regions,
            region => AssertRegion(
                region: region,
                path: IndexOperationWorkspace.AlphaPath,
                action: IndexRegionAction.Update,
                outcome: IndexRegionOutcome.Verified),
            region => AssertRegion(
                region: region,
                path: IndexOperationWorkspace.BetaPath,
                action: IndexRegionAction.Update,
                outcome: IndexRegionOutcome.Verified));
        Assert.Equal(IndexRecoveryState.Removed, first.Recovery.State);
        Assert.Empty(first.Findings);
        Assert.Equal(
            OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
            {
                Entries = IndexOperationWorkspace.AlphaExpectedEntry,
                Prefix = IndexOperationWorkspace.AlphaPrefix,
            }),
            await workspace.ReadTargetAsync(
                IndexOperationWorkspace.AlphaPath,
                TestContext.Current.CancellationToken));
        Assert.Equal(
            OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
            {
                Entries = IndexOperationWorkspace.BetaExpectedEntry,
                Prefix = IndexOperationWorkspace.BetaPrefix,
            }),
            await workspace.ReadTargetAsync(
                IndexOperationWorkspace.BetaPath,
                TestContext.Current.CancellationToken));
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
        var afterFirst = workspace.SnapshotHashes();

        var second = await operation.ExecuteAsync(
            workspace.MultiTargetRequest(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Complete, second.Status);
        Assert.Collection(
            second.Regions,
            region => AssertRegion(
                region: region,
                path: IndexOperationWorkspace.AlphaPath,
                action: IndexRegionAction.Unchanged,
                outcome: IndexRegionOutcome.AlreadyCurrent),
            region => AssertRegion(
                region: region,
                path: IndexOperationWorkspace.BetaPath,
                action: IndexRegionAction.Unchanged,
                outcome: IndexRegionOutcome.AlreadyCurrent));
        Assert.Equal(IndexRecoveryState.NotRequired, second.Recovery.State);
        Assert.Empty(second.Findings);
        Assert.Equal(afterFirst, workspace.SnapshotHashes());
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index updates an independent safe target while skipping a malformed sibling")]
    [Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task MalformedSiblingDoesNotBlockIndependentSafeUpdate()
    {
        using var workspace = IndexOperationWorkspace.CreateMultiTarget("index-operation-skipped-metadata");
        File.WriteAllBytes(
            Path.Combine(workspace.Workspace.PhysicalRoot, IndexOperationWorkspace.BetaChildPath),
            Encoding.UTF8.GetBytes("---\nopen-forge:\n  description: Beta Child\n"));
        var betaBefore = await workspace.ReadTargetAsync(
            IndexOperationWorkspace.BetaPath,
            TestContext.Current.CancellationToken);

        var result = await IndexOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
            workspace.MultiTargetRequest(IndexMode.Apply),
            TestContext.Current.CancellationToken);

        Assert.Equal(CliSemanticStatus.Incomplete, result.Status);
        Assert.Equal(IndexRecoveryState.Removed, result.Recovery.State);
        Assert.Equal(IndexFindingCode.MetadataSkipped, Assert.Single(result.Findings).Code);
        Assert.Collection(
            result.Regions,
            region => AssertRegion(
                region,
                IndexOperationWorkspace.AlphaPath,
                IndexRegionAction.Update,
                IndexRegionOutcome.Verified),
            region => AssertRegion(
                region,
                IndexOperationWorkspace.BetaPath,
                IndexRegionAction.NotEstablished,
                IndexRegionOutcome.NotEstablished));
        Assert.Equal(
            OpenForgeDocumentSeed.GeneratedEntries(new GeneratedEntriesSeed
            {
                Entries = IndexOperationWorkspace.AlphaExpectedEntry,
                Prefix = IndexOperationWorkspace.AlphaPrefix,
            }),
            await workspace.ReadTargetAsync(
                IndexOperationWorkspace.AlphaPath,
                TestContext.Current.CancellationToken));
        Assert.Equal(
            betaBefore,
            await workspace.ReadTargetAsync(
                IndexOperationWorkspace.BetaPath,
                TestContext.Current.CancellationToken));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index apply reports real lock unavailability without writing or leaking raw failure text"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task HeldRealLockMapsToUnavailableAndPreservesWorkspace()
    {
        using var workspace = IndexOperationWorkspace.Create("index-operation-lock-unavailable");
        var before = workspace.SnapshotHashes();
        IndexResult result;
        await using (var held = workspace.HoldLock())
        {
            result = await IndexOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
                workspace.Request(IndexMode.Apply),
                TestContext.Current.CancellationToken);
        }

        Assert.Equal(CliSemanticStatus.Blocked, result.Status);
        var finding = Assert.Single(result.Findings);
        Assert.Equal(IndexFindingCode.WorkspaceLockUnavailable, finding.Code);
        Assert.DoesNotContain("IOException", finding.Cause, StringComparison.Ordinal);
        Assert.DoesNotContain("0x", finding.Cause, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(IndexRegionOutcome.NotStarted, Assert.Single(result.Regions).Outcome);
        Assert.Equal(IndexRecoveryState.NotCreated, result.Recovery.State);
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
    }

    [Trait("Boundary", "OS")]
    [Fact(DisplayName = "Index cancellation before discovery creates no workspace or recovery effects"),
     Trait("Feature", "index-command"), Trait("Evidence", "Integration")]
    public async Task PreCancelledOperationIsReadOnlyAndRetainsExplicitOrigin()
    {
        using var workspace = IndexOperationWorkspace.Create("index-operation-cancelled");
        var before = workspace.SnapshotHashes();
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var result = await IndexOperationFactory.Create(workspace.LockStoreRoot).ExecuteAsync(
            workspace.Request(IndexMode.Apply),
            cancellation.Token);

        Assert.Equal(CliSemanticStatus.Interrupted, result.Status);
        Assert.Equal(IndexFindingCode.Interrupted, Assert.Single(result.Findings).Code);
        Assert.Equal(IndexSelectionOrigin.ExplicitSources, result.Selection.Origin);
        Assert.Empty(result.Regions);
        Assert.Equal(IndexRecoveryState.NotRequired, result.Recovery.State);
        Assert.Equal(before, workspace.SnapshotHashes());
        Assert.Equal(
            0,
            await workspace.ReadRecoveryCandidateCountAsync(TestContext.Current.CancellationToken));
    }

    private static void AssertRegion(
        IndexRegion region,
        string path,
        IndexRegionAction action,
        IndexRegionOutcome outcome)
    {
        Assert.Equal(path, region.Source.Path);
        Assert.Equal(action, region.Action);
        Assert.Equal(outcome, region.Outcome);
    }
}
