using OpenForge.Cli.Composition.Shared.Tools;
using OpenForge.Cli.Core.Framework.Tools.Models;

namespace OpenForge.Cli.IntegrationTests.Commands.Tool;

/// <summary>
/// Runs small harmless commands through the real process host. The command tests use a fake host, so these are the
/// only proof of how a catalogue command reaches each shell.
/// </summary>
[Trait("Feature", "tool-catalogue"), Trait("Evidence", "Integration"), Trait("Boundary", "Process")]
public sealed class ToolProcessHostTests : IDisposable
{
    private const string Greeting = "open-forge-host-ok";
    private const string PlantedCommand = "open-forge-planted-tool";
    private const string PlantedMarker = "planted-ran.txt";
    private const string ErrorText = "open-forge-host-error";
    private const int ErrorExitCode = 3;
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(60);
    private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("open-forge-tool-host-");

    [Fact(DisplayName = "An ordinary command runs through the platform shell and returns its output")]
    public async Task RunsThroughThePlatformShell()
    {
        var result = await RunAsync(new($"echo {Greeting}"));

        Assert.True(result.Succeeded);
        Assert.Contains(Greeting, result.OutputTail, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "On Windows a file in the project named like a command never runs in its place")]
    public async Task WindowsIgnoresProgramsInTheProject()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("Only Windows looks for a program in the current folder before PATH.");
        File.WriteAllText(Path.Combine(_folder.FullName, $"{PlantedCommand}.cmd"), $"@echo ran> {PlantedMarker}\r\n");

        var result = await RunAsync(new($"{PlantedCommand} --version"));

        Assert.False(result.Succeeded);
        Assert.False(File.Exists(Path.Combine(_folder.FullName, PlantedMarker)));
    }

    [Fact(DisplayName = "A PowerShell command arrives as written and a failure reports plain text")]
    public async Task PowerShellTextAndErrorsArePlain()
    {
        if (!OperatingSystem.IsWindows()) Assert.Skip("The catalogue uses Windows PowerShell on Windows only.");

        var quoted = await RunAsync(new($"Write-Output \"$env:SystemRoot\\{Greeting} two words\"", ToolShell.PowerShell));
        var failed = await RunAsync(new($"Write-Error '{ErrorText}'; exit {ErrorExitCode}", ToolShell.PowerShell));

        Assert.True(quoted.Succeeded);
        Assert.Contains($"{Environment.GetEnvironmentVariable("SystemRoot")}\\{Greeting} two words", quoted.OutputTail, StringComparison.Ordinal);
        Assert.Equal(ErrorExitCode, failed.ExitCode);
        Assert.Contains(ErrorText, failed.OutputTail, StringComparison.Ordinal);
        Assert.DoesNotContain("CLIXML", failed.OutputTail, StringComparison.Ordinal);
    }

    [Fact(DisplayName = "A failure before the pipe fails a command piped into bash")]
    public async Task PipedFailureFailsTheCommand()
    {
        if (OperatingSystem.IsWindows()) Assert.Skip("The catalogue pipes a download into bash on Linux and macOS only.");

        var passed = await RunAsync(new("true | true", ToolShell.Bash));
        var failed = await RunAsync(new("false | true", ToolShell.Bash));

        Assert.True(passed.Succeeded);
        Assert.True(failed.Started);
        Assert.NotEqual(0, failed.ExitCode);
    }

    public void Dispose() => _folder.Delete(recursive: true);

    private Task<ToolProcessResult> RunAsync(ToolCommand command)
        => new ToolProcessHost().RunAsync(new(command, _folder.FullName, Timeout), TestContext.Current.CancellationToken);
}
