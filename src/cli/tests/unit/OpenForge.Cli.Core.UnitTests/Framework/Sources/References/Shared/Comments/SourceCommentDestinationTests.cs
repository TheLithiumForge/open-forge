using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;

namespace OpenForge.Cli.Core.UnitTests.Framework.Sources.References.Shared.Comments;

[Trait("Feature", "references"), Trait("Evidence", "Unit"), Trait("Boundary", "Processing")]
public sealed class SourceCommentDestinationTests
{
    [Theory(DisplayName = "The new path of a comment link keeps its author's form and encodes what would end it or a quoted text around it"),
        InlineData("docs/old.md#part", "docs/new.md", "docs/new.md#part"),
        InlineData("./old.md", "docs/sub/new.md", "./sub/new.md"),
        InlineData("./old.md", "src/new.md", "../src/new.md"),
        InlineData("docs/old.md", "docs/new guide.md", "docs/new%20guide.md"),
        InlineData("docs/old.md", "docs/owner's-guide.md", "docs/owner%27s-guide.md"),
        InlineData("docs/old.md", "docs/all*/new.md", "docs/all%2A/new.md"),
        InlineData("docs/old.md", "docs/\"new\"$.md", "docs/%22new%22%24.md"),
        InlineData("docs/old.md", "packages/@app/c++/überblick.md", "packages/@app/c++/überblick.md")]
    public void Write(string authored, string target, string expected)
        => Assert.Equal(expected, SourceCommentDestination.Write("docs/note.md", target, authored));
}
