using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Shared.Models.Mutation;
using OpenForge.Cli.Core.Commands.Library;
using OpenForge.Cli.Core.Commands.Library.Detach;
using OpenForge.Cli.Core.Commands.Shared;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Request;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;
using OpenForge.Cli.Core.Framework.Ownership.Models.Observation;
using OpenForge.Cli.Core.Framework.Workspace.Models;
using OpenForge.Cli.Core.Shell.Definitions;
using OpenForge.Cli.Core.Shell.Definitions.Shared.Commands;
using OpenForge.Cli.Core.Shell.Pipeline.Models.Operation;

namespace OpenForge.Cli.Core.Commands.Stripping;

internal static class StripResultFactory
{
    internal static StripResult Invalid(StripCommandKind kind, CliWorkspace? workspace, string cause)
        => new()
        {
            Kind = kind,
            Status = CliSemanticStatus.Invalid,
            Workspace = workspace,
            Findings = [Error(StripFindingCode.InvalidInput, cause)],
            Next = new CliNextAction(Help(kind), "Correct the named input and retry."),
        };

    internal static StripResult Stop(StripRequest request, CliSemanticStatus status, StripFinding finding)
        => Stop(request, status, [finding], []);

    internal static StripResult Stop(StripRequest request, CliSemanticStatus status, ImmutableArray<StripFinding> findings, ImmutableArray<StripCollision> collisions)
        => new()
        {
            Kind = request.Command,
            Status = status,
            Workspace = request.Workspace,
            DryRun = request.DryRun,
            Parts = request.Parts,
            Flatten = request.Flatten,
            Collisions = collisions,
            Findings = findings,
            Next = NextFor(request, findings[0]),
        };

    internal static StripResult Preview(StripPlan plan)
        => new()
        {
            Kind = plan.Request.Command,
            Status = CliSemanticStatus.Complete,
            Workspace = plan.Request.Workspace,
            DryRun = plan.Request.DryRun,
            Parts = plan.Request.Parts,
            Flatten = plan.Request.Flatten,
            Plan = plan.Entries,
            Kept = plan.Kept,
            OwnFiles = plan.OwnFiles,
            Findings = plan.Findings,
            Recorded = plan.LayoutRead.Ownership.State != WorkspaceOwnershipReadState.Absent,
            Verified = !plan.Request.DryRun && plan.IsNoOp,
            Next = plan.Request.DryRun && !plan.IsNoOp
                ? new CliNextAction(RetryCommand(plan.Request, automatic: plan.Request.Automatic, dryRun: false), "Apply this plan.") { AppliesRequest = true }
                : null,
        };

    internal static StripResult Refuse(StripPlan plan, CliSemanticStatus status, StripFinding finding)
        => Preview(plan) with
        {
            Status = status,
            Findings = [finding, .. plan.Findings],
            Verified = false,
            Next = NextFor(plan.Request, finding),
        };

    internal static StripFinding Error(StripFindingCode code, string message, string? path = null, WorkspaceLockFailureInfo? lockFailure = null)
        => new() { Code = code, Severity = StripFindingSeverity.Error, Message = message, Path = path, LockFailure = lockFailure };

    internal static StripFinding Warning(StripFindingCode code, string message, string? path = null)
        => new() { Code = code, Severity = StripFindingSeverity.Warning, Message = message, Path = path };

    internal static StripFinding Info(StripFindingCode code, string message, string? path = null)
        => new() { Code = code, Severity = StripFindingSeverity.Info, Message = message, Path = path };

    internal static StripFinding SkippedLink(StripCommandKind command, string path)
        => Info(StripFindingCode.LinkedFileSkipped, command == StripCommandKind.Export
            ? $"'{path}' is a link and was left out of the copy."
            : $"'{path}' is a link. It stays, with everything behind it.", path);

    // A submodule counts too. Its files belong to that repository's history.
    internal static StripFinding SkippedRepository(StripCommandKind command, string path)
        => Info(StripFindingCode.NestedRepositorySkipped, command == StripCommandKind.Export
            ? $"'{path}' is a Git repository of its own and was left out of the copy."
            : $"'{path}' is a Git repository of its own. It stays as it is.", path);

    // One line for all of them, because a folder of private notes can hold many.
    internal static StripFinding HiddenKept(IReadOnlyList<string> documents)
    {
        var one = documents.Count == 1;
        return Info(StripFindingCode.IgnoredKept,
            $"{documents.Count} {(one ? "document stays in its folder, because Git ignores it there. Moving it" : "documents stay in their folders, because Git ignores them there. Moving them")} could show {(one ? "it" : "them")} to Git: "
                + $"{NameFirst([.. documents.Select(document => $"'{document}'")], others => $"{others} more")}.",
            documents[0]);
    }

    // The words, tags and conditions in these lines can be the user's own, from route include or by hand, so the loader never
    // takes them along without showing them.
    internal static StripFinding IncludedLines(StripCommandKind command, string loader, ImmutableArray<StripIncludedLine> lines)
        => Info(StripFindingCode.IncludedLines,
            $"'{loader}' {(command == StripCommandKind.Export ? "is left out" : "goes")} together with {(lines.Length == 1 ? "1 line" : $"{lines.Length} lines")} for what you included.",
            loader) with
        { IncludedLines = lines };

    // Index copies the words of a line into a page without a description, and uninstall can't tell afterwards which was first.
    internal static StripFinding LastDescriptions(IReadOnlyList<string> lists)
        => Info(StripFindingCode.LastDescriptions,
            $"Some descriptions are only in the {(lists.Count == 1 ? "list" : "lists")} of {NameFirst([.. lists.Select(list => $"'{list}'")], others => $"{others} more")} and in the metadata of the pages. "
                + $"Both go. Copy the {(lists.Count == 1 ? "list" : "lists")} first if you want to keep them.",
            lists[0]);

    internal static StripFinding Kept(StripFindingCode code, StripKeptFile kept)
        => Info(code, $"Kept {(kept.IsOwnFile ? "the list in " : string.Empty)}'{kept.Path}' because {kept.Because}.", kept.Path);

    // The one wording for why an item stays. The finding and the report's Kept list both use it.
    internal static string KeptBecause(StripKeptFile kept)
        => kept.Reason switch
        {
            StripKeptReason.Differs => kept.Source == StripPlanReason.RootHost
                ? "its Open Forge section differs from what this version installs"
                : "it differs from what this version installs",
            StripKeptReason.OwnEntries => "it has a line under Entries that Open Forge wouldn't write",
            StripKeptReason.NotCompared => kept.Extension is { } extension
                ? $"the source of the Extension '{extension}' is missing or no longer has it"
                : "this version of Open Forge no longer ships it",
            StripKeptReason.UnclearSection => "its Open Forge section has no clear start and end",
            StripKeptReason.Unconfirmed => "Open Forge can't confirm it wrote the file",
            StripKeptReason.Unreadable => "it can't be read as a text file",
            StripKeptReason.NotDeleted => "it couldn't be deleted",
            StripKeptReason.RecoveryData => "it holds recovery data",
            StripKeptReason.Link => "it is a link or holds one",
            _ => throw new ArgumentOutOfRangeException(nameof(kept), kept.Reason, "The strip kept reason is not defined."),
        };

    // The settings and the ownership lock together are the installation record.
    internal static StripFinding Unreadable(string path, string? cause)
        => Error(StripFindingCode.OwnershipUnavailable,
            $"'{path}' can't be read, so Open Forge can't tell what it installed. Restore the file, for example from Git, and run the command again. {cause}".TrimEnd(), path);

    // Uninstall can leave a document it can't read alone. A copy without it would be incomplete, so export stops.
    internal static StripFinding Unread(StripCommandKind command, string path, bool readable)
    {
        if (readable)
        {
            return Info(StripFindingCode.DocumentUnsupported, $"Kept '{path}' as it is because it isn't UTF-8 text.", path);
        }

        return command == StripCommandKind.Export
            ? Error(StripFindingCode.WorkspaceUnavailable, $"'{path}' can't be read, so the copy would miss it. Close the program that has it open and run the command again.", path)
            : Info(StripFindingCode.DocumentUnsupported, $"Kept '{path}' as it is because it can't be read.", path);
    }

    // One line for all of them, with the documents that hold them.
    internal static StripFinding LinksWithoutTarget(StripCommandKind command, IReadOnlyList<(string Path, int Links)> documents)
    {
        var total = documents.Sum(document => document.Links);
        return Info(StripFindingCode.LinksWithoutTarget,
            $"{total} {(total == 1 ? "link leads" : "links lead")} to a file or folder that {(command == StripCommandKind.Export ? "the copy leaves out" : "uninstall removes")}: "
                + $"{NameFirst([.. documents.Select(document => $"{document.Links} in '{document.Path}'")], others => $"more in {others} other {(others == 1 ? "document" : "documents")}")}.",
            documents[0].Path);
    }

    internal static StripFinding CommentsOutdated(StripCommandKind command, IReadOnlyList<(string Path, int Links)> files)
    {
        var total = files.Sum(file => file.Links);
        return Info(StripFindingCode.CommentsOutdated,
            $"{total} {(total == 1 ? "comment in code leads" : "comments in code lead")} to a document that {(command == StripCommandKind.Export ? "the copy moves or leaves out" : "uninstall moves or removes")}: "
                + $"{NameFirst([.. files.Select(file => $"{file.Links} in '{file.Path}'")], others => $"more in {others} other {(others == 1 ? "file" : "files")}")}.",
            files[0].Path);
    }

    // One line for the whole run, because a documentation site can use such tags on every page.
    internal static StripFinding TagsKept(IReadOnlyList<string> documents)
        => Info(StripFindingCode.TagsKept,
            $"Kept the tags of {documents.Count} {(documents.Count == 1 ? "page" : "pages")} because Open Forge can't have written them: "
                + $"{NameFirst([.. documents.Select(document => $"'{document}'")], others => $"{others} more")}.",
            documents[0]);

    private static string NameFirst(IReadOnlyCollection<string> items, Func<int, string> others)
    {
        const int Named = 5;
        var named = string.Join(", ", items.Take(Named));
        return items.Count > Named ? $"{named} and {others(items.Count - Named)}" : named;
    }

    internal static string RetryCommand(StripRequest request, bool automatic, bool dryRun)
    {
        var arguments = new List<string> { StrippingDefinitions.CommandIdentity(request.Command) };
        if (request.Destination is { } destination) arguments.Add(destination);
        foreach (var part in request.Parts.Select(StrippingDefinitions.PartName))
        {
            CliRetryCommand.Add(arguments, StrippingDefinitions.StripOption, part);
        }

        CliRetryCommand.Add(arguments, StrippingDefinitions.FlattenOption, request.Flatten);
        foreach (var path in request.RemoveEdited) CliRetryCommand.Add(arguments, StrippingDefinitions.RemoveEditedOption, path);
        if (request.Workspace.SelectedBy == CliWorkspaceSelectionMethod.ExplicitWorkspace)
            CliRetryCommand.Add(arguments, CliSyntaxDefinitions.Workspace.Name, request.Workspace.LexicalRoot);
        if (automatic) arguments.Add(StrippingDefinitions.AutomaticOption);
        if (dryRun) arguments.Add(StrippingDefinitions.DryRunOption);
        CliRetryCommand.AddPresentation(arguments, request.RetryOptions);
        return CliRetryCommand.Build(arguments);
    }

    private static string Help(StripCommandKind kind)
        => $"{CliSyntaxDefinitions.ExecutableName} {StrippingDefinitions.CommandIdentity(kind)} {CliSyntaxDefinitions.Help.Name}";

    internal static CliNextAction? NextFor(StripRequest request, StripFinding finding)
        => finding.Code switch
        {
            StripFindingCode.ConfirmationRequired => new CliNextAction(RetryCommand(request, automatic: true, dryRun: false), "Apply the reviewed plan without a prompt.") { AppliesRequest = true },
            // A run that stopped part way still has its installation record, so the same command finishes the rest.
            StripFindingCode.TargetChanged or StripFindingCode.Interrupted or StripFindingCode.WriteFailed or StripFindingCode.TargetChangedDuringApply
                => new CliNextAction(RetryCommand(request, automatic: request.Automatic, dryRun: request.DryRun), "Run the same command again."),
            StripFindingCode.RecoveryArtifactRetained
                => new CliNextAction(CommandLines.Cleanup, "Review the retained recovery data."),
            StripFindingCode.LibraryAttached when finding.Identifier is { } library
                => new CliNextAction(LibraryDetach(library), "Detach the Library, then run uninstall again."),
            StripFindingCode.InvalidInput => new CliNextAction(Help(request.Command), "Correct the named input and retry."),
            _ => null,
        };

    internal static string LibraryDetach(string library)
        => CliRetryCommand.Build([LibraryDefinitions.Group.Name, LibraryDetachDefinitions.Command.Name, library]);

    // The shared invalid-input family: Cannot <command>: <the exact input problem>.
    internal static string Cannot(StripCommandKind kind, string problem)
        => $"Cannot {StrippingDefinitions.CommandIdentity(kind)}: {problem}";
}
