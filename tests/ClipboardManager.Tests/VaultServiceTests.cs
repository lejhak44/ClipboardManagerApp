using System.IO;
using System.Security.Cryptography;
using System.Text;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Tests;

/// <summary>
/// Uses the real key derivation (600,000 PBKDF2 iterations), so each unlock takes a moment.
/// Testing a weakened configuration would prove nothing about the shipped one.
/// </summary>
public sealed class VaultServiceTests : IDisposable
{
    private const string Pin = "1234";
    private const string SecretValue = "S3cret-Value-For-Tests!";

    // Must match VaultService's DPAPI entropy, to build files that pass the DPAPI layer.
    private static readonly byte[] DpapiEntropy = "ClipboardManager.Vault.v1"u8.ToArray();

    private readonly TempDir _dir = new();
    private string VaultPath => _dir.File("vault.dat");

    public void Dispose() => _dir.Dispose();

    private static VaultData SampleData() => new()
    {
        Presets =
        {
            new Preset
            {
                Name = "Test preset",
                Color = "#16A34A",
                Notes = "some notes",
                Fields = { new("Username", "alice", false), new("Password", SecretValue, true) },
            },
        },
    };

    private VaultService CreateVault(string pin = Pin)
    {
        var vault = new VaultService(VaultPath);
        vault.Create(pin, SampleData());
        return vault;
    }

    [Fact]
    public void Create_then_unlock_with_the_same_pin_restores_the_data()
    {
        CreateVault();

        var reopened = new VaultService(VaultPath);
        Assert.True(reopened.VaultExists);
        Assert.True(reopened.TryUnlock(Pin));
        Assert.True(reopened.IsUnlocked);

        var preset = Assert.Single(reopened.Data.Presets);
        Assert.Equal("Test preset", preset.Name);
        Assert.Equal("#16A34A", preset.Color);
        Assert.Equal("some notes", preset.Notes);
        Assert.Collection(preset.Fields,
            f => { Assert.Equal("Username", f.Label); Assert.Equal("alice", f.Value); Assert.False(f.IsSecret); },
            f => { Assert.Equal("Password", f.Label); Assert.Equal(SecretValue, f.Value); Assert.True(f.IsSecret); });
    }

    [Fact]
    public void Groups_survive_save_and_unlock()
    {
        var vault = CreateVault();
        var group = new PresetGroup { Name = "Banking" };
        vault.Data.Groups.Add(group);
        vault.Data.Presets[0].GroupId = group.Id;
        vault.Save();

        var reopened = new VaultService(VaultPath);
        Assert.True(reopened.TryUnlock(Pin));
        Assert.Equal("Banking", Assert.Single(reopened.Data.Groups).Name);
        Assert.Equal(group.Id, Assert.Single(reopened.Data.Presets).GroupId);
    }

    [Fact]
    public void Wrong_pin_returns_false_and_stays_locked()
    {
        CreateVault();

        var reopened = new VaultService(VaultPath);
        Assert.False(reopened.TryUnlock("9999"));
        Assert.False(reopened.IsUnlocked);
        Assert.Empty(reopened.Data.Presets);
    }

    [Fact]
    public void VerifyPin_accepts_only_the_current_pin()
    {
        var vault = CreateVault();

        Assert.True(vault.VerifyPin(Pin));
        Assert.False(vault.VerifyPin("12345"));
    }

    [Fact]
    public void ChangePin_makes_the_old_pin_fail_and_the_new_pin_work()
    {
        var vault = CreateVault();
        vault.ChangePin("new-passphrase");

        Assert.False(new VaultService(VaultPath).TryUnlock(Pin));

        var reopened = new VaultService(VaultPath);
        Assert.True(reopened.TryUnlock("new-passphrase"));
        Assert.Equal("Test preset", Assert.Single(reopened.Data.Presets).Name);
    }

    [Fact]
    public void A_new_vault_has_a_32_byte_audit_key_that_survives_unlock()
    {
        var vault = CreateVault();
        byte[] key = vault.AuditKey;

        Assert.Equal(32, key.Length);
        var reopened = new VaultService(VaultPath);
        Assert.True(reopened.TryUnlock(Pin));
        Assert.Equal(key, reopened.AuditKey);
    }

    [Fact]
    public void A_vault_without_an_audit_key_gets_one_at_unlock_and_keeps_it()
    {
        var vault = CreateVault();
        vault.Data.AuditKey = null; // as saved by a build from before the audit log
        vault.Save();

        var first = new VaultService(VaultPath);
        Assert.True(first.TryUnlock(Pin));
        byte[] key = first.AuditKey;
        Assert.Equal(32, key.Length);

        var second = new VaultService(VaultPath);
        Assert.True(second.TryUnlock(Pin));
        Assert.Equal(key, second.AuditKey);
    }

    [Fact]
    public void The_audit_key_survives_a_pin_change()
    {
        var vault = CreateVault();
        byte[] key = vault.AuditKey;
        vault.ChangePin("new-passphrase");

        var reopened = new VaultService(VaultPath);
        Assert.True(reopened.TryUnlock("new-passphrase"));
        Assert.Equal(key, reopened.AuditKey);
    }

    [Fact]
    public void The_audit_key_is_not_available_while_locked()
    {
        CreateVault();
        Assert.Throws<InvalidOperationException>(() => new VaultService(VaultPath).AuditKey);
    }

    [Fact]
    public void Reset_deletes_the_file_and_locks_the_vault()
    {
        var vault = CreateVault();
        vault.Reset();

        Assert.False(File.Exists(VaultPath));
        Assert.False(vault.VaultExists);
        Assert.False(vault.IsUnlocked);
    }

    [Fact]
    public void Save_while_locked_throws()
    {
        var vault = new VaultService(VaultPath);
        Assert.Throws<InvalidOperationException>(vault.Save);
    }

    [Fact]
    public void File_with_a_bad_header_throws_Damaged()
    {
        byte[] notAVault = Encoding.UTF8.GetBytes("this is not a vault file, just some text");
        File.WriteAllBytes(VaultPath, ProtectedData.Protect(notAVault, DpapiEntropy, DataProtectionScope.CurrentUser));

        var ex = Assert.Throws<VaultException>(() => new VaultService(VaultPath).TryUnlock(Pin));
        Assert.Equal(VaultError.Damaged, ex.Error);
    }

    [Fact]
    public void Too_short_file_throws_Damaged()
    {
        File.WriteAllBytes(VaultPath, ProtectedData.Protect("CMV1"u8.ToArray(), DpapiEntropy, DataProtectionScope.CurrentUser));

        var ex = Assert.Throws<VaultException>(() => new VaultService(VaultPath).TryUnlock(Pin));
        Assert.Equal(VaultError.Damaged, ex.Error);
    }

    [Fact]
    public void File_not_protected_for_this_windows_account_throws_WrongAccount()
    {
        // Bytes DPAPI can't unwrap look exactly like a vault made under another account or PC.
        File.WriteAllBytes(VaultPath, RandomNumberGenerator.GetBytes(256));

        var ex = Assert.Throws<VaultException>(() => new VaultService(VaultPath).TryUnlock(Pin));
        Assert.Equal(VaultError.WrongAccount, ex.Error);
    }

    [Fact]
    public void Saving_leaves_no_temporary_file_behind()
    {
        var vault = CreateVault();
        vault.Data.Presets[0].Name = "Renamed";
        vault.Save();

        Assert.Equal(new[] { "vault.dat" }, Directory.GetFiles(_dir.Path).Select(Path.GetFileName));
    }

    [Fact]
    public void Vault_file_contains_no_plaintext()
    {
        CreateVault();
        byte[] file = File.ReadAllBytes(VaultPath);

        foreach (string text in new[] { SecretValue, "alice", "Test preset", "Password", "CMV1" })
        {
            Assert.False(Contains(file, Encoding.UTF8.GetBytes(text)), $"UTF-8 '{text}' found in the vault file");
            Assert.False(Contains(file, Encoding.Unicode.GetBytes(text)), $"UTF-16 '{text}' found in the vault file");
        }
    }

    private static bool Contains(byte[] haystack, byte[] needle) => haystack.AsSpan().IndexOf(needle) >= 0;
}
