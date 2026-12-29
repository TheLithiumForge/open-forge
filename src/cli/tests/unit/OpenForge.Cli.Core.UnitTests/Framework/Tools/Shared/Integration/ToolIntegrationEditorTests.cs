using System.Text;
using System.Text.Json.Nodes;
using OpenForge.Cli.Core.Framework.Settings;
using OpenForge.Cli.Core.Framework.Tools;
using OpenForge.Cli.Core.Framework.Tools.Catalogue;
using OpenForge.Cli.Core.Framework.Tools.Models;
using OpenForge.Cli.Core.Framework.Tools.Shared.Detection;
using OpenForge.Cli.Core.Framework.Tools.Shared.Integration;

namespace OpenForge.Cli.Core.UnitTests.Framework.Tools.Shared.Integration;

[Trait("Feature", "tool-catalogue"), Trait("Evidence", "Unit"), Trait("Boundary", "Input")]
public sealed class ToolIntegrationEditorTests
{
    private const string Archive = WorkspaceSettingsDefinitions.MemoryArchivePath;
    private const string OtherMember = "other";
    private static readonly ToolEntry CodeGraph = CodeGraphEntry.Create();
    private static readonly ToolEntry CodebaseMemory = CodebaseMemoryEntry.Create(ToolPlatform.Unix);

    public static TheoryData<string> Ids => [CodeGraphEntry.Id, CodebaseMemoryEntry.Id];

    [Theory(DisplayName = "Adding to a missing file makes the change present and removing it leaves nothing"), MemberData(nameof(Ids))]
    public void RoundTripsFromMissingFile(string id)
    {
        var integration = Entry(id).Integrations.Single();
        Assert.Equal(ToolIntegrationState.Absent, ToolIntegrationEditor.Read(integration, null, Archive).State);

        var added = ToolIntegrationEditor.Add(integration, null, Archive);

        Assert.Equal(ToolIntegrationState.Present, ToolIntegrationEditor.Read(integration, added, Archive).State);
        Assert.Null(ToolIntegrationEditor.Remove(integration, added, Archive).Bytes);
    }

    [Theory(DisplayName = "The JSON union changes only its own lines and keeps the file's characters, line ending, indentation and last line")]
    [InlineData("\n", "  ", "")]
    [InlineData("\r\n", "    ", "\r\n")]
    [InlineData("\n", "\t", "\n")]
    public void UnionKeepsTheFilesStyle(string newline, string indent, string end)
    {
        var integration = (ToolJsonUnion)CodeGraph.Integrations.Single();
        const string Last = "\"a+b & c's <old>/**\"";
        var item = newline + indent + indent;
        var source = $"{{{newline}{indent}\"{integration.Member}\": [{item}\"données/**\",{item}{Last}{newline}{indent}],{newline}{indent}\"{OtherMember}\": true{newline}}}{end}";

        var added = ToolIntegrationEditor.Add(integration, Encoding.UTF8.GetBytes(source), Archive);

        var lines = $"{Last},{item}\"{integration.Marker}\",{item}\"{ToolIntegrationEditor.Pattern(integration, Archive)}\"";
        Assert.Equal(source.Replace(Last, lines, StringComparison.Ordinal), Encoding.UTF8.GetString(added));
        Assert.Equal(ToolIntegrationState.Present, ToolIntegrationEditor.Read(integration, added, Archive).State);
        Assert.Equal(source, Encoding.UTF8.GetString(ToolIntegrationEditor.Remove(integration, added, Archive).Bytes!));
    }

    [Fact(DisplayName = "The same exclusion without Open Forge's marker is the person's own")]
    public void UnmarkedValueIsNotOurs()
    {
        var integration = (ToolJsonUnion)CodeGraph.Integrations.Single();
        var source = new JsonObject { [integration.Member] = new JsonArray(JsonValue.Create(ToolIntegrationEditor.Pattern(integration, Archive))) };

        Assert.Equal(ToolIntegrationState.Unmarked, ToolIntegrationEditor.Read(integration, Encoding.UTF8.GetBytes(source.ToJsonString()), Archive).State);
    }

    [Theory(DisplayName = "Removing the marked block keeps every other line byte for byte, also one that someone put inside the block")]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void BlockKeepsOtherLines(string newline)
    {
        var integration = (ToolMarkedBlock)CodebaseMemory.Integrations.Single();
        var source = $"keep/{newline}";
        var added = Encoding.UTF8.GetString(ToolIntegrationEditor.Add(integration, Encoding.UTF8.GetBytes(source), Archive));

        var untouched = ToolIntegrationEditor.Remove(integration, Encoding.UTF8.GetBytes(added), Archive);
        Assert.Equal(source, Encoding.UTF8.GetString(untouched.Bytes!));
        Assert.False(untouched.KeptLines);

        var edited = added.Replace(integration.EndMarker, $"mine/{newline}{newline}{integration.EndMarker}", StringComparison.Ordinal) + $"end/{newline}";
        var kept = ToolIntegrationEditor.Remove(integration, Encoding.UTF8.GetBytes(edited), Archive);
        Assert.Equal($"keep/{newline}mine/{newline}end/{newline}", Encoding.UTF8.GetString(kept.Bytes!));
        Assert.True(kept.KeptLines);
    }

    [Fact(DisplayName = "Malformed JSON, a byte order mark, a non-array member and a duplicated block are conflicts")]
    public void Conflicts()
    {
        var union = (ToolJsonUnion)CodeGraph.Integrations.Single();
        var block = CodebaseMemory.Integrations.Single();
        var notArray = new JsonObject { [union.Member] = true }.ToJsonString();
        var once = ToolIntegrationEditor.Add(block, null, Archive);

        Assert.Equal(ToolIntegrationState.Conflict, ToolIntegrationEditor.Read(union, [(byte)'['], Archive).State);
        Assert.Equal(ToolIntegrationState.Conflict, ToolIntegrationEditor.Read(union, [.. Encoding.UTF8.Preamble, .. "{}"u8], Archive).State);
        Assert.Equal(ToolIntegrationState.Conflict, ToolIntegrationEditor.Read(union, Encoding.UTF8.GetBytes(notArray), Archive).State);
        Assert.Equal(ToolIntegrationState.Conflict, ToolIntegrationEditor.Read(block, [.. once, .. once], Archive).State);
    }

    [Fact(DisplayName = "A JSON member named twice is a conflict")]
    public void RepeatedMemberIsConflict()
    {
        var union = (ToolJsonUnion)CodeGraph.Integrations.Single();
        var repeated = $$"""{"{{union.Member}}": [], "{{union.Member}}": []}""";

        Assert.Equal(ToolIntegrationState.Conflict, ToolIntegrationEditor.Read(union, Encoding.UTF8.GetBytes(repeated), Archive).State);
    }

    [Fact(DisplayName = "The check for PowerShell uses the shell that runs the install, so both find the same program")]
    public void ChecksTheShellThatInstalls()
    {
        var entry = CodebaseMemoryEntry.Create(ToolPlatform.Windows);
        var requirement = Assert.Single(ToolDefinitions.Requirements(entry.Method, ToolPlatform.Windows));

        Assert.Equal(Assert.Single(entry.Install.Commands).Shell, ToolDefinitions.Probe(requirement).Shell);
    }

    [Fact(DisplayName = "Detection reads the first version number a tool prints")]
    public void ReadsVersion()
    {
        Assert.Equal(CodeGraph.TestedVersion, ToolVersionText.Read($"{CodeGraph.Name} v{CodeGraph.TestedVersion}{Environment.NewLine}"));
        Assert.Null(ToolVersionText.Read(CodeGraph.Name));
    }

    private static ToolEntry Entry(string id) => id == CodeGraphEntry.Id ? CodeGraph : CodebaseMemory;
}
