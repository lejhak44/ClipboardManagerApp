using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media.Animation;
using ClipboardManager.Models;
using ClipboardManager.Services;
using ClipboardManager.ViewModels;

namespace ClipboardManager.Views;

/// <summary>
/// Main screen. Created once per app run (after the PIN); closing or minimizing it only hides it to the tray.
/// </summary>
public partial class MainWindow : Window, IHelpContext
{
    private readonly VaultService _vault;

    /// <summary>F1: getting started while the vault is empty, otherwise copying and shortcuts.</summary>
    public HelpTopic HelpTopic => _vault.IsUnlocked && _vault.Data.Presets.Count > 0 ? HelpTopic.Copying : HelpTopic.GettingStarted;
    private readonly ObservableCollection<Preset> _presets;
    private readonly ICollectionView _view;
    private List<FieldViewModel> _fields = new();

    public MainWindow(VaultService vault)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        _vault = vault;

        _presets = new ObservableCollection<Preset>(vault.Data.Presets);
        _view = CollectionViewSource.GetDefaultView(_presets);
        _view.Filter = FilterPreset;
        _view.SortDescriptions.Add(new SortDescription(nameof(Preset.Name), ListSortDirection.Ascending));
        PresetList.ItemsSource = _view;

        Topmost = App.Settings.Current.AlwaysOnTop;
        RestoreWindowPlacement();
        UpdateThemeToggle();
        ThemeService.ThemeChanged += UpdateThemeToggle;
        LocalizationService.LanguageChanged += OnLanguageChanged;
        Closed += (_, _) =>
        {
            ThemeService.ThemeChanged -= UpdateThemeToggle;
            LocalizationService.LanguageChanged -= OnLanguageChanged;
        };

        Loaded += (_, _) =>
        {
            // Reopen on the preset that was selected last time.
            var last = _presets.FirstOrDefault(p => p.Id == App.Settings.Current.LastPresetId);
            if (last is not null) SelectPreset(last);
            else if (!_view.IsEmpty) PresetList.SelectedIndex = 0;
            ShowPreset(SelectedPreset);
        };
    }

    private Preset? SelectedPreset => PresetList.SelectedItem as Preset;

    // ---------- Presets list ----------

    private bool FilterPreset(object o)
    {
        string q = SearchBox.Text.Trim();
        if (q.Length == 0) return true;
        var p = (Preset)o;
        return p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
            || p.Notes.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        _view.Refresh();
        NoResultsText.Visibility = _view.IsEmpty && _presets.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        if (SelectedPreset is null && !_view.IsEmpty) PresetList.SelectedIndex = 0;
    }

    private void PresetList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        ShowPreset(SelectedPreset);
        if (SelectedPreset is { } p && App.Settings.Current.LastPresetId != p.Id)
        {
            App.Settings.Current.LastPresetId = p.Id;
            App.Settings.Save();
        }
    }

    private void PresetList_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (SelectedPreset is not null) EditSelected();
    }

    private void ShowPreset(Preset? preset)
    {
        if (preset is null)
        {
            DetailPanel.Visibility = Visibility.Collapsed;
            EmptyState.Visibility = Visibility.Visible;
            DetailPanel.DataContext = null;
            FieldsList.ItemsSource = null;
            _fields = new();
            return;
        }

        DetailPanel.DataContext = preset;
        _fields = preset.Fields.Select((f, i) => new FieldViewModel(f, i)).ToList();
        FieldsList.ItemsSource = _fields;
        NotesText.Visibility = string.IsNullOrWhiteSpace(preset.Notes) ? Visibility.Collapsed : Visibility.Visible;
        NoFieldsText.Visibility = _fields.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        EmptyState.Visibility = Visibility.Collapsed;
        DetailPanel.Visibility = Visibility.Visible;
    }

    private void SelectPreset(Preset preset)
    {
        if (!FilterPreset(preset)) SearchBox.Text = "";
        PresetList.SelectedItem = preset;
        PresetList.ScrollIntoView(preset);
        ShowPreset(preset);
    }

    // ---------- Add / edit / delete ----------

    private void NewPreset_Click(object sender, RoutedEventArgs e) => NewPreset();

    private void NewPreset()
    {
        var editor = new PresetEditorWindow(null) { Owner = this };
        if (editor.ShowDialog() != true || editor.Result is null) return;

        _presets.Add(editor.Result);
        if (Persist()) ShowToast(Loc.F("Toast.PresetCreated", editor.Result.Name));
        SelectPreset(editor.Result);
    }

    private void EditPreset_Click(object sender, RoutedEventArgs e) => EditSelected();

    private void EditSelected()
    {
        var current = SelectedPreset;
        if (current is null) return;

        var editor = new PresetEditorWindow(current) { Owner = this };
        if (editor.ShowDialog() != true || editor.Result is null) return;

        int idx = _presets.IndexOf(current);
        if (idx < 0) return;
        _presets[idx] = editor.Result;
        if (Persist()) ShowToast(Loc.T("Toast.Saved"));
        SelectPreset(editor.Result);
    }

    private void DeletePreset_Click(object sender, RoutedEventArgs e)
    {
        var current = SelectedPreset;
        if (current is null) return;

        var answer = MessageBox.Show(this, Loc.F("Main.Delete.Message", current.Name), Loc.T("Main.Delete.Title"),
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;

        _presets.Remove(current);
        if (Persist()) ShowToast(Loc.F("Toast.Deleted", current.Name));
        if (!_view.IsEmpty) PresetList.SelectedIndex = 0;
        ShowPreset(SelectedPreset);
    }

    private bool Persist()
    {
        if (!_vault.IsUnlocked) return false;
        try
        {
            _vault.Data.Presets = _presets.ToList();
            _vault.Save();
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, Loc.F("Main.Error.SaveFailed", ex.Message), Loc.T("Common.Error"),
                MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }

    // ---------- Copy ----------

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is FieldViewModel f) CopyField(f);
    }

    private void Reveal_Click(object sender, RoutedEventArgs e)
    {
        if ((sender as FrameworkElement)?.DataContext is FieldViewModel f) f.IsRevealed = !f.IsRevealed;
    }

    private void CopyField(FieldViewModel field)
    {
        if (field.IsEmpty)
        {
            ShowToast(Loc.F("Toast.FieldEmpty", field.Label));
            return;
        }
        try
        {
            ClipboardService.SetText(field.Value, field.IsSecret);
            ShowToast(Loc.F("Toast.Copied", field.Label, SelectedPreset?.Name));
        }
        catch (Exception ex)
        {
            ShowToast(Loc.F("Toast.CopyFailed", ex.Message));
        }
    }

    // ---------- Toolbar ----------

    private void Help_Click(object sender, RoutedEventArgs e) => App.Instance.ShowHelp(null);

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new SettingsWindow(_vault) { Owner = this };
        dlg.ShowDialog();
        if (dlg.PinChanged) ShowToast(Loc.T("Toast.PinChanged"));
    }

    private void ThemeToggle_Click(object sender, RoutedEventArgs e)
    {
        App.Instance.SetTheme(ThemeService.IsDark ? AppTheme.Light : AppTheme.Dark);
        ShowToast(Loc.T(ThemeService.IsDark ? "Toast.DarkMode" : "Toast.LightMode"));
    }

    private void UpdateThemeToggle()
    {
        ThemeToggle.Content = ThemeService.IsDark ? "☀" : "🌙";
        ThemeToggle.SetResourceReference(ToolTipProperty,
            ThemeService.IsDark ? "Main.ThemeToggle.ToLight" : "Main.ThemeToggle.ToDark");
    }

    private void HideToTray_Click(object sender, RoutedEventArgs e) => App.Instance.HideToTray(this);

    /// <summary>
    /// XAML text follows the language by itself. Text produced in code (field summaries in the list,
    /// empty-field hints in the detail) is rebuilt here; the selection is kept.
    /// </summary>
    private void OnLanguageChanged()
    {
        var selected = SelectedPreset;
        _view.Refresh();
        if (selected is not null) PresetList.SelectedItem = selected;
        ShowPreset(SelectedPreset);
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape && Keyboard.Modifiers == ModifierKeys.None)
        {
            if (SearchBox.IsKeyboardFocused && SearchBox.Text.Length > 0) SearchBox.Clear();
            else App.Instance.HideToTray(this);
            e.Handled = true;
            return;
        }
        if (Keyboard.Modifiers != ModifierKeys.Control) return;

        switch (e.Key)
        {
            case Key.F:
                SearchBox.Focus();
                SearchBox.SelectAll();
                e.Handled = true;
                return;
            case Key.N:
                NewPreset();
                e.Handled = true;
                return;
            case Key.E:
                EditSelected();
                e.Handled = true;
                return;
            case Key.OemPlus or Key.Add:
                ChangeSize(+1);
                e.Handled = true;
                return;
            case Key.OemMinus or Key.Subtract:
                ChangeSize(-1);
                e.Handled = true;
                return;
            case Key.D0 or Key.NumPad0:
                ChangeSize(0);
                e.Handled = true;
                return;
        }

        int n = e.Key switch
        {
            >= Key.D1 and <= Key.D9 => e.Key - Key.D1,
            >= Key.NumPad1 and <= Key.NumPad9 => e.Key - Key.NumPad1,
            _ => -1,
        };
        if (n >= 0 && n < _fields.Count)
        {
            CopyField(_fields[n]);
            e.Handled = true;
        }
    }

    // ---------- Display size ----------

    // Ctrl + mouse wheel zooms, like in a browser.
    protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
    {
        if (Keyboard.Modifiers == ModifierKeys.Control)
        {
            ChangeSize(e.Delta > 0 ? +1 : -1);
            e.Handled = true;
            return;
        }
        base.OnPreviewMouseWheel(e);
    }

    /// <summary>+1 bigger, -1 smaller, 0 back to Normal.</summary>
    private void ChangeSize(int direction)
    {
        double target = direction == 0 ? 1.0 : UiScaleService.Step(direction);
        if (target == UiScaleService.Scale) return;
        App.Instance.SetUiScale(target);
        ShowToast(Loc.F("Toast.DisplaySize", UiScaleService.CurrentName, UiScaleService.Scale.ToString("P0")));
    }

    // ---------- Toast ----------

    private void ShowToast(string message)
    {
        ToastText.Text = message;
        var anim = new DoubleAnimationUsingKeyFrames();
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(150))));
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(2200))));
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(2600))));
        Toast.BeginAnimation(OpacityProperty, anim);
    }

    // ---------- Window placement (remembered between runs) ----------

    private bool _wasMaximized;

    private void RestoreWindowPlacement()
    {
        var s = App.Settings.Current;
        if (s.WindowLeft is not double left || s.WindowTop is not double top ||
            s.WindowWidth is not double width || s.WindowHeight is not double height)
            return; // first run: keep the default centered size

        var screen = new Rect(SystemParameters.VirtualScreenLeft, SystemParameters.VirtualScreenTop,
                              SystemParameters.VirtualScreenWidth, SystemParameters.VirtualScreenHeight);
        width = Math.Clamp(width, MinWidth, Math.Max(MinWidth, screen.Width));
        height = Math.Clamp(height, MinHeight, Math.Max(MinHeight, screen.Height));
        Width = width;
        Height = height;

        // Only reuse the position if the title bar would still be on a screen (e.g. a monitor was unplugged).
        bool visible = left + width > screen.Left + 100 && left < screen.Right - 100 &&
                       top >= screen.Top - 10 && top < screen.Bottom - 60;
        if (visible)
        {
            WindowStartupLocation = WindowStartupLocation.Manual;
            Left = left;
            Top = top;
        }

        _wasMaximized = s.WindowMaximized;
        if (s.WindowMaximized) WindowState = WindowState.Maximized;
    }

    public void SaveWindowPlacement()
    {
        if (!IsLoaded) return;
        Rect r = WindowState == WindowState.Normal ? new Rect(Left, Top, ActualWidth, ActualHeight) : RestoreBounds;
        if (r.IsEmpty || r.Width <= 0 || r.Height <= 0) return;

        var s = App.Settings.Current;
        s.WindowLeft = r.Left;
        s.WindowTop = r.Top;
        s.WindowWidth = r.Width;
        s.WindowHeight = r.Height;
        s.WindowMaximized = WindowState == WindowState.Maximized ||
                            (WindowState == WindowState.Minimized && _wasMaximized);
        App.Settings.Save();
    }

    // ---------- Tray ----------

    // Minimize or X hides the window to the system tray; the app keeps running and stays unlocked.
    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState != WindowState.Minimized) _wasMaximized = WindowState == WindowState.Maximized;
        if (WindowState == WindowState.Minimized && OwnedWindows.Count == 0)
            App.Instance.HideToTray(this);
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        if (!App.IsExiting)
        {
            e.Cancel = true;
            App.Instance.HideToTray(this);
        }
        base.OnClosing(e);
    }
}
