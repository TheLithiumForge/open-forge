using OpenForge.Cli.Core.Framework.Documents.Shared.Applicability.Models;

namespace OpenForge.Cli.Core.Framework.Filesystem.GitIgnore.Models;

internal sealed record GitIgnoreRule(string BaseDirectory, ApplyToPattern Pattern, bool Include, bool DirectoryOnly);
