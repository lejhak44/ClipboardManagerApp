using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>How opening the audit log went.</summary>
public enum AuditOpenResult
{
    /// <summary>The log was read, or there was none yet and a new one was started.</summary>
    Opened,

    /// <summary>The file couldn't be read with this key: it was kept under <see cref="AuditService.SetAsidePath"/> and a new log started.</summary>
    StartedOverDamaged,
}

/// <summary>
/// The audit log in <c>audit.dat</c> next to the vault, encrypted with <see cref="SealedFile"/> under the key kept in
/// the vault. The log never stands in the way of the vault: it can't be opened → it's set aside and a new one starts;
/// it can't be written → <see cref="Record"/> returns false and the caller only tells the user.
/// </summary>
public sealed class AuditService
{
    private static readonly byte[] Magic = "CMA1"u8.ToArray();
    private static readonly byte[] DpapiEntropy = "ClipboardManager.Audit.v1"u8.ToArray();

    public const int DefaultRetentionDays = 365;

    private readonly Func<DateTimeOffset> _now;
    private readonly List<AuditEntry> _entries = [];   // oldest first
    private readonly List<AuditEntry> _queue = [];     // recorded while locked
    private byte[]? _key;

    public AuditService(string? filePath = null, Func<DateTimeOffset>? clock = null)
    {
        FilePath = filePath ?? Path.Combine(AppPaths.DataDir, "audit.dat");
        _now = clock ?? (() => DateTimeOffset.UtcNow);
    }

    public string FilePath { get; }
    public bool IsOpen => _key is not null;

    /// <summary>Where a log that couldn't be opened was moved to; null when that hasn't happened.</summary>
    public string? SetAsidePath { get; private set; }

    /// <summary>Days entries are kept. Applied when the log is opened and on every save.</summary>
    public int RetentionDays { get; set; } = DefaultRetentionDays;

    /// <summary>Oldest first. Empty while closed.</summary>
    public IReadOnlyList<AuditEntry> Entries => _entries;

    /// <summary>Raised after the entries changed (a new record, retention, open or close), for an open viewer.</summary>
    public event Action? Changed;

    /// <summary>
    /// Reads the log with <paramref name="key"/>, removes expired entries, adds what was recorded while locked, and saves.
    /// </summary>
    public AuditOpenResult Open(byte[] key)
    {
        _key = (byte[])key.Clone();
        _entries.Clear();
        var result = AuditOpenResult.Opened;

        if (File.Exists(FilePath))
        {
            List<AuditEntry>? loaded = null;
            try
            {
                if (SealedFile.TryRead(FilePath, _key, Magic, DpapiEntropy, out byte[] plain))
                    loaded = JsonSerializer.Deserialize<List<AuditEntry>>(plain);
            }
            catch (Exception ex) when (ex is JsonException or IOException or UnauthorizedAccessException) { }

            if (loaded is null)
            {
                SetAside();
                result = AuditOpenResult.StartedOverDamaged;
            }
            else
            {
                _entries.AddRange(loaded);
            }
        }

        foreach (var entry in _queue) AuditEntries.Append(_entries, entry);
        _queue.Clear();
        TrySave();
        Changed?.Invoke();
        return result;
    }

    /// <summary>
    /// Adds an entry. While closed it waits in memory until <see cref="Open"/> (and is lost if the app exits first).
    /// </summary>
    /// <returns>False when the log couldn't be written; the entry stays in memory and goes out with the next save.</returns>
    public bool Record(AuditEntry entry)
    {
        if (!IsOpen)
        {
            AuditEntries.Append(_queue, entry);
            return true;
        }
        AuditEntries.Append(_entries, entry);
        bool saved = TrySave();
        Changed?.Invoke();
        return saved;
    }

    /// <summary>Applies a changed <see cref="RetentionDays"/> now instead of at the next save.</summary>
    public bool ApplyRetention()
    {
        if (!IsOpen) return true;
        bool saved = TrySave();
        Changed?.Invoke();
        return saved;
    }

    /// <summary>Forgets the key and the entries (on exit).</summary>
    public void Close()
    {
        if (_key is not null) CryptographicOperations.ZeroMemory(_key);
        _key = null;
        _entries.Clear();
        _queue.Clear();
        Changed?.Invoke();
    }

    /// <summary>For "forgot PIN": the log can't be read without the old vault, so it goes with it, set-aside copies too.</summary>
    public void Delete()
    {
        Close();
        string dir = Path.GetDirectoryName(FilePath)!;
        if (!Directory.Exists(dir)) return;
        string name = Path.GetFileName(FilePath);
        foreach (string file in Directory.EnumerateFiles(dir, name + "*"))
            File.Delete(file); // audit.dat, audit.dat.tmp and audit.dat.damaged-*
    }

    private bool TrySave()
    {
        if (_key is null) return false;
        AuditEntries.RemoveOlderThan(_entries, RetentionDays, _now());
        try
        {
            SealedFile.Write(FilePath, JsonSerializer.SerializeToUtf8Bytes(_entries), _key, Magic, DpapiEntropy);
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or CryptographicException)
        {
            return false;
        }
    }

    private void SetAside()
    {
        string stamp = _now().ToLocalTime().ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
        string target = $"{FilePath}.damaged-{stamp}";
        try
        {
            File.Move(FilePath, target, overwrite: true);
            SetAsidePath = target;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            SetAsidePath = null; // couldn't move it: the next save writes a fresh log over it
        }
    }
}
