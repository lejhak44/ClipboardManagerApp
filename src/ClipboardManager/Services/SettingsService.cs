using System.IO;
using System.Text.Json;
using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>Loads and saves <see cref="AppSettings"/> at %APPDATA%\ClipboardManager\settings.json.</summary>
public sealed class SettingsService
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public SettingsService(string? filePath = null)
    {
        FilePath = filePath ?? Path.Combine(AppPaths.DataDir, "settings.json");
        Current = Load(out bool isNew);
        IsNew = isNew;
    }

    public string FilePath { get; }
    public AppSettings Current { get; }

    /// <summary>True when no settings file existed yet (first run of this version).</summary>
    public bool IsNew { get; }

    private AppSettings Load(out bool isNew)
    {
        isNew = !File.Exists(FilePath);
        if (isNew) return new AppSettings();
        try
        {
            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath), JsonOptions) ?? new AppSettings();
        }
        catch (Exception)
        {
            return new AppSettings(); // damaged file: fall back to defaults instead of crashing
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            string tmp = FilePath + ".tmp";
            File.WriteAllText(tmp, JsonSerializer.Serialize(Current, JsonOptions));
            File.Move(tmp, FilePath, overwrite: true);
        }
        catch (Exception)
        {
            // Preferences are not critical; never crash the app over them.
        }
    }
}
