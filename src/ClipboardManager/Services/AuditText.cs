using System.Globalization;
using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>
/// Turns the codes stored in audit entries into text in the current language. Item names and field values are shown
/// as they were recorded. Takes the text lookup as a function so tests can use a language file without a running app.
/// </summary>
public sealed class AuditText(Func<string, string> text)
{
    /// <summary>Uses the app's active language.</summary>
    public static AuditText Current { get; } = new(Loc.T);

    private string T(string key) => text(key);
    private string F(string key, params object?[] args) => string.Format(CultureInfo.CurrentCulture, text(key), args);

    /// <summary>A symbol for the kind, shown in front of each entry.</summary>
    public static string Icon(AuditKind kind) => kind switch
    {
        AuditKind.Preset => "🔑",
        AuditKind.Group => "📁",
        AuditKind.Setting => "⚙",
        _ => "🛡",
    };

    /// <summary>E.g. "Preset edited", "Setting changed", "Master PIN changed".</summary>
    public string Title(AuditEntry entry) => T($"Audit.Action.{entry.Kind}.{entry.Action}");

    /// <summary>The item the entry is about: a preset or group name as recorded, a setting's name, or nothing.</summary>
    public string Name(AuditEntry entry) => entry.Kind switch
    {
        AuditKind.Setting => SettingName(entry.TargetName),
        AuditKind.Security => "",
        _ => entry.TargetName,
    };

    /// <summary>All changes on one line, for the list.</summary>
    public string Summary(AuditEntry entry) => string.Join("  ·  ", Lines(entry));

    /// <summary>One line per change, for the details pane.</summary>
    public IReadOnlyList<string> Lines(AuditEntry entry) =>
        entry.Changes.Select(c => Line(c, snapshot: entry.Action is AuditAction.Created or AuditAction.Deleted)).ToList();

    /// <param name="snapshot">True for the contents of a created or deleted preset, where each value is on one side only.</param>
    public string Line(AuditChange c, bool snapshot) => c.What switch
    {
        AuditChangeType.Name => F("Audit.Change.Name", c.Old, c.New),
        AuditChangeType.Color => F("Audit.Change.Color", c.Old, c.New),
        AuditChangeType.Notes when snapshot => F("Audit.Change.Notes.Value", c.Old ?? c.New),
        AuditChangeType.Notes => F("Audit.Change.Notes", OrEmpty(c.Old), OrEmpty(c.New)),
        AuditChangeType.Group when snapshot => F("Audit.Change.Group.Value", c.Old ?? c.New),
        AuditChangeType.Group => F("Audit.Change.Group", c.Old ?? T("Audit.NoGroup"), c.New ?? T("Audit.NoGroup")),
        AuditChangeType.FieldAdded when c.New is null => F("Audit.Change.FieldAdded.Hidden", c.Subject),
        AuditChangeType.FieldAdded => F("Audit.Change.FieldAdded", c.Subject, OrEmpty(c.New)),
        AuditChangeType.FieldRemoved when c.Old is null => F("Audit.Change.FieldRemoved.Hidden", c.Subject),
        AuditChangeType.FieldRemoved => F("Audit.Change.FieldRemoved", c.Subject, OrEmpty(c.Old)),
        AuditChangeType.FieldLabel => F("Audit.Change.FieldLabel", c.Old, c.New),
        AuditChangeType.FieldHidden => F(c.New == "true" ? "Audit.Change.FieldHidden.On" : "Audit.Change.FieldHidden.Off", c.Subject),
        AuditChangeType.FieldValue when c.Old is null && c.New is null => F("Audit.Change.FieldValue.Hidden", c.Subject),
        AuditChangeType.FieldValue => F("Audit.Change.FieldValue", c.Subject, OrEmpty(c.Old), OrEmpty(c.New)),
        AuditChangeType.FieldsReordered => T("Audit.Change.FieldsReordered"),
        AuditChangeType.Field => F("Audit.Change.Field", c.Subject, OrEmpty(c.New ?? c.Old)),
        AuditChangeType.HiddenField => F("Audit.Change.HiddenField", c.Subject),
        AuditChangeType.PresetUngrouped => F("Audit.Change.PresetUngrouped", c.Subject),
        AuditChangeType.Setting => F("Audit.Change.Setting", SettingName(c.Subject), SettingValue(c.Subject, c.Old), SettingValue(c.Subject, c.New)),
        _ => c.What.ToString(),
    };

    public string SettingName(string? key) => T($"Audit.Setting.{key}");

    /// <summary>A stored setting value (invariant form) as the user knows it.</summary>
    public string SettingValue(string? key, string? value)
    {
        if (value is null) return "?";
        switch (key)
        {
            case AuditSettingKey.Theme:
                return Enum.TryParse<AppTheme>(value, out var theme) ? Plain(T($"Theme.{theme}")) : value;
            case AuditSettingKey.Language:
                if (value == AuditSettingKey.AutomaticLanguage) return Plain(T("Settings.Language.Auto"));
                return LocalizationService.Languages.FirstOrDefault(l => l.Code == value).NativeName ?? value;
            case AuditSettingKey.UiScale:
                if (!double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double scale)) return value;
                string percent = scale.ToString("P0", CultureInfo.CurrentCulture);
                var level = UiScaleService.Levels.FirstOrDefault(l => l.Value == scale);
                return level.NameKey is null ? percent : $"{T(level.NameKey)} ({percent})";
            case AuditSettingKey.AlwaysOnTop or AuditSettingKey.StartWithWindows or AuditSettingKey.RevealAutoHide:
                return T(value == "true" ? "Audit.On" : "Audit.Off");
            case AuditSettingKey.RevealAutoHideSeconds:
                return F("Audit.Seconds", value);
            case AuditSettingKey.AuditRetentionDays:
                return F("Audit.Days", value);
            default:
                return value;
        }
    }

    /// <summary>Every text key this class can ask for, so a test can check that each language has them.</summary>
    public static IEnumerable<string> AllKeys()
    {
        var titles = new (AuditKind, AuditAction)[]
        {
            (AuditKind.Preset, AuditAction.Created), (AuditKind.Preset, AuditAction.Edited), (AuditKind.Preset, AuditAction.Deleted),
            (AuditKind.Group, AuditAction.Created), (AuditKind.Group, AuditAction.Renamed), (AuditKind.Group, AuditAction.Deleted),
            (AuditKind.Setting, AuditAction.Changed),
            (AuditKind.Security, AuditAction.VaultCreated), (AuditKind.Security, AuditAction.PinChanged),
        };
        foreach (var (kind, action) in titles) yield return $"Audit.Action.{kind}.{action}";

        foreach (var key in typeof(AuditSettingKey).GetFields()
                     .Where(f => f.IsLiteral && f.Name != nameof(AuditSettingKey.AutomaticLanguage))
                     .Select(f => (string)f.GetRawConstantValue()!))
            yield return $"Audit.Setting.{key}";

        foreach (var theme in Enum.GetValues<AppTheme>()) yield return $"Theme.{theme}";
    }

    private string OrEmpty(string? value) => string.IsNullOrEmpty(value) ? T("Audit.EmptyValue") : value;

    // "💻 Auto" → "Auto": the button labels reused here start with a symbol, which reads oddly inside a sentence.
    private static string Plain(string label) =>
        label.IndexOf(' ') is > 0 and var space && !label[..space].Any(char.IsLetterOrDigit) ? label[(space + 1)..] : label;
}
