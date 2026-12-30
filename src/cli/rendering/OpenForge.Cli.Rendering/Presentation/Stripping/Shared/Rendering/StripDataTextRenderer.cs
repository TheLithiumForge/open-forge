using System.Text;
using OpenForge.Cli.Core.Presentation.Shared.Selection.Models;
using OpenForge.Cli.Core.Presentation.Stripping.Models;
using OpenForge.Cli.Core.Presentation.Shared.Text;
using OpenForge.Cli.Core.Presentation.Shared.Text.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.OutputText.Strip;

namespace OpenForge.Cli.Core.Presentation.Stripping.Shared.Rendering;

internal static class StripDataTextRenderer
{
    private const string DryRunMode = "dry-run";
    private const string DeleteDirectoryAction = "delete-directory";
    private const int IncludedLineLimit = 5;

    internal static CliTextDocument Render(StripData data, CliSelection selection, CliTextStyle style)
    {
        var text = new StringBuilder();
        var export = data.Destination is not null;
        if (data.PlanHeading is { } heading)
        {
            text.AppendLine(heading);
        }

        // The default detail counts the untouched files Open Forge installed, so what the user has to look at stands out.
        var listed = selection.Detail == CliDetail.Minimal ? data.Plan.Where(entry => !entry.IsExpected).ToArray() : data.Plan;
        if (listed.Count < data.Plan.Count)
        {
            var folders = data.Plan.Count(entry => entry is { IsExpected: true, Action: DeleteDirectoryAction });
            text.AppendLine(StripText.ExpectedLine(export, data.Plan.Count - listed.Count - folders, folders));
        }

        foreach (var entry in listed)
        {
            text.AppendLine(StripText.PlanLine(StripText.ActionLabel(entry.Action, export), CliText.Escape(entry.Path), entry.To is null ? null : CliText.Escape(entry.To), entry.Because));
            if (selection.Detail >= CliDetail.Full && (entry.Before is not null || entry.After is not null))
            {
                text.AppendLine(StripText.HashLine(entry.Before, entry.After));
            }
        }

        // Without this line a short Kept list would read as if everything else goes.
        if (data.OwnFiles > 0 && selection.Detail == CliDetail.Minimal)
        {
            text.AppendLine(StripText.OwnFilesLine(export, string.Join(", ", data.OwnFolders.Select(folder => StripText.OwnFolder(folder.Paths.Count, CliText.Escape(folder.Folder))))));
        }
        else if (data.OwnFiles > 0)
        {
            text.AppendLine(StripText.OwnFilesHeading(export));
            foreach (var path in data.OwnFolders.SelectMany(folder => folder.Paths))
            {
                text.AppendLine(StripText.OwnFileLine(CliText.Escape(path)));
            }
        }

        if (data.Kept.Count > 0)
        {
            text.AppendLine(StripText.KeptHeading());
            foreach (var kept in data.Kept)
            {
                text.AppendLine(StripText.KeptLine(CliText.Escape(kept.Path), CliText.Escape(kept.Because), kept.IsOwnFile));
            }
        }

        foreach (var line in data.KeptHints.Concat(data.Notices))
        {
            text.AppendLine(CliText.Escape(line));
        }

        if (data is { IncludedLines: { } included, IncludedIn: { } loader })
        {
            // Once uninstall is done, the loader is gone. This is the last place that shows its lines, so none is left out.
            var done = !export && data.Mode != DryRunMode && data.PlanHeading is null;
            var shown = selection.Detail == CliDetail.Minimal && !done ? [.. included.Take(IncludedLineLimit)] : included;
            text.AppendLine(StripText.IncludedHeading(export, done, CliText.Escape(loader)));
            foreach (var line in shown)
            {
                text.AppendLine(StripText.IncludedLine(CliText.Escape(line.Line)));
            }

            if (shown.Count < included.Count)
            {
                text.AppendLine(StripText.MoreIncludedLines(included.Count - shown.Count));
            }
        }

        if (data.Collisions.Count > 0)
        {
            text.AppendLine(StripText.CollisionsHeading());
            foreach (var collision in data.Collisions)
            {
                text.AppendLine(StripText.CollisionLine(CliText.Escape(collision.Path), string.Join(", ", collision.Sources.Select(CliText.Escape))));
            }
        }

        if (data.Mode == DryRunMode && data.Plan.Count > 0)
        {
            text.AppendLine(StripText.NoFilesChanged());
        }

        return text.Length == 0 ? new CliTextDocument([]) : new CliTextDocument([new CliTextSpan(text.ToString().Replace("\r\n", "\n", StringComparison.Ordinal))]);
    }
}
