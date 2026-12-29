namespace OpenForge.Cli.Core.Framework.Sources.Models.References;

/// <summary>A listed file that comment discovery could not search, with a sentence that says why.</summary>
internal sealed record SourceCommentSkippedFile(string Path, string Cause);
