using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace OpenForge.Cli.IntegrationTests.Architecture;

public sealed class OutputTextDependencyTests
{
    [Fact(DisplayName = "The output text uses nothing but the .NET base library"), Trait("Boundary", "Architecture"), Trait("Feature", "output-text"), Trait("Evidence", "IntegrationContract")]
    public void OutputTextHasOnlyBclDependencies()
    {
        var directory = Path.Combine(RepositoryRoot(), "src", "cli", "output-text", "OpenForge.Cli.OutputText");
        var project = XDocument.Load(Path.Combine(directory, "OpenForge.Cli.OutputText.csproj"));
        Assert.Empty(project.Descendants("ProjectReference"));
        Assert.Empty(project.Descendants("PackageReference"));
        Assert.Equal("true", Assert.Single(project.Descendants("IsAotCompatible")).Value);
        Assert.Equal("true", Assert.Single(project.Descendants("IsTrimmable")).Value);
        Assert.Equal("false", Assert.Single(project.Descendants("JsonSerializerIsReflectionEnabledByDefault")).Value);
        var sources = Directory.EnumerateFiles(directory, "*.cs", SearchOption.AllDirectories)
            .Where(path => !Path.GetRelativePath(directory, path).Split(Path.DirectorySeparatorChar).Any(segment => segment is "obj" or "bin"))
            .ToArray();
        Assert.NotEmpty(sources);
        Assert.All(sources, path => Assert.False(Regex.IsMatch(File.ReadAllText(path), @"\bOpenForge\.Cli\.(?!OutputText\b)"), path));
    }

    private static string RepositoryRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "OpenForge.Cli.slnx"))) directory = directory.Parent;
        Assert.NotNull(directory);
        return directory.FullName;
    }
}
