using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Create;

internal static class ExtensionCreateText
{
    internal static string HeadingExtensionIdLowercaseDigitsAndHyphens()
        => "Extension ID (for example my-tools):";

    internal static string MessageUseLowercaseLettersDigitsAndHyphens()
        => "Use lowercase letters and digits, with single hyphens between them, up to 128 characters.";

    internal static string HeadingPackageFolder()
        => "Existing parent folder for the new Extension:";

    internal static string PackageFolderExplanation(string id)
        => $"Open Forge creates a folder named {id} inside it.";

    internal static string MessageEnterAnExistingOrdinaryDirectory()
        => "Enter an existing folder. Open Forge creates a folder named after the Extension ID inside it.";

    internal static string InvalidParentFolder() => "That folder does not exist. Enter an existing folder.";

    internal static string MessageExtensionCreateWasCancelledNothingWasChanged()
        => "Extension create was cancelled. Nothing was changed.";

    internal static string MessageEditExtensionJsonThenAddFilesUnderContentAgents()
        => "Edit extension.json, then add files under content/.agents/.";

    internal static string HeadingManifestContent()
        => "manifest content:";

    internal static string LabelThePackageFolder()
        => "the package folder";

    internal static string LabelTheDestinationChangedAfterThePlanWasMade()
        => "the destination changed after the plan was made";

    internal static string MessageTheExtensionCreateResultDidNotContainAFinding()
        => "The Extension Create result did not contain a finding.";

    internal static string TitleExtensionCreate()
        => "Extension create";

    internal static string MessageNoIdWasGivenAndThisSessionCannotAsk()
        => "no ID was given, and this session cannot ask.";

    internal static string MessageNoPathWasGivenAndThisSessionCannotAsk()
        => "no --path was given, and this session cannot ask.";

    internal static string LabelItIsInsideTheWorkspaceSAgents()
        => "it is inside the workspace's .agents";

    internal static string TitleCreateTheseFilesYN()
        => "Create these files? [y/N]";

    internal static string TitleCatalogueCouldNotBeRead()
        => "Catalogue could not be read";

    internal static string TitleCatalogueIsUnsafe()
        => "Catalogue is unsafe";

    internal static string TitleDestinationHasOtherContent()
        => "Destination has other content";

    internal static string TitleDestinationChanged()
        => "Destination changed";

    internal static string TitleExtensionCreateWasCancelled()
        => "Extension create was cancelled";

    internal static string HelpSyntax()
        => "open-forge extension create [<stable-id>] [options]";

    internal static string HelpExamples()
        => "open-forge extension create my-tools --path packages --dry-run\nopen-forge extension create my-tools --path packages\nopen-forge extension create";

    internal static string HelpBehavior()
        => "The catalogue folder must already exist. Supply an Extension ID and --path, or answer the interactive questions.\nApply is the default. --dry-run shows the exact plan and writes nothing.\nA writing plan asks for confirmation unless --automatic is supplied.\nRedirected or JSON requests need both required values and --automatic to write.\nIf creation stops partway through, created files stay in the package folder. Review that folder before retrying. No workspace installation is created.";

    internal static IReadOnlyList<(string Label, string? Description)> HelpRelatedCommands()
        =>
        [
            ("extension inspect --help", "Compare a package with its installation."),
            ("extension install --help", "Install an Extension package."),
        ];
    internal static string HelpInputAndScaffoldDetails()
        => "Interactive input lets you correct invalid values. Supplying the ID and --path avoids input questions. Automatic, JSON, or redirected input fails if either is missing. Dry run and verified no-ops need no write confirmation. Only <catalogue>/<stable-id>/ is inspected. No parent marker is required. A missing destination is created. An identical scaffold needs no writes. Divergent, partial, additional, unknown, or colliding content blocks. The scaffold contains only extension.json and content/.agents/.";

    internal static string HelpManifestDetails()
        => "Name defaults to the ID split on hyphens, with each first ASCII letter uppercased. Description defaults to `Open Forge Extension package <stable-id>.`, version to `0.1.0`, and dependencies to none. Supply nonblank --name, --description, and --package-version at most once. Dependencies must be distinct valid non-self IDs. They are written in ordinal order without resolving availability.";

    internal static string HelpBoundaryDetails()
        => "--automatic infers no input or authority. --workspace is a no-op. Create writes no lifecycle or generated navigation state, takes no workspace lock, and creates no recovery bundle. Its separate create-only destination never uses Replace or Delete, restores, rolls back, or compensates for retained partial state.";
}
