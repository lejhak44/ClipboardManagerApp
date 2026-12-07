using System.Windows;
using System.Windows.Media;

namespace ClipboardManager.Services;

/// <summary>
/// Zooms the whole UI (text, buttons, icons, spacing) by applying one shared ScaleTransform as the
/// LayoutTransform of every window's content, and grows/shrinks the windows to match.
/// </summary>
public static class UiScaleService
{
    /// <summary>Supported sizes, each with the resource key of its name (see Localization/en.xaml).</summary>
    public static readonly (double Value, string NameKey)[] Levels =
    {
        (0.9, "Size.Small"),
        (1.0, "Size.Normal"),
        (1.15, "Size.Large"),
        (1.3, "Size.Larger"),
        (1.5, "Size.Largest"),
    };

    private static readonly List<Window> s_windows = new();

    /// <summary>Shared by all windows, so changing it rescales everything at once.</summary>
    public static ScaleTransform Transform { get; } = new(1, 1);

    public static double Scale { get; private set; } = 1.0;

    /// <summary>The name of the current size in the active language, e.g. "Normal".</summary>
    public static string CurrentName => Loc.T(Levels.First(l => l.Value == Scale).NameKey);

    public static event Action? ScaleChanged;

    /// <summary>Returns the supported level closest to <paramref name="value"/>.</summary>
    public static double Snap(double value) => Levels.MinBy(l => Math.Abs(l.Value - value)).Value;

    /// <summary>Call right after InitializeComponent in every window.</summary>
    public static void Attach(Window window)
    {
        if (window.Content is FrameworkElement root) root.LayoutTransform = Transform;
        Resize(window, Scale);
        s_windows.Add(window);
        window.Closed += (_, _) => s_windows.Remove(window);
    }

    public static void SetScale(double scale)
    {
        scale = Snap(scale);
        if (scale == Scale) return;

        double ratio = scale / Scale;
        Scale = scale;
        Transform.ScaleX = scale;
        Transform.ScaleY = scale;
        foreach (var w in s_windows.ToList()) Resize(w, ratio);
        ScaleChanged?.Invoke();
    }

    /// <summary>Next bigger (+1) or smaller (-1) level; stays put at the ends.</summary>
    public static double Step(int direction) => Step(Scale, direction);

    /// <summary>The level <paramref name="direction"/> steps away from <paramref name="current"/>, clamped to the ends.</summary>
    public static double Step(double current, int direction)
    {
        int i = Array.FindIndex(Levels, l => l.Value == Snap(current));
        return Levels[Math.Clamp(i + direction, 0, Levels.Length - 1)].Value;
    }

    private static void Resize(Window w, double ratio)
    {
        if (ratio == 1.0) return;
        Rect area = SystemParameters.WorkArea;

        w.MinWidth = Math.Min(w.MinWidth * ratio, area.Width);
        w.MinHeight = Math.Min(w.MinHeight * ratio, area.Height);
        if (w.WindowState != WindowState.Normal) return;

        bool autoWidth = w.SizeToContent is SizeToContent.Width or SizeToContent.WidthAndHeight;
        bool autoHeight = w.SizeToContent is SizeToContent.Height or SizeToContent.WidthAndHeight;
        if (!autoWidth && !double.IsNaN(w.Width)) w.Width = Math.Min(w.Width * ratio, area.Width);
        if (!autoHeight && !double.IsNaN(w.Height)) w.Height = Math.Min(w.Height * ratio, area.Height);

        // Keep a visible window on screen after it grew.
        if (w.IsLoaded)
        {
            w.UpdateLayout();
            if (w.Left + w.ActualWidth > area.Right) w.Left = Math.Max(area.Left, area.Right - w.ActualWidth);
            if (w.Top + w.ActualHeight > area.Bottom) w.Top = Math.Max(area.Top, area.Bottom - w.ActualHeight);
        }
    }
}
