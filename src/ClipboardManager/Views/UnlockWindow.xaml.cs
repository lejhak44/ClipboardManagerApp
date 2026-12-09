using System.Windows;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Views;

public partial class UnlockWindow : Window, IHelpContext
{
    public const int MinPinLength = 4;
    private const int MaxAttempts = 5;
    private static readonly TimeSpan LockoutTime = TimeSpan.FromSeconds(30);

    // Kept static so closing and reopening the window doesn't reset the counter during this run.
    private static int s_failedAttempts;
    private static DateTime s_lockedUntil = DateTime.MinValue;

    private readonly VaultService _vault;
    private bool _createMode;

    /// <summary>F1: getting started while creating the PIN, security (forgot PIN, lockout) while unlocking.</summary>
    public HelpTopic HelpTopic => _createMode ? HelpTopic.GettingStarted : HelpTopic.Security;
    private bool _busy;
    private bool _unlocked;

    // The error on screen, kept as key + arguments so it can be shown again in a new language.
    private (string Key, object?[] Args)? _error;

    public UnlockWindow(VaultService vault)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _vault = vault;
        ApplyMode(createMode: !vault.VaultExists);
        Loaded += (_, _) => PinBox.Focus();

        LocalizationService.LanguageChanged += UpdateTexts;
        Closed += (_, _) => LocalizationService.LanguageChanged -= UpdateTexts;
    }

    private void ApplyMode(bool createMode)
    {
        _createMode = createMode;
        ConfirmPanel.Visibility = createMode ? Visibility.Visible : Visibility.Collapsed;
        ForgotPanel.Visibility = createMode ? Visibility.Collapsed : Visibility.Visible;
        PinBox.Clear();
        ConfirmBox.Clear();
        ShowError(null);
        UpdateTexts();
    }

    /// <summary>Mode-dependent texts; also called when the language changes (typed PINs are kept).</summary>
    private void UpdateTexts()
    {
        TitleText.SetResourceReference(System.Windows.Controls.TextBlock.TextProperty,
            _createMode ? "Unlock.Create.Title" : "Unlock.Open.Title");
        SubtitleText.Text = _createMode
            ? Loc.F("Unlock.Create.Subtitle", MinPinLength)
            : Loc.T("Unlock.Open.Subtitle");
        SubmitButton.Content = _busy ? Loc.T("Common.PleaseWait")
            : _createMode ? Loc.T("Unlock.Create.Submit")
            : Loc.T("Unlock.Open.Submit");
        if (_error is { } error) ErrorText.Text = Loc.F(error.Key, error.Args);
    }

    private async void Submit_Click(object sender, RoutedEventArgs e)
    {
        ShowError(null);
        string pin = PinBox.Password;

        if (_createMode)
        {
            if (pin.Length < MinPinLength)
            {
                ShowError("Unlock.Error.TooShort", MinPinLength);
                return;
            }
            if (pin != ConfirmBox.Password)
            {
                ShowError("Unlock.Error.Mismatch");
                ConfirmBox.Clear();
                ConfirmBox.Focus();
                return;
            }

            // Sample presets are named in the language active right now.
            var initialData = VaultData.CreateDefault(Loc.T("Sample.WorkAccount"), Loc.T("Sample.PersonalAccount"));
            SetBusy(true);
            try
            {
                await Task.Run(() => _vault.Create(pin, initialData));
            }
            catch (Exception ex)
            {
                SetBusy(false);
                ShowError("Unlock.Error.SaveFailed", ex.Message);
                return;
            }
            OpenMain();
            return;
        }

        if (DateTime.UtcNow < s_lockedUntil)
        {
            int secs = (int)Math.Ceiling((s_lockedUntil - DateTime.UtcNow).TotalSeconds);
            ShowError("Unlock.Error.LockedOut", secs);
            return;
        }
        if (pin.Length == 0)
        {
            ShowError("Unlock.Error.Empty");
            return;
        }

        SetBusy(true);
        bool ok;
        try
        {
            ok = await Task.Run(() => _vault.TryUnlock(pin));
        }
        catch (VaultException ex)
        {
            SetBusy(false);
            ShowError(ex.Error == VaultError.WrongAccount ? "Error.Vault.WrongAccount" : "Error.Vault.Damaged");
            return;
        }
        catch (Exception ex)
        {
            SetBusy(false);
            ShowError("{0}", ex.Message);
            return;
        }

        if (!ok)
        {
            SetBusy(false);
            s_failedAttempts++;
            PinBox.Clear();
            PinBox.Focus();
            if (s_failedAttempts >= MaxAttempts)
            {
                s_failedAttempts = 0;
                s_lockedUntil = DateTime.UtcNow + LockoutTime;
                ShowError("Unlock.Error.LockStarted", MaxAttempts, (int)LockoutTime.TotalSeconds);
            }
            else
            {
                ShowError("Unlock.Error.WrongPin", MaxAttempts - s_failedAttempts);
            }
            return;
        }

        s_failedAttempts = 0;
        OpenMain();
    }

    private void OpenMain()
    {
        _unlocked = true;
        App.Instance.OnUnlocked(firstRun: _createMode);
    }

    private void Help_Click(object sender, RoutedEventArgs e) => App.Instance.ShowHelp(HelpTopic);

    private void Forgot_Click(object sender, RoutedEventArgs e)
    {
        var answer = MessageBox.Show(this, Loc.T("Unlock.Reset.Message"), Loc.T("Unlock.Reset.Title"),
            MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
        if (answer != MessageBoxResult.Yes) return;

        try
        {
            _vault.Reset();
            App.Audit.Delete(); // its key was inside the vault, so no PIN can open it any more
        }
        catch (Exception ex)
        {
            ShowError("Unlock.Error.ResetFailed", ex.Message);
            return;
        }
        s_failedAttempts = 0;
        s_lockedUntil = DateTime.MinValue;
        ApplyMode(createMode: true);
        PinBox.Focus();
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        SubmitButton.IsEnabled = !busy;
        PinBox.IsEnabled = !busy;
        ConfirmBox.IsEnabled = !busy;
        UpdateTexts();
    }

    /// <summary>Shows the text for <paramref name="key"/> (a resource key, or a plain format such as "{0}"), or hides the error when null.</summary>
    private void ShowError(string? key, params object?[] args)
    {
        _error = key is null ? null : (key, args);
        ErrorText.Text = key is null ? "" : Loc.F(key, args);
        ErrorText.Visibility = key is null ? Visibility.Collapsed : Visibility.Visible;
    }

    // Minimize or X hides the PIN screen to the system tray instead of quitting.
    protected override void OnStateChanged(EventArgs e)
    {
        base.OnStateChanged(e);
        if (WindowState == WindowState.Minimized) App.Instance.HideToTray(this);
    }

    protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
    {
        if (!_unlocked && !App.IsExiting)
        {
            e.Cancel = true;
            App.Instance.HideToTray(this);
        }
        base.OnClosing(e);
    }

    protected override void OnActivated(EventArgs e)
    {
        base.OnActivated(e);
        if (PinBox.IsEnabled) PinBox.Focus();
    }
}
