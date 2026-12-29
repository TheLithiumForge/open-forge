using OpenForge.Cli.Core.Framework.Tools.Models;

namespace OpenForge.Cli.Core.Framework.Tools.Catalogue;

/// <summary>
/// CodeGraph 1.6.2. The Tool setup design records the upstream evidence for every command here.
/// </summary>
internal static class CodeGraphEntry
{
    internal const string Id = "codegraph";
    internal const string Version = "1.6.2";
    internal const string Package = "@colbymchenry/codegraph";
    internal const string ConfigurationPath = "codegraph.json";
    internal const string ExcludeMember = "exclude";
    // CodeGraph reads these entries like .gitignore lines, so one that starts with # is a comment.
    internal const string ExcludeMarker = "# Added by Open Forge for archived memory";
    // --yes alone means --location global, so the project scope is explicit. The target stays CodeGraph's own default:
    // with --yes, install uses its detected agents and uninstall uses all of them.
    private const string Project = "--location local";
    private const string RemoveSetup = $"uninstall --yes {Project} --keep-cli";

    internal static ToolEntry Create() => new()
    {
        Id = Id,
        Name = "CodeGraph",
        Purpose = "Gives coding agents a searchable graph of the code's symbols and calls.",
        Category = ToolDefinitions.CodeSearchCategory,
        Upstream = new("https://github.com/colbymchenry/codegraph"),
        Licence = "MIT",
        TestedVersion = Version,
        Method = ToolMethod.Npm,
        Detection = new($"{Id} --version"),
        Install = new([new($"npm i -g {Package}@{Version}")], "Installs the codegraph command on this machine, for every project"),
        Setup = new([new($"{Id} install --yes {Project}")], "Adds CodeGraph to the coding agents set up in this project, or to Claude Code if it finds none")
        {
            Notes =
            [
                "It writes to project files your team may share, such as .mcp.json, .claude/settings.json and AGENTS.md",
                "In Claude Code, it lets CodeGraph's tools run without asking",
                "It also adds a Claude Code hook, a command that runs on each prompt you send and can add matching code to it",
                "CodeGraph sends anonymous usage statistics, starting with this setup",
                "To send none, set CODEGRAPH_TELEMETRY=0 before you install, and run codegraph telemetry off afterwards",
            ],
        },
        Update = $"{Id} upgrade",
        // CodeGraph's setup connects agents but doesn't index, and its own hint is in output the report leaves out.
        NextStep = $"Run {Id} init in this project to build CodeGraph's index, then restart your coding agent.",
        Uninstall = new(
            [new($"{Id} {RemoveSetup}"), new($"npm uninstall -g {Package}")],
            "Removes CodeGraph from every coding agent in this project and uninstalls the codegraph command. Your project index stays.")
        {
            WithoutTool = $"CodeGraph isn't on this machine, but its own setup may still be in this project. To remove that too, run: npx {Package}@{Version} {RemoveSetup}",
        },
        Integrations = [new ToolJsonUnion(ConfigurationPath, "Keep archived Open Forge memory out of the graph", ExcludeMember, ExcludeMarker, "/**")],
    };
}
