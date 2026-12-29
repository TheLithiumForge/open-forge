using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Markdown;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;

namespace OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Completion;

internal static class FrameworkMetadataDescriptionDeriver
{
    internal static string Derive(string canonicalPath, MarkdownDocumentFacts document)
        => ReadHeading(document) ?? ReadFileName(canonicalPath);

    /// <summary>The page's first heading. The one that opens its Entries section never names the page.</summary>
    internal static string? ReadHeading(MarkdownDocumentFacts document)
    {
        var heading = document.Headings.FirstOrDefault(heading => heading.IsTopLevel && !string.IsNullOrWhiteSpace(heading.VisibleText)
            && (heading.Level != 2 || heading.VisibleText != MarkdownEntriesSectionReader.EntriesHeadingText));
        return heading is { IsVisibleTextSupported: true } ? MarkdownEntryRowFormatter.ToOneLine(heading.VisibleText) : null;
    }

    internal static string ReadFileName(string canonicalPath) => SentenceCase(Path.GetFileNameWithoutExtension(canonicalPath));

    internal static string SentenceCase(string stem)
    {
        var words = new StringBuilder(stem.Length);
        for (var index = 0; index < stem.Length; index++)
        {
            var character = stem[index];
            if (character is '-' or '_' || char.IsWhiteSpace(character))
            {
                words.Append(' ');
                continue;
            }

            if (index > 0 && char.IsUpper(character)
                && (char.IsLower(stem[index - 1]) || char.IsDigit(stem[index - 1])
                    || char.IsUpper(stem[index - 1]) && index + 1 < stem.Length && char.IsLower(stem[index + 1])))
            {
                words.Append(' ');
            }

            words.Append(char.ToLowerInvariant(character));
        }

        var text = MarkdownEntryRowFormatter.ToOneLine(words.ToString());
        if (!text.Any(char.IsLetterOrDigit)) return "Note";
        var firstLetter = text.TakeWhile(character => !char.IsLetter(character)).Count();
        if (firstLetter == text.Length) return text;
        return text[..firstLetter] + char.ToUpperInvariant(text[firstLetter]) + text[(firstLetter + 1)..];
    }
}
