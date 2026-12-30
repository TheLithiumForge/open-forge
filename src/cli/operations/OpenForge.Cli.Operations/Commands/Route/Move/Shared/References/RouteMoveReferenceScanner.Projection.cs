using System.Collections.Immutable;
using OpenForge.Cli.Core.Commands.Route.Move.Shared.Planning;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Planning;
using OpenForge.Cli.Core.Commands.Route.Move.Models.Result;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models.Inline;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Locations;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Framework.Sources.Shared.Destinations;

namespace OpenForge.Cli.Core.Commands.Route.Move.Shared.References;

internal sealed partial class RouteMoveReferenceScanner
{
    private static RouteMoveReferenceDocumentInspection FormInspection(
        RouteMoveReferenceScanInput input,
        string sourcePath,
        string intendedSourcePath,
        RouteMoveReferenceDocument document,
        RouteMoveReferenceReplacementScan replacements)
    {
        var intendedText = RouteMoveReferenceChangeProjector.Apply(document.Text, replacements.Replacements);
        var map = new Utf8SourceMap(document.Text);
        return new RouteMoveReferenceDocumentInspection
        {
            Document = new RouteMoveReferenceDocumentPlan
            {
                SourcePath = sourcePath,
                DestinationSourcePath = intendedSourcePath,
                Snapshot = document.Snapshot,
                IntendedText = intendedText,
                Edits = ProjectEdits(map, replacements.Replacements),
                Meanings = replacements.Meanings,
                IgnoredDestinations = replacements.IgnoredDestinations,
            },
            Rewrites = ProjectRewrites(
                input,
                sourcePath,
                intendedSourcePath,
                map,
                replacements.Replacements),
            OccurrenceCount = replacements.OccurrenceCount,
        };
    }

    private static ImmutableArray<RouteMoveReferenceDocumentEdit> ProjectEdits(
        Utf8SourceMap map,
        IEnumerable<RouteMoveReferenceReplacement> replacements)
        => [.. replacements.OrderBy(value => value.Span.Start).Select(replacement =>
            new RouteMoveReferenceDocumentEdit
            {
                Location = map.Map(replacement.Span.Start, replacement.Span.Length),
                Before = replacement.Before,
                Expected = replacement.Expected,
                IsComment = replacement.IsComment,
            })];

    private static RouteMoveReferenceReplacementProjection ProjectReplacement(
        RouteMoveReferenceScanInput input,
        string sourcePath,
        string intendedSourcePath,
        SourceAuthoredLink link,
        SourceLinkDestinationFacts facts)
    {
        var move = ReadTargetMove(input, sourcePath, intendedSourcePath, facts);
        if (move is null)
        {
            return new RouteMoveReferenceReplacementProjection();
        }

        if (link.DestinationSpan is not { } span)
        {
            return new RouteMoveReferenceReplacementProjection
            {
                Boundary = Stop(
                    input,
                    RouteMoveFindingCode.ReferenceCoverageIncomplete,
                    Shell.Definitions.CliSemanticStatus.Incomplete,
                    sourcePath,
                    "A local Markdown destination does not expose one exact replaceable span."),
            };
        }

        var workspace = input.Request.Destination.Inventory.Subject.Request.Workspace;
        if (SourceLinkDestinationResolver.ResolvesToCanonicalPath(
                workspace,
                intendedSourcePath,
                link.IsComment ? SourceLinkDestinationResolver.ReadCommentRelativeDestination(intendedSourcePath, link.RawDestination) : link.RawDestination,
                move.NewPath))
        {
            return new RouteMoveReferenceReplacementProjection();
        }

        var expected = link.IsComment
            ? SourceCommentDestination.Write(intendedSourcePath, move.NewPath, link.RawDestination)
            : BuildDestination(
                sourcePath: intendedSourcePath,
                targetPath: move.NewPath,
                rawDestination: link.RawDestination,
                angleEnclosed: IsAngleEnclosed(link.Link),
                folder: facts.IsFolder);
        var before = ReadDestinationLiteral(link.Link);
        if (string.Equals(before, expected, StringComparison.Ordinal))
        {
            return new RouteMoveReferenceReplacementProjection();
        }

        var subject = input.Request.Destination.Inventory.Subject;
        // The marker asks Open Forge to keep this path right, so a comment link may change outside the registered folder too.
        if (!link.IsComment && RouteMoveMaintenanceBoundaryInspector.IsOutside(subject.Catalogue, subject.SelectedSource.Base.CanonicalPath)
            && (!RouteMoveMaintenanceBoundaryInspector.SameBoundary(subject.Catalogue.Layout, subject.SelectedSource.Base.CanonicalPath, sourcePath)
                || RouteMoveMaintenanceBoundaryInspector.ReadPathProblem(subject.LayoutRead, sourcePath, false) is not null))
            return new RouteMoveReferenceReplacementProjection
            {
                Boundary = Stop(input, RouteMoveFindingCode.ReferenceUnsafe,
                Shell.Definitions.CliSemanticStatus.Blocked, sourcePath, "A required reference replacement is outside the selected safe maintenance boundary.")
            };

        return new RouteMoveReferenceReplacementProjection
        {
            Replacement = new RouteMoveReferenceReplacement
            {
                Span = span,
                Before = before,
                Expected = expected,
                OldTarget = move.OldPath,
                NewTarget = move.NewPath,
                Layer = facts.Target.Layer,
                IsComment = link.IsComment,
            },
        };
    }

    private static RouteMoveReferenceTargetMove? ReadTargetMove(
        RouteMoveReferenceScanInput input,
        string sourcePath,
        string intendedSourcePath,
        SourceLinkDestinationFacts facts)
    {
        if (facts.Target.Kind == SourceLinkTargetKind.External
            || facts.Target.Path is not { } targetPath)
        {
            return null;
        }

        var intendedTargetPath = input.MovedPaths.GetValueOrDefault(targetPath, targetPath);
        if (string.Equals(sourcePath, intendedSourcePath, StringComparison.Ordinal)
            && string.Equals(targetPath, intendedTargetPath, StringComparison.Ordinal))
        {
            return null;
        }

        return new RouteMoveReferenceTargetMove
        {
            OldPath = targetPath,
            NewPath = intendedTargetPath,
        };
    }

    private static ImmutableArray<RouteMoveReferenceRewrite> ProjectRewrites(
        RouteMoveReferenceScanInput input,
        string sourcePath,
        string intendedSourcePath,
        Utf8SourceMap map,
        IEnumerable<RouteMoveReferenceReplacement> replacements)
        => [.. replacements.OrderBy(value => value.Span.Start).Select(replacement =>
            new RouteMoveReferenceRewrite
            {
                SourcePath = sourcePath,
                DestinationSourcePath = intendedSourcePath,
                Layer = ReadLayer(replacement.Layer),
                Location = map.Map(
                    replacement.Span.Start,
                    replacement.Span.Length),
                Before = replacement.Before,
                Expected = replacement.Expected,
                OldTarget = new RouteMoveReferenceTarget
                {
                    Id = input.Request.Destination.Inventory.Subject.Catalogue
                        .FindByPath(replacement.OldTarget)?.Identity.AutomaticId,
                    Path = replacement.OldTarget,
                },
                ExpectedTarget = new RouteMoveReferenceTarget
                {
                    Id = SourceIdentity.DeriveMovedId(input.Request.Destination.Inventory.Subject.Catalogue.Layout,
                        input.Request.Destination.Inventory.Subject.Catalogue.FindByPath(replacement.OldTarget)?.Identity.AutomaticId,
                        replacement.OldTarget, replacement.NewTarget),
                    Path = replacement.NewTarget,
                },
            })];

    internal static string BuildDestination(
        string sourcePath,
        string targetPath,
        string rawDestination,
        bool angleEnclosed,
        bool folder)
    {
        var fragmentOffset = rawDestination.IndexOf('#');
        var fragment = fragmentOffset < 0 ? string.Empty : rawDestination[fragmentOffset..];
        var sourceDirectory = Path.GetDirectoryName(
            sourcePath.Replace('/', Path.DirectorySeparatorChar)) ?? string.Empty;
        if (sourceDirectory.Length == 0)
        {
            sourceDirectory = ".";
        }

        var relative = Path.GetRelativePath(
                sourceDirectory,
                targetPath.Replace('/', Path.DirectorySeparatorChar))
            .Replace(Path.DirectorySeparatorChar, '/');
        var encoded = SourceDestinationEncoder.EncodePath(relative);
        var rawPath = fragmentOffset < 0 ? rawDestination : rawDestination[..fragmentOffset];
        if (folder && Uri.UnescapeDataString(rawPath).EndsWith('/')) encoded += "/";
        var destination = encoded + fragment;
        return angleEnclosed ? $"<{destination}>" : destination;
    }

    private static bool IsAngleEnclosed(MarkdownLinkFact link)
        => link.DestinationSpan?.Length == link.RawDestination.Length + 2;

    private static string ReadDestinationLiteral(MarkdownLinkFact link)
        => IsAngleEnclosed(link) ? $"<{link.RawDestination}>" : link.RawDestination;

    private static RouteMoveLayerKind? ReadLayer(SourceLayerKind? layer)
        => layer switch
        {
            null => null,
            SourceLayerKind.Base => RouteMoveLayerKind.Base,
            SourceLayerKind.Overwrite => RouteMoveLayerKind.Overwrite,
            _ => throw new ArgumentOutOfRangeException(
                nameof(layer),
                layer,
                "The source link layer is not defined."),
        };
}
