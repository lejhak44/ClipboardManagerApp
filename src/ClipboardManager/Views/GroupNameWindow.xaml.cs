using System.Windows;
using System.Windows.Controls;
using ClipboardManager.Models;
using ClipboardManager.Services;

namespace ClipboardManager.Views;

/// <summary>Asks for a group's name, both for a new group and for renaming one.</summary>
public partial class GroupNameWindow : Window, IHelpContext
{
    /// <summary>F1 opens Help on the topic for this window.</summary>
    public HelpTopic HelpTopic => HelpTopic.Presets;

    private readonly VaultData _data;
    private readonly PresetGroup? _existing;

    // The validation error on screen, as a resource key, so it can be shown again in a new language.
    private string? _errorKey;

    public GroupNameWindow(VaultData data, PresetGroup? existing)
    {
        InitializeComponent();
        UiScaleService.Attach(this);
        WindowPlacementService.Remember(this, App.Settings);
        _data = data;
        _existing = existing;

        string titleKey = existing is null ? "Group.New.Title" : "Group.Rename.Title";
        SetResourceReference(TitleProperty, titleKey);
        HeaderText.SetResourceReference(TextBlock.TextProperty, titleKey);

        NameBox.Text = existing?.Name ?? "";
        Loaded += (_, _) =>
        {
            NameBox.Focus();
            NameBox.SelectAll();
        };

        LocalizationService.LanguageChanged += UpdateError;
        Closed += (_, _) => LocalizationService.LanguageChanged -= UpdateError;
    }

    /// <summary>The trimmed, valid name, set when the dialog returns true.</summary>
    public string GroupName { get; private set; } = "";

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameBox.Text.Trim();
        _errorKey = name.Length == 0 ? "Group.Error.NoName"
            : _data.IsGroupNameTaken(name, _existing?.Id) ? "Group.Error.NameTaken"
            : null;
        UpdateError();
        if (_errorKey is not null)
        {
            NameBox.Focus();
            return;
        }

        GroupName = name;
        DialogResult = true;
    }

    private void UpdateError()
    {
        ErrorText.Text = _errorKey is null ? "" : Loc.T(_errorKey);
        ErrorText.Visibility = _errorKey is null ? Visibility.Collapsed : Visibility.Visible;
    }
}
