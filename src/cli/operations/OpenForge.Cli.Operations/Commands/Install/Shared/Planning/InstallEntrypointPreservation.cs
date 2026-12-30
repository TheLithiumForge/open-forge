using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;

namespace OpenForge.Cli.Core.Commands.Install.Shared.Planning;

internal static class InstallEntrypointPreservation
{
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    /// <summary>
    /// The text to keep beside the installed entrypoint. Its Entries section only goes when the installed entrypoint has the
    /// same rows. Any other line can be the person's own, so the section stays whole then.
    /// </summary>
    internal static byte[] Preserve(byte[] entrypoint, byte[]? existingOverwrite, IEnumerable<string> installedRows)
    {
        var text = StrictUtf8.GetString(entrypoint);
        var generated = installedRows.Append(MarkdownEntriesSectionReader.EmptyEntry).ToHashSet(StringComparer.Ordinal);
        if (new MarkdownDocumentParser().Parse(text).GeneratedRegion is
            { State: MarkdownGeneratedRegionState.Complete, ContentSpan: { } content, RegionSpan: { } region }
            && text[content.Start..content.End].Split('\n').Select(line => line.TrimEnd('\r'))
                .All(line => string.IsNullOrWhiteSpace(line) || MarkdownEntriesSectionReader.IsRetiredGuard(line) || generated.Contains(line)))
        {
            text = text.Remove(region.Start, region.Length);
        }

        var preserved = StrictUtf8.GetBytes(text);
        if (existingOverwrite is null || existingOverwrite.Length == 0)
        {
            return preserved;
        }

        // Keep the existing customization last so its established precedence survives.
        _ = StrictUtf8.GetString(existingOverwrite);
        var separator = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n\r\n"u8 : "\n\n"u8;
        return [.. preserved, .. separator, .. existingOverwrite];
    }
}
