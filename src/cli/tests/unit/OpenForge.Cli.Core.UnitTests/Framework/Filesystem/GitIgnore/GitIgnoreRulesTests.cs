using OpenForge.Cli.Core.Framework.Filesystem.GitIgnore;
using OpenForge.Cli.Core.Framework.Filesystem.GitIgnore.Models;

namespace OpenForge.Cli.Core.UnitTests.Framework.Filesystem.GitIgnore;

[Trait("Feature", "route-inspect"), Trait("Evidence", "Unit"), Trait("Boundary", "Processing")]
public sealed class GitIgnoreRulesTests
{
    [Theory(DisplayName = "Ignore parsing stops on cancellation between lines and after the final line")]
    [InlineData(false), InlineData(true)]
    public void ParsingCancellation(bool afterLastLine)
    {
        using var cancellation = new CancellationTokenSource();
        var reached = false;
        Assert.Throws<OperationCanceledException>(() => GitIgnoreRules.Parse("", Lines(), cancellation.Token));
        Assert.True(reached);

        IEnumerable<string> Lines()
        {
            yield return "*.log";
            reached = true;
            cancellation.Cancel();
            if (!afterLastLine)
            {
                yield return "#comment";
                throw new InvalidOperationException("Cancelled parsing must not continue through comments.");
            }
        }
    }

    [Theory(DisplayName = "Ignore evaluation stops on cancellation between rules and after the final rule")]
    [InlineData(false), InlineData(true)]
    public void EvaluationCancellation(bool afterLastRule)
    {
        using var cancellation = new CancellationTokenSource();
        var parsed = GitIgnoreRules.Parse("", ["*.log", "!keep.log"], cancellation.Token);
        var reached = false;
        Assert.Throws<OperationCanceledException>(() => GitIgnoreRules.IsIncluded(Rules(), "keep.log", false, cancellation.Token));
        Assert.True(reached);

        IEnumerable<GitIgnoreRule> Rules()
        {
            yield return parsed.Rules[0];
            reached = true;
            cancellation.Cancel();
            if (!afterLastRule)
            {
                yield return parsed.Rules[1];
                throw new InvalidOperationException("Cancelled evaluation must not continue through rules.");
            }
        }
    }

    [Theory(DisplayName = "Fallback ignore translation preserves literal syntax and shared wildcard semantics")]
    [InlineData("*.log", "nested/a.log", false, false)]
    [InlineData("/a.log", "nested/a.log", false, true)]
    [InlineData("docs/", "docs", false, true)]
    [InlineData("docs/", "docs", true, false)]
    [InlineData("docs/**", "docs", true, true)]
    [InlineData("docs/**", "docs/a.md", false, false)]
    [InlineData("{a,b}.md", "{a,b}.md", false, false)]
    [InlineData("{a,b}.md", "a.md", false, true)]
    [InlineData("a,b.md", "a,b.md", false, false)]
    [InlineData("\\#file", "#file", false, false)]
    [InlineData("\\!file", "!file", false, false)]
    [InlineData("a\\*.md", "a*.md", false, false)]
    [InlineData("a\\*.md", "abc.md", false, true)]
    [InlineData("a\\?.md", "a?.md", false, false)]
    [InlineData("a\\?.md", "ab.md", false, true)]
    [InlineData("\\[a\\]", "[a]", false, false)]
    [InlineData(" leading", " leading", false, false)]
    [InlineData("trailing  ", "trailing", false, false)]
    [InlineData("trailing\\ ", "trailing ", false, false)]
    [InlineData("[!a-c]?.md", "z1.md", false, false)]
    [InlineData("[!!]{a,b}", "x{a,b}", false, false)]
    [InlineData("*.MD", "a.md", false, true)]
    [InlineData("[a-c].log", "B.log", false, true)]
    [InlineData("[a-c].log", "b.log", false, false)]
    public void Translation(string line, string path, bool directory, bool included)
    {
        var parsed = GitIgnoreRules.Parse("", [line], TestContext.Current.CancellationToken);
        Assert.Equal(0, parsed.SkippedLines);
        Assert.Single(parsed.Rules);
        Assert.Equal(included, GitIgnoreRules.IsIncluded(parsed.Rules, path, directory, TestContext.Current.CancellationToken));
    }

    [Fact(DisplayName = "Fallback ignore rules use literal base directories and last matching ancestor or local rule")]
    public void Precedence()
    {
        var token = TestContext.Current.CancellationToken;
        var parent = GitIgnoreRules.Parse("", ["docs/**", "!docs/keep.md"], token);
        Assert.True(GitIgnoreRules.IsIncluded(parent.Rules, "docs", true, token));
        Assert.True(GitIgnoreRules.IsIncluded(parent.Rules, "docs/keep.md", false, token));
        Assert.False(GitIgnoreRules.IsIncluded(parent.Rules, "docs/drop.md", false, token));
        var local = GitIgnoreRules.Parse("docs", ["!drop.md", "keep.md"], token);
        var combined = parent.Rules.AddRange(local.Rules);
        Assert.True(GitIgnoreRules.IsIncluded(combined, "docs/drop.md", false, token));
        Assert.False(GitIgnoreRules.IsIncluded(combined, "docs/keep.md", false, token));
        var literal = GitIgnoreRules.Parse("[docs]", ["*.md"], token);
        Assert.False(GitIgnoreRules.IsIncluded(literal.Rules, "[docs]/a.md", false, token));
        Assert.True(GitIgnoreRules.IsIncluded(literal.Rules, "d/a.md", false, token));
        var restoredDirectory = GitIgnoreRules.Parse("", ["docs/", "!docs/"], token);
        Assert.True(GitIgnoreRules.IsIncluded(restoredDirectory.Rules, "docs", true, token));
    }

    [Theory(DisplayName = "Unsupported fallback ignore lines are counted without reinterpretation")]
    [InlineData("[[:alpha:]]"), InlineData("[[.a.]]"), InlineData("[[=a=]]")]
    [InlineData("[a\\b]"), InlineData("a\\/b"), InlineData("a\\\\b"), InlineData("dangling\\")]
    [InlineData("[unfinished"), InlineData("../outside"), InlineData("!")]
    public void Unsupported(string line)
    {
        var parsed = GitIgnoreRules.Parse("", ["", "#comment", "   ", line], TestContext.Current.CancellationToken);
        Assert.Equal(1, parsed.SkippedLines);
        Assert.Empty(parsed.Rules);
        Assert.True(GitIgnoreRules.IsIncluded(parsed.Rules, "anything.md", false, TestContext.Current.CancellationToken));
    }
}
