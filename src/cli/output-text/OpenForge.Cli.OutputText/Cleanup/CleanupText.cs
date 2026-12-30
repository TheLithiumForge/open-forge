using System.Globalization;

namespace OpenForge.Cli.OutputText.Cleanup;

internal static class CleanupText
{
    internal static string MessageNoRecoveryDataToRemove()
        => "No recovery data to remove.";

    internal static string MessageTheRecoveryStoreCouldNotBeReadCompletelyNothingWasRemoved()
        => "The recovery store could not be read completely. Nothing was removed.";

    internal static string MessageCannotCleanUpTheWorkspaceLockCouldNotBeAcquiredNothingWasRemoved()
        => "Cannot clean up: the workspace lock could not be acquired. Nothing was removed.";

    internal static string MessageCannotCleanUpTheRecoveryStoreChangedWhileCleanupWasRunningNothingWasRemoved()
        => "Cannot clean up: the recovery store changed while cleanup was running. Nothing was removed.";

    internal static string HelpSyntax()
        => "open-forge cleanup [options]";

    internal static string HelpCatalogue()
        => "Remove eligible recovery bundles and drafts from the workspace and legacy stores.\n  Unknown, malformed, unsupported, unavailable, and unsafe items remain preserved.";

    internal static string HelpWritePolicy()
        => "Omit --dry-run to apply each store's checked deletion plan while holding the workspace lock.\n  --dry-run previews the same plans without locking the workspace or writing files.";

    internal static string HelpNotes()
        => "Cleanup accepts no operands, selectors, prompts, confirmations, force mode, age filters, glob filters, or arbitrary recursive deletion.\n  Each run rechecks the exact catalogue before making changes and verifies each deletion.";

    internal static string LabelRecoveryBundlesRemoved()
        => "recovery bundles removed";

    internal static string LabelUnfinishedDraftsRemoved()
        => "unfinished drafts removed";

    internal static string LabelItemsLeftInPlace()
        => "items left in place";

    internal static string HeadingCannotCleanUp()
        => "Cannot clean up:";

    internal static string MessageCannotCleanUpTheWorkspaceCouldNotBeVerifiedNothingWasRemoved()
        => "Cannot clean up: the workspace could not be verified. Nothing was removed.";

    internal static string MessageInspectTheRecoveryStoreBeforeRelyingOnThisCleanupResult()
        => "Inspect the recovery store before relying on this Cleanup result.";

    internal static string MessageRemoveItByHandAfterReview()
        => "Remove it by hand after review.";

    internal static string MessageReviewTheRecoveryFileBeforeRemovingIt()
        => "Review the recovery file before removing it.";

    internal static string MessageRerunCleanupFromAFreshCatalogue()
        => "Rerun Cleanup from a fresh catalogue.";

    internal static string MessageCorrectTheCleanupInputThenRerunTheRequest()
        => "Correct the Cleanup input, then rerun the request.";

    internal static string TitleWouldRemove()
        => "Would remove";

    internal static string MessageCleanupWasCancelledNothingWasRemoved()
        => "Cleanup was cancelled. Nothing was removed.";

    internal static string LabelCleanUp()
        => "clean up";

    internal static string LabelWouldBeRemoved()
        => "would be removed";

    internal static string LabelStillExistsAfterRemoval()
        => "still exists after removal";

    internal static string LabelCouldNotBeRemoved()
        => "could not be removed";

    internal static string LabelUnfinishedDraft()
        => "unfinished draft";

    internal static string LabelNotRecognized()
        => "not recognized";

    internal static string TitleRecoveryStoreIsIncomplete()
        => "Recovery store is incomplete";

    internal static string TitleRecoveryBundleVersionIsUnsupported()
        => "Recovery bundle version is unsupported";

    internal static string TitleRecoveryBundleIsUnreadable()
        => "Recovery bundle is unreadable";

    internal static string TitleRecoveryDraftIsUnsafe()
        => "Recovery draft is unsafe";

    internal static string TitleRecoveryStoreChanged()
        => "Recovery store changed";

    internal static string TitleRecoveryItemChanged()
        => "Recovery item changed";

    internal static string TitleRecoveryItemCouldNotBeRemoved()
        => "Recovery item could not be removed";

    internal static string TitleRecoveryItemRemains()
        => "Recovery item remains";

    internal static string TitleCleanupFailed()
        => "Cleanup failed";

    internal static string TitleCleanupWasCancelled()
        => "Cleanup was cancelled";

    internal static string TitleCleanup()
        => "Cleanup";

    internal static string MessageNoWorkspaceLockWasNeeded()
        => "No workspace lock was needed.";

    internal static string MessageTheWorkspaceLockWasAcquiredBeforeRemoval()
        => "The workspace lock was acquired before removal.";

    internal static string MessageTheWorkspaceLockCouldNotBeAcquiredSoNothingWasRemoved()
        => "The workspace lock could not be acquired, so nothing was removed.";

    internal static string MessageCleanupWasCancelledBeforeTheWorkspaceLockWasAcquired()
        => "Cleanup was cancelled before the workspace lock was acquired.";

    internal static string MessageNoFinalRecoveryStoreCheckWasNeeded()
        => "No final recovery-store check was needed.";

    internal static string MessageTheRecoveryStoreMatchedThePlannedItemsUnderTheWorkspaceLock()
        => "The recovery store matched the planned items under the workspace lock.";

    internal static string MessageTheRecoveryStoreDidNotMatchThePlannedItemsUnderTheWorkspaceLock()
        => "The recovery store did not match the planned items under the workspace lock.";

    internal static string MessageTheRecoveryStoreCouldNotBeCheckedCompletelyUnderTheWorkspaceLock()
        => "The recovery store could not be checked completely under the workspace lock.";

    internal static string MessageTheRecoveryStoreCouldNotBeCheckedSafelyUnderTheWorkspaceLock()
        => "The recovery store could not be checked safely under the workspace lock.";

    internal static string MessageCleanupWasCancelledWhileCheckingTheRecoveryStoreUnderTheWorkspaceLock()
        => "Cleanup was cancelled while checking the recovery store under the workspace lock.";

    internal static string LabelUnfinishedDrafts()
        => "unfinished drafts";

    internal static string HelpExamples()
        => "open-forge cleanup --dry-run\nopen-forge cleanup";

    internal static string HelpBehavior()
        => "The default deletes every recognized completed recovery bundle and draft in the current catalogue.\n--dry-run lists the same deletion plan and writes nothing.\nCleanup asks no questions or confirmation. Review a preview first.\nDeletion removes that recovery data. Save anything you still need before applying.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("status --detail full", "Check installation and context."),
            ("repair --help", "Correct verified link and Library problems."),
        ];
    internal static string HelpSafetyDetails()
        => "Only verified recovery bundles and ordinary drafts with exact expected names for the selected workspace are eligible. Unknown, malformed, unsupported, unavailable or unsafe items stay. Each store has its own checked plan. Eligible local cleanup can proceed when legacy coverage or deletion authority is unavailable. Apply holds the workspace lock. Preview takes no lock. Each run rechecks the catalogues and verifies every deletion. Use --format json --detail full for per-store coverage and results. No operands, selectors, force mode, age or glob filters, or arbitrary recursive deletion are accepted.";
}
