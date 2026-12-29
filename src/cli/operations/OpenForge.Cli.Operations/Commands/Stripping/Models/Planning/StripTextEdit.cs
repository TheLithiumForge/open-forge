using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;

namespace OpenForge.Cli.Core.Commands.Stripping.Models.Planning;

/// <summary>One replacement of the source characters from Start up to End.</summary>
internal sealed record StripTextEdit(int Start, int End, string Replacement, StripRewritePart Part)
{
    internal bool IsRemoval => Replacement.Length == 0;

    internal bool Contains(StripTextEdit other) => IsRemoval && Start <= other.Start && other.End <= End;
}

/// <summary>The edits one part plans for a document, and what it left because it can't edit it safely.</summary>
internal sealed record StripDocumentEdits(IReadOnlyList<StripTextEdit> Edits, ImmutableArray<StripFinding> Findings)
{
    internal static StripDocumentEdits None { get; } = new([], []);

    // Links that stay although this plan removes what they lead to.
    internal int LinksWithoutTarget { get; init; }

    // The document keeps tags that Open Forge can't have written.
    internal bool KeepsTags { get; init; }
}
