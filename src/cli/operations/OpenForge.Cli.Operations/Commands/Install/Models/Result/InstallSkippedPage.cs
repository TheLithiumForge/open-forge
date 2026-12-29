namespace OpenForge.Cli.Core.Commands.Install.Models.Result;

/// <summary>A page in a chosen category that Install leaves as it is, with the reason why.</summary>
internal sealed record InstallSkippedPage(string Path, string Cause);
