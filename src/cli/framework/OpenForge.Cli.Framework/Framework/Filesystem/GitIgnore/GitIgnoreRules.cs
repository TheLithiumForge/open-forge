using System.Collections.Immutable;
using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability;
using OpenForge.Cli.Core.Framework.Filesystem.GitIgnore.Models;

namespace OpenForge.Cli.Core.Framework.Filesystem.GitIgnore;

internal static class GitIgnoreRules
{
    private const string FileName = ".gitignore";

    /// <summary>Reads the rules of the <c>.gitignore</c> file directly in one folder. A missing or linked file has none.</summary>
    internal static GitIgnoreParseResult ReadFolder(string physicalFolder, string baseDirectory, CancellationToken cancellationToken = default)
    {
        var path = Path.Combine(physicalFolder, FileName);
        try
        {
            if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != 0) return new([], 0);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return new([], 0);
        }

        using var reader = new StreamReader(path, new UTF8Encoding(false, true), detectEncodingFromByteOrderMarks: false);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            cancellationToken.ThrowIfCancellationRequested();
            lines.Add(lines.Count == 0 ? line.TrimStart('\uFEFF') : line);
        }

        return Parse(baseDirectory, lines, cancellationToken);
    }

    internal static GitIgnoreParseResult Parse(string baseDirectory, IEnumerable<string> lines, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var rules = ImmutableArray.CreateBuilder<GitIgnoreRule>();
        var skipped = 0;
        foreach (var original in lines)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var line = TrimTrailingSpaces(original, cancellationToken);
            if (line.Length == 0 || line[0] == '#')
            {
                continue;
            }

            var include = line[0] == '!';
            if (include)
            {
                line = line[1..];
            }

            var translated = Translate(line, cancellationToken);
            var directoryOnly = line.EndsWith('/');
            if (translated is null)
            {
                skipped++;
                continue;
            }

            if (directoryOnly)
            {
                translated = translated[..^1];
            }

            var anchored = translated.Contains('/');
            if (translated.StartsWith('/'))
            {
                translated = translated[1..];
            }

            if (translated.Length == 0)
            {
                skipped++;
                continue;
            }

            if (!anchored)
            {
                translated = "**/" + translated;
            }

            if (translated.EndsWith("/**", StringComparison.Ordinal))
            {
                translated += "/*";
            }

            var parsed = ApplyToPatternMatcher.Parse(translated);
            cancellationToken.ThrowIfCancellationRequested();
            if (parsed.Pattern is not { } pattern)
            {
                skipped++;
                continue;
            }

            rules.Add(new(baseDirectory, pattern, include, directoryOnly));
        }

        var result = new GitIgnoreParseResult(rules.ToImmutable(), skipped);
        cancellationToken.ThrowIfCancellationRequested();
        return result;
    }

    internal static bool IsIncluded(IEnumerable<GitIgnoreRule> rules, string path, bool isDirectory, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var included = true;
        foreach (var rule in rules)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (rule.DirectoryOnly && !isDirectory)
            {
                continue;
            }

            var relative = path;
            if (rule.BaseDirectory.Length > 0)
            {
                var prefix = rule.BaseDirectory + "/";
                if (!path.StartsWith(prefix, StringComparison.Ordinal))
                {
                    continue;
                }

                relative = path[prefix.Length..];
            }

            // .gitignore rules keep Git's default case-sensitive matching; only applyTo ignores case.
            if (ApplyToPatternMatcher.IsMatch(rule.Pattern, relative, MatchCasing.CaseSensitive))
            {
                included = rule.Include;
            }
        }

        cancellationToken.ThrowIfCancellationRequested();
        return included;
    }

    private static string TrimTrailingSpaces(string line, CancellationToken cancellationToken)
    {
        var end = line.Length;
        while (end > 0 && line[end - 1] == ' ')
        {
            cancellationToken.ThrowIfCancellationRequested();
            var escapes = 0;
            for (var index = end - 2; index >= 0 && line[index] == '\\'; index--)
            {
                cancellationToken.ThrowIfCancellationRequested();
                escapes++;
            }

            if (escapes % 2 != 0)
            {
                break;
            }

            end--;
        }

        return line[..end];
    }

    private static string? Translate(string line, CancellationToken cancellationToken)
    {
        var result = new StringBuilder();
        for (var index = 0; index < line.Length; index++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var character = line[index];
            if (character == '\\')
            {
                if (++index == line.Length || line[index] is '/' or '\\')
                {
                    return null;
                }

                var literal = line[index];
                if (literal is '*' or '?' or '[' or ']' or '{' or '}')
                {
                    result.Append('[').Append(literal).Append(']');
                }
                else
                {
                    result.Append(literal);
                }

                continue;
            }

            if (character == '[')
            {
                var end = ApplyToPatternMatcher.FindClassEnd(line, index);
                if (end < 0)
                {
                    return null;
                }

                var members = line.AsSpan(index, end - index + 1);
                if (members.Contains('\\') || members.Contains("[:", StringComparison.Ordinal)
                    || members.Contains("[.", StringComparison.Ordinal) || members.Contains("[=", StringComparison.Ordinal))
                {
                    return null;
                }

                result.Append(members);
                index = end;
            }
            else if (character is '{' or '}')
            {
                result.Append('[').Append(character).Append(']');
            }
            else
            {
                result.Append(character);
            }
        }

        return result.ToString();
    }
}
