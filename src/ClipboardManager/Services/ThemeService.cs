using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using ClipboardManager.Models;
using Microsoft.Win32;

namespace ClipboardManager.Services;

/// <summary>
/// Switches between the Light and Dark palettes (Themes/Light.xaml, Themes/Dark.xaml) at runtime.
/// All styles reference palette brushes through DynamicResource, so open windows repaint immediately.
/// </summary>
public static class ThemeService
{
    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;
    private static AppTheme _selected = AppTheme.Auto;
    private static bool _initialized;

    public static bool IsDark { get; private set; }
    public static AppTheme Selected => _selected;

    /// <summary>Raised after the palette changed (e.g. to update a toggle button's icon).</summary>
    public static event Action? ThemeChanged;

    public static void Apply(AppTheme theme)
    {
        _selected = theme;
        EnsureInitialized();

        bool dark = theme switch
        {
            AppTheme.Dark => true,
            AppTheme.Light => false,
            _ => IsWindowsInDarkMode(),
        };
        IsDark = dark;

        var app = Application.Current;
        var palette = new ResourceDictionary
        {
            Source = new Uri($"pack://application:,,,/ClipboardManager;component/Themes/{(dark ? "Dark" : "Light")}.xaml"),
        };
        // Index 0 is always the palette (see App.xaml); the control styles come after it.
        app.Resources.MergedDictionaries[0] = palette;

        foreach (Window w in app.Windows) ApplyTitleBar(w);
        ThemeChanged?.Invoke();
    }

    private static void EnsureInitialized()
    {
        if (_initialized) return;
        _initialized = true;

        // Dark title bar for every window as soon as it has a handle.
        EventManager.RegisterClassHandler(typeof(Window), FrameworkElement.LoadedEvent,
            new RoutedEventHandler((s, _) => ApplyTitleBar((Window)s)));

        // Follow Windows when it switches between light and dark (only matters for Auto).
        SystemEvents.UserPreferenceChanged += (_, e) =>
        {
            if (e.Category == UserPreferenceCategory.General && _selected == AppTheme.Auto)
                Application.Current?.Dispatcher.BeginInvoke(() =>
                {
                    if (IsWindowsInDarkMode() != IsDark) Apply(AppTheme.Auto);
                });
        };
    }

    public static bool IsWindowsInDarkMode()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            return key?.GetValue("AppsUseLightTheme") is int v && v == 0;
        }
        catch (Exception)
        {
            return false;
        }
    }

    private static void ApplyTitleBar(Window window)
    {
        IntPtr hwnd = new WindowInteropHelper(window).Handle;
        if (hwnd == IntPtr.Zero) return;
        int value = IsDark ? 1 : 0;
        _ = DwmSetWindowAttribute(hwnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref value, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
