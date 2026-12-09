using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public class AuditEntriesTests
{
    private static readonly DateTimeOffset T0 = new(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

    private static AuditEntry Setting(string key, string old, string @new, double atSeconds) => new()
    {
        AtUtc = T0.AddSeconds(atSeconds),
        Kind = AuditKind.Setting,
        Action = AuditAction.Changed,
        TargetName = key,
        Changes = [new(AuditChangeType.Setting, key, old, @new)],
    };

    private static List<AuditEntry> AppendAll(params AuditEntry[] entries)
    {
        var list = new List<AuditEntry>();
        foreach (var e in entries) AuditEntries.Append(list, e);
        return list;
    }

    [Fact]
    public void The_same_setting_within_10_seconds_becomes_one_change_from_the_first_old_to_the_latest_new()
    {
        var list = AppendAll(
            Setting("UiScale", "1", "1.15", 0),
            Setting("UiScale", "1.15", "1.3", 1),
            Setting("UiScale", "1.3", "1.5", 9));

        var entry = Assert.Single(list);
        Assert.Equal(new AuditChange(AuditChangeType.Setting, "UiScale", "1", "1.5"), Assert.Single(entry.Changes));
        Assert.Equal(T0.AddSeconds(9), entry.AtUtc);
    }

    [Fact]
    public void Changes_more_than_10_seconds_apart_stay_separate()
    {
        var list = AppendAll(Setting("UiScale", "1", "1.15", 0), Setting("UiScale", "1.15", "1.3", 11));
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void Different_settings_are_not_merged()
    {
        var list = AppendAll(Setting("Theme", "Auto", "Dark", 0), Setting("UiScale", "1", "1.15", 1));
        Assert.Equal(2, list.Count);
    }

    [Fact]
    public void A_setting_changed_back_within_10_seconds_leaves_no_entry()
    {
        var list = AppendAll(
            Setting("Theme", "Auto", "Dark", 0),
            Setting("Theme", "Dark", "Light", 2),
            Setting("Theme", "Light", "Auto", 4));

        Assert.Empty(list);
    }

    [Fact]
    public void Only_the_newest_entry_is_merged_into()
    {
        var preset = new AuditEntry { AtUtc = T0.AddSeconds(1), Kind = AuditKind.Preset, Action = AuditAction.Created };
        var list = AppendAll(Setting("Theme", "Auto", "Dark", 0), preset, Setting("Theme", "Dark", "Light", 2));

        Assert.Equal(3, list.Count);
    }

    [Fact]
    public void Retention_removes_only_entries_older_than_the_limit()
    {
        var now = T0;
        var list = new List<AuditEntry>
        {
            new() { AtUtc = now.AddDays(-400) },
            new() { AtUtc = now.AddDays(-364) },
            new() { AtUtc = now },
        };

        Assert.True(AuditEntries.RemoveOlderThan(list, 365, now));
        Assert.Equal([now.AddDays(-364), now], list.Select(e => e.AtUtc));
        Assert.False(AuditEntries.RemoveOlderThan(list, 365, now));
    }
}
