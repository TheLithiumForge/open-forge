using System.Globalization;

namespace OpenForge.Cli.OutputText.Doctor;

internal static class DoctorText
{
    internal static string CandidateFragment(string fragment) => $"target fragment #{fragment}";

    internal static string CandidateGitRename() => "Git file move";
    internal static string CandidateGitHeadingChange() => "Git heading change";
    internal static string CandidateSectionContent() => "matching old section content";
    internal static string CandidateUniqueSlug() => "unique heading slug (weak)";

    internal static string ContextFolderMissing(string path) => $"The {path} folder is missing";
    internal static string ContextFolderUnreadable(string path) => $"The {path} folder cannot be read";
    internal static string LoaderMissing(string path) => $"{path} is missing.";

    internal static string TitleSettingsVersionUnknown() => "Workspace settings version is not recognized";

    internal static string TitleSettingRepeated() => "Workspace setting is in the file more than once";

    internal static string TitleLinkIgnorePathMissing() => "Ignored link path is missing";

    internal static string LabelLinksIgnored() => "links ignored";

    internal static string LinksIgnored(long count)
        => string.Create(CultureInfo.InvariantCulture, $"{count} {(count == 1 ? "link" : "links")} ignored");

    internal static string HelpSyntax()
        => "open-forge doctor [options]";

    internal static string HelpInspection()
        => "Check the workspace, recovery data, routes, references, managed Framework files, and managed Extensions without changing them.";

    internal static string HelpExamples()
        => "open-forge doctor\nopen-forge doctor --detail standard\nopen-forge doctor --format json --detail full";

    internal static string MessageDoctorWasCancelled()
        => "Doctor was cancelled.";

    internal static string LabelChecks()
        => "checks";

    internal static string LabelChecksComplete()
        => "checks complete";

    internal static string LabelLinksChecked()
        => "links checked";

    internal static string LabelLinksValid()
        => "links valid";

    internal static string LabelExternalLinksNotChecked()
        => "external links not checked";

    internal static string LabelImageLinks()
        => "image links";

    internal static string LabelRoutesChecked()
        => "routes checked";

    internal static string TitleExtensionsInstalled()
        => "Extensions installed";

    internal static string TitleLibrariesRegistered()
        => "Libraries registered";

    internal static string MessageReviewTheFindingsAndChooseARepair()
        => "Review the findings and choose a repair.";

    internal static string TitleRoutesAndEntries()
        => "Routes and Entries";

    internal static string LabelWorkspaceFiles()
        => "workspace files";

    internal static string LabelRecoveryRecords()
        => "recovery records";

    internal static string LabelRouteScan()
        => "route scan";

    internal static string LabelRouteMetadata()
        => "route metadata";

    internal static string LabelGeneratedNavigation()
        => "generated navigation";

    internal static string LabelLocalLinks()
        => "local links";

    internal static string TitleFrameworkInstallationRecord()
        => "Framework installation record";

    internal static string LabelDistributedFrameworkContent()
        => "distributed Framework content";

    internal static string TitleExtensionInstallationRecord()
        => "Extension installation record";

    internal static string TitleExtensionSource()
        => "Extension source";

    internal static string LabelFileOwnershipRecords()
        => "file ownership records";

    internal static string TitleWorkspaceCannotBeRead()
        => "Workspace cannot be read";

    internal static string TitleTheAgentsFolderIsMissing()
        => "The .agents folder is missing";

    internal static string TitleTheAgentsFolderCannotBeRead()
        => "The .agents folder cannot be read";

    internal static string TitleLoaderIsMissing()
        => "Loader is missing";

    internal static string TitleLoaderCannotBeRead()
        => "Loader cannot be read";

    internal static string TitleLoaderHasInvalidContent()
        => "Loader has invalid content";

    internal static string TitleEntrypointIsMissing()
        => "Entrypoint is missing";

    internal static string TitleSeveralEntrypointsMatch()
        => "Several entrypoints match";

    internal static string TitleEntrypointNamesConflict()
        => "Entrypoint names conflict";

    internal static string TitleSourceIdsConflict()
        => "Source IDs conflict";

    internal static string TitlePathIsInvalid()
        => "Path is invalid";

    internal static string TitlePathIsOutsideTheWorkspace()
        => "Path is outside the workspace";

    internal static string TitlePathIdentityIsAmbiguous()
        => "Path identity is ambiguous";

    internal static string TitleFrontmatterContainsDuplicateFields()
        => "Frontmatter contains duplicate fields";

    internal static string TitleSourceCouldNotBeReadCompletely()
        => "Source could not be read completely";

    internal static string TitleSourceTypeIsUnsupported()
        => "Source type is unsupported";

    internal static string TitleRootRouteIsMissing()
        => "Root route is missing";

    internal static string TitleRootRouteCannotBeReached()
        => "Root route cannot be reached";

    internal static string TitleSourceIsOutsideTheLoadedRoutes()
        => "Source is outside the loaded routes";

    internal static string TitleNoOwnershipRecord()
        => "No ownership record";

    internal static string TitleLibrarySourceRootHasAnAmbiguousPath()
        => "Library source root has an ambiguous path";

    internal static string TitleLibrarySourceScanIsIncomplete()
        => "Library source scan is incomplete";

    internal static string TitleRegisteredLibraryLinkIsMissing()
        => "Registered Library link is missing";

    internal static string TitleLibraryLinkTargetIsMissing()
        => "Library link target is missing";

    internal static string TitleLibraryLinkTargetChanged()
        => "Library link target changed";

    internal static string TitleLibraryDestinationIsOccupied()
        => "Library destination is occupied";

    internal static string TitleRequiredLibraryLinksAreUnsupported()
        => "Required Library links are unsupported";

    internal static string TitleLibraryAndExtensionPathsConflict()
        => "Library and Extension paths conflict";

    internal static string TitleVerifiedLibraryRecoveryIsAvailable()
        => "Verified Library recovery is available";

    internal static string TitleIncompleteRecoveryDraftFound()
        => "Incomplete recovery draft found";

    internal static string TitleRecoveryOriginCouldNotBeVerified()
        => "Recovery origin could not be verified";

    internal static string TitleRouteEntrypointIsMissing()
        => "Route entrypoint is missing";

    internal static string TitleRouteHasSeveralEntrypoints()
        => "Route has several entrypoints";

    internal static string TitleRouteLeavesItsAllowedBoundary()
        => "Route leaves its allowed boundary";

    internal static string TitleRouteCannotBeReached()
        => "Route cannot be reached";

    internal static string TitleRequiredRouteMetadataIsMissing()
        => "Required route metadata is missing";

    internal static string TitleTagIsLeftOut()
        => "Tag is left out";

    internal static string TitleRouteTitleIsInvalid()
        => "Route title is invalid";

    internal static string TitleRouteAxiomsAreInvalid()
        => "Route Axioms are invalid";

    internal static string TitleEntriesSectionIsMalformed()
        => "Entries section is malformed";

    internal static string TitleEntriesSectionIsNotLast()
        => "Entries section is not last";

    internal static string TitleMoreThanOneEntriesSection()
        => "More than one Entries section";

    internal static string TitleEntryIsMissing()
        => "Entry is missing";

    internal static string TitleEntryHasNoFile()
        => "Entry has no file";

    internal static string TitleEntriesAreOutOfOrder()
        => "Entries are out of order";

    internal static string TitleEntryPathIsWrong()
        => "Entry path is wrong";

    internal static string TitleEntryDescriptionIsStale()
        => "Entry description is stale";

    internal static string TitleEntryTagsAreStale()
        => "Entry tags are stale";

    internal static string TitleEntryApplyToIsStale()
        => "Entry applies-to patterns are stale";

    internal static string TitleOverwriteIsListedIndependently()
        => "Overwrite is listed independently";

    internal static string TitleRouteNamesConflict()
        => "Route names conflict";

    internal static string TitleLinkedHeadingWasNotFound()
        => "Linked heading was not found";

    internal static string TitleLinkedHeadingCouldNotBeChecked()
        => "Linked heading could not be checked";

    internal static string TitleLinkDestinationIsInvalid()
        => "Link destination is invalid";

    internal static string TitleAbsoluteLocalLinkIsUnsupported()
        => "Absolute local link is unsupported";

    internal static string TitleLocalLinkQueryIsUnsupported()
        => "Local link query is unsupported";

    internal static string TitleLinkEncodingIsUnsupported()
        => "Link encoding is unsupported";

    internal static string TitleLinkLeavesTheWorkspace()
        => "Link leaves the workspace";

    internal static string TitleLinkResolvesOutsideTheWorkspace()
        => "Link resolves outside the workspace";

    internal static string TitleLinkTargetIdentityIsAmbiguous()
        => "Link target identity is ambiguous";

    internal static string TitleLinkTargetCannotBeRead()
        => "Link target cannot be read";

    internal static string TitleLinkTargetTypeIsUnsupported()
        => "Link target type is unsupported";

    internal static string TitleEquivalentLinkPathIsAvailable()
        => "Equivalent link path is available";

    internal static string TitleEquivalentLinkLetterCaseIsAvailable()
        => "Equivalent link letter case is available";

    internal static string TitleEquivalentLinkEncodingIsAvailable()
        => "Equivalent link encoding is available";

    internal static string TitleEquivalentHeadingLinkIsAvailable()
        => "Equivalent heading link is available";

    internal static string TitleFrameworkIsNotInstalled()
        => "Framework is not installed";

    internal static string TitleFrameworkFileIsMissing()
        => "Framework file is missing";

    internal static string TitleFrameworkFileChanged()
        => "Framework file changed";

    internal static string TitleOpenForgeSectionInAgentsMdNeedsReview()
        => "Open Forge section in AGENTS.md needs review";

    internal static string TitleOpenForgeSectionBoundaryIsUnclear()
        => "Open Forge section boundary is unclear";

    internal static string TitleFrameworkFileOwnershipConflicts()
        => "Framework file ownership conflicts";

    internal static string TitleFrameworkFilesDoNotAllMatchThisCli()
        => "Framework files do not all match this CLI";

    internal static string TitleFrameworkRecoveryIsIncomplete()
        => "Framework recovery is incomplete";

    internal static string TitleBundledFrameworkIsInvalid()
        => "Bundled Framework is invalid";

    internal static string TitleExtensionManifestIsMissing()
        => "Extension manifest is missing";

    internal static string TitleExtensionManifestIsInvalid()
        => "Extension manifest is invalid";

    internal static string TitleExtensionIdIsDuplicated()
        => "Extension ID is duplicated";

    internal static string TitleExtensionIdIsUnknown()
        => "Extension ID is unknown";

    internal static string TitleExtensionVersionIsInvalid()
        => "Extension version is invalid";

    internal static string TitleExtensionFileIsMissing()
        => "Extension file is missing";

    internal static string TitleExtensionFileChanged()
        => "Extension file changed";

    internal static string TitleRequiredExtensionDependencyIsMissing()
        => "Required Extension dependency is missing";

    internal static string TitleExtensionDependenciesFormACycle()
        => "Extension dependencies form a cycle";

    internal static string TitleExtensionDependencyVersionIsIncompatible()
        => "Extension dependency version is incompatible";

    internal static string TitleExtensionSourceCannotBeRead()
        => "Extension source cannot be read";

    internal static string TitlePackageFolderCannotBeRead()
        => "Package folder cannot be read";

    internal static string TitleExtensionFilesDoNotAllMatchTheirPackages()
        => "Extension files do not all match their packages";

    internal static string TitleExtensionFileOwnershipConflicts()
        => "Extension file ownership conflicts";

    internal static string TitleExtensionBridgeRegistrationNeedsReview()
        => "Extension bridge registration needs review";

    internal static string MessageAgentsLoaderMdIsMissing()
        => ".agents/loader.md is missing.";

    internal static string LabelIsNotAFolderInsideTheWorkspace()
        => "is not a folder inside the workspace";

    internal static string LabelResolvesToAnAmbiguousLocation()
        => "resolves to an ambiguous location";

    internal static string LabelWorksButIsNotTheCanonicalSpelling()
        => "works but is not the canonical spelling";

    internal static string LabelDiffersFromTheFileSNameOnlyByLetterCase()
        => "differs from the file's name only by letter case";

    internal static string LabelUsesADifferentEncodingThanTheCanonical()
        => "uses a different encoding than the canonical";

    internal static string MessageOpenForgeIsNotInstalledInThisWorkspace()
        => "Open Forge is not installed in this workspace.";

    internal static string MessageSomeFrameworkFilesMatchThisCliAndOthersDoNot()
        => "Some Framework files match the version in this CLI and others do not.";

    internal static string MessageSomeExtensionFilesMatchTheirPackagesAndOthersDoNot()
        => "Some installed Extension files match their packages and others do not.";

    internal static string MessageNoProblemsFound()
        => "No problems found.";

    internal static string MessageDoctorCouldNotFinish()
        => "Doctor could not finish.";

    internal static string TitleToListTheWarningsOpenForgeDoctorDetailStandard()
        => "To list the warnings: open-forge doctor --detail standard";

    internal static string TitleToListTheInfoFindingsOpenForgeDoctorDetailFull(string command)
        => $"To list the info findings: {command}";

    internal static string MessageTheCheckCouldNotFinish()
        => "the check could not finish.";

    internal static string TitleExtensionsWereNotChecked()
        => "Extensions were not checked";

    internal static string TitleFrameworkFilesWereNotChecked()
        => "Framework files were not checked";

    internal static string TitleLinksWereNotChecked()
        => "Links were not checked";

    internal static string TitleRoutesWereNotChecked()
        => "Routes were not checked";

    internal static string TitleRecoveryDataWasNotChecked()
        => "Recovery data was not checked";

    internal static string LabelNeedAChoice()
        => "need a choice";

    internal static string LabelUsesTheIndicatedCommand()
        => "uses the indicated command";

    internal static string LabelUseTheIndicatedCommand()
        => "use the indicated command";

    internal static string LabelMustBeFixedByHand()
        => "must be fixed by hand";

    internal static string LabelIsBlocked()
        => "is blocked";

    internal static string LabelAreBlocked()
        => "are blocked";

    internal static string LabelTheCanonicalSpelling()
        => "the canonical spelling";

    internal static string LabelTheTarget()
        => "the target";

    internal static string LabelTheExpectedTarget()
        => "the expected target";

    internal static string LabelTheActualTarget()
        => "the actual target";

    internal static string LabelTheAuthoredValue()
        => "the authored value";

    internal static string PlaceholderId()
        => "<id>";

    internal static string MessagePreviewTheFrameworkInstallation()
        => "Preview the Framework installation.";

    internal static string MessageRestoreTheShippedLoader()
        => "Restore the shipped Loader.";

    internal static string MessageCreateTheMissingRouteEntrypoint()
        => "Create the missing route entrypoint.";

    internal static string MessageUpdateDeterministicGeneratedNavigation()
        => "Update deterministic generated navigation.";

    internal static string MessageRunDoctorAgainAfterFixingTheSourceFile()
        => "Run Doctor again after fixing the source file.";

    internal static string MessageChooseOneOfTheBoundedCandidates()
        => "Choose one of the bounded candidates.";

    internal static string MessageFixTheLinkByHand()
        => "Fix the link by hand.";

    internal static string MessageApplyTheExactSameTargetCorrection()
        => "Apply the exact same-target correction.";

    internal static string MessageReconcileTheFrameworkFiles()
        => "Reconcile the Framework files.";

    internal static string MessageInspectTheIncompleteFrameworkRecovery()
        => "Inspect the incomplete Framework recovery.";

    internal static string MessageReinstallTheCli()
        => "Reinstall the CLI.";

    internal static string MessageReconcileTheExtensionFiles()
        => "Reconcile the Extension files.";

    internal static string MessageListTheAvailableExtensions()
        => "List the available Extensions.";

    internal static string MessageInstallTheMissingExtensionDependency()
        => "Install the missing Extension dependency.";

    internal static string MessageRefreshTheExtensionEntry()
        => "Refresh the Extension entry.";

    internal static string MessageInspectTheLibrarySourceAndProjection()
        => "Inspect the Library source and projection.";

    internal static string MessageReviewTheMissingLibraryLink()
        => "Review the missing Library link.";

    internal static string MessageApplyTheVerifiedRecoveryStep()
        => "Apply the verified recovery step.";

    internal static string MessageReviewAndRemoveTheKeptRecoveryBundle()
        => "Review and remove the kept recovery bundle.";

    internal static string MessagePreviewRecoveryCleanup()
        => "Preview recovery cleanup.";

    internal static string LabelExternalLinks()
        => "external links";

    internal static string HelpBehavior()
        => "Check the selected workspace. The default summarizes problems and completed checks, with one next step when work remains.\nUse --detail standard to see each warning and its suggested action.\nThis command changes no files and asks no questions.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("status", "Check installation and context."),
            ("repair --help", "Correct verified link and Library problems."),
            ("index --dry-run", "Fill missing metadata and update Entries."),
        ];
    internal static string HelpChecksDetails()
        => "Inspect recovery data, routes, references, managed Framework files, and managed Extensions. Markdown fragments select headings. Other files accept existing line ranges such as #L1-L3 or lexical symbols such as #Type.Member.";
    internal static string TitleLinkedLineRangeIsOutOfRange() => "Linked line range is out of range";

    internal static string TitleLinkedSymbolWasNotFound() => "Linked symbol was not found";
    internal static string LineRangeOutOfRange(string destination) => $"The line range in {destination} is outside the file or is reversed.";

    internal static string SymbolMissing(string destination) => $"A dotted symbol part in {destination} was not found as an identifier token in the file.";
}
