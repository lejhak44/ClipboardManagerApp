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

    public Guid? LastPresetId { get; set; }

    /// <summary>The group selected in the side menu; null means "All presets". Only the id: names stay in the vault.</summary>
    public Guid? LastGroupId { get; set; }
    public bool TrayHintShown { get; set; }

    /// <summary>True once Help has opened by itself after the first vault was created (it never does so again).</summary>
    public bool WelcomeShown { get; set; }

    /// <summary>Language code such as "en" or "fil"; null means Automatic (follow the Windows display language).</summary>
    public string? Language { get; set; }
}
