using System.Globalization;

namespace OpenForge.Cli.OutputText.Shared;

internal static class ShellText
{
    internal static string WorkspaceUnavailable(string state)
        => $"The selected workspace is {state}.";

    internal static string OptionRequiresValue(string optionName)
        => $"{optionName} requires a value.";

    internal static string OptionRequiresNonEmptyValue(string optionName)
        => $"{optionName} requires a non-empty value.";

    internal static string OptionCannotRepeat(string optionName)
        => $"{optionName} accepts one value and cannot be repeated.";
}
