using System.Text;
using OpenForge.Cli.Core.Commands.Install.Shared.Planning;

namespace OpenForge.Cli.Core.UnitTests.Commands.Install;

public sealed class InstallEntrypointPreservationTests
{
    [Theory, InlineData("\n"), InlineData("\r\n")]
    [Trait("Boundary", "Processing"), Trait("Feature", "install-command"), Trait("Evidence", "Unit")]
    public void PlainContentAndExistingCompanionRetainTheirBytesAndOrder(string newline)
    {
        var original = Encoding.UTF8.GetBytes($"\uFEFF# Local context{newline}{newline}Keep café and [guide](guide.md).{newline}");
        var companion = Encoding.UTF8.GetBytes($"# Existing customization{newline}Prefer local guidance.{newline}");

        var result = InstallEntrypointPreservation.Preserve(original, companion, []);

        Assert.Equal(original, result[..original.Length]);
        Assert.Equal(companion, result[^companion.Length..]);
        Assert.Equal(original, InstallEntrypointPreservation.Preserve(original, null, []));
    }

    [Theory(DisplayName = "The saved text only leaves out a list that the installed one repeats")]
    [InlineData("- [Rule](rule.md) - #Directive\n", true)]
    [InlineData("- none - No entries - #Empty\n", true)]
    [InlineData("- [Rule](rule.md) - #Directive\n- Nurse on call is Ann.\n", false)]
    [InlineData("- [First call Joe](rule.md)\n", false)]
    [InlineData("- [Rule](rule.md) - #Directive\n\nAsk Ann before you change this.\n", false)]
    [Trait("Boundary", "Processing"), Trait("Feature", "install-command"), Trait("Evidence", "Unit")]
    public void OwnListStaysWhole(string entries, bool leftOut)
    {
        const string before = "# Local rules\n\nKeep this rule.\n\n";
        const string after = "## Notes\n\nKeep these notes.\n";
        var original = before + "## Entries\n\n" + entries + "\n" + after;

        var result = Encoding.UTF8.GetString(InstallEntrypointPreservation.Preserve(
            Encoding.UTF8.GetBytes(original), null, ["- [Rule](rule.md) - #Directive"]));

        Assert.Equal(leftOut ? before + after : original, result);
    }

    [Fact]
    [Trait("Boundary", "Processing"), Trait("Feature", "install-command"), Trait("Evidence", "Unit")]
    public void AmbiguousNavigationIsPreservedRatherThanDiscarded()
    {
        var original = Encoding.UTF8.GetBytes("# Local\n\n## Entries\n\nKeep this prose.\n\n## Entries\n\nAlso keep this.\n");

        Assert.Equal(original, InstallEntrypointPreservation.Preserve(original, null, []));
    }
}
