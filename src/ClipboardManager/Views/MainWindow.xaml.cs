using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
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
    private Guid? _groupId; // the side menu selection; null = "All presets"

    public MainWindow(VaultService vault)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        _vault = vault;
        // Read before the lists are filled: selecting items overwrites these.
        Guid? lastPresetId = App.Settings.Current.LastPresetId;
        Guid? lastGroupId = App.Settings.Current.LastGroupId;

        _presets = new ObservableCollection<Preset>(vault.Data.Presets);
        _view = CollectionViewSource.GetDefaultView(_presets);
        _view.Filter = FilterPreset;
        SortLikeTheList(_view);
        PresetList.ItemsSource = _view;

        Topmost = App.Settings.Current.AlwaysOnTop;
        RestoreWindowPlacement();
        // Runs on the first layout and whenever the window or display size changes.
        Root.SizeChanged += (_, _) => FitColumns(App.Settings.Current.SideMenuWidth, App.Settings.Current.PresetListWidth);
        foreach (var splitter in new[] { SideMenuSplitter, PresetListSplitter })
        {
            splitter.DragCompleted += (_, _) => SaveColumnWidths();
            splitter.KeyUp += (_, _) => SaveColumnWidths();
        }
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
            // Reopen on the group and preset that were selected last time.
            _groupId = vault.Data.Groups.Any(g => g.Id == lastGroupId) ? lastGroupId : null;
            RefreshGroups();
            _view.Refresh();
            UpdateNoResults();
            var last = _presets.FirstOrDefault(p => p.Id == lastPresetId);
            if (last is not null && IsInGroup(last)) SelectPreset(last);
            else SelectFirstPreset();
        };
    }

    private Preset? SelectedPreset => PresetList.SelectedItem as Preset;

    // ---------- Groups side menu ----------

    /// <summary>Rebuilds the entries (names, order, counts). A selected group that is gone falls back to "All presets".</summary>
    private void RefreshGroups()
    {
        var entries = _vault.Data.GroupsByName()
            .Select(g => new GroupEntry(g.Id, g.Name, _presets.Count(p => p.GroupId == g.Id)))
            .Prepend(new GroupEntry(null, Loc.T("Main.AllPresets"), _presets.Count))
            .ToList();
        GroupList.ItemsSource = entries;
        GroupList.SelectedItem = entries.Find(e => e.Id == _groupId) ?? entries[0];
        // Entries are records: an unchanged one is equal to the old one and raises no SelectionChanged.
        UpdateGroupButtons();
    }

    /// <summary>Rename and delete need a real group; copy works for "All presets" too, as long as there are presets.</summary>
    private void UpdateGroupButtons()
    {
        var entry = GroupList.SelectedItem as GroupEntry;
        RenameGroupButton.IsEnabled = DeleteGroupButton.IsEnabled = entry?.Id is not null;
        CopyGroupButton.IsEnabled = entry is { Count: > 0 };
    }

    private void SelectGroup(Guid? groupId) =>
        GroupList.SelectedItem = GroupList.Items.Cast<GroupEntry>().FirstOrDefault(e => e.Id == groupId) ?? GroupList.Items[0];

    private void GroupList_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (GroupList.SelectedItem is not GroupEntry entry) return; // nothing is selected while the menu is rebuilt
        UpdateGroupButtons();
        if (entry.Id == _groupId) return;

        _groupId = entry.Id;
        App.Settings.Current.LastGroupId = _groupId;
        App.Settings.Save();
        _view.Refresh();
        UpdateNoResults();
        SelectFirstPreset();
    }

    private PresetGroup? SelectedGroup => _vault.Data.Groups.Find(g => g.Id == _groupId);

    private void NewGroup_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new GroupNameWindow(_vault.Data, null) { Owner = this };
        if (dialog.ShowDialog() != true) return;

        var group = new PresetGroup { Name = dialog.GroupName };
        _vault.Data.Groups.Add(group);
        if (Persist()) RecordGroup(AuditAction.Created, group);
        RefreshGroups();
        SelectGroup(group.Id);
    }

    private void RenameGroup_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedGroup is not { } group) return;
        var dialog = new GroupNameWindow(_vault.Data, group) { Owner = this };
        if (dialog.ShowDialog() != true) return;

        string oldName = group.Name;
        group.Name = dialog.GroupName;
        if (Persist() && oldName != group.Name)
            RecordGroup(AuditAction.Renamed, group, changes: [new AuditChange(AuditChangeType.Name, null, oldName, group.Name)]);
        RefreshGroups();
    }

    private void DeleteGroup_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedGroup is not { } group) return;
        var answer = MessageBox.Show(this, Loc.F("Main.DeleteGroup.Message", group.Name), Loc.T("Main.DeleteGroup.Title"),
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;

        var ungrouped = _presets.Where(p => p.GroupId == group.Id).ToList(); // kept, without a group
        _vault.Data.DeleteGroup(group.Id);
        if (Persist())
        {
            RecordGroup(AuditAction.Deleted, group,
                related: ungrouped.Select(p => p.Id),
                changes: ungrouped.Select(p => new AuditChange(AuditChangeType.PresetUngrouped, p.Name)));
        }
        RefreshGroups();
    }

    // ---------- Audit log ----------

    private Preset? _historyPreset;
    private GroupEntry? _historyGroup;

    // History is about the item that was right-clicked (or focused, for the menu key), never about empty space.
    private static T? ItemUnder<T>(System.Windows.Controls.ContextMenuEventArgs e) where T : class =>
        (e.OriginalSource as DependencyObject) is { } source
        && System.Windows.Controls.ItemsControl.ContainerFromElement(null, source) is System.Windows.Controls.ListBoxItem item
            ? item.DataContext as T
            : null;

    private void PresetList_ContextMenuOpening(object sender, System.Windows.Controls.ContextMenuEventArgs e)
    {
        _historyPreset = ItemUnder<Preset>(e);
        if (_historyPreset is null) e.Handled = true;
    }

    private void GroupList_ContextMenuOpening(object sender, System.Windows.Controls.ContextMenuEventArgs e)
    {
        _historyGroup = ItemUnder<GroupEntry>(e);
        if (_historyGroup?.Id is null) e.Handled = true; // "All presets" has no history of its own
    }

    private void PresetHistory_Click(object sender, RoutedEventArgs e)
    {
        if (_historyPreset is { } p) App.Instance.ShowAuditLog(p.Id, p.Name);
    }

    private void GroupHistory_Click(object sender, RoutedEventArgs e)
    {
        if (_historyGroup is { Id: { } id } g) App.Instance.ShowAuditLog(id, g.Name);
    }

    private string? GroupNameOf(Guid? id) => id is null ? null : _vault.Data.Groups.Find(g => g.Id == id)?.Name;

    private static void RecordPreset(AuditAction action, Preset preset, IEnumerable<AuditChange> changes) =>
        App.Instance.RecordAudit(new AuditEntry
        {
            Kind = AuditKind.Preset,
            Action = action,
            TargetId = preset.Id,
            TargetName = preset.Name,
            Changes = changes.ToList(),
        });

    private static void RecordGroup(AuditAction action, PresetGroup group,
        IEnumerable<Guid>? related = null, IEnumerable<AuditChange>? changes = null) =>
        App.Instance.RecordAudit(new AuditEntry
        {
            Kind = AuditKind.Group,
            Action = action,
            TargetId = group.Id,
            TargetName = group.Name,
            RelatedIds = related?.ToList() ?? [],
            Changes = changes?.ToList() ?? [],
        });

    // ---------- Presets list ----------

    private bool IsInGroup(Preset preset) => _groupId is null || preset.GroupId == _groupId;

    /// <summary>The one sort of the preset list. Copy all of a group uses it too, so both follow the same order.</summary>
    private static void SortLikeTheList(ICollectionView view) =>
        view.SortDescriptions.Add(new SortDescription(nameof(Preset.Name), ListSortDirection.Ascending));

    /// <summary>
    /// Every preset of the selected side menu entry, in the order the list shows them, but without the search filter.
    /// A second view of the same kind and culture gives exactly the list's comparer.
    /// </summary>
    private List<Preset> PresetsInGroupInListOrder()
    {
        var view = new ListCollectionView(_presets) { Culture = _view.Culture, Filter = o => IsInGroup((Preset)o) };
        SortLikeTheList(view);
        var presets = view.Cast<Preset>().ToList();
        view.DetachFromSourceCollection(); // stop listening to _presets
        return presets;
    }

    private bool FilterPreset(object o)
    {
        var p = (Preset)o;
        if (!IsInGroup(p)) return false;
        string q = SearchBox.Text.Trim();
        return q.Length == 0
            || p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)
            || p.Notes.Contains(q, StringComparison.OrdinalIgnoreCase);
    }

    private void UpdateNoResults() =>
        NoResultsText.Visibility = _view.IsEmpty && _presets.Count > 0 ? Visibility.Visible : Visibility.Collapsed;

    private void SelectFirstPreset()
    {
        if (!_view.IsEmpty) PresetList.SelectedIndex = 0;
        ShowPreset(SelectedPreset);
    }

    private void SearchBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
    {
        _view.Refresh();
        UpdateNoResults();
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
        // The old cards are about to be replaced (which also masks every revealed value):
        // stop their countdowns so no timer keeps a discarded card alive until it fires.
        foreach (var field in _fields) field.StopAutoHide();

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
        if (!IsInGroup(preset)) SelectGroup(preset.GroupId); // it was saved into another group: follow it
        if (!FilterPreset(preset)) SearchBox.Text = "";
        PresetList.SelectedItem = preset;
        PresetList.ScrollIntoView(preset);
        ShowPreset(preset);
    }

    // ---------- Add / edit / delete ----------

    private void NewPreset_Click(object sender, RoutedEventArgs e) => NewPreset();

    private void NewPreset()
    {
        var editor = new PresetEditorWindow(null, _vault.Data.GroupsByName(), _groupId) { Owner = this };
        if (editor.ShowDialog() != true || editor.Result is null) return;

        _presets.Add(editor.Result);
        if (Persist())
        {
            ShowToast(Loc.F("Toast.PresetCreated", editor.Result.Name));
            RecordPreset(AuditAction.Created, editor.Result, AuditDiff.Snapshot(editor.Result, GroupNameOf, deleted: false));
        }
        RefreshGroups();
        SelectPreset(editor.Result);
    }

    private void EditPreset_Click(object sender, RoutedEventArgs e) => EditSelected();

    private void EditSelected()
    {
        var current = SelectedPreset;
        if (current is null) return;

        var editor = new PresetEditorWindow(current, _vault.Data.GroupsByName(), _groupId) { Owner = this };
        if (editor.ShowDialog() != true || editor.Result is null) return;

        int idx = _presets.IndexOf(current);
        if (idx < 0) return;
        var changes = AuditDiff.ComparePresets(current, editor.Result, GroupNameOf);
        _presets[idx] = editor.Result;
        if (Persist())
        {
            ShowToast(Loc.T("Toast.Saved"));
            if (changes.Count > 0) RecordPreset(AuditAction.Edited, editor.Result, changes); // saved unchanged: nothing to record
        }
        RefreshGroups();
        SelectPreset(editor.Result);
    }

    private void DeletePreset_Click(object sender, RoutedEventArgs e)
    {
        var current = SelectedPreset;
        if (current is null) return;

        var answer = MessageBox.Show(this, Loc.F("Main.Delete.Message", current.Name), Loc.T("Main.Delete.Title"),
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;

        var contents = AuditDiff.Snapshot(current, GroupNameOf, deleted: true);
        _presets.Remove(current);
        if (Persist())
        {
            ShowToast(Loc.F("Toast.Deleted", current.Name));
            RecordPreset(AuditAction.Deleted, current, contents);
        }
        RefreshGroups();
        SelectFirstPreset();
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
        if ((sender as FrameworkElement)?.DataContext is not FieldViewModel f) return;
        if (f.IsRevealed) f.IsRevealed = false;
        else f.Reveal(App.RevealAutoHideAfter); // null when auto-hide is off: stays until hidden by hand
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

    // ---------- Copy all ----------

    /// <summary>Room (DIP, before the display size scaling) the preset name keeps before Copy all drops its label.</summary>
    private const double MinPresetNameRoom = 160;
    /// <summary>Extra room needed before the label comes back, so rounding can't make the button flip back and forth.</summary>
    private const double CopyAllLabelSlack = 4;
    private const string CopyAllIcon = "📋";
    private bool _copyAllIconOnly;

    // Window, splitter and display size changes resize the header; a language change resizes its button row.
    private void PresetHeader_SizeChanged(object sender, SizeChangedEventArgs e) => FitCopyAllButton();

    /// <summary>
    /// Shows Copy all as its icon only when its label would leave the preset name less than
    /// <see cref="MinPresetNameRoom"/>. The room is worked out as if the label were shown in both states,
    /// so switching doesn't change the answer. The tooltip and the screen reader name keep the full text.
    /// </summary>
    private void FitCopyAllButton()
    {
        if (!PresetNameText.IsVisible) return;

        double labelWidth = TextWidth(CopyAllButton, Loc.T("Main.CopyAll")) - TextWidth(CopyAllButton, CopyAllIcon);
        double roomWithLabel = PresetNameText.ActualWidth - (_copyAllIconOnly ? labelWidth : 0);
        bool iconOnly = _copyAllIconOnly
            ? roomWithLabel < MinPresetNameRoom + CopyAllLabelSlack
            : roomWithLabel < MinPresetNameRoom;
        if (iconOnly == _copyAllIconOnly) return;

        _copyAllIconOnly = iconOnly;
        if (iconOnly) CopyAllButton.Content = CopyAllIcon;
        else CopyAllButton.SetResourceReference(ContentProperty, "Main.CopyAll");
    }

    private static double TextWidth(Control control, string text) =>
        new FormattedText(text, CultureInfo.CurrentUICulture, control.FlowDirection,
                new Typeface(control.FontFamily, control.FontStyle, control.FontWeight, control.FontStretch),
                control.FontSize, Brushes.Black, VisualTreeHelper.GetDpi(control).PixelsPerDip)
            .WidthIncludingTrailingWhitespace;

    private void CopyAll_Click(object sender, RoutedEventArgs e) => CopyAllOfSelectedPreset();

    private void CopyAllOfSelectedPreset()
    {
        if (SelectedPreset is not { } preset) return;
        CopyAll(CopyAllFormatter.FormatPreset(preset), _ => Loc.F("Toast.CopiedAll", preset.Name));
    }

    private void CopyGroup_Click(object sender, RoutedEventArgs e)
    {
        if (GroupList.SelectedItem is not GroupEntry entry) return;
        CopyAll(CopyAllFormatter.FormatPresets(PresetsInGroupInListOrder()), count => count == 1
            ? Loc.F("Toast.CopiedGroup.One", entry.Name)
            : Loc.F("Toast.CopiedGroup", count, entry.Name));
    }

    /// <summary>Puts the text on the clipboard, or leaves the clipboard alone when nothing was left to copy.</summary>
    private void CopyAll(CopyAllResult result, Func<int, string> copiedMessage)
    {
        if (result.Text is null)
        {
            ShowToast(Loc.T("Toast.NothingToCopy"));
            return;
        }
        try
        {
            // Plain text: secret fields are never in it, so there is nothing to keep out of clipboard history.
            ClipboardService.SetText(result.Text, isSecret: false);
            string message = copiedMessage(result.PresetCount);
            ShowToast(result.SkippedSecret ? $"{message} {Loc.T("Toast.SecretsSkipped")}" : message);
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
        RefreshGroups();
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
        if (e.Key == Key.C && Keyboard.Modifiers == (ModifierKeys.Control | ModifierKeys.Shift))
        {
            CopyAllOfSelectedPreset(); // does nothing without a selected preset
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

    /// <summary>A short message at the bottom of the window. App uses it too, e.g. when the audit log could not be updated.</summary>
    public void ShowToast(string message)
    {
        ToastText.Text = message;
        var anim = new DoubleAnimationUsingKeyFrames();
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(150))));
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(2200))));
        anim.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromMilliseconds(2600))));
        Toast.BeginAnimation(OpacityProperty, anim);
    }

    // ---------- Resizable columns (remembered between runs) ----------

    private (double SideMenu, double PresetList) _fitted; // what FitColumns applied, to tell a resize by the user

    private void FitColumns(double? sideMenu, double? presetList)
    {
        var (side, list) = ColumnLayout.Fit(sideMenu, presetList,
            Root.ActualWidth - ColumnsGrid.Margin.Left - ColumnsGrid.Margin.Right);
        Apply(SideMenuColumn, side);
        Apply(PresetListColumn, list);
        _fitted = (side.Width, list.Width);

        static void Apply(System.Windows.Controls.ColumnDefinition column, ColumnSize size)
        {
            (column.MinWidth, column.MaxWidth) = (size.Min, size.Max);
            column.Width = new GridLength(size.Width);
        }
    }

    // Saves only a column the user moved: widths shrunk by a narrow window must not replace the chosen ones.
    private void SaveColumnWidths()
    {
        double side = SideMenuColumn.Width.Value, list = PresetListColumn.Width.Value;
        if ((side, list) == _fitted) return; // e.g. Tab landing on a divider

        var s = App.Settings.Current;
        if (side != _fitted.SideMenu) s.SideMenuWidth = side;
        if (list != _fitted.PresetList) s.PresetListWidth = list;
        App.Settings.Save();
        FitColumns(side, list); // new limits for the dividers; the other column stays as it is on screen
    }

    // ---------- Window placement (remembered between runs) ----------

    private bool _wasMaximized;

    private void RestoreWindowPlacement()
    {
        var s = App.Settings.Current;
        if (s.WindowLeft is not double left || s.WindowTop is not double top ||
            s.WindowWidth is not double width || s.WindowHeight is not double height)
            return; // first run: keep the default centered size

        _wasMaximized = s.WindowMaximized;
        WindowPlacementService.Restore(this, new WindowPlacement(left, top, width, height, s.WindowMaximized));
    }

    public void SaveWindowPlacement()
    {
        if (WindowPlacementService.Capture(this, _wasMaximized) is not { } placement) return;

        var s = App.Settings.Current;
        s.WindowLeft = placement.Left;
        s.WindowTop = placement.Top;
        s.WindowWidth = placement.Width;
        s.WindowHeight = placement.Height;
        s.WindowMaximized = placement.Maximized;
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
