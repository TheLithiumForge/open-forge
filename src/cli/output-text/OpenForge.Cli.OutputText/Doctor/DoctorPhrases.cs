using System.Globalization;

namespace OpenForge.Cli.OutputText.Doctor;

internal static class DoctorPhrases
{
    internal static string ContextFolderMissing(string path, string folder)
        => $"{path} has no {folder} folder. Open Forge is not installed here.";
    internal static string ContextFolderUnreadable(string folder, string cause) => $"{folder} exists but cannot be read: {cause}.";
    internal static string LoaderUnreadable(string path, string cause) => $"{path} cannot be read: {cause}.";
    internal static string LoaderMalformed(string path, string cause) => $"{path} could not be understood: {cause}.";

    internal static string FormatCannotRunDoctor(string eventReasonText)
        => $"Cannot run doctor: {eventReasonText}";

    internal static string FormatCannotCheckThisWorkspace(string eventReasonText)
        => $"Cannot check this workspace: {eventReasonText}";

    internal static string FormatDoctorStoppedBecauseOfAnUnexpectedError(string eventReasonText)
        => $"Doctor stopped because of an unexpected error: {eventReasonText}";

    internal static string FormatDoesNotExistOrCannotBeRead(string pathText)
        => $"{pathText} does not exist or cannot be read.";

    internal static string FormatIsAFileNotADirectory(string pathText)
        => $"{pathText} is a file, not a directory.";

    internal static string FormatHasNoAgentsFolderOpenForgeIsNotInstalledHere(string pathText)
        => $"{pathText} has no .agents folder. Open Forge is not installed here.";

    internal static string FormatAgentsExistsButCannotBeRead(string causeText)
        => $".agents exists but cannot be read: {causeText}.";

    internal static string FormatAgentsLoaderMdCannotBeRead(string causeText)
        => $".agents/loader.md cannot be read: {causeText}.";

    internal static string FormatAgentsLoaderMdCouldNotBeUnderstood(string causeText)
        => $".agents/loader.md could not be understood: {causeText}.";

    internal static string FormatIsRoutedButHasNoEntrypointFile(string pathText)
        => $"{pathText} is routed but has no entrypoint file.";

    internal static string FormatHasMoreThanOneEntrypointFileKeepOne(string pathText, string causeText)
        => $"{pathText} has more than one entrypoint file: {causeText}. Keep one.";

    internal static string FormatHasIncompatibleEntrypointFormsKeepOne(string pathText)
        => $"{pathText} has incompatible entrypoint forms. Keep one.";

    internal static string FormatDerivesAnIdThatIsAlsoDerivedByAnotherFile(string pathText, string causeText)
        => $"{pathText} derives an ID that is also derived by another file: {causeText}.";

    internal static string FormatIsNotAValidPathForASource(string pathText)
        => $"{pathText} is not a valid path for a source.";

    internal static string FormatPointsOutsideTheWorkspace(string pathText)
        => $"{pathText} points outside the workspace.";

    internal static string FormatHasAnAmbiguousPhysicalIdentity(string pathText, string causeText)
        => $"{pathText} has an ambiguous physical identity: {causeText}.";

    internal static string FormatCouldNotBeParsedCompletelyItsChecksAreIncomplete(string pathText, string causeText)
        => $"{pathText} could not be parsed completely: {causeText}. Its checks are incomplete.";

    internal static string FormatIsNotAKindOfFileOpenForgeChecks(string pathText)
        => $"{pathText} is not a kind of file Open Forge checks.";

    internal static string FormatTheLoaderListsButDoesNotExist(string valueText, string pathText)
        => $"The Loader lists {valueText} but {pathText} does not exist.";

    internal static string FormatIsListedButCannotBeReachedFromTheLoader(string valueText, string causeText)
        => $"{valueText} is listed but cannot be reached from the Loader: {causeText}.";

    internal static string FormatIsNotReachableFromAnyRouteSoAgentsNeverLoadIt(string pathText)
        => $"{pathText} is not reachable from any route, so agents never load it.";

    internal static string FormatTheSourceFolderOfCouldNotBeScannedCompletely(string libraryIdText, string causeText)
        => $"The source folder of {libraryIdText} could not be scanned completely: {causeText}.";

    internal static string FormatALinkOfIsMissing(string pathText, string libraryIdText)
        => $"{pathText}, a link of {libraryIdText}, is missing.";

    internal static string FormatIsUsedByAndByAnotherManagedDomain(string pathText, string libraryIdText)
        => $"{pathText} is used by {libraryIdText} and by another managed domain.";

    internal static string FormatThisSystemCannotCreateTheFileLinksTheLibraryNeeds(string libraryIdText)
        => $"This system cannot create the file links the {libraryIdText} Library needs.";

    internal static string FormatIsClaimedByTheLibraryAndByAnExtension(string pathText, string libraryIdText)
        => $"{pathText} is claimed by the {libraryIdText} Library and by an Extension.";

    internal static string FormatAVerifiedRecoveryStepForCanRestore(string libraryIdText, string pathText)
        => $"A verified recovery step for {libraryIdText} can restore {pathText}.";

    internal static string FormatTheRecoveryBundleAtIsDamagedItWasLeftInPlace(string pathText, string causeText)
        => $"The recovery bundle at {pathText} is damaged: {causeText}. It was left in place.";

    internal static string FormatTheRecoveryBundleAtCannotBeVerifiedSoCleanupWillNotDeleteIt(string pathText)
        => $"The recovery bundle at {pathText} cannot be verified, so cleanup will not delete it.";

    internal static string FormatHasMoreThanOneEntrypoint(string pathText, string causeText)
        => $"{pathText} has more than one entrypoint: {causeText}.";

    internal static string FormatIsRoutedButNoParentListsIt(string pathText)
        => $"{pathText} is routed but no parent lists it.";

    internal static string FormatLooksLikeARouteButNoLoaderEntryOrParentReachesIt(string pathText)
        => $"{pathText} looks like a route but no Loader entry or parent reaches it.";

    internal static string FormatIsListedWithoutTags(string pathText, string tagsText)
        => $"{pathText} is listed without {tagsText}, because a tag starts with a letter and has only letters, digits and single hyphens.";

    internal static string FormatHasNoLevel1Heading(string pathText)
        => $"{pathText} has no level-1 heading.";

    internal static string FormatHasNoAxiomsSectionOrItsAxiomsSectionIsMalformed(string pathText)
        => $"{pathText} has no Axioms section, or its Axioms section is malformed.";

    internal static string FormatTheEntriesSectionOfDoesNotMatchItsRoutedFiles(string pathText)
        => $"The Entries section of {pathText} does not match its routed files.";

    internal static string FormatTheEntriesSectionOfCouldNotBeReadAsAList(string pathText)
        => $"The Entries section of {pathText} could not be read as a list.";

    internal static string FormatHasALineUnderEntriesThatCannotBeRead(string pathText, string causeText)
        => $"{pathText} has a line under Entries that can't be read, so nothing in that list loads by itself. {causeText}";

    internal static string FormatTheEntriesSectionOfIsFollowedByAnotherSection(string pathText)
        => $"The Entries section of {pathText} is followed by another section.";

    internal static string FormatHasMoreThanOneEntriesSection(string pathText)
        => $"{pathText} has more than one Entries section.";

    internal static string FormatDoesNotList(string pathText, string findingIdentifierText)
        => $"{pathText} does not list {findingIdentifierText}.";

    internal static string FormatListsWhichDoesNotExist(string pathText, string findingIdentifierText)
        => $"{pathText} lists {findingIdentifierText}, which does not exist.";

    internal static string FormatTheEntriesInAreNotInTheExpectedOrder(string pathText)
        => $"The entries in {pathText} are not in the expected order.";

    internal static string FormatTheEntryForInPointsTo(string findingIdentifierText, string pathText, string comparisonActualText)
        => $"The entry for {findingIdentifierText} in {pathText} points to {comparisonActualText}.";

    internal static string FormatTheEntryForInHasAnOldDescription(string findingIdentifierText, string pathText)
        => $"The entry for {findingIdentifierText} in {pathText} has an old description.";

    internal static string FormatTheEntryForInHasOldTags(string findingIdentifierText, string pathText)
        => $"The entry for {findingIdentifierText} in {pathText} has old tags.";

    internal static string FormatTheEntryForInHasStaleApplyTo(string findingIdentifierText, string pathText)
        => $"The entry for {findingIdentifierText} in {pathText} has stale applies-to patterns.";

    internal static string FormatIsNotALinkOpenForgeCanCheck(string findingIdentifierText)
        => $"{findingIdentifierText} is not a link Open Forge can check.";

    internal static string FormatIsAnAbsolutePathUseARelativePath(string findingIdentifierText)
        => $"{findingIdentifierText} is an absolute path. Use a relative path.";

    internal static string FormatHasAQueryStringWhichLocalLinksDoNotSupport(string findingIdentifierText)
        => $"{findingIdentifierText} has a query string, which local links do not support.";

    internal static string FormatUsesAnEncodingThatCannotBeResolvedSafely(string findingIdentifierText)
        => $"{findingIdentifierText} uses an encoding that cannot be resolved safely.";

    internal static string FormatResolvesOutsideTheWorkspaceThroughALink(string findingIdentifierText)
        => $"{findingIdentifierText} resolves outside the workspace through a link.";

    internal static string FormatResolvesToMoreThanOneFile(string findingIdentifierText)
        => $"{findingIdentifierText} resolves to more than one file.";

    internal static string FormatExistsButCannotBeRead(string findingIdentifierText, string causeText)
        => $"{findingIdentifierText} exists but cannot be read: {causeText}.";

    internal static string FormatIsAKindOfFileOpenForgeDoesNotCheck(string findingIdentifierText)
        => $"{findingIdentifierText} is a kind of file Open Forge does not check.";

    internal static string FormatIsMissingItWasInstalledByTheFramework(string pathText)
        => $"{pathText} is missing. It was installed by the Framework.";

    internal static string FormatChangedSinceItWasInstalled(string pathText)
        => $"{pathText} changed since it was installed.";

    internal static string FormatAgentsOpenForgeLockJsonCouldNotBeRead(string causeText)
        => $".agents/open-forge.lock.json could not be read: {causeText}.";

    internal static string FormatTheOpenForgeSectionInIsMissingOrChanged(string bridgeFileText)
        => $"The Open Forge section in {bridgeFileText} is missing or changed.";

    internal static string FormatTheOpenForgeSectionInHasNoClearStartOrEnd(string pathText)
        => $"The Open Forge section in {pathText} has no clear start or end.";

    internal static string FormatIsClaimedByTheFrameworkAndByAnotherManagedDomain(string pathText)
        => $"{pathText} is claimed by the Framework and by another managed domain.";

    internal static string FormatTheRecoveryBundleAtWasPartlyAppliedSomeFilesMatchTheOldContentAndSomeTheNew(string pathText)
        => $"The recovery bundle at {pathText} was partly applied: some files match the old content and some the new.";

    internal static string FormatThePackageAtHasNoExtensionJson(string pathText)
        => $"The package at {pathText} has no extension.json.";

    internal static string FormatExtensionJsonCouldNotBeReadExpectedKeysIdNameDescriptionVersionDependencies(string pathText, string causeText)
        => $"{pathText}/extension.json could not be read: {causeText}. Expected keys: id, name, description, version, dependencies.";

    internal static string FormatTwoPackagesInHaveTheId(string pathText, string findingIdentifierText)
        => $"Two packages in {pathText} have the ID {findingIdentifierText}.";

    internal static string FormatTheOwnershipRecordNamesWhichIsNotInTheBundledExtensionsOrTheRecordedSource(string findingIdentifierText)
        => $"The ownership record names {findingIdentifierText}, which is not in the bundled Extensions or the recorded source.";

    internal static string FormatIsMissingItWasInstalledBy(string pathText, string extensionIdText)
        => $"{pathText} is missing. It was installed by {extensionIdText}.";

    internal static string FormatChangedSinceItWasInstalledBy(string pathText, string extensionIdText)
        => $"{pathText} changed since it was installed by {extensionIdText}.";

    internal static string FormatThePackageFolderCannotBeRead(string pathText)
        => $"The package folder {pathText} cannot be read.";

    internal static string FormatAndChecked(string linksText, string cliTextPluralText, string routesCheckedText, string cliTextPluralText2)
        => $"{linksText} {cliTextPluralText} and {routesCheckedText} {cliTextPluralText2} checked.";

    internal static string FormatValid(string linksValidText, string cliTextPluralText)
        => $"{linksValidText} {cliTextPluralText} valid";

    internal static string FormatChecksComplete(string completeText)
        => $"{completeText} checks complete.";

    internal static string FormatOfChecksComplete(string completeText, string checksText)
        => $"{completeText} of {checksText} checks complete.";

    internal static string FormatCouldNotFinish(string remainingText, string cliTextPluralText)
        => $"Doctor could not finish {remainingText} {cliTextPluralText}.";

    internal static string FormatFindings(string partsText)
        => $"{partsText} findings";

    internal static string FormatNoErrorsAnd(string partsText, string recordedText)
        => $"No errors. {partsText} and {recordedText}.";

    internal static string FormatNoErrorsRecorded(string partsText, string valueText)
        => $"No errors. {partsText} {valueText} recorded.";

    internal static string FormatNoProblemsFound(string recordedText)
        => $"No problems found. {recordedText}.";

    internal static string FormatThePackageSourceCannotBeRead(string valueText)
        => $"the package source {valueText} cannot be read.";

    internal static string FormatChecksDidNotFinish(string categoryText)
        => $"{categoryText} checks did not finish";

    internal static string FormatTheLinkedFileWasNotFound(string destinationText)
        => $"The linked file was not found: {destinationText}.";

    internal static string FormatTheLinkedFileWasNotFoundNoPossibleTargetWasFound(string destinationText)
        => $"The linked file was not found: {destinationText}. No possible target was found.";

    internal static string FormatHasNoHeading(string fileText, string fragmentText)
        => $"{fileText} has no heading {fragmentText}.";

    internal static string FormatHasNoHeadingNoPossibleTargetWasFound(string fileText, string fragmentText)
        => $"{fileText} has no heading {fragmentText}. No possible target was found.";

    internal static string FormatCouldNotBeParsedSoWasNotChecked(string fileText, string fragmentText)
        => $"{fileText} could not be parsed, so {fragmentText} was not checked.";

    internal static string FormatMatchesTheHeadingApartFromSpelling(string authoredText, string canonicalText)
        => $"{authoredText} matches the heading {canonicalText} apart from spelling.";

    internal static string FormatLinksToWhichDoesNotExist(string pathText, string targetText)
        => $"{pathText} links to {targetText}, which does not exist.";

    internal static string FormatNoLongerLinksToItLinksTo(string pathText, string expectedText, string actualText)
        => $"{pathText} no longer links to {expectedText}; it links to {actualText}.";

    internal static string FormatTheSourceFolderOf(string libraryIdText, string pathText, string phraseText)
        => $"The source folder of {libraryIdText}, {pathText}, {phraseText}.";

    internal static string FormatHasNoMdBesideIt(string pathText, string basePathText)
        => $"{pathText} has no {basePathText}.md beside it.";

    internal static string FormatTheSourceOfCannotBeReadSoItsFilesWereNotCompared(string extensionIdText, string pathText)
        => $"The source of {extensionIdText}, {pathText}, cannot be read, so its files were not compared.";

    internal static string FormatDoesNotListWhichInstalled(string valueText, string pathText, string extensionIdText)
        => $"{valueText} does not list {pathText}, which {extensionIdText} installed.";

    internal static string FormatRecorded(string partsText, string cliTextPluralText, string valueText)
        => $"{partsText} {cliTextPluralText} {valueText} recorded";

    internal static string WordListPair(string valueText, string valueText2)
        => $"{valueText} and {valueText2}";

    internal static string WordListFinalItem(string valueText)
        => $" and {valueText}";
}
