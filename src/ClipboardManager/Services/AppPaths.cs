using System.IO;

namespace ClipboardManager.Services;

public static class AppPaths
{
    /// <summary>
    /// Folder for vault.dat and settings.json: %APPDATA%\ClipboardManager, or the folder in the
    /// CLIPBOARDMANAGER_DATA_DIR environment variable (handy for testing without touching real data).
    /// </summary>
    public static string DataDir =>
        Environment.GetEnvironmentVariable("CLIPBOARDMANAGER_DATA_DIR") is { Length: > 0 } custom
            ? custom
            : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClipboardManager");
}
