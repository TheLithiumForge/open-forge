using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Models.Result;

namespace OpenForge.Cli.Core.Presentation.Stripping.Shared.Selection;

// The plain-docs Interface contract's Results and Errors sections define these wire names for uninstall and export.
internal static class StripWireVocabulary
{
    internal static string RewritePartName(StripRewritePart part)
        => part switch
        {
            StripRewritePart.Metadata => "metadata",
            StripRewritePart.Frontmatter => "frontmatter",
            StripRewritePart.Entrypoints => "entrypoints",
            StripRewritePart.Links => "links",
            StripRewritePart.Relink => "relink",
            StripRewritePart.ManagedSection => "managed-section",
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, "The strip rewrite part is not defined."),
        };

    internal static string ActionName(StripPlanAction action)
        => action switch
        {
            StripPlanAction.Delete => "delete",
            StripPlanAction.Rewrite => "rewrite",
            StripPlanAction.Move => "move",
            StripPlanAction.DeleteDirectory => "delete-directory",
            _ => throw new ArgumentOutOfRangeException(nameof(action), action, "The strip plan action is not defined."),
        };

    internal static string ReasonName(StripPlanReason reason)
        => reason switch
        {
            StripPlanReason.Framework => "framework",
            StripPlanReason.Extension => "extension",
            StripPlanReason.RootHost => "root-host",
            StripPlanReason.Scaffold => "scaffold",
            StripPlanReason.State => "state",
            StripPlanReason.Strip => "strip",
            StripPlanReason.Flatten => "flatten",
            StripPlanReason.EmptyFolder => "empty-folder",
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "The strip plan reason is not defined."),
        };

    internal static string KeptReasonName(StripKeptReason reason)
        => reason switch
        {
            StripKeptReason.Differs => "differs",
            StripKeptReason.OwnEntries => "own-entries",
            StripKeptReason.NotCompared => "not-compared",
            StripKeptReason.UnclearSection => "unclear-section",
            StripKeptReason.Unconfirmed => "unconfirmed",
            StripKeptReason.Unreadable => "unreadable",
            StripKeptReason.NotDeleted => "not-deleted",
            StripKeptReason.RecoveryData => "recovery-data",
            StripKeptReason.Link => "link",
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "The strip kept reason is not defined."),
        };

    internal static string FindingCode(string command, StripFindingCode code)
        => $"{command}.{FindingSuffix(code)}";

    internal static string FindingSuffix(StripFindingCode code)
        => code switch
        {
            StripFindingCode.InvalidInput => "invalid-input",
            StripFindingCode.WorkspaceUnavailable => "workspace-unavailable",
            StripFindingCode.DocumentUnsupported => "document-unsupported",
            StripFindingCode.FrontmatterKept => "frontmatter-kept",
            StripFindingCode.EntrypointKept => "entrypoint-kept",
            StripFindingCode.LinksWithoutTarget => "links-without-target",
            StripFindingCode.CommentsOutdated => "comments-outdated",
            StripFindingCode.TagsKept => "tags-kept",
            StripFindingCode.FlattenCollision => "flatten-collision",
            StripFindingCode.LinkedFileSkipped => "linked-file-skipped",
            StripFindingCode.NestedRepositorySkipped => "nested-repository-skipped",
            StripFindingCode.IgnoredKept => "ignored-kept",
            StripFindingCode.IncludedLines => "included-lines",
            StripFindingCode.LastDescriptions => "last-descriptions",
            StripFindingCode.TargetChanged => "target-changed",
            StripFindingCode.TargetChangedDuringApply => "target-changed-during-apply",
            StripFindingCode.WorkspaceLockUnavailable => "workspace-lock-unavailable",
            StripFindingCode.ConfirmationRequired => "confirmation-required",
            StripFindingCode.PermissionDeclined => "permission-declined",
            StripFindingCode.RecoveryUnavailable => "recovery-unavailable",
            StripFindingCode.WriteFailed => "write-failed",
            StripFindingCode.RecoveryArtifactRetained => "recovery-artifact-retained",
            StripFindingCode.Interrupted => "interrupted",
            StripFindingCode.OwnershipUnavailable => "ownership-unavailable",
            StripFindingCode.RecordMissing => "record-missing",
            StripFindingCode.LibraryAttached => "library-attached",
            StripFindingCode.TargetUnavailable => "target-unavailable",
            StripFindingCode.EditedKept => "edited-kept",
            StripFindingCode.FolderKept => "folder-kept",
            StripFindingCode.RuntimeRetained => "runtime-retained",
            StripFindingCode.IgnoreRulesKept => "ignore-rules-kept",
            StripFindingCode.ToolLinesKept => "tool-lines-kept",
            _ => throw new ArgumentOutOfRangeException(nameof(code), code, "The strip finding code is not defined."),
        };
}
