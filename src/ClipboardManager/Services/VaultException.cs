namespace ClipboardManager.Services;

/// <summary>Why a vault file could not be opened (a wrong PIN is not an error: TryUnlock returns false).</summary>
public enum VaultError
{
    /// <summary>Windows DPAPI could not unwrap the file: it was made under another Windows account or on another PC.</summary>
    WrongAccount,

    /// <summary>The file is not a vault, or it is truncated or damaged.</summary>
    Damaged,
}

/// <summary>
/// Thrown by <see cref="VaultService.TryUnlock"/> when the file itself can't be read.
/// The UI turns <see cref="Error"/> into a message in the user's language.
/// </summary>
public sealed class VaultException : Exception
{
    public VaultException(VaultError error, Exception? innerException = null)
        : base($"The vault file could not be opened ({error}).", innerException)
    {
        Error = error;
    }

    public VaultError Error { get; }
}
