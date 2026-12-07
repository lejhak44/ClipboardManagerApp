using System.Globalization;
using System.Windows;

namespace ClipboardManager.Services;

/// <summary>
/// Switches the app's language at runtime, the same way <see cref="ThemeService"/> switches palettes.
/// Localization/en.xaml is merged permanently in App.xaml. For any other language, its dictionary is added as
/// an overlay at the end of the merged dictionaries. WPF searches merged dictionaries last-first, so the overlay
/// wins, and any key it lacks falls back to English. Everything bound with DynamicResource updates at once.
/// </summary>
public static class LocalizationService
{
    public const string English = "en";
    public const string Filipino = "fil";

    /// <summary>
    /// The languages the app offers, each with its name in that language (never translated, so users can find theirs).
    /// To add a language: add Localization/&lt;code&gt;.xaml and one line here.
    /// </summary>
    public static IReadOnlyList<(string Code, string NativeName)> Languages { get; } =
    [
        (English, "English"),
        (Filipino, "Filipino"),
    ];

    private static ResourceDictionary? s_overlay;

    /// <summary>The language in use, e.g. "en".</summary>
    public static string Current { get; private set; } = English;

    /// <summary>Raised after the language changed, so code-built text (tray menu, toasts in progress, ...) can refresh.</summary>
    public static event Action? LanguageChanged;

    public static bool IsSupported(string? code) => Match(code) is not null;

    /// <summary>
    /// The language to use for a saved preference: the preference itself when the app offers it; otherwise
    /// (Automatic, or a language that no longer exists) the offered language that matches the Windows display
    /// language, else English.
    /// </summary>
    public static string Resolve(string? preference, CultureInfo uiCulture)
    {
        if (Match(preference) is { } chosen)
            return chosen;

        for (var c = uiCulture; !Equals(c, CultureInfo.InvariantCulture); c = c.Parent)
        {
            foreach (var candidate in new[] { c.TwoLetterISOLanguageName, c.Name.Split('-')[0] })
            {
                // "tl" is the older code for Tagalog/Filipino that some systems still report.
                var code = candidate.Equals("tl", StringComparison.OrdinalIgnoreCase) ? Filipino : candidate;
                if (Match(code) is { } match)
                    return match;
            }
        }
        return English;
    }

    // The code as written in Languages, or null when the app doesn't offer it.
    private static string? Match(string? code) =>
        code is null ? null : Languages.FirstOrDefault(l => l.Code.Equals(code, StringComparison.OrdinalIgnoreCase)).Code;

    /// <summary>Switches every window to <paramref name="code"/>. Unsupported codes mean English.</summary>
    public static void Apply(string code)
    {
        if (!IsSupported(code)) code = English;
        var app = Application.Current;
        if (app is null) return;

        var merged = app.Resources.MergedDictionaries;
        if (s_overlay is not null)
        {
            merged.Remove(s_overlay);
            s_overlay = null;
        }
        if (code != English)
        {
            s_overlay = new ResourceDictionary
            {
                Source = new Uri($"pack://application:,,,/ClipboardManager;component/Localization/{code}.xaml"),
            };
            merged.Add(s_overlay);
        }

        bool changed = Current != code;
        Current = code;
        if (changed) LanguageChanged?.Invoke();
    }
}

/// <summary>Short helpers for text that is built in code (toasts, errors, dialogs).</summary>
public static class Loc
{
    /// <summary>The text for <paramref name="key"/> in the active language (or the key itself when there is no app, as in tests).</summary>
    public static string T(string key) => Application.Current?.TryFindResource(key) as string ?? key;

    /// <summary>Like <see cref="T"/>, with {0}-style placeholders filled in.</summary>
    public static string F(string key, params object?[] args) => string.Format(CultureInfo.CurrentCulture, T(key), args);
}
