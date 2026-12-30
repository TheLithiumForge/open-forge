using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Attach;

internal static class LibraryAttachPhrases
{
    internal static string FormatTheLibraryCouldNotBeAttachedNothingWasChanged(string idText, string trimSentenceText)
        => $"The {idText} Library could not be attached: {trimSentenceText}. Nothing was changed.";

    internal static string FormatCannotAttach(string idText, string trimSentenceText)
        => $"Cannot attach {idText}: {trimSentenceText}.";

    internal static string FormatCreatedUnder(string countText, string pluralText, string folderText)
        => $"Created {countText} {pluralText} under {folderText}";

    internal static string FormatWouldCreateUnder(string countText, string pluralText, string folderText)
        => $"Would create {countText} {pluralText} under {folderText}";

    internal static string FormatSourceInventory(string eligibleText, string pluralText, string excludedText, string pluralText2)
        => $"Source inventory: {eligibleText} {pluralText}, {excludedText} {pluralText2}";

    internal static string FormatPermissionEvaluationRequiredPathsMissingPaths(string decisionTextText, string requiredTextText, string missingTextText, string valueText)
        => $"Permission evaluation: {decisionTextText}. Required paths: {requiredTextText}. Missing paths: {missingTextText}. {valueText}";

    internal static string FormatBytes(string valueText)
        => $"{valueText} bytes";

    internal static string FormatSha256(string sha256Text)
        => $"sha256 {sha256Text}";

    internal static string FormatTarget(string relativeTargetText)
        => $"target {relativeTargetText}";

    internal static string FormatExpectedState(string pathText, string joinText)
        => $"Expected state: {pathText} ({joinText})";

    internal static string FormatVerificationOfLinksCreatedTheLibrary(string verificationStateText, string createdText, string totalText, string valueText)
        => $"Verification: {verificationStateText}; {createdText} of {totalText} links created; the Library {valueText}";

    internal static string FormatRecoveryDataWasPreparedAt(string pathText)
        => $"Recovery data was prepared at {pathText}.";

    internal static string FormatRecoveryDataWasRemovedAt(string pathText)
        => $"Recovery data was removed at {pathText}.";

    internal static string FormatRecoveryDataWasRetainedAt(string pathText)
        => $"Recovery data was retained at {pathText}.";

    internal static string FormatTheLinkPlanForCouldNotBeCompleted(string sourceText, string trimSentenceText)
        => $"The link plan for {sourceText} could not be completed: {trimSentenceText}.";

    internal static string FormatCannotBeLinked(string pathText, string trimSentenceText)
        => $"{pathText} cannot be linked: {trimSentenceText}.";

    internal static string FormatTheLibrary(string idText)
        => $"the {idText} Library";

    internal static string FormatAttach(string idText)
        => $"attach {idText}";
}
