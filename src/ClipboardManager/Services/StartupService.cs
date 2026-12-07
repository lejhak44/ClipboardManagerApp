using Microsoft.Win32;

namespace ClipboardManager.Services;

/// <summary>Registers the app to start (hidden in the tray) when the user signs in to Windows.</summary>
public static class StartupService
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "ClipboardManager";
    public const string TrayArg = "--tray";

    private static string Command => $"\"{Environment.ProcessPath}\" {TrayArg}";

    public static bool IsEnabled
    {
        get
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey);
            return key?.GetValue(ValueName) is string;
        }
    }

    public static void SetEnabled(bool enabled)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled) key.SetValue(ValueName, Command);
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }

    /// <summary>
    /// If startup is on but the registered exe no longer exists (app was moved), point it at this exe.
    /// A working entry is left alone, so running a dev build doesn't hijack it.
    /// </summary>
    public static void RefreshPathIfEnabled()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true);
            if (key?.GetValue(ValueName) is not string current || current == Command) return;

            string registeredExe = current.StartsWith('"')
                ? current[1..Math.Max(1, current.IndexOf('"', 1))]
                : current.Split(' ')[0];
            if (!System.IO.File.Exists(registeredExe))
                key.SetValue(ValueName, Command);
        }
        catch (Exception)
        {
            // Not critical; the user can re-toggle the option.
        }
    }
}
