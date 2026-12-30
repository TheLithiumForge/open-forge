using System.Globalization;

namespace OpenForge.Cli.OutputText.Repair;

internal static class RepairText
{
    internal static string LibrarySelectionQuestion() => "Choose one Library recovery step for this run";

    internal static string LibraryLinksRestored(int count, bool preview)
    {
        var noun = count == 1 ? "Library link" : "Library links";
        return $"{noun} {(preview ? "to restore" : "restored")}";
    }

    internal static string LibraryLinksRemaining(int count, bool preview)
    {
        var noun = count == 1 ? "Library link" : "Library links";
        if (preview)
        {
            return $"{noun} would still need recovery";
        }
        return $"{noun} {(count == 1 ? "still needs" : "still need")} recovery";
    }

    internal static string LeaveAllRecoveryOut() => "Leave all recovery steps out";

    internal static string CandidateListsSource() => "The file that lists this source.";

    internal static string CandidateSharesRouteParent() => "Listed alongside this source in the same route.";

    internal static string CandidateInSameFolder() => "In the same folder as this link.";

    internal static string CandidateListedBySource() => "Listed by this source.";
    internal static string MessageNothingToRepair()
        => "Nothing to repair.";

    internal static string MessageRepairCouldNotCheckTheWorkspaceCompletelyNothingWasChanged()
        => "Repair could not check the workspace completely. Nothing was changed.";

    internal static string MessageRepairWasCancelledNothingWasChanged()
        => "Repair was cancelled. Nothing was changed.";

    internal static string TitleBrokenLinkNoPossibleTargetFixByHand()
        => "This link still needs repair.";

    internal static string HelpSyntax()
        => "open-forge repair [options]";

    internal static string HelpSelection()
        => "Run repair interactively to choose from the available repairs. --automatic selects currently verified safe corrections. --relink selects one current occurrence and contained target. Guided choices are never selected automatically.";

    internal static string HelpCatalogue()
        => "Repair can correct path spelling, case, encoding, and unique fragments while preserving the target. It can also repair a uniquely proven rename or move and update affected Entries, metadata and navigation files. You can explicitly relink a missing target to a reported possible target.\nIt can also complete selected incomplete Library operations when current evidence proves the correction is safe.";

    internal static string HelpLibraryRecovery()
        => "Library recovery requires a matching current-v1 recovery record, matching link identity without following the link, and current permission to change links outside .agents.\nIt adds no recovery syntax, never follows or mutates source targets, and does not restore or widen permission grants.";

    internal static string HelpPreviewAndSafety()
        => "--dry-run previews the complete selected plan and writes nothing. Every eventual replacement carries the expected file state and the version this CLI ships, exact verification, and external recovery attribution.";

    internal static string HelpNotes()
        => "Repair is stateless and local. It preserves authored content and supplied metadata, completes affected navigation in the same plan, and never invokes another command as a subprocess. The separate cleanup command owns recovery cleanup.";

    internal static string MessageReviewRemainingBrokenLinksInRepairThenSelectAPossibleTargetInTheInteractivePromptOrProvideAnExplicitRelinkTarget()
        => "Review remaining broken links in Repair, then select a possible target in the interactive prompt or provide an explicit --relink target.";

    internal static string LeaveLinkUnchanged()
        => "Leave this link unchanged";

    internal static string IncludeRecovery()
        => "Include";

    internal static string LeaveRecoveryOut() => "Leave out";

    internal static string LeaveRecoveryOutDescription() => "Leave all recovery steps out of the plan.";

    internal static string LabelTheRepairRequestIsBlocked()
        => "the Repair request is blocked";

    internal static string LabelRepairNeedsToKnowWhichRepairsToApplyAndThisSessionCannotAsk()
        => "repair needs to know which repairs to apply, and this session cannot ask";

    internal static string MessageTheRepairResultDidNotContainAFinding()
        => "The Repair result did not contain a finding.";

    internal static string LabelLinksRepaired()
        => "links repaired";

    internal static string LabelProblemsRemaining()
        => "problems remaining";

    internal static string LabelProblemsNeedingAChoice()
        => "problems needing a choice";

    internal static string LabelProblemsNeedingAHand()
        => "problems needing a hand";

    internal static string TitleLibraryRecoverySteps()
        => "Library recovery steps";

    internal static string LabelRestoredFromRecovery()
        => "restored from recovery";

    internal static string LabelCouldNotFinish()
        => "could not finish";

    internal static string LabelWereBlocked()
        => "were blocked";

    internal static string TitleInvalidRelink()
        => "Invalid --relink";

    internal static string TitleContradictoryRelink()
        => "Contradictory --relink";

    internal static string TitleSelectionRequired()
        => "Selection required";

    internal static string TitleWorkspaceCouldNotBeChecked()
        => "Workspace could not be checked";

    internal static string TitleRepairProposalUnavailable()
        => "Repair proposal unavailable";

    internal static string TitleRepairFactsConflict()
        => "Repair facts conflict";

    internal static string TitleRepairProposalUnsupported()
        => "Repair proposal unsupported";

    internal static string TitleRepairAuthorityIsMissing()
        => "Repair authority is missing";

    internal static string TitleRepairPlanConflict()
        => "Repair plan conflict";

    internal static string TitleRecoveryDataBlocksRepair()
        => "Recovery data blocks repair";

    internal static string TitleRepairFailed()
        => "Repair failed";

    internal static string TitleRepairWasCancelled()
        => "Repair was cancelled";

    internal static string MessageARecoveryBundleWasPrepared()
        => "A recovery bundle was prepared.";

    internal static string MessageTheRecoveryBundleStateIsIncomplete()
        => "The recovery bundle state is incomplete.";

    internal static string MessageTheRecoveryBundleStateIsBlocked()
        => "The recovery bundle state is blocked.";

    internal static string TitleWorkspaceAndPath()
        => "Workspace and path";

    internal static string LabelRouteAndHeading()
        => "route and heading";

    internal static string LabelLocalReferences()
        => "local references";

    internal static string LabelSelectedScope()
        => "selected scope";

    internal static string LabelLinkRepaired()
        => "link repaired";

    internal static string LabelProblemRemaining()
        => "problem remaining";

    internal static string LabelProblemNeedingAChoice()
        => "problem needing a choice";

    internal static string LabelProblemNeedingAHand()
        => "problem needing a hand";

    internal static string TitleLibraryRecoveryStep()
        => "Library recovery step";

    internal static string LabelWere()
        => "were";

    internal static string LabelWas()
        => "was";

    internal static string LabelWereNotChecked()
        => "were not checked";

    internal static string LabelWerePlannedButNotChecked()
        => "were planned but not checked";

    internal static string LabelHeld()
        => "held";

    internal static string LabelMatched()
        => "matched";

    internal static string LabelDidNotHold()
        => "did not hold";

    internal static string LabelDidNotMatch()
        => "did not match";

    internal static string LabelCouldNotBeDetermined()
        => "could not be determined";

    internal static string LabelSkipped()
        => "skipped";

    internal static string TitleRepair()
        => "Repair";

    internal static string LabelRewritten()
        => "rewritten";

    internal static string LabelCompleted()
        => "completed";

    internal static string HelpExamples()
        => "open-forge repair --automatic --dry-run\nopen-forge repair\nopen-forge repair --automatic";

    internal static string HelpBehavior()
        => "Interactive Repair lets you choose repairs and review the writing plan.\n--automatic selects only currently verified safe corrections and skips confirmation. It never chooses a possible target for you.\nIt also fixes links after manual renames or moves when one new location is proven, and refreshes affected Entries.\n--dry-run shows the selected checked plan and writes nothing.\nRedirected or JSON requests need explicit choices or --automatic.\nInterrupted operations report recovery data for review. Repair does not roll back changes automatically.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("doctor --detail full", "Diagnose workspace problems."),
            ("cleanup --dry-run", "Preview recovery-data cleanup."),
            ("index --dry-run", "Fill missing metadata and update Entries."),
        ];

    internal static string HelpRelinkCoordinatesDetails()
        => "Copy the location that Doctor, References or Repair prints. Both path:line:column and path@line:column work, and the column can be the start of the link or of its destination. For [Rule](../working/order-rule.md) at the start of line 7, use column 1 or 8. The expected destination must equal the exact authored value. The new contained target must be an admitted reported candidate. Code and Markdown comments use the same coordinates. Comment relinks write an encoded repository-root path and keep the surrounding comment.";

    internal static string HelpWorkedRelinkExampleDetails()
        => "open-forge repair --relink \".agents/memory/crystallized/repair-note.md@7:8\" \"../working/order-rule.md\" \".agents/memory/crystallized/order-rule.md\" --dry-run\nopen-forge repair --relink \"src/Order.cs@1:16\" \"docs/old.md#rule\" \"docs/new guide.md#rule\" --dry-run";

    internal static string HelpOtherRepairsDetails()
        => "Repair corrects path spelling, case, encoding, or unique fragments while preserving the target. Explicit relinking uses a possible target reported by Doctor. It can complete selected incomplete Library operations only with a current-v1 recovery record, matching link identity without following the link, and current permission outside .agents. No recovery syntax or permission grant is added, restored, or widened. Source targets stay untouched.";

    internal static string HelpSafetyDetails()
        => "Replacements carry the expected file state, the version this CLI ships, exact verification, and external recovery attribution. Repair completes eligible metadata, missing navigation files, and Entries only in routes affected by selected corrections. Managed files, native Skill packages, overwrites, excluded or private contents, and unsafe leaves remain protected. Repair is stateless and local. It does not clean recovery artifacts or invoke another command.";
}
