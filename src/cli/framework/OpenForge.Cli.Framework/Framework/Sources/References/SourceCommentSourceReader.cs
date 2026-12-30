using System.Text;
using OpenForge.Cli.Core.Framework.Documents.Markdown.Models;
using OpenForge.Cli.Core.Framework.Filesystem.TypedReads.Models;
using OpenForge.Cli.Core.Framework.Filesystem.PhysicalPaths.Models;
using OpenForge.Cli.Core.Framework.Sources.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Identity;
using OpenForge.Cli.Core.Framework.Sources.Models.Inventory;
using OpenForge.Cli.Core.Framework.Sources.Models.Reading;
using OpenForge.Cli.Core.Framework.Sources.Models.References;
using OpenForge.Cli.Core.Framework.Sources.References.Shared.Comments;
using OpenForge.Cli.Core.Framework.Workspace.Models.Layout;

namespace OpenForge.Cli.Core.Framework.Sources.References;

internal static class SourceCommentSourceReader
{
    // A larger text file is data rather than code or documentation, and reading it only to look for comments costs memory.
    internal const int MaximumMegabytes = 5;
    private const long MaximumBytes = MaximumMegabytes * 1024L * 1024L;
    private const int BinaryProbeBytes = 8000;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);

    internal static async ValueTask<SourceCommentScan> ReadAsync(SourceReadSession session, CancellationToken token,
        IReadOnlyDictionary<string, string>? retainedText = null, SourceCommentFileListRead? listFiles = null)
    {
        var sources = new List<SourceLogicalSource>();
        var documents = new Dictionary<string, MarkdownDocumentFacts>(StringComparer.Ordinal);
        var textFiles = new Dictionary<string, string>(StringComparer.Ordinal);
        var skippedFiles = new List<SourceCommentSkippedFile>();
        var root = session.Catalogue.Workspace.LexicalRoot;
        var physicalRoot = session.Catalogue.Workspace.PhysicalRoot;
        IReadOnlyList<string> paths = [];
        var complete = false;
        if (listFiles is null) (paths, complete) = Walk(root, token);
        else if (await listFiles(root, token).ConfigureAwait(false) is { } listed) (paths, complete) = (listed, true);
        token.ThrowIfCancellationRequested();
        // Git lists a file with merge conflicts once for each conflicting version.
        foreach (var path in paths.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal))
        {
            token.ThrowIfCancellationRequested();
            if (session.Catalogue.FindByPath(path) is not null || !SourceWorkspaceRelativePath.IsCanonical(path)) continue;
            var layer = new SourceLayer(path, Path.Combine(physicalRoot, path.Replace('/', Path.DirectorySeparatorChar)),
                SourceDocumentForm.Markdown, SourceLayerKind.Base);
            var text = retainedText?.GetValueOrDefault(path);
            if (text is null)
            {
                if (IsLargerThanLimit(layer.PhysicalPath))
                {
                    if (!StartsLikeBinary(layer.PhysicalPath)) skippedFiles.Add(TooLarge(path));
                    continue;
                }
                var read = await session.DocumentReader.ReadAsync(layer, token).ConfigureAwait(false);
                token.ThrowIfCancellationRequested();
                if (read.Read is not { State: FileReadState.Complete, Value: { } currentText })
                {
                    if (CouldHoldCommentLinks(read)) skippedFiles.Add(Unreadable(path));
                    continue;
                }
                text = currentText;
            }
            if (text.Contains('\0')) continue;
            if (!SourceCommentDiscoveryPolicy.Allows(text)) continue;
            textFiles.Add(path, text);
            if (!SourceCommentLinkReader.MentionsMarker(text)) continue;
            var document = session.DocumentReader.ParseDocument(text);
            if (SourceAuthoredLinkReader.Read(path, document).All(link => !link.IsComment)) continue;
            sources.Add(new SourceLogicalSource(new SourceLogicalIdentity(SourceWorkspaceRelativePath.LiteralReferencePrefix + path, path), layer));
            documents.Add(path, document);
        }
        return new SourceCommentScan(sources.OrderBy(source => source.Base.CanonicalPath, StringComparer.Ordinal).ToArray(), documents, complete)
        { TextFiles = textFiles, SkippedFiles = skippedFiles };
    }

    // The comment links of one file that isn't Markdown, or why it couldn't be searched. The same files count as in ReadAsync.
    internal static async ValueTask<(IReadOnlyList<SourceAuthoredLink> Links, SourceCommentSkippedFile? Skipped)> ReadFileAsync(
        string path, string physicalPath, CancellationToken token)
    {
        try
        {
            if (IsLargerThanLimit(physicalPath)) return ([], StartsLikeBinary(physicalPath) ? null : TooLarge(path));
            // Another program can be writing the file, such as the shell that sends this command's output to it.
            await using var file = new FileStream(physicalPath, new FileStreamOptions { Share = FileShare.ReadWrite | FileShare.Delete });
            using var bytes = new MemoryStream();
            await file.CopyToAsync(bytes, token).ConfigureAwait(false);
            var text = StrictUtf8.GetString(bytes.GetBuffer(), 0, (int)bytes.Length);
            return (text.Contains('\0') || !SourceCommentDiscoveryPolicy.Allows(text) ? [] : SourceCommentLinkReader.Read(path, text), null);
        }
        catch (Exception error) when (error is DecoderFallbackException or FileNotFoundException or DirectoryNotFoundException)
        {
            return ([], null);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return ([], Unreadable(path));
        }
    }

    private static SourceCommentSkippedFile TooLarge(string path)
        => new(path, $"{path} is larger than {MaximumMegabytes} MB, so its comment links were not checked.");

    private static SourceCommentSkippedFile Unreadable(string path)
        => new(path, $"{path} could not be read, so its comment links were not checked.") { IsUnreadable = true };

    // A file deleted from disk, one outside the workspace, the CLI's runtime folder and text in another encoding hold no
    // comment links. A link to another place inside the workspace is searched there, under its own path.
    private static bool CouldHoldCommentLinks(SourceDocumentReadResult result)
        => result.Verification.State is not (SourceLayerVerificationState.Missing or SourceLayerVerificationState.Unsafe or SourceLayerVerificationState.Changed)
            && result.Read?.State is not (FileReadState.Missing or FileReadState.InvalidEncoding);

    private static bool IsLargerThanLimit(string physicalPath)
        => new FileInfo(physicalPath) is { Exists: true, Length: > MaximumBytes };

    // Git's own rule: a file with a zero byte near its start is binary, so it has no comments to miss.
    private static bool StartsLikeBinary(string physicalPath)
    {
        try
        {
            using var stream = new FileStream(physicalPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            Span<byte> start = stackalloc byte[BinaryProbeBytes];
            var length = stream.ReadAtLeast(start, start.Length, throwOnEndOfStream: false);
            return start[..length].Contains((byte)0);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    // Without a workspace file list, every file outside .git is a candidate.
    private static (IReadOnlyList<string> Paths, bool Complete) Walk(string root, CancellationToken token)
    {
        var paths = new List<string>();
        var pending = new Stack<string>();
        pending.Push(root);
        var complete = true;
        while (pending.TryPop(out var directory))
        {
            token.ThrowIfCancellationRequested();
            FileSystemInfo[] entries;
            try { entries = new DirectoryInfo(directory).GetFileSystemInfos(); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { complete = false; continue; }
            foreach (var entry in entries)
            {
                if ((entry.Attributes & FileAttributes.ReparsePoint) != 0) continue;
                if (entry is DirectoryInfo)
                {
                    if (!entry.Name.Equals(WorkspaceLayoutNames.GitMetadataDirectoryName, StringComparison.OrdinalIgnoreCase)) pending.Push(entry.FullName);
                    continue;
                }
                paths.Add(Path.GetRelativePath(root, entry.FullName).Replace(Path.DirectorySeparatorChar, '/'));
            }
        }
        return (paths, complete);
    }

    internal static SourceReadSession Extend(SourceReadSession session, SourceCommentScan scan)
    {
        var catalogue = session.Catalogue;
        return new SourceReadSession(new SourceCatalogue(catalogue.Layout, catalogue.Candidates,
            catalogue.Sources.Concat(scan.Sources), catalogue.Issues, catalogue.IsCancelled, catalogue.Aliases, catalogue.IncludedRows),
            session.DocumentReader, session.DefaultSelectionScopes)
        { CommentScanComplete = scan.Complete, SkippedCommentFiles = scan.SkippedFiles };
    }

    internal static SourceLogicalSource? ReadExactSource(SourceReadSession session, string path)
    {
        if (!SourceWorkspaceRelativePath.IsCanonical(path)) return null;
        var workspace = session.Catalogue.Workspace;
        var lexical = Path.Combine(workspace.LexicalRoot, path.Replace('/', Path.DirectorySeparatorChar));
        var physical = session.DocumentReader.PhysicalPaths.ResolveCandidate(workspace.LexicalRoot, workspace.PhysicalRoot, lexical);
        if (physical.State != PhysicalPathState.Contained || !File.Exists(physical.GetContainedPhysicalPath())) return null;
        return new SourceLogicalSource(new(SourceWorkspaceRelativePath.LiteralReferencePrefix + path, path),
            new(path, physical.GetContainedPhysicalPath(), SourceDocumentForm.Markdown, SourceLayerKind.Base));
    }
}
