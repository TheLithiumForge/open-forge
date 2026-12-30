namespace OpenForge.Cli.OutputText.Install;

internal static class InstallSetupText
{
    internal static string MainRootQuestion() => "Where should Open Forge keep its context files?";
    internal static string MainRootExplanation(string initial, string controls)
        => $"Press Enter for {initial}, or enter a new or existing workspace-relative folder. Settings and Skills stay in {controls}.";
    internal static string MainRootRule() => "Use a canonical workspace-relative folder without traversal or reserved paths.";
    internal static string OutsideRouteQuestion() => "Do you also want Open Forge to maintain a folder of your own docs?";
    internal static string OutsideRouteExplanation(string controls)
        => $"Enter an existing workspace-relative folder, such as docs, to register it as an outside route, or press Enter to skip. It can't be inside the context folder or {controls}.";
    internal static string OutsideRouteRule() => "Use an existing workspace-relative folder outside the context folder, .agents and Git metadata.";
    internal static string OutsideRoute(string folder) => $"Your docs folder: {folder}, registered as an outside route after the Framework files";
    internal static string OutsideRouteRegistered(string folder, string catalogue) => $"Registered {folder} as an outside route. Its catalogue is {catalogue}. Run open-forge index to list its documents.";
    internal static string OutsideRouteKnown(string folder) => $"{folder} was already registered as an outside route.";
    internal static string OutsideRouteFailed(string folder, string cause, string command)
        => $"Install finished, but {folder} wasn't registered: {cause} Run {command} to try again.";
    internal static string OutsideRouteNotAttempted(string folder, string command)
        => $"{folder} wasn't registered because Install didn't finish. Run {command} after Install succeeds.";
    internal static string KeptGuide(string path, string command)
        => $"{path} stays as it is, and the Framework guide is left out. Run {command} for its file formats.";
    internal static string SavedLoader(string path)
        => $"{path} keeps your earlier loader text. Agents read it at startup together with the new loader.";
    internal static string SkippedPage(string cause, string command)
        => $"Left as it is: {cause} Fix the file, then run {command}.";
    internal static string FrontmatterQuestion() => "How should Open Forge write file metadata?";
    internal static string RootLabel() => "Root keys";
    internal static string RootExample() => "description: and tags: at the top level";
    internal static string ScopedLabel() => "Scoped under open-forge:";
    internal static string ScopedExample() => "open-forge: holds description: and tags:";
    internal static string Frontmatter(string form) => $"Frontmatter: {form}";
    internal static string FrontmatterChange(string before, string after) => $"Frontmatter: {before} -> {after}";
    internal static string FrontmatterKept(int count)
        => count == 1
            ? "Kept 1 file in its previous form."
            : string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Kept {count} files in their previous form.");
    internal static string PresetQuestion() => "Choose your Open Forge setup";
    internal static string Essentials() => "Everything in Minimal, plus reusable patterns, skills, notes for active work and findings not accepted yet. New notes for active work stay out of Git.";
    internal static string FullCore() => "Everything in Essentials, plus advice, pointers to sources, starter files and archived records. All contents, including notes for active work, are shared through Git.";
    internal static string Custom() => "Starts from your current choices, or Essentials in a new workspace, then shows one list to change.";
    internal static string Minimal() => "The loader, Directives for your rules and Crystallized Memory for accepted knowledge, plus the Open Forge sections in AGENTS.md and CLAUDE.md. Link documents you already have from the loader.";
    internal static string RouteQuestion() => "Choose what Open Forge sets up";
    internal static string Retention() => "Existing files and notes stay and remain routable. Open Forge stops managing its defaults.";
    internal static string ExplicitOverride(string id, string action) => $"{id} is set by --route {id}={action}. Change that option to change this row.";
    internal static string Add() => "Adds missing defaults. Your existing files stay.";
    internal static string GitIgnore() => "New files stay on this machine. The entrypoint is still shared through Git.";
    internal static string FreshRemove(string id) => $"Leave out: no {id} folder is created. You can add it later with open-forge install --configure.";
    internal static string EssentialsSummary() => "Minimal plus patterns, skills and working notes";
    internal static string FullCoreSummary() => "Every built-in folder, all shared through Git";
    internal static string CustomSummary() => "Choose each folder on the next screen";
    internal static string MinimalSummary() => "Recommended. Rules, accepted knowledge, your documents";
    internal static string AddLegend() => "add";
    internal static string GitIgnoreLegend() => "add, keep contents out of Git";
    internal static string RemoveLegend() => "leave out";
    internal static string DirectivesSummary() => "Rules agents must follow";
    internal static string GuidanceSummary() => "Advice for recurring choices";
    internal static string MapsSummary() => "Pointers to important sources";
    internal static string PatternsSummary() => "Reusable shapes for code and documents";
    internal static string SkillsSummary() => "Packaged agent capabilities";
    internal static string TemplatesSummary() => "Copy-ready starter files";
    internal static string WorkingSummary() => "Notes for active work";
    internal static string EmergingSummary() => "Findings not accepted yet";
    internal static string CrystallizedSummary() => "Accepted knowledge";
    internal static string ArchivedSummary() => "Completed and historical records";
    internal static string ReviewCaption() => "Review changes";
    internal static string CurrentMetadata(string form) => $"Current metadata form: {form}";
    internal static string RootDetail() => "Recommended. Metadata sits at the top of each file's frontmatter.";
    internal static string ScopedDetail() => "Choose this if other tools already use top-level frontmatter keys in your files.";
    internal static string LineGitIgnore() => "~ keeps the entrypoint shared through Git. New contents are Git-ignored.";
    internal static string LineTracked() => "Files already tracked by Git stay tracked.";
    internal static string LineLeaveOut() => "- leaves out supplied defaults. Existing files stay and remain routable.";
    internal static string LineStopManaging() => "Open Forge stops managing those defaults.";
    internal static string EssentialsLabel() => "Essentials";
    internal static string FullCoreLabel() => "Full Core";
    internal static string CustomLabel() => "Custom";
    internal static string MinimalLabel() => "Minimal";
    internal static string Setup(string preset) => $"Setup: {preset}";
    internal static string AddRoutes(string routes) => $"Add: {routes}";
    internal static string IgnoredRoutes(string routes) => $"Git-ignored contents: {routes}";
    internal static string LeftOutRoutes(string routes) => $"Leave out: {routes}";
    internal static string RouteChange(string id, string before, string after) => $"{id}: {before} -> {after}";
    internal static string ExistingFilesStay() => "Existing files stay and remain routable.";
    internal static string None() => "none";
    internal static string IgnoredAction() => "add with Git-ignored contents";
    internal static string FirstTask() => """
        If your agent tool does not read AGENTS.md on its own, ask it to read AGENTS.md first.
        Next: review the new files with git status and git diff, commit them, then give your agent a normal task.
        """;
    internal static string Help() => "Use --configure to change an installed setup. Choose --preset minimal, essentials, full-core, or custom. With Custom or Minimal, repeat --route <id>=<add|remove|git-ignore>. Built-in IDs: directives, guidance, maps, patterns, skills, templates, memory/working, memory/emerging, memory/crystallized, memory/archived.\nRemove keeps existing files and their routes. Add + Git-ignore shares the entrypoint, ignores route contents, and omits private child Entries. Already tracked files remain tracked.";
}
