using System.Globalization;

namespace OpenForge.Cli.OutputText.Shared;

internal static class CliPromptWording
{
    internal static string SelectLine(int count) => string.Create(CultureInfo.InvariantCulture, $"Choose a number (1-{count}), or press Enter to cancel:");

    internal static string SelectLineDefault(int count, int choice)
        => string.Create(CultureInfo.InvariantCulture, $"Choose a number (1-{count}), or press Enter for {choice}:");

    internal static string Required(string label, string owners) => $"To leave {label} out, unchoose {owners} first.";

    internal static string AlsoIncluded(string label, string owners) => $"Also included: {label}, required by {owners}.";

    internal static string ConfirmationLineRule() => "Type y or n.";

    internal static string PermissionLineRule() => "Type always, once or cancel.";

    internal static string Needs(string labels) => $"Needs {labels}.";

    internal static string NeededBy(string labels) => $"Needed by {labels}.";

    internal static string RequiredBy(string labels) => $"Required by {labels}.";

    internal static string Permission(string owner, string? contextFolder = null) => contextFolder is null
        ? $"Allow {owner} to change these paths outside .agents?"
        : $"Allow {owner} to change these paths outside the context folder ({contextFolder}) and native Skills?";

    internal static string Directory(string path) => $"{path} (folder and everything below it)";

    internal static string Position(int focus, int count) => string.Create(CultureInfo.InvariantCulture, $"Choice {focus + 1}/{count}");

    internal static string MultiPosition(int focus, int count, int chosen, int required)
        => string.Create(CultureInfo.InvariantCulture, $"Choice {focus + 1}/{count}  Chosen {chosen}  Required {required}");

    internal static string SelectControls(int count) => count <= 9
        ? string.Create(CultureInfo.InvariantCulture, $"up/down move   1-{count} choose   enter choose   esc cancel")
        : "up/down move   enter choose   esc cancel";

    internal static string InstallLegend(bool dependencies) => dependencies ? "+ install   * also installed" : "+ install";

    internal static string UpdateLegend(bool dependencies) => dependencies ? "+ update   * also updated" : "+ update";

    internal static string RemoveLegend(bool dependencies) => dependencies ? "- remove   * also removed" : "- remove";

    internal static string MarkedControls(string symbols) => $"up/down move   {symbols} set   space next   enter done   esc cancel";

    internal static string MarkedLine(string firstExample, string secondExample)
        => $"Type edits such as {firstExample} {secondExample}. Press Enter on an empty line to continue.";

    internal static string MarkedLineCancel() => "Type cancel to stop without changes.";

    internal static string InstalledPackageSummary(string? version, int count)
        => string.Create(CultureInfo.InvariantCulture, $"Version {version ?? "unknown"}, {count} owned {(count == 1 ? "file" : "files")}");

    internal static string MarkedRule(int count, string symbols, string example)
        => string.Create(CultureInfo.InvariantCulture, $"Use a row number from 1 to {count} followed by {symbols}, such as {example}.");

    internal static string LastSymbol(string preceding, string last) => $"{preceding} or {last}";

    internal static string InstalledSummary() => "Installed";

    internal static string MultiControls() => "up/down move   space toggle   a all   n none   enter next   esc cancel";

    internal static string PathPage(int page, int count)
        => string.Create(CultureInfo.InvariantCulture, $"Paths {page + 1}/{count}  pgup/pgdn review");

    internal static string PermissionHeading(string? contextFolder = null) => contextFolder is null
        ? "Allow changes outside .agents?"
        : $"Allow changes outside the context folder ({contextFolder}) and native Skills?";
}
