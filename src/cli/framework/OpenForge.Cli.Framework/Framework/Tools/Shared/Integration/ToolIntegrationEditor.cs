using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using OpenForge.Cli.Core.Framework.Tools.Models;

namespace OpenForge.Cli.Core.Framework.Tools.Shared.Integration;

internal enum ToolIntegrationState
{
    Absent,

    /// <summary>Open Forge's change is in the file, with the marker that identifies it.</summary>
    Present,

    /// <summary>The value is in the file without Open Forge's marker, so a person wrote it. It works the same and it stays theirs.</summary>
    Unmarked,
    Conflict,
}

/// <summary>
/// Pure edits for Open Forge's own integration changes. Each change carries a marker, so removal needs no record of what
/// installation did and never takes a line that a person wrote. A missing file is null bytes.
/// </summary>
internal static class ToolIntegrationEditor
{
    private const char ByteOrderMark = '\uFEFF';
    private const string DefaultIndent = "  ";
    private const int LongestIndent = 8;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    // A member named twice has no single value to edit, so the parser rejects it and the file is a conflict.
    private static readonly JsonDocumentOptions ReadOptions = new()
    {
        CommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        AllowDuplicateProperties = false,
    };

    internal static string Pattern(ToolIntegration integration, string archivePath) => integration switch
    {
        ToolJsonUnion union => archivePath + union.PatternSuffix,
        ToolMarkedBlock block => block.PatternPrefix + archivePath + block.PatternSuffix,
        _ => throw new ArgumentOutOfRangeException(nameof(integration)),
    };

    /// <summary>The change's state, with a plain cause for a conflict.</summary>
    internal static (ToolIntegrationState State, string? Cause) Read(ToolIntegration integration, byte[]? bytes, string archivePath)
    {
        try
        {
            return (integration switch
            {
                ToolJsonUnion union => ReadUnion(union, bytes, Pattern(integration, archivePath)),
                ToolMarkedBlock block => FindBlock(block, Text(bytes)) is null ? ToolIntegrationState.Absent : ToolIntegrationState.Present,
                _ => throw new ArgumentOutOfRangeException(nameof(integration)),
            }, null);
        }
        catch (Exception exception) when (exception is InvalidDataException or JsonException or DecoderFallbackException)
        {
            return (ToolIntegrationState.Conflict, exception.Message);
        }
    }

    /// <summary>Whether a rewrite would lose comments. JSON doesn't allow them, but a person's file can have some.</summary>
    internal static bool HasComments(ToolIntegration integration, byte[]? bytes)
    {
        if (integration is not ToolJsonUnion || string.IsNullOrWhiteSpace(Text(bytes))) return false;
        var reader = new Utf8JsonReader(bytes, new JsonReaderOptions { CommentHandling = JsonCommentHandling.Allow, AllowTrailingCommas = true });
        while (reader.Read())
        {
            if (reader.TokenType == JsonTokenType.Comment) return true;
        }
        return false;
    }

    /// <summary>The bytes with the change added. Call only for an absent change in a file without comments.</summary>
    internal static byte[] Add(ToolIntegration integration, byte[]? bytes, string archivePath)
    {
        var pattern = Pattern(integration, archivePath);
        switch (integration)
        {
            case ToolJsonUnion union:
                var root = Object(bytes);
                if (root[union.Member] is not JsonArray values)
                {
                    values = [];
                    root[union.Member] = values;
                }
                // The generic JsonArray.Add<T> isn't AOT-safe. The list interface takes a built node.
                IList<JsonNode?> entries = values;
                entries.Add(JsonValue.Create(union.Marker));
                entries.Add(JsonValue.Create(pattern));
                return Json(root, Text(bytes));
            case ToolMarkedBlock block:
                var text = Text(bytes);
                var newline = Newline(text);
                var separator = text.Length == 0 || text.EndsWith('\n') ? string.Empty : newline;
                return StrictUtf8.GetBytes($"{text}{separator}{block.StartMarker}{newline}{pattern}{newline}{block.EndMarker}{newline}");
            default:
                throw new ArgumentOutOfRangeException(nameof(integration));
        }
    }

    /// <summary>
    /// The bytes without what Open Forge wrote, or null when nothing else is left and the file should go. Lines that
    /// someone put inside the marked block stay in the file. Call only for a present change in a file without comments.
    /// </summary>
    internal static (byte[]? Bytes, bool KeptLines) Remove(ToolIntegration integration, byte[] bytes, string archivePath)
    {
        var pattern = Pattern(integration, archivePath);
        switch (integration)
        {
            case ToolJsonUnion union:
                var root = Object(bytes);
                var values = (JsonArray)root[union.Member]!;
                for (var index = values.Count - 1; index >= 0; index--)
                {
                    if (Entry(values, index) != union.Marker) continue;
                    if (Entry(values, index + 1) == pattern) values.RemoveAt(index + 1);
                    values.RemoveAt(index);
                }
                return (values.Count == 0 && root.Count == 1 ? null : Json(root, Text(bytes)), false);
            case ToolMarkedBlock block:
                var source = Text(bytes);
                var (start, end) = FindBlock(block, source) ?? throw new InvalidDataException("The marked block is missing.");
                var others = OtherLines(source[start..end], block.StartMarker, pattern, block.EndMarker);
                var remaining = source[..start] + others + source[end..];
                return (remaining.Length == 0 ? null : StrictUtf8.GetBytes(remaining), others.Length != 0);
            default:
                throw new ArgumentOutOfRangeException(nameof(integration));
        }
    }

    private static ToolIntegrationState ReadUnion(ToolJsonUnion union, byte[]? bytes, string pattern)
    {
        var root = Object(bytes);
        if (!root.ContainsKey(union.Member)) return ToolIntegrationState.Absent;
        if (root[union.Member] is not JsonArray values)
            throw new InvalidDataException($"\"{union.Member}\" in {union.Path} must be an array.");
        var state = ToolIntegrationState.Absent;
        for (var index = 0; index < values.Count; index++)
        {
            if (Entry(values, index) != pattern) continue;
            if (index > 0 && Entry(values, index - 1) == union.Marker) return ToolIntegrationState.Present;
            state = ToolIntegrationState.Unmarked;
        }
        return state;
    }

    private static string? Entry(JsonArray values, int index)
        => index < values.Count && values[index] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;

    private static JsonObject Object(byte[]? bytes)
    {
        var text = Text(bytes);
        if (string.IsNullOrWhiteSpace(text)) return [];
        if (text.StartsWith(ByteOrderMark)) throw new InvalidDataException("It starts with a byte order mark. Save it as UTF-8 without BOM.");
        return JsonNode.Parse(text, documentOptions: ReadOptions) as JsonObject
            ?? throw new InvalidDataException("The file must contain a JSON object.");
    }

    /// <summary>The object as JSON in the style of its file: readable characters and the same line ending, indentation and last line.</summary>
    private static byte[] Json(JsonObject root, string source)
    {
        var newline = Newline(source);
        // The first indented line is a member of the root object, so the space before it is one level.
        var indent = source.Split('\n').Select(line => line[..^line.TrimStart(' ', '\t').Length])
            .FirstOrDefault(space => space.Length is > 0 and <= LongestIndent) ?? DefaultIndent;
        var json = root.ToJsonString(new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            NewLine = newline,
            IndentCharacter = indent[0],
            IndentSize = indent.Length,
        });
        return StrictUtf8.GetBytes(source.Length == 0 || source.EndsWith('\n') ? json + newline : json);
    }

    private static string Newline(string text) => text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";

    private static string Text(byte[]? bytes) => bytes is null ? string.Empty : StrictUtf8.GetString(bytes);

    /// <summary>The block's lines that Open Forge didn't write, with their line breaks. Blank lines go with the block.</summary>
    private static string OtherLines(string block, params string[] written)
    {
        var others = new StringBuilder();
        foreach (var line in block.Split('\n'))
        {
            var text = line.TrimEnd('\r');
            if (!string.IsNullOrWhiteSpace(text) && !written.Contains(text)) others.Append(line).Append('\n');
        }
        return others.ToString();
    }

    /// <summary>The block's character range, including the end marker's line break, or null when absent.</summary>
    private static (int Start, int End)? FindBlock(ToolMarkedBlock block, string source)
    {
        int? start = null;
        int? end = null;
        var offset = 0;
        while (offset < source.Length)
        {
            var lineEnd = source.IndexOf('\n', offset);
            var next = lineEnd < 0 ? source.Length : lineEnd + 1;
            var line = source[offset..next].TrimEnd('\n').TrimEnd('\r');
            if (line == block.StartMarker)
            {
                if (start is not null) throw new InvalidDataException("The Open Forge block appears more than once.");
                start = offset;
            }
            else if (line == block.EndMarker)
            {
                if (end is not null || start is null) throw new InvalidDataException("The Open Forge block markers are out of order.");
                end = next;
            }
            offset = next;
        }
        if (start is null && end is null) return null;
        if (start is null || end is null) throw new InvalidDataException("The Open Forge block is missing a marker.");
        return (start.Value, end.Value);
    }
}
