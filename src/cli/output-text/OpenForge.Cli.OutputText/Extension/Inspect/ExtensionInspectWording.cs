using System.Globalization;

namespace OpenForge.Cli.OutputText.Extension.Inspect;

internal static class ExtensionInspectWording
{
    internal static bool IsFileDifferenceCode(string code)
        => code is "extension-inspect.path-changed"
            or "extension-inspect.path-missing"
            or "extension-inspect.path-new"
            or "extension-inspect.path-retired";
}
