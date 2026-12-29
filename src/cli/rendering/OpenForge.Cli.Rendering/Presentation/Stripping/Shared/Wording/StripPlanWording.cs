using OpenForge.Cli.Core.Commands.Stripping;
using OpenForge.Cli.Core.Commands.Stripping.Models.Planning;
using OpenForge.Cli.Core.Commands.Stripping.Shared.Planning;
using OpenForge.Cli.OutputText.Strip;

namespace OpenForge.Cli.Core.Presentation.Stripping.Shared.Wording;

/// <summary>Says in plain words why a change is in the plan. JSON keeps the reason and part names.</summary>
internal static class StripPlanWording
{
    // Null when the line already says it all, such as a move.
    internal static string? Because(StripPlanEntry entry)
    {
        if (entry.Named)
        {
            return StripText.BecauseNamed(StrippingDefinitions.RemoveEditedOption);
        }

        return entry.Parts.IsEmpty ? Because(entry.Reason, entry.Path) : string.Join(", ", entry.Parts.Select(Because));
    }

    private static string? Because(StripPlanReason reason, string path)
        => reason switch
        {
            StripPlanReason.Framework => StripText.BecauseInstalled(),
            StripPlanReason.Extension => StripText.BecauseExtension(),
            StripPlanReason.Scaffold => StripText.BecauseGenerated(),
            StripPlanReason.RootHost => StripText.BecauseHostIsEmpty(),
            StripPlanReason.EmptyFolder => StripText.BecauseFolderIsEmpty(),
            StripPlanReason.State when path == StripRemovalSource.SettingsPath => StripText.BecauseSettings(),
            StripPlanReason.State when path == StripRemovalSource.OwnershipPath => StripText.BecauseRecord(),
            StripPlanReason.State => StripText.BecauseRuntime(),
            StripPlanReason.Strip or StripPlanReason.Flatten => null,
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "The strip plan reason is not defined."),
        };

    private static string Because(StripRewritePart part)
        => part switch
        {
            StripRewritePart.Metadata => StripText.PartMetadata(),
            StripRewritePart.Frontmatter => StripText.PartFrontmatter(),
            StripRewritePart.Entrypoints => StripText.BecauseGenerated(),
            StripRewritePart.Links => StripText.PartLinks(),
            StripRewritePart.Relink => StripText.PartRelink(),
            StripRewritePart.ManagedSection => StripText.PartManagedSection(),
            _ => throw new ArgumentOutOfRangeException(nameof(part), part, "The strip rewrite part is not defined."),
        };
}
