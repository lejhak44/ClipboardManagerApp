using System.Globalization;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

/// <summary>The audit log's text in English, built from the real en.xaml.</summary>
public sealed class AuditTextTests : IDisposable
{
    private static readonly Dictionary<string, string> English = RepoFiles.LoadLanguage(LocalizationService.English);
    private static readonly AuditText Text = new(key => English.TryGetValue(key, out var value) ? value : $"<missing {key}>");

    private readonly CultureInfo _culture = CultureInfo.CurrentCulture;

    public AuditTextTests() => CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US"); // "100%", not "100 %"

    public void Dispose() => CultureInfo.CurrentCulture = _culture;

    private static AuditEntry Entry(AuditKind kind, AuditAction action, string name = "", params AuditChange[] changes) =>
        new() { Kind = kind, Action = action, TargetName = name, Changes = changes.ToList() };

    private static AuditEntry Setting(string key, string old, string @new) =>
        Entry(AuditKind.Setting, AuditAction.Changed, key, new AuditChange(AuditChangeType.Setting, key, old, @new));

    [Theory]
    [InlineData(AuditKind.Preset, AuditAction.Created, "Preset created")]
    [InlineData(AuditKind.Preset, AuditAction.Edited, "Preset edited")]
    [InlineData(AuditKind.Preset, AuditAction.Deleted, "Preset deleted")]
    [InlineData(AuditKind.Group, AuditAction.Created, "Group created")]
    [InlineData(AuditKind.Group, AuditAction.Renamed, "Group renamed")]
    [InlineData(AuditKind.Group, AuditAction.Deleted, "Group deleted")]
    [InlineData(AuditKind.Setting, AuditAction.Changed, "Setting changed")]
    [InlineData(AuditKind.Security, AuditAction.VaultCreated, "Vault created")]
    [InlineData(AuditKind.Security, AuditAction.PinChanged, "Master PIN changed")]
    public void Each_action_has_a_title(AuditKind kind, AuditAction action, string expected)
    {
        Assert.Equal(expected, Text.Title(Entry(kind, action)));
    }

    [Fact]
    public void An_edited_preset_lists_each_change()
    {
        var entry = Entry(AuditKind.Preset, AuditAction.Edited, "Test Machine",
            new(AuditChangeType.Name, null, "Test PC", "Test Machine"),
            new(AuditChangeType.Color, null, "#2563EB", "#DC2626"),
            new(AuditChangeType.Notes, null, "", "rack 3"),
            new(AuditChangeType.Group, null, "Work", "Remote Desktop"),
            new(AuditChangeType.FieldRemoved, "Port", Old: "3389"),
            new(AuditChangeType.FieldRemoved, "PIN"),
            new(AuditChangeType.FieldAdded, "User", New: "admin"),
            new(AuditChangeType.FieldAdded, "Token"),
            new(AuditChangeType.FieldLabel, "Host", "Address", "Host"),
            new(AuditChangeType.FieldValue, "Host", "192.0.2.10", "192.0.2.20"),
            new(AuditChangeType.FieldValue, "Password"),
            new(AuditChangeType.FieldHidden, "Code", "false", "true"),
            new(AuditChangeType.FieldHidden, "Hint", "true", "false"),
            new(AuditChangeType.FieldsReordered));

        Assert.Equal(
            [
                "Name: Test PC → Test Machine",
                "Color: #2563EB → #DC2626",
                "Notes: (empty) → rack 3",
                "Group: Work → Remote Desktop",
                "Field removed: Port = 3389",
                "Field removed: PIN (hidden)",
                "Field added: User = admin",
                "Field added: Token (hidden)",
                "Field renamed: Address → Host",
                "Host: 192.0.2.10 → 192.0.2.20",
                "Password: value changed",
                "Code: now hidden",
                "Hint: no longer hidden",
                "Fields reordered",
            ],
            Text.Lines(entry));
        Assert.Equal("Test Machine", Text.Name(entry));
    }

    [Fact]
    public void Moving_into_or_out_of_a_group_shows_no_group_on_the_other_side()
    {
        var entry = Entry(AuditKind.Preset, AuditAction.Edited, "A",
            new(AuditChangeType.Group, null, null, "Work"),
            new(AuditChangeType.Group, null, "Work", null));

        Assert.Equal(["Group: (no group) → Work", "Group: Work → (no group)"], Text.Lines(entry));
    }

    [Fact]
    public void A_created_or_deleted_preset_lists_its_contents()
    {
        AuditChange[] created =
        [
            new(AuditChangeType.Group, New: "Work"),
            new(AuditChangeType.Notes, New: "rack 3"),
            new(AuditChangeType.Field, "Address", New: "192.0.2.10"),
            new(AuditChangeType.HiddenField, "Password"),
        ];
        string[] expected = ["Group: Work", "Notes: rack 3", "Address: 192.0.2.10", "Password: (hidden)"];

        Assert.Equal(expected, Text.Lines(Entry(AuditKind.Preset, AuditAction.Created, "Test Machine", created)));

        var deleted = created.Select(c => c with { Old = c.New, New = null }).ToArray();
        Assert.Equal(expected, Text.Lines(Entry(AuditKind.Preset, AuditAction.Deleted, "Test Machine", deleted)));
    }

    [Fact]
    public void Group_rename_and_delete()
    {
        Assert.Equal(["Name: Work → Work Servers"],
            Text.Lines(Entry(AuditKind.Group, AuditAction.Renamed, "Work Servers", new AuditChange(AuditChangeType.Name, null, "Work", "Work Servers"))));
        Assert.Equal(["Left without a group: Test Machine"],
            Text.Lines(Entry(AuditKind.Group, AuditAction.Deleted, "Remote Desktop", new AuditChange(AuditChangeType.PresetUngrouped, "Test Machine"))));
    }

    [Theory]
    [InlineData(AuditSettingKey.Theme, "Auto", "Dark", "Theme: Auto → Dark")]
    [InlineData(AuditSettingKey.Language, "auto", "fil", "Language: Automatic → Filipino")]
    [InlineData(AuditSettingKey.Language, "fil", "en", "Language: Filipino → English")]
    [InlineData(AuditSettingKey.UiScale, "1", "1.5", "Display size: Normal (100%) → Largest (150%)")]
    [InlineData(AuditSettingKey.AlwaysOnTop, "false", "true", "Always on top: Off → On")]
    [InlineData(AuditSettingKey.StartWithWindows, "true", "false", "Start with Windows: On → Off")]
    [InlineData(AuditSettingKey.RevealAutoHide, "true", "false", "Hide revealed values again: On → Off")]
    [InlineData(AuditSettingKey.RevealAutoHideSeconds, "30", "60", "Auto-hide time: 30 seconds → 60 seconds")]
    [InlineData(AuditSettingKey.AuditRetentionDays, "365", "30", "Audit log retention: 365 days → 30 days")]
    public void Setting_changes_show_names_and_values_as_the_user_knows_them(string key, string old, string @new, string expected)
    {
        var entry = Setting(key, old, @new);

        Assert.Equal([expected], Text.Lines(entry));
        Assert.Equal(expected, Text.Summary(entry));
        Assert.Equal(expected[..expected.IndexOf(':')], Text.Name(entry));
    }

    [Fact]
    public void Vault_events_have_no_name_and_no_details()
    {
        var entry = Entry(AuditKind.Security, AuditAction.PinChanged);
        Assert.Equal("", Text.Name(entry));
        Assert.Equal("", Text.Summary(entry));
    }

    [Fact]
    public void The_summary_joins_all_changes_on_one_line()
    {
        var entry = Entry(AuditKind.Preset, AuditAction.Edited, "A",
            new(AuditChangeType.Name, null, "A", "B"), new(AuditChangeType.FieldsReordered));
        Assert.Equal("Name: A → B  ·  Fields reordered", Text.Summary(entry));
    }

    [Fact]
    public void Every_language_has_the_keys_built_from_codes()
    {
        foreach (var (code, _) in LocalizationService.Languages)
        {
            var language = RepoFiles.LoadLanguage(code);
            var missing = AuditText.AllKeys().Where(k => !language.ContainsKey(k)).ToList();
            Assert.True(missing.Count == 0, $"{code}.xaml is missing: {string.Join(", ", missing)}");
        }
    }
}
