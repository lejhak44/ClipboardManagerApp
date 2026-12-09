using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>
/// Stores <see cref="VaultData"/> in an encrypted file.
/// File layout (before DPAPI): "CMV1" | salt(16) | nonce(12) | tag(16) | AES-GCM ciphertext.
/// The key comes from the master PIN via PBKDF2-SHA256; the whole blob is then
/// wrapped with Windows DPAPI (CurrentUser) so the file is useless on another account/PC.
/// </summary>
public sealed class VaultService
{
    private static readonly byte[] Magic = "CMV1"u8.ToArray();
    private static readonly byte[] DpapiEntropy = "ClipboardManager.Vault.v1"u8.ToArray();
    private const int Iterations = 600_000;
    private const int SaltSize = 16;
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int KeySize = 32;
    private static readonly int HeaderSize = Magic.Length + SaltSize + NonceSize + TagSize;

    private byte[]? _key;
    private byte[]? _salt;

    public VaultService(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(AppPaths.DataDir, "vault.dat");
    }

    public string FilePath { get; }
    public VaultData Data { get; private set; } = new();
    public bool IsUnlocked => _key is not null;
    public bool VaultExists => File.Exists(FilePath);

    /// <summary>Creates a brand-new vault protected by <paramref name="pin"/>.</summary>
    public void Create(string pin, VaultData initialData)
    {
        _salt = RandomNumberGenerator.GetBytes(SaltSize);
        _key = DeriveKey(pin, _salt);
        Data = initialData;
        EnsureAuditKey();
        Save();
    }

    /// <summary>The key of the audit log, from inside the vault. Only available while unlocked.</summary>
    public byte[] AuditKey =>
        IsUnlocked && Data.AuditKey is { } key ? Convert.FromBase64String(key) : throw new InvalidOperationException("The vault is locked.");

    /// <returns>True when a key had to be made (a new vault, or one saved before the audit log existed).</returns>
    private bool EnsureAuditKey()
    {
        if (Data.AuditKey is { Length: > 0 }) return false;
        Data.AuditKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(KeySize));
        return true;
    }

    /// <summary>
    /// Returns false when the PIN is wrong. Throws <see cref="VaultException"/> if the file belongs to
    /// another Windows account or is damaged, and I/O exceptions if it can't be read at all.
    /// </summary>
    public bool TryUnlock(string pin)
    {
        byte[] blob;
        try
        {
            blob = ProtectedData.Unprotect(File.ReadAllBytes(FilePath), DpapiEntropy, DataProtectionScope.CurrentUser);
        }
        catch (CryptographicException ex)
        {
            throw new VaultException(VaultError.WrongAccount, ex);
        }

        if (blob.Length < HeaderSize || !blob.AsSpan(0, Magic.Length).SequenceEqual(Magic))
            throw new VaultException(VaultError.Damaged);

        int pos = Magic.Length;
        byte[] salt = blob.AsSpan(pos, SaltSize).ToArray(); pos += SaltSize;
        ReadOnlySpan<byte> nonce = blob.AsSpan(pos, NonceSize); pos += NonceSize;
        ReadOnlySpan<byte> tag = blob.AsSpan(pos, TagSize); pos += TagSize;
        ReadOnlySpan<byte> cipher = blob.AsSpan(pos);

        byte[] key = DeriveKey(pin, salt);
        byte[] plain = new byte[cipher.Length];
        try
        {
            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(nonce, cipher, tag, plain);
        }
        catch (CryptographicException)
        {
            CryptographicOperations.ZeroMemory(key);
            return false; // wrong PIN (authentication tag mismatch)
        }

        try
        {
            Data = JsonSerializer.Deserialize<VaultData>(plain) ?? new VaultData();
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
        }

        _key = key;
        _salt = salt;
        if (EnsureAuditKey()) Save(); // first unlock after upgrading: keep the new key, or the log would be lost
        return true;
    }

    public void Save()
    {
        if (_key is null || _salt is null)
            throw new InvalidOperationException("The vault is locked.");

        byte[] plain = JsonSerializer.SerializeToUtf8Bytes(Data);
        byte[] nonce = RandomNumberGenerator.GetBytes(NonceSize);
        byte[] tag = new byte[TagSize];
        byte[] cipher = new byte[plain.Length];
        try
        {
            using var aes = new AesGcm(_key, TagSize);
            aes.Encrypt(nonce, plain, cipher, tag);
        }
        finally
        {
            CryptographicOperations.ZeroMemory(plain);
        }

        byte[] blob = new byte[HeaderSize + cipher.Length];
        int pos = 0;
        Magic.CopyTo(blob, pos); pos += Magic.Length;
        _salt.CopyTo(blob, pos); pos += SaltSize;
        nonce.CopyTo(blob, pos); pos += NonceSize;
        tag.CopyTo(blob, pos); pos += TagSize;
        cipher.CopyTo(blob, pos);

        byte[] protectedBlob = ProtectedData.Protect(blob, DpapiEntropy, DataProtectionScope.CurrentUser);

        // Write to a temp file first so a crash mid-write never corrupts the vault.
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string tmp = FilePath + ".tmp";
        File.WriteAllBytes(tmp, protectedBlob);
        File.Move(tmp, FilePath, overwrite: true);
    }

    public bool VerifyPin(string pin)
    {
        if (_key is null || _salt is null) return false;
        byte[] candidate = DeriveKey(pin, _salt);
        bool ok = CryptographicOperations.FixedTimeEquals(candidate, _key);
        CryptographicOperations.ZeroMemory(candidate);
        return ok;
    }

    public void ChangePin(string newPin)
    {
        if (!IsUnlocked) throw new InvalidOperationException("The vault is locked.");
        byte[] oldKey = _key!;
        _salt = RandomNumberGenerator.GetBytes(SaltSize);
        _key = DeriveKey(newPin, _salt);
        CryptographicOperations.ZeroMemory(oldKey);
        Save();
    }

    public void Lock()
    {
        if (_key is not null) CryptographicOperations.ZeroMemory(_key);
        _key = null;
        _salt = null;
        Data = new VaultData();
    }

    /// <summary>Deletes the vault (used for "forgot PIN"). All saved data is lost.</summary>
    public void Reset()
    {
        Lock();
        if (File.Exists(FilePath)) File.Delete(FilePath);
    }

    private static byte[] DeriveKey(string pin, byte[] salt) =>
        Rfc2898DeriveBytes.Pbkdf2(pin, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
}
