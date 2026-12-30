using System.Globalization;

namespace OpenForge.Cli.OutputText.Shared;

internal static class SharedText
{
    internal static string HelpDefaultValue(string value) => $"Default: {value}.";

    internal static string HelpHeadingArguments() => "Arguments";

    internal static string HelpHeadingOptions() => "Options";

    internal static string HelpHeadingCommands() => "Commands";
    internal static string HelpGlobalOptions()
        => "--workspace <path>, --format <text|json>, --detail <minimal|standard|full|debug>, --detail-filter <error|warning|info|all>, --help, and --version apply to this command.";

    internal static string HelpGlobalOptionsWithDetailSelection()
        => HelpGlobalOptions() + " --detail selects detail in text and JSON.";

    internal static string LabelCreated()
        => "created";

    internal static string LabelNotStarted()
        => "not started";

    internal static string MessageNoFilesWereChanged()
        => "No files were changed.";

    internal static string LabelInstalled()
        => "installed";

    internal static string LabelNone()
        => "none";

    internal static string LabelUnavailable()
        => "unavailable";

    internal static string LabelAfterReviewingTheBundle()
        => "after reviewing the bundle";

    internal static string HelpPermissions()
        => "--allow-path <path> records permission for a destination outside .agents. The command verifies the target before writing.";

    internal static string TitleEntriesSectionUpdated()
        => "Entries section updated";

    internal static string LabelFinalStateUnknown()
        => "final state unknown";

    internal static string LabelCurrent()
        => "current";

    internal static string MessageNoRecoveryBundleWasNeeded()
        => "No recovery bundle was needed.";

    internal static string MessageNoRecoveryBundleWasCreated()
        => "No recovery bundle was created.";

    internal static string MessageTheRecoveryBundleWasRemoved()
        => "The recovery bundle was removed.";

    internal static string MessageTheFinalStateOfTheRecoveryBundleIsUnknown()
        => "The final state of the recovery bundle is unknown.";

    internal static string TitleFrontmatterIsInvalid()
        => "Frontmatter is invalid";

    internal static string LabelFailed()
        => "failed";

    internal static string LabelTheInputIsInvalid()
        => "the input is invalid";

    internal static string MessageReviewAndRemoveTheReportedRecoveryBundle()
        => "Review and remove the reported recovery bundle.";

    internal static string MessageNoOwnershipRecordExistsSoLibrariesCannotBeListedFromIt()
        => "No ownership record exists, so Libraries cannot be listed from it.";

    internal static string LabelFixByHand()
        => "fix by hand";

    internal static string MessageTheWorkspaceLockCouldNotBeAcquiredNothingWasChanged()
        => "The workspace lock could not be acquired. Nothing was changed.";

    internal static string LabelTheFilesystemOperationFailed()
        => "the filesystem operation failed";

    internal static string LabelFilesystemAccessWasDenied()
        => "filesystem access was denied";

    internal static string MessageTheChangesWereAppliedButTheFinalStateOfTheRecoveryBundleIsUnknown()
        => "The changes were applied, but the final state of the recovery bundle is unknown.";

    internal static string MessageTheChangesWereAppliedButTheOwnershipRecordAgentsOpenForgeLockJsonCouldNotBeWritten()
        => "The changes were applied, but the ownership record .agents/open-forge.lock.json could not be written.";

    internal static string MessageAgentsOpenForgeLockJsonCouldNotBeReadCompletely()
        => ".agents/open-forge.lock.json could not be read completely.";

    internal static string MessageYouDeclinedTheDestinationsSoNothingWasChanged()
        => "You declined the destinations, so nothing was changed.";

    internal static string MessageAgentsOpenForgeJsonCouldNotBeRead()
        => ".agents/open-forge.json could not be read.";

    internal static string MessageAgentsOpenForgeJsonChangedAfterThePlanWasMadeNothingWasChanged()
        => ".agents/open-forge.json changed after the plan was made. Nothing was changed.";

    internal static string MessageTheGrantCouldNotBeSavedToAgentsOpenForgeJson()
        => "The grant could not be saved to .agents/open-forge.json.";

    internal static string MessageTheFrameworkBundledInThisCliCouldNotBeReadCompletely()
        => "The Framework bundled in this CLI could not be read completely.";

    internal static string MessageTheFrameworkBundledInThisCliIsInvalid()
        => "The Framework bundled in this CLI is invalid.";

    internal static string MessageTheFrameworkFilesThisCommandNeedsCouldNotBeReadCompletely()
        => "The Framework files this command needs could not be read completely.";

    internal static string MessageTheFrameworkFilesThisCommandNeedsCouldNotBeVerified()
        => "The Framework files this command needs could not be verified.";

    internal static string MessageInputEndedBeforeAChoiceWasMadeNothingWasChanged()
        => "Input ended before a choice was made. Nothing was changed.";

    internal static string LabelUpDownMoveEnterChooseEscCancel()
        => "up/down: move   enter: choose   esc: cancel";

    internal static string LabelSpaceToggleAAllNNoneUpDownMoveEnterContinueEscCancel()
        => "space: toggle   a: all   n: none   up/down: move   enter: continue   esc: cancel";

    internal static string HeadingChooseNumbersSeparatedBySpacesAllOrPressEnterToCancel()
        => "Choose numbers separated by spaces, \"all\", or press Enter to cancel:";

    internal static string MessageChooseAtLeastOnePackageOrPressEscToCancel()
        => "Choose at least one package, or press esc to cancel.";

    internal static string TitleAllowAlways()
        => "Allow always";

    internal static string LabelSaveThesePathsToAgentsOpenForgeJson()
        => "Save these paths in .agents/open-forge.json so later runs do not ask again. All Extensions and Libraries can use them.";

    internal static string TitleAllowOnce()
        => "Allow once";

    internal static string LabelThisRunOnly()
        => "Allow for this run only.";

    internal static string TitleCancel()
        => "Cancel";

    internal static string PermissionCancelDescription()
        => "Stop without changing anything.";

    internal static string HeadingAlwaysOnceCancel()
        => "Type always, once or cancel:";

    internal static string TitleFrameworkFiles()
        => "Framework files";

    internal static string TitleRecoveryData()
        => "Recovery data";

    internal static string LabelYouHadChangedIt()
        => "you had changed it";

    internal static string LabelItWasMissing()
        => "it was missing";

    internal static string LabelUnchangedLineEndingsDiffer()
        => "unchanged (line endings differ)";

    internal static string LabelUpdated()
        => "updated";

    internal static string TitleRemoved()
        => "Removed";

    internal static string LabelRemoved()
        => "removed";

    internal static string TitleInvalidInput()
        => "Invalid input";

    internal static string TitleWorkspaceIsUnavailable()
        => "Workspace is unavailable";

    internal static string TitleWorkspaceIsNotADirectory()
        => "Workspace is not a directory";

    internal static string TitleWorkspaceIsUnsafe()
        => "Workspace is unsafe";

    internal static string TitleRecoveryBundleIsDamaged()
        => "Recovery bundle is damaged";

    internal static string TitleWorkspaceLockIsUnavailable()
        => "Workspace lock is unavailable";

    internal static string LabelRecoveryBundles()
        => "recovery bundles";

    internal static string LabelTheOperationFailed()
        => "the operation failed";

    internal static string LabelSources()
        => "sources";

    internal static string TitleInvalidSource()
        => "Invalid source";

    internal static string TitleSourceIsAmbiguous()
        => "Source is ambiguous";

    internal static string TitleSourceIsUnsafe()
        => "Source is unsafe";

    internal static string TitleOverwriteIsAmbiguous()
        => "Overwrite is ambiguous";

    internal static string TitleStartupContextIsUnavailable()
        => "Startup context is unavailable";

    internal static string TitleSourceCouldNotBeRead()
        => "Source could not be read";

    internal static string TitleSourceEncodingIsInvalid()
        => "Source encoding is invalid";

    internal static string TitleLinkTargetIsMissing()
        => "Link target is missing";

    internal static string TitleLinkEncodingIsInvalid()
        => "Link encoding is invalid";

    internal static string TitleLinkTargetCouldNotBeRead()
        => "Link target could not be read";

    internal static string TitleSectionIsAmbiguous()
        => "Section is ambiguous";

    internal static string TitleContentPartIsUnavailable()
        => "Content part is unavailable";

    internal static string TitleSourceIdentityCollides()
        => "Source identity collides";

    internal static string TitleSectionIsMissing()
        => "Section is missing";

    internal static string LabelTheRequestedId()
        => "the requested ID";

    internal static string LabelNotFollowed()
        => "not followed";

    internal static string LabelTheSource()
        => "the source";

    internal static string LabelRoute()
        => "route";

    internal static string LabelErrors()
        => "errors";

    internal static string LabelWarnings()
        => "warnings";

    internal static string LabelInfos()
        => "infos";

    internal static string TitleWorkspace()
        => "Workspace";

    internal static string HelpHeadingLinks()
        => "Links";

    internal static string TitleExtensions()
        => "Extensions";

    internal static string TitleLibrarySourceFolderIsInvalid()
        => "Library source folder is invalid";

    internal static string TitleRecoveryBundleIsKept()
        => "Recovery bundle is kept";

    internal static string TitleEntriesSectionIsStale()
        => "Entries section is stale";

    internal static string TitleEntriesSectionIsMissing()
        => "Entries section is missing";

    internal static string TitleOverwriteHasNoBaseFile()
        => "Overwrite has no base file";

    internal static string TitleOwnershipRecordCannotBeRead()
        => "Ownership record cannot be read";

    internal static string MessageRestoreTheOwnershipRecord()
        => "Restore .agents/open-forge.lock.json from version control, or resolve its merge conflict.";

    internal static string TitleFileWasSkipped()
        => "File was skipped";

    internal static string TitleBrokenLink()
        => "Broken link";

    internal static string TitleLibraries()
        => "Libraries";

    internal static string LabelInstalledExtensions()
        => "installed Extensions";

    internal static string LabelFilenameMatch()
        => "filename match";

    internal static string LabelTitleMatch()
        => "title match";

    internal static string LabelContentMatch()
        => "content match";

    internal static string LabelNearbyRoute()
        => "nearby route";

    internal static string LabelError()
        => "error";

    internal static string LabelWarning()
        => "warning";

    internal static string LabelCanBeFixedAutomatically()
        => "can be fixed automatically";

    internal static string LabelNeedsAChoice()
        => "needs a choice";

    internal static string LabelTheDestination()
        => "the destination";

    internal static string LabelTheWorkspace()
        => "the workspace";

    internal static string MessageFixItByHand()
        => "Fix it by hand.";

    internal static string LabelInfo()
        => "info";

    internal static string TitleFrontmatterCouldNotBeRead()
        => "Frontmatter could not be read";

    internal static string TitleRoutesAreAmbiguous()
        => "Routes are ambiguous";

    internal static string TitleTargetIsUnsafe()
        => "Target is unsafe";

    internal static string TitleEntriesSectionIsUnsafe()
        => "Entries section is unsafe";

    internal static string TitleTargetChanged()
        => "Target changed";

    internal static string TitleRecoveryDataBlocksTheChange()
        => "Recovery data blocks the change";

    internal static string TitleEntriesContentIsUnavailable()
        => "Entries content is unavailable";

    internal static string TitleRecoveryDataIsUnavailable()
        => "Recovery data is unavailable";

    internal static string TitleRecoveryBundleWasRetained()
        => "Recovery bundle was retained";

    internal static string TitleTargetChangedDuringTheWrite()
        => "Target changed during the write";

    internal static string TitleWriteFailed()
        => "Write failed";

    internal static string TitleVerificationFailed()
        => "Verification failed";

    internal static string TitleRecoveryStateIsUnknown()
        => "Recovery state is unknown";

    internal static string LabelFilesCreated()
        => "files created";

    internal static string LabelDirectoriesCreated()
        => "directories created";

    internal static string LabelFilesReplaced()
        => "files replaced";

    internal static string LabelFile()
        => "file";

    internal static string LabelReplaced()
        => "replaced";

    internal static string LabelDirectory()
        => "directory";

    internal static string MessageNoRecoveryBundleWasRequired()
        => "No recovery bundle was required.";

    internal static string MessageVerificationWasNotRequested()
        => "Verification was not requested.";

    internal static string MessageAllWrittenTargetsWereVerified()
        => "All written targets were verified.";

    internal static string MessageWrittenTargetsDidNotVerify()
        => "Written targets did not verify.";

    internal static string MessageTheFinalVerificationStateIsUnknown()
        => "The final verification state is unknown.";

    internal static string TitleConfirmationIsRequired()
        => "Confirmation is required";

    internal static string TitleTargetIsOccupied()
        => "Target is occupied";

    internal static string TitleOwnershipConflict()
        => "Ownership conflict";

    internal static string TitleGeneratedRegionIsUnsafe()
        => "Generated region is unsafe";

    internal static string TitleFrameworkPayloadIsUnavailable()
        => "Framework payload is unavailable";

    internal static string TitleFrameworkPayloadIsInvalid()
        => "Framework payload is invalid";

    internal static string TitleOwnershipRecordIsUnavailable()
        => "Ownership record is unavailable";

    internal static string TitleOwnershipPublicationFailed()
        => "Ownership publication failed";

    internal static string TitleTheResultDidNotContainAFinding()
        => "The result did not contain a finding";

    internal static string LabelMissing()
        => "missing";

    internal static string LabelNotChecked()
        => "not checked";

    internal static string TitleSourceIsUnknown()
        => "Source is unknown";

    internal static string MessageNoVerificationWasNeeded()
        => "No verification was needed.";

    internal static string LabelNotRun()
        => "not run";

    internal static string MessageTheRecoveryBundleWasRetained()
        => "The recovery bundle was retained.";

    internal static string LabelUnknown()
        => "unknown";

    internal static string LabelChangedSinceItWasInstalled()
        => "changed since it was installed";

    internal static string LabelCouldNotBeRead()
        => "could not be read";

    internal static string LabelCouldNotBeChecked()
        => "could not be checked";

    internal static string TitleFrameworkIsUnavailable()
        => "Framework is unavailable";

    internal static string TitleEntriesSectionIsUnavailable()
        => "Entries section is unavailable";

    internal static string TitleExtensionSourceIsUnavailable()
        => "Extension source is unavailable";

    internal static string TitleRecoveryBundleIsUnavailable()
        => "Recovery bundle is unavailable";

    internal static string TitleLibraryRecordIsInvalid()
        => "Library record is invalid";

    internal static string TitleLibraryRecordIsUnavailable()
        => "Library record is unavailable";

    internal static string LabelChanged()
        => "changed";

    internal static string LabelBlocked()
        => "blocked";

    internal static string LabelNotApplicable()
        => "not applicable";

    internal static string LabelVerified()
        => "verified";

    internal static string LabelFilesRestored()
        => "files restored";

    internal static string LabelFilesDeleted()
        => "files deleted";

    internal static string LabelFilesKept()
        => "files kept";

    internal static string LabelFilesUnchanged()
        => "files unchanged";

    internal static string LabelSectionsUpdated()
        => "sections updated";

    internal static string TitleRecoveryFailed()
        => "Recovery failed";

    internal static string LabelCreate()
        => "create";

    internal static string LabelDelete()
        => "delete";

    internal static string LabelDeleted()
        => "deleted";

    internal static string LabelUpdate()
        => "update";

    internal static string TitleWritingFailed()
        => "Writing failed";

    internal static string LabelFilesRetired()
        => "files retired";

    internal static string LabelInvalid()
        => "invalid";

    internal static string TitleEntriesSectionsUpdated()
        => "Entries sections updated";

    internal static string LabelGrantsSaved()
        => "grants saved";

    internal static string TitleWouldUpdate()
        => "Would update";

    internal static string TitleOwnershipConflicts()
        => "Ownership conflicts";

    internal static string TitlePermissionIsRequired()
        => "Permission is required";

    internal static string TitlePermissionWasDeclined()
        => "Permission was declined";

    internal static string TitlePermissionsAreInvalid()
        => "Permissions are invalid";

    internal static string TitlePermissionsAreUnavailable()
        => "Permissions are unavailable";

    internal static string TitlePermissionsChanged()
        => "Permissions changed";

    internal static string TitlePermissionCouldNotBeSaved()
        => "Permission could not be saved";

    internal static string LabelTheRemovalCouldNotBeChecked()
        => "the removal could not be checked";

    internal static string LabelTheRemovalIsBlocked()
        => "the removal is blocked";

    internal static string TitleRecoveryBundleBlocksRemoval()
        => "Recovery bundle blocks removal";

    internal static string LabelVerificationFailed()
        => "verification failed";

    internal static string LabelTheRequestIsInvalid()
        => "the request is invalid";

    internal static string MessageTheResultDidNotContainAFinding()
        => "The result did not contain a finding.";

    internal static string HelpHeadingSelection()
        => "Selection";

    internal static string LabelCannotBeFixedAutomatically()
        => "cannot be fixed automatically";

    internal static string LabelTheContentIsNotValidJson()
        => "the content is not valid JSON";

    internal static string LabelTheFileIsInUseByAnotherProcess()
        => "the file is in use by another process";

    internal static string TitleApplyTheseChangesYN()
        => "Apply these changes? [y/N]";

    // The shared operation contract defines one confirmation family for the
    // complete plan, naming only its destructive part when one exists.
    internal static string TitleApplyTheseChangesIncludingDeletingYN(int count)
        => string.Create(CultureInfo.InvariantCulture,
            $"Apply these changes, including deleting {count} {(count == 1 ? "file" : "files")}? [y/N]");

    internal static string TitleApplyTheseChangesIncludingReplacingYN(int count)
        => string.Create(CultureInfo.InvariantCulture,
            $"Apply these changes, including replacing {count} existing {(count == 1 ? "file" : "files")}? [y/N]");

    internal static string TitleApplyTheseChangesIncludingReplacingAndDeletingYN(int replacementCount, int deletionCount)
        => string.Create(CultureInfo.InvariantCulture,
            $"Apply these changes, including replacing {replacementCount} existing {(replacementCount == 1 ? "file" : "files")} and deleting {deletionCount} {(deletionCount == 1 ? "file" : "files")}? [y/N]");

    internal static string TitleApplyTheseChangesIncludingRemovingYN(int count)
        => string.Create(CultureInfo.InvariantCulture,
            $"Apply these changes, including removing {count} {(count == 1 ? "link" : "links")}? [y/N]");

    internal static string HelpHeadingGlobalOptions()
        => "Global options";

    internal static string HelpHeadingExamples()
        => "Examples";

    internal static string HelpHeadingRelatedCommands()
        => "Related commands";

    internal static string HelpAutomationJson()
        => "--format json: one minified schema-3 JSON result on stdout for every status.";

    internal static string HelpAutomationExitCodes(string mappings)
        => $"Exit codes: {mappings}.";

    internal static string HelpAutomationMapping(string exitCode, string status)
        => $"{exitCode} {status}";

    internal static string HelpAutomationStreams(string stdoutExits)
        => $"Text exits {stdoutExits}: stdout. Others and bounded debug diagnostics: stderr.";

    internal static string HelpGlobalOptionsSummary(string names)
        => $"Global options: {names}. See open-forge --help.";

    internal static string HelpHeadingCommandHelp()
        => "Command help";

    internal static string HelpRootDescription()
        => "Open Forge installs and maintains your project's agent rules and context.";

    internal static string HelpWorkspaceDescription()
        => "Select the workspace explicitly.";

    internal static string HelpFormatDescription()
        => "Output format: text or json.";

    internal static string HelpDetailDescription()
        => "Result detail in text and JSON: minimal, standard, full or debug.";

    internal static string HelpSeverityDescription()
        => "List error, warning, info or all severities. Repeat to combine.";

    internal static string HelpHelpDescription()
        => "Show help and exit.";

    internal static string HelpVersionDescription()
        => "Show the executable version and exit.";

    internal static string MessageHelpAndVersionAreMutuallyExclusive()
        => "--help and --version are mutually exclusive.";

    internal static string MessageTerminalOptionsCannotBeCombinedWithCommandInput()
        => "Terminal options cannot be combined with command input.";

    internal static string HelpHeadingGettingStarted()
        => "Get started in your project folder";

    internal static IReadOnlyList<(string Label, string? Description)> HelpGettingStartedRows()
        =>
        [
            ("open-forge install --preset minimal --dry-run", "Preview Minimal, no edits"),
            ("open-forge install --preset minimal", "Install it"),
        ];

    internal static string HelpCommandHelpDescription()
        => "Use open-forge <command> --help for options and examples.";

    internal static string HelpHeadingUsage()
        => "Usage";

    internal static string HelpHeadingBehavior()
        => "Behavior";

    internal static string HelpHeadingDetails()
        => "Details";

    internal static string HelpHeadingAutomation()
        => "Automation";

    internal static string HelpHeadingSetUpAndManage()
        => "Set up and manage";

    internal static string HelpHeadingReadAndDiscover()
        => "Read and discover";

    internal static string HelpHeadingCheckAndMaintain()
        => "Check and maintain";

    internal static string HelpGettingStartedAfter()
        => "Then give your agent a normal task.\nAlready installed? Preview updates with open-forge update --dry-run.";
}
