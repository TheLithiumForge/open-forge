using System.Collections.Immutable;

namespace OpenForge.Cli.Core.Framework.Filesystem.GitIgnore.Models;

internal sealed record GitIgnoreParseResult(ImmutableArray<GitIgnoreRule> Rules, int SkippedLines);
