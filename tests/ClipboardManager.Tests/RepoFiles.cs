using System.IO;
using System.Xml.Linq;

namespace ClipboardManager.Tests;

/// <summary>Reads files from the source tree, for tests that guard conventions (translations, docs).</summary>
public static class RepoFiles
{
    private static readonly XNamespace Xaml = "http://schemas.microsoft.com/winfx/2006/xaml";

    /// <summary>The repository root: the folder that holds ClipboardManagerApp.slnx.</summary>
    public static string Root { get; } = FindRoot();

    public static string AppDir => Path.Combine(Root, "src", "ClipboardManager");

    public static string LocalizationDir => Path.Combine(AppDir, "Localization");

    public static string Read(params string[] relativePath) => File.ReadAllText(Path.Combine([Root, .. relativePath]));

    /// <summary>All key/value pairs of a language file, e.g. LoadLanguage("fil").</summary>
    public static Dictionary<string, string> LoadLanguage(string code)
    {
        var doc = XDocument.Load(Path.Combine(LocalizationDir, code + ".xaml"));
        return doc.Root!.Elements()
            .Where(e => e.Attribute(Xaml + "Key") is not null)
            .ToDictionary(e => e.Attribute(Xaml + "Key")!.Value, e => e.Value);
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "ClipboardManagerApp.slnx"))) return dir.FullName;
        }
        throw new InvalidOperationException("Could not find the repository root (ClipboardManagerApp.slnx).");
    }
}
