using System.IO;
using System.Security.Cryptography;

namespace ClipboardManager.Services;

/// <summary>
/// A small encrypted file: <c>magic | nonce(12) | tag(16) | AES-GCM ciphertext</c> under a 32-byte key, wrapped with
/// Windows DPAPI (CurrentUser), like the vault but without a PIN-derived key. Used for the audit log, so the vault's
/// own code stays untouched.
/// </summary>
public static class SealedFile
{
    private const int NonceSize = 12;
    private const int TagSize = 16;

    /// <summary>Encrypts and writes through a temporary file, so a crash mid-write never leaves half a file.</summary>
    public static void Write(string path, ReadOnlySpan<byte> plain, byte[] key, byte[] magic, byte[] entropy)
    {
        byte[] blob = new byte[magic.Length + NonceSize + TagSize + plain.Length];
        magic.CopyTo(blob, 0);
        var nonce = blob.AsSpan(magic.Length, NonceSize);
        var tag = blob.AsSpan(magic.Length + NonceSize, TagSize);
        var cipher = blob.AsSpan(magic.Length + NonceSize + TagSize);
        RandomNumberGenerator.Fill(nonce);
        using (var aes = new AesGcm(key, TagSize)) aes.Encrypt(nonce, plain, cipher, tag);

        byte[] protectedBlob = ProtectedData.Protect(blob, entropy, DataProtectionScope.CurrentUser);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        string tmp = path + ".tmp";
        File.WriteAllBytes(tmp, protectedBlob);
        File.Move(tmp, path, overwrite: true);
    }

    /// <summary>
    /// Reads and decrypts. Returns false when the file was written for another Windows account, under another key,
    /// or is damaged; these can't be told apart on purpose. I/O errors are thrown.
    /// </summary>
    public static bool TryRead(string path, byte[] key, byte[] magic, byte[] entropy, out byte[] plain)
    {
        plain = [];
        byte[] blob;
        try
        {
            blob = ProtectedData.Unprotect(File.ReadAllBytes(path), entropy, DataProtectionScope.CurrentUser);
        }
        catch (CryptographicException)
        {
            return false;
        }

        if (blob.Length < magic.Length + NonceSize + TagSize || !blob.AsSpan(0, magic.Length).SequenceEqual(magic))
            return false;

        var nonce = blob.AsSpan(magic.Length, NonceSize);
        var tag = blob.AsSpan(magic.Length + NonceSize, TagSize);
        var cipher = blob.AsSpan(magic.Length + NonceSize + TagSize);
        byte[] result = new byte[cipher.Length];
        try
        {
            using var aes = new AesGcm(key, TagSize);
            aes.Decrypt(nonce, cipher, tag, result);
        }
        catch (CryptographicException)
        {
            return false;
        }
        plain = result;
        return true;
    }
}
