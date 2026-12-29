using System.Diagnostics.CodeAnalysis;
using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries.Models;

namespace OpenForge.Cli.Core.Framework.Documents.Shared.Entries;

internal static class MarkdownEntryRowParser
{
    private const string TagSeparator = " - ";
    private const string ApplyToSeparator = " - applies to ";
    private const string ApplyToLabel = "applies to ";
    private const string RowStart = "- [";

    /// <summary>
    /// Tells whether a list line is a person's own text instead of a row: it has no link, it links to a web page or a
    /// heading, or it says something else after its link. A line that tries to give its page tags or conditions is not own
    /// text, because skipping it could unload a rule.
    /// </summary>
    internal static bool IsOwnText(string line)
    {
        if (TryParse(line, out var row, out _))
            return row.Destination.StartsWith('#') || row.Destination.Contains("://", StringComparison.Ordinal);
        var link = line.StartsWith(RowStart, StringComparison.Ordinal) ? line.IndexOf("](", StringComparison.Ordinal) : -1;
        if (link < 0) return true;
        var linkEnd = line.IndexOf(')', link);
        return linkEnd >= 0 && !line[linkEnd..].Contains(ApplyToLabel + '`', StringComparison.Ordinal) && !HasTags(ReadWords(line[(linkEnd + 1)..]));
    }

    /// <summary>Reads the destination of a line that starts with a link, whatever follows the link.</summary>
    internal static string? ReadDestination(string line)
        => TryReadLink(line, out var link, out _) ? link.Destination : null;

    /// <summary>
    /// Reads a row. A person's line doesn't have to be written exactly like one:
    /// <c>- [Rule](rule.md) #LoadNow, #Team applies to src/**</c> says the same.
    /// </summary>
    internal static bool TryParse(
        string line,
        [NotNullWhen(true)] out MarkdownEntryRow? row,
        [NotNullWhen(false)] out string? cause)
    {
        if (TryParseRow(line, out row, out cause)) return true;
        row = ReadLoosely(line);
        return row is not null;
    }

    private static MarkdownEntryRow? ReadLoosely(string line)
    {
        if (!TryReadLink(line, out var link, out _)) return null;
        var limit = link.Suffix.IndexOf(ApplyToLabel, StringComparison.Ordinal);
        var words = ReadWords(limit < 0 ? link.Suffix : link.Suffix[..limit]);
        if (!HasTags(words)) return null;
        var patterns = limit < 0 ? [] : link.Suffix[(limit + ApplyToLabel.Length)..].Split(',').Select(text => text.Trim()).Where(text => text.Length > 0).Select(ReadPattern).ToArray();
        if (patterns.Contains(null) || limit >= 0 && patterns.Length == 0) return null;
        // Words beside a tag that loads the page belong to its label.
        var sentence = string.Join(' ', words.Where(word => word[0] != '#'));
        return new MarkdownEntryRow(sentence.Length > 0 ? $"{link.Label}: {sentence}" : link.Label, link.Destination,
            words.Where(IsTag).Select(word => word[1..]).Distinct(StringComparer.Ordinal), patterns.OfType<ApplyToPattern>());
    }

    // Other words make it a person's sentence, unless a tag in it loads the page.
    private static bool HasTags(string[] words)
        => words.Length > 0 && words.All(word => word[0] == '#') || words.Any(word => IsTag(word) && FrameworkDocumentMetadataTagGrammar.IsRequired(word[1..]));

    private static bool IsTag(string word) => word[0] == '#' && FrameworkDocumentMetadataTagGrammar.IsValid(word[1..]);

    // Without backticks, only something that looks like a path is a pattern.
    private static ApplyToPattern? ReadPattern(string text)
    {
        var pattern = text.Trim('`');
        var looksLikePath = !pattern.Contains(' ') && pattern.AsSpan().IndexOfAny('/', '*', '.') >= 0;
        return !pattern.Contains('`') && (pattern.Length < text.Length || looksLikePath) ? ApplyToPatternMatcher.Parse(pattern).Pattern : null;
    }

    private static string[] ReadWords(string text)
        => text.Split([' ', ',', ';', '(', ')'], StringSplitOptions.RemoveEmptyEntries).Where(word => word.Trim('-', '–', '—', ':').Length > 0).ToArray();

    private static bool TryParseRow(
        string line,
        [NotNullWhen(true)] out MarkdownEntryRow? row,
        [NotNullWhen(false)] out string? cause)
    {
        row = null;
        if (!TryReadLink(line, out var link, out cause))
        {
            return false;
        }

        var suffix = link.Suffix;
        IReadOnlyList<string> tags = [];
        IReadOnlyList<ApplyToPattern> applyTo = [];
        if (suffix.Length > 0)
        {
            if (!suffix.StartsWith(TagSeparator, StringComparison.Ordinal))
            {
                cause = "A generated Entries declaration must use the canonical optional tag separator.";
                return false;
            }

            var content = suffix[TagSeparator.Length..];
            if (content.StartsWith(ApplyToLabel, StringComparison.Ordinal))
            {
                if (!TryParsePatterns(content[ApplyToLabel.Length..], out var parsedApplyTo, out cause))
                {
                    return false;
                }

                applyTo = parsedApplyTo;
            }
            else
            {
                var applyToStart = FindApplyToSeparator(content);
                var tagText = applyToStart < 0 ? content : content[..applyToStart];
                if (tagText.Length > 0)
                {
                    var values = tagText.Split(' ', StringSplitOptions.None);
                    if (values.Any(value => value.Length < 2
                            || value[0] != '#'
                            || !FrameworkDocumentMetadataTagGrammar.IsValid(value[1..])))
                    {
                        cause = "A generated Entries declaration must contain canonical bare tags.";
                        return false;
                    }

                    tags = values.Select(value => value[1..]).ToArray();
                }

                if (applyToStart >= 0)
                {
                    if (!TryParsePatterns(
                        content[(applyToStart + ApplyToSeparator.Length)..],
                        out var parsedApplyTo,
                        out cause))
                    {
                        return false;
                    }

                    applyTo = parsedApplyTo;
                }
                else if (tags.Count == 0)
                {
                    cause = "A generated Entries declaration cannot contain an empty suffix.";
                    return false;
                }
            }
        }

        row = new MarkdownEntryRow(link.Label, link.Destination, tags, applyTo);
        return true;
    }

    private static bool TryReadLink(
        string line,
        [NotNullWhen(true)] out EntryLink? link,
        [NotNullWhen(false)] out string? cause)
    {
        link = null;
        cause = null;
        if (!line.StartsWith(RowStart, StringComparison.Ordinal))
        {
            cause = "A generated Entries declaration must start with a single hyphen list marker and label.";
            return false;
        }

        var label = new StringBuilder();
        var end = RowStart.Length;
        var nested = false;
        for (var depth = 0; end < line.Length && (line[end] != ']' || depth > 0); end++)
        {
            // Markdown lets a person escape any punctuation and nest brackets. MarkdownEntryRowFormatter escapes backslashes and brackets.
            if (line[end] == '\\' && end + 1 < line.Length && char.IsAscii(line[end + 1]) && (char.IsPunctuation(line[end + 1]) || char.IsSymbol(line[end + 1]))) end++;
            else if (line[end] == '[') depth++;
            else if (line[end] == ']')
            {
                depth--;
                nested |= line.AsSpan(end).StartsWith("](", StringComparison.Ordinal);
            }

            label.Append(line[end]);
        }

        // A label with a link or a picture of its own isn't a row's label.
        if (!line.AsSpan(end).StartsWith("](", StringComparison.Ordinal)
            || nested
            || string.IsNullOrWhiteSpace(label.ToString())
            || label.ToString().Any(char.IsControl))
        {
            cause = "A generated Entries declaration must contain a non-empty inline link label.";
            return false;
        }

        var destinationStart = end + 2;
        var destinationEnd = line.IndexOf(')', destinationStart);
        if (destinationEnd < 0 || destinationEnd == destinationStart)
        {
            cause = "A generated Entries declaration must contain a non-empty destination.";
            return false;
        }

        link = new EntryLink(label.ToString(), line[destinationStart..destinationEnd], line[(destinationEnd + 1)..]);
        return true;
    }

    private static bool TryParsePatterns(
        string source,
        [NotNullWhen(true)] out IReadOnlyList<ApplyToPattern>? patterns,
        [NotNullWhen(false)] out string? cause)
    {
        patterns = null;
        cause = null;
        var values = new List<ApplyToPattern>();
        var position = 0;
        while (position < source.Length)
        {
            if (source[position] != '`')
            {
                cause = "An applies to suffix must contain comma-separated code spans.";
                return false;
            }

            var fenceLength = CountRun(source, position, '`');
            var contentStart = position + fenceLength;
            var contentEnd = FindFence(source, contentStart, fenceLength);
            if (contentEnd < 0)
            {
                cause = "An applies to code span is not closed.";
                return false;
            }

            var text = NormalizeCodeSpanContent(source[contentStart..contentEnd]);
            var parsed = ApplyToPatternMatcher.Parse(text);
            if (parsed.Pattern is not { } pattern)
            {
                cause = "An applies to code span contains an invalid path pattern.";
                return false;
            }

            values.Add(pattern);
            position = contentEnd + fenceLength;
            if (position == source.Length)
            {
                break;
            }

            if (!source.AsSpan(position).StartsWith(", ", StringComparison.Ordinal))
            {
                cause = "ApplyTo patterns must use the canonical comma and space separator.";
                return false;
            }

            position += 2;
            if (position == source.Length)
            {
                cause = "ApplyTo patterns must use the canonical comma and space separator.";
                return false;
            }
        }

        if (values.Count == 0)
        {
            cause = "An applies to suffix requires at least one code span.";
            return false;
        }

        patterns = values;
        return true;
    }

    private static int FindFence(string source, int start, int fenceLength)
    {
        for (var index = start; index < source.Length;)
        {
            if (source[index] != '`')
            {
                index++;
                continue;
            }

            var run = CountRun(source, index, '`');
            if (run == fenceLength)
            {
                return index;
            }

            index += run;
        }

        return -1;
    }

    private static int FindApplyToSeparator(string source)
    {
        for (var index = 0; index < source.Length;)
        {
            if (source.AsSpan(index).StartsWith(ApplyToSeparator, StringComparison.Ordinal))
            {
                return index;
            }

            if (source[index] != '`')
            {
                index++;
                continue;
            }

            var fenceLength = CountRun(source, index, '`');
            var fenceEnd = FindFence(source, index + fenceLength, fenceLength);
            if (fenceEnd < 0)
            {
                return -1;
            }

            index = fenceEnd + fenceLength;
        }

        return -1;
    }

    private static int CountRun(string value, int start, char character)
    {
        var end = start;
        while (end < value.Length && value[end] == character)
        {
            end++;
        }

        return end - start;
    }

    private static string NormalizeCodeSpanContent(string value)
    {
        if (value.Length >= 2 && value[0] == ' ' && value[^1] == ' '
            && value.Any(character => character != ' '))
        {
            return value[1..^1];
        }

        return value;
    }

    private sealed record EntryLink(string Label, string Destination, string Suffix);
}
