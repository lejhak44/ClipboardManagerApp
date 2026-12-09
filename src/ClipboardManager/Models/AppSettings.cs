using System.Text.Json.Serialization;

namespace ClipboardManager.Models;

[JsonConverter(typeof(JsonStringEnumConverter<AppTheme>))]
public enum AppTheme
{
    /// <summary>Follow the Windows light/dark setting.</summary>
    Auto,
    Light,
    Dark,
}

/// <summary>Where a window was and how big, as last left by the user.</summary>
public sealed record WindowPlacement(double Left, double Top, double Width, double Height, bool Maximized);

/// <summary>
/// Non-secret app preferences, stored as plain JSON so they are available before the PIN is entered.
/// </summary>
public sealed class AppSettings
{
    public AppTheme Theme { get; set; } = AppTheme.Auto;

    /// <summary>Size of text and controls: 0.9, 1.0, 1.15, 1.3 or 1.5.</summary>
    public double UiScale { get; set; } = 1.0;
    public bool AlwaysOnTop { get; set; }

    // Main window placement (null = never saved yet).
    public double? WindowLeft { get; set; }
    public double? WindowTop { get; set; }
    public double? WindowWidth { get; set; }
    public double? WindowHeight { get; set; }
    public bool WindowMaximized { get; set; }

    /// <summary>Placements of all other windows, keyed by window class name.</summary>
    public Dictionary<string, WindowPlacement> Windows { get; set; } = [];

    // Main window column widths the user chose, before display scaling (null = default).
    public double? SideMenuWidth { get; set; }
    public double? PresetListWidth { get; set; }

    public Guid? LastPresetId { get; set; }

    /// <summary>The group selected in the side menu; null means "All presets". Only the id: names stay in the vault.</summary>
    public Guid? LastGroupId { get; set; }
    public bool TrayHintShown { get; set; }

    /// <summary>True once Help has opened by itself after the first vault was created (it never does so again).</summary>
    public bool WelcomeShown { get; set; }

    /// <summary>Language code such as "en" or "fil"; null means Automatic (follow the Windows display language).</summary>
    public string? Language { get; set; }

    public const int RevealAutoHideMinSeconds = 5;
    public const int RevealAutoHideMaxSeconds = 300;
    public const int RevealAutoHideDefaultSeconds = 30;

    /// <summary>When true, a secret value revealed in the main window is masked again after <see cref="RevealAutoHideSeconds"/>.</summary>
    public bool RevealAutoHide { get; set; } = true;

    /// <summary>
    /// How long a revealed secret stays visible. Clamped here so a value typed in Settings and a hand-edited
    /// or damaged settings file both end up in range (System.Text.Json goes through this setter).
    /// </summary>
    public int RevealAutoHideSeconds
    {
        get;
        set => field = Math.Clamp(value, RevealAutoHideMinSeconds, RevealAutoHideMaxSeconds);
    } = RevealAutoHideDefaultSeconds;

    public const int AuditRetentionMinDays = 30;
    public const int AuditRetentionMaxDays = 3650;
    public const int AuditRetentionDefaultDays = 365;

    /// <summary>How many days audit log entries are kept. Clamped like <see cref="RevealAutoHideSeconds"/>.</summary>
    public int AuditRetentionDays
    {
        get;
        set => field = Math.Clamp(value, AuditRetentionMinDays, AuditRetentionMaxDays);
    } = AuditRetentionDefaultDays;
}
