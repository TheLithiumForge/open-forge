namespace OpenForge.Cli.OutputText.Strip;

// Wording the plain-docs plan shares between uninstall and export.
internal static class StripText
{
    internal static string HelpParts() => "metadata removes Open Forge frontmatter keys and keeps other keys, comments and the body. frontmatter removes the whole block only if it contains a YAML mapping. It wins over metadata. A SKILL.md keeps its Skill keys under both. entrypoints removes the entrypoints Open Forge generated. A name like index.md alone isn't enough, and one you edited stays. links turns links to documents into their text and removes @open-forge and @rune comment links. Other text in the same comment stays. External links, images, links to other files and code stay. Source code is never read. A part leaves what it can't edit safely and reports it.";
    internal static string HelpFlatten() => "Use it on a category, subcategory or custom route. SKILL.md files stay where they are, and so do entrypoints that are not deleted. Kept links follow the documents that moved. A link to a file that is gone stays, and the result counts such links. A name two files would share stops the run before any write.";
    internal static string LabelFilesDeleted(decimal count) => count == 1 ? "file deleted" : "files deleted";
    internal static string LabelFilesRewritten(decimal count) => count == 1 ? "file rewritten" : "files rewritten";
    internal static string LabelFilesMoved(decimal count) => count == 1 ? "file moved" : "files moved";
    internal static string LabelFoldersDeleted(decimal count) => count == 1 ? "folder deleted" : "folders deleted";
    internal static string LabelKept() => "kept";
    internal static string LabelFilesLeftOut(decimal count) => count == 1 ? "file left out" : "files left out";
    internal static string LabelFilesCopied(decimal count) => count == 1 ? "file copied" : "files copied";
    internal static string Failure(string cause) => cause;
    internal static string FindingTitle(string code) => code switch
    {
        "invalid-input" => "Input is invalid",
        "workspace-unavailable" => "Workspace cannot be read",
        "document-unsupported" => "Part of a document kept",
        "frontmatter-kept" => "Opening text kept",
        "entrypoint-kept" => "Entrypoint kept",
        "links-without-target" => "Links without a target",
        "flatten-collision" => "Flattened names collide",
        "linked-file-skipped" => "Link left unchanged",
        "nested-repository-skipped" => "Repository left out",
        "target-changed" => "File changed after the preview",
        "target-changed-during-apply" => "File changed while writing",
        "confirmation-required" => "Confirmation is required",
        "permission-declined" => "Plan was not confirmed",
        "recovery-unavailable" => "Recovery data is unavailable",
        "write-failed" => "A planned change failed",
        "recovery-artifact-retained" => "Recovery bundle was kept",
        "interrupted" => "Run was cancelled",
        "ownership-unavailable" => "Installation record cannot be read",
        "record-missing" => "Installation record is missing",
        "library-attached" => "A Library is attached",
        "target-unavailable" => "File that cannot be compared stays",
        "edited-kept" => "File that differs stays",
        "folder-kept" => "Folder stays",
        "runtime-retained" => "Runtime folder stays",
        _ => "Plan finding",
    };
    // Below the reason a run stopped, the plan must not read as if it was carried out.
    internal static string PlannedHeading(bool started) => started ? "Planned changes, some of them done:" : "Planned changes:";
    internal static string KeptHeading() => "Kept:";
    internal static string KeptDiffers() => "Where it differs, you edited it or another version installed it.";
    internal static string KeptRemove() => "To remove a kept file anyway, name it with --remove-edited.";
    internal static string KeptLeaveOut() => "To leave a kept file out of the copy, name it with --remove-edited.";
    internal static string KeptAfterUninstall() => "Open Forge no longer tracks the files it kept. Delete the ones you don't need by hand.";
    internal static string KeptSection(string host) => $"Remove the Open Forge section in {host} by hand.";
    internal static string KeptRecovery(string folder) => $"When you no longer need the recovery data, run open-forge cleanup and delete {folder} by hand.";
    internal static string KeptFolder() => "Close the terminal or program that has the folder open, then delete it by hand.";
    internal static string CollisionsHeading() => "Collisions:";
    internal static string LinkedHeading() => "Skipped links:";
    internal static string NoFilesChanged() => "No files were changed.";
    // In a copy nothing is deleted. The file is only left out.
    internal static string ActionLabel(string action, bool export) => export && action == "delete" ? "leave out" : action;
    internal static string ExpectedLine(bool export, int files, int folders)
    {
        var installed = files == 1 ? "1 unchanged file Open Forge installed" : $"{files} unchanged files Open Forge installed";
        var emptied = folders == 1 ? " and 1 folder left empty" : $" and {folders} folders left empty";
        return $"  {ActionLabel("delete", export),-16} {installed}{(folders == 0 ? string.Empty : emptied)}  (--detail standard lists them)";
    }

    internal static string PlanLine(string action, string path, string? to, string detail)
        => to is null ? $"  {action,-16} {path}  ({detail})" : $"  {action,-16} {path} -> {to}  ({detail})";
    internal static string HashLine(string? before, string? after)
        => $"      before {before ?? "-"}  after {after ?? "-"}";
    internal static string KeptLine(string path, string because) => $"  {path} because {because}";
    internal static string CollisionLine(string path, string sources) => $"  {path} <- {sources}";
}
