using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using ClipboardManager.Models;
using ClipboardManager.Services;
using ClipboardManager.Views;
using WinForms = System.Windows.Forms;

namespace ClipboardManager;

/// <summary>
/// Owns the app lifecycle: single instance, system tray icon, settings/theme/language, and which window is shown.
/// The PIN is asked once per app run; after that the vault stays open until the app exits.
/// </summary>
public partial class App : Application
{
    private const string MutexName = @"Local\ClipboardManager.SingleInstance.v1";
    private const string ShowEventName = @"Local\ClipboardManager.ShowWindow.v1";

    private Mutex? _mutex;
    private EventWaitHandle? _showEvent;
    private WinForms.NotifyIcon? _tray;
    private TrayMenu? _trayMenu;
    private MainWindow? _main;
    private UnlockWindow? _unlock;
    private HelpWindow? _help;

    public static VaultService Vault { get; } = new();
    public static SettingsService Settings { get; } = new();
    public static AuditService Audit { get; } = new() { RetentionDays = Settings.Current.AuditRetentionDays };
    public static App Instance => (App)Current;
    public static bool IsExiting { get; private set; }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Only one copy runs; a second launch just brings the first one to the front.
        _mutex = new Mutex(initiallyOwned: true, MutexName, out bool isFirstInstance);
        if (!isFirstInstance)
        {
            try
            {
                using var ev = EventWaitHandle.OpenExisting(ShowEventName);
                ev.Set();
            }
            catch (WaitHandleCannotBeOpenedException) { }
            _mutex.Dispose();
            _mutex = null;
            IsExiting = true;
            Shutdown();
            return;
        }

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, ShowEventName);
        new Thread(ListenForShowRequests) { IsBackground = true, Name = "ShowRequests" }.Start();

        // Theme and language before any window appears.
        ThemeService.Apply(Settings.Current.Theme);
        LocalizationService.Apply(LocalizationService.Resolve(Settings.Current.Language, CultureInfo.CurrentUICulture));
        UiScaleService.SetScale(Settings.Current.UiScale);
        StartupService.RefreshPathIfEnabled();
        CreateTrayIcon();
        LocalizationService.LanguageChanged += UpdateTrayTexts;

        // F1 opens Help in every window, including ones created later.
        EventManager.RegisterClassHandler(typeof(Window), UIElement.PreviewKeyDownEvent, new KeyEventHandler(OnWindowPreviewKeyDown));

        bool startHidden = e.Args.Any(a => a.Equals(StartupService.TrayArg, StringComparison.OrdinalIgnoreCase));
        if (!startHidden) ShowUi();
    }

    private void ListenForShowRequests()
    {
        try
        {
            while (_showEvent?.WaitOne() == true && !IsExiting)
                Dispatcher.BeginInvoke(ShowUi);
        }
        catch (ObjectDisposedException) { } // app is exiting
    }

    // ---------- Tray ----------

    /// <summary>The tray menu items whose text or check mark changes at runtime.</summary>
    private sealed record TrayMenu(
        WinForms.ToolStripMenuItem Open,
        WinForms.ToolStripMenuItem Help,
        WinForms.ToolStripMenuItem Theme,
        Dictionary<AppTheme, WinForms.ToolStripMenuItem> ThemeItems,
        WinForms.ToolStripMenuItem Size,
        Dictionary<double, WinForms.ToolStripMenuItem> SizeItems,
        WinForms.ToolStripMenuItem Language,
        WinForms.ToolStripMenuItem LanguageAuto,
        Dictionary<string, WinForms.ToolStripMenuItem> LanguageItems,
        WinForms.ToolStripMenuItem Startup,
        WinForms.ToolStripMenuItem Exit);

    private void CreateTrayIcon()
    {
        using var iconStream = GetResourceStream(new Uri("pack://application:,,,/ClipboardManager;component/Assets/app.ico")).Stream;

        var menu = new WinForms.ContextMenuStrip();
        var openItem = new WinForms.ToolStripMenuItem("", null, (_, _) => ShowUi());
        openItem.Font = new System.Drawing.Font(openItem.Font, System.Drawing.FontStyle.Bold);
        var helpItem = new WinForms.ToolStripMenuItem("", null, (_, _) => ShowHelp(null));

        var themeMenu = new WinForms.ToolStripMenuItem();
        var themeItems = new Dictionary<AppTheme, WinForms.ToolStripMenuItem>();
        foreach (var theme in new[] { AppTheme.Light, AppTheme.Dark, AppTheme.Auto })
        {
            var item = new WinForms.ToolStripMenuItem("", null, (_, _) => SetTheme(theme));
            themeItems[theme] = item;
            themeMenu.DropDownItems.Add(item);
        }

        var sizeMenu = new WinForms.ToolStripMenuItem();
        var sizeItems = new Dictionary<double, WinForms.ToolStripMenuItem>();
        foreach (var (value, _) in UiScaleService.Levels)
        {
            var item = new WinForms.ToolStripMenuItem("", null, (_, _) => SetUiScale(value));
            sizeItems[value] = item;
            sizeMenu.DropDownItems.Add(item);
        }

        var languageMenu = new WinForms.ToolStripMenuItem();
        var languageAuto = new WinForms.ToolStripMenuItem("", null, (_, _) => SetLanguage(null));
        languageMenu.DropDownItems.Add(languageAuto);
        languageMenu.DropDownItems.Add(new WinForms.ToolStripSeparator());
        var languageItems = new Dictionary<string, WinForms.ToolStripMenuItem>();
        foreach (var (code, nativeName) in LocalizationService.Languages)
        {
            // Native names are never translated, so users can always find their own language.
            var item = new WinForms.ToolStripMenuItem(nativeName, null, (_, _) => SetLanguage(code));
            languageItems[code] = item;
            languageMenu.DropDownItems.Add(item);
        }

        var startupItem = new WinForms.ToolStripMenuItem { CheckOnClick = true };
        startupItem.Click += (_, _) => SetStartWithWindows(startupItem.Checked);

        var exitItem = new WinForms.ToolStripMenuItem("", null, (_, _) => ExitApp());

        menu.Items.Add(openItem);
        menu.Items.Add(helpItem);
        menu.Items.Add(themeMenu);
        menu.Items.Add(sizeMenu);
        menu.Items.Add(languageMenu);
        menu.Items.Add(startupItem);
        menu.Items.Add(new WinForms.ToolStripSeparator());
        menu.Items.Add(exitItem);

        _trayMenu = new TrayMenu(openItem, helpItem, themeMenu, themeItems, sizeMenu, sizeItems,
                                 languageMenu, languageAuto, languageItems, startupItem, exitItem);

        menu.Opening += (_, _) =>
        {
            startupItem.Checked = StartupService.IsEnabled;
            foreach (var (theme, item) in themeItems) item.Checked = theme == Settings.Current.Theme;
            foreach (var (value, item) in sizeItems) item.Checked = value == UiScaleService.Scale;
            string? preference = LocalizationService.IsSupported(Settings.Current.Language) ? Settings.Current.Language : null;
            languageAuto.Checked = preference is null;
            foreach (var (code, item) in languageItems)
                item.Checked = code.Equals(preference, StringComparison.OrdinalIgnoreCase);
        };

        _tray = new WinForms.NotifyIcon
        {
            Icon = new System.Drawing.Icon(iconStream, WinForms.SystemInformation.SmallIconSize),
            ContextMenuStrip = menu,
            Visible = true,
        };
        _tray.MouseClick += (_, e) =>
        {
            if (e.Button == WinForms.MouseButtons.Left) ShowUi();
        };
        _tray.BalloonTipClicked += (_, _) => ShowUi();
        UpdateTrayTexts();
    }

    /// <summary>The tray menu is WinForms and can't use WPF resources, so its text is set here on every language change.</summary>
    private void UpdateTrayTexts()
    {
        if (_tray is null || _trayMenu is not { } m) return;
        _tray.Text = Loc.T("App.Name");
        m.Open.Text = Loc.T("Tray.Open");
        m.Help.Text = Loc.T("Tray.Help");
        m.Theme.Text = Loc.T("Tray.Theme");
        m.ThemeItems[AppTheme.Light].Text = Loc.T("Theme.Light");
        m.ThemeItems[AppTheme.Dark].Text = Loc.T("Theme.Dark");
        m.ThemeItems[AppTheme.Auto].Text = Loc.T("Tray.Theme.Auto");
        m.Size.Text = Loc.T("Tray.Size");
        foreach (var (value, nameKey) in UiScaleService.Levels)
            m.SizeItems[value].Text = $"{Loc.T(nameKey)} ({value:P0})";
        m.Language.Text = Loc.T("Tray.Language");
        m.LanguageAuto.Text = Loc.T("Tray.Language.Auto");
        m.Startup.Text = Loc.T("Tray.Startup");
        m.Exit.Text = Loc.T("Tray.Exit");
    }

    /// <summary>Shows the main window, or the PIN screen if the vault hasn't been opened yet this run.</summary>
    public void ShowUi()
    {
        if (IsExiting) return;

        Window window;
        if (Vault.IsUnlocked)
            window = _main ??= new MainWindow(Vault);
        else
            window = _unlock ??= new UnlockWindow(Vault);

        MainWindow = window;
        if (!window.IsVisible) window.Show();
        if (window.WindowState == WindowState.Minimized)
            window.WindowState = window is MainWindow && Settings.Current.WindowMaximized
                ? WindowState.Maximized
                : WindowState.Normal;

        // Reliably bring to the front even when triggered from the tray.
        bool wasTopmost = window.Topmost;
        window.Topmost = true;
        window.Topmost = wasTopmost;
        window.Activate();
    }

    /// <summary>Called by the PIN screen after a successful unlock / first-time setup.</summary>
    public void OnUnlocked(bool firstRun)
    {
        // The log opens first, so "Vault created" comes before anything else this run records.
        var auditResult = Audit.Open(Vault.AuditKey);
        if (firstRun) RecordAudit(new AuditEntry { Kind = AuditKind.Security, Action = AuditAction.VaultCreated });
        if (firstRun) SetStartWithWindows(true, quiet: true);

        // One-time move of "always on top" from the old vault-based setting.
        if (Settings.IsNew && Vault.Data.AlwaysOnTop && !Settings.Current.AlwaysOnTop)
        {
            Settings.Current.AlwaysOnTop = true;
            Settings.Save();
        }

        var unlock = _unlock;
        _unlock = null;
        ShowUi();
        unlock?.Close();

        // Said once, when it happens; the vault opened normally either way.
        if (auditResult == AuditOpenResult.StartedOverDamaged)
        {
            MessageBox.Show(MainWindow, Loc.F("Audit.Damaged.Message", Path.GetFileName(Audit.SetAsidePath) ?? "audit.dat"),
                Loc.T("Audit.Damaged.Title"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        // Welcome: the first vault ever created on this Windows account opens Help once. The flag is a preference,
        // not part of the vault, so a reset doesn't bring it back.
        if (firstRun && !Settings.Current.WelcomeShown)
        {
            Settings.Current.WelcomeShown = true;
            Settings.Save();
            ShowHelp(HelpTopic.GettingStarted);
        }
    }

    // ---------- Help ----------

    /// <summary>
    /// Opens the single Help window, or brings it to the front, and moves it to <paramref name="topic"/> if one is given.
    /// Needs no PIN. The window has no owner, so it can sit beside the main window and outlive it being hidden.
    /// </summary>
    public void ShowHelp(HelpTopic? topic)
    {
        if (IsExiting) return;

        // A modal dialog (Settings, the editor) disables windows that were open before it, Help included. A Help
        // window created now stays usable, so replace the disabled one, on the same topic. Closing it saves its
        // placement, which the new window restores.
        HelpWindow? disabled = _help is not null && !IsWindowEnabled(new WindowInteropHelper(_help).Handle) ? _help : null;
        if (disabled is not null)
        {
            _help = null;
            topic ??= Enum.GetValues<HelpTopic>().FirstOrDefault(t => HelpService.Id(t) == disabled.CurrentTopicId);
            disabled.Close();
        }

        bool isNew = _help is null;
        if (_help is null)
        {
            var help = new HelpWindow();
            help.Closed += (_, _) => { if (ReferenceEquals(_help, help)) _help = null; };
            if (!Settings.Current.Windows.ContainsKey(nameof(HelpWindow))) PlaceBesideMainWindow(help);
            _help = help;
        }
        _help.Topmost = Settings.Current.AlwaysOnTop;   // otherwise an always-on-top main window would cover it
        if (!_help.IsVisible) _help.Show();
        if (_help.WindowState == WindowState.Minimized) _help.WindowState = WindowState.Normal;
        if (topic is { } t) _help.ShowTopic(t);
        else if (isNew) _help.ShowTopic(HelpTopic.GettingStarted);
        _help.Activate();
    }

    /// <summary>Next to the visible main or PIN window when there is room on the screen, otherwise centered.</summary>
    private void PlaceBesideMainWindow(Window help)
    {
        if (MainWindow is not { IsVisible: true, WindowState: WindowState.Normal } owner) return;
        var area = SystemParameters.WorkArea;
        double top = Math.Clamp(owner.Top, area.Top, Math.Max(area.Top, area.Bottom - help.Height));
        if (owner.Left + owner.ActualWidth + help.Width <= area.Right)
            help.Left = owner.Left + owner.ActualWidth;
        else if (owner.Left - help.Width >= area.Left)
            help.Left = owner.Left - help.Width;
        else
            return;
        help.Top = top;
        help.WindowStartupLocation = WindowStartupLocation.Manual;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowEnabled(IntPtr hWnd);

    // F1 anywhere: Help on the topic that fits the window (see IHelpContext). Help itself ignores it.
    private void OnWindowPreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.F1 || e.Handled || Keyboard.Modifiers != ModifierKeys.None || sender is HelpWindow) return;
        ShowHelp((sender as IHelpContext)?.HelpTopic ?? HelpTopic.GettingStarted);
        e.Handled = true;
    }

    public void HideToTray(Window window)
    {
        if (window is MainWindow main) main.SaveWindowPlacement();
        window.Hide();

        // Explain once (ever) where the app went.
        if (!Settings.Current.TrayHintShown)
        {
            Settings.Current.TrayHintShown = true;
            Settings.Save();
            _tray?.ShowBalloonTip(4000, Loc.T("Tray.Hint.Title"), Loc.T("Tray.Hint.Text"), WinForms.ToolTipIcon.Info);
        }
    }

    // ---------- Audit log ----------

    private AuditLogWindow? _auditLog;

    /// <summary>
    /// Opens the single Audit log window, or brings it to the front: the whole log, or with <paramref name="itemId"/>
    /// only the history of that preset or group. Needs the vault to be unlocked. Like Help it has no owner, so it can
    /// stay open beside the main window.
    /// </summary>
    public void ShowAuditLog(Guid? itemId = null, string? itemName = null)
    {
        if (IsExiting || !Audit.IsOpen) return;

        // Opened from Settings (a modal dialog), a window that was already open is disabled: replace it (see ShowHelp).
        if (_auditLog is not null && !IsWindowEnabled(new WindowInteropHelper(_auditLog).Handle))
        {
            var disabled = _auditLog;
            _auditLog = null;
            disabled.Close();
        }
        if (_auditLog is null)
        {
            var log = new AuditLogWindow(Audit);
            log.Closed += (_, _) => { if (ReferenceEquals(_auditLog, log)) _auditLog = null; };
            _auditLog = log;
        }
        _auditLog.Topmost = Settings.Current.AlwaysOnTop;
        _auditLog.ShowItem(itemId, itemName);
        if (!_auditLog.IsVisible) _auditLog.Show();
        if (_auditLog.WindowState == WindowState.Minimized) _auditLog.WindowState = WindowState.Normal;
        _auditLog.Activate();
    }

    /// <summary>
    /// Records an audit entry. The change itself is already saved; if the log can't be written the user is only
    /// told, in the main window's toast (which replaces a success toast shown just before).
    /// </summary>
    public void RecordAudit(AuditEntry entry)
    {
        if (!Audit.Record(entry)) _main?.ShowToast(Loc.T("Toast.AuditFailed"));
    }

    /// <summary>
    /// Records a preference change, with values in invariant form (enum names, "true", "1.15", language codes).
    /// Only these setters call it, so window positions and other UI state are never recorded.
    /// </summary>
    private void RecordSetting(string key, string? old, string? @new)
    {
        if (old == @new) return;
        RecordAudit(new AuditEntry
        {
            Kind = AuditKind.Setting,
            Action = AuditAction.Changed,
            TargetName = key,
            Changes = [new AuditChange(AuditChangeType.Setting, key, old, @new)],
        });
    }

    private static string Invariant(bool value) => value ? "true" : "false";
    private static string Invariant(IFormattable value) => value.ToString(null, CultureInfo.InvariantCulture);

    // ---------- Settings (each one is saved right away, and recorded in the audit log) ----------

    public void SetTheme(AppTheme theme)
    {
        var old = Settings.Current.Theme;
        Settings.Current.Theme = theme;
        Settings.Save();
        ThemeService.Apply(theme);
        RecordSetting(AuditSettingKey.Theme, old.ToString(), theme.ToString());
    }

    /// <summary>Raised after the saved language preference changed (also when the effective language stays the same).</summary>
    public event Action? LanguagePreferenceChanged;

    /// <summary>Saves the language preference (null = Automatic) and switches every window to it.</summary>
    public void SetLanguage(string? code)
    {
        string old = LanguageForAudit(Settings.Current.Language);
        Settings.Current.Language = code;
        Settings.Save();
        LocalizationService.Apply(LocalizationService.Resolve(code, CultureInfo.CurrentUICulture));
        LanguagePreferenceChanged?.Invoke();
        RecordSetting(AuditSettingKey.Language, old, LanguageForAudit(code));
    }

    // A code the app doesn't offer counts as Automatic, as everywhere else.
    private static string LanguageForAudit(string? code) =>
        LocalizationService.IsSupported(code) ? code!.ToLowerInvariant() : AuditSettingKey.AutomaticLanguage;

    public void SetUiScale(double scale)
    {
        double old = Settings.Current.UiScale;
        UiScaleService.SetScale(scale);
        Settings.Current.UiScale = UiScaleService.Scale;
        Settings.Save();
        RecordSetting(AuditSettingKey.UiScale, Invariant(old), Invariant(UiScaleService.Scale));
    }

    public void SetAlwaysOnTop(bool onTop)
    {
        bool old = Settings.Current.AlwaysOnTop;
        Settings.Current.AlwaysOnTop = onTop;
        Settings.Save();
        if (_main is not null) _main.Topmost = onTop;
        if (_help is not null) _help.Topmost = onTop;
        if (_auditLog is not null) _auditLog.Topmost = onTop;
        RecordSetting(AuditSettingKey.AlwaysOnTop, Invariant(old), Invariant(onTop));
    }

    /// <summary>Turns auto-hide of revealed secret values on or off. Applies from the next reveal.</summary>
    public void SetRevealAutoHide(bool enabled)
    {
        bool old = Settings.Current.RevealAutoHide;
        Settings.Current.RevealAutoHide = enabled;
        Settings.Save();
        RecordSetting(AuditSettingKey.RevealAutoHide, Invariant(old), Invariant(enabled));
    }

    /// <summary>Saves how many seconds a revealed value stays visible (clamped to the allowed range by the setting itself).</summary>
    public void SetRevealAutoHideSeconds(int seconds)
    {
        int old = Settings.Current.RevealAutoHideSeconds;
        Settings.Current.RevealAutoHideSeconds = seconds;
        Settings.Save();
        RecordSetting(AuditSettingKey.RevealAutoHideSeconds, Invariant(old), Invariant(Settings.Current.RevealAutoHideSeconds));
    }

    /// <summary>The time a value revealed now should stay visible, or null when auto-hide is off.</summary>
    public static TimeSpan? RevealAutoHideAfter =>
        Settings.Current.RevealAutoHide ? TimeSpan.FromSeconds(Settings.Current.RevealAutoHideSeconds) : null;

    /// <summary>
    /// Saves how many days audit entries are kept (clamped by the setting) and applies it at once. The change is
    /// recorded after the shorter limit has removed older entries, so the entry itself always stays.
    /// </summary>
    public void SetAuditRetentionDays(int days)
    {
        int old = Settings.Current.AuditRetentionDays;
        Settings.Current.AuditRetentionDays = days;
        Settings.Save();
        Audit.RetentionDays = Settings.Current.AuditRetentionDays;
        RecordSetting(AuditSettingKey.AuditRetentionDays, Invariant(old), Invariant(Settings.Current.AuditRetentionDays));
    }

    public void SetStartWithWindows(bool enabled, bool quiet = false)
    {
        bool old = StartupService.IsEnabled;
        try
        {
            StartupService.SetEnabled(enabled);
        }
        catch (Exception ex)
        {
            if (!quiet)
                MessageBox.Show(Loc.F("Error.Startup", ex.Message), Loc.T("App.Name"),
                    MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        bool now = StartupService.IsEnabled; // what actually got saved
        if (_trayMenu is not null) _trayMenu.Startup.Checked = now;
        RecordSetting(AuditSettingKey.StartWithWindows, Invariant(old), Invariant(now));
    }

    // ---------- Exit ----------

    public void ExitApp()
    {
        _main?.SaveWindowPlacement();
        IsExiting = true;
        Shutdown();
    }

    protected override void OnSessionEnding(SessionEndingCancelEventArgs e)
    {
        _main?.SaveWindowPlacement();
        IsExiting = true; // let windows close when Windows signs out / shuts down
        base.OnSessionEnding(e);
    }

    protected override void OnExit(ExitEventArgs e)
    {
        IsExiting = true;
        LocalizationService.LanguageChanged -= UpdateTrayTexts;
        if (_tray is not null)
        {
            _tray.Visible = false;
            _tray.Dispose();
        }
        Audit.Close();
        Vault.Lock();
        _showEvent?.Set();     // let the listener thread finish
        _showEvent?.Dispose();
        if (_mutex is not null)
        {
            _mutex.ReleaseMutex();
            _mutex.Dispose();
        }
        base.OnExit(e);
    }
}
