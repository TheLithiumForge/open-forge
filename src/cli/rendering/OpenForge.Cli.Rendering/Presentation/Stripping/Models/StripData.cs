using System.Text.Json.Serialization;

namespace OpenForge.Cli.Core.Presentation.Stripping.Models;

// The plain-docs Interface contract's Results section defines these fields for uninstall and export.
internal sealed record StripData
{
    public required string Mode { get; init; }

    public required IReadOnlyList<string> Strip { get; init; }

    public string? Flatten { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Destination { get; init; }

    public required IReadOnlyList<StripDataPlanEntry> Plan { get; init; }

    // Text only: the heading over a plan that was not carried out completely.
    [JsonIgnore]
    public string? PlanHeading { get; init; }

    public required IReadOnlyList<StripDataKept> Kept { get; init; }

    // Text only: what the user can do about the kept items, and what the plan skipped.
    [JsonIgnore]
    public IReadOnlyList<string> KeptHints { get; init; } = [];

    [JsonIgnore]
    public IReadOnlyList<string> Notices { get; init; } = [];

    // The user's lines that go with the loader, for documents and folders they included.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<StripDataIncludedLine>? IncludedLines { get; init; }

    // Text only: the file these lines are in.
    [JsonIgnore]
    public string? IncludedIn { get; init; }

    public required int OwnFiles { get; init; }

    // Text only: the folders with the user's own files and the paths in them.
    [JsonIgnore]
    public IReadOnlyList<StripDataOwnFiles> OwnFolders { get; init; } = [];

    public required IReadOnlyList<StripDataCollision> Collisions { get; init; }

    public required bool Verified { get; init; }
}

internal sealed record StripDataPlanEntry
{
    public required string Action { get; init; }

    public required string Path { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? To { get; init; }

    public required string Reason { get; init; }

    public required IReadOnlyList<string> Parts { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Before { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? After { get; init; }

    public required string Outcome { get; init; }

    // Text only: why the change is in the plan, in plain words.
    [JsonIgnore]
    public string? Because { get; init; }

    // Text only: an untouched file Open Forge installed, or a folder left empty. The default detail counts these.
    [JsonIgnore]
    public bool IsExpected { get; init; }
}

// Text only: why the item stays, and whether only the list in the user's own file is meant.
internal sealed record StripDataKept(string Path, string Reason, [property: JsonIgnore] string Because, [property: JsonIgnore] bool IsOwnFile);

internal sealed record StripDataIncludedLine(string Path, string Line);

internal sealed record StripDataOwnFiles(string Folder, IReadOnlyList<string> Paths);

internal sealed record StripDataCollision(string Path, IReadOnlyList<string> Sources);
