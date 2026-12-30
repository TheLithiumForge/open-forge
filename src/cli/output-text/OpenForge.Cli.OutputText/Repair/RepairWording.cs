using System.Globalization;

namespace OpenForge.Cli.OutputText.Repair;

internal static class RepairWording
{
    internal static string Failed(int completed, int total)
        => string.Create(
            CultureInfo.InvariantCulture,
            $"Repair stopped after {completed} of {total} links were rewritten.");

    internal static string RemainingLibraryDiagnosis()
        => "Library diagnosis remains";

    internal static string InspectRemainingLibraryProblems(string command)
        => $"Inspect remaining Library problems with {command}.";

    internal static string ReviewRemainingLinksAndInspectLibraryProblems(string command)
        => $"Review remaining broken links in Repair, then inspect remaining Library problems with {command}.";

    internal static string BrokenDestination(string destination, string detail)
        => $"{destination}: {detail}";

    internal static string DiagnosisIncomplete(string path)
        => $"{path} could not be checked, so its links were not repaired.";
}
