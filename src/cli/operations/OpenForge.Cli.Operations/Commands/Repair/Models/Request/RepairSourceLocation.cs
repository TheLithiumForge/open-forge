using System.Globalization;
using System.Text.RegularExpressions;
using OpenForge.Cli.Core.Commands.Repair.Shared.Request;

namespace OpenForge.Cli.Core.Commands.Repair.Models.Request;

internal sealed partial record RepairSourceLocation
{
    private const string RootPrefix = "./";

    internal RepairSourceLocation(string sourceCanonicalPath, int line, int column)
    {
        SourceCanonicalPath = RepairPathValidation.ValidateSourcePath(
            sourceCanonicalPath,
            nameof(sourceCanonicalPath));
        if (line < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(line),
                line,
                "A Repair source location line must be positive.");
        }

        if (column < 1)
        {
            throw new ArgumentOutOfRangeException(
                nameof(column),
                column,
                "A Repair source location column must be positive.");
        }

        Line = line;
        Column = column;
    }

    internal string SourceCanonicalPath { get; }

    internal int Line { get; }

    internal int Column { get; }

    // Repair writes path@line:column. Doctor and References print path:line:column, References with a leading ./ for code.
    // Every one of them can be pasted here.
    internal static RepairSourceLocation Parse(string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value);
        var match = Position().Match(value);
        if (!match.Success
            || !int.TryParse(match.Groups["line"].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var line)
            || !int.TryParse(match.Groups["column"].ValueSpan, NumberStyles.None, CultureInfo.InvariantCulture, out var column)
            || line < 1
            || column < 1)
        {
            throw new ArgumentException(
                "A Repair source location must end with a positive line and column, such as src/a.ts:12:4.",
                nameof(value));
        }

        var path = match.Groups["path"].Value;
        return new RepairSourceLocation(path.StartsWith(RootPrefix, StringComparison.Ordinal) ? path[RootPrefix.Length..] : path, line, column);
    }

    // The path itself can hold an @. A third number after an @ position belongs to neither form.
    [GeneratedRegex("^(?<path>.+?)(?<!@[0-9]+)[@:](?<line>[0-9]+):(?<column>[0-9]+)$", RegexOptions.CultureInvariant)]
    private static partial Regex Position();

    public override string ToString()
        => string.Create(
            CultureInfo.InvariantCulture,
            $"{SourceCanonicalPath}@{Line}:{Column}");
}
