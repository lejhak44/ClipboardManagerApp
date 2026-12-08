namespace ClipboardManager.Services;

/// <summary>A resizable column as it should be shown, with the limits its divider must stay within.</summary>
public readonly record struct ColumnSize(double Width, double Min, double Max);

/// <summary>
/// Widths of the main window's two resizable columns, in layout units before display scaling. The detail
/// area takes whatever is left.
/// </summary>
public static class ColumnLayout
{
    private const double SideMenuMin = 140, SideMenuMax = 320, SideMenuDefault = 170;
    private const double PresetListMin = 220, PresetListMax = 520, PresetListDefault = 260;
    private const double DetailMin = 400;
    private const double Gaps = 2 * 12; // the two dividers (see MainWindow.xaml)

    /// <summary>
    /// Fits the chosen widths (null = default) into <paramref name="available"/>. A narrow window shrinks the
    /// preset list before the side menu; the chosen widths themselves are not changed.
    /// </summary>
    public static (ColumnSize SideMenu, ColumnSize PresetList) Fit(double? sideMenu, double? presetList, double available)
    {
        double room = available - Gaps - DetailMin; // what the two columns may use together
        double side = Math.Clamp(sideMenu ?? SideMenuDefault, SideMenuMin, SideMenuMax);
        double list = Math.Clamp(presetList ?? PresetListDefault, PresetListMin, PresetListMax);
        list = Math.Max(PresetListMin, Math.Min(list, room - side));
        side = Math.Max(SideMenuMin, Math.Min(side, room - list));

        return (new ColumnSize(side, SideMenuMin, Math.Clamp(room - list, side, SideMenuMax)),
                new ColumnSize(list, PresetListMin, Math.Clamp(room - side, list, PresetListMax)));
    }
}
