namespace OpenForge.Cli.OutputText.Strip;

// Wording the plain-docs plan shares between uninstall and export.
internal static class StripText
{
    internal static string HelpParts() => "metadata removes Open Forge frontmatter keys and keeps other keys, comments and the body. Leave it out if your documentation site uses description or tags. frontmatter removes the whole block only if it contains a YAML mapping. It wins over metadata. A SKILL.md keeps its Skill keys under both. entrypoints removes the entrypoints Open Forge generated. One you edited stays. A README or index.md of yours stays too, and only Open Forge's list in it goes. links turns links to documents into their text and takes comment links out of their comments. The words in a comment stay. External links, images, links to other files and code stay. Source code is never changed. A part leaves what it can't edit safely and reports it.";
    internal static string HelpFlatten() => "Use it on a category, subcategory or custom route. SKILL.md files stay where they are, and so do entrypoints that are not deleted. Kept links follow the documents that moved. A link to a file that is gone stays, and the result counts such links. It also names code files with a comment that leads to a moved or removed document. A name two files would share stops the run before any write.";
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
        "tags-kept" => "Tags stay",
        "flatten-collision" => "Flattened names collide",
        "linked-file-skipped" => "Link left unchanged",
        "nested-repository-skipped" => "Repository left alone",
        "ignored-kept" => "Ignored documents stay in place",
        "included-lines" => "Lines for included documents",
        "last-descriptions" => "Last copy of some descriptions",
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
        "ignore-rules-kept" => "Git-ignore rules stay",
        "tool-lines-kept" => "Lines for a tool stay",
        _ => "Plan finding",
    };
    // Below the reason a run stopped, the plan must not read as if it was carried out.
    internal static string PlannedHeading(bool started) => started ? "Planned changes, some of them done:" : "Planned changes:";
    internal static string KeptHeading() => "Kept:";
    internal static string KeptDiffers() => "Where it differs, you edited it or another version installed it.";
    internal static string KeptRemove() => "To remove a kept file anyway, name it with --remove-edited.";
    internal static string KeptLeaveOut() => "To leave a kept file out of the copy, name it with --remove-edited.";
    internal static string KeptRemoveList() => "To remove a kept list anyway, name its file with --remove-edited. The rest of the file stays.";
    internal static string KeptLeaveOutList() => "To leave a kept list out of the copy, name its file with --remove-edited. The rest of the file stays.";
    internal static string KeptAfterUninstall() => "Open Forge no longer tracks the files it kept. Delete the ones you don't need by hand.";
    internal static string KeptList(string path) => $"Delete the list in {path} by hand if you don't need it.";
    internal static string KeptSection(string host) => $"Remove the Open Forge section in {host} by hand.";
    internal static string KeptRecovery(string folder) => $"When you no longer need the recovery data, run open-forge cleanup and delete {folder} by hand.";
    internal static string KeptFolder() => "Close the terminal or program that has the folder open, then delete it by hand.";
    internal static string CollisionsHeading() => "Collisions:";
    internal static string LinkedHeading() => "Skipped links:";
    internal static string NoFilesChanged() => "No files were changed.";
    internal static string OwnFilesHeading(bool export) => export ? "Your own files are in the copy:" : "Your own files stay:";
    internal static string OwnFilesLine(bool export, string folders) => $"{OwnFilesHeading(export)} {folders}  (--detail standard lists them)";
    internal static string OwnFolder(int files, string folder) => $"{files} under {folder}";
    internal static string OwnFileLine(string path) => $"  {path}";

    internal static string IncludedHeading(bool export, bool done, string loader)
        => export ? $"The copy leaves out {loader} with these lines for what you included:"
            : $"These lines for what you included {(done ? "went" : "go")} with {loader}. Copy the ones you want to keep:";
    internal static string IncludedLine(string line) => $"  {line}";
    internal static string MoreIncludedLines(int count) => $"  and {count} more  (--detail standard lists them)";

    // A folder is deleted like a file. In a copy nothing is deleted, the file is only left out.
    internal static string ActionLabel(string action, bool export)
        => action switch
        {
            "delete" or "delete-directory" => export ? "leave out" : "delete",
            _ => action,
        };
    internal static string ExpectedLine(bool export, int files, int folders)
    {
        var installed = files == 1 ? "1 unchanged file Open Forge installed" : $"{files} unchanged files Open Forge installed";
        var emptied = folders == 1 ? "1 folder left empty" : $"{folders} folders left empty";
        var counted = (files, folders) switch
        {
            (0, _) => emptied,
            (_, 0) => installed,
            _ => $"{installed} and {emptied}",
        };
        return $"  {ActionLabel("delete", export),-9} {counted}  (--detail standard lists them)";
    }

    internal static string BecauseInstalled() => "Open Forge installed it";
    internal static string BecauseExtension() => "an Extension installed it";
    internal static string BecauseGenerated() => "Open Forge generated it";
    internal static string BecauseHostIsEmpty() => "nothing else was in it";
    internal static string BecauseFolderIsEmpty() => "left empty";
    internal static string BecauseState(string path) => path switch
    {
        ".agents/open-forge.json" => "Open Forge's settings",
        ".agents/open-forge.lock.json" => "Open Forge's record of what it installed",
        _ => "Open Forge's runtime data",
    };
    internal static string BecauseNamed() => "named with --remove-edited";
    internal static string PartMetadata() => "metadata removed";
    internal static string PartFrontmatter() => "frontmatter removed";
    internal static string PartLinks() => "links turned into text";
    internal static string PartRelink() => "links updated";
    internal static string PartManagedSection() => "only Open Forge's section goes, your text stays";
    internal static string PartList() => "only the Entries section goes, the rest stays";
    internal static string PlanLine(string action, string path, string? to, string? because)
    {
        var target = to is null ? string.Empty : $" -> {to}";
        var reason = because is null ? string.Empty : $"  ({because})";
        return $"  {action,-9} {path}{target}{reason}";
    }

    internal static string HashLine(string? before, string? after)
        => $"      before {before ?? "-"}  after {after ?? "-"}";
    internal static string KeptLine(string path, string because, bool list) => $"  {(list ? "the list in " : string.Empty)}{path} because {because}";
    internal static string CollisionLine(string path, string sources) => $"  {path} <- {sources}";
}
