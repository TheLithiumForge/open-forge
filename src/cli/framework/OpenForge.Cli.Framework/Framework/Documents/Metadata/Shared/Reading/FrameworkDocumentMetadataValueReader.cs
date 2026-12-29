using OpenForge.Cli.Core.Framework.Documents.Metadata.Models;
using OpenForge.Cli.Core.Framework.Documents.Shared.Entries;
using OpenForge.Cli.Core.Framework.Documents.Yaml.Models;
using YamlDotNet.Core;

namespace OpenForge.Cli.Core.Framework.Documents.Metadata.Shared.Reading;

internal static class FrameworkDocumentMetadataValueReader
{
    internal static bool TryRead(
        YamlNode? node,
        string yaml,
        out FrameworkDocumentMetadata? metadata,
        out IReadOnlyList<YamlTextSpan> tagSpans,
        out string? observedDescription,
        out IReadOnlyList<string> observedTags,
        out IReadOnlyList<string> unusableTags,
        out bool malformed)
    {
        metadata = null;
        tagSpans = [];
        observedDescription = null;
        observedTags = [];
        unusableTags = [];
        malformed = false;
        if (node?.Kind == YamlNodeKind.Alias)
        {
            malformed = true;
            return false;
        }

        if (node?.Mapping is null)
        {
            return false;
        }

        var hasDescription = TryGetSupportedValue(
            node,
            FrameworkMetadataFieldReader.Description,
            out var descriptionNode,
            out var duplicateDescription);
        var hasTags = TryGetSupportedValue(
            node,
            FrameworkMetadataFieldReader.Tags,
            out var tagsNode,
            out var duplicateTags);
        var hasResponsibility = TryGetSupportedValue(
            node,
            FrameworkMetadataFieldReader.Responsibility,
            out var responsibilityNode,
            out var duplicateResponsibility);
        if (duplicateDescription || duplicateTags || duplicateResponsibility)
        {
            malformed = true;
            return false;
        }

        if (hasDescription
            && (descriptionNode?.ContainsAlias == true || descriptionNode?.Scalar is null))
        {
            malformed = true;
            return false;
        }

        if (descriptionNode?.Scalar is { } descriptionScalar && !IsBlank(descriptionScalar))
        {
            observedDescription = descriptionScalar.Value;
        }

        IReadOnlyList<YamlScalar>? tagFacts = null;
        if (hasTags && tagsNode is not null)
        {
            // Another tool's tags, such as `tags: my tag` or `[getting started]`, never hide the page. They are left out by name.
            var items = (tagsNode.Sequence ?? [tagsNode]).Where(item => item.Scalar is not { } tag || !IsBlank(tag)).ToArray();
            tagFacts = items.Select(item => item.Scalar).OfType<YamlScalar>()
                .Where(tag => FrameworkDocumentMetadataTagGrammar.IsValid(tag.Value))
                .DistinctBy(tag => tag.Value, StringComparer.Ordinal).ToArray();
            unusableTags = items.Where(item => !FrameworkDocumentMetadataTagGrammar.IsValid(item.Scalar?.Value))
                .Select(item => MarkdownEntryRowFormatter.ToOneLine(item.Scalar?.Value ?? yaml.Substring(item.Span.Start, item.Span.Length))).ToArray();
        }

        string? responsibility = null;
        var responsibilityMissing = false;
        if (hasResponsibility)
        {
            if (responsibilityNode?.ContainsAlias == true
                || responsibilityNode?.Scalar is not { } responsibilityScalar)
            {
                malformed = true;
                return false;
            }

            if (string.IsNullOrWhiteSpace(responsibilityScalar.Value))
            {
                responsibilityMissing = true;
            }
            else
            {
                responsibility = responsibilityScalar.Value;
            }
        }

        observedTags = tagFacts?.Select(tag => tag.Value).ToArray() ?? [];
        if (responsibilityMissing)
        {
            return false;
        }

        if (observedDescription is null || tagFacts is not { Count: > 0 })
        {
            return false;
        }

        metadata = new FrameworkDocumentMetadata(
            observedDescription,
            tagFacts.Select(tag => tag.Value).ToArray(),
            responsibility);
        tagSpans = tagFacts.Select(tag => tag.Span).ToArray();
        return true;
    }

    internal static YamlTextSpan? ReadDuplicateKey(YamlNode node)
    {
        if (node.Mapping is not { } mapping)
        {
            return null;
        }

        return mapping
            .Where(entry => FrameworkMetadataFieldReader.Read(entry.Key.Scalar?.Value) is not null)
            .GroupBy(entry => entry.Key.Scalar?.Value, StringComparer.Ordinal)
            .Where(group => group.Count() > 1)
            .SelectMany(group => group.Skip(1))
            .OrderBy(entry => entry.Key.Scalar?.Span.Start)
            .Select(entry => entry.Key.Scalar?.Span)
            .OfType<YamlTextSpan>()
            .FirstOrDefault();
    }

    private static bool IsBlank(YamlScalar scalar)
        => string.IsNullOrWhiteSpace(scalar.Value)
            || scalar.Style == ScalarStyle.Plain && (scalar.Value == "~" || scalar.Value.Equals("null", StringComparison.OrdinalIgnoreCase));

    private static bool TryGetSupportedValue(
        YamlNode node,
        string key,
        out YamlNode? value,
        out bool duplicate)
    {
        value = null;
        duplicate = false;
        foreach (var entry in node.Mapping
                     ?? throw new InvalidOperationException(
                         "Open Forge metadata value selection requires a mapping node."))
        {
            if (!string.Equals(entry.Key.Scalar?.Value, key, StringComparison.Ordinal))
            {
                continue;
            }

            if (value is not null)
            {
                duplicate = true;
                value = null;
                return true;
            }

            value = entry.Value;
        }

        return value is not null;
    }
}
