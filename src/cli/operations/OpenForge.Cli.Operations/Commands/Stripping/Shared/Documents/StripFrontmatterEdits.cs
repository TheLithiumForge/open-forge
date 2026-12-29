using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Structure;
using OpenForge.Cli.Core.Framework.Documents.Yaml.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;

namespace OpenForge.Cli.Core.Commands.Stripping.Shared.Documents;

/// <summary>
/// Removes a complete YAML mapping, whoever wrote its keys. A native SKILL.md keeps its Skill keys
/// and loses only Open Forge's. The plain-docs Interface contract's frontmatter part defines the boundary.
/// </summary>
internal static class StripFrontmatterEdits
{
    private const char ByteOrderMark = '﻿';

    internal static StripDocumentEdits Read(string path, MarkdownDocumentFacts facts)
    {
        if (facts.Frontmatter.State == MarkdownFrontmatterState.Missing)
        {
            return StripDocumentEdits.None;
        }

        if (facts.Frontmatter is not { State: MarkdownFrontmatterState.Complete, BlockSpan: { } block, BodyStart: { } bodyStart }
            || facts.FrontmatterSyntax is not { State: YamlDocumentState.Complete, Root.Mapping: not null })
        {
            return new StripDocumentEdits([], [StripResultFactory.Info(StripFindingCode.FrontmatterKept,
                $"Kept the opening text in '{path}' because it isn't a complete YAML mapping.", path)]);
        }

        if (SourceLogicalPath.ReadFileName(path) == SourceFormClassifier.NativeSkillFileName)
        {
            return StripMetadataEdits.Read(path, facts, StripRewritePart.Frontmatter);
        }

        return new StripDocumentEdits([WholeBlock(facts.Source, block.Start, bodyStart, StripRewritePart.Frontmatter)], []);
    }

    // The block, its delimiters and the line ending after the closing ---. Index puts an empty line below the block it
    // adds to a page, so one empty line goes along. A byte order mark stays at the start.
    internal static StripTextEdit WholeBlock(string source, int blockStart, int bodyStart, StripRewritePart part)
    {
        var start = source.Length > 0 && source[0] == ByteOrderMark ? 1 : blockStart;
        var isEmptyLine = bodyStart < source.Length && source[bodyStart] is '\r' or '\n';
        return new StripTextEdit(start, isEmptyLine ? StripSourceLines.NextLineStart(source, bodyStart) : bodyStart, string.Empty, part);
    }
}
