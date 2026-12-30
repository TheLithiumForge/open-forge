using System.Globalization;

namespace OpenForge.Cli.OutputText.Repair;

internal static class RepairPhrases
{
    internal static string LeftBrokenLinksUnchanged(int count)
        => string.Create(CultureInfo.InvariantCulture, $"Left {count} broken {(count == 1 ? "link" : "links")} unchanged. No files were changed.");

    internal static string RestoredLibraryLinks(int restored, int remaining, bool preview)
    {
        var action = preview ? "Would restore" : "Restored";
        var sentence = string.Create(CultureInfo.InvariantCulture, $"{action} {restored} Library {(restored == 1 ? "link" : "links")}.");
        if (remaining == 0)
        {
            return sentence;
        }

        var verb = preview ? "would still need" : "still need";
        if (remaining == 1 && !preview)
        {
            verb = "still needs";
        }
        return string.Create(CultureInfo.InvariantCulture, $"{sentence} {remaining} Library {(remaining == 1 ? "link" : "links")} {verb} recovery.");
    }
    internal static string FormatDiagnosisCoverage(string coverageText)
        => $"Diagnosis coverage: {coverageText}.";

    internal static string FormatChecksBeforeWriting(string preflightWordingText)
        => $"Checks before writing: {preflightWordingText}.";

    internal static string FormatRecovery(string recoveryText)
        => $"Recovery: {recoveryText}";

    internal static string FormatChecksAfterWriting(string postDiagnosisWordingText)
        => $"Checks after writing: {postDiagnosisWordingText}.";

    internal static string FormatRecoveryData(string pathText)
        => global::OpenForge.Cli.OutputText.Shared.CanonicalPhrases.FormatRecoveryData(pathText);

    internal static string FormatRepaired(string countText, string pluralText)
        => $"Repaired {countText} {pluralText}.";

    internal static string FormatWouldRepair(string countText, string pluralText)
        => $"Would repair {countText} {pluralText}.";

    internal static string FormatCannotRepairNothingWasChanged(string trimSentenceText)
        => $"Cannot repair: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotRepair(string trimSentenceText)
        => $"Cannot repair: {trimSentenceText}.";

    internal static string RemainingLink(string destination, string assessment)
        => $"\"{destination}\"; {assessment}";

    internal static string FormatTheRepairForCannotBeApplied(string locationText, string trimSentenceText)
        => $"The repair for {locationText} cannot be applied: {trimSentenceText}.";

    internal static string FormatTheWorkspaceCouldNotBeChecked(string trimSentenceText)
        => $"The workspace could not be checked: {trimSentenceText}.";

    internal static string FormatARecoveryBundleWasPreparedAt(string pathText)
        => $"A recovery bundle was prepared at {pathText}.";

    internal static string FormatVerificationTargets(string verificationStateText)
        => $"Verification: targets {verificationStateText}; ";

    internal static string FormatResultingBytes(string verificationStateText)
        => $"resulting bytes {verificationStateText}; ";

    internal static string FormatPostConditions(string verificationStateText)
        => $"post-conditions {verificationStateText}.";

    internal static string FormatChooseATargetFor(string sourceCanonicalPathText, string lineText, string columnText, string expectedDestinationText)
        => $"Choose a new destination for the broken link \"{expectedDestinationText}\" at {sourceCanonicalPathText}:{lineText}:{columnText}.";

    internal static string FormatRecommendedForReview(string evidenceText)
        => $"Suggested for review. {evidenceText}";

    internal static string FormatLibraryRecoveryQuestion(string libraryId)
        => $"Library {libraryId}: include this recovery step?";

    internal static string FormatIncludeLinkRepairsYN(int count)
        => count == 1
            ? "Include this 1 link repair in the plan? [y/N]"
            : string.Create(CultureInfo.InvariantCulture, $"Include these {count} link repairs in the plan? [y/N]");

    internal static string RecoveryRemoveCreatedFile(string path) => $"Remove the file this Library created at {path}.";

    internal static string RecoveryRestorePreviousFile(string path) => $"Restore the previous file at {path} from the recovery bundle.";

    internal static string RecoveryRestorePreviousEntries(string path) => $"Restore the previous Entries section in {path} from the recovery bundle.";

    internal static string RecoveryRestoreDeletedFile(string path) => $"Restore the deleted file at {path} from the recovery bundle.";

    internal static string RecoveryRemoveCreatedLink(string path) => $"Remove the Library link created at {path}.";

    internal static string RecoveryRestoreDeletedLink(string path) => $"Restore the deleted Library link at {path}.";

    internal static string RecoveryCheckPreviousState(string path) => $"Check that {path} already matches its previous state.";

    internal static string FormatCouldNotBeChecked(string subjectText)
        => $"{subjectText} could not be checked";

    internal static string FormatBlocked(string subjectText, string verbText)
        => $"{subjectText} {verbText} blocked";
}
