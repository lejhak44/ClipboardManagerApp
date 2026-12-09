using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>Pure rules for the list of audit entries (oldest first): adding with merging, and retention.</summary>
public static class AuditEntries
{
    /// <summary>
    /// Changes to the same setting this close together are one change: Ctrl+mouse wheel can step the display size
    /// several times a second, and the user only means "from where it was to where it ended up".
    /// </summary>
    public static readonly TimeSpan SettingMergeWindow = TimeSpan.FromSeconds(10);

    /// <summary>
    /// Adds <paramref name="entry"/> at the end. A setting change that follows a change of the same setting within
    /// <see cref="SettingMergeWindow"/> replaces it, keeping the first old value and the newest new value and time;
    /// if those are equal the setting is back where it started and both are dropped.
    /// </summary>
    public static void Append(List<AuditEntry> entries, AuditEntry entry)
    {
        if (entries.Count > 0 && entries[^1] is var last && IsSameSettingSoonAfter(last, entry))
        {
            entries.RemoveAt(entries.Count - 1);
            var first = last.Changes[0];
            var latest = entry.Changes[0];
            if (first.Old == latest.New) return;
            entry = entry with { Changes = [latest with { Old = first.Old }] };
        }
        entries.Add(entry);
    }

    /// <summary>Removes entries recorded before <paramref name="now"/> minus <paramref name="days"/>.</summary>
    /// <returns>True when something was removed.</returns>
    public static bool RemoveOlderThan(List<AuditEntry> entries, int days, DateTimeOffset now)
    {
        var cutoff = now - TimeSpan.FromDays(days);
        return entries.RemoveAll(e => e.AtUtc < cutoff) > 0;
    }

    private static bool IsSameSettingSoonAfter(AuditEntry last, AuditEntry next) =>
        last.Kind == AuditKind.Setting && next.Kind == AuditKind.Setting
        && last.TargetName == next.TargetName
        && last.Changes.Count == 1 && next.Changes.Count == 1
        && next.AtUtc >= last.AtUtc && next.AtUtc - last.AtUtc <= SettingMergeWindow;
}
