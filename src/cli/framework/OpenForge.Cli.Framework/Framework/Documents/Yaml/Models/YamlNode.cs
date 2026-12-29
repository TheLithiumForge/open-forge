using YamlDotNet.Core;

namespace OpenForge.Cli.Core.Framework.Documents.Yaml.Models;

internal enum YamlNodeKind
{
    Scalar,
    Sequence,
    Mapping,
    Alias,
}

internal sealed record YamlScalar
{
    internal YamlScalar(string value, YamlTextSpan span)
        : this(value, ScalarStyle.Any, string.Empty, false, false, span)
    {
    }

    internal YamlScalar(
        string value,
        ScalarStyle style,
        string tag,
        bool isPlainImplicit,
        bool isQuotedImplicit,
        YamlTextSpan span)
    {
        ArgumentNullException.ThrowIfNull(value);
        ArgumentNullException.ThrowIfNull(tag);
        ArgumentNullException.ThrowIfNull(span);
        Value = value;
        Style = style;
        Tag = tag;
        IsPlainImplicit = isPlainImplicit;
        IsQuotedImplicit = isQuotedImplicit;
        Span = span;
    }

    internal string Value { get; }

    internal ScalarStyle Style { get; }

    internal string Tag { get; }

    internal bool IsPlainImplicit { get; }

    internal bool IsQuotedImplicit { get; }

    internal YamlTextSpan Span { get; }
}

internal sealed record YamlMappingEntry
{
    internal YamlMappingEntry(YamlNode key, YamlNode value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        Key = key;
        Value = value;
    }

    internal YamlNode Key { get; }

    internal YamlNode Value { get; }

    /// <summary>The names this entry gives to its values, so other entries can repeat them.</summary>
    internal IEnumerable<string> Anchors => Nodes.Where(node => node.Kind != YamlNodeKind.Alias).Select(node => node.AnchorName).OfType<string>();

    /// <summary>The names whose values this entry repeats.</summary>
    internal IEnumerable<string> Aliases => Nodes.Where(node => node.Kind == YamlNodeKind.Alias).Select(node => node.AnchorName).OfType<string>();

    private IEnumerable<YamlNode> Nodes => Key.Nodes.Concat(Value.Nodes);
}

internal sealed class YamlNode
{
    private YamlNode(
        YamlNodeKind kind,
        YamlTextSpan span,
        YamlScalar? scalar,
        IReadOnlyList<YamlNode>? sequence,
        IReadOnlyList<YamlMappingEntry>? mapping,
        string? anchorName)
    {
        Kind = kind;
        Span = span;
        Scalar = scalar;
        Sequence = sequence;
        Mapping = mapping;
        AnchorName = anchorName;
    }

    internal YamlNodeKind Kind { get; }

    internal YamlTextSpan Span { get; }

    internal YamlScalar? Scalar { get; }

    internal IReadOnlyList<YamlNode>? Sequence { get; }

    internal IReadOnlyList<YamlMappingEntry>? Mapping { get; }

    /// <summary>The name this node has for aliases, or the name an alias repeats.</summary>
    internal string? AnchorName { get; }

    /// <summary>This node and every node below it.</summary>
    internal IEnumerable<YamlNode> Nodes
        => [this, .. Sequence?.SelectMany(node => node.Nodes) ?? [], .. Mapping?.SelectMany(entry => entry.Key.Nodes.Concat(entry.Value.Nodes)) ?? []];

    internal bool ContainsAlias
        => Kind == YamlNodeKind.Alias
            || Sequence?.Any(node => node.ContainsAlias) == true
            || Mapping?.Any(entry => entry.Key.ContainsAlias || entry.Value.ContainsAlias) == true;

    internal bool ContainsUnsupportedMapping
    {
        get
        {
            if (Sequence?.Any(node => node.ContainsUnsupportedMapping) == true)
            {
                return true;
            }

            if (Mapping is null)
            {
                return false;
            }

            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var entry in Mapping)
            {
                if (entry.Key.Scalar is null
                    || !keys.Add(entry.Key.Scalar.Value)
                    || entry.Key.ContainsUnsupportedMapping
                    || entry.Value.ContainsUnsupportedMapping)
                {
                    return true;
                }
            }

            return false;
        }
    }

    internal static YamlNode FromScalar(YamlScalar scalar, string? anchorName = null)
    {
        ArgumentNullException.ThrowIfNull(scalar);
        return new YamlNode(YamlNodeKind.Scalar, scalar.Span, scalar, null, null, anchorName);
    }

    internal static YamlNode FromSequence(YamlTextSpan span, IEnumerable<YamlNode> sequence, string? anchorName = null)
    {
        ArgumentNullException.ThrowIfNull(span);
        ArgumentNullException.ThrowIfNull(sequence);
        return new YamlNode(YamlNodeKind.Sequence, span, null, Snapshot(sequence, nameof(sequence)), null, anchorName);
    }

    internal static YamlNode FromMapping(YamlTextSpan span, IEnumerable<YamlMappingEntry> mapping, string? anchorName = null)
    {
        ArgumentNullException.ThrowIfNull(span);
        ArgumentNullException.ThrowIfNull(mapping);
        return new YamlNode(YamlNodeKind.Mapping, span, null, null, Snapshot(mapping, nameof(mapping)), anchorName);
    }

    internal static YamlNode Alias(YamlTextSpan span, string? anchorName = null)
    {
        ArgumentNullException.ThrowIfNull(span);
        return new YamlNode(YamlNodeKind.Alias, span, null, null, null, anchorName);
    }

    internal bool TryGetMappingValue(string key, out YamlNode? value)
    {
        value = null;
        if (Mapping is null)
        {
            return false;
        }

        foreach (var entry in Mapping)
        {
            if (!string.Equals(entry.Key.Scalar?.Value, key, StringComparison.Ordinal))
            {
                continue;
            }

            if (value is not null)
            {
                value = null;
                return false;
            }

            value = entry.Value;
        }

        return value is not null;
    }

    private static IReadOnlyList<T> Snapshot<T>(IEnumerable<T> values, string parameterName)
        where T : class
    {
        var materialized = values.ToArray();
        if (materialized.Any(value => value is null))
        {
            throw new ArgumentException("A YAML child collection cannot contain null values.", parameterName);
        }

        return Array.AsReadOnly(materialized);
    }
}
