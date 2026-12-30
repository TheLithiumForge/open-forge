namespace OpenForge.Cli.OutputText.Shared;

internal static class CliInputWording
{
    internal static string MissingValue(string option) => $"Option {option} needs a value.";

    internal static string Example(string command, string option, string value) => $"For example: {command} {option} {value}";

    internal static string HelpNext(string command) => $"Next: {command} --help";

    internal static string SourceDiscoveryNext() => "Choose an ID or exact path from the route list.";
}
