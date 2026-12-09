using System.IO;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public sealed class SettingsServiceTests : IDisposable
{
    private readonly TempDir _dir = new();
    private string SettingsPath => _dir.File("settings.json");

    public void Dispose() => _dir.Dispose();

    [Fact]
    public void Missing_file_gives_defaults_and_IsNew()
    {
        var settings = new SettingsService(SettingsPath);

        Assert.True(settings.IsNew);
        Assert.Equal(AppTheme.Auto, settings.Current.Theme);
        Assert.Equal(1.0, settings.Current.UiScale);
        Assert.False(settings.Current.AlwaysOnTop);
        Assert.Null(settings.Current.WindowLeft);
        Assert.Null(settings.Current.LastPresetId);
    }

    [Fact]
    public void Saved_preferences_load_back_unchanged()
    {
        var presetId = Guid.NewGuid();
        var groupId = Guid.NewGuid();
        var first = new SettingsService(SettingsPath);
        first.Current.Theme = AppTheme.Dark;
        first.Current.UiScale = 1.3;
        first.Current.AlwaysOnTop = true;
        first.Current.WindowLeft = 10;
        first.Current.WindowTop = 20;
        first.Current.WindowWidth = 800;
        first.Current.WindowHeight = 600;
        first.Current.WindowMaximized = true;
        first.Current.LastPresetId = presetId;
        first.Current.LastGroupId = groupId;
        first.Current.TrayHintShown = true;
        first.Current.SideMenuWidth = 220;
        first.Current.PresetListWidth = 340;
        first.Current.Windows["HelpWindow"] = new WindowPlacement(3, 4, 900, 600, true);
        first.Save();

        var second = new SettingsService(SettingsPath);

        Assert.False(second.IsNew);
        Assert.Equal(AppTheme.Dark, second.Current.Theme);
        Assert.Equal(1.3, second.Current.UiScale);
        Assert.True(second.Current.AlwaysOnTop);
        Assert.Equal(10, second.Current.WindowLeft);
        Assert.Equal(20, second.Current.WindowTop);
        Assert.Equal(800, second.Current.WindowWidth);
        Assert.Equal(600, second.Current.WindowHeight);
        Assert.True(second.Current.WindowMaximized);
        Assert.Equal(presetId, second.Current.LastPresetId);
        Assert.Equal(groupId, second.Current.LastGroupId);
        Assert.True(second.Current.TrayHintShown);
        Assert.Equal(220, second.Current.SideMenuWidth);
        Assert.Equal(340, second.Current.PresetListWidth);
        Assert.Equal(new WindowPlacement(3, 4, 900, 600, true), second.Current.Windows["HelpWindow"]);
    }

    [Fact]
    public void Settings_from_older_versions_without_a_language_load_as_Automatic()
    {
        File.WriteAllText(SettingsPath, """{ "Theme": "Dark", "UiScale": 1.15, "TrayHintShown": true }""");

        var settings = new SettingsService(SettingsPath);

        Assert.Null(settings.Current.Language);
        Assert.Null(settings.Current.SideMenuWidth);
        Assert.Empty(settings.Current.Windows);
        Assert.False(settings.Current.WelcomeShown);   // existing users aren't welcomed unless they create a new vault
        Assert.Equal(AppTheme.Dark, settings.Current.Theme);
        Assert.Equal(1.15, settings.Current.UiScale);
    }

    [Fact]
    public void Welcome_flag_round_trips()
    {
        var first = new SettingsService(SettingsPath);
        first.Current.WelcomeShown = true;
        first.Save();

        Assert.True(new SettingsService(SettingsPath).Current.WelcomeShown);
    }

    [Fact]
    public void Language_choice_round_trips()
    {
        var first = new SettingsService(SettingsPath);
        first.Current.Language = "fil";
        first.Save();

        Assert.Equal("fil", new SettingsService(SettingsPath).Current.Language);
    }

    [Fact]
    public void Theme_is_stored_as_readable_text()
    {
        var settings = new SettingsService(SettingsPath);
        settings.Current.Theme = AppTheme.Light;
        settings.Save();

        Assert.Contains("\"Light\"", File.ReadAllText(SettingsPath));
    }

    [Fact]
    public void Damaged_file_falls_back_to_defaults()
    {
        File.WriteAllText(SettingsPath, "{ this is not json");

        var settings = new SettingsService(SettingsPath);

        Assert.False(settings.IsNew);
        Assert.Equal(AppTheme.Auto, settings.Current.Theme);
        Assert.Equal(1.0, settings.Current.UiScale);
    }

    [Fact]
    public void Auto_hide_defaults_to_on_with_30_seconds()
    {
        var settings = new SettingsService(SettingsPath);

        Assert.True(settings.Current.RevealAutoHide);
        Assert.Equal(30, settings.Current.RevealAutoHideSeconds);
    }

    [Fact]
    public void Older_file_without_auto_hide_values_gets_the_defaults()
    {
        File.WriteAllText(SettingsPath, """{ "Theme": "Dark", "UiScale": 1.15 }""");

        var settings = new SettingsService(SettingsPath);

        Assert.Equal(AppTheme.Dark, settings.Current.Theme);
        Assert.True(settings.Current.RevealAutoHide);
        Assert.Equal(30, settings.Current.RevealAutoHideSeconds);
    }

    [Fact]
    public void Auto_hide_values_load_back_unchanged()
    {
        var first = new SettingsService(SettingsPath);
        first.Current.RevealAutoHide = false;
        first.Current.RevealAutoHideSeconds = 60;
        first.Save();

        var second = new SettingsService(SettingsPath);

        Assert.False(second.Current.RevealAutoHide);
        Assert.Equal(60, second.Current.RevealAutoHideSeconds);
    }

    [Theory]
    [InlineData(2, 5)]
    [InlineData(-10, 5)]
    [InlineData(1000, 300)]
    [InlineData(5, 5)]
    [InlineData(300, 300)]
    public void Auto_hide_seconds_out_of_range_in_the_file_load_as_the_nearest_limit(int saved, int expected)
    {
        File.WriteAllText(SettingsPath, $$"""{ "RevealAutoHideSeconds": {{saved}} }""");

        Assert.Equal(expected, new SettingsService(SettingsPath).Current.RevealAutoHideSeconds);
    }

    [Fact]
    public void Audit_retention_defaults_to_365_days_also_for_an_older_file()
    {
        Assert.Equal(365, new SettingsService(SettingsPath).Current.AuditRetentionDays);

        File.WriteAllText(SettingsPath, """{ "Theme": "Dark" }""");
        Assert.Equal(365, new SettingsService(SettingsPath).Current.AuditRetentionDays);
    }

    [Fact]
    public void Audit_retention_loads_back_unchanged()
    {
        var first = new SettingsService(SettingsPath);
        first.Current.AuditRetentionDays = 90;
        first.Save();

        Assert.Equal(90, new SettingsService(SettingsPath).Current.AuditRetentionDays);
    }

    [Theory]
    [InlineData(1, 30)]
    [InlineData(-5, 30)]
    [InlineData(99999, 3650)]
    [InlineData(30, 30)]
    [InlineData(3650, 3650)]
    public void Audit_retention_out_of_range_in_the_file_loads_as_the_nearest_limit(int saved, int expected)
    {
        File.WriteAllText(SettingsPath, $$"""{ "AuditRetentionDays": {{saved}} }""");

        Assert.Equal(expected, new SettingsService(SettingsPath).Current.AuditRetentionDays);
    }

    [Fact]
    public void Saving_leaves_no_temporary_file_behind()
    {
        var settings = new SettingsService(SettingsPath);
        settings.Save();
        settings.Save();

        Assert.Equal(new[] { "settings.json" }, Directory.GetFiles(_dir.Path).Select(Path.GetFileName));
    }
}
