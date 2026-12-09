using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;

namespace ClipboardManager.Services;

/// <summary>The topics of the user guide. Each one is marked in docs/user-guide/*.md with &lt;!-- topic: id --&gt;.</summary>
public enum HelpTopic
{
    GettingStarted,
    Presets,
    Copying,
    Security,
    AuditLog,
    Settings,
    Troubleshooting,
}

/// <summary>A window that knows which Help topic fits it, for context-aware F1.</summary>
public interface IHelpContext
{
    HelpTopic HelpTopic { get; }
}

/// <summary>Loads the user guide and the third-party notices that are embedded in the app, and opens links safely.</summary>
public static partial class HelpService
{
    /// <summary>The topic id used in the guide's topic comments, e.g. "getting-started".</summary>
    public static string Id(HelpTopic topic) => topic switch
    {
        HelpTopic.GettingStarted => "getting-started",
        HelpTopic.Presets => "presets",
        HelpTopic.Copying => "copying",
        HelpTopic.Security => "security",
        HelpTopic.AuditLog => "audit-log",
        HelpTopic.Settings => "settings",
        HelpTopic.Troubleshooting => "troubleshooting",
        _ => throw new ArgumentOutOfRangeException(nameof(topic)),
    };

    /// <summary>The guide for <paramref name="languageCode"/>, or the English guide when that language has none.</summary>
    public static string LoadGuide(string languageCode) =>
        ReadResource($"UserGuide.{languageCode}.md")
        ?? ReadResource($"UserGuide.{LocalizationService.English}.md")
        ?? throw new InvalidOperationException("The English user guide is not embedded in the app.");

    /// <summary>THIRD-PARTY-NOTICES.md without its title, ready to show under a heading of its own.</summary>
    public static string LoadThirdPartyNotices()
    {
        string text = ReadResource("THIRD-PARTY-NOTICES.md") ?? "";
        return text.StartsWith("# ", StringComparison.Ordinal) ? text[(text.IndexOf('\n') + 1)..] : text;
    }

    /// <summary>The topic ids of a guide, in order.</summary>
    public static IReadOnlyList<string> TopicIds(string markdown) =>
        TopicComment().Matches(markdown).Select(m => m.Groups[1].Value).ToList();

    /// <summary>If <paramref name="html"/> is a topic comment, its id; otherwise null.</summary>
    public static string? TopicIdOf(string html) =>
        TopicComment().Match(html.Trim()) is { Success: true } m && m.Index == 0 && m.Length == html.Trim().Length
            ? m.Groups[1].Value
            : null;

    /// <summary>Only web pages are opened (in the default browser); every other kind of link is ignored.</summary>
    public static bool IsWebLink(Uri? uri) =>
        uri is { IsAbsoluteUri: true } && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp);

    /// <summary>Opens a web link in the default browser. Returns false for links that are not web pages.</summary>
    public static bool OpenWebLink(Uri? uri)
    {
        if (!IsWebLink(uri)) return false;
        Process.Start(new ProcessStartInfo(uri!.AbsoluteUri) { UseShellExecute = true })?.Dispose();
        return true;
    }

    /// <summary>Opens the data folder in File Explorer, creating it first if needed.</summary>
    public static void OpenDataFolder()
    {
        Directory.CreateDirectory(AppPaths.DataDir);
        string explorer = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe");
        Process.Start(new ProcessStartInfo(explorer) { ArgumentList = { AppPaths.DataDir }, UseShellExecute = false })?.Dispose();
    }

    private static string? ReadResource(string name)
    {
        using var stream = typeof(HelpService).Assembly.GetManifestResourceStream(name);
        if (stream is null) return null;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().Replace("\r\n", "\n");
    }

    [GeneratedRegex(@"<!--\s*topic:\s*([a-z0-9-]+)\s*-->")]
    private static partial Regex TopicComment();
}
