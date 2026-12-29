using System.Text;
using System.Text.Unicode;

namespace OpenForge.Cli.Core.Framework.Sources.Inventory;

internal static class SourceText
{
    /// <summary>Reads a page as text. A page in another encoding is named, so a person knows which file to save again.</summary>
    internal static string Read(string path, ReadOnlySpan<byte> bytes)
        => Utf8.IsValid(bytes)
            ? Encoding.UTF8.GetString(bytes)
            : throw new InvalidDataException($"{path} is not UTF-8 text. Save it as UTF-8, then retry.");
}
