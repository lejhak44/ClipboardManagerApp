using System.IO;
using System.Security.Cryptography;
using System.Text;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

public sealed class AuditServiceTests : IDisposable
{
    private static readonly DateTimeOffset Now = new(2026, 12, 9, 8, 0, 0, TimeSpan.Zero);

    private readonly TempDir _dir = new();
    private readonly byte[] _key = RandomNumberGenerator.GetBytes(32);
    private string LogPath => _dir.File("audit.dat");

    public void Dispose() => _dir.Dispose();

    private AuditService NewService() => new(LogPath, () => Now);

    private static AuditEntry Edit(string name, string oldValue, string newValue, DateTimeOffset? at = null) => new()
    {
        AtUtc = at ?? Now,
        Kind = AuditKind.Preset,
        Action = AuditAction.Edited,
        TargetId = Guid.NewGuid(),
        TargetName = name,
        Changes = [new(AuditChangeType.FieldValue, "Address", oldValue, newValue)],
    };

    [Fact]
    public void Entries_survive_closing_and_opening_again()
    {
        var log = NewService();
        Assert.Equal(AuditOpenResult.Opened, log.Open(_key));
        Assert.True(log.Record(Edit("Test Machine", "192.0.2.10", "192.0.2.20")));
        Assert.True(log.Record(new AuditEntry { AtUtc = Now, Kind = AuditKind.Security, Action = AuditAction.PinChanged }));
        log.Close();
        Assert.Empty(log.Entries);

        var reopened = NewService();
        Assert.Equal(AuditOpenResult.Opened, reopened.Open(_key));
        Assert.Equal(2, reopened.Entries.Count);
        Assert.Equal("Test Machine", reopened.Entries[0].TargetName);
        Assert.Equal("192.0.2.20", reopened.Entries[0].Changes[0].New);
        Assert.Equal(AuditAction.PinChanged, reopened.Entries[1].Action);
    }

    [Fact]
    public void The_file_contains_nothing_readable()
    {
        var log = NewService();
        log.Open(_key);
        log.Record(Edit("Test Machine", "192.0.2.10", "192.0.2.20"));
        log.Record(new AuditEntry
        {
            AtUtc = Now, Kind = AuditKind.Setting, Action = AuditAction.Changed, TargetName = "Theme",
            Changes = [new(AuditChangeType.Setting, "Theme", "Auto", "Dark")],
        });

        byte[] file = File.ReadAllBytes(LogPath);
        foreach (string text in new[] { "Test Machine", "192.0.2.10", "Address", "Theme", "FieldValue", "CMA1" })
        {
            Assert.False(file.AsSpan().IndexOf(Encoding.UTF8.GetBytes(text)) >= 0, $"UTF-8 '{text}' found in audit.dat");
            Assert.False(file.AsSpan().IndexOf(Encoding.Unicode.GetBytes(text)) >= 0, $"UTF-16 '{text}' found in audit.dat");
        }
    }

    [Fact]
    public void A_log_written_under_another_key_is_set_aside_and_a_new_one_started()
    {
        var log = NewService();
        log.Open(_key);
        log.Record(Edit("Old", "a", "b"));

        var other = NewService();
        Assert.Equal(AuditOpenResult.StartedOverDamaged, other.Open(RandomNumberGenerator.GetBytes(32)));

        Assert.Empty(other.Entries);
        Assert.NotNull(other.SetAsidePath);
        Assert.True(File.Exists(other.SetAsidePath));
        Assert.StartsWith(LogPath + ".damaged-", other.SetAsidePath);
        Assert.True(File.Exists(LogPath)); // the new, empty log
    }

    [Fact]
    public void A_damaged_file_is_set_aside_and_a_new_one_started()
    {
        File.WriteAllBytes(LogPath, RandomNumberGenerator.GetBytes(300));

        var log = NewService();
        Assert.Equal(AuditOpenResult.StartedOverDamaged, log.Open(_key));
        Assert.True(log.Record(Edit("Test Machine", "a", "b")));

        var reopened = NewService();
        Assert.Equal(AuditOpenResult.Opened, reopened.Open(_key));
        Assert.Single(reopened.Entries);
    }

    [Fact]
    public void Entries_recorded_while_closed_are_written_when_opened()
    {
        var log = NewService();
        Assert.True(log.Record(Edit("Before unlock", "a", "b")));
        Assert.Empty(log.Entries);
        Assert.False(File.Exists(LogPath));

        log.Open(_key);
        Assert.Equal("Before unlock", Assert.Single(log.Entries).TargetName);

        var reopened = NewService();
        reopened.Open(_key);
        Assert.Single(reopened.Entries);
    }

    [Fact]
    public void Entries_recorded_while_closed_are_lost_if_never_opened()
    {
        var log = NewService();
        log.Record(Edit("Before unlock", "a", "b"));
        log.Close();
        log.Open(_key);
        Assert.Empty(log.Entries);
    }

    [Fact]
    public void Expired_entries_are_removed_when_opened_and_when_retention_is_lowered()
    {
        var log = NewService();
        log.Open(_key);
        log.Record(Edit("400 days ago", "a", "b", Now.AddDays(-400)));
        log.Record(Edit("100 days ago", "a", "b", Now.AddDays(-100)));
        log.Record(Edit("today", "a", "b"));
        log.Close();

        var reopened = NewService();
        reopened.Open(_key);
        Assert.Equal(["100 days ago", "today"], reopened.Entries.Select(e => e.TargetName));

        reopened.RetentionDays = 30;
        Assert.True(reopened.ApplyRetention());
        Assert.Equal(["today"], reopened.Entries.Select(e => e.TargetName));
    }

    [Fact]
    public void Record_returns_false_when_the_file_cannot_be_written_and_keeps_the_entry()
    {
        var log = NewService();
        log.Open(_key);
        Directory.CreateDirectory(LogPath + ".tmp"); // the temporary file can't be created

        Assert.False(log.Record(Edit("Test Machine", "a", "b")));
        Assert.Single(log.Entries);

        Directory.Delete(LogPath + ".tmp");
        Assert.True(log.Record(Edit("Next", "a", "b")));
        var reopened = NewService();
        reopened.Open(_key);
        Assert.Equal(2, reopened.Entries.Count);
    }

    [Fact]
    public void Delete_removes_the_log_and_set_aside_copies()
    {
        File.WriteAllBytes(LogPath, RandomNumberGenerator.GetBytes(300));
        var log = NewService();
        log.Open(_key); // sets the damaged file aside and starts a new log
        File.WriteAllText(_dir.File("vault.dat"), "not touched");

        log.Delete();

        Assert.Equal(["vault.dat"], Directory.GetFiles(_dir.Path).Select(Path.GetFileName));
        Assert.False(log.IsOpen);
    }

    [Fact]
    public void Saving_leaves_no_temporary_file_behind()
    {
        var log = NewService();
        log.Open(_key);
        log.Record(Edit("Test Machine", "a", "b"));

        Assert.Equal(["audit.dat"], Directory.GetFiles(_dir.Path).Select(Path.GetFileName));
    }
}
