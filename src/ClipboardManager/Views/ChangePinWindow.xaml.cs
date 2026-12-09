using System.Windows;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Views;

public partial class ChangePinWindow : Window, IHelpContext
{
    /// <summary>F1 opens Help on the topic for this window.</summary>
    public HelpTopic HelpTopic => HelpTopic.Security;

    private readonly VaultService _vault;

    // The error on screen, kept as key + arguments so it can be shown again in a new language.
    private (string Key, object?[] Args)? _error;

    public ChangePinWindow(VaultService vault)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _vault = vault;
        Loaded += (_, _) => CurrentBox.Focus();

        LocalizationService.LanguageChanged += UpdateError;
        Closed += (_, _) => LocalizationService.LanguageChanged -= UpdateError;
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        ShowError(null);
        string current = CurrentBox.Password;
        string next = NewBox.Password;

        if (next.Length < UnlockWindow.MinPinLength)
        {
            ShowError("ChangePin.Error.TooShort", UnlockWindow.MinPinLength);
            return;
        }
        if (next != ConfirmBox.Password)
        {
            ShowError("ChangePin.Error.Mismatch");
            return;
        }

        SaveButton.IsEnabled = false;
        SaveButton.SetResourceReference(ContentProperty, "Common.PleaseWait");
        try
        {
            if (!await Task.Run(() => _vault.VerifyPin(current)))
            {
                ShowError("ChangePin.Error.WrongCurrent");
                CurrentBox.Clear();
                CurrentBox.Focus();
                return;
            }
            await Task.Run(() => _vault.ChangePin(next));
            // No PIN in the entry. The log needs no re-encryption: its key moved into the re-encrypted vault.
            App.Instance.RecordAudit(new AuditEntry { Kind = AuditKind.Security, Action = AuditAction.PinChanged });
            DialogResult = true;
        }
        catch (Exception ex)
        {
            ShowError("ChangePin.Error.Failed", ex.Message);
        }
        finally
        {
            if (IsLoaded)
            {
                SaveButton.IsEnabled = true;
                SaveButton.SetResourceReference(ContentProperty, "Common.Save");
            }
        }
    }

    private void ShowError(string? key, params object?[] args)
    {
        _error = key is null ? null : (key, args);
        UpdateError();
    }

    private void UpdateError()
    {
        ErrorText.Text = _error is { } error ? Loc.F(error.Key, error.Args) : "";
        ErrorText.Visibility = _error is null ? Visibility.Collapsed : Visibility.Visible;
    }
}
