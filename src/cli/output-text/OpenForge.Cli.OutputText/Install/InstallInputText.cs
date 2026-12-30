namespace OpenForge.Cli.OutputText.Install;

internal static class InstallInputText
{
    internal static string InvalidFrontmatter(string value) => $"Invalid --frontmatter value: {value}. Use root or scoped.";

    internal static string InvalidPreset(string value) => $"Invalid --preset value: {value}. Use minimal, essentials, full-core, or custom.";

    internal static string InvalidRoute(string value) => $"Invalid --route value: {value}.";

    internal static string RouteForms() => "Use <id>=add, <id>=remove, or <id>=git-ignore.";

    internal static string RouteIds(IReadOnlyList<string> ids) => $"Built-in IDs: {string.Join(", ", ids)}.";
}
