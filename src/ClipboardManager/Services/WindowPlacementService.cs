using System.Windows;
using ClipboardManager.Models;

namespace ClipboardManager.Services;

/// <summary>
/// Restores and captures window placements. Apply after <see cref="UiScaleService.Attach"/>: saved sizes are
/// already scaled, and so is the window's minimum size by then.
/// </summary>
public static class WindowPlacementService
{
    /// <summary>
    /// The saved size limited to what the screen and the window's minimum size allow, and whether the saved
    /// position would still leave the title bar on a screen (a monitor may have been unplugged).
    /// </summary>
    public static (double Width, double Height, bool PositionUsable) Fit(
        WindowPlacement saved, double minWidth, double minHeight, Rect screen)
    {
        double width = Math.Clamp(saved.Width, minWidth, Math.Max(minWidth, screen.Width));
        double height = Math.Clamp(saved.Height, minHeight, Math.Max(minHeight, screen.Height));
        bool usable = saved.Left + width > screen.Left + 100 && saved.Left < screen.Right - 100 &&
                      saved.Top >= screen.Top - 10 && saved.Top < screen.Bottom - 60;
        return (width, height, usable);
    }

    /// <summary>A fixed-size dialog gets its position back; a resizable window also its size and maximized state.</summary>
    public static void Restore(Window window, WindowPlacement? saved)
    {
        if (saved is null) return; // never saved: keep the default size and location

        var screen = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
                              SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        var (width, height, usable) = Fit(saved, window.MinWidth, window.MinHeight, screen);
        if (usable)
        {
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Left = saved.Left;
            window.Top = saved.Top;
        }
        if (window.ResizeMode is not (ResizeMode.CanResize or ResizeMode.CanResizeWithGrip)) return;

        window.Width = width;
        window.Height = height;
        if (!saved.Maximized) return;
        if (usable) window.WindowState = WindowState.Maximized;
        // Without a saved position, maximize once placed, so that un-maximizing returns there.
        else window.Loaded += (_, _) => window.WindowState = WindowState.Maximized;
    }

    /// <summary>The placement to save, or null when the window was never shown.</summary>
    /// <param name="wasMaximized">Whether it was maximized before being minimized.</param>
    public static WindowPlacement? Capture(Window window, bool wasMaximized)
    {
        if (!window.IsLoaded) return null;
        Rect r = window.WindowState == WindowState.Normal
            ? new Rect(window.Left, window.Top, window.ActualWidth, window.ActualHeight)
            : window.RestoreBounds;
        if (r.IsEmpty || r.Width <= 0 || r.Height <= 0) return null;

        bool maximized = window.WindowState == WindowState.Maximized ||
                         (window.WindowState == WindowState.Minimized && wasMaximized);
        return new WindowPlacement(r.Left, r.Top, r.Width, r.Height, maximized);
    }

    /// <summary>Restores the window's saved placement now and saves the new one when it closes.</summary>
    public static void Remember(Window window, SettingsService settings)
    {
        string key = window.GetType().Name;
        var saved = settings.Current.Windows.GetValueOrDefault(key);
        Restore(window, saved);
        bool wasMaximized = saved?.Maximized == true;
        window.StateChanged += (_, _) =>
        {
            if (window.WindowState != WindowState.Minimized) wasMaximized = window.WindowState == WindowState.Maximized;
        };
        // Closing, not Closed: the bounds are gone once the window is closed.
        window.Closing += (_, _) =>
        {
            if (Capture(window, wasMaximized) is not { } placement) return;
            settings.Current.Windows[key] = placement;
            settings.Save();
        };
    }
}
