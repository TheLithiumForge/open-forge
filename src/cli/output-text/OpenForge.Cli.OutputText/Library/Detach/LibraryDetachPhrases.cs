using System.Globalization;

namespace OpenForge.Cli.OutputText.Library.Detach;

internal static class LibraryDetachPhrases
{
    internal static string FormatOpenForgeLibraryInspect(string idText)
        => $"open-forge library inspect {idText}";

    internal static string FormatOpenForgeLibraryDetachDetailDebug(string idText)
        => $"open-forge library detach {idText} --detail debug";

    internal static string FormatDetachedRemovedUnderSourceFilesInWereKept(string idText, string linksText, string pluralText, string destinationText, string sourceText)
        => $"Detached {idText}: removed {linksText} {pluralText} under {destinationText}. Source files in {sourceText} were kept.";

    internal static string FormatWouldDetachRemoveUnder(string idText, string linksText, string pluralText, string destinationText)
        => $"Would detach {idText}: remove {linksText} {pluralText} under {destinationText}.";

    internal static string FormatCouldNotBeDetachedNothingWasChanged(string idText, string sentenceText)
        => $"{idText} could not be detached: {sentenceText}. Nothing was changed.";

    internal static string FormatCannotDetach(string idText, string sentenceText)
        => $"Cannot detach {idText}: {sentenceText}.";

    internal static string FormatCannotDetachNothingWasChanged(string idText, string sentenceText)
        => $"Cannot detach {idText}: {sentenceText}. Nothing was changed.";

    internal static string FormatTheEntriesSectionOf(string valueText, string pathText)
        => $"{valueText} the Entries section of {pathText}";

    internal static string FormatExpectedLengthSha256Target(string pathText, string kindText, string valueText, string valueText2, string valueText3)
        => $"Expected {pathText}: {kindText}; length {valueText}; SHA-256 {valueText2}; target {valueText3}";

    internal static string FormatVerificationRegistration(string verificationTextText, string registrationTextText)
        => $"Verification: {verificationTextText}; registration {registrationTextText}.";

    internal static string FormatResidual(string residualsText, string pluralText)
        => $"{residualsText} residual {pluralText}";

    internal static string FormatRecoveryNoRecoveryBundleWasRequired(string detailText)
        => $"Recovery: no recovery bundle was required; {detailText}.";

    internal static string FormatRecoveryBundlePreparedAt(string pathText, string detailText)
        => $"Recovery: bundle prepared at {pathText}; {detailText}.";

    internal static string FormatRecoveryABundleWasPrepared(string detailText)
        => $"Recovery: a bundle was prepared; {detailText}.";

    internal static string FormatRecoveryBundleRemoved(string detailText)
        => $"Recovery: bundle removed; {detailText}.";

    internal static string FormatRecoveryBundleRetainedAt(string pathText, string detailText)
        => $"Recovery: bundle retained at {pathText}; {detailText}.";

    internal static string FormatRecoveryBundleRetained(string detailText)
        => $"Recovery: bundle retained; {detailText}.";

    internal static string FormatRecoveryFinalBundleStateIsUnknown(string detailText)
        => $"Recovery: final bundle state is unknown; {detailText}.";
}
