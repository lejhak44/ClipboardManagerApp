using System.Globalization;
using System.Windows;
using System.Windows.Input;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Views;

/// <summary>All preferences in one place. Every change is applied and saved immediately.</summary>
public partial class SettingsWindow : Window, IHelpContext
{
    /// <summary>F1 opens Help on the topic for this window.</summary>
    public HelpTopic HelpTopic => HelpTopic.Settings;

    private readonly VaultService _vault;
    private bool _loading = true;

    public SettingsWindow(VaultService vault)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _vault = vault;

        var s = App.Settings.Current;
        (s.Theme switch
        {
            AppTheme.Light => ThemeLight,
            AppTheme.Dark => ThemeDark,
            _ => ThemeAuto,
        }).IsChecked = true;
        TopMostCheck.IsChecked = s.AlwaysOnTop;
        StartupCheck.IsChecked = StartupService.IsEnabled;
        AutoHideCheck.IsChecked = s.RevealAutoHide;
        AutoHideSecondsBox.IsEnabled = s.RevealAutoHide;
        ShowSavedAutoHideSeconds();
        DataObject.AddPastingHandler(AutoHideSecondsBox, AutoHideSeconds_Pasting);
        BuildLanguageChoices();
        BuildSizeChoices();
        _loading = false;

        // Never taller than the screen: at 150% on a small display the content scrolls instead.
        SourceInitialized += (_, _) => MaxHeight = SystemParameters.WorkArea.Height;

        UiScaleService.ScaleChanged += SyncSizeChoice;
        LocalizationService.LanguageChanged += OnLanguageChanged;
        App.Instance.LanguagePreferenceChanged += SyncLanguageChoice;
        Closed += (_, _) =>
        {
            UiScaleService.ScaleChanged -= SyncSizeChoice;
            LocalizationService.LanguageChanged -= OnLanguageChanged;
            App.Instance.LanguagePreferenceChanged -= SyncLanguageChoice;
        };
    }

    /// <summary>
    /// Automatic, then one pill per language (Tag = language code, null for Automatic). Language names are shown
    /// in their own language and never translated, so anyone can find theirs.
    /// </summary>
    private void BuildLanguageChoices()
    {
        var pillStyle = (Style)FindResource("PillRadio");

        var auto = new System.Windows.Controls.RadioButton { Style = pillStyle, GroupName = "Language", Tag = null };
        auto.SetResourceReference(ContentProperty, "Settings.Language.Auto");
        auto.SetResourceReference(ToolTipProperty, "Settings.Language.Auto.ToolTip");
        LanguageChoices.Children.Add(auto);

        foreach (var (code, nativeName) in LocalizationService.Languages)
        {
            LanguageChoices.Children.Add(new System.Windows.Controls.RadioButton
            {
                Style = pillStyle,
                GroupName = "Language",
                Content = nativeName,
                Tag = code,
            });
        }

        foreach (System.Windows.Controls.RadioButton pill in LanguageChoices.Children)
        {
            pill.Checked += (_, _) =>
            {
                if (!_loading) App.Instance.SetLanguage((string?)pill.Tag);
            };
        }
        SyncLanguageChoice();
    }

    // Keeps the pills in step when the language is changed elsewhere (tray menu).
    // A saved language the app no longer offers shows as Automatic.
    private void SyncLanguageChoice()
    {
        string? saved = App.Settings.Current.Language;
        string? preference = LocalizationService.IsSupported(saved) ? saved : null;
        bool wasLoading = _loading;
        _loading = true;
        foreach (System.Windows.Controls.RadioButton pill in LanguageChoices.Children)
            pill.IsChecked = string.Equals((string?)pill.Tag, preference, StringComparison.OrdinalIgnoreCase);
        _loading = wasLoading;
    }

    private void OnLanguageChanged()
    {
        // Size names are built in code; XAML text updates by itself.
        for (int i = 0; i < UiScaleService.Levels.Length; i++)
            ((System.Windows.Controls.RadioButton)SizeChoices.Children[i]).ToolTip = Loc.T(UiScaleService.Levels[i].NameKey);
        SyncSizeChoice();
    }

    /// <summary>One pill per size level: a growing "A" with the percentage under it.</summary>
    private void BuildSizeChoices()
    {
        var pillStyle = (Style)FindResource("PillRadio");
        for (int i = 0; i < UiScaleService.Levels.Length; i++)
        {
            var (value, nameKey) = UiScaleService.Levels[i];
            var content = new System.Windows.Controls.StackPanel();
            content.Children.Add(new System.Windows.Controls.TextBlock
            {
                Text = "A",
                FontSize = 12 + i * 3,
                FontWeight = FontWeights.Bold,
                HorizontalAlignment = HorizontalAlignment.Center,
            });
            content.Children.Add(new System.Windows.Controls.TextBlock
            {
                Text = value.ToString("P0"),
                FontSize = 11,
                FontWeight = FontWeights.Normal,
                HorizontalAlignment = HorizontalAlignment.Center,
            });

            var pill = new System.Windows.Controls.RadioButton
            {
                Style = pillStyle,
                GroupName = "Size",
                Tag = value,
                Content = content,
                ToolTip = Loc.T(nameKey),
                VerticalContentAlignment = VerticalAlignment.Bottom,
            };
            pill.Checked += (_, _) =>
            {
                if (!_loading) App.Instance.SetUiScale(value);
            };
            SizeChoices.Children.Add(pill);
        }
        SyncSizeChoice();
    }

    // Keeps the pills in step when the size is changed elsewhere (tray menu, Ctrl +/-).
    private void SyncSizeChoice()
    {
        bool wasLoading = _loading;
        _loading = true;
        foreach (System.Windows.Controls.RadioButton pill in SizeChoices.Children)
            pill.IsChecked = (double)pill.Tag == UiScaleService.Scale;
        SizeNameText.Text = $"{UiScaleService.CurrentName} ({UiScaleService.Scale:P0})";
        _loading = wasLoading;
    }

    /// <summary>Set after the PIN was changed, so the caller can show a confirmation.</summary>
    public bool PinChanged { get; private set; }

    private void Theme_Checked(object sender, RoutedEventArgs e)
    {
        if (_loading) return;
        var theme = sender == ThemeLight ? AppTheme.Light
                  : sender == ThemeDark ? AppTheme.Dark
                  : AppTheme.Auto;
        App.Instance.SetTheme(theme);
    }

    private void TopMost_Click(object sender, RoutedEventArgs e) =>
        App.Instance.SetAlwaysOnTop(TopMostCheck.IsChecked == true);

    private void Startup_Click(object sender, RoutedEventArgs e)
    {
        App.Instance.SetStartWithWindows(StartupCheck.IsChecked == true);
        StartupCheck.IsChecked = StartupService.IsEnabled; // reflect what actually got saved
    }

    // ---------- Auto-hide of revealed values ----------

    // Checked/Unchecked rather than Click: a screen reader or other UI Automation client toggles the box
    // without raising Click, and the choice must still be saved.
    private void AutoHide_Changed(object sender, RoutedEventArgs e)
    {
        bool on = AutoHideCheck.IsChecked == true;
        AutoHideSecondsBox.IsEnabled = on; // keeps its value while off
        if (!_loading) App.Instance.SetRevealAutoHide(on);
    }

    private void ShowSavedAutoHideSeconds() =>
        AutoHideSecondsBox.Text = App.Settings.Current.RevealAutoHideSeconds.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// Saves what is in the seconds box. A number is clamped to the allowed range and written back;
    /// an empty box restores the saved value. Safe to call more than once.
    /// </summary>
    private void CommitAutoHideSeconds()
    {
        if (int.TryParse(AutoHideSecondsBox.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int seconds)
            && seconds != App.Settings.Current.RevealAutoHideSeconds)
        {
            App.Instance.SetRevealAutoHideSeconds(seconds);
        }
        ShowSavedAutoHideSeconds();
    }

    // Digits only. Space doesn't raise TextInput in a TextBox, so it is blocked in PreviewKeyDown.
    private void AutoHideSeconds_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = !e.Text.All(char.IsAsciiDigit);

    private void AutoHideSeconds_Pasting(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetData(DataFormats.UnicodeText) is not string text || text.Length == 0 || !text.All(char.IsAsciiDigit))
            e.CancelCommand();
    }

    private void AutoHideSeconds_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Space:
                e.Handled = true;
                break;
            case Key.Enter:
                // Commit here and stop the dialog's default Close button from also reacting to Enter.
                CommitAutoHideSeconds();
                AutoHideSecondsBox.SelectAll();
                e.Handled = true;
                break;
        }
    }

    private void AutoHideSeconds_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) => CommitAutoHideSeconds();

    // Esc, the Close button and the title bar all end here, even while the box still has focus.
    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e) => CommitAutoHideSeconds();

    private void ChangePin_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new ChangePinWindow(_vault) { Owner = this };
        if (dlg.ShowDialog() == true) PinChanged = true;
    }

    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}
