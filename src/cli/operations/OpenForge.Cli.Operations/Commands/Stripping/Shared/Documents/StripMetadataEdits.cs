using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Metadata;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Models.Syntax;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Applicability;
using OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Reading;
using OpenForge.Cli.Core.Framework.Documents.Yaml.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

/// <summary>
/// Removes Open Forge frontmatter keys by whole lines and keeps every other byte. A native SKILL.md keeps
/// its Skill keys, and tags Open Forge can't have written stay. The plain-docs Interface contract's metadata part
/// defines which keys go.
/// </summary>
internal static class StripMetadataEdits
{
    private const string SharedLine = "an Open Forge key shares a line with another key";

    // part names the selected part, because frontmatter falls back to these edits for a native SKILL.md.
    internal static StripDocumentEdits Read(string path, MarkdownDocumentFacts facts, StripRewritePart part = StripRewritePart.Metadata)
    {
        var skill = SourceLogicalPath.ReadFileName(path) == SourceFormClassifier.NativeSkillFileName;
        var frontmatter = facts.Frontmatter;
        if (frontmatter.State == MarkdownFrontmatterState.Missing)
        {
            return StripDocumentEdits.None;
        }

        if (frontmatter is not { State: MarkdownFrontmatterState.Complete, BlockSpan: { } block, YamlSpan: { } yamlSpan, BodyStart: { } bodyStart })
        {
            return Keep(path, "its closing --- line is missing");
        }

        if (facts.FrontmatterSyntax is not { State: YamlDocumentState.Complete } yaml)
        {
            return Keep(path, "it isn't valid YAML");
        }

        if (yaml.Root?.Mapping is not { } entries)
        {
            return StripDocumentEdits.None;
        }

        var removed = SelectRemoved(entries, skill, out var duplicate);
        if (duplicate)
        {
            return Keep(path, "it has more than one open-forge key");
        }

        // Index leaves a page alone whose own description or tags it can't read, so none of its keys has to be Open Forge's.
        var metadata = new FrameworkDocumentMetadataParser().Parse(facts, FrameworkMetadataReadScope.RoutedSource);
        if (removed.Count > 0 && metadata is { State: FrameworkDocumentMetadataState.Malformed, Syntax.AuthoredForm: FrontmatterForm.Root })
        {
            return Keep(path, "Open Forge can't read its description or tags");
        }

        // Open Forge never writes a tag it can't use or an empty list, and index leaves a page that has one as it is. Such
        // tags belong to another tool, for example the user's documentation site.
        var foreignTags = !metadata.UnusableTags.IsEmpty || metadata.ObservedTags.IsEmpty;
        var keepsTags = foreignTags && removed.RemoveWhere(entry => IsKey(entry, FrameworkMetadataFieldReader.Tags)) > 0;
        if (removed.Count == 0)
        {
            return StripDocumentEdits.None with { KeepsTags = keepsTags };
        }

        // A YAML alias repeats a value that another key names with an anchor. Without that key the block can't be read.
        var needed = entries.Where(entry => !removed.Contains(entry)).SelectMany(entry => entry.Aliases).ToHashSet(StringComparer.Ordinal);
        if (removed.SelectMany(entry => entry.Anchors).Any(needed.Contains))
        {
            return Keep(path, "another key takes its value from an Open Forge key");
        }

        if (removed.Count == entries.Count)
        {
            return new StripDocumentEdits([StripFrontmatterEdits.WholeBlock(facts.Source, block.Start, bodyStart, part)], []);
        }

        var edits = new List<StripTextEdit>();
        var kept = entries.Where(entry => !removed.Contains(entry)).Select(entry => yamlSpan.Start + entry.Key.Span.Start).ToArray();
        foreach (var entry in removed)
        {
            var keyStart = yamlSpan.Start + entry.Key.Span.Start;
            var lineStart = StripSourceLines.LineStart(facts.Source, keyStart);
            if (!StripSourceLines.IsBlank(facts.Source, lineStart, keyStart))
            {
                return Keep(path, SharedLine);
            }

            var last = yamlSpan.Start + Math.Max(entry.Key.Span.End, ContentEnd(yaml.Source, entry.Value)) - 1;
            var end = StripSourceLines.NextLineStart(facts.Source, Math.Max(last, keyStart));
            if (kept.Any(position => position >= lineStart && position < end))
            {
                return Keep(path, SharedLine);
            }

            edits.Add(new StripTextEdit(lineStart, Math.Min(end, yamlSpan.End), string.Empty, part));
        }

        return new StripDocumentEdits(edits, []) { KeepsTags = keepsTags };
    }

    private static StripDocumentEdits Keep(string path, string because)
        => new([], [StripResultFactory.Info(StripFindingCode.FrontmatterKept, $"Kept the frontmatter in '{path}' because {because}.", path)]);

    // The parser ends a block list or mapping where the next key starts, so its span also covers a comment before that key.
    // The last item ends the value instead. A bracketed one ends with its bracket.
    private static int ContentEnd(string source, YamlNode node)
    {
        if (node.Span.Length > 0 && source[node.Span.End - 1] is ']' or '}')
        {
            return node.Span.End;
        }

        return node switch
        {
            { Sequence: [.., var item] } => ContentEnd(source, item),
            { Mapping: [.., var entry] } => Math.Max(entry.Key.Span.End, ContentEnd(source, entry.Value)),
            _ => node.Span.End,
        };
    }

    // A native SKILL.md keeps description, because the Skill format reads it.
    private static HashSet<YamlMappingEntry> SelectRemoved(IReadOnlyList<YamlMappingEntry> entries, bool skill, out bool duplicate)
    {
        var scoped = entries.Where(entry => IsKey(entry, ApplyToMetadataReader.OpenForgeKey)).ToArray();
        duplicate = scoped.Length > 1;
        var removed = new HashSet<YamlMappingEntry>(ReferenceEqualityComparer.Instance);
        if (scoped.Length == 1)
        {
            removed.Add(scoped[0]);
            foreach (var entry in entries.Where(entry => IsKey(entry, ApplyToMetadataReader.ApplyToKey)))
            {
                removed.Add(entry);
            }

            return removed;
        }

        foreach (var entry in entries.Where(entry => IsKey(entry, ApplyToMetadataReader.ApplyToKey)
            || FrameworkMetadataFieldReader.Read(entry.Key.Scalar?.Value) is { } field && !(skill && field == FrameworkMetadataField.Description)))
        {
            removed.Add(entry);
        }

        return removed;
    }

    private static bool IsKey(YamlMappingEntry entry, string key)
        => string.Equals(entry.Key.Scalar?.Value, key, StringComparison.Ordinal);
}
